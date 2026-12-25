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
        public readonly bool DoubleHeight;
        public readonly bool DoubleStrike;
        public readonly bool IsSpacer;

        public PrinterCell(
            char ch,
            bool bold,
            bool underline,
            bool italic,
            bool doubleWidth,
            bool condensed,
            bool doubleHeight = false,
            bool doubleStrike = false,
            bool isSpacer = false)
        {
            Character = ch;
            Bold = bold;
            Underline = underline;
            Italic = italic;
            DoubleWidth = doubleWidth;
            Condensed = condensed;
            DoubleHeight = doubleHeight;
            DoubleStrike = doubleStrike;
            IsSpacer = isSpacer;
        }
    }

    public sealed class PrinterGraphicSpan
    {
        /// <summary>Starting horizontal offset in character columns (0-based).</summary>
        public int StartColumn { get; }

        /// <summary>Graphic dots per character column: 6 = single (ESC K), 12 = double (ESC L / Y), 24 = quad (ESC Z).</summary>
        public int DotsPerCharColumn { get; }

        /// <summary>Raw 8-pin vertical slices (bit 7 = top pin, bit 0 = bottom pin).</summary>
        public byte[] Columns { get; }

        public PrinterGraphicSpan(int startColumn, int dotsPerCharColumn, byte[] columns)
        {
            StartColumn = startColumn;
            DotsPerCharColumn = dotsPerCharColumn;
            Columns = columns;
        }
    }

    public sealed class PrinterLine
    {
        public List<PrinterCell> Cells { get; } = new List<PrinterCell>();
        public Dictionary<int, List<PrinterCell>> Overstrikes { get; } = new Dictionary<int, List<PrinterCell>>();
        public List<PrinterGraphicSpan> Graphics { get; } = new List<PrinterGraphicSpan>();
        public bool IsPageBreak { get; set; }

        public bool HasDoubleHeight
        {
            get
            {
                for (int i = 0; i < Cells.Count; i++)
                {
                    if (Cells[i].DoubleHeight)
                        return true;
                }
                foreach (var list in Overstrikes.Values)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].DoubleHeight)
                            return true;
                    }
                }
                return false;
            }
        }

        public bool IsPureGraphics
        {
            get
            {
                if (Graphics.Count == 0 || IsPageBreak)
                    return false;
                for (int i = 0; i < Cells.Count; i++)
                {
                    if (!Cells[i].IsSpacer && Cells[i].Character != ' ')
                        return false;
                }
                foreach (var list in Overstrikes.Values)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (!list[i].IsSpacer && list[i].Character != ' ')
                            return false;
                    }
                }
                return true;
            }
        }
    }

    /// <summary>
    /// Full dot-matrix virtual printer emulation for PEL P-40 / P-80 connected to ORAO 102/103 RS-232.
    /// Hooks CRT13.ROM at PC=$E759 (before TXA overwrites A) when PTR 1 is active (bit 7 of RAM $0210 is set).
    /// Models physical cable connection (IsConnected), power switch (IsPoweredOn), and panel ON LINE toggle (IsOnline).
    /// Supports authentic PEL P-80 control/ESC codes including Double Height (ESC [), Double Width+Height (ESC \),
    /// Double Height/Width OFF (ESC 3), Emphasized/Bold (ESC E/F), and Double-Strike (ESC G/H).
    /// </summary>
    public sealed class VirtualPrinterEngine : IDisposable
    {
        private readonly object _sync = new object();
        private sealed class PrinterBuffer
        {
            public List<PrinterLine> Lines = new List<PrinterLine> { new PrinterLine() };
            public List<byte> RawBytes = new List<byte>();
            public long LastWriteUtcMs;
            public bool WasPrintingWhenPoweredOff;
            public int Col;
            public int LineOnPage;
            public int PageCount = 1;
            public bool Bold;
            public bool Underline;
            public bool Italic;
            public bool DoubleWidth;
            public bool DoubleHeight;
            public bool DoubleStrike;
            public bool Condensed;
            public EscState EscState = EscState.None;
            public int GfxDotsPerChar = 6;
            public int GfxExpectedCols;
            public int GfxStartCol;
            public List<byte> GfxBuffer = new List<byte>();
        }

        private readonly Dictionary<PrinterModel, PrinterBuffer> _buffers = new Dictionary<PrinterModel, PrinterBuffer>
        {
            [PrinterModel.P40] = new PrinterBuffer(),
            [PrinterModel.P80] = new PrinterBuffer()
        };

        private List<PrinterLine> _lines = new List<PrinterLine> { new PrinterLine() };
        private List<byte> _rawBytes = new List<byte>();
        private readonly PrinterSoundPlayer _sound = new PrinterSoundPlayer();

        private PrinterModel _model = PrinterModel.P80;
        private bool _yuAsciiEnabled = true;
        private bool _autoCrOnWrap = true;
        private long _lastWriteUtcMs;
        private bool _wasPrintingWhenPoweredOff;
        private bool _isConnected = false;
        private bool _isPoweredOn = false;
        private bool _isOnline = false;

        // Current cursor & page metrics
        private int _col;
        private int _linesPerPage = 66;
        private int _lineOnPage;
        private int _pageCount = 1;

        // PEL P-80 / ESC style state
        private bool _bold;
        private bool _underline;
        private bool _italic;
        private bool _doubleWidth;
        private bool _doubleHeight;
        private bool _doubleStrike;
        private bool _condensed;

        // ESC & ESC/P 8-pin bit-image parser
        private enum EscState
        {
            None,
            Esc,
            EscDash,
            EscW,
            EscBitImageMode,
            EscBitImageN1,
            EscBitImageN2,
            EscBitImageData
        }
        private EscState _escState = EscState.None;
        private int _gfxDotsPerChar = 6;
        private int _gfxExpectedCols;
        private int _gfxStartCol;
        private int _activeGfxSpanIndex = -1;
        private PrinterLine? _activeGfxLine;
        private List<byte> _gfxBuffer = new List<byte>();

        public VirtualPrinterEngine()
        {
            LoadCurrentBufferLocked();
        }

        public event Action? OutputChanged;
        public event Action? StateChanged;
        public event Action<bool>? PowerOnInitialized;
        public event Action<int>? FormFeedTriggered;

        /// <summary>
        /// Enables or disables procedural dot-matrix sound effects played via the PC audio output
        /// (completely independent of the ORAO beeper).
        /// </summary>
        public bool SoundEnabled
        {
            get => _sound.Enabled;
            set => _sound.Enabled = value;
        }

        public PrinterModel Model
        {
            get { lock (_sync) return _model; }
            set
            {
                lock (_sync)
                {
                    if (_model == value)
                        return;
                    SaveCurrentBufferLocked();
                    _model = value;
                    LoadCurrentBufferLocked();
                }
                OutputChanged?.Invoke();
                StateChanged?.Invoke();
            }
        }

        private void SaveCurrentBufferLocked()
        {
            var buf = _buffers[_model];
            buf.Lines = _lines;
            buf.RawBytes = _rawBytes;
            buf.LastWriteUtcMs = _lastWriteUtcMs;
            buf.WasPrintingWhenPoweredOff = _wasPrintingWhenPoweredOff;
            buf.Col = _col;
            buf.LineOnPage = _lineOnPage;
            buf.PageCount = _pageCount;
            buf.Bold = _bold;
            buf.Underline = _underline;
            buf.Italic = _italic;
            buf.DoubleWidth = _doubleWidth;
            buf.DoubleHeight = _doubleHeight;
            buf.DoubleStrike = _doubleStrike;
            buf.Condensed = _condensed;
            buf.EscState = _escState;
            buf.GfxDotsPerChar = _gfxDotsPerChar;
            buf.GfxExpectedCols = _gfxExpectedCols;
            buf.GfxStartCol = _gfxStartCol;
            buf.GfxBuffer = _gfxBuffer;
        }

        private void LoadCurrentBufferLocked()
        {
            if (!_buffers.TryGetValue(_model, out var buf))
            {
                buf = new PrinterBuffer();
                _buffers[_model] = buf;
            }
            _lines = buf.Lines;
            _rawBytes = buf.RawBytes;
            _lastWriteUtcMs = buf.LastWriteUtcMs;
            _wasPrintingWhenPoweredOff = buf.WasPrintingWhenPoweredOff;
            _col = buf.Col;
            _lineOnPage = buf.LineOnPage;
            _pageCount = buf.PageCount;
            _bold = buf.Bold;
            _underline = buf.Underline;
            _italic = buf.Italic;
            _doubleWidth = buf.DoubleWidth;
            _doubleHeight = buf.DoubleHeight;
            _doubleStrike = buf.DoubleStrike;
            _condensed = buf.Condensed;
            _escState = buf.EscState;
            _gfxDotsPerChar = buf.GfxDotsPerChar;
            _gfxExpectedCols = buf.GfxExpectedCols;
            _gfxStartCol = buf.GfxStartCol;
            _gfxBuffer = buf.GfxBuffer;
        }

        /// <summary>Nominalna brzina štampanja (SK 9/1986): P-40 = 40 z/s, P-80 = 100 z/s.</summary>
        public int MaxCharsPerSecond => _model == PrinterModel.P80 ? 100 : 40;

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
                bool turnedOn = false;
                bool feedNewPage = false;
                bool resumeInterrupted = false;
                lock (_sync)
                {
                    if (value && !_isConnected)
                        return;
                    changed = _isPoweredOn != value;
                    _isPoweredOn = value;
                    if (changed)
                    {
                        if (value)
                        {
                            _isOnline = true;
                            turnedOn = true;
                            if (_wasPrintingWhenPoweredOff)
                            {
                                resumeInterrupted = true;
                                _wasPrintingWhenPoweredOff = false;
                            }
                            else
                            {
                                feedNewPage = _rawBytes.Count == 0;
                            }
                        }
                        else
                        {
                            _wasPrintingWhenPoweredOff = _lastWriteUtcMs > 0
                                && (Environment.TickCount64 - _lastWriteUtcMs) < 1500;
                        }
                    }
                }
                if (changed)
                {
                    if (turnedOn && !resumeInterrupted)
                    {
                        _sound.PlayPowerOnInit(feedNewPage);
                        StateChanged?.Invoke();
                        PowerOnInitialized?.Invoke(feedNewPage);
                    }
                    else
                    {
                        StateChanged?.Invoke();
                    }
                }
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
        public int LinesRemainingOnPage { get { lock (_sync) return Math.Max(0, _linesPerPage - _lineOnPage); } }
        public bool HasContentOnCurrentPage
        {
            get
            {
                lock (_sync)
                {
                    if (_lineOnPage > 0 || _col > 0)
                        return true;
                    if (_lines.Count > 0)
                    {
                        var last = _lines[^1];
                        return last.Cells.Count > 0 || last.Graphics.Count > 0;
                    }
                    return false;
                }
            }
        }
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
                WriteByte(ShouldPassRaw8Bit() ? registerA : (byte)(registerA & 0x7F));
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
                WriteByte(ShouldPassRaw8Bit() ? registerA : (byte)(registerA & 0x7F));
                return true;
            }
            return false;
        }

        private bool ShouldPassRaw8Bit()
        {
            lock (_sync)
            {
                return _escState == EscState.EscBitImageMode
                    || _escState == EscState.EscBitImageN1
                    || _escState == EscState.EscBitImageN2
                    || _escState == EscState.EscBitImageData;
            }
        }

        public void Reset(bool clearPaper = true)
        {
            lock (_sync)
            {
                _bold = false;
                _underline = false;
                _italic = false;
                _doubleWidth = false;
                _doubleHeight = false;
                _doubleStrike = false;
                _condensed = false;
                _escState = EscState.None;
                _gfxExpectedCols = 0;
                _gfxBuffer.Clear();

                if (clearPaper)
                {
                    _lines.Clear();
                    _lines.Add(new PrinterLine());
                    _rawBytes.Clear();
                    _lastWriteUtcMs = 0;
                    _wasPrintingWhenPoweredOff = false;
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
            int formFeedLines = 0;
            lock (_sync)
            {
                _rawBytes.Add(b);
                _lastWriteUtcMs = Environment.TickCount64;

                if (_escState != EscState.None)
                {
                    changed = HandleEscByte(b);
                }
                else
                {
                    changed = HandleNormalByte(b, out formFeedLines);
                }
            }

            if (changed)
                OutputChanged?.Invoke();
            if (formFeedLines > 0)
                FormFeedTriggered?.Invoke(formFeedLines);
        }

        private bool HandleEscByte(byte b)
        {
            switch (_escState)
            {
                case EscState.Esc:
                    _escState = EscState.None;
                    switch ((char)b)
                    {
                        case '@': // Reset printer style
                            _bold = false;
                            _underline = false;
                            _italic = false;
                            _doubleWidth = false;
                            _doubleHeight = false;
                            _doubleStrike = false;
                            _condensed = false;
                            _col = 0;
                            break;
                        case 'E': // Emphasized (bold) ON
                            _bold = true;
                            break;
                        case 'F': // Emphasized (bold) OFF
                            _bold = false;
                            break;
                        case 'G': // Double-strike (phase-shifted) ON (PEL P-80)
                            _doubleStrike = true;
                            break;
                        case 'H': // Double-strike (phase-shifted) OFF (PEL P-80)
                            _doubleStrike = false;
                            break;
                        case '[': // Double height ON (PEL P-80: ESC [ / CHR$(27);CHR$(91))
                            _doubleHeight = true;
                            break;
                        case '\\': // Double width + double height ON (PEL P-80: ESC \ / CHR$(27);CHR$(92))
                            _doubleWidth = true;
                            _doubleHeight = true;
                            break;
                        case '3': // Double height / width+height OFF (PEL P-80: ESC 3 / CHR$(27);CHR$(51))
                            _doubleWidth = false;
                            _doubleHeight = false;
                            break;
                        case '4': // Italic ON
                            _italic = true;
                            break;
                        case '5': // Italic OFF
                            _italic = false;
                            break;
                        case '-': // Underline ON/OFF
                            _escState = EscState.EscDash;
                            break;
                        case 'W': // Double width ON/OFF (ESC/P)
                            _escState = EscState.EscW;
                            break;
                        case 'K': // 8-pin single-density bit-image (60 dpi, 6 dots/col)
                            BeginBitImage(6);
                            break;
                        case 'L': // 8-pin double-density bit-image (120 dpi, 12 dots/col)
                        case 'Y': // 8-pin high-speed double-density bit-image (120 dpi, 12 dots/col)
                            BeginBitImage(12);
                            break;
                        case 'Z': // 8-pin quadruple-density bit-image (240 dpi, 24 dots/col)
                            BeginBitImage(24);
                            break;
                        case '*': // General bit-image mode: ESC * m n1 n2 data...
                            _escState = EscState.EscBitImageMode;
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

                case EscState.EscBitImageMode:
                    _gfxDotsPerChar = b switch
                    {
                        1 or 2 or 4 => 12,
                        3 or 6 => 24,
                        _ => 6
                    };
                    _gfxBuffer.Clear();
                    _gfxStartCol = _col;
                    _escState = EscState.EscBitImageN1;
                    break;

                case EscState.EscBitImageN1:
                    _gfxExpectedCols = b;
                    _escState = EscState.EscBitImageN2;
                    break;

                case EscState.EscBitImageN2:
                    _gfxExpectedCols = Math.Clamp(_gfxExpectedCols + (b * 256), 0, 4096);
                    if (_gfxExpectedCols == 0)
                    {
                        _escState = EscState.None;
                    }
                    else
                    {
                        _escState = EscState.EscBitImageData;
                    }
                    break;

                case EscState.EscBitImageData:
                    _gfxBuffer.Add(b);
                    if ((_gfxBuffer.Count & 3) == 1 && b != 0)
                        _sound.PlayCharTick();
                    if (_gfxBuffer.Count >= _gfxExpectedCols)
                    {
                        CommitBitImageLocked();
                        _escState = EscState.None;
                        return true;
                    }
                    // Progressive head & dot update every char-column worth of slices (6/12/24)
                    if ((_gfxBuffer.Count % _gfxDotsPerChar) == 0)
                    {
                        FlushLiveBitImageLocked();
                        return true;
                    }
                    return false;
            }
            return _escState == EscState.None;
        }

        private void BeginBitImage(int dotsPerChar)
        {
            _gfxDotsPerChar = dotsPerChar;
            _gfxExpectedCols = 0;
            _gfxStartCol = _col;
            _activeGfxSpanIndex = -1;
            _activeGfxLine = null;
            _gfxBuffer.Clear();
            _escState = EscState.EscBitImageN1;
        }

        private void FlushLiveBitImageLocked()
        {
            if (_gfxBuffer.Count == 0)
                return;

            var line = _lines[^1];
            var span = new PrinterGraphicSpan(_gfxStartCol, _gfxDotsPerChar, _gfxBuffer.ToArray());
            if (_activeGfxLine == line && _activeGfxSpanIndex >= 0 && _activeGfxSpanIndex < line.Graphics.Count)
            {
                line.Graphics[_activeGfxSpanIndex] = span;
            }
            else
            {
                _activeGfxLine = line;
                _activeGfxSpanIndex = line.Graphics.Count;
                line.Graphics.Add(span);
            }

            int advanceCols = (_gfxBuffer.Count + _gfxDotsPerChar - 1) / _gfxDotsPerChar;
            int maxCols = GetActiveMaxColsLocked();
            _col = Math.Min(maxCols, _gfxStartCol + advanceCols);
        }

        private void CommitBitImageLocked()
        {
            if (_gfxBuffer.Count == 0)
                return;

            FlushLiveBitImageLocked();
            _activeGfxSpanIndex = -1;
            _activeGfxLine = null;
            _gfxBuffer.Clear();
            _gfxExpectedCols = 0;
        }

        private bool HandleNormalByte(byte b, out int formFeedLines)
        {
            formFeedLines = 0;
            switch (b)
            {
                case 0x1B: // ESC
                    _escState = EscState.Esc;
                    return false;

                case 0x0D: // CR (strogo hardverski: samo povratak glave na kolonu 0, bez pomeranja papira)
                    _col = 0;
                    _sound.PlayCarriageReturn();
                    return true;

                case 0x0A: // LF (strogo hardverski: samo pomak papira za 1 red nadole, kolona ostaje ista)
                    LineFeed();
                    return true;

                case 0x0C: // FF (Form Feed) - authentic mechanical behavior: always advance to next page
                    formFeedLines = InsertPageBreak(playFormFeedSound: false);
                    return true;

                case 0x09: // HT (Tab, 8-column stops)
                    int nextTab = ((_col / 8) + 1) * 8;
                    while (_col < nextTab && _col < GetActiveMaxColsLocked())
                        PutCharLocked(' ');
                    return true;

                case 0x08: // BS (Backspace) - authentic: moves print head left without erasing ink
                    if (_col > 0)
                        _col--;
                    return true;

                case 0x0F: // SI (Condensed on)
                    _condensed = true;
                    return false;

                case 0x12: // DC2 (Condensed off)
                    _condensed = false;
                    return false;

                case 0x0E: // SO (Double-width on until DC4 / ESC 3 / ESC @)
                    _doubleWidth = true;
                    return false;

                case 0x14: // DC4 (Double-width off)
                    _doubleWidth = false;
                    return false;

                case 0x07: // BEL
                    return false;
            }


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
                var cell = new PrinterCell(ch, _bold, _underline, _italic, _doubleWidth, _condensed, _doubleHeight, _doubleStrike);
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
                    if (_doubleWidth)
                        line.Cells.Add(new PrinterCell(' ', false, false, false, false, _condensed, isSpacer: true));
                }
                _col += widthUnits;
                if (ch != ' ')
                    _sound.PlayCharTick();
            }
        }

        private void LineFeed(bool playScrollSound = true)
        {
            // Authentic PEL P-80: CHR$(14) double-width persists across CR/LF until CHR$(20), ESC 3, or ESC @.
            // _col ostaje nepromenjen — samo se papir pomera za 1 red nadole.
            _lineOnPage++;
            _lines.Add(new PrinterLine());
            if (playScrollSound)
                _sound.PlayCarriageReturn();

            if (_lineOnPage >= _linesPerPage)
            {
                // Automatski prelaz preko perforacije u toku štampe: samo tihi prelaz reda, bez dugog Form Feed zvuka
                InsertPageBreak(playFormFeedSound: false);
            }
        }

        private void AdvanceLine()
        {
            _col = 0;
            _sound.PlayCarriageReturn();
            LineFeed(playScrollSound: false);
        }

        private int InsertPageBreak(bool playFormFeedSound = true)
        {
            _col = 0;
            int remaining = Math.Max(0, _linesPerPage - _lineOnPage);

            for (int i = 0; i < remaining; i++)
                _lines.Add(new PrinterLine());

            _lineOnPage = 0;
            _pageCount++;
            _lines.Add(new PrinterLine { IsPageBreak = true });
            _lines.Add(new PrinterLine());
            if (playFormFeedSound)
                _sound.PlayFormFeed();
            return remaining;
        }

        public void StartPaperScroll() => _sound.StartPaperScroll();
        public void StopPaperScroll() => _sound.StopPaperScroll();
        public void PlayScrollStep() => _sound.PlayScrollStep();
        public void PlayInitCharTicks() => _sound.PlayInitCharTicks();

        public void FormFeed()
        {
            int advanced;
            lock (_sync)
            {
                // Zvuk za svaki red pojedinačno pušta forma sinhrono sa animacijom skrola
                advanced = InsertPageBreak(playFormFeedSound: false);
            }
            OutputChanged?.Invoke();
            if (advanced > 0)
                FormFeedTriggered?.Invoke(advanced);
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
                    if (line.Graphics.Count > 0)
                        lineCopy.Graphics.AddRange(line.Graphics);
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
                    {
                        if (!cell.IsSpacer)
                            sb.Append(cell.Character);
                    }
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

        public void Dispose()
        {
            _sound.Dispose();
        }
    }
}