/******************************************************************************
 * Class name    : ORAO CODE EDITOR                                           *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko used Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 12.12.2026                                                 *
 *                                                                            *
 * Class Description : Univerzalna WinForms kontrola za uređivanje koda:      *
 *                     - Automatsko numerisanje linija i isticanje aktivne    *
 *                     - Višestepena Undo/Redo istorija (Ctrl+Z / Ctrl+Y)     *
 *                     - Podesivo bojenje sintakse:                           *
 *                       * ORAO BASIC ROM 13 putem ParseMode                  *
 *                       * ORAO MOS 6502 Assembler putem                      *
 *                         ConfigureOraoAssembler(...)                        *
 *                       * Prilagođene ključne reči, komentari i validator    *
 *                     - Opciona provera sintakse uživo putem ParseMode       *
 *                       ili delegata SyntaxValidator uz crveno isticanje     *
 *                       grešaka, opise na margini i statusnu traku           *
 *                     - Lepljenje isključivo kao običan tekst                *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  1.7.2018  , Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to its main purpose, this program is licensed              *
 * under the terms of 'Free Software' license agreement.                *
 *                                                                      *
 * If You do not know what those terms apply to                         *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************/
/************************************
 * List Of Revisions                *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.HELPERS;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace ORAO_BASKET.CORE.EDITOR
{
    public class OraoCodeEditor : UserControl
    {
        private readonly record struct EditorSnapshot(string Text, int SelectionStart, int SelectionLength);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref POINT lParam);

        private const int WM_SETREDRAW = 0x000B;
        private const int EM_GETSCROLLPOS = 0x04DD;
        private const int EM_SETSCROLLPOS = 0x04DE;
        private const int SoftTabWidth = 4;

        private sealed class LineNumberGutter : Control
        {
            public LineNumberGutter()
            {
                SetStyle(
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.UserPaint,
                    true);
            }
        }

        private sealed class InnerRichTextBox : RichTextBox
        {
            public event EventHandler? ScrolledOrChanged;

            private const int WM_VSCROLL = 0x0115;
            private const int WM_HSCROLL = 0x0114;
            private const int WM_MOUSEWHEEL = 0x020A;
            private const int WM_KEYDOWN = 0x0100;
            private const int WM_PASTE = 0x0302;

            public Func<bool>? HandlePasteOverride;

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_PASTE && HandlePasteOverride != null && HandlePasteOverride())
                {
                    return;
                }

                base.WndProc(ref m);

                if (m.Msg == WM_VSCROLL || m.Msg == WM_HSCROLL || m.Msg == WM_MOUSEWHEEL || m.Msg == WM_KEYDOWN)
                {
                    ScrolledOrChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private static readonly string[] OraoBasicKeywords =
        {
            // Standardne BAS13.ROM ključne reči i funkcije
            "END", "FOR", "NEXT", "DATA", "INPUT", "DIM", "READ", "DDT", "LET",
            "GOTO", "GO", "RUN", "IF", "RESTORE", "GOSUB", "RETURN", "REM",
            "STOP", "ON", "DRAW", "WAIT", "LOAD", "SAVE", "DEF", "POKE", "PRINT",
            "CONT", "LIST", "CLEAR", "GET", "NEW", "TAB", "TO", "FN", "SPC",
            "THEN", "NOT", "STEP", "AND", "OR", "SGN", "INT", "ABS", "USR",
            "FRE", "POS", "SQR", "RND", "LOG", "EXP", "COS", "SIN", "TAN", "ATN",
            "PEEK", "LEN", "STR$", "VAL", "ASC", "CHR$", "LEFT$", "RIGHT$", "MID$",
            // Proširene CRT13.ROM ključne reči i funkcije
            "MODE", "MOVE", "EXIT", "LNK", "LETTER", "DMEM", "LMEM", "INKEY",
            "OPENW", "WRITE", "CLOSEW", "OPENG", "CLOSEG", "SOUND", "CLS", "VDU",
            "RATE", "CUR", "TGAP", "SCREEN$", "DOT", "CRT", "INV", "SMOVE",
            "CIR", "PLOT", "PTR", "DOSI", "DOS", "COMM", "ATEOF", "TAPE",
            "DISK", "CHAR"
        };

        public static readonly string[] Orao6502Mnemonics =
        {
            "ADC", "AND", "ASL", "BCC", "BCS", "BEQ", "BIT", "BMI",
            "BNE", "BPL", "BRK", "BVC", "BVS", "CLC", "CLD", "CLI",
            "CLV", "CMP", "CPX", "CPY", "DEC", "DEX", "DEY", "EOR",
            "INC", "INX", "INY", "JMP", "JSR", "LDA", "LDX", "LDY",
            "LSR", "NOP", "ORA", "PHA", "PHP", "PLA", "PLP", "ROL",
            "ROR", "RTI", "RTS", "SBC", "SEC", "SED", "SEI", "STA",
            "STX", "STY", "TAX", "TAY", "TSX", "TXA", "TXS", "TYA"
        };

        private static readonly Color ColorDefault = Color.Black;
        private static readonly Color ColorKeyword = Color.FromArgb(0, 70, 185);
        private static readonly Color ColorComment = Color.FromArgb(0, 128, 0);
        private static readonly Color ColorLabel = Color.FromArgb(148, 40, 168);
        private static readonly Color ColorString = Color.FromArgb(163, 21, 21);
        private static readonly Color ColorNumber = Color.FromArgb(9, 134, 88);
        private static readonly Color ColorHexValue = Color.FromArgb(0, 128, 160);
        private static readonly Color ColorAddressing = Color.FromArgb(184, 92, 0);
        private static readonly Color ColorErrorLineBg = Color.FromArgb(255, 224, 224);
        private static readonly Color ColorWarningLineBg = Color.FromArgb(255, 246, 214);

        private const int MaxUndoSteps = 250;
        private static readonly TimeSpan TypingGroupWindow = TimeSpan.FromMilliseconds(550);

        private readonly LineNumberGutter _gutter;
        private readonly InnerRichTextBox _editor;
        private readonly Panel _statusPanel;
        private readonly Label _statusLabel;
        private readonly ToolTip _gutterToolTip;
        private readonly ToolTip _codeToolTip;
        private readonly System.Windows.Forms.Timer _syntaxTimer;
        private readonly ORAO_BASIC_PARSER _syntaxParser = new();

        private readonly HashSet<string> _keywords = new(StringComparer.OrdinalIgnoreCase);
        private string[] _sortedKeywords = [];
        private readonly List<EditorSnapshot> _undoStack = new();
        private readonly List<EditorSnapshot> _redoStack = new();
        private readonly Dictionary<int, string> _lineErrors = new();
        private readonly Dictionary<int, string> _lineWarnings = new();
        private bool _enableLineLengthCheck;
        private int _maxLineLength = 72;
        private bool _treatLongLineAsWarning;

        private EditorSnapshot _lastCommittedSnapshot = new(string.Empty, 0, 0);
        private DateTime _lastEditTimestamp = DateTime.MinValue;
        private bool _isRestoringSnapshot;
        private bool _isApplyingFormatting;
        private bool _showStatusBar = true;
        private bool _enableSyntaxHighlighting = true;
        private bool _enableLiveSyntaxCheck = true;
        private bool _showHelpTooltips = true;
        private bool _hasCustomKeywords;
        private bool _highlightLabels;
        private bool _allowSpacesInLabels;
        private bool _highlightPrefixedNumbers;
        private string _commentPrefix = string.Empty;
        private string _lineCommentKeyword = string.Empty;
        private BasicParseMode? _parseMode;
        private Func<string, Dictionary<int, string>>? _syntaxValidator;
        private Func<string, CancellationToken, AssemblerAnalysisSnapshot>? _liveAssemblerAnalyzer;
        private Func<int, string, string?>? _symbolTooltipProvider;
        private AssemblerAnalysisSnapshot? _lastAnalysisSnapshot;
        private CancellationTokenSource? _liveAnalysisCts;
        private int _liveAnalysisGeneration;
        private bool _isDisposing;
        private ScrollBars _scrollBars = ScrollBars.Both;
        private int _lastHoverLine = -1;
        private int _lastHelpLine = -1;
        private string _lastHelpToken = string.Empty;

        public new event KeyEventHandler? KeyDown;
        public new event KeyPressEventHandler? KeyPress;

        public OraoCodeEditor()
        {
            SuspendLayout();

            _gutterToolTip = new ToolTip();
            _codeToolTip = new ToolTip
            {
                InitialDelay = 450,
                ReshowDelay = 200,
                AutoPopDelay = 12000,
                ShowAlways = true
            };

            _syntaxTimer = new System.Windows.Forms.Timer
            {
                Interval = 420
            };
            _syntaxTimer.Tick += SyntaxTimer_Tick;

            _gutter = new LineNumberGutter
            {
                Dock = DockStyle.Left,
                Width = 52,
                BackColor = Color.FromArgb(20, 56, 128),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            _gutter.Paint += Gutter_Paint;
            _gutter.MouseDown += Gutter_MouseDown;
            _gutter.MouseMove += Gutter_MouseMove;
            _gutter.MouseLeave += (_, _) =>
            {
                _lastHoverLine = -1;
                _gutterToolTip.Hide(_gutter);
            };

            _editor = new InnerRichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                WordWrap = false,
                AcceptsTab = true,
                DetectUrls = false,
                HideSelection = false,
                ScrollBars = RichTextBoxScrollBars.Both,
                Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204),
                BackColor = Color.White,
                ForeColor = ColorDefault
            };
            _editor.HandlePasteOverride = PastePlainText;
            _editor.TextChanged += Editor_TextChanged;
            _editor.SelectionChanged += Editor_SelectionChanged;
            _editor.VScroll += (_, _) => _gutter.Invalidate();
            _editor.HScroll += (_, _) => _gutter.Invalidate();
            _editor.Resize += (_, _) => _gutter.Invalidate();
            _editor.ScrolledOrChanged += (_, _) => _gutter.Invalidate();
            _editor.KeyDown += Editor_KeyDown;
            _editor.KeyPress += Editor_KeyPress;
            _editor.MouseMove += Editor_MouseMove;
            _editor.MouseLeave += (_, _) => HideCodeToolTip();

            _statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                BackColor = Color.FromArgb(240, 242, 247)
            };
            _statusPanel.Paint += StatusPanel_Paint;

            _statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoEllipsis = true,
                Text = "Linija: 1 / 1    Kolona: 1"
            };
            _statusPanel.Controls.Add(_statusLabel);

            Controls.Add(_editor);
            Controls.Add(_gutter);
            Controls.Add(_statusPanel);

            BorderStyle = BorderStyle.FixedSingle;
            ResumeLayout(false);

            UpdateGutterWidth();
            LOCALIZATION_HELPER.LanguageChanged += OnEditorLanguageChanged;
            UpdateStatusBar();
        }

        public OraoCodeEditor(BasicParseMode parseMode) : this()
        {
            ParseMode = parseMode;
        }

        public OraoCodeEditor(
            IEnumerable<string> keywords,
            Func<string, Dictionary<int, string>>? syntaxValidator = null,
            string commentPrefix = "") : this()
        {
            SetKeywords(keywords);
            _commentPrefix = commentPrefix ?? string.Empty;
            _syntaxValidator = syntaxValidator;
            ApplyFullDocumentFormattingAndValidation();
            UpdateStatusBar();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _isDisposing = true;
                _liveAnalysisCts?.Cancel();
                _liveAnalysisCts?.Dispose();
                _liveAnalysisCts = null;
                LOCALIZATION_HELPER.LanguageChanged -= OnEditorLanguageChanged;
                _syntaxTimer.Dispose();
                _gutterToolTip.Dispose();
                _codeToolTip.Dispose();
            }
            base.Dispose(disposing);
        }

        private void OnEditorLanguageChanged()
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnEditorLanguageChanged));
                return;
            }
            UpdateStatusBar();
        }

        #region Designer-compatible & universal configuration properties

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => _editor.Text.Replace("\n", Environment.NewLine).Replace("\r\r\n", "\r\n");
            set
            {
                _isRestoringSnapshot = true;
                try
                {
                    _editor.Text = value ?? string.Empty;
                    ApplyFullDocumentFormattingAndValidation();
                    ResetUndoHistory();
                }
                finally
                {
                    _isRestoringSnapshot = false;
                }

                UpdateGutterWidth();
                _gutter.Invalidate();
                UpdateStatusBar();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] Lines
        {
            get => _editor.Lines;
            set
            {
                _isRestoringSnapshot = true;
                try
                {
                    _editor.Lines = value ?? Array.Empty<string>();
                    ApplyFullDocumentFormattingAndValidation();
                    ResetUndoHistory();
                }
                finally
                {
                    _isRestoringSnapshot = false;
                }

                UpdateGutterWidth();
                _gutter.Invalidate();
                UpdateStatusBar();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionStart
        {
            get => _editor.SelectionStart;
            set => _editor.SelectionStart = Math.Clamp(value, 0, _editor.TextLength);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionLength
        {
            get => _editor.SelectionLength;
            set => _editor.SelectionLength = Math.Max(0, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get => _editor.ReadOnly;
            set => _editor.ReadOnly = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool AcceptsTab
        {
            get => _editor.AcceptsTab;
            set => _editor.AcceptsTab = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool AcceptsReturn { get; set; } = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool Multiline { get; set; } = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool WordWrap
        {
            get => _editor.WordWrap;
            set => _editor.WordWrap = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(int.MaxValue)]
        public int MaxLength
        {
            get => _editor.MaxLength;
            set => _editor.MaxLength = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public override bool AllowDrop
        {
            get => _editor.AllowDrop;
            set
            {
                base.AllowDrop = value;
                _editor.AllowDrop = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(ScrollBars.Both)]
        public ScrollBars ScrollBars
        {
            get => _scrollBars;
            set
            {
                _scrollBars = value;
                _editor.ScrollBars = value switch
                {
                    ScrollBars.None => RichTextBoxScrollBars.None,
                    ScrollBars.Horizontal => RichTextBoxScrollBars.Horizontal,
                    ScrollBars.Vertical => RichTextBoxScrollBars.Vertical,
                    _ => RichTextBoxScrollBars.Both
                };
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Font Font
        {
            get => _editor.Font;
            set
            {
                if (value == null)
                    return;
                base.Font = value;
                _editor.Font = value;
                ApplyFullDocumentFormattingAndValidation();
                UpdateGutterWidth();
                _gutter.Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override ContextMenuStrip? ContextMenuStrip
        {
            get => _editor.ContextMenuStrip;
            set
            {
                base.ContextMenuStrip = value;
                _editor.ContextMenuStrip = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowStatusBar
        {
            get => _showStatusBar;
            set
            {
                _showStatusBar = value;
                _statusPanel.Visible = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool EnableSyntaxHighlighting
        {
            get => _enableSyntaxHighlighting;
            set
            {
                _enableSyntaxHighlighting = value;
                ApplyFullDocumentFormattingAndValidation();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool EnableLiveSyntaxCheck
        {
            get => _enableLiveSyntaxCheck;
            set
            {
                _enableLiveSyntaxCheck = value;
                if (!value)
                {
                    _lineErrors.Clear();
                    _lineWarnings.Clear();
                    ApplyFullDocumentFormattingAndValidation();
                    UpdateStatusBar();
                }
                else
                {
                    RunLiveSyntaxCheck();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EnableLineLengthCheck
        {
            get => _enableLineLengthCheck;
            set
            {
                if (_enableLineLengthCheck == value)
                    return;
                _enableLineLengthCheck = value;
                RunLiveSyntaxCheck();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MaxLineLength
        {
            get => _maxLineLength;
            set
            {
                int clamped = Math.Max(0, value);
                if (_maxLineLength == clamped)
                    return;
                _maxLineLength = clamped;
                RunLiveSyntaxCheck();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool TreatLongLineAsWarning
        {
            get => _treatLongLineAsWarning;
            set
            {
                if (_treatLongLineAsWarning == value)
                    return;
                _treatLongLineAsWarning = value;
                RunLiveSyntaxCheck();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowHelpTooltips
        {
            get => _showHelpTooltips;
            set
            {
                _showHelpTooltips = value;
                if (!value)
                {
                    HideCodeToolTip();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(null)]
        public BasicParseMode? ParseMode
        {
            get => _parseMode;
            set
            {
                _parseMode = value;

                if (value.HasValue)
                {
                    if (!_hasCustomKeywords)
                    {
                        LoadKeywordsInternal(OraoBasicKeywords);
                    }
                    if (string.IsNullOrEmpty(_lineCommentKeyword))
                    {
                        _lineCommentKeyword = "REM";
                    }
                    _highlightLabels = true;
                    _allowSpacesInLabels = false;
                    _highlightPrefixedNumbers = false;
                }
                else
                {
                    if (!_hasCustomKeywords)
                    {
                        _keywords.Clear();
                    }
                    if (_lineCommentKeyword == "REM")
                    {
                        _lineCommentKeyword = string.Empty;
                    }
                    _highlightLabels = false;
                }

                ApplyFullDocumentFormattingAndValidation();
                _gutter.Invalidate();
                UpdateStatusBar();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string CommentPrefix
        {
            get => _commentPrefix;
            set
            {
                _commentPrefix = value ?? string.Empty;
                ApplyFullDocumentFormattingAndValidation();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string LineCommentKeyword
        {
            get => _lineCommentKeyword;
            set
            {
                _lineCommentKeyword = value ?? string.Empty;
                ApplyFullDocumentFormattingAndValidation();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool HighlightLabels
        {
            get => _highlightLabels;
            set
            {
                _highlightLabels = value;
                ApplyFullDocumentFormattingAndValidation();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool HighlightPrefixedNumbers
        {
            get => _highlightPrefixedNumbers;
            set
            {
                _highlightPrefixedNumbers = value;
                ApplyFullDocumentFormattingAndValidation();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<string, Dictionary<int, string>>? SyntaxValidator
        {
            get => _syntaxValidator;
            set
            {
                _syntaxValidator = value;
                ApplyFullDocumentFormattingAndValidation();
                _gutter.Invalidate();
                UpdateStatusBar();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GutterBackColor
        {
            get => _gutter.BackColor;
            set
            {
                _gutter.BackColor = value;
                _gutter.Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GutterForeColor
        {
            get => _gutter.ForeColor;
            set
            {
                _gutter.ForeColor = value;
                _gutter.Invalidate();
            }
        }

        [Browsable(false)]
        public bool CanUndo => _undoStack.Count > 0;

        [Browsable(false)]
        public bool CanRedo => _redoStack.Count > 0;

        public void ConfigureOraoBasic(BasicParseMode mode, Func<string, Dictionary<int, string>>? syntaxValidator = null)
        {
            _enableSyntaxHighlighting = true;
            _hasCustomKeywords = false;
            _commentPrefix = string.Empty;
            _lineCommentKeyword = "REM";
            _highlightLabels = true;
            _allowSpacesInLabels = false;
            _highlightPrefixedNumbers = false;
            _syntaxValidator = syntaxValidator;
            LoadKeywordsInternal(OraoBasicKeywords);
            _parseMode = mode;

            ApplyFullDocumentFormattingAndValidation();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<string, CancellationToken, AssemblerAnalysisSnapshot>? LiveAssemblerAnalyzer
        {
            get => _liveAssemblerAnalyzer;
            set => _liveAssemblerAnalyzer = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<int, string, string?>? SymbolTooltipProvider
        {
            get => _symbolTooltipProvider;
            set => _symbolTooltipProvider = value;
        }

        public AssemblerAnalysisSnapshot? LastAnalysisSnapshot => _lastAnalysisSnapshot;

        public void ConfigureOraoAssembler(
            Func<string, Dictionary<int, string>>? syntaxValidator = null,
            Func<string, CancellationToken, AssemblerAnalysisSnapshot>? liveAnalyzer = null)
        {
            _enableSyntaxHighlighting = true;
            _parseMode = null;
            _hasCustomKeywords = true;
            LoadKeywordsInternal(Orao6502Mnemonics);
            _commentPrefix = ";";
            _lineCommentKeyword = string.Empty;
            _highlightLabels = true;
            _allowSpacesInLabels = true;
            _highlightPrefixedNumbers = true;
            _syntaxValidator = syntaxValidator;
            _liveAssemblerAnalyzer = liveAnalyzer;

            ApplyFullDocumentFormattingAndValidation();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        public void ConfigurePlainText()
        {
            _enableSyntaxHighlighting = false;
            _syntaxValidator = null;
            _liveAssemblerAnalyzer = null;
            _lastAnalysisSnapshot = null;
            _parseMode = null;
            _keywords.Clear();
            _hasCustomKeywords = false;
            _commentPrefix = string.Empty;
            _lineCommentKeyword = string.Empty;
            _highlightLabels = false;
            _allowSpacesInLabels = false;
            _highlightPrefixedNumbers = false;
            _lineErrors.Clear();
            ApplyFullDocumentFormattingAndValidation();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        public void SetKeywords(IEnumerable<string>? keywords)
        {
            _hasCustomKeywords = keywords != null;
            LoadKeywordsInternal(keywords);
            ApplyFullDocumentFormattingAndValidation();
        }

        public void ClearKeywords()
        {
            _hasCustomKeywords = true;
            _keywords.Clear();
            ApplyFullDocumentFormattingAndValidation();
        }

        private void LoadKeywordsInternal(IEnumerable<string>? keywords)
        {
            _keywords.Clear();
            if (keywords == null)
            {
                _sortedKeywords = [];
                return;
            }

            foreach (string kw in keywords)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                    _keywords.Add(kw.Trim());
            }

            _sortedKeywords = _keywords
                .OrderByDescending(k => k.Length)
                .ToArray();
        }

        #endregion

        #region TextBox-compatible methods

        public void Clear()
        {
            _isRestoringSnapshot = true;
            try
            {
                _editor.Clear();
                _lineErrors.Clear();
                ResetUndoHistory();
            }
            finally
            {
                _isRestoringSnapshot = false;
            }

            UpdateGutterWidth();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        public new void Select()
        {
            _editor.Focus();
            _editor.Select();
        }

        public void ScrollToCaret()
        {
            _editor.ScrollToCaret();
            _gutter.Invalidate();
        }

        public void Select(int start, int length)
        {
            int safeStart = Math.Clamp(start, 0, _editor.TextLength);
            int safeLength = Math.Clamp(length, 0, Math.Max(0, _editor.TextLength - safeStart));
            _editor.Focus();
            _editor.Select(safeStart, safeLength);
            _editor.ScrollToCaret();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        public void SelectAll()
        {
            _editor.Focus();
            _editor.SelectAll();
            UpdateStatusBar();
        }

        public int GetFirstCharIndexOfCurrentLine() => _editor.GetFirstCharIndexOfCurrentLine();

        public int GetLineFromCharIndex(int index)
        {
            int safeIndex = Math.Clamp(index, 0, _editor.TextLength);
            return _editor.GetLineFromCharIndex(safeIndex);
        }

        public int GetFirstCharIndexFromLine(int lineNumber)
        {
            int lineCount = Math.Max(1, _editor.Lines.Length);
            int safeLine = Math.Clamp(lineNumber, 0, lineCount - 1);
            int idx = _editor.GetFirstCharIndexFromLine(safeLine);
            return idx < 0 ? 0 : idx;
        }

        public void RefreshSyntaxHighlight()
        {
            ApplyFullDocumentFormattingAndValidation();
        }

        public void RefreshLiveSyntaxCheck()
        {
            RunLiveSyntaxCheck();
        }

        #endregion

        #region Undo / Redo & Clipboard

        public void ResetUndoHistory()
        {
            _undoStack.Clear();
            _redoStack.Clear();
            _lastCommittedSnapshot = CaptureSnapshot();
            _lastEditTimestamp = DateTime.MinValue;
            UpdateStatusBar();
        }

        public void Undo()
        {
            if (_editor.ReadOnly || _undoStack.Count == 0)
                return;

            EditorSnapshot current = CaptureSnapshot();
            _redoStack.Add(current);
            if (_redoStack.Count > MaxUndoSteps)
                _redoStack.RemoveAt(0);

            EditorSnapshot previous = _undoStack[^1];
            _undoStack.RemoveAt(_undoStack.Count - 1);

            RestoreSnapshot(previous);
        }

        public void Redo()
        {
            if (_editor.ReadOnly || _redoStack.Count == 0)
                return;

            EditorSnapshot current = CaptureSnapshot();
            _undoStack.Add(current);
            if (_undoStack.Count > MaxUndoSteps)
                _undoStack.RemoveAt(0);

            EditorSnapshot next = _redoStack[^1];
            _redoStack.RemoveAt(_redoStack.Count - 1);

            RestoreSnapshot(next);
        }

        public void Cut()
        {
            if (_editor.SelectionLength > 0)
            {
                ForceCommitSnapshot();
                _editor.Cut();
            }
        }

        public void Copy()
        {
            if (_editor.SelectionLength > 0)
                _editor.Copy();
        }

        public void Paste()
        {
            PastePlainText();
        }

        private bool PastePlainText()
        {
            if (_editor.ReadOnly)
                return true;

            if (!Clipboard.ContainsText())
                return true;

            ForceCommitSnapshot();
            string plain = Clipboard.GetText(TextDataFormat.UnicodeText)
                .Replace("\t", new string(' ', SoftTabWidth));
            _editor.SelectedText = plain;
            ApplyFullDocumentFormattingAndValidation();
            return true;
        }

        private EditorSnapshot CaptureSnapshot()
        {
            return new EditorSnapshot(_editor.Text, _editor.SelectionStart, _editor.SelectionLength);
        }

        private void ForceCommitSnapshot()
        {
            EditorSnapshot current = CaptureSnapshot();
            if (current.Text == _lastCommittedSnapshot.Text)
                return;

            _undoStack.Add(_lastCommittedSnapshot);
            if (_undoStack.Count > MaxUndoSteps)
                _undoStack.RemoveAt(0);

            _redoStack.Clear();
            _lastCommittedSnapshot = current;
            _lastEditTimestamp = DateTime.UtcNow;
        }

        private void RestoreSnapshot(EditorSnapshot snapshot)
        {
            _isRestoringSnapshot = true;
            try
            {
                _editor.Text = snapshot.Text;
                ApplyFullDocumentFormattingAndValidation();
                int safeStart = Math.Clamp(snapshot.SelectionStart, 0, _editor.TextLength);
                int safeLength = Math.Clamp(snapshot.SelectionLength, 0, Math.Max(0, _editor.TextLength - safeStart));
                _editor.Select(safeStart, safeLength);
                _editor.ScrollToCaret();
                _lastCommittedSnapshot = snapshot;
                _lastEditTimestamp = DateTime.MinValue;
            }
            finally
            {
                _isRestoringSnapshot = false;
            }

            UpdateGutterWidth();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        #endregion

        #region Event handlers

        private void Editor_TextChanged(object? sender, EventArgs e)
        {
            if (_isRestoringSnapshot || _isApplyingFormatting)
                return;

            EditorSnapshot current = CaptureSnapshot();
            if (current.Text != _lastCommittedSnapshot.Text)
            {
                DateTime now = DateTime.UtcNow;
                bool shouldStartNewGroup =
                    _undoStack.Count == 0 ||
                    (now - _lastEditTimestamp) > TypingGroupWindow ||
                    Math.Abs(current.Text.Length - _lastCommittedSnapshot.Text.Length) > 1;

                if (shouldStartNewGroup)
                {
                    _undoStack.Add(_lastCommittedSnapshot);
                    if (_undoStack.Count > MaxUndoSteps)
                        _undoStack.RemoveAt(0);
                }

                _redoStack.Clear();
                _lastCommittedSnapshot = current;
                _lastEditTimestamp = now;
            }

            HideCodeToolTip();

            int currentLine = _editor.GetLineFromCharIndex(
                Math.Clamp(_editor.SelectionStart, 0, _editor.TextLength));

            if (_enableSyntaxHighlighting)
            {
                HighlightLineRange(currentLine, currentLine);
            }

            if (IsValidationActive)
            {
                _syntaxTimer.Stop();
                _syntaxTimer.Start();
            }

            UpdateGutterWidth();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        private void Editor_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isApplyingFormatting)
                return;

            _gutter.Invalidate();
            UpdateStatusBar();
        }

        private void Editor_KeyDown(object? sender, KeyEventArgs e)
        {
            HideCodeToolTip();

            if (e.Control && !e.Alt)
            {
                if (e.KeyCode == Keys.Z && !e.Shift)
                {
                    Undo();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (e.KeyCode == Keys.Y || (e.KeyCode == Keys.Z && e.Shift))
                {
                    Redo();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (e.KeyCode == Keys.V)
                {
                    PastePlainText();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
            }

            if (e.KeyCode == Keys.Tab && !e.Control && !e.Alt && !e.Shift && !_editor.ReadOnly)
            {
                int selStart = _editor.SelectionStart;
                int lineIndex = _editor.GetLineFromCharIndex(selStart);
                int lineStart = _editor.GetFirstCharIndexFromLine(lineIndex);
                int col = Math.Max(0, selStart - lineStart);
                int spacesCount = SoftTabWidth - (col % SoftTabWidth);
                ForceCommitSnapshot();
                _editor.SelectedText = new string(' ', spacesCount);
                _lastEditTimestamp = DateTime.MinValue;
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                _lastEditTimestamp = DateTime.MinValue;
            }

            KeyDown?.Invoke(this, e);
        }

        private void Editor_KeyPress(object? sender, KeyPressEventArgs e)
        {
            KeyPress?.Invoke(this, e);
        }

        private void SyntaxTimer_Tick(object? sender, EventArgs e)
        {
            _syntaxTimer.Stop();
            if (IsValidationActive)
                RunLiveSyntaxCheck();
        }

        #endregion

        #region Syntax Highlighting & Live Error Marking

        private bool IsValidationActive => _enableLiveSyntaxCheck && (_liveAssemblerAnalyzer != null || _syntaxValidator != null || _parseMode.HasValue);

        private void ApplyFullDocumentFormattingAndValidation()
        {
            if (IsValidationActive)
            {
                CollectSyntaxErrors();
            }
            else
            {
                _lineErrors.Clear();
            }

            HighlightFullDocumentViaRtf();
        }

        private void HighlightFullDocumentViaRtf()
        {
            if (!_editor.IsHandleCreated && !_enableSyntaxHighlighting && _lineErrors.Count == 0)
                return;

            string[] lines = _editor.Lines;
            if (lines.Length == 0)
                return;

            _isApplyingFormatting = true;
            int savedSelStart = _editor.SelectionStart;
            int savedSelLength = _editor.SelectionLength;
            POINT scrollPos = new();

            bool hasHandle = _editor.IsHandleCreated;
            if (hasHandle)
            {
                SendMessage(_editor.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref scrollPos);
                SendMessage(_editor.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            }

            try
            {
                int halfPoints = Math.Max(12, (int)Math.Round(_editor.Font.SizeInPoints * 2.0));
                string fontName = _editor.Font.Name.Replace(@"\", @"\\").Replace("{", @"\{").Replace("}", @"\}");

                var sb = new StringBuilder(Math.Max(512, _editor.TextLength * 3));
                sb.Append(@"{\rtf1\ansi\deff0{\fonttbl{\f0\fnil\fcharset204 ");
                sb.Append(fontName);
                sb.Append(@";}}{\colortbl ;");
                AppendRtfColor(sb, ColorDefault);      // \cf1
                AppendRtfColor(sb, ColorKeyword);      // \cf2
                AppendRtfColor(sb, ColorComment);      // \cf3
                AppendRtfColor(sb, ColorLabel);        // \cf4
                AppendRtfColor(sb, ColorString);       // \cf5
                AppendRtfColor(sb, ColorNumber);       // \cf6
                AppendRtfColor(sb, ColorHexValue);     // \cf7
                AppendRtfColor(sb, ColorAddressing);   // \cf8
                AppendRtfColor(sb, ColorErrorLineBg);  // \cf9 / \highlight9
                AppendRtfColor(sb, ColorWarningLineBg); // \cf10 / \highlight10
                sb.Append(@"}\viewkind4\uc1\pard\plain\f0\fs");
                sb.Append(halfPoints);
                sb.Append(' ');

                for (int lineIdx = 0; lineIdx < lines.Length; lineIdx++)
                {
                    if (lineIdx > 0)
                    {
                        sb.Append(@"\par ");
                    }

                    bool hasError = _lineErrors.ContainsKey(lineIdx);
                    bool hasWarning = !hasError && _lineWarnings.ContainsKey(lineIdx);
                    if (hasError)
                    {
                        sb.Append(@"\highlight9 ");
                    }
                    else if (hasWarning)
                    {
                        sb.Append(@"\highlight10 ");
                    }

                    string lineText = lines[lineIdx];
                    if (lineText.Length > 0)
                    {
                        if (_enableSyntaxHighlighting)
                        {
                            AppendHighlightedLineRtf(sb, lineText);
                        }
                        else
                        {
                            AppendRtfRun(sb, lineText, 1, false);
                        }
                    }

                    if (hasError || hasWarning)
                    {
                        sb.Append(@"\highlight0 ");
                    }
                }

                sb.Append('}');
                _editor.Rtf = sb.ToString();
            }
            finally
            {
                int clampedStart = Math.Clamp(savedSelStart, 0, _editor.TextLength);
                int clampedLen = Math.Clamp(savedSelLength, 0, Math.Max(0, _editor.TextLength - clampedStart));
                _editor.Select(clampedStart, clampedLen);

                if (hasHandle)
                {
                    SendMessage(_editor.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref scrollPos);
                    SendMessage(_editor.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                    _editor.Invalidate();
                }

                _isApplyingFormatting = false;
            }
        }

        private static void AppendRtfColor(StringBuilder sb, Color c)
        {
            sb.Append(@"\red").Append(c.R)
              .Append(@"\green").Append(c.G)
              .Append(@"\blue").Append(c.B)
              .Append(';');
        }

        private static void AppendRtfEscapedText(StringBuilder sb, string text, int start, int length)
        {
            int end = start + length;
            for (int i = start; i < end; i++)
            {
                char ch = text[i];
                switch (ch)
                {
                    case '\\':
                        sb.Append(@"\\");
                        break;
                    case '{':
                        sb.Append(@"\{");
                        break;
                    case '}':
                        sb.Append(@"\}");
                        break;
                    case '\t':
                        sb.Append(@"\tab ");
                        break;
                    default:
                        if (ch < 128)
                        {
                            sb.Append(ch);
                        }
                        else
                        {
                            sb.Append(@"\u").Append((short)ch).Append('?');
                        }
                        break;
                }
            }
        }

        private static void AppendRtfRun(StringBuilder sb, string line, int start, int length, int colorIndex, bool bold)
        {
            if (length <= 0)
                return;

            sb.Append(@"\cf").Append(colorIndex);
            if (bold)
                sb.Append(@"\b ");
            else
                sb.Append(' ');

            AppendRtfEscapedText(sb, line, start, length);

            if (bold)
                sb.Append(@"\b0 ");
        }

        private static void AppendRtfRun(StringBuilder sb, string text, int colorIndex, bool bold)
        {
            AppendRtfRun(sb, text, 0, text.Length, colorIndex, bold);
        }

        private enum SyntaxTokenKind : byte
        {
            Default = 1,
            Keyword = 2,
            Comment = 3,
            Label = 4,
            StringLiteral = 5,
            Number = 6,
            HexValue = 7,
            Addressing = 8
        }

        private readonly record struct SyntaxToken(int Start, int Length, SyntaxTokenKind Kind, bool Bold);

        private bool TryMatchKeywordPrefix(string line, int start, out string matched)
        {
            foreach (string kw in _sortedKeywords)
            {
                if (start + kw.Length <= line.Length &&
                    string.Compare(line, start, kw, 0, kw.Length, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    matched = kw;
                    return true;
                }
            }

            matched = string.Empty;
            return false;
        }

        private List<SyntaxToken> TokenizeLine(string line)
        {
            var tokens = new List<SyntaxToken>();
            int len = line.Length;
            int i = 0;

            while (i < len)
            {
                if (!string.IsNullOrEmpty(_commentPrefix) &&
                    string.Compare(line, i, _commentPrefix, 0, _commentPrefix.Length, StringComparison.Ordinal) == 0)
                {
                    tokens.Add(new SyntaxToken(i, len - i, SyntaxTokenKind.Comment, false));
                    break;
                }

                char c = line[i];

                if (char.IsWhiteSpace(c))
                {
                    int wsStart = i;
                    while (i < len && char.IsWhiteSpace(line[i]))
                        i++;
                    tokens.Add(new SyntaxToken(wsStart, i - wsStart, SyntaxTokenKind.Default, false));
                    continue;
                }

                if (c == '"')
                {
                    int start = i;
                    i++;
                    while (i < len && line[i] != '"')
                        i++;
                    if (i < len && line[i] == '"')
                        i++;

                    tokens.Add(new SyntaxToken(start, i - start, SyntaxTokenKind.StringLiteral, false));
                    continue;
                }

                if (_highlightLabels && c == ':')
                {
                    int closeIdx = line.IndexOf(':', i + 1);
                    if (closeIdx > i + 1)
                    {
                        string inside = line.Substring(i + 1, closeIdx - i - 1);
                        bool validLabel = _allowSpacesInLabels
                            ? !string.IsNullOrWhiteSpace(inside)
                            : !string.IsNullOrWhiteSpace(inside) && !inside.Any(char.IsWhiteSpace);

                        if (validLabel)
                        {
                            tokens.Add(new SyntaxToken(i, closeIdx - i + 1, SyntaxTokenKind.Label, true));
                            i = closeIdx + 1;
                            continue;
                        }
                    }

                    tokens.Add(new SyntaxToken(i, 1, SyntaxTokenKind.Default, false));
                    i++;
                    continue;
                }

                if (_highlightPrefixedNumbers)
                {
                    if (c == '#' || c == '(' || c == ')')
                    {
                        tokens.Add(new SyntaxToken(i, 1, SyntaxTokenKind.Addressing, true));
                        i++;
                        continue;
                    }

                    if (c == ',' && i + 1 < len &&
                        (line[i + 1] == 'X' || line[i + 1] == 'x' || line[i + 1] == 'Y' || line[i + 1] == 'y') &&
                        (i + 2 >= len || !char.IsLetterOrDigit(line[i + 2])))
                    {
                        tokens.Add(new SyntaxToken(i, 2, SyntaxTokenKind.Addressing, true));
                        i += 2;
                        continue;
                    }

                    if (c == '$')
                    {
                        int scan = i + 1;
                        while (scan < len && Uri.IsHexDigit(line[scan]))
                            scan++;

                        if (scan > i + 1)
                        {
                            tokens.Add(new SyntaxToken(i, scan - i, SyntaxTokenKind.HexValue, false));
                            i = scan;
                            continue;
                        }
                    }

                    if (c == '%')
                    {
                        int scan = i + 1;
                        while (scan < len && char.IsDigit(line[scan]))
                            scan++;

                        if (scan > i + 1)
                        {
                            tokens.Add(new SyntaxToken(i, scan - i, SyntaxTokenKind.Number, false));
                            i = scan;
                            continue;
                        }
                    }
                }

                if (char.IsDigit(c))
                {
                    int start = i;
                    while (i < len && (char.IsDigit(line[i]) || line[i] == '.'))
                        i++;

                    tokens.Add(new SyntaxToken(start, i - start, SyntaxTokenKind.Number, false));
                    continue;
                }

                if (char.IsLetter(c))
                {
                    // U BASIC režimu (bez asemblerskih prefiksa) ključne reči mogu biti spojene
                    // sa brojem linije ili promenljivom bez razmaka (npr. 100FORI=1TO10, 150GOTO350).
                    if (!_highlightPrefixedNumbers && TryMatchKeywordPrefix(line, i, out string matchedKw))
                    {
                        int kwLen = matchedKw.Length;
                        if (!string.IsNullOrEmpty(_lineCommentKeyword) &&
                            string.Equals(matchedKw, _lineCommentKeyword, StringComparison.OrdinalIgnoreCase))
                        {
                            tokens.Add(new SyntaxToken(i, kwLen, SyntaxTokenKind.Keyword, true));
                            if (i + kwLen < len)
                                tokens.Add(new SyntaxToken(i + kwLen, len - (i + kwLen), SyntaxTokenKind.Comment, false));
                            break;
                        }

                        tokens.Add(new SyntaxToken(i, kwLen, SyntaxTokenKind.Keyword, true));
                        i += kwLen;
                        continue;
                    }

                    if (!_highlightPrefixedNumbers)
                    {
                        tokens.Add(new SyntaxToken(i, 1, SyntaxTokenKind.Default, false));
                        i++;
                        continue;
                    }

                    int start = i;
                    while (i < len && (char.IsLetterOrDigit(line[i]) || line[i] == '$'))
                        i++;

                    string word = line.Substring(start, i - start);
                    if (!string.IsNullOrEmpty(_lineCommentKeyword) &&
                        string.Equals(word, _lineCommentKeyword, StringComparison.OrdinalIgnoreCase))
                    {
                        if (_keywords.Contains(word))
                        {
                            tokens.Add(new SyntaxToken(start, i - start, SyntaxTokenKind.Keyword, true));
                            if (i < len)
                                tokens.Add(new SyntaxToken(i, len - i, SyntaxTokenKind.Comment, false));
                        }
                        else
                        {
                            tokens.Add(new SyntaxToken(start, len - start, SyntaxTokenKind.Comment, false));
                        }
                        break;
                    }

                    if (_keywords.Contains(word))
                        tokens.Add(new SyntaxToken(start, i - start, SyntaxTokenKind.Keyword, true));
                    else if (_highlightPrefixedNumbers && string.Equals(word, "A", StringComparison.OrdinalIgnoreCase))
                        tokens.Add(new SyntaxToken(start, i - start, SyntaxTokenKind.Addressing, true));
                    else
                        tokens.Add(new SyntaxToken(start, i - start, SyntaxTokenKind.Default, false));

                    continue;
                }

                tokens.Add(new SyntaxToken(i, 1, SyntaxTokenKind.Default, false));
                i++;
            }

            return tokens;
        }

        private void AppendHighlightedLineRtf(StringBuilder sb, string line)
        {
            foreach (SyntaxToken token in TokenizeLine(line))
                AppendRtfRun(sb, line, token.Start, token.Length, (int)token.Kind, token.Bold);
        }

        private void RunLiveSyntaxCheck()
        {
            if (IsValidationActive && _liveAssemblerAnalyzer != null)
            {
                StartAsyncLiveAnalysis();
                return;
            }

            var previousErrors = new Dictionary<int, string>(_lineErrors);
            var previousWarnings = new Dictionary<int, string>(_lineWarnings);

            if (IsValidationActive)
            {
                CollectSyntaxErrors();
            }
            else
            {
                _lineErrors.Clear();
                _lineWarnings.Clear();
                _lastAnalysisSnapshot = null;
            }

            ApplyDiffAndRefresh(previousErrors, previousWarnings);
        }

        private void StartAsyncLiveAnalysis()
        {
            if (_isDisposing || !IsHandleCreated)
                return;

            var analyzer = _liveAssemblerAnalyzer;
            if (analyzer == null)
                return;

            string textSnapshot = _editor.Text;
            int generation = System.Threading.Interlocked.Increment(ref _liveAnalysisGeneration);

            _liveAnalysisCts?.Cancel();
            _liveAnalysisCts?.Dispose();
            var cts = new CancellationTokenSource();
            _liveAnalysisCts = cts;
            CancellationToken token = cts.Token;

            _ = System.Threading.Tasks.Task.Run(() =>
            {
                AssemblerAnalysisSnapshot snapshot;
                try
                {
                    if (token.IsCancellationRequested)
                        return;
                    snapshot = analyzer(textSnapshot, token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch
                {
                    return;
                }

                if (token.IsCancellationRequested || _isDisposing || !IsHandleCreated)
                    return;

                try
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (_isDisposing || generation != _liveAnalysisGeneration)
                            return;

                        var previousErrors = new Dictionary<int, string>(_lineErrors);
                        var previousWarnings = new Dictionary<int, string>(_lineWarnings);

                        _lastAnalysisSnapshot = snapshot;
                        _lineErrors.Clear();
                        _lineWarnings.Clear();

                        foreach (var kv in snapshot.Errors)
                            _lineErrors[kv.Key] = kv.Value;
                        foreach (var kv in snapshot.Warnings)
                            _lineWarnings[kv.Key] = kv.Value;

                        ApplyDiffAndRefresh(previousErrors, previousWarnings);
                    }));
                }
                catch
                {
                    // Kontrola je mozda u medjuvremenu unistena
                }
            }, token);
        }

        private void ApplyDiffAndRefresh(Dictionary<int, string> previousErrors, Dictionary<int, string> previousWarnings)
        {
            if (DictionariesEqual(previousErrors, _lineErrors) && DictionariesEqual(previousWarnings, _lineWarnings))
            {
                UpdateStatusBar();
                return;
            }

            var affected = new HashSet<int>(previousErrors.Keys);
            foreach (int key in _lineErrors.Keys)
                affected.Add(key);
            foreach (int key in previousWarnings.Keys)
                affected.Add(key);
            foreach (int key in _lineWarnings.Keys)
                affected.Add(key);

            if (affected.Count > 0)
            {
                // Formatiramo samo izmenjene linije (grupisane u susedne opsege) umesto celog min..max raspona
                int totalLines = Math.Max(0, _editor.GetLineFromCharIndex(Math.Max(0, _editor.TextLength - 1)));
                var sorted = affected.Where(l => l >= 0 && l <= totalLines).OrderBy(l => l).ToList();
                int i = 0;
                while (i < sorted.Count)
                {
                    int runStart = sorted[i];
                    int runEnd = runStart;
                    while (i + 1 < sorted.Count && sorted[i + 1] == runEnd + 1)
                    {
                        i++;
                        runEnd = sorted[i];
                    }
                    HighlightLineRange(runStart, runEnd);
                    i++;
                }
            }

            _gutter.Invalidate();
            UpdateStatusBar();
        }

        private void CollectSyntaxErrors()
        {
            _lineErrors.Clear();
            _lineWarnings.Clear();

            if (_syntaxValidator != null)
            {
                Dictionary<int, string>? customErrors = _syntaxValidator(_editor.Text);
                if (customErrors != null)
                {
                    foreach (var kv in customErrors)
                    {
                        if (kv.Key >= 0 && !string.IsNullOrWhiteSpace(kv.Value))
                            _lineErrors[kv.Key] = kv.Value;
                    }
                }
                return;
            }

            if (!_parseMode.HasValue)
                return;

            BasicParseMode mode = _parseMode.Value;
            string[] lines = _editor.Lines;
            if (lines.Length == 0)
                return;

            int effectiveMaxLen = (_enableLineLengthCheck && _maxLineLength > 0) ? _maxLineLength : 0;
            int parserMaxLen = _treatLongLineAsWarning ? 0 : effectiveMaxLen;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                BasicParseResult lineResult = _syntaxParser.ParseSingleLine(lines[i], mode, parserMaxLen);
                if (!lineResult.IsValid)
                {
                    _lineErrors[i] = lineResult.ErrorMessage;
                }
                else if (_treatLongLineAsWarning && effectiveMaxLen > 0 && lines[i].Length > effectiveMaxLen)
                {
                    _lineWarnings[i] = LOCALIZATION_HELPER.Format("ed.err.line_too_long", lines[i].Length, effectiveMaxLen);
                }
            }

            BasicParseResult programResult = _syntaxParser.ParseProgram(_editor.Text, mode, parserMaxLen);
            if (!programResult.IsValid && !_lineErrors.ContainsKey(programResult.ErrorLine))
            {
                _lineErrors[programResult.ErrorLine] = programResult.ErrorMessage;
            }
        }

        private static bool DictionariesEqual(Dictionary<int, string> a, Dictionary<int, string> b)
        {
            if (a.Count != b.Count)
                return false;
            foreach (var kv in a)
            {
                if (!b.TryGetValue(kv.Key, out string? otherVal) || otherVal != kv.Value)
                    return false;
            }
            return true;
        }

        private void HighlightLineRange(int startLine, int endLine)
        {
            if (!_editor.IsHandleCreated && !_enableSyntaxHighlighting && _lineErrors.Count == 0)
                return;

            string[] lines = _editor.Lines;
            if (lines.Length == 0)
                return;

            int safeStartLine = Math.Clamp(startLine, 0, lines.Length - 1);
            int safeEndLine = Math.Clamp(endLine, safeStartLine, lines.Length - 1);

            _isApplyingFormatting = true;
            int savedSelStart = _editor.SelectionStart;
            int savedSelLength = _editor.SelectionLength;
            POINT scrollPos = new();

            bool hasHandle = _editor.IsHandleCreated;
            if (hasHandle)
            {
                SendMessage(_editor.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref scrollPos);
                SendMessage(_editor.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            }

            try
            {
                using var regularFont = new Font(_editor.Font, FontStyle.Regular);
                using var boldFont = new Font(_editor.Font, FontStyle.Bold);

                for (int lineIdx = safeStartLine; lineIdx <= safeEndLine; lineIdx++)
                {
                    int lineStart = _editor.GetFirstCharIndexFromLine(lineIdx);
                    if (lineStart < 0)
                        continue;

                    string lineText = lines[lineIdx];
                    int lineLen = lineText.Length;
                    if (lineLen == 0)
                        continue;

                    Color lineBg = _lineErrors.ContainsKey(lineIdx)
                        ? ColorErrorLineBg
                        : (_lineWarnings.ContainsKey(lineIdx) ? ColorWarningLineBg : _editor.BackColor);

                    _editor.Select(lineStart, lineLen);
                    _editor.SelectionColor = ColorDefault;
                    _editor.SelectionBackColor = lineBg;
                    _editor.SelectionFont = regularFont;

                    if (_enableSyntaxHighlighting)
                    {
                        ApplySyntaxTokensToLine(lineStart, lineText, boldFont);
                    }
                }
            }
            finally
            {
                int clampedStart = Math.Clamp(savedSelStart, 0, _editor.TextLength);
                int clampedLen = Math.Clamp(savedSelLength, 0, Math.Max(0, _editor.TextLength - clampedStart));
                _editor.Select(clampedStart, clampedLen);

                if (hasHandle)
                {
                    SendMessage(_editor.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref scrollPos);
                    SendMessage(_editor.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                    _editor.Invalidate();
                }

                _isApplyingFormatting = false;
            }
        }

        private void ApplySyntaxTokensToLine(int lineStart, string line, Font boldFont)
        {
            foreach (SyntaxToken token in TokenizeLine(line))
            {
                if (token.Kind == SyntaxTokenKind.Default)
                    continue;

                _editor.Select(lineStart + token.Start, token.Length);
                _editor.SelectionColor = token.Kind switch
                {
                    SyntaxTokenKind.Keyword => ColorKeyword,
                    SyntaxTokenKind.Comment => ColorComment,
                    SyntaxTokenKind.Label => ColorLabel,
                    SyntaxTokenKind.StringLiteral => ColorString,
                    SyntaxTokenKind.Number => ColorNumber,
                    SyntaxTokenKind.HexValue => ColorHexValue,
                    SyntaxTokenKind.Addressing => ColorAddressing,
                    _ => ColorDefault
                };
                if (token.Bold)
                    _editor.SelectionFont = boldFont;
            }
        }

        #endregion

        #region Gutter & Status Bar rendering

        private void UpdateGutterWidth()
        {
            int lineCount = Math.Max(1, _editor.Lines.Length);
            int digits = Math.Max(3, lineCount.ToString().Length);
            int targetWidth = TextRenderer.MeasureText(new string('9', digits), _editor.Font).Width + 20;
            if (_gutter.Width != targetWidth)
            {
                _gutter.Width = targetWidth;
            }
        }

        private void Gutter_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(_gutter.BackColor);

            int lineCount = Math.Max(1, _editor.Lines.Length);
            int firstVisibleChar = _editor.GetCharIndexFromPosition(new Point(1, 1));
            int firstVisibleLine = _editor.GetLineFromCharIndex(firstVisibleChar);

            int currentLine = _editor.GetLineFromCharIndex(
                Math.Clamp(_editor.SelectionStart, 0, _editor.TextLength));

            int lineHeight = TextRenderer.MeasureText("0", _editor.Font).Height;

            using var activeBgBrush = new SolidBrush(Color.FromArgb(35, 82, 168));
            using var errorBgBrush = new SolidBrush(Color.FromArgb(196, 43, 43));
            using var warningBgBrush = new SolidBrush(Color.FromArgb(217, 155, 0));
            using var borderPen = new Pen(Color.FromArgb(14, 38, 88));
            using var activeFont = new Font(_editor.Font, FontStyle.Bold);

            g.DrawLine(borderPen, _gutter.Width - 1, 0, _gutter.Width - 1, _gutter.Height);

            for (int line = firstVisibleLine; line < lineCount; line++)
            {
                int charIdx = _editor.GetFirstCharIndexFromLine(line);
                if (charIdx < 0)
                    break;

                Point pos = _editor.GetPositionFromCharIndex(charIdx);
                if (pos.Y > _gutter.Height)
                    break;

                bool hasError = _lineErrors.ContainsKey(line);
                bool hasWarning = !hasError && _lineWarnings.ContainsKey(line);
                bool isCurrent = line == currentLine;

                if (hasError)
                {
                    g.FillRectangle(errorBgBrush, 0, pos.Y, _gutter.Width - 1, lineHeight);
                }
                else if (hasWarning)
                {
                    g.FillRectangle(warningBgBrush, 0, pos.Y, _gutter.Width - 1, lineHeight);
                }
                else if (isCurrent)
                {
                    g.FillRectangle(activeBgBrush, 0, pos.Y, _gutter.Width - 1, lineHeight);
                }

                Color textColor = (hasError || hasWarning)
                    ? Color.White
                    : (isCurrent ? Color.FromArgb(255, 232, 140) : _gutter.ForeColor);

                Rectangle textRect = new(0, pos.Y, _gutter.Width - 6, lineHeight);
                TextRenderer.DrawText(
                    g,
                    (line + 1).ToString(),
                    (isCurrent || hasError) ? activeFont : _editor.Font,
                    textRect,
                    textColor,
                    TextFormatFlags.Right | TextFormatFlags.Top | TextFormatFlags.NoPadding);
            }
        }

        private void Gutter_MouseDown(object? sender, MouseEventArgs e)
        {
            int charIdx = _editor.GetCharIndexFromPosition(new Point(1, Math.Max(1, e.Y)));
            int line = _editor.GetLineFromCharIndex(charIdx);
            int start = GetFirstCharIndexFromLine(line);
            string[] lines = _editor.Lines;
            int length = line >= 0 && line < lines.Length ? lines[line].Length : 0;
            Select(start, length);
        }

        private void Gutter_MouseMove(object? sender, MouseEventArgs e)
        {
            int charIdx = _editor.GetCharIndexFromPosition(new Point(1, Math.Max(1, e.Y)));
            int line = _editor.GetLineFromCharIndex(charIdx);
            if (line == _lastHoverLine)
                return;

            _lastHoverLine = line;
            if (_lineErrors.TryGetValue(line, out string? errorMsg))
            {
                _gutterToolTip.SetToolTip(_gutter, LOCALIZATION_HELPER.Format("ed.tip.gutter_line_err", line + 1, errorMsg));
            }
            else if (_lineWarnings.TryGetValue(line, out string? warnMsg))
            {
                _gutterToolTip.SetToolTip(_gutter, LOCALIZATION_HELPER.Format("ed.tip.gutter_line_warn", line + 1, warnMsg));
            }
            else
            {
                _gutterToolTip.SetToolTip(_gutter, string.Empty);
            }
        }

        private void StatusPanel_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(Color.FromArgb(210, 214, 222));
            e.Graphics.DrawLine(pen, 0, 0, _statusPanel.Width, 0);
        }

        private void UpdateStatusBar()
        {
            if (!_showStatusBar)
                return;

            int lineCount = Math.Max(1, _editor.Lines.Length);
            int selStart = Math.Clamp(_editor.SelectionStart, 0, _editor.TextLength);
            int currentLine = _editor.GetLineFromCharIndex(selStart);
            int firstChar = GetFirstCharIndexFromLine(currentLine);
            int column = selStart - firstChar + 1;

            if (_lineErrors.TryGetValue(currentLine, out string? currentError))
            {
                _statusLabel.ForeColor = Color.FromArgb(185, 28, 28);
                _statusLabel.Text = _lineErrors.Count > 1
                    ? LOCALIZATION_HELPER.Format("ed.status.err_many", currentLine + 1, lineCount, column, _lineErrors.Count)
                    : LOCALIZATION_HELPER.Format("ed.status.err_one", currentLine + 1, lineCount, column);
                _gutterToolTip.SetToolTip(_statusLabel, LOCALIZATION_HELPER.Format("ed.tip.gutter_line_err", currentLine + 1, currentError));
            }
            else if (_lineErrors.Count > 0)
            {
                int firstErrLine = _lineErrors.Keys.Min();
                _statusLabel.ForeColor = Color.FromArgb(185, 28, 28);
                _statusLabel.Text =
                    LOCALIZATION_HELPER.Format("ed.status.err_first", currentLine + 1, lineCount, column, _lineErrors.Count, firstErrLine + 1);
                _gutterToolTip.SetToolTip(_statusLabel, LOCALIZATION_HELPER.Format("ed.tip.gutter_line_err", firstErrLine + 1, _lineErrors[firstErrLine]));
            }
            else if (_lineWarnings.TryGetValue(currentLine, out string? currentWarn))
            {
                _statusLabel.ForeColor = Color.FromArgb(161, 98, 7);
                _statusLabel.Text = LOCALIZATION_HELPER.Format("ed.status.warn_one", currentLine + 1, lineCount, column);
                _gutterToolTip.SetToolTip(_statusLabel, LOCALIZATION_HELPER.Format("ed.tip.gutter_line_warn", currentLine + 1, currentWarn));
            }
            else if (_lineWarnings.Count > 0)
            {
                int firstWarnLine = _lineWarnings.Keys.Min();
                _statusLabel.ForeColor = Color.FromArgb(161, 98, 7);
                _statusLabel.Text = LOCALIZATION_HELPER.Format("ed.status.warn_first", currentLine + 1, lineCount, column, _lineWarnings.Count, firstWarnLine + 1);
                _gutterToolTip.SetToolTip(_statusLabel, LOCALIZATION_HELPER.Format("ed.tip.gutter_line_warn", firstWarnLine + 1, _lineWarnings[firstWarnLine]));
            }
            else if (IsValidationActive)
            {
                _statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
                _statusLabel.Text =
                    LOCALIZATION_HELPER.Format("ed.status.syntax_ok", currentLine + 1, lineCount, column, _undoStack.Count, _redoStack.Count);
                _gutterToolTip.SetToolTip(_statusLabel, string.Empty);
            }
            else
            {
                _statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
                _statusLabel.Text =
                    LOCALIZATION_HELPER.Format("ed.status.normal", currentLine + 1, lineCount, column, _undoStack.Count, _redoStack.Count);
                _gutterToolTip.SetToolTip(_statusLabel, string.Empty);
            }
        }

        #endregion

        #region Quick Reference & Help Tooltips

        private void HideCodeToolTip()
        {
            _lastHelpLine = -1;
            _lastHelpToken = string.Empty;
            if (_editor.IsHandleCreated)
            {
                _codeToolTip.Hide(_editor);
            }
        }

        private void Editor_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_editor.TextLength == 0)
            {
                HideCodeToolTip();
                return;
            }

            int charIndex = _editor.GetCharIndexFromPosition(e.Location);
            int lineIndex = _editor.GetLineFromCharIndex(charIndex);

            if (_lineErrors.TryGetValue(lineIndex, out string? lineError))
            {
                const string errKey = "__LINE_ERROR__";
                if (lineIndex == _lastHelpLine && _lastHelpToken == errKey)
                    return;

                _lastHelpLine = lineIndex;
                _lastHelpToken = errKey;
                _codeToolTip.Show(LOCALIZATION_HELPER.Format("ed.tip.code_err", lineIndex + 1, lineError), _editor, e.X + 14, e.Y + 20, 12000);
                return;
            }

            if (_lineWarnings.TryGetValue(lineIndex, out string? lineWarning))
            {
                const string warnKey = "__LINE_WARNING__";
                if (lineIndex == _lastHelpLine && _lastHelpToken == warnKey)
                    return;

                _lastHelpLine = lineIndex;
                _lastHelpToken = warnKey;
                _codeToolTip.Show(LOCALIZATION_HELPER.Format("ed.tip.code_warn", lineIndex + 1, lineWarning), _editor, e.X + 14, e.Y + 20, 12000);
                return;
            }

            if (!_showHelpTooltips)
            {
                HideCodeToolTip();
                return;
            }

            if (TryGetHelpForPosition(charIndex, out string tokenKey, out string helpText))
            {
                if (lineIndex == _lastHelpLine && string.Equals(tokenKey, _lastHelpToken, StringComparison.OrdinalIgnoreCase))
                    return;

                _lastHelpLine = lineIndex;
                _lastHelpToken = tokenKey;
                _codeToolTip.Show(helpText, _editor, e.X + 14, e.Y + 20, 12000);
            }
            else
            {
                HideCodeToolTip();
            }
        }

        private string GetSingleLineTextFast(int lineIndex, out int lineStart)
        {
            lineStart = _editor.GetFirstCharIndexFromLine(lineIndex);
            if (lineStart < 0)
                return string.Empty;

            int nextStart = _editor.GetFirstCharIndexFromLine(lineIndex + 1);
            int end = nextStart >= 0 ? nextStart : _editor.TextLength;
            if (end <= lineStart)
                return string.Empty;

            string slice = _editor.Text.Substring(lineStart, end - lineStart);
            return slice.TrimEnd('\r', '\n');
        }

        private static bool TryGetCommentOrStringTooltip(string line, int col, out string tokenKey, out string helpText)
        {
            tokenKey = string.Empty;
            helpText = string.Empty;

            int qLeft = -1;
            bool inStr = false;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == ';' && !inStr)
                {
                    if (col >= i)
                    {
                        tokenKey = "__COMMENT__";
                        helpText = LOCALIZATION_HELPER.GetString("ed.tip.comment");
                        return true;
                    }
                    break;
                }
                if (line[i] == '"')
                {
                    if (!inStr)
                    {
                        qLeft = i;
                        inStr = true;
                    }
                    else
                    {
                        if (col >= qLeft && col <= i)
                        {
                            string content = line.Substring(qLeft + 1, i - qLeft - 1);
                            tokenKey = "STR:" + content;
                            string preview = string.Join(" ", content.Take(8).Select(c => $"${(byte)c:X2}"));
                            if (content.Length > 8)
                                preview += " ...";
                            helpText = LOCALIZATION_HELPER.Format("ed.tip.string_info", content.Length, preview);
                            return true;
                        }
                        inStr = false;
                    }
                }
            }

            return false;
        }

        private bool TryGetHelpForPosition(int charIndex, out string tokenKey, out string helpText)
        {
            tokenKey = string.Empty;
            helpText = string.Empty;

            if (charIndex < 0 || charIndex >= _editor.TextLength)
                return false;

            int lineIndex = _editor.GetLineFromCharIndex(charIndex);
            string line = GetSingleLineTextFast(lineIndex, out int lineStart);
            if (lineStart < 0 || line.Length == 0)
                return false;

            int col = charIndex - lineStart;
            if (col < 0 || col >= line.Length)
                return false;

            if (IsInsideCommentOrString(line, col))
            {
                if (_highlightPrefixedNumbers && TryGetCommentOrStringTooltip(line, col, out tokenKey, out helpText))
                    return true;
                return false;
            }

            // 1. Bojenje specifično za Assembler (kada je uključeno _highlightPrefixedNumbers)
            if (_highlightPrefixedNumbers)
            {
                // Direktive / labele :...:
                int leftColon = line.LastIndexOf(':', col);
                if (leftColon >= 0)
                {
                    int rightColon = line.IndexOf(':', leftColon + 1);
                    if (rightColon > leftColon && col <= rightColon)
                    {
                        string directive = line.Substring(leftColon, rightColon - leftColon + 1).Trim().ToUpperInvariant();
                        tokenKey = directive;
                        if (AssemblerDirectiveReference.TryGetValue(directive, out string? dirKey))
                        {
                            helpText = LOCALIZATION_HELPER.GetString(dirKey);
                            return true;
                        }
                        string? liveLabelTip = _symbolTooltipProvider?.Invoke(lineIndex, directive);
                        if (string.IsNullOrWhiteSpace(liveLabelTip) && _lastAnalysisSnapshot != null &&
                            _lastAnalysisSnapshot.Labels.TryGetValue(directive, out var lblInfo))
                        {
                            liveLabelTip = ASSEMBLER_LIVE_ANALYZER.FormatLabelTooltip(lblInfo);
                        }
                        helpText = !string.IsNullOrWhiteSpace(liveLabelTip)
                            ? liveLabelTip
                            : LOCALIZATION_HELPER.Format("ed.help.user_label", directive);
                        return true;
                    }
                }

                // Oznake načina adresiranja: #, (, ), ,X, ,Y
                char ch = line[col];
                if (ch == '#')
                {
                    tokenKey = "#";
                    helpText = LOCALIZATION_HELPER.GetString("ed.help.immediate");
                    return true;
                }
                if (ch == '(' || ch == ')')
                {
                    tokenKey = "()";
                    helpText = LOCALIZATION_HELPER.GetString("ed.help.indirect");
                    return true;
                }
                if ((ch == ',' && col + 1 < line.Length && (line[col + 1] == 'X' || line[col + 1] == 'x' || line[col + 1] == 'Y' || line[col + 1] == 'y')) ||
                    ((ch == 'X' || ch == 'x' || ch == 'Y' || ch == 'y') && col > 0 && line[col - 1] == ','))
                {
                    char reg = ch == ',' ? char.ToUpperInvariant(line[col + 1]) : char.ToUpperInvariant(ch);
                    tokenKey = "," + reg;
                    helpText = LOCALIZATION_HELPER.Format("ed.help.indexed", reg);
                    return true;
                }

                // Heksadecimalna adresa/vrednost $...
                int hexStart = col;
                while (hexStart > 0 && (Uri.IsHexDigit(line[hexStart]) || line[hexStart] == '$'))
                {
                    if (line[hexStart] == '$')
                        break;
                    hexStart--;
                }
                if (hexStart >= 0 && line[hexStart] == '$')
                {
                    int hexEnd = hexStart + 1;
                    while (hexEnd < line.Length && Uri.IsHexDigit(line[hexEnd]))
                        hexEnd++;

                    if (col >= hexStart && col < hexEnd && hexEnd > hexStart + 1)
                    {
                        string hexToken = "$" + line.Substring(hexStart + 1, hexEnd - hexStart - 1).ToUpperInvariant();
                        tokenKey = hexToken;

                        string numSuffix = ASSEMBLER_LIVE_ANALYZER.TryFormatNumericTooltip(hexToken, out string numInfo)
                            ? "\n" + numInfo
                            : string.Empty;

                        if (OraoRomReference.TryGetValue(hexToken, out string? romKey))
                        {
                            helpText = LOCALIZATION_HELPER.GetString(romKey) + numSuffix;
                            return true;
                        }

                        if (hexToken.Length == 5 && int.TryParse(hexToken[1..], System.Globalization.NumberStyles.HexNumber, null, out int addr))
                        {
                            if (addr >= 0x0400 && addr <= 0x5FFF)
                            {
                                helpText = LOCALIZATION_HELPER.Format("ed.help.ram_user", hexToken) + numSuffix;
                                return true;
                            }
                            if (addr >= 0x6000 && addr <= 0x7FFF)
                            {
                                helpText = LOCALIZATION_HELPER.Format("ed.help.ram_video", hexToken) + numSuffix;
                                return true;
                            }
                            if (addr >= 0x8800 && addr <= 0x8FFF)
                            {
                                helpText = LOCALIZATION_HELPER.Format("ed.help.io_speaker", hexToken) + numSuffix;
                                return true;
                            }
                        }

                        if (!string.IsNullOrEmpty(numInfo))
                        {
                            helpText = numInfo;
                            return true;
                        }
                        return false;
                    }
                }

                // Decimalna konstanta %... (npr. %12, %10)
                if (line[col] == '%' || char.IsAsciiDigit(line[col]))
                {
                    int decStart = col;
                    while (decStart > 0 && char.IsAsciiDigit(line[decStart - 1]))
                        decStart--;
                    if (decStart > 0 && line[decStart - 1] == '%')
                        decStart--;

                    if (decStart >= 0 && line[decStart] == '%')
                    {
                        int decEnd = decStart + 1;
                        while (decEnd < line.Length && char.IsAsciiDigit(line[decEnd]))
                            decEnd++;

                        if (col >= decStart && col < decEnd && decEnd > decStart + 1)
                        {
                            string decToken = line.Substring(decStart, decEnd - decStart);
                            if (ASSEMBLER_LIVE_ANALYZER.TryFormatNumericTooltip(decToken, out string decInfo))
                            {
                                tokenKey = decToken;
                                helpText = decInfo;
                                return true;
                            }
                        }
                    }
                }
            }

            // 2. Reč (6502 mnemonik, akumulator 'A' ili ORAO BASIC ključna reč/funkcija)
            if (char.IsLetter(line[col]) || (line[col] == '$' && col > 0 && char.IsLetter(line[col - 1])))
            {
                int start = col;
                while (start > 0 && (char.IsLetterOrDigit(line[start - 1]) || line[start - 1] == '$'))
                    start--;
                int end = col + 1;
                while (end < line.Length && (char.IsLetterOrDigit(line[end]) || line[end] == '$'))
                    end++;

                string word = line.Substring(start, end - start).ToUpperInvariant();
                tokenKey = word;

                if (_highlightPrefixedNumbers)
                {
                    if (word == "A")
                    {
                        helpText = LOCALIZATION_HELPER.GetString("ed.help.accum");
                        return true;
                    }
                    if (Mos6502Reference.TryGetValue(word, out string? mnemKey))
                    {
                        helpText = LOCALIZATION_HELPER.GetString(mnemKey);
                        return true;
                    }
                }
                else if (_parseMode.HasValue)
                {
                    if (OraoBasicReference.TryGetValue(word, out string? basicKey))
                    {
                        helpText = LOCALIZATION_HELPER.GetString(basicKey);
                        return true;
                    }
                }
            }
            else if (_parseMode.HasValue && line[col] == '?')
            {
                tokenKey = "?";
                helpText = LOCALIZATION_HELPER.GetString("ed.help.basic_q");
                return true;
            }

            return false;
        }

        private bool IsInsideCommentOrString(string line, int col)
        {
            bool inQuotes = false;
            for (int i = 0; i < line.Length && i <= col; i++)
            {
                if (!inQuotes && !string.IsNullOrEmpty(_commentPrefix) &&
                    string.Compare(line, i, _commentPrefix, 0, _commentPrefix.Length, StringComparison.Ordinal) == 0)
                {
                    return true;
                }

                if (!inQuotes && !string.IsNullOrEmpty(_lineCommentKeyword) &&
                    char.IsLetter(line[i]) &&
                    (i == 0 || !char.IsLetterOrDigit(line[i - 1])))
                {
                    int end = i;
                    while (end < line.Length && char.IsLetterOrDigit(line[end]))
                        end++;
                    if (string.Equals(line.Substring(i, end - i), _lineCommentKeyword, StringComparison.OrdinalIgnoreCase))
                        return col >= end;
                }

                if (line[i] == '"')
                {
                    if (i == col)
                        return true;
                    inQuotes = !inQuotes;
                }
            }
            return inQuotes;
        }

        private static readonly Dictionary<string, string> AssemblerDirectiveReference = new(StringComparer.OrdinalIgnoreCase)
        {
            [":START ADDRESS:"] = "ed.ref.dir.start_address",
            [":START:"] = "ed.ref.dir.start",
            [":END:"] = "ed.ref.dir.end",
            [":DATA:"] = "ed.ref.dir.data",
            [":END DATA:"] = "ed.ref.dir.end_data"

        };

        private static readonly Dictionary<string, string> OraoRomReference = new(StringComparer.OrdinalIgnoreCase)
        {
            ["$0218"] = "ed.ref.rom.0218",
            ["$0219"] = "ed.ref.rom.0219",
            ["$0280"] = "ed.ref.rom.0280",
            ["$0400"] = "ed.ref.rom.0400",
            ["$5FFF"] = "ed.ref.rom.5fff",
            ["$6000"] = "ed.ref.rom.6000",
            ["$7FFF"] = "ed.ref.rom.7fff",
            ["$8800"] = "ed.ref.rom.8800",
            ["$E000"] = "ed.ref.rom.e000",
            ["$E39D"] = "ed.ref.rom.e39d",
            ["$E4F4"] = "ed.ref.rom.e4f4",
            ["$E500"] = "ed.ref.rom.e500",
            ["$E5B0"] = "ed.ref.rom.e5b0",
            ["$E63B"] = "ed.ref.rom.e63b",
            ["$E71C"] = "ed.ref.rom.e71c",
            ["$E762"] = "ed.ref.rom.e762",
            ["$E79F"] = "ed.ref.rom.e79f",
            ["$E803"] = "ed.ref.rom.e803",
            ["$ED80"] = "ed.ref.rom.ed80",
            ["$EE65"] = "ed.ref.rom.ee65",
            ["$F3E4"] = "ed.ref.rom.f3e4",
            ["$F5F4"] = "ed.ref.rom.f5f4",
            ["$FE69"] = "ed.ref.rom.fe69",
            ["$FEBB"] = "ed.ref.rom.febb",
            ["$FF06"] = "ed.ref.rom.ff06",
            ["$FF89"] = "ed.ref.rom.ff89",
            ["$FFA7"] = "ed.ref.rom.ffa7",
            ["$FFF1"] = "ed.ref.rom.fff1"

        };

        private static readonly Dictionary<string, string> Mos6502Reference = new(StringComparer.OrdinalIgnoreCase)
        {
            ["ADC"] = "ed.ref.6502.adc",
            ["AND"] = "ed.ref.6502.and",
            ["ASL"] = "ed.ref.6502.asl",
            ["BCC"] = "ed.ref.6502.bcc",
            ["BCS"] = "ed.ref.6502.bcs",
            ["BEQ"] = "ed.ref.6502.beq",
            ["BIT"] = "ed.ref.6502.bit",
            ["BMI"] = "ed.ref.6502.bmi",
            ["BNE"] = "ed.ref.6502.bne",
            ["BPL"] = "ed.ref.6502.bpl",
            ["BRK"] = "ed.ref.6502.brk",
            ["BVC"] = "ed.ref.6502.bvc",
            ["BVS"] = "ed.ref.6502.bvs",
            ["CLC"] = "ed.ref.6502.clc",
            ["CLD"] = "ed.ref.6502.cld",
            ["CLI"] = "ed.ref.6502.cli",
            ["CLV"] = "ed.ref.6502.clv",
            ["CMP"] = "ed.ref.6502.cmp",
            ["CPX"] = "ed.ref.6502.cpx",
            ["CPY"] = "ed.ref.6502.cpy",
            ["DEC"] = "ed.ref.6502.dec",
            ["DEX"] = "ed.ref.6502.dex",
            ["DEY"] = "ed.ref.6502.dey",
            ["EOR"] = "ed.ref.6502.eor",
            ["INC"] = "ed.ref.6502.inc",
            ["INX"] = "ed.ref.6502.inx",
            ["INY"] = "ed.ref.6502.iny",
            ["JMP"] = "ed.ref.6502.jmp",
            ["JSR"] = "ed.ref.6502.jsr",
            ["LDA"] = "ed.ref.6502.lda",
            ["LDX"] = "ed.ref.6502.ldx",
            ["LDY"] = "ed.ref.6502.ldy",
            ["LSR"] = "ed.ref.6502.lsr",
            ["NOP"] = "ed.ref.6502.nop",
            ["ORA"] = "ed.ref.6502.ora",
            ["PHA"] = "ed.ref.6502.pha",
            ["PHP"] = "ed.ref.6502.php",
            ["PLA"] = "ed.ref.6502.pla",
            ["PLP"] = "ed.ref.6502.plp",
            ["ROL"] = "ed.ref.6502.rol",
            ["ROR"] = "ed.ref.6502.ror",
            ["RTI"] = "ed.ref.6502.rti",
            ["RTS"] = "ed.ref.6502.rts",
            ["SBC"] = "ed.ref.6502.sbc",
            ["SEC"] = "ed.ref.6502.sec",
            ["SED"] = "ed.ref.6502.sed",
            ["SEI"] = "ed.ref.6502.sei",
            ["STA"] = "ed.ref.6502.sta",
            ["STX"] = "ed.ref.6502.stx",
            ["STY"] = "ed.ref.6502.sty",
            ["TAX"] = "ed.ref.6502.tax",
            ["TAY"] = "ed.ref.6502.tay",
            ["TSX"] = "ed.ref.6502.tsx",
            ["TXA"] = "ed.ref.6502.txa",
            ["TXS"] = "ed.ref.6502.txs",
            ["TYA"] = "ed.ref.6502.tya"

        };

        private static readonly Dictionary<string, string> OraoBasicReference = new(StringComparer.OrdinalIgnoreCase)
        {
            ["PRINT"] = "ed.ref.bas.print",
            ["INPUT"] = "ed.ref.bas.input",
            ["LET"] = "ed.ref.bas.let",
            ["IF"] = "ed.ref.bas.if",
            ["FOR"] = "ed.ref.bas.for",
            ["NEXT"] = "ed.ref.bas.next",
            ["GOTO"] = "ed.ref.bas.goto",
            ["GOSUB"] = "ed.ref.bas.gosub",
            ["RETURN"] = "ed.ref.bas.return",
            ["REM"] = "ed.ref.bas.rem",
            ["DATA"] = "ed.ref.bas.data",
            ["READ"] = "ed.ref.bas.read",
            ["RESTORE"] = "ed.ref.bas.restore",
            ["DIM"] = "ed.ref.bas.dim",
            ["POKE"] = "ed.ref.bas.poke",
            ["PEEK"] = "ed.ref.bas.peek",
            ["USR"] = "ed.ref.bas.usr",
            ["PLOT"] = "ed.ref.bas.plot",
            ["DRAW"] = "ed.ref.bas.draw",
            ["MOVE"] = "ed.ref.bas.move",
            ["SMOVE"] = "ed.ref.bas.smove",
            ["CIR"] = "ed.ref.bas.cir",
            ["CLS"] = "ed.ref.bas.cls",
            ["CHAR"] = "ed.ref.bas.char",
            ["LETTER"] = "ed.ref.bas.letter",
            ["SOUND"] = "ed.ref.bas.sound",
            ["VDU"] = "ed.ref.bas.vdu",
            ["CRT"] = "ed.ref.bas.crt",
            ["MODE"] = "ed.ref.bas.mode",
            ["INV"] = "ed.ref.bas.inv",
            ["CUR"] = "ed.ref.bas.cur",
            ["INKEY"] = "ed.ref.bas.inkey",
            ["GET"] = "ed.ref.bas.get",
            ["DMEM"] = "ed.ref.bas.dmem",
            ["LMEM"] = "ed.ref.bas.lmem",
            ["RATE"] = "ed.ref.bas.rate",
            ["TGAP"] = "ed.ref.bas.tgap",
            ["SCREEN$"] = "ed.ref.bas.screen_str",
            ["CHR$"] = "ed.ref.bas.chr_str",
            ["ASC"] = "ed.ref.bas.asc",
            ["LEN"] = "ed.ref.bas.len",
            ["LEFT$"] = "ed.ref.bas.left_str",
            ["RIGHT$"] = "ed.ref.bas.right_str",
            ["MID$"] = "ed.ref.bas.mid_str",
            ["STR$"] = "ed.ref.bas.str_str",
            ["VAL"] = "ed.ref.bas.val",
            ["END"] = "ed.ref.bas.end",
            ["STOP"] = "ed.ref.bas.stop",
            ["ABS"] = "ed.ref.bas.abs",
            ["ATN"] = "ed.ref.bas.atn",
            ["COS"] = "ed.ref.bas.cos",
            ["EXP"] = "ed.ref.bas.exp",
            ["FRE"] = "ed.ref.bas.fre",
            ["INT"] = "ed.ref.bas.int",
            ["LOG"] = "ed.ref.bas.log",
            ["POS"] = "ed.ref.bas.pos",
            ["RND"] = "ed.ref.bas.rnd",
            ["SGN"] = "ed.ref.bas.sgn",
            ["SIN"] = "ed.ref.bas.sin",
            ["SPC"] = "ed.ref.bas.spc",
            ["SQR"] = "ed.ref.bas.sqr",
            ["TAB"] = "ed.ref.bas.tab",
            ["TAN"] = "ed.ref.bas.tan",
            ["OPENW"] = "ed.ref.bas.openw",
            ["OPENG"] = "ed.ref.bas.openg",
            ["CLOSEW"] = "ed.ref.bas.closew",
            ["CLOSEG"] = "ed.ref.bas.closeg",
            ["WRITE"] = "ed.ref.bas.write",
            ["AND"] = "ed.ref.bas.and",
            ["ATEOF"] = "ed.ref.bas.ateof",
            ["CLEAR"] = "ed.ref.bas.clear",
            ["COMM"] = "ed.ref.bas.comm",
            ["CONT"] = "ed.ref.bas.cont",
            ["DDT"] = "ed.ref.bas.ddt",
            ["DEF"] = "ed.ref.bas.def",
            ["DISK"] = "ed.ref.bas.disk",
            ["DOS"] = "ed.ref.bas.dos",
            ["DOSI"] = "ed.ref.bas.dosi",
            ["DOT"] = "ed.ref.bas.dot",
            ["EXIT"] = "ed.ref.bas.exit",
            ["FN"] = "ed.ref.bas.fn",
            ["GO"] = "ed.ref.bas.go",
            ["LIST"] = "ed.ref.bas.list",
            ["LNK"] = "ed.ref.bas.lnk",
            ["LOAD"] = "ed.ref.bas.load",
            ["NEW"] = "ed.ref.bas.new",
            ["NOT"] = "ed.ref.bas.not",
            ["ON"] = "ed.ref.bas.on",
            ["OR"] = "ed.ref.bas.or",
            ["PTR"] = "ed.ref.bas.ptr",
            ["RUN"] = "ed.ref.bas.run",
            ["SAVE"] = "ed.ref.bas.save",
            ["STEP"] = "ed.ref.bas.step",
            ["TAPE"] = "ed.ref.bas.tape",
            ["THEN"] = "ed.ref.bas.then",
            ["TO"] = "ed.ref.bas.to",
            ["WAIT"] = "ed.ref.bas.wait"

        };

        #endregion
    }
}