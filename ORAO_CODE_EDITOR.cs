/******************************************************************************
 * Class name    : ORAO CODE EDITOR                                           *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko used Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 12.12.2026                                                 *
 *                                                                            *
 * Class Description : Universal WinForms code editor control with:           *
 *                     - Automatic line-number gutter & active-line highlight *
 *                     - Multi-level Undo/Redo history (Ctrl+Z / Ctrl+Y)      *
 *                     - Configurable syntax highlighting:                    *
 *                       * ORAO BASIC ROM 13 preset via ParseMode             *
 *                       * ORAO MOS 6502 Assembler preset via                 *
 *                         ConfigureOraoAssembler(...)                        *
 *                       * Custom keywords, comments & validator delegate     *
 *                     - Optional live syntax checking via ParseMode or       *
 *                       custom SyntaxValidator delegate with red error-line  *
 *                       highlighting, gutter tooltips and status bar         *
 *                     - Plain-text paste enforcement                         *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  1.7.2018  , Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************/
/************************************
 * List Of Revisions                *
 ************************************
 ************************************/

using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace ORAO_BASKET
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
            // Standard BAS13.ROM keywords & functions
            "END", "FOR", "NEXT", "DATA", "INPUT", "DIM", "READ", "DDT", "LET",
            "GOTO", "GO", "RUN", "IF", "RESTORE", "GOSUB", "RETURN", "REM",
            "STOP", "ON", "DRAW", "WAIT", "LOAD", "SAVE", "DEF", "POKE", "PRINT",
            "CONT", "LIST", "CLEAR", "GET", "NEW", "TAB", "TO", "FN", "SPC",
            "THEN", "NOT", "STEP", "AND", "OR", "SGN", "INT", "ABS", "USR",
            "FRE", "POS", "SQR", "RND", "LOG", "EXP", "COS", "SIN", "TAN", "ATN",
            "PEEK", "LEN", "STR$", "VAL", "ASC", "CHR$", "LEFT$", "RIGHT$", "MID$",
            // Extended CRT13.ROM keywords & functions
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
        private readonly List<EditorSnapshot> _undoStack = new();
        private readonly List<EditorSnapshot> _redoStack = new();
        private readonly Dictionary<int, string> _lineErrors = new();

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
                _syntaxTimer.Dispose();
                _gutterToolTip.Dispose();
                _codeToolTip.Dispose();
            }
            base.Dispose(disposing);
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
                    ApplyFullDocumentFormattingAndValidation();
                    UpdateStatusBar();
                }
                else
                {
                    RunLiveSyntaxCheck();
                }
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

        public void ConfigureOraoAssembler(Func<string, Dictionary<int, string>>? syntaxValidator = null)
        {
            _parseMode = null;
            _hasCustomKeywords = true;
            LoadKeywordsInternal(Orao6502Mnemonics);
            _commentPrefix = ";";
            _lineCommentKeyword = string.Empty;
            _highlightLabels = true;
            _allowSpacesInLabels = true;
            _highlightPrefixedNumbers = true;
            _syntaxValidator = syntaxValidator;

            ApplyFullDocumentFormattingAndValidation();
            _gutter.Invalidate();
            UpdateStatusBar();
        }

        public void ConfigurePlainText()
        {
            _syntaxValidator = null;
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
                return;

            foreach (string kw in keywords)
            {
                if (!string.IsNullOrWhiteSpace(kw))
                    _keywords.Add(kw.Trim());
            }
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
            string plain = Clipboard.GetText(TextDataFormat.UnicodeText);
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
            if (e.KeyCode == Keys.F1 && !e.Control && !e.Alt && !e.Shift)
            {
                if (_showHelpTooltips && ShowQuickHelpAtCaret())
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
            }
            else
            {
                HideCodeToolTip();
            }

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

        private bool IsValidationActive => _enableLiveSyntaxCheck && (_syntaxValidator != null || _parseMode.HasValue);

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
                    if (hasError)
                    {
                        sb.Append(@"\highlight9 ");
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

                    if (hasError)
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

        private void AppendHighlightedLineRtf(StringBuilder sb, string line)
        {
            int len = line.Length;
            int i = 0;

            while (i < len)
            {
                if (!string.IsNullOrEmpty(_commentPrefix) &&
                    string.Compare(line, i, _commentPrefix, 0, _commentPrefix.Length, StringComparison.Ordinal) == 0)
                {
                    AppendRtfRun(sb, line, i, len - i, 3, false);
                    break;
                }

                char c = line[i];

                if (char.IsWhiteSpace(c))
                {
                    int wsStart = i;
                    while (i < len && char.IsWhiteSpace(line[i]))
                        i++;
                    AppendRtfRun(sb, line, wsStart, i - wsStart, 1, false);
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

                    AppendRtfRun(sb, line, start, i - start, 5, false);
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
                            AppendRtfRun(sb, line, i, closeIdx - i + 1, 4, true);
                            i = closeIdx + 1;
                            continue;
                        }
                    }

                    AppendRtfRun(sb, line, i, 1, 1, false);
                    i++;
                    continue;
                }

                if (_highlightPrefixedNumbers)
                {
                    if (c == '#' || c == '(' || c == ')')
                    {
                        AppendRtfRun(sb, line, i, 1, 8, true);
                        i++;
                        continue;
                    }

                    if (c == ',' && i + 1 < len &&
                        (line[i + 1] == 'X' || line[i + 1] == 'x' || line[i + 1] == 'Y' || line[i + 1] == 'y') &&
                        (i + 2 >= len || !char.IsLetterOrDigit(line[i + 2])))
                    {
                        AppendRtfRun(sb, line, i, 2, 8, true);
                        i += 2;
                        continue;
                    }

                    if (c == '$')
                    {
                        int start = i;
                        int scan = i + 1;
                        int hexStart = scan;
                        while (scan < len && Uri.IsHexDigit(line[scan]))
                            scan++;

                        if (scan > hexStart)
                        {
                            AppendRtfRun(sb, line, start, scan - start, 7, false);
                            i = scan;
                            continue;
                        }
                    }

                    if (c == '%')
                    {
                        int start = i;
                        int scan = i + 1;
                        int decStart = scan;
                        while (scan < len && char.IsDigit(line[scan]))
                            scan++;

                        if (scan > decStart)
                        {
                            AppendRtfRun(sb, line, start, scan - start, 6, false);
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

                    AppendRtfRun(sb, line, start, i - start, 6, false);
                    continue;
                }

                if (char.IsLetter(c))
                {
                    int start = i;
                    while (i < len && (char.IsLetterOrDigit(line[i]) || line[i] == '$'))
                        i++;

                    string word = line.Substring(start, i - start);
                    if (!string.IsNullOrEmpty(_lineCommentKeyword) &&
                        string.Equals(word, _lineCommentKeyword, StringComparison.OrdinalIgnoreCase))
                    {
                        if (_keywords.Contains(word))
                        {
                            AppendRtfRun(sb, line, start, i - start, 2, true);
                            if (i < len)
                            {
                                AppendRtfRun(sb, line, i, len - i, 3, false);
                            }
                        }
                        else
                        {
                            AppendRtfRun(sb, line, start, len - start, 3, false);
                        }
                        break;
                    }

                    if (_keywords.Contains(word))
                    {
                        AppendRtfRun(sb, line, start, i - start, 2, true);
                    }
                    else if (_highlightPrefixedNumbers &&
                             string.Equals(word, "A", StringComparison.OrdinalIgnoreCase))
                    {
                        AppendRtfRun(sb, line, start, i - start, 8, true);
                    }
                    else
                    {
                        AppendRtfRun(sb, line, start, i - start, 1, false);
                    }

                    continue;
                }

                AppendRtfRun(sb, line, i, 1, 1, false);
                i++;
            }
        }

        private void RunLiveSyntaxCheck()
        {
            var previousErrors = new Dictionary<int, string>(_lineErrors);

            if (IsValidationActive)
            {
                CollectSyntaxErrors();
            }
            else
            {
                _lineErrors.Clear();
            }

            if (DictionariesEqual(previousErrors, _lineErrors))
            {
                UpdateStatusBar();
                return;
            }

            var affected = new HashSet<int>(previousErrors.Keys);
            foreach (int key in _lineErrors.Keys)
                affected.Add(key);

            if (affected.Count > 0)
            {
                int minLine = affected.Min();
                int maxLine = Math.Min(affected.Max(), Math.Max(0, _editor.Lines.Length - 1));
                HighlightLineRange(minLine, maxLine);
            }

            _gutter.Invalidate();
            UpdateStatusBar();
        }

        private void CollectSyntaxErrors()
        {
            _lineErrors.Clear();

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

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                BasicParseResult lineResult = _syntaxParser.ParseSingleLine(lines[i], mode);
                if (!lineResult.IsValid)
                {
                    _lineErrors[i] = lineResult.ErrorMessage;
                }
            }

            BasicParseResult programResult = _syntaxParser.ParseProgram(_editor.Text, mode);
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

                    Color lineBg = _lineErrors.ContainsKey(lineIdx) ? ColorErrorLineBg : _editor.BackColor;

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
            int len = line.Length;
            int i = 0;

            while (i < len)
            {
                if (!string.IsNullOrEmpty(_commentPrefix) &&
                    string.Compare(line, i, _commentPrefix, 0, _commentPrefix.Length, StringComparison.Ordinal) == 0)
                {
                    _editor.Select(lineStart + i, len - i);
                    _editor.SelectionColor = ColorComment;
                    break;
                }

                char c = line[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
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

                    _editor.Select(lineStart + start, i - start);
                    _editor.SelectionColor = ColorString;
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
                            _editor.Select(lineStart + i, closeIdx - i + 1);
                            _editor.SelectionColor = ColorLabel;
                            _editor.SelectionFont = boldFont;
                            i = closeIdx + 1;
                            continue;
                        }
                    }

                    i++;
                    continue;
                }

                if (_highlightPrefixedNumbers)
                {
                    if (c == '#')
                    {
                        _editor.Select(lineStart + i, 1);
                        _editor.SelectionColor = ColorAddressing;
                        _editor.SelectionFont = boldFont;
                        i++;
                        continue;
                    }

                    if (c == '(' || c == ')')
                    {
                        _editor.Select(lineStart + i, 1);
                        _editor.SelectionColor = ColorAddressing;
                        _editor.SelectionFont = boldFont;
                        i++;
                        continue;
                    }

                    if (c == ',' && i + 1 < len &&
                        (line[i + 1] == 'X' || line[i + 1] == 'x' || line[i + 1] == 'Y' || line[i + 1] == 'y') &&
                        (i + 2 >= len || !char.IsLetterOrDigit(line[i + 2])))
                    {
                        _editor.Select(lineStart + i, 2);
                        _editor.SelectionColor = ColorAddressing;
                        _editor.SelectionFont = boldFont;
                        i += 2;
                        continue;
                    }

                    if (c == '$')
                    {
                        int start = i;
                        int scan = i + 1;
                        int hexStart = scan;
                        while (scan < len && Uri.IsHexDigit(line[scan]))
                            scan++;

                        if (scan > hexStart)
                        {
                            _editor.Select(lineStart + start, scan - start);
                            _editor.SelectionColor = ColorHexValue;
                            i = scan;
                            continue;
                        }
                    }

                    if (c == '%')
                    {
                        int start = i;
                        int scan = i + 1;
                        int decStart = scan;
                        while (scan < len && char.IsDigit(line[scan]))
                            scan++;

                        if (scan > decStart)
                        {
                            _editor.Select(lineStart + start, scan - start);
                            _editor.SelectionColor = ColorNumber;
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

                    _editor.Select(lineStart + start, i - start);
                    _editor.SelectionColor = ColorNumber;
                    continue;
                }

                if (char.IsLetter(c))
                {
                    int start = i;
                    while (i < len && (char.IsLetterOrDigit(line[i]) || line[i] == '$'))
                        i++;

                    string word = line.Substring(start, i - start);
                    if (!string.IsNullOrEmpty(_lineCommentKeyword) &&
                        string.Equals(word, _lineCommentKeyword, StringComparison.OrdinalIgnoreCase))
                    {
                        if (_keywords.Contains(word))
                        {
                            _editor.Select(lineStart + start, i - start);
                            _editor.SelectionColor = ColorKeyword;
                            _editor.SelectionFont = boldFont;
                            if (i < len)
                            {
                                _editor.Select(lineStart + i, len - i);
                                _editor.SelectionColor = ColorComment;
                            }
                        }
                        else
                        {
                            _editor.Select(lineStart + start, len - start);
                            _editor.SelectionColor = ColorComment;
                        }
                        break;
                    }

                    if (_keywords.Contains(word))
                    {
                        _editor.Select(lineStart + start, i - start);
                        _editor.SelectionColor = ColorKeyword;
                        _editor.SelectionFont = boldFont;
                    }
                    else if (_highlightPrefixedNumbers &&
                             string.Equals(word, "A", StringComparison.OrdinalIgnoreCase))
                    {
                        _editor.Select(lineStart + start, i - start);
                        _editor.SelectionColor = ColorAddressing;
                        _editor.SelectionFont = boldFont;
                    }

                    continue;
                }

                i++;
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
                bool isCurrent = line == currentLine;

                if (hasError)
                {
                    g.FillRectangle(errorBgBrush, 0, pos.Y, _gutter.Width - 1, lineHeight);
                }
                else if (isCurrent)
                {
                    g.FillRectangle(activeBgBrush, 0, pos.Y, _gutter.Width - 1, lineHeight);
                }

                Color textColor = hasError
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
                _gutterToolTip.SetToolTip(_gutter, $"Linija {line + 1}: {errorMsg}");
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
                    ? $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  GREŠKA! ({_lineErrors.Count} ukupno)"
                    : $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  GREŠKA!";
                _gutterToolTip.SetToolTip(_statusLabel, $"Linija {currentLine + 1}: {currentError}");
            }
            else if (_lineErrors.Count > 0)
            {
                int firstErrLine = _lineErrors.Keys.Min();
                _statusLabel.ForeColor = Color.FromArgb(185, 28, 28);
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  GREŠKA! ({_lineErrors.Count}, prva u liniji {firstErrLine + 1})";
                _gutterToolTip.SetToolTip(_statusLabel, $"Linija {firstErrLine + 1}: {_lineErrors[firstErrLine]}");
            }
            else if (IsValidationActive)
            {
                _statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  Undo: {_undoStack.Count}  Redo: {_redoStack.Count}  |  Sintaksa OK";
                _gutterToolTip.SetToolTip(_statusLabel, string.Empty);
            }
            else
            {
                _statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  Undo: {_undoStack.Count}  Redo: {_redoStack.Count}";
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
                _codeToolTip.Show($"GREŠKA (linija {lineIndex + 1}):\n{lineError}", _editor, e.X + 14, e.Y + 20, 12000);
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

        private bool ShowQuickHelpAtCaret()
        {
            if (_editor.TextLength == 0)
                return false;

            int charIndex = Math.Clamp(_editor.SelectionStart, 0, Math.Max(0, _editor.TextLength - 1));
            int lineIndex = _editor.GetLineFromCharIndex(charIndex);
            string tokenKey = string.Empty;
            string helpText = string.Empty;

            if (_lineErrors.TryGetValue(lineIndex, out string? lineError))
            {
                tokenKey = "__LINE_ERROR__";
                helpText = $"GREŠKA (linija {lineIndex + 1}):\n{lineError}";
            }
            else if (!TryGetHelpForPosition(charIndex, out tokenKey, out helpText) && charIndex > 0)
            {
                TryGetHelpForPosition(charIndex - 1, out tokenKey, out helpText);
            }

            if (string.IsNullOrEmpty(helpText))
                return false;

            Point pt = _editor.GetPositionFromCharIndex(_editor.SelectionStart);
            int lineHeight = Math.Max(16, (int)Math.Ceiling(_editor.Font.GetHeight()));
            _lastHelpLine = _editor.GetLineFromCharIndex(charIndex);
            _lastHelpToken = tokenKey;
            _codeToolTip.Show(helpText, _editor, Math.Max(0, pt.X), Math.Max(0, pt.Y + lineHeight + 4), 12000);
            return true;
        }

        private bool TryGetHelpForPosition(int charIndex, out string tokenKey, out string helpText)
        {
            tokenKey = string.Empty;
            helpText = string.Empty;

            if (charIndex < 0 || charIndex >= _editor.TextLength)
                return false;

            int lineIndex = _editor.GetLineFromCharIndex(charIndex);
            string[] lines = _editor.Lines;
            if (lineIndex < 0 || lineIndex >= lines.Length)
                return false;

            string line = lines[lineIndex];
            int lineStart = _editor.GetFirstCharIndexFromLine(lineIndex);
            int col = charIndex - lineStart;
            if (col < 0 || col >= line.Length)
                return false;

            if (IsInsideCommentOrString(line, col))
                return false;

            // 1. Assembler-specific help (when _highlightPrefixedNumbers is enabled)
            if (_highlightPrefixedNumbers)
            {
                // Directives / labels :...:
                int leftColon = line.LastIndexOf(':', col);
                if (leftColon >= 0)
                {
                    int rightColon = line.IndexOf(':', leftColon + 1);
                    if (rightColon > leftColon && col <= rightColon)
                    {
                        string directive = line.Substring(leftColon, rightColon - leftColon + 1).Trim().ToUpperInvariant();
                        tokenKey = directive;
                        if (AssemblerDirectiveReference.TryGetValue(directive, out string? dirHelp))
                        {
                            helpText = dirHelp;
                            return true;
                        }
                        helpText = $"{directive} — Korisnička labela za skokove ili podatke.";
                        return true;
                    }
                }

                // Addressing mode punctuation: #, (, ), ,X, ,Y
                char ch = line[col];
                if (ch == '#')
                {
                    tokenKey = "#";
                    helpText = "# — Neposredno (Immediate) adresiranje: vrednost operanda se zadaje direktno (npr. #$00, #%12, #\"!\").";
                    return true;
                }
                if (ch == '(' || ch == ')')
                {
                    tokenKey = "()";
                    helpText = "( ) — Indirektno / indeksirano indirektno adresiranje: npr. ($00,X), ($00),Y ili JMP ($FFFC).";
                    return true;
                }
                if ((ch == ',' && col + 1 < line.Length && (line[col + 1] == 'X' || line[col + 1] == 'x' || line[col + 1] == 'Y' || line[col + 1] == 'y')) ||
                    ((ch == 'X' || ch == 'x' || ch == 'Y' || ch == 'y') && col > 0 && line[col - 1] == ','))
                {
                    char reg = ch == ',' ? char.ToUpperInvariant(line[col + 1]) : char.ToUpperInvariant(ch);
                    tokenKey = "," + reg;
                    helpText = $",{reg} — Indeksirano adresiranje registrom {reg}: efektivna adresa je baza + {reg}.";
                    return true;
                }

                // Hex address/value $...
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

                        if (OraoRomReference.TryGetValue(hexToken, out string? romHelp))
                        {
                            helpText = romHelp;
                            return true;
                        }

                        if (hexToken.Length == 5 && int.TryParse(hexToken[1..], System.Globalization.NumberStyles.HexNumber, null, out int addr))
                        {
                            if (addr >= 0x0400 && addr <= 0x5FFF)
                            {
                                helpText = $"{hexToken} — Korisnički RAM ($0400–$5FFF, 23 KB).";
                                return true;
                            }
                            if (addr >= 0x6000 && addr <= 0x7FFF)
                            {
                                helpText = $"{hexToken} — Video RAM ($6000–$7FFF, 256×256 px / 32×32 znaka).";
                                return true;
                            }
                            if (addr >= 0x8800 && addr <= 0x8FFF)
                            {
                                helpText = $"{hexToken} — Zvučnik I/O ($8800–$8FFF).";
                                return true;
                            }
                        }
                        return false;
                    }
                }
            }

            // 2. Word token (6502 mnemonic, Accumulator 'A', or ORAO BASIC keyword/function)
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
                        helpText = "A — Akumulatorsko adresiranje: instrukcija deluje direktno nad registrom A (npr. ASL A, LSR A, ROL A, ROR A).";
                        return true;
                    }
                    if (Mos6502Reference.TryGetValue(word, out string? mnemHelp))
                    {
                        helpText = mnemHelp;
                        return true;
                    }
                }
                else if (_parseMode.HasValue)
                {
                    if (OraoBasicReference.TryGetValue(word, out string? basicHelp))
                    {
                        helpText = basicHelp;
                        return true;
                    }
                }
            }
            else if (_parseMode.HasValue && line[col] == '?')
            {
                tokenKey = "?";
                helpText = "? — Skraćeni oblik naredbe PRINT u ORAO BASIC-u.";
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
                        return true;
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
            [":START ADDRESS:"] = ":START ADDRESS: $HHLL — Početna memorijska adresa na koju se smešta naredni blok koda ili podataka.",
            [":START:"] = ":START: — Početna labela glavnog asemblerskog potprograma.",
            [":END:"] = ":END: — Završna labela asemblerskog potprograma (obično prati RTS).",
            [":DATA:"] = ":DATA: — Početak bloka sirovih podataka (bajtova/stringova).",
            [":END DATA:"] = ":END DATA: — Kraj bloka sirovih podataka."
        };

        private static readonly Dictionary<string, string> OraoRomReference = new(StringComparer.OrdinalIgnoreCase)
        {
            ["$0218"] = "$0218–$0219 — Vektor za OUTCH rutinu (koristi ga skok preko $FFF1).",
            ["$0219"] = "$0218–$0219 — Viši bajt vektora za OUTCH rutinu.",
            ["$0280"] = "$0280–$037F — Bafer zaglavlja (header) za rad sa kasetom.",
            ["$0400"] = "$0400 — Početak korisničkog RAM-a ($0400–$5FFF, 23 KB).",
            ["$5FFF"] = "$5FFF — Kraj korisničkog RAM-a ($0400–$5FFF).",
            ["$6000"] = "$6000 — Početak Video RAM-a ($6000–$7FFF, 256×256 px / 32×32 znaka).",
            ["$7FFF"] = "$7FFF — Kraj Video RAM-a ($6000–$7FFF).",
            ["$8800"] = "$8800 — Zvučnik (Speaker I/O, opseg $8800–$8FFF).",
            ["$E000"] = "$E000 — Početak sistemskog ROM-a (CRT13.ROM) i generatora znakova.",
            ["$E39D"] = "$E39D — Pozicioniranje kursora na ekranu ($EB = red, $E9 = kolona).",
            ["$E4F4"] = "$E4F4 — BEEP: kratak zvučni signal.",
            ["$E500"] = "$E500 — INCH: čekanje i čitanje tastera bez prikaza na ekranu (rezultat u A).",
            ["$E5B0"] = "$E5B0 — Provera tastature bez čekanja (Carry = 1 ako je taster pritisnut).",
            ["$E63B"] = "$E63B — STROUT: ispis stringa na adresi A/Y završenog bajtom $04.",
            ["$E71C"] = "$E71C — INCHE: čitanje tastera sa tastature uz ispis (echo) na ekranu.",
            ["$E762"] = "$E762 — OUTCH: ispis jednog znaka iz registra A na ekran.",
            ["$E79F"] = "$E79F — PADDLE: očitavanje analognog ulaza / palice.",
            ["$E803"] = "$E803 — Ispis bajta iz registra A u heksadecimalnom obliku.",
            ["$ED80"] = "$ED80 — Snimanje bloka podataka na kasetu.",
            ["$EE65"] = "$EE65 — Učitavanje bloka podataka sa kasete.",
            ["$F3E4"] = "$F3E4 — Snimanje zaglavlja (header) na kasetu ($0280–$037F).",
            ["$F5F4"] = "$F5F4 — Učitavanje zaglavlja (header) sa kasete.",
            ["$FE69"] = "$FE69 — PLOT: crtanje tačke na ekranu (koordinate u $E2, $E3).",
            ["$FEBB"] = "$FEBB — DRAW: crtanje linije na ekranu (koordinate u $E2–$E5).",
            ["$FF06"] = "$FF06 — CIR: crtanje kružnice (centar $E2, $E3; poluprečnik $F8).",
            ["$FF89"] = "$FF89 — RESET: hladan start / reset sistema.",
            ["$FFA7"] = "$FFA7 — MONITOR: povratak u sistemski monitor.",
            ["$FFF1"] = "$FFF1 — OUTCH skok preko vektora ($0218–$0219)."
        };

        private static readonly Dictionary<string, string> Mos6502Reference = new(StringComparer.OrdinalIgnoreCase)
        {
            ["ADC"] = "ADC — Add with Carry: A + M + C -> A (zastavice: N, Z, C, V).",
            ["AND"] = "AND — Logical AND: A & M -> A (zastavice: N, Z).",
            ["ASL"] = "ASL — Arithmetic Shift Left: pomera bitove ulevo za 1 (zastavice: N, Z, C).",
            ["BCC"] = "BCC — Branch if Carry Clear: skok ako je C = 0.",
            ["BCS"] = "BCS — Branch if Carry Set: skok ako je C = 1.",
            ["BEQ"] = "BEQ — Branch if Equal: skok ako je Z = 1 (rezultat nula).",
            ["BIT"] = "BIT — Bit Test: testira bitove A & M bez promene A (zastavice: N, V, Z).",
            ["BMI"] = "BMI — Branch if Minus: skok ako je N = 1 (negativno).",
            ["BNE"] = "BNE — Branch if Not Equal: skok ako je Z = 0 (različito od nule).",
            ["BPL"] = "BPL — Branch if Plus: skok ako je N = 0 (pozitivno / nula).",
            ["BRK"] = "BRK — Force Interrupt: softverski prekid (IRQ), čuva PC i P na steku.",
            ["BVC"] = "BVC — Branch if Overflow Clear: skok ako je V = 0.",
            ["BVS"] = "BVS — Branch if Overflow Set: skok ako je V = 1.",
            ["CLC"] = "CLC — Clear Carry Flag: postavlja C = 0.",
            ["CLD"] = "CLD — Clear Decimal Mode: postavlja D = 0 (binarna aritmetika).",
            ["CLI"] = "CLI — Clear Interrupt Disable: postavlja I = 0 (dozvoljava IRQ).",
            ["CLV"] = "CLV — Clear Overflow Flag: postavlja V = 0.",
            ["CMP"] = "CMP — Compare Accumulator: poredi A - M (zastavice: N, Z, C).",
            ["CPX"] = "CPX — Compare X Register: poredi X - M (zastavice: N, Z, C).",
            ["CPY"] = "CPY — Compare Y Register: poredi Y - M (zastavice: N, Z, C).",
            ["DEC"] = "DEC — Decrement Memory: M - 1 -> M (zastavice: N, Z).",
            ["DEX"] = "DEX — Decrement X Register: X - 1 -> X (zastavice: N, Z).",
            ["DEY"] = "DEY — Decrement Y Register: Y - 1 -> Y (zastavice: N, Z).",
            ["EOR"] = "EOR — Exclusive OR: A ^ M -> A (zastavice: N, Z).",
            ["INC"] = "INC — Increment Memory: M + 1 -> M (zastavice: N, Z).",
            ["INX"] = "INX — Increment X Register: X + 1 -> X (zastavice: N, Z).",
            ["INY"] = "INY — Increment Y Register: Y + 1 -> Y (zastavice: N, Z).",
            ["JMP"] = "JMP — Jump: bezuslovni skok na zadatu adresu.",
            ["JSR"] = "JSR — Jump to Subroutine: poziv potprograma (čuva povratnu adresu na steku).",
            ["LDA"] = "LDA — Load Accumulator: učitava vrednost u registar A (zastavice: N, Z).",
            ["LDX"] = "LDX — Load X Register: učitava vrednost u registar X (zastavice: N, Z).",
            ["LDY"] = "LDY — Load Y Register: učitava vrednost u registar Y (zastavice: N, Z).",
            ["LSR"] = "LSR — Logical Shift Right: pomera bitove udesno za 1 (zastavice: N=0, Z, C).",
            ["NOP"] = "NOP — No Operation: prazna operacija (2 ciklusa).",
            ["ORA"] = "ORA — Logical Inclusive OR: A | M -> A (zastavice: N, Z).",
            ["PHA"] = "PHA — Push Accumulator: stavlja A na stek.",
            ["PHP"] = "PHP — Push Processor Status: stavlja status registar P na stek.",
            ["PLA"] = "PLA — Pull Accumulator: skida vrednost sa steka u A (zastavice: N, Z).",
            ["PLP"] = "PLP — Pull Processor Status: skida status registar P sa steka.",
            ["ROL"] = "ROL — Rotate Left: rotira bitove ulevo kroz Carry (zastavice: N, Z, C).",
            ["ROR"] = "ROR — Rotate Right: rotira bitove udesno kroz Carry (zastavice: N, Z, C).",
            ["RTI"] = "RTI — Return from Interrupt: povratak iz prekidne rutine.",
            ["RTS"] = "RTS — Return from Subroutine: povratak iz potprograma pozvanog sa JSR.",
            ["SBC"] = "SBC — Subtract with Carry: A - M - (1 - C) -> A (zastavice: N, Z, C, V).",
            ["SEC"] = "SEC — Set Carry Flag: postavlja C = 1.",
            ["SED"] = "SED — Set Decimal Flag: postavlja D = 1 (BCD režim).",
            ["SEI"] = "SEI — Set Interrupt Disable: postavlja I = 1 (zabranjuje IRQ).",
            ["STA"] = "STA — Store Accumulator: upisuje A u memoriju.",
            ["STX"] = "STX — Store X Register: upisuje X u memoriju.",
            ["STY"] = "STY — Store Y Register: upisuje Y u memoriju.",
            ["TAX"] = "TAX — Transfer A to X: kopira A u X (zastavice: N, Z).",
            ["TAY"] = "TAY — Transfer A to Y: kopira A u Y (zastavice: N, Z).",
            ["TSX"] = "TSX — Transfer Stack Pointer to X: kopira SP u X (zastavice: N, Z).",
            ["TXA"] = "TXA — Transfer X to A: kopira X u A (zastavice: N, Z).",
            ["TXS"] = "TXS — Transfer X to Stack Pointer: kopira X u SP.",
            ["TYA"] = "TYA — Transfer Y to A: kopira Y u A (zastavice: N, Z)."
        };

        private static readonly Dictionary<string, string> OraoBasicReference = new(StringComparer.OrdinalIgnoreCase)
        {
            ["PRINT"] = "PRINT (ili ?) — Ispisuje tekst, brojeve ili izraze na ekran.",
            ["INPUT"] = "INPUT [\"prompt\";] var — Učitava unos sa tastature u promenljivu.",
            ["LET"] = "LET var = izraz — Dodeljuje vrednost promenljivoj (LET je opciono).",
            ["IF"] = "IF uslov THEN naredba/linija — Uslovno izvršavanje.",
            ["FOR"] = "FOR var = početak TO kraj [STEP korak] — Početak petlje.",
            ["NEXT"] = "NEXT [var] — Kraj FOR petlje.",
            ["GOTO"] = "GOTO linija — Bezuslovni skok na broj linije.",
            ["GOSUB"] = "GOSUB linija — Poziv potprograma (povratak sa RETURN).",
            ["RETURN"] = "RETURN — Povratak iz potprograma pozvanog sa GOSUB.",
            ["REM"] = "REM komentar — Komentar do kraja linije.",
            ["DATA"] = "DATA v1, v2, ... — Podaci za čitanje naredbom READ.",
            ["READ"] = "READ var1, var2, ... — Čita naredne vrednosti iz DATA blokova.",
            ["RESTORE"] = "RESTORE [linija] — Vraća pokazivač za READ na početak DATA.",
            ["DIM"] = "DIM niz(dim1[, dim2]) — Deklariše dimenzije niza.",
            ["POKE"] = "POKE adresa, bajt — Upisuje bajt (0–255) na memorijsku adresu.",
            ["PEEK"] = "PEEK(adresa) — Čita bajt (0–255) sa memorijske adrese.",
            ["USR"] = "USR(x) — Poziva mašinski potprogram preko USR vektora.",
            ["PLOT"] = "PLOT x, y — Crta tačku na koordinatama (x, y).",
            ["DRAW"] = "DRAW x, y — Crta liniju od tekuće pozicije do (x, y).",
            ["MOVE"] = "MOVE x, y — Pomera grafički kursor na (x, y) bez crtanja.",
            ["SMOVE"] = "SMOVE x, y — Postavlja tekstualni/ekranski kursor na (x, y).",
            ["CIR"] = "CIR r — Crta kružnicu poluprečnika r oko tekuće pozicije.",
            ["CLS"] = "CLS — Briše ekran.",
            ["CHAR"] = "CHAR kod — Ispisuje znak zadat kodom.",
            ["LETTER"] = "LETTER znak/kod — Grafički ispis znaka u većoj razmeri.",
            ["SOUND"] = "SOUND frekv, trajanje — Reprodukuje ton preko zvučnika.",
            ["VDU"] = "VDU [x1, y1, x2, y2] — Postavlja ili resetuje tekstualni prozor.",
            ["CRT"] = "CRT mode — Podešava režim prikaza ekrana.",
            ["MODE"] = "MODE m — Bira režim rada ekrana.",
            ["INV"] = "INV — Uključuje/isključuje inverzni prikaz teksta.",
            ["CUR"] = "CUR — Upravlja prikazom kursora.",
            ["INKEY"] = "INKEY — Vraća kod trenutno pritisnutog tastera bez čekanja.",
            ["GET"] = "GET var — Čita jedan znak sa tastature bez čekanja.",
            ["DMEM"] = "DMEM adr1, adr2, opseg — Dump memorije na ekran/uređaj.",
            ["LMEM"] = "LMEM adr [, bajt] — Prikaz/izmena memorije.",
            ["RATE"] = "RATE r — Podešava brzinu prenosa / tastature.",
            ["TGAP"] = "TGAP t — Podešava pauzu za kasetu.",
            ["SCREEN$"] = "SCREEN$(x, y) — Vraća znak na poziciji (x, y) ekrana.",
            ["CHR$"] = "CHR$(n) — Pretvara ASCII/YUSCII kod n u jednoslovni string.",
            ["ASC"] = "ASC(s$) — Vraća kod prvog znaka stringa s$.",
            ["LEN"] = "LEN(s$) — Vraća dužinu stringa s$.",
            ["LEFT$"] = "LEFT$(s$, n) — Vraća prvih n znakova stringa s$.",
            ["RIGHT$"] = "RIGHT$(s$, n) — Vraća poslednjih n znakova stringa s$.",
            ["MID$"] = "MID$(s$, p[, n]) — Vraća podstring od pozicije p.",
            ["STR$"] = "STR$(x) — Pretvara broj x u string.",
            ["VAL"] = "VAL(s$) — Pretvara string s$ u broj.",
            ["END"] = "END — Završava izvršavanje BASIC programa.",
            ["STOP"] = "STOP — Zaustavlja program uz mogućnost nastavka sa CONT."
        };

        #endregion
    }
}