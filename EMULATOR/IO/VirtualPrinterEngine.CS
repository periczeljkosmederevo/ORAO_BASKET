using System;
using System.Collections.Generic;
using System.Text;

namespace ORAO_BASKET.EMULATOR.IO
{
    public enum PrinterModel
    {
        P40 = 40,
        P80 = 80
    }

    public readonly struct PrinterCell
    {
        public readonly char Character;
        public readonly bool Bold;
        public readonly bool Underline;
        public readonly bool Italic;
        public readonly bool DoubleWidth;
        public readonly bool Condensed;

        public PrinterCell(char ch, bool bold, bool underline, bool italic, bool doubleWidth, bool condensed)
        {
            Character = ch;
            Bold = bold;
            Underline = underline;
            Italic = italic;
            DoubleWidth = doubleWidth;
            Condensed = condensed;
        }
    }

    public sealed class PrinterLine
    {
        public List<PrinterCell> Cells { get; } = new List<PrinterCell>();
        public Dictionary<int, List<PrinterCell>> Overstrikes { get; } = new Dictionary<int, List<PrinterCell>>();
        public bool IsPageBreak { get; set; }
    }

    /// <summary>
    /// Full dot-matrix virtual printer emulation for PEL P-40 / P-80 connected to ORAO 102/103 RS-232.
    /// Hooks CRT13.ROM at PC=$E759 (before TXA overwrites A) when PTR 1 is active (bit 7 of RAM $0210 is set).
    /// Models physical cable connection (IsConnected), power switch (IsPoweredOn), and panel ON LINE toggle (IsOnline).
    /// </summary>
    public sealed class VirtualPrinterEngine
    {
        private readonly object _sync = new object();
        private readonly List<PrinterLine> _lines = new List<PrinterLine> { new PrinterLine() };
        private readonly List<byte> _rawBytes = new List<byte>();

        private PrinterModel _model = PrinterModel.P80;
        private bool _yuAsciiEnabled = true;
        private bool _autoCrOnWrap = true;
        private bool _lastWasCr;
        private bool _isConnected = false;
        private bool _isPoweredOn = false;
        private bool _isOnline = false;

        // Current cursor & page metrics
        private int _col;
        private int _linesPerPage = 66;
        private int _lineOnPage;
        private int _pageCount = 1;

        // ESC/P style state
        private bool _bold;
        private bool _underline;
        private bool _italic;
        private bool _doubleWidth;
        private bool _condensed;

        // Simple ESC sequence parser
        private enum EscState { None, Esc, EscDash, EscW }
        private EscState _escState = EscState.None;

        public event Action? OutputChanged;
        public event Action? StateChanged;

        public PrinterModel Model
        {
            get { lock (_sync) return _model; }
            set
            {
                lock (_sync)
                {
                    if (_model == value)
                        return;
                    _model = value;
                }
                OutputChanged?.Invoke();
                StateChanged?.Invoke();
            }
        }

        public bool YuAsciiEnabled
        {
            get { lock (_sync) return _yuAsciiEnabled; }
            set
            {
                lock (_sync)
                    _yuAsciiEnabled = value;
                OutputChanged?.Invoke();
            }
        }

        /// <summary>
        /// Physical RS-232 cable connection (controlled from Settings -> Components -> Printer).
        /// Disconnecting automatically powers the printer off.
        /// </summary>
        public bool IsConnected
        {
            get { lock (_sync) return _isConnected; }
            set
            {
                bool changed;
                lock (_sync)
                {
                    changed = _isConnected != value;
                    _isConnected = value;
                    if (!value)
                        _isPoweredOn = false;
                }
                if (changed)
                    StateChanged?.Invoke();
            }
        }

        /// <summary>
        /// Mains power switch (controlled from the ON/OFF button on the emulator bar).
        /// Powering on sets the printer to ON LINE by default.
        /// </summary>
        public bool IsPoweredOn
        {
            get { lock (_sync) return _isPoweredOn; }
            set
            {
                bool changed;
                lock (_sync)
                {
                    if (value && !_isConnected)
                        return;
                    changed = _isPoweredOn != value;
                    _isPoweredOn = value;
                    if (value)
                        _isOnline = true;
                }
                if (changed)
                    StateChanged?.Invoke();
            }
        }

        /// <summary>
        /// Front-panel ON LINE / OFF LINE button (controlled from VirtualPrinterForm).
        /// Independent of closing the preview window.
        /// </summary>
        public bool IsOnline
        {
            get { lock (_sync) return _isOnline; }
            set
            {
                bool changed;
                lock (_sync)
                {
                    changed = _isOnline != value;
                    _isOnline = value;
                }
                if (changed)
                    StateChanged?.Invoke();
            }
        }

        public int MaxColumns
        {
            get
            {
                lock (_sync)
                {
                    int baseCols = (int)_model;
                    if (_condensed)
                        return baseCols == 80 ? 132 : 66;
                    return baseCols;
                }
            }
        }

        public int CurrentColumn { get { lock (_sync) return _col; } }
        public int CurrentLineCount { get { lock (_sync) return _lines.Count; } }
        public int CurrentPageCount { get { lock (_sync) return _pageCount; } }
        public int TotalBytesReceived { get { lock (_sync) return _rawBytes.Count; } }

        /// <summary>
        /// Ready/CTS bit for ORAO 103 address $8000 (bit 7 = 1 means printer is ready).
        /// Checked by CRT13.ROM at $E75B and CRT12.ROM at $EEEE (BIT $8000 / BPL).
        /// </summary>
        public bool IsReadyForHandshake => IsConnected && IsPoweredOn && IsOnline;

        /// <summary>
        /// Call from CPU step loop BEFORE executing opcode at PC.
        /// For CRT13.ROM / ORAO13.ROM: intercepts $E759 (PHA) when PTR 1 (RAM $0210 bit 7 == 1).
        /// </summary>
        public bool TryInterceptOrao13(ushort pc, byte registerA, byte ram0210)
        {
            if (!IsReadyForHandshake)
                return false;

            if (pc == 0xE759 && (ram0210 & 0x80) != 0)
            {
                WriteByte((byte)(registerA & 0x7F));
                return true;
            }
            return false;
        }

        /// <summary>
        /// Call from CPU step loop BEFORE executing opcode at PC.
        /// For CRT12.ROM (ORAO 102): intercepts $EEE9 (PHA) when printer is enabled via CTRL+B/CTRL+R/F2 (RAM $0210 bit 7 == 1).
        /// </summary>
        public bool TryInterceptOrao12(ushort pc, byte registerA, byte ram0210)
        {
            if (!IsReadyForHandshake)
                return false;

            if (pc == 0xEEE9 && (ram0210 & 0x80) != 0)
            {
                WriteByte((byte)(registerA & 0x7F));
                return true;
            }
            return false;
        }

        public void Reset(bool clearPaper = true)
        {
            lock (_sync)
            {
                _bold = false;
                _underline = false;
                _italic = false;
                _doubleWidth = false;
                _condensed = false;
                _escState = EscState.None;
                _lastWasCr = false;

                if (clearPaper)
                {
                    _lines.Clear();
                    _lines.Add(new PrinterLine());
                    _rawBytes.Clear();
                    _col = 0;
                    _lineOnPage = 0;
                    _pageCount = 1;
                }
            }
            OutputChanged?.Invoke();
        }

        public void WriteByte(byte b)
        {
            bool changed = false;
            lock (_sync)
            {
                _rawBytes.Add(b);

                if (_escState != EscState.None)
                {
                    HandleEscByte(b);
                    changed = true;
                }
                else
                {
                    changed = HandleNormalByte(b);
                }
            }

            if (changed)
                OutputChanged?.Invoke();
        }

        private void HandleEscByte(byte b)
        {
            switch (_escState)
            {
                case EscState.Esc:
                    _escState = EscState.None;
                    switch ((char)b)
                    {
                        case '@':
                            _bold = false;
                            _underline = false;
                            _italic = false;
                            _doubleWidth = false;
                            _condensed = false;
                            _col = 0;
                            break;
                        case 'E':
                            _bold = true;
                            break;
                        case 'F':
                            _bold = false;
                            break;
                        case '4':
                            _italic = true;
                            break;
                        case '5':
                            _italic = false;
                            break;
                        case '-':
                            _escState = EscState.EscDash;
                            break;
                        case 'W':
                            _escState = EscState.EscW;
                            break;
                    }
                    break;

                case EscState.EscDash:
                    _underline = b == 1 || b == (byte)'1';
                    _escState = EscState.None;
                    break;

                case EscState.EscW:
                    _doubleWidth = b == 1 || b == (byte)'1';
                    _escState = EscState.None;
                    break;
            }
        }

        private bool HandleNormalByte(byte b)
        {
            switch (b)
            {
                case 0x1B: // ESC
                    _escState = EscState.Esc;
                    return false;

                case 0x0D: // CR
                    AdvanceLine();
                    _lastWasCr = true;
                    return true;

                case 0x0A: // LF
                    if (!_lastWasCr)
                        AdvanceLine();
                    _lastWasCr = false;
                    return true;

                case 0x0C: // FF (Form Feed) - authentic mechanical behavior: always advance to next page
                    _lastWasCr = false;
                    InsertPageBreak();
                    return true;

                case 0x09: // HT (Tab, 8-column stops)
                    _lastWasCr = false;
                    int nextTab = ((_col / 8) + 1) * 8;
                    while (_col < nextTab && _col < GetActiveMaxColsLocked())
                        PutCharLocked(' ');
                    return true;

                case 0x08: // BS (Backspace) - authentic: moves print head left without erasing ink
                    _lastWasCr = false;
                    if (_col > 0)
                        _col--;
                    return true;

                case 0x0F: // SI (Condensed on)
                    _condensed = true;
                    return false;

                case 0x12: // DC2 (Condensed off)
                    _condensed = false;
                    return false;

                case 0x0E: // SO (Double-width on for current line)
                    _doubleWidth = true;
                    return false;

                case 0x14: // DC4 (Double-width off)
                    _doubleWidth = false;
                    return false;

                case 0x07: // BEL
                    return false;
            }

            _lastWasCr = false;

            if (b >= 0x20 && (b <= 0x7E || (b == 0x7F && _yuAsciiEnabled)))
            {
                char ch = _yuAsciiEnabled ? MapYuAscii((char)b) : (char)b;
                PutCharLocked(ch);
                return true;
            }

            return false;
        }

        private int GetActiveMaxColsLocked()
        {
            int baseCols = (int)_model;
            if (_condensed)
                return baseCols == 80 ? 132 : 66;
            return baseCols;
        }

        private void PutCharLocked(char ch)
        {
            int widthUnits = _doubleWidth ? 2 : 1;
            int maxCols = GetActiveMaxColsLocked();

            if (_col + widthUnits > maxCols && _autoCrOnWrap)
                AdvanceLine();

            if (_col + widthUnits <= maxCols)
            {
                var line = _lines[^1];
                var cell = new PrinterCell(ch, _bold, _underline, _italic, _doubleWidth, _condensed);
                if (_col < line.Cells.Count)
                {
                    if (!line.Overstrikes.TryGetValue(_col, out var list))
                    {
                        list = new List<PrinterCell>();
                        line.Overstrikes[_col] = list;
                    }
                    list.Add(cell);
                }
                else
                {
                    while (line.Cells.Count < _col)
                        line.Cells.Add(new PrinterCell(' ', false, false, false, false, _condensed));
                    line.Cells.Add(cell);
                }
                _col += widthUnits;
            }
        }

        private void AdvanceLine()
        {
            _doubleWidth = false;
            _col = 0;
            _lineOnPage++;
            _lines.Add(new PrinterLine());

            if (_lineOnPage >= _linesPerPage)
            {
                InsertPageBreak();
            }
        }

        private void InsertPageBreak()
        {
            _doubleWidth = false;
            _col = 0;
            _lineOnPage = 0;
            _pageCount++;
            _lines.Add(new PrinterLine { IsPageBreak = true });
            _lines.Add(new PrinterLine());
        }

        public void FormFeed()
        {
            lock (_sync)
            {
                InsertPageBreak();
            }
            OutputChanged?.Invoke();
        }

        public List<PrinterLine> GetSnapshotLines()
        {
            lock (_sync)
            {
                var copy = new List<PrinterLine>(_lines.Count);
                foreach (var line in _lines)
                {
                    var lineCopy = new PrinterLine { IsPageBreak = line.IsPageBreak };
                    lineCopy.Cells.AddRange(line.Cells);
                    foreach (var kv in line.Overstrikes)
                        lineCopy.Overstrikes[kv.Key] = new List<PrinterCell>(kv.Value);
                    copy.Add(lineCopy);
                }
                return copy;
            }
        }

        public string GetPlainText()
        {
            lock (_sync)
            {
                var sb = new StringBuilder();
                foreach (var line in _lines)
                {
                    if (line.IsPageBreak)
                    {
                        sb.AppendLine("\f");
                        continue;
                    }
                    foreach (var cell in line.Cells)
                        sb.Append(cell.Character);
                    sb.AppendLine();
                }
                return sb.ToString();
            }
        }

        private static char MapYuAscii(char c) => c switch
        {
            '[' => 'Č',
            '\\' => 'Ć',
            ']' => 'Đ',
            '^' => 'Š',
            '_' => 'Ž',
            '`' => '^',
            '{' => 'č',
            '|' => 'ć',
            '}' => 'đ',
            '~' => 'š',
            '\u007F' => 'ž',
            _ => c
        };
    }
}