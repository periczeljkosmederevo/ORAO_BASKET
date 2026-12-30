/******************************************************************************
 * Class name    : VirtualPrinterForm                                         *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * WinForms prozor koji prikazuje beskonačni papir matričnog                  *
 * štampača PEL P-40 / P-80 sa animacijom uvlačenja i štampom.                *
 *                                                                            *
 *                                                     All the best,          *
 *                                                     Author                 *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  27.12.2026, Perić Željko                                  *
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
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/

/****************************************
 * List Of Revisions                    *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 29.12.2026                  *
 * Faza 3 optimizacije: keširanje GDI+  *
 * Brush/Pen/Font resursa u Paint i     *
 * Print rutinama uz uredno oslobađanje  *
 * u Dispose().                         *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 27.12.2026                  *
 * Dodato zaglavlje i izvršena revizija *
 * komentara na srpskoj latinici.       *
 ****************************************/

using ORAO_BASKET.EMULATOR.IO;
using ORAO_BASKET.HELPERS;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;

namespace ORAO_BASKET.EMULATOR.Controls
{
    /// <summary>
    /// WinForms prozor koji prikazuje beskonačni papir matričnog štampača PEL P-40 / P-80.
    /// Zatvaranje ovog prozora (X) samo sakriva prikaz; ne isključuje štampač niti prekida vezu.
    /// </summary>
    public sealed class VirtualPrinterForm : Form
    {
        private readonly VirtualPrinterEngine _engine;
        private readonly TractorPaperCanvas _canvas;
        private readonly ToolStripLabel _ledIndicator;
        private readonly ToolStripButton _btnYuAscii;
        private readonly ToolStripButton _btnAutoScroll;
        private readonly ToolStripButton _btnFeed;
        private readonly ToolStripButton _btnCopy;
        private readonly ToolStripButton _btnSave;
        private readonly ToolStripButton _btnPrint;
        private readonly ToolStripButton _btnClear;
        private readonly ToolStripStatusLabel _lblStatus;
        private PrinterModel _lastModel;

        private int _printLineIndex;

        private readonly SolidBrush _ledOffBrush = new(Color.FromArgb(160, 48, 48));
        private readonly SolidBrush _ledOnlineBrush = new(Color.FromArgb(46, 204, 86));
        private readonly SolidBrush _ledOfflineBrush = new(Color.FromArgb(235, 175, 55));
        private readonly Pen _ledOffPen = new(Color.FromArgb(100, 28, 28), 1.2f);
        private readonly Pen _ledOnlinePen = new(Color.FromArgb(25, 125, 50), 1.2f);
        private readonly Pen _ledOfflinePen = new(Color.FromArgb(155, 110, 25), 1.2f);
        private readonly SolidBrush _ledHighlightBrush = new(Color.FromArgb(140, 255, 255, 255));

        public VirtualPrinterForm(VirtualPrinterEngine engine)
        {
            _engine = engine ?? throw new ArgumentNullException(nameof(engine));

            MinimumSize = new Size(280, 260);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(40, 44, 52);
            _lastModel = _engine.Model;

            var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, RenderMode = ToolStripRenderMode.System };

            _ledIndicator = new ToolStripLabel
            {
                AutoSize = false,
                Size = new Size(20, 20),
                Margin = new Padding(4, 2, 4, 2),
                BackColor = Color.Transparent
            };
            _ledIndicator.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool powered = _engine.IsPoweredOn;
                bool online = powered && _engine.IsOnline;
                SolidBrush brush = !powered ? _ledOffBrush : (online ? _ledOnlineBrush : _ledOfflineBrush);
                Pen pen = !powered ? _ledOffPen : (online ? _ledOnlinePen : _ledOfflinePen);
                g.FillEllipse(brush, 4, 4, 12, 12);
                g.DrawEllipse(pen, 4, 4, 12, 12);
                g.FillEllipse(_ledHighlightBrush, 6.5f, 6f, 4f, 3.5f);
            };

            _btnYuAscii = new ToolStripButton { Checked = _engine.YuAsciiEnabled, CheckOnClick = true };
            _btnYuAscii.CheckedChanged += (_, _) => _engine.YuAsciiEnabled = _btnYuAscii.Checked;

            _btnAutoScroll = new ToolStripButton { Checked = true, CheckOnClick = true };

            _btnFeed = new ToolStripButton();
            _btnFeed.Click += (_, _) => _engine.FormFeed();

            _btnCopy = new ToolStripButton();
            _btnCopy.Click += (_, _) =>
            {
                var txt = _engine.GetPlainText();
                if (!string.IsNullOrEmpty(txt))
                    Clipboard.SetText(txt);
            };

            _btnSave = new ToolStripButton();
            _btnSave.Click += (_, _) => SaveAsText();

            _btnPrint = new ToolStripButton();
            _btnPrint.Click += (_, _) => PrintToWindows();

            _btnClear = new ToolStripButton();
            _btnClear.Click += (_, _) => _engine.Reset(clearPaper: true);

            toolbar.Items.AddRange(new ToolStripItem[]
            {
                _ledIndicator,
                new ToolStripSeparator(),
                _btnYuAscii,
                _btnAutoScroll,
                new ToolStripSeparator(),
                _btnFeed,
                _btnCopy,
                _btnSave,
                _btnPrint,
                new ToolStripSeparator(),
                _btnClear
            });

            _canvas = new TractorPaperCanvas(_engine);

            var statusStrip = new StatusStrip
            {
                BackColor = Color.FromArgb(30, 34, 40),
                ForeColor = Color.WhiteSmoke
            };
            _lblStatus = new ToolStripStatusLabel
            {
                ForeColor = Color.WhiteSmoke
            };
            statusStrip.Items.Add(_lblStatus);

            Controls.Add(_canvas);
            Controls.Add(toolbar);
            Controls.Add(statusStrip);

            _engine.OutputChanged += OnEngineOutputChanged;
            _engine.StateChanged += OnEngineStateChanged;
            _engine.PowerOnInitialized += OnPowerOnInitialized;
            _engine.FormFeedTriggered += OnFormFeedTriggered;
            LOCALIZATION_HELPER.LanguageChanged += OnLanguageChanged;

            ApplyLocalization();
            FitWindowToPaper();
        }

        private void OnPowerOnInitialized(bool feedNewPage)
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnPowerOnInitialized(feedNewPage)));
                return;
            }
            if (feedNewPage)
                _canvas.StartPowerOnAnimation();
        }

        private void OnFormFeedTriggered(int linesAdvanced)
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnFormFeedTriggered(linesAdvanced)));
                return;
            }
            _canvas.StartFormFeedAnimation(linesAdvanced);
        }

        private void OnLanguageChanged()
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(ApplyLocalization));
                return;
            }
            ApplyLocalization();
        }

        public void ApplyLocalization()
        {
            string modelName = _engine.Model == PrinterModel.P80 ? "PEL P-80" : "PEL P-40";
            Text = $"{LOCALIZATION_HELPER.GetString("emu.printer.title", "ORAO BASKET — Virtual Printer")} ({modelName})";
            _btnYuAscii.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.yuascii", "YU-ASCII");
            _btnAutoScroll.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.autoscroll", "Auto-Scroll");
            _btnFeed.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.formfeed", "Form Feed");
            _btnCopy.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.copy", "Copy");
            _btnSave.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.save", "Save .TXT");
            _btnPrint.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.print", "Print");
            _btnClear.Text = LOCALIZATION_HELPER.GetString("emu.printer.btn.clear", "Clear");

            _btnYuAscii.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.yuascii", "Toggle YU-ASCII character mapping (Š Đ Č Ć Ž)");
            _btnAutoScroll.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.autoscroll", "Automatically scroll to the newest printed line");
            _btnFeed.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.formfeed", "Advance paper to the next page (Form Feed)");
            _btnCopy.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.copy", "Copy printed text to clipboard");
            _btnSave.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.save", "Save printed output as a .TXT file");
            _btnPrint.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.print", "Print output to a Windows printer");
            _btnClear.ToolTipText = LOCALIZATION_HELPER.GetString("emu.printer.tip.clear", "Clear the virtual paper roll");

            UpdateStatus();
        }

        private void OnEngineOutputChanged()
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnEngineOutputChanged));
                return;
            }

            _canvas.RefreshPaper(_btnAutoScroll.Checked);
            UpdateStatus();
        }

        private void OnEngineStateChanged()
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OnEngineStateChanged));
                return;
            }

            _ledIndicator.Invalidate();

            string modelName = _engine.Model == PrinterModel.P80 ? "PEL P-80" : "PEL P-40";
            Text = $"{LOCALIZATION_HELPER.GetString("emu.printer.title", "ORAO BASKET — Virtual Printer")} ({modelName})";
            _canvas.RefreshPaper(_btnAutoScroll.Checked);
            UpdateStatus();

            if (_lastModel != _engine.Model)
            {
                _lastModel = _engine.Model;
                FitWindowToPaper();
            }
        }

        private void UpdateStatus()
        {
            string mode = _engine.Model == PrinterModel.P80 ? "P-80 (80)" : "P-40 (40)";
            bool effectivelyOnline = _engine.IsPoweredOn && _engine.IsOnline;
            string state = effectivelyOnline
                ? LOCALIZATION_HELPER.GetString("emu.printer.state.online", "ONLINE")
                : LOCALIZATION_HELPER.GetString("emu.printer.state.offline", "OFFLINE");
            string colLbl = LOCALIZATION_HELPER.GetString("emu.printer.status.col", "Col");
            string linesLbl = LOCALIZATION_HELPER.GetString("emu.printer.status.lines", "Lines");
            string pagesLbl = LOCALIZATION_HELPER.GetString("emu.printer.status.pages", "Pages");
            string bytesLbl = LOCALIZATION_HELPER.GetString("emu.printer.status.bytes", "Bytes");

            _ledIndicator.ToolTipText = state;
            _ledIndicator.Invalidate();
            _lblStatus.Text = $"{state} | {mode} | {colLbl}: {_engine.CurrentColumn}/{_engine.MaxColumns} | {linesLbl}: {_engine.CurrentLineCount} | {pagesLbl}: {_engine.CurrentPageCount} | {bytesLbl}: {_engine.TotalBytesReceived}";
        }

        private void SaveAsText()
        {
            using var dlg = new SaveFileDialog
            {
                Filter = LOCALIZATION_HELPER.GetString("emu.printer.dlg.filter", "Text files (*.txt)|*.txt|All files (*.*)|*.*"),
                DefaultExt = "txt",
                FileName = "oraoprint.txt"
            };
            string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(dlg, "txt", isTapeProgram: false, owner: this);
            if (outputPath != null)
                File.WriteAllText(outputPath, _engine.GetPlainText(), Encoding.UTF8);
        }

        private void PrintToWindows()
        {
            var lines = _engine.GetSnapshotLines();
            _printLineIndex = 0;

            using var doc = new PrintDocument();
            doc.DocumentName = "ORAO Virtual Printer Output";
            doc.PrintPage += (_, e) =>
            {
                using var baseFont = new Font("Courier New", 9.5f);
                float baseLineHeight = baseFont.GetHeight(e.Graphics!) + 2f;
                float y = e.MarginBounds.Top;

                while (_printLineIndex < lines.Count)
                {
                    var line = lines[_printLineIndex];
                    if (line.IsPageBreak)
                    {
                        _printLineIndex++;
                        if (_printLineIndex < lines.Count)
                        {
                            e.HasMorePages = true;
                            return;
                        }
                        break;
                    }

                    float ppCharW = e.Graphics!.MeasureString("M", baseFont, PointF.Empty, StringFormat.GenericTypographic).Width;
                    if (ppCharW < 4f)
                        ppCharW = 7.5f;
                    float lineHeight = line.IsPureGraphics
                        ? Math.Clamp((ppCharW / 6f) * 8f, 8f, baseLineHeight)
                        : (line.HasDoubleHeight ? baseLineHeight * 2f : baseLineHeight);
                    if (y + lineHeight > e.MarginBounds.Bottom && y > e.MarginBounds.Top)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    _printLineIndex++;
                    DrawLineCells(e.Graphics!, line, e.MarginBounds.Left, y, baseFont, line.IsPureGraphics ? lineHeight : 0f);
                    y += lineHeight;

                    if (y + baseLineHeight > e.MarginBounds.Bottom && _printLineIndex < lines.Count)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }
                e.HasMorePages = false;
            };

            using var dlg = new PrintDialog { Document = doc };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                doc.Print();
        }

        private void FitWindowToPaper()
        {
            int paperWidth = _canvas.GetPreferredPaperWidth();
            int chromeW = Width - ClientSize.Width;

            int targetWidth = paperWidth + 32 + SystemInformation.VerticalScrollBarWidth + chromeW;
            int targetHeight = 640;

            Size = new Size(targetWidth, targetHeight);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                LOCALIZATION_HELPER.LanguageChanged -= OnLanguageChanged;
                _engine.OutputChanged -= OnEngineOutputChanged;
                _engine.StateChanged -= OnEngineStateChanged;
                _engine.PowerOnInitialized -= OnPowerOnInitialized;
                _engine.FormFeedTriggered -= OnFormFeedTriggered;
                _ledOffBrush.Dispose();
                _ledOnlineBrush.Dispose();
                _ledOfflineBrush.Dispose();
                _ledOffPen.Dispose();
                _ledOnlinePen.Dispose();
                _ledOfflinePen.Dispose();
                _ledHighlightBrush.Dispose();
            }
            base.Dispose(disposing);
        }

        internal static void DrawLineCells(Graphics g, PrinterLine line, float startX, float y, Font baseFont, float pureGfxBandHeight = 0f)
        {
            float charWidth = g.MeasureString("M", baseFont, PointF.Empty, StringFormat.GenericTypographic).Width;
            if (charWidth < 4f)
                charWidth = 7.5f;

            float x = startX;
            for (int i = 0; i < line.Cells.Count; i++)
            {
                var cell = line.Cells[i];
                if (cell.IsSpacer)
                    continue;
                float step = cell.Condensed ? charWidth * 0.62f : charWidth;
                if (cell.DoubleWidth)
                    step *= 2f;

                DrawSingleCell(g, cell, x, y, baseFont);
                if (line.Overstrikes.TryGetValue(i, out var overstrikes))
                {
                    foreach (var ov in overstrikes)
                        DrawSingleCell(g, ov, x, y, baseFont);
                }

                x += step;
            }

            if (line.Graphics.Count > 0)
            {
                float bandH = line.IsPureGraphics
                    ? (pureGfxBandHeight > 0f ? pureGfxBandHeight : Math.Clamp((charWidth / 6f) * 8f, 8f, 19f))
                    : 16f;
                DrawLineGraphics(g, line, startX, y, charWidth, bandH);
            }
        }

        private static void DrawLineGraphics(Graphics g, PrinterLine line, float startX, float y, float charWidth, float pinBandHeight)
        {
            float dotH = pinBandHeight / 8f;
            var prevSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            try
            {
                for (int gi = 0; gi < line.Graphics.Count; gi++)
                {
                    var span = line.Graphics[gi];
                    int dotsPerChar = span.DotsPerCharColumn > 0 ? span.DotsPerCharColumn : 6;
                    float dotW = Math.Max(0.5f, charWidth / dotsPerChar);
                    float gxBase = startX + span.StartColumn * charWidth;

                    for (int c = 0; c < span.Columns.Length; c++)
                    {
                        byte slice = span.Columns[c];
                        if (slice == 0)
                            continue;

                        float gx = gxBase + c * dotW;
                        float drawW = Math.Max(1f, dotW + 0.15f);
                        float drawH = Math.Max(1f, dotH + 0.15f);

                        for (int bit = 0; bit < 8; bit++)
                        {
                            if ((slice & (0x80 >> bit)) != 0)
                                g.FillRectangle(Brushes.Black, gx, y + bit * dotH, drawW, drawH);
                        }
                    }
                }
            }
            finally
            {
                g.SmoothingMode = prevSmoothing;
            }
        }

        private static void DrawSingleCell(Graphics g, PrinterCell cell, float x, float y, Font baseFont)
        {
            FontStyle style = FontStyle.Regular;
            if (cell.Bold)
                style |= FontStyle.Bold;
            if (cell.Underline)
                style |= FontStyle.Underline;
            if (cell.Italic)
                style |= FontStyle.Italic;

            float size = cell.Condensed ? baseFont.Size * 0.72f : baseFont.Size;
            using var font = new Font(baseFont.FontFamily, size, style);
            string ch = cell.Character.ToString();

            float scaleX = cell.DoubleWidth ? 2.0f : 1.0f;
            float scaleY = cell.DoubleHeight ? 2.0f : 1.0f;

            if (scaleX != 1.0f || scaleY != 1.0f)
            {
                var state = g.Save();
                g.TranslateTransform(x, y);
                g.ScaleTransform(scaleX, scaleY);
                g.DrawString(ch, font, Brushes.Black, 0, 0, StringFormat.GenericTypographic);
                if (cell.DoubleStrike)
                    g.DrawString(ch, font, Brushes.Black, 0, 0.85f, StringFormat.GenericTypographic);
                g.Restore(state);
            }
            else
            {
                g.DrawString(ch, font, Brushes.Black, x, y, StringFormat.GenericTypographic);
                if (cell.DoubleStrike)
                    g.DrawString(ch, font, Brushes.Black, x, y + 0.85f, StringFormat.GenericTypographic);
            }
        }

        private sealed class TractorPaperCanvas : Panel
        {
            private readonly VirtualPrinterEngine _engine;
            private readonly Font _font = new("Courier New", 10.5f, FontStyle.Regular);
            private readonly SolidBrush _rollPaperBrush = new(Color.FromArgb(250, 249, 244));
            private readonly SolidBrush _greenBarBrush = new(Color.FromArgb(228, 242, 228));
            private readonly SolidBrush _holeBrush = new(Color.FromArgb(56, 60, 68));
            private readonly SolidBrush _headOnBrush = new(Color.FromArgb(180, 46, 204, 86));
            private readonly SolidBrush _headOffBrush = new(Color.FromArgb(150, 160, 48, 48));
            private readonly Pen _perfPen = new(Color.Silver) { DashStyle = DashStyle.Dash };
            private readonly Pen _pageBreakPen = new(Color.Gray) { DashStyle = DashStyle.DashDot };
            private readonly Pen _railPen = new(Color.FromArgb(110, 90, 96, 108), 1f);

            private readonly System.Windows.Forms.Timer _initTimer;
            private long _initStartMs;
            private bool _isPowerOnAnimating;
            private float _initHeadFraction;
            private float _initPaperOffsetPx;

            private int _initLastPlayedStep;

            private readonly System.Windows.Forms.Timer _ffTimer;
            private long _ffStartMs;
            private int _ffDurationMs = 1452;
            private int _ffTotalLines;
            private int _ffLastPlayedStep;
            private float _ffTotalShiftPx;
            private float _ffOffsetPx;

            private const float LineHeight = 19f;
            private const int TractorMargin = 38;
            private const int SidePadding = 16;
            private const int BottomPlatenMargin = 26;
            private const int InitLines = 66;
            private const int MsPerScrollLine = 22;
            private const int InitDurationMs = InitLines * MsPerScrollLine;

            public TractorPaperCanvas(VirtualPrinterEngine engine)
            {
                _engine = engine;
                Dock = DockStyle.Fill;
                AutoScroll = true;
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Color.FromArgb(56, 60, 68);

                _initTimer = new System.Windows.Forms.Timer { Interval = 16 };
                _initTimer.Tick += OnInitTick;

                _ffTimer = new System.Windows.Forms.Timer { Interval = 16 };
                _ffTimer.Tick += OnFormFeedTick;
            }

            public void StartPowerOnAnimation()
            {
                _initStartMs = Environment.TickCount64;
                _isPowerOnAnimating = true;
                _initHeadFraction = 0f;
                _initPaperOffsetPx = InitLines * LineHeight;
                _initLastPlayedStep = 0;
                _engine.StartPaperScroll();
                _initTimer.Start();
                Invalidate();
            }

            private void OnInitTick(object? sender, EventArgs e)
            {
                long elapsed = Environment.TickCount64 - _initStartMs;
                if (elapsed >= InitDurationMs)
                {
                    _isPowerOnAnimating = false;
                    _initHeadFraction = 0f;
                    _initPaperOffsetPx = 0f;
                    _initTimer.Stop();
                    _engine.StopPaperScroll();
                    Invalidate();
                    _engine.PlayInitCharTicks();
                    return;
                }

                double u = elapsed / (double)InitDurationMs;
                double ease = 1.0 - Math.Pow(1.0 - u, 2.2);

                // Uvlačenje cele nove strane (66 redova) dok glava miruje na 0
                _initPaperOffsetPx = (float)(InitLines * LineHeight * (1.0 - ease));
                _initHeadFraction = 0f;

                Invalidate();
            }

            public void StartFormFeedAnimation(int linesAdvanced)
            {
                _ffTotalLines = Math.Max(0, linesAdvanced);
                _ffLastPlayedStep = 0;
                _ffTotalShiftPx = _ffTotalLines * LineHeight;
                _ffDurationMs = Math.Max(180, _ffTotalLines * MsPerScrollLine);
                _ffStartMs = Environment.TickCount64;
                _ffOffsetPx = _ffTotalShiftPx;
                if (_ffTotalLines > 0)
                    _engine.StartPaperScroll();
                _ffTimer.Start();
                Invalidate();
            }

            private void OnFormFeedTick(object? sender, EventArgs e)
            {
                long elapsed = Environment.TickCount64 - _ffStartMs;
                if (elapsed >= _ffDurationMs)
                {
                    _ffOffsetPx = 0f;
                    _ffTimer.Stop();
                    _engine.StopPaperScroll();
                    Invalidate();
                    return;
                }

                double u = (double)elapsed / _ffDurationMs;
                double ease = 1.0 - Math.Pow(1.0 - u, 2.2);
                _ffOffsetPx = (float)(_ffTotalShiftPx * (1.0 - ease));
                Invalidate();
            }

            protected override void OnScroll(ScrollEventArgs se)
            {
                base.OnScroll(se);
                Invalidate();
            }

            private static float GetRowHeight(PrinterLine line, float charWidth)
            {
                if (line.IsPureGraphics)
                    return Math.Clamp((charWidth / 6f) * 8f, 8f, LineHeight);
                return line.HasDoubleHeight ? LineHeight * 2f : LineHeight;
            }

            private static float ComputeTotalHeight(System.Collections.Generic.List<PrinterLine> lines, float charWidth)
            {
                float h = 0f;
                for (int i = 0; i < lines.Count; i++)
                    h += GetRowHeight(lines[i], charWidth);
                return h;
            }

            private float MeasureCharWidth(Graphics g)
            {
                float w = g.MeasureString("M", _font, PointF.Empty, StringFormat.GenericTypographic).Width;
                return w < 4f ? 7.5f : w;
            }

            public int GetPreferredPaperWidth()
            {
                using var g = CreateGraphics();
                bool isP80 = _engine.Model == PrinterModel.P80;
                int tractorMargin = isP80 ? TractorMargin : 0;
                int sidePad = isP80 ? SidePadding : 14;
                return tractorMargin * 2 + sidePad * 2 + (int)Math.Ceiling((int)_engine.Model * MeasureCharWidth(g)) + 8;
            }

            public void RefreshPaper(bool autoScroll)
            {
                var lines = _engine.GetSnapshotLines();
                float charWidth;
                using (var g = CreateGraphics())
                    charWidth = MeasureCharWidth(g);
                int paperWidth = GetPreferredPaperWidth();
                int totalTextHeight = (int)Math.Ceiling(ComputeTotalHeight(lines, charWidth));
                int paperHeight = Math.Max(ClientSize.Height, totalTextHeight + BottomPlatenMargin + 24);
                AutoScrollMinSize = new Size(paperWidth, paperHeight);

                if (autoScroll)
                    AutoScrollPosition = new Point(0, Math.Max(0, paperHeight - ClientSize.Height));

                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);

                bool isP80 = _engine.Model == PrinterModel.P80;
                int tractorMargin = isP80 ? TractorMargin : 0;
                int sidePad = isP80 ? SidePadding : 14;

                var lines = _engine.GetSnapshotLines();
                float charWidth = MeasureCharWidth(g);
                int paperWidth = tractorMargin * 2 + sidePad * 2 + (int)Math.Ceiling((int)_engine.Model * charWidth) + 8;
                float totalTextHeight = ComputeTotalHeight(lines, charWidth);
                int virtualHeight = Math.Max(ClientSize.Height, (int)Math.Ceiling(totalTextHeight + BottomPlatenMargin + 24));
                int left = Math.Max(12, (Math.Max(ClientSize.Width, paperWidth) - paperWidth) / 2);

                var sheet = new Rectangle(left, 0, paperWidth, virtualHeight);
                if (isP80)
                {
                    g.FillRectangle(Brushes.WhiteSmoke, sheet);
                }
                else
                {
                    // PEL P-40: običan papir u rolni (11,5 cm), blago krem/bela bez rupica i zelenih štrafti
                    g.FillRectangle(_rollPaperBrush, sheet);
                }
                g.DrawRectangle(Pens.DimGray, sheet);

                // Fiksna donja linija štampanja (platen): poslednji red je uvek ovde, stariji idu nagore
                float platenBottomY = virtualHeight - BottomPlatenMargin + _initPaperOffsetPx + _ffOffsetPx;
                float paperAnchorY = platenBottomY - totalTextHeight;

                if (isP80)
                {
                    // Perforacija se skroluje zajedno sa ostatkom papira (samo PEL P-80)
                    _perfPen.DashOffset = -(paperAnchorY % 12f);
                    g.DrawLine(_perfPen, left + tractorMargin, 0, left + tractorMargin, virtualHeight);
                    g.DrawLine(_perfPen, left + paperWidth - tractorMargin, 0, left + paperWidth - tractorMargin, virtualHeight);

                    // Rupice traktora vezane za paperAnchorY (isto kao tekst i zelene štrafte)
                    const float holeSpacing = 36f;
                    float holePhase = paperAnchorY % holeSpacing;
                    if (holePhase < 0f)
                        holePhase += holeSpacing;
                    for (float hy = holePhase - holeSpacing; hy < virtualHeight + holeSpacing; hy += holeSpacing)
                    {
                        g.FillEllipse(_holeBrush, left + 13, hy, 12, 12);
                        g.FillEllipse(_holeBrush, left + paperWidth - 25, hy, 12, 12);
                    }
                }

                float textX = left + tractorMargin + sidePad;

                if (isP80)
                {
                    // Zelene štrafte samo za kontinualni greenbar papir (PEL P-80)
                    float greenBarHeight = LineHeight * 3f;
                    float stripePhase = (platenBottomY - totalTextHeight) % (greenBarHeight * 2f);
                    for (float gy = stripePhase - greenBarHeight * 2f; gy < virtualHeight; gy += greenBarHeight * 2f)
                    {
                        float stripeY = gy + greenBarHeight;
                        if (stripeY + greenBarHeight >= 0 && stripeY <= virtualHeight)
                            g.FillRectangle(_greenBarBrush, left + tractorMargin + 1, stripeY, paperWidth - tractorMargin * 2 - 2, greenBarHeight);
                    }
                }

                float y = platenBottomY - totalTextHeight;
                float activeLineY = platenBottomY - LineHeight;
                float activeRowH = LineHeight;

                for (int i = 0; i < lines.Count; i++)
                {
                    var line = lines[i];
                    float rowH = GetRowHeight(line, charWidth);

                    if (i == lines.Count - 1)
                    {
                        activeLineY = y;
                        activeRowH = rowH;
                    }

                    if (y > -AutoScrollPosition.Y + ClientSize.Height + rowH)
                        break;

                    if (y + rowH >= -AutoScrollPosition.Y - rowH)
                    {
                        if (line.IsPageBreak)
                        {
                            g.DrawLine(_pageBreakPen, left + tractorMargin, y + rowH / 2f, left + paperWidth - tractorMargin, y + rowH / 2f);
                        }
                        else
                        {
                            float drawY = line.IsPureGraphics ? y : y + 1f;
                            DrawLineCells(g, line, textX, drawY, _font, line.IsPureGraphics ? rowH : 0f);
                        }
                    }

                    y += rowH;
                }

                // Diskretna vođica i marker glave štampača (miruje u aktivnom redu)
                float headAreaWidth = paperWidth - tractorMargin * 2 - sidePad * 2;
                float headX = _isPowerOnAnimating
                    ? textX + headAreaWidth * _initHeadFraction
                    : Math.Min(textX + _engine.CurrentColumn * charWidth, textX + headAreaWidth);

                float railY = activeLineY + activeRowH + 3f;
                g.DrawLine(_railPen, left + tractorMargin, railY, left + paperWidth - tractorMargin, railY);
                SolidBrush headBrush = _engine.IsPoweredOn ? _headOnBrush : _headOffBrush;
                g.FillRectangle(headBrush, headX, railY - 2f, 10f, 5f);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _initTimer.Stop();
                    _initTimer.Dispose();
                    _ffTimer.Stop();
                    _ffTimer.Dispose();
                    _font.Dispose();
                    _rollPaperBrush.Dispose();
                    _greenBarBrush.Dispose();
                    _holeBrush.Dispose();
                    _headOnBrush.Dispose();
                    _headOffBrush.Dispose();
                    _perfPen.Dispose();
                    _pageBreakPen.Dispose();
                    _railPen.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}