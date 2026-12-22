using ORAO_BASKET.EMULATOR.IO;
using ORAO_BASKET.HELPERS;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;

namespace ORAO_BASKET.EMULATOR.Controls
{
    /// <summary>
    /// WinForms window rendering tractor-feed dot-matrix paper for PEL P-40 / P-80.
    /// Closing this window (X) only hides the preview; it does not disconnect or power off the printer.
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
        private int _printLineIndex;

        public VirtualPrinterForm(VirtualPrinterEngine engine)
        {
            _engine = engine ?? throw new ArgumentNullException(nameof(engine));

            Size = new Size(920, 640);
            MinimumSize = new Size(640, 420);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(40, 44, 52);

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
                Color fill = !powered
                    ? Color.FromArgb(160, 48, 48)
                    : (online ? Color.FromArgb(46, 204, 86) : Color.FromArgb(235, 175, 55));
                Color border = !powered
                    ? Color.FromArgb(100, 28, 28)
                    : (online ? Color.FromArgb(25, 125, 50) : Color.FromArgb(155, 110, 25));

                using var brush = new SolidBrush(fill);
                using var pen = new Pen(border, 1.2f);
                g.FillEllipse(brush, 4, 4, 12, 12);
                g.DrawEllipse(pen, 4, 4, 12, 12);

                using var highlight = new SolidBrush(Color.FromArgb(140, 255, 255, 255));
                g.FillEllipse(highlight, 6.5f, 6f, 4f, 3.5f);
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
            LOCALIZATION_HELPER.LanguageChanged += OnLanguageChanged;

            ApplyLocalization();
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
                FileName = "orao_print.txt"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                File.WriteAllText(dlg.FileName, _engine.GetPlainText(), Encoding.UTF8);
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

                    float lineHeight = line.HasDoubleHeight ? baseLineHeight * 2f : baseLineHeight;
                    if (y + lineHeight > e.MarginBounds.Bottom && y > e.MarginBounds.Top)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    _printLineIndex++;
                    DrawLineCells(e.Graphics!, line, e.MarginBounds.Left, y, baseFont);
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                LOCALIZATION_HELPER.LanguageChanged -= OnLanguageChanged;
                _engine.OutputChanged -= OnEngineOutputChanged;
                _engine.StateChanged -= OnEngineStateChanged;
            }
            base.Dispose(disposing);
        }

        internal static void DrawLineCells(Graphics g, PrinterLine line, float startX, float y, Font baseFont)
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
            private readonly Font _font = new Font("Courier New", 10.5f, FontStyle.Regular);
            private const float LineHeight = 19f;
            private const int TractorMargin = 38;
            private const int SidePadding = 16;

            public TractorPaperCanvas(VirtualPrinterEngine engine)
            {
                _engine = engine;
                Dock = DockStyle.Fill;
                AutoScroll = true;
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Color.FromArgb(56, 60, 68);
            }

            protected override void OnScroll(ScrollEventArgs se)
            {
                base.OnScroll(se);
                Invalidate();
            }

            private static float ComputeTotalHeight(System.Collections.Generic.List<PrinterLine> lines)
            {
                float h = 0f;
                for (int i = 0; i < lines.Count; i++)
                    h += lines[i].HasDoubleHeight ? LineHeight * 2f : LineHeight;
                return h;
            }

            private float MeasureCharWidth(Graphics g)
            {
                float w = g.MeasureString("M", _font, PointF.Empty, StringFormat.GenericTypographic).Width;
                return w < 4f ? 7.5f : w;
            }

            public void RefreshPaper(bool autoScroll)
            {
                var lines = _engine.GetSnapshotLines();
                float charWidth;
                using (var g = CreateGraphics())
                    charWidth = MeasureCharWidth(g);
                int paperWidth = TractorMargin * 2 + SidePadding * 2 + (int)Math.Ceiling((int)_engine.Model * charWidth) + 8;
                int paperHeight = Math.Max(400, (int)Math.Ceiling(ComputeTotalHeight(lines) + LineHeight * 3f));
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

                var lines = _engine.GetSnapshotLines();
                float charWidth = MeasureCharWidth(g);
                int paperWidth = TractorMargin * 2 + SidePadding * 2 + (int)Math.Ceiling((int)_engine.Model * charWidth) + 8;
                int paperHeight = Math.Max(ClientSize.Height - 16, (int)Math.Ceiling(ComputeTotalHeight(lines) + LineHeight * 3f));
                int left = Math.Max(12, (Math.Max(ClientSize.Width, paperWidth) - paperWidth) / 2);

                var sheet = new Rectangle(left, 12, paperWidth, paperHeight);
                g.FillRectangle(Brushes.WhiteSmoke, sheet);
                g.DrawRectangle(Pens.DimGray, sheet);

                using var perfPen = new Pen(Color.Silver) { DashStyle = DashStyle.Dash };
                g.DrawLine(perfPen, left + TractorMargin, 12, left + TractorMargin, 12 + paperHeight);
                g.DrawLine(perfPen, left + paperWidth - TractorMargin, 12, left + paperWidth - TractorMargin, 12 + paperHeight);

                using var holeBrush = new SolidBrush(BackColor);
                for (int hy = 28; hy < paperHeight; hy += 36)
                {
                    g.FillEllipse(holeBrush, left + 13, hy, 12, 12);
                    g.FillEllipse(holeBrush, left + paperWidth - 25, hy, 12, 12);
                }

                float textX = left + TractorMargin + SidePadding;
                using var greenBar = new SolidBrush(Color.FromArgb(228, 242, 228));
                using var pageBreakPen = new Pen(Color.Gray) { DashStyle = DashStyle.DashDot };

                float y = 24f;
                for (int i = 0; i < lines.Count; i++)
                {
                    var line = lines[i];
                    float rowH = line.HasDoubleHeight ? LineHeight * 2f : LineHeight;

                    if (y > -AutoScrollPosition.Y + ClientSize.Height + rowH)
                        break;

                    if (y + rowH >= -AutoScrollPosition.Y - rowH)
                    {
                        if (line.IsPageBreak)
                        {
                            g.DrawLine(pageBreakPen, left + TractorMargin, y + rowH / 2f, left + paperWidth - TractorMargin, y + rowH / 2f);
                        }
                        else
                        {
                            if ((i / 3) % 2 == 1)
                                g.FillRectangle(greenBar, left + TractorMargin + 1, y, paperWidth - TractorMargin * 2 - 2, rowH);

                            DrawLineCells(g, line, textX, y + 1, _font);
                        }
                    }

                    y += rowH;
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    _font.Dispose();
                base.Dispose(disposing);
            }
        }
    }
}