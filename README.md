# ORAO BASKET

**ORAO BASKET** is an open-source, all-in-one Windows desktop IDE and programming toolkit for the **PEL Varaždin ORAO 102/103** 8-bit home computer, built in **C# WinForms (.NET 10)**. It brings together a MOS 6502 assembler, ORAO BASIC line numerator/denumerator and syntax checker, built-in `.tap` and `.wav` cassette exporters, visual sprite, font, and image tools, a multilingual interface and user manual in **62 languages**, and an embedded **OraoEmulatorControl** with virtual cassette deck and **PEL P-40 / P-80** dot-matrix printers.

### 🚀 Key Features

* **Integrated ORAO 102/103 Emulator (`EMULATOR/`):** Hosts `OraoEmulatorControl` directly inside the **ORAO EMULATOR** tab with automatic pause/resume on tab switching, ROM selection, memory dump save/load (`32,800 B` snapshot, `65,536 B` raw, and hex text `.txt`), and one-click upload/execution of BASIC (with automatic YUSCII conversion) and 6502 machine-code programs.

* **Virtual Cassette Deck (`.tap` & `.wav`):** Load, play, record, stop, rewind, and monitor cassette audio directly inside the emulator with a 4-digit counter (`0000–9999`), block-gap handling, and authentic cassette audio output compatible with real ORAO hardware.

* **Virtual PEL P-40 & PEL P-80 Printers:** Built-in virtual dot-matrix printers supporting `PTR 1`, `RATE`, `ESC/P` formatting, graphics mode, `PrtSc` screen printing, virtual paper roll rendering, and printer audio effects.

* **MOS 6502 Assembler Text Processor:** Write 6502 assembly (`.assembler.txt`) with symbolic `:LABEL:` targets, validate syntax and addressing modes, generate hexadecimal memory dumps, export to `.tap` / `.wav`, or run machine code directly in the emulator.

* **ORAO BASIC Line Numerator, Denumerator & Syntax Check:** Author unnumbered BASIC source code using `:LABEL:` jump targets, auto-number lines (`BASIC_LINE_NUMERATOR.cs`), import numbered BASIC programs (`BASIC_LINE_DENUMERATOR.cs`), and validate code with the built-in **ORAO BASIC v.103 (ROM 13)** lexical and syntax analyzer (`ORAO_BASIC_PARSER.cs`) supporting both source and final numbered documents with hover tooltips.

* **Built-In `.tap` & `.wav` Cassette Exporters:** Export BASIC and multi-segment 6502 machine-code programs to `.tap` and ready-to-play 44.1 kHz 8-bit mono PCM `.wav` cassette audio (`ORAO_WAV_EXPORTER.cs`), plus quick access to external tools (`EXTERNAL TOOLS/`).

* **Image Importer, Sprite Designer & Font Designer:** Convert monochrome images and visually design sprites and custom character sets (`Upper case`, `Lower case`, `Special char`), exporting directly to ORAO BASIC, 6502 Assembler, or Hexdump and testing them immediately in the emulator.

* **Multilingual Interface & User Manual (62 Languages):** Full UI localization (`HELPERS/LOCALIZATION_HELPER.cs` and `ORAO DATA/TRANSLATIONS/`) alongside a 30-page interactive HTML user manual (`ORAO DATA/HELP/`) with embedded screenshots, ESC/P printer reference, and video tutorials playlist in 62 languages.

### 🗂 Project Structure

* **`ORAO BASKET.slnx` / `ORAO BASKET.csproj`**: Visual Studio XML solution and `.NET 10` (`net10.0-windows`) WinForms project.

* **`Program.cs`, `MainForm.cs`, `MainForm.Designer.cs` & `MainForm.Localization.cs`**: Application entry point (Windows-1250 code-page registration and localization initialization) and tabbed workspace UI.

* **`CORE/`**: Core IDE tools and converters:

  * `ASSEMBLER/` — 6502 assembler validation, disassembly, and TAP export.
  * `AUDIO/` — Built-in `.wav` cassette audio generator (`ORAO_WAV_EXPORTER.cs`).
  * `BASIC/` — Line numerator, denumerator, syntax parser (`ORAO_BASIC_PARSER.cs`), and BASIC TAP export.
  * `CONVERTERS/` — Image, sprite, and font converters to BASIC, Assembler, and Hexdump.
  * `EDITOR/` — Custom syntax-highlighted code editor control (`ORAO_CODE_EDITOR.cs`).

* **`EMULATOR/`**: Embedded ORAO emulator modules:

  * `Controls/` — `OraoEmulatorControl.cs` and `VirtualPrinterForm.cs`.
  * `Emulation/` — 6502 CPU, `OraoMachine.cs`, audio, tape deck (`OraoTapeDeck.cs`), and virtual printer engine (`VirtualPrinterEngine.cs`).
  * `IO/` — Memory map (`OraoMemoryMap.cs`), memory dump handler (`OraoMemoryDump.cs`), and TAP loader.
  * `Documentation/` — Emulator technical reference notes.

* **`HELPERS/`**: Localization helper (`LOCALIZATION_HELPER.cs`) managing runtime UI translation loading.

* **`ORAO DATA/`**: Workspace data and assets:

  * `EPROM/` — ORAO ROM images required by the emulator.
  * `HELP/` — 30-page multilingual HTML User Manual and `manual_translations/` packs.
  * `TRANSLATIONS/` — UI translation JSON packs (62 languages).
  * `EXTERNAL TOOLS/` — Bundled external utilities for TXT-to-WAV conversion.
  * `ORAO ASSEMBLER/`, `ORAO BASIC/`, `ORAO DISASSEMBLER/`, `ORAO DMP/`, `ORAO EMULATOR/`, `ORAO FONT IMAGES/`, `ORAO IMAGES/`, `ORAO LETTER IMAGES/`, `ORAO LETTERS/`, `ORAO OSNOVNI/`, `ORAO SPRITE IMAGES/`, `ORAO SPRITES/`, `ORAO TAP/`, `ORAO TEMP/`, `ORAO WAV/`, `UPUTSTVO/` — Default workspace directories for user programs, graphics assets, memory dumps, and cassette archives.

* **`LICENSE.txt`**: CC0 1.0 Universal Public Domain dedication.

### Getting Started

#### Prerequisites

* **.NET 10 SDK** (Windows Desktop / `net10.0-windows`) or Visual Studio 2022/2026 with `.NET 10` support.

#### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/periczeljkosmederevo/ORAO-BASKET.git
   ```

2. Open `ORAO BASKET.slnx` in Visual Studio (or build from the command line with `dotnet build`).

3. Build and run the project (`F5`).

### Usage

1. Launch **ORAO BASKET** and select a workspace tab:

   * **MOS_6502 ASSEMBLER:** Write 6502 assembly with `:START ADDRESS:`, `:DATA:`, `:END DATA:`, and `:LABEL:` blocks, validate syntax, generate hexdumps, export `.tap` / `.wav`, or send directly to the emulator.

   * **BASIC:** Author unnumbered BASIC with `:LABEL:` targets (or import numbered BASIC), auto-number lines, run **ORAO BASIC v.103 (ROM 13)** syntax checks, export `.tap` / `.wav`, or load/run directly in the emulator.

   * **Image Importer / Sprite Designer / Font Designer:** Import or draw monochrome graphics and fonts, generate BASIC, Assembler, or Hexdump code, and test immediately in the emulator.

   * **ORAO EMULATOR:** Run the embedded ORAO 102/103 emulator with the **Virtual Cassette Deck**, **PEL P-40 / P-80** virtual printers (`PrtSc` supported), and memory dump load/save tools.

2. Video tutorials are available on the [ORAO BASKET YouTube playlist](https://www.youtube.com/playlist?list=PLCk-miu0HNNM).

### License

* This project is dedicated to the public domain under the [CC0-1.0 license](https://www.google.com/search?q=https%3A%2F%2Fcreativecommons.org%2Fpublicdomain%2Fzero%2F1.0%2F) (see `LICENSE.txt` for details).

* Feel free to use, modify, and distribute the code without any restrictions.

### Support

For technical inquiries or administrative follow-ups, please contact:

* **Name:** Željko Perić
* **Email:** periczeljkosmederevo@yahoo.com