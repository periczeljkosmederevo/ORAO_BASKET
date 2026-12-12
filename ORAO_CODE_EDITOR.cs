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
        private static readonly Color ColorErrorLineBg = Color.FromArgb(255, 224, 224);

        private const int MaxUndoSteps = 250;
        private static readonly TimeSpan TypingGroupWindow = TimeSpan.FromMilliseconds(550);

        private readonly LineNumberGutter _gutter;
        private readonly InnerRichTextBox _editor;
        private readonly Panel _statusPanel;
        private readonly Label _statusLabel;
        private readonly ToolTip _gutterToolTip;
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
        private bool _hasCustomKeywords;
        private bool _highlightLabels;
        private bool _highlightPrefixedNumbers;
        private string _commentPrefix = string.Empty;
        private string _lineCommentKeyword = string.Empty;
        private BasicParseMode? _parseMode;
        private Func<string, Dictionary<int, string>>? _syntaxValidator;
        private ScrollBars _scrollBars = ScrollBars.Both;
        private int _lastHoverLine = -1;

        public new event KeyEventHandler? KeyDown;
        public new event KeyPressEventHandler? KeyPress;

        public OraoCodeEditor()
        {
            SuspendLayout();

            _gutterToolTip = new ToolTip();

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

        public void ConfigureOraoAssembler(Func<string, Dictionary<int, string>>? syntaxValidator = null)
        {
            _parseMode = null;
            _hasCustomKeywords = true;
            LoadKeywordsInternal(Orao6502Mnemonics);
            _commentPrefix = ";";
            _lineCommentKeyword = string.Empty;
            _highlightLabels = true;
            _highlightPrefixedNumbers = true;
            _syntaxValidator = syntaxValidator;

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
            if (_undoStack.Count == 0)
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
            if (_redoStack.Count == 0)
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

            int lineCount = Math.Max(1, _editor.Lines.Length);
            HighlightLineRange(0, lineCount - 1);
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
                        bool validLabel = string.Equals(inside, "START ADDRESS", StringComparison.OrdinalIgnoreCase);

                        if (!validLabel)
                        {
                            validLabel = true;
                            for (int k = 0; k < inside.Length; k++)
                            {
                                if (char.IsWhiteSpace(inside[k]))
                                {
                                    validLabel = false;
                                    break;
                                }
                            }
                        }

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

                if (_highlightPrefixedNumbers && (c == '#' || c == '$' || c == '%'))
                {
                    int start = i;
                    int scan = c == '#' ? i + 1 : i;

                    if (scan < len && line[scan] == '$')
                    {
                        scan++;
                        int hexStart = scan;
                        while (scan < len && Uri.IsHexDigit(line[scan]))
                            scan++;

                        if (scan > hexStart)
                        {
                            _editor.Select(lineStart + start, scan - start);
                            _editor.SelectionColor = ColorNumber;
                            i = scan;
                            continue;
                        }
                    }
                    else if (scan < len && line[scan] == '%')
                    {
                        scan++;
                        int binStart = scan;
                        while (scan < len && (line[scan] == '0' || line[scan] == '1'))
                            scan++;

                        if (scan > binStart)
                        {
                            _editor.Select(lineStart + start, scan - start);
                            _editor.SelectionColor = ColorNumber;
                            i = scan;
                            continue;
                        }
                    }
                    else if (c == '#' && scan < len && char.IsDigit(line[scan]))
                    {
                        while (scan < len && char.IsDigit(line[scan]))
                            scan++;

                        _editor.Select(lineStart + start, scan - start);
                        _editor.SelectionColor = ColorNumber;
                        i = scan;
                        continue;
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
                        _editor.Select(lineStart + start, len - start);
                        _editor.SelectionColor = ColorComment;
                        break;
                    }

                    if (_keywords.Contains(word))
                    {
                        _editor.Select(lineStart + start, i - start);
                        _editor.SelectionColor = ColorKeyword;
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
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  GREŠKA: {currentError}";
            }
            else if (_lineErrors.Count > 0)
            {
                int firstErrLine = _lineErrors.Keys.Min();
                _statusLabel.ForeColor = Color.FromArgb(185, 28, 28);
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  Greške: {_lineErrors.Count} (prva u liniji {firstErrLine + 1})";
            }
            else if (IsValidationActive)
            {
                _statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  Undo: {_undoStack.Count}  Redo: {_redoStack.Count}  |  Sintaksa OK";
            }
            else
            {
                _statusLabel.ForeColor = Color.FromArgb(55, 65, 81);
                _statusLabel.Text =
                    $"Linija: {currentLine + 1} / {lineCount}  |  Kolona: {column}  |  Undo: {_undoStack.Count}  Redo: {_redoStack.Count}";
            }
        }

        #endregion
    }
}