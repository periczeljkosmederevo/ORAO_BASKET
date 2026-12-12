# ORAO BASKET

**ORAO BASKET** is an open-source, all-in-one Windows desktop IDE and programming toolkit for the **PEL Varaždin ORAO** 8-bit home computer, built in **C# WinForms (.NET 10)**. It brings together a 6502 assembler, BASIC line numerator and syntax checker, TAP cassette exporter, visual sprite, font, and image tools, and an embedded **OraoEmulatorControl** in a single self-contained workspace.

### 🚀 Key Features

* **MOS 6502 Assembler Text Processor:** Write 6502 assembly with symbolic `:LABEL:` targets, run full line-by-line syntax and addressing-mode validation (`DISASSEMBLER.cs`), generate hexadecimal memory dumps (`HEXDUMP`), and run machine code directly in the built-in emulator.

* **ORAO BASIC Line Numerator & Text Processor:** Author readable, unnumbered BASIC source code using `:LABEL:` jump targets and automatically convert it into numbered ORAO BASIC (`BASIC_LINE_NUMERATOR.cs`).

* **ORAO BASIC v.103 (ROM 13) Syntax Check:** Built-in standalone C# lexical and syntax analyzer (`ORAO_BASIC_PARSER.cs`) tailored to ORAO ROM 13 (`BAS13.ROM` + `CRT13.ROM`), supporting both unnumbered `:LABEL:` source documents (`OsnovniDokument`) and strict numbered BASIC (`FinalniDokument`).

* **BASIC & Assembler TAP Exporter & WAV Launcher:** Export BASIC (`BASIC_TAP.cs`) and multi-segment machine-code (`ASSEMBLER_TAP.cs`) programs to `.tap` files ready for real hardware or emulators, plus quick launching of `OraoWavCreator.exe` for `.wav` cassette archives.

* **Integrated ORAO Emulator (`EMULATOR/`):** Hosts `OraoEmulatorControl` directly inside the **ORAO EMULATOR** tab with automatic pause/resume on tab switching and one-click upload/execution of BASIC (with automatic YUSCII character conversion) and 6502 machine-code segments.

* **Image Importer:** Convert monochrome images into ORAO BASIC, 6502 Assembler, or Hexdump data (`IMAGE_TO_OBJECT_CODE.CS`, `IMAGE_TO_BASIC.cs`, `IMAGE_TO_ASSEMBLER.cs`, `IMAGE_TO_HEXDUMP.cs`) with optional line-array/byte-array encoding and compression, and send results straight to the emulator.

* **Sprite Designer:** Visually design sprites and export them directly to BASIC `DATA`/`SMOVE` routines, 6502 Assembler, or Hexdump (`SPRITE_TO_BASIC.cs`, `SPRITE_TO_ASSEMBLER.cs`, `SPRITE_TO_HEXDUMP.cs`).

* **Font Designer:** Create custom character sets (`Upper case`, `Lower case`, `Special char`) and export them to BASIC, Assembler, or Hexdump (`FONT_TO_BASIC.cs`, `FONT_TO_ASSEMBLER.cs`, `FONT_TO_HEXDUMP.cs`).

### 🗂 Project Structure

* **`ORAO BASKET.slnx` / `ORAO BASKET.csproj`**: Single-project Visual Studio XML solution and `.NET 10` (`net10.0-windows`) WinForms project with zero external parser dependencies and `AllowUnsafeBlocks` enabled for the integrated emulator.

* **`EMULATOR/`**: Integrated ORAO emulator components (`Controls/`, `Emulation/`, `IO/`) providing `OraoEmulatorControl`, 6502 CPU emulation, video rendering, audio, and tape loading directly inside **ORAO BASKET**.

* **`EPROM/`**: ORAO ROM images (`BAS12.ROM`, `BAS13.ROM`, `CRT12.ROM`, `CRT13.ROM`, `ORAO13.ROM`) required by the integrated emulator.

* **`Program.cs` & `MainForm.cs` / `MainForm.Designer.cs`**: Application entry point (registering `CodePagesEncodingProvider` for Windows-1250 support) and main tabbed workspace UI with embedded `OraoEmulatorControl`.

* **`DISASSEMBLER.cs`**: 6502 mnemonic, addressing-mode, operand, and syntax/semantic analyzer.

* **`BASIC_LINE_NUMERATOR.cs`**: Label-to-line-number processor for unnumbered BASIC programs.

* **`ORAO_BASIC_PARSER.cs`**: Standalone C# lexical and syntax analyzer for ORAO BASIC v.103 (ROM 13), providing dual-mode validation (`OsnovniDokument` and `FinalniDokument`).

* **`BASIC_TAP.cs` & `ASSEMBLER_TAP.cs`**: `.tap` binary format generators for BASIC (`'B'`) and Object Code (`'O'`) programs.

* **`IMAGE_TO_*` / `SPRITE_TO_*` / `FONT_TO_*`**: Converters from visual assets to BASIC, 6502 Assembler, and Hexdump formats.

* **`EXTERNAL TOOLS/` / `UPUTSTVO/` / `ORAO */`**: Bundled external WAV tool (`OraoWavCreator.exe`), documentation, and default workspace directories.

* **`LICENSE.txt`**: CC0 1.0 Universal Public Domain dedication.

### Getting Started

#### Prerequisites

* **.NET 10 SDK** (Windows Desktop / `net10.0-windows`) or Visual Studio 2022/2026 with `.NET 10` support.

#### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/periczeljkosmederevo/ORAO-BASKET.git
   ```

2. Open `ORAO BASKET.slnx` in Visual Studio (or build from the CLI with `dotnet build`).

3. Build and run the project (`F5`).

### Usage

1. Launch **ORAO BASKET** and choose a workspace tab:

   * **Assembler:** Write 6502 assembly with `:START ADDRESS:` / `:DATA:` / `:END DATA:` blocks and labels, validate syntax, generate a hexdump, export to `.assembler.tap`, or send directly to the embedded emulator.

   * **BASIC:** Write unnumbered BASIC with `:LABEL:` targets, auto-number lines, run **ORAO BASIC v.103 (ROM 13)** syntax check, export to `.basic.tap`, or use **Učitaj u Emulator** / **Učitaj i Pokreni u Emulatoru** to load or run directly in the emulator tab.

   * **Image Importer / Sprite Designer / Font Designer:** Import or draw graphics, generate BASIC, Assembler, or Hexdump code, and test directly in the emulator.

   * **ORAO Emulator:** Interact with the embedded **OraoEmulatorControl** (which automatically unpauses and focuses when active, and pauses when switching back to editor tabs).

### 🛣 Roadmap

* Replace `Split('.')[0]` filename handling in TAP export dialogs with extension-safe path handling (`Path.GetFileNameWithoutExtension`)

* Integrate direct in-IDE `.wav` cassette audio generation alongside `.tap` export

* Publish self-contained Windows release builds with bundled EPROM assets

### License

* This project is licensed under the [CC0-1.0 license (Public Domain)](https://www.google.com/search?q=https%3A%2F%2Fcreativecommons.org%2Fpublicdomain%2Fzero%2F1.0%2F) (see `LICENSE.txt` for details).

* Feel free to use, modify, and distribute the code without any restrictions.

### Support

For technical inquiries or administrative follow-ups, please contact:

* **Name:** Željko Perić

* **Email:** periczeljkosmederevo@yahoo.com
