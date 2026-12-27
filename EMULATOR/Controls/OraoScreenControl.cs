/******************************************************************************
 * Class name    : OraoScreenControl                                          *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Namenska WinForms kontrola za iscrtavanje ekrana emulatora,                *
 * dugmad bez fokusa i tamnu temu kontekstnih menija.                         *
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
 * Date   : 27.12.2026                  *
 * Dodato zaglavlje i izvršena revizija *
 * komentara na srpskoj latinici.       *
 ****************************************/

using System.Drawing.Drawing2D;

namespace ORAO_BASKET.EMULATOR.Controls;

public sealed class OraoScreenControl : Control
{
    private Bitmap? _frameBuffer;

    public OraoScreenControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.Selectable,
            true);
        DoubleBuffered = true;
        BackColor = Color.Black;
        TabStop = true;
    }

    public void SetFrameBuffer(Bitmap frameBuffer)
    {
        _frameBuffer = frameBuffer;
        Invalidate();
    }

    protected override bool IsInputKey(Keys keyData)
    {
        Keys key = keyData & Keys.KeyCode;
        return key switch
        {
            Keys.Return or Keys.Space or Keys.Tab or
            Keys.Up or Keys.Down or Keys.Left or Keys.Right or
            Keys.Back or Keys.Escape => true,
            _ => base.IsInputKey(keyData)
        };
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        // Namerno prazno da ne bi bilo brisanja pozadine i flikera
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Color.Black);

        if (_frameBuffer is null)
            return;

        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.CompositingMode = CompositingMode.SourceCopy;

        int side = Math.Min(ClientSize.Width, ClientSize.Height);
        if (side <= 0)
            return;

        int x = (ClientSize.Width - side) / 2;
        int y = (ClientSize.Height - side) / 2;
        g.DrawImage(_frameBuffer, new Rectangle(x, y, side, side));
    }
}

public sealed class NonSelectableButton : Button
{
    public NonSelectableButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        FlatStyle = FlatStyle.Flat;
        BackColor = Color.FromArgb(18, 18, 18);
        ForeColor = Color.FromArgb(225, 225, 225);
        FlatAppearance.BorderColor = Color.FromArgb(55, 55, 55);
        FlatAppearance.BorderSize = 1;
        FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 36, 36);
        FlatAppearance.MouseDownBackColor = Color.FromArgb(52, 52, 52);
        Cursor = Cursors.Hand;
    }
}

public sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
{
    public DarkMenuRenderer() : base(new DarkColorTable())
    {
        RoundedEdges = false;
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? Color.FromArgb(230, 230, 230) : Color.FromArgb(120, 120, 120);
        base.OnRenderItemText(e);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = Color.FromArgb(210, 210, 210);
        base.OnRenderArrow(e);
    }

    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        var g = e.Graphics;
        var rect = e.ImageRectangle;
        using var pen = new Pen(Color.White, 2f);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.DrawLines(pen, [
            new Point(rect.Left + 3, rect.Top + rect.Height / 2),
            new Point(rect.Left + rect.Width / 2 - 1, rect.Bottom - 4),
            new Point(rect.Right - 3, rect.Top + 4)
        ]);
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        private static readonly Color Bg = Color.FromArgb(18, 18, 18);
        private static readonly Color Hover = Color.FromArgb(42, 42, 42);
        private static readonly Color Border = Color.FromArgb(60, 60, 60);

        public override Color ToolStripDropDownBackground => Bg;
        public override Color ImageMarginGradientBegin => Bg;
        public override Color ImageMarginGradientMiddle => Bg;
        public override Color ImageMarginGradientEnd => Bg;
        public override Color MenuBorder => Border;
        public override Color MenuItemBorder => Border;
        public override Color MenuItemSelected => Hover;
        public override Color MenuItemSelectedGradientBegin => Hover;
        public override Color MenuItemSelectedGradientEnd => Hover;
        public override Color MenuItemPressedGradientBegin => Hover;
        public override Color MenuItemPressedGradientEnd => Hover;
        public override Color SeparatorDark => Border;
        public override Color SeparatorLight => Bg;
        public override Color CheckBackground => Color.FromArgb(35, 35, 35);
        public override Color CheckSelectedBackground => Hover;
    }
}