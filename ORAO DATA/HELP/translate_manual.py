#!/usr/bin/env python3
"""
Batch translator for ORAO BASKET — User Manual.html.
Reads en_manual.json (327 keys), scans ../TRANSLATIONS/*.json for all languages
supported by ORAO BASKET, and generates offline-safe manual_translations/<code>.js
packs plus manual_translations/languages.js manifest.

Usage:
  pip install google-genai
  set GEMINI_API_KEY=your_key_here      (Windows CMD)
  $env:GEMINI_API_KEY="your_key_here"   (PowerShell)

  python translate_manual.py                     # translate all missing languages
  python translate_manual.py --langs de,fr,hr    # translate only selected languages
  python translate_manual.py --force             # overwrite existing .js packs
"""

import argparse
import json
import os
import sys
import time
from pathlib import Path

BASE_DIR = Path(__file__).resolve().parent
EN_MANUAL_PATH = BASE_DIR / "en_manual.json"
TRANSLATIONS_DIR = BASE_DIR.parent / "TRANSLATIONS"
OUTPUT_DIR = BASE_DIR / "manual_translations"
MANIFEST_PATH = OUTPUT_DIR / "languages.js"

# Built directly inside ORAO BASKET — User Manual.html
BUILT_IN_CODES = {"en", "sr", "sr-latn", "sr-cyrl"}
RTL_CODES = {"ar", "fa", "he", "ur", "ps", "yi"}


def discover_languages(only_langs=None):
    langs = []
    if not TRANSLATIONS_DIR.exists():
        print(f"Warning: TRANSLATIONS directory not found at {TRANSLATIONS_DIR}")
        return langs

    filter_set = {x.strip().lower() for x in only_langs.split(",") if x.strip()} if only_langs else None
    for f in sorted(TRANSLATIONS_DIR.glob("*.json")):
        code = f.stem.lower()
        if code in BUILT_IN_CODES:
            continue
        if filter_set and code not in filter_set:
            continue
        name = code
        try:
            data = json.loads(f.read_text(encoding="utf-8"))
            if isinstance(data, dict) and data.get("_languageName"):
                name = str(data["_languageName"]).strip()
        except Exception:
            pass
        langs.append((code, name))
    return langs


def translate_chunk(client, model, lang_code, lang_name, chunk_dict):
    prompt = f"""You are a technical translator localizing the user manual for the retro 8-bit computer tool "ORAO BASKET".
Translate every value in the JSON object below from English into {lang_name} (ISO code: {lang_code}).

STRICT RULES:
1. Return ONLY a valid JSON object with the exact same keys as the input. No markdown fences, no commentary.
2. Preserve ALL HTML tags and attributes verbatim (<code>...</code>, <strong>...</strong>, <em>...</em>, <br/>, <a href="...">...</a>, <span class="...">...</span>, <sub>...</sub>).
3. Do NOT translate code inside <code>...</code>, URLs, email addresses, filenames (.TAP, .WAV, .DMP, .BIN, .TXT, .ROM, .exe), or ORAO commands/identifiers (ORAO BASKET, ORAO EMULATOR, OraoEmulatorControl, ORAO_BASIC_PARSER, ORAO_WAV_EXPORTER, OraoCodeEditor, ORAO13.ROM, BAS12, BAS13, CRT12, CRT13, CLOAD, CSAVE, LOAD, RUN, LMEM, DMEM, LNK, EXIT, VDU, POKE, REM, GOTO, GOSUB, YUSCII, F1, etc.).
4. Keep UI symbols verbatim (▾, ⏏, |◀◀, ◀◀, ▶, ❚❚, ■, ▶▶, ●, →, —).
5. Use clear, natural technical terminology in {lang_name}.

INPUT JSON:
{json.dumps(chunk_dict, ensure_ascii=False)}"""

    resp = client.models.generate_content(model=model, contents=prompt)
    text = (resp.text or "").strip()
    if text.startswith("```"):
        text = text.split("\n", 1)[-1]
        if text.endswith("```"):
            text = text[:-3].strip()
    result = json.loads(text)
    if not isinstance(result, dict):
        raise ValueError("Model did not return a JSON object")
    return result


def write_language_pack(code, name, title, page_word, strings):
    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)
    base_code = code.split("-")[0].lower()
    pack = {
        "name": name,
        "title": title,
        "pageWord": page_word,
        "dir": "rtl" if base_code in RTL_CODES else "ltr",
        "strings": strings,
    }
    js_path = OUTPUT_DIR / f"{code}.js"
    js_content = (
        f"// Auto-generated language pack: {name} ({code})\n"
        f"window.registerManualLanguage({json.dumps(code, ensure_ascii=False)}, "
        f"{json.dumps(pack, ensure_ascii=False)});\n"
    )
    js_path.write_text(js_content, encoding="utf-8")


def rebuild_manifest():
    OUTPUT_DIR.mkdir(parents=True, exist_ok=True)
    entries = []
    # Build display names map from TRANSLATIONS/*.json when available
    names = {}
    if TRANSLATIONS_DIR.exists():
        for f in TRANSLATIONS_DIR.glob("*.json"):
            try:
                d = json.loads(f.read_text(encoding="utf-8"))
                if d.get("_languageName"):
                    names[f.stem.lower()] = str(d["_languageName"]).strip()
            except Exception:
                pass

    for js_file in sorted(OUTPUT_DIR.glob("*.js")):
        if js_file.name == "languages.js":
            continue
        code = js_file.stem.lower()
        entries.append({"code": code, "name": names.get(code, code)})

    content = (
        "// Auto-generated by translate_manual.py\n"
        "// Lists all external language packs present in manual_translations/<code>.js\n"
        f"window.MANUAL_EXTRA_LANGUAGES = {json.dumps(entries, ensure_ascii=False, indent=2)};\n"
    )
    MANIFEST_PATH.write_text(content, encoding="utf-8")
    print(f"Updated manifest: {MANIFEST_PATH} ({len(entries)} languages)")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--langs", default=None, help="Comma-separated language codes (e.g. de,fr,hr)")
    parser.add_argument("--model", default="gemini-2.5-flash", help="Gemini model name")
    parser.add_argument("--chunk-size", type=int, default=65, help="Keys per API request")
    parser.add_argument("--force", action="store_true", help="Overwrite existing .js packs")
    args = parser.parse_args()

    api_key = os.environ.get("GEMINI_API_KEY")
    if not api_key:
        print("Error: GEMINI_API_KEY environment variable is not set.", file=sys.stderr)
        sys.exit(1)

    try:
        from google import genai
    except ImportError:
        print("Error: install google-genai first (pip install google-genai).", file=sys.stderr)
        sys.exit(1)

    en_data = json.loads(EN_MANUAL_PATH.read_text(encoding="utf-8"))
    en_strings = en_data["strings"]
    en_meta = en_data["_meta"]
    all_keys = list(en_strings.keys())

    langs = discover_languages(args.langs)
    if not langs:
        print("No target languages found.")
        return

    client = genai.Client(api_key=api_key)
    for code, name in langs:
        target_js = OUTPUT_DIR / f"{code}.js"
        if target_js.exists() and not args.force:
            print(f"[SKIP] {code} ({name}) — already exists")
            continue

        print(f"[TRANSLATE] {code} ({name}) — {len(all_keys)} keys...")
        translated = {}
        try:
            meta_res = translate_chunk(
                client, args.model, code, name,
                {"__title": en_meta["title"], "__pageWord": en_meta["pageWord"]}
            )
            title = meta_res.get("__title", en_meta["title"])
            page_word = meta_res.get("__pageWord", en_meta["pageWord"])

            for i in range(0, len(all_keys), args.chunk_size):
                batch_keys = all_keys[i : i + args.chunk_size]
                batch = {k: en_strings[k] for k in batch_keys}
                res = translate_chunk(client, args.model, code, name, batch)
                for k in batch_keys:
                    translated[k] = res.get(k, en_strings[k])
                time.sleep(0.3)

            write_language_pack(code, name, title, page_word, translated)
            print(f"  -> saved {target_js.name} ({len(translated)}/{len(all_keys)} keys)")
        except Exception as e:
            print(f"  [ERROR] {code}: {e}", file=sys.stderr)

    rebuild_manifest()


if __name__ == "__main__":
    main()
