/******************************************************************************
 * Class name    : OraoEmulatorControl                                        *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Glavna WinForms kontrola ugrađenog ORAO 102/103 emulatora                  *
 * sa ekranom, virtuelnim kasetofonom, štampačem i menijima.                  *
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

using ORAO_BASKET.EMULATOR.Emulation;
using ORAO_BASKET.EMULATOR.IO;
using ORAO_BASKET.HELPERS;
using System.Diagnostics;

namespace ORAO_BASKET.EMULATOR.Controls;

public sealed class OraoEmulatorControl : UserControl
{
    private readonly OraoMachine _machine = new();
    private readonly Bitmap _screenBitmap = new(OraoVideoRenderer.Width, OraoVideoRenderer.Height);
    private readonly HashSet<Keys> _pressedKeys = [];
    private readonly Dictionary<Keys, int> _keyLatchTicks = [];
    private const int KeyLatchDurationTicks = 2;
    private readonly System.Windows.Forms.Timer _tickTimer;
    private readonly Stopwatch _frameClock = Stopwatch.StartNew();

    private readonly FlowLayoutPanel _topPanel;
    private readonly Panel _screenHost;
    private readonly NonSelectableButton _btnSettings;
    private readonly ContextMenuStrip _settingsMenu;
    private readonly OraoScreenControl _screenControl;

    private readonly ToolStripMenuItem _miZoom1x;
    private readonly ToolStripMenuItem _miZoom2x;
    private readonly ToolStripMenuItem _miZoom3x;
    private readonly ToolStripMenuItem _miZoomFit;

    private readonly ToolStripMenuItem _miColorWhite;
    private readonly ToolStripMenuItem _miColorGreen;
    private readonly ToolStripMenuItem _miColorAmber;
    private readonly ToolStripMenuItem _miColorCyan;
    private readonly ToolStripMenuItem _miColorCustom;

    private readonly ToolStripMenuItem _miSpeed100;
    private readonly ToolStripMenuItem _miSpeed200;
    private readonly ToolStripMenuItem _miSpeed500;
    private readonly ToolStripMenuItem _miSpeed1000;
    private readonly ToolStripMenuItem _miSpeedMax;

    private readonly ToolStripMenuItem _miRom13;
    private readonly ToolStripMenuItem _miRom103;
    private readonly ToolStripMenuItem _miRom102;
    private readonly ToolStripMenuItem _miSoundEnabled;

    private readonly ToolStripMenuItem _miTapeEject;
    private readonly ToolStripMenuItem _miTapePlay;
    private readonly ToolStripMenuItem _miTapeRecord;
    private readonly ToolStripMenuItem _miTapeStop;
    private readonly ToolStripMenuItem _miTapeRewind;
    private readonly ToolStripMenuItem _miTapeStepBack;
    private readonly ToolStripMenuItem _miTapeStepFwd;
    private readonly ToolStripMenuItem _miTapeResetCounter;
    private readonly ToolStripMenuItem _miTapeTurbo;
    private readonly ToolStripMenuItem _miComponentsRoot;
    private readonly ToolStripMenuItem _miShowTapeDeck;
    private readonly ToolStripMenuItem _miShowDiskDeck;
    private readonly ToolStripMenuItem _miShowPrinterDeck;
    private readonly ToolStripMenuItem _miPrinterP40;
    private readonly ToolStripMenuItem _miPrinterP80;

    private readonly ToolStripMenuItem _miMonitorRoot;
    private readonly ToolStripMenuItem _miZoomRoot;
    private readonly ToolStripMenuItem _miColorRoot;
    private readonly ToolStripMenuItem _miComputerRoot;
    private readonly ToolStripMenuItem _miRomRoot;
    private readonly ToolStripMenuItem _miRomCustom;
    private readonly ToolStripMenuItem _miSpeedRoot;
    private readonly ToolStripMenuItem _miWarmReset;
    private readonly ToolStripMenuItem _miColdReset;
    private readonly ToolStripMenuItem _miTapeRoot;
    private readonly ToolStripMenuItem _miTapeInsert;
    private readonly ToolStripMenuItem _miLoadTap;
    private readonly ToolStripMenuItem _miMemoryRoot;
    private readonly ToolStripMenuItem _miDumpLoad;
    private readonly ToolStripMenuItem _miDumpSaveSnapshot;
    private readonly ToolStripMenuItem _miDumpSaveRaw64K;
    private readonly ToolStripMenuItem _miDumpSaveText64K;
    private readonly ToolStripMenuItem _miLanguageRoot;
    private readonly ListBox _languageListBox;
    private readonly ToolStripControlHost _languageMenuHost;
    private int _hoveredLanguageIndex = -1;
    private readonly ToolStripMenuItem _miCloseMenu;
    private bool _allowCloseSettingsMenu;

    private int _screenScale = 0; // 0 = Auto-fit (popuni dostupan prostor)
    private Color _screenColor = Color.White;
    private double _cpuSpeedFactor = 1.0;
    private bool _tapeTurbo = true;
    private bool _paused;

    private readonly ToolTip _tapeToolTip;
    private readonly FlowLayoutPanel _tapeDeckPanel;
    private readonly FlowLayoutPanel _diskDeckPanel;
    private readonly FlowLayoutPanel _printerDeckPanel;
    private readonly Label _lblDiskTitle;
    private readonly Label _lblDiskStatus;
    private readonly Label _lblPrinterTitle;
    private readonly Label _lblPrinterStatus;
    private VirtualPrinterForm? _printerForm;
    private readonly NonSelectableButton _btnPrinterPower;
    private readonly NonSelectableButton _btnOpenPrinter;
    private readonly NonSelectableButton _btnPrintScreen;
    private byte[] _printScreenData = [];
    private int _printScreenPos;
    private int _printScreenChunkSize = 8;
    private long _printScreenStartAtMs;
    private readonly System.Windows.Forms.Timer _printScreenTimer;
    private readonly Panel _cassetteVisual;
    private readonly NonSelectableButton _btnTapeEject;
    private readonly NonSelectableButton _btnTapeRewind;
    private readonly NonSelectableButton _btnTapeStepBack;
    private readonly NonSelectableButton _btnTapePlay;
    private readonly NonSelectableButton _btnTapePause;
    private readonly NonSelectableButton _btnTapeStop;
    private readonly NonSelectableButton _btnTapeStepFwd;
    private readonly NonSelectableButton _btnTapeRecord;
    private readonly Label _lblTapeCounter;
    private readonly Panel _tapeProgressBar;
    private readonly Label _lblTapeStatus;
    private float _cassetteReelAngle;
    private string _lastTapeVisualKey = string.Empty;

    public event Action<string>? StatusTitleChanged;
    public event Action<int>? ScaleRequested;

    public OraoMachine Machine => _machine;

    public OraoEmulatorControl()
    {
        BackColor = Color.Black;
        ForeColor = Color.FromArgb(225, 225, 225);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        _topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(10, 6, 10, 4),
            BackColor = Color.Black
        };

        _btnSettings = new NonSelectableButton
        {
            Text = "Podešavanja ▾",
            AutoSize = true,
            MinimumSize = new Size(124, 28),
            Padding = new Padding(8, 0, 8, 0),
            Margin = new Padding(0, 0, 10, 2)
        };

        _settingsMenu = new ContextMenuStrip
        {
            Renderer = new DarkMenuRenderer(),
            ShowCheckMargin = true,
            ShowImageMargin = false,
            BackColor = Color.FromArgb(18, 18, 18),
            ForeColor = Color.FromArgb(230, 230, 230)
        };

        // Sekcija 1: Aktivne komponente (prikaz UI kontrola na traci)
        _miComponentsRoot = new ToolStripMenuItem();
        _miShowTapeDeck = new ToolStripMenuItem("Kasetofon (TAP / WAV)", null, (_, _) => ToggleComponentPanel(_miShowTapeDeck, _tapeDeckPanel)) { Checked = true };
        _miShowDiskDeck = new ToolStripMenuItem("Disketna jedinica (Flopi)", null, (_, _) => ToggleComponentPanel(_miShowDiskDeck, _diskDeckPanel)) { Checked = false };
        _miShowPrinterDeck = new ToolStripMenuItem("Štampač");
        _miPrinterP40 = new ToolStripMenuItem("PEL P-40 (40 kolona)", null, (_, _) => TogglePrinterModel(PrinterModel.P40));
        _miPrinterP80 = new ToolStripMenuItem("PEL P-80 (80 kolona)", null, (_, _) => TogglePrinterModel(PrinterModel.P80));
        _miShowPrinterDeck.DropDownItems.AddRange([_miPrinterP40, _miPrinterP80]);
        _miComponentsRoot.DropDownItems.AddRange([_miShowTapeDeck, _miShowDiskDeck, _miShowPrinterDeck]);

        // Sekcija 2: Monitor (Ekran i boja)
        _miMonitorRoot = new ToolStripMenuItem();
        _miZoomRoot = new ToolStripMenuItem();
        _miZoomFit = new ToolStripMenuItem("Auto (Prilagodi tabu)", null, (_, _) => SetScreenScale(0));
        _miZoom1x = new ToolStripMenuItem("1x (256×256)", null, (_, _) => SetScreenScale(1));
        _miZoom2x = new ToolStripMenuItem("2x (512×512)", null, (_, _) => SetScreenScale(2));
        _miZoom3x = new ToolStripMenuItem("3x (768×768)", null, (_, _) => SetScreenScale(3));
        _miZoomRoot.DropDownItems.AddRange([_miZoomFit, _miZoom1x, _miZoom2x, _miZoom3x]);

        _miColorRoot = new ToolStripMenuItem();
        _miColorWhite = new ToolStripMenuItem("Bela (klasična)", null, (_, _) => SetScreenColor(Color.White));
        _miColorGreen = new ToolStripMenuItem("Zelena (fosfor)", null, (_, _) => SetScreenColor(Color.FromArgb(51, 255, 51)));
        _miColorAmber = new ToolStripMenuItem("Ćilibarska (Amber)", null, (_, _) => SetScreenColor(Color.FromArgb(255, 176, 0)));
        _miColorCyan = new ToolStripMenuItem("Svetloplava (Cijan)", null, (_, _) => SetScreenColor(Color.FromArgb(0, 235, 255)));
        _miColorCustom = new ToolStripMenuItem("Izaberi boju...", null, (_, _) => ChooseCustomScreenColor());
        _miColorRoot.DropDownItems.AddRange([
            _miColorWhite, _miColorGreen, _miColorAmber, _miColorCyan,
            new ToolStripSeparator(), _miColorCustom
        ]);
        _miMonitorRoot.DropDownItems.AddRange([_miZoomRoot, _miColorRoot]);

        // Sekcija 3: Računar ORAO (CPU, ROM, Zvuk, Reset)
        _miComputerRoot = new ToolStripMenuItem();
        _miRomRoot = new ToolStripMenuItem();
        _miRom13 = new ToolStripMenuItem("ORAO 13 (16 KB — ORAO13.ROM)", null, (_, _) => LoadPresetRom16K("ORAO13.ROM"));
        _miRom103 = new ToolStripMenuItem("ORAO 103 (BAS13 + CRT13)", null, (_, _) => LoadPresetRomPair("BAS13.ROM", "CRT13.ROM"));
        _miRom102 = new ToolStripMenuItem("ORAO 102 (BAS12 + CRT12)", null, (_, _) => LoadPresetRomPair("BAS12.ROM", "CRT12.ROM"));
        _miRomCustom = new ToolStripMenuItem(string.Empty, null, (_, _) => LoadRomOrCrtDialog());
        _miRomRoot.DropDownItems.AddRange([_miRom13, _miRom103, _miRom102, new ToolStripSeparator(), _miRomCustom]);

        _miSpeedRoot = new ToolStripMenuItem();
        _miSpeed100 = new ToolStripMenuItem("100% (1 MHz — normalno)", null, (_, _) => SetCpuSpeed(1.0));
        _miSpeed200 = new ToolStripMenuItem("200% (2 MHz)", null, (_, _) => SetCpuSpeed(2.0));
        _miSpeed500 = new ToolStripMenuItem("500% (5 MHz)", null, (_, _) => SetCpuSpeed(5.0));
        _miSpeed1000 = new ToolStripMenuItem("1000% (10 MHz)", null, (_, _) => SetCpuSpeed(10.0));
        _miSpeedMax = new ToolStripMenuItem("Maksimalno (bez ograničenja)", null, (_, _) => SetCpuSpeed(0.0));
        _miSpeedRoot.DropDownItems.AddRange([_miSpeed100, _miSpeed200, _miSpeed500, _miSpeed1000, _miSpeedMax]);

        _miSoundEnabled = new ToolStripMenuItem("Zvuk (Beeper)", null, (_, _) =>
        {
            _machine.Audio.Enabled = !_machine.Audio.Enabled;
            _miSoundEnabled.Checked = _machine.Audio.Enabled;
        })
        { Checked = true };

        _miWarmReset = new ToolStripMenuItem(string.Empty, null, (_, _) => { _machine.WarmReset(); UpdateTapeMenuState(); });
        _miColdReset = new ToolStripMenuItem(string.Empty, null, (_, _) => { _machine.ColdReset(); UpdateTapeMenuState(); });
        _miComputerRoot.DropDownItems.AddRange([
            _miRomRoot, _miSpeedRoot, _miSoundEnabled,
            new ToolStripSeparator(), _miWarmReset, _miColdReset
        ]);

        // Sekcija 4: Kasetofon (TAP / WAV)
        _miTapeRoot = new ToolStripMenuItem();
        _miTapeInsert = new ToolStripMenuItem(string.Empty, null, (_, _) => InsertTapeDialog());
        _miTapeEject = new ToolStripMenuItem("Izbaci kasetu", null, (_, _) => { _machine.Tape.Eject(); UpdateTapeMenuState(); });
        _miLoadTap = new ToolStripMenuItem(string.Empty, null, (_, _) => LoadTapDialog());
        _miTapePlay = new ToolStripMenuItem("Play (Pokreni kasetu)", null, (_, _) => { _machine.Tape.Play(); UpdateTapeMenuState(); });
        _miTapeRecord = new ToolStripMenuItem("Record (Snimaj od pozicije)", null, (_, _) => { _machine.Tape.StartRecording(); UpdateTapeMenuState(); });
        _miTapeStop = new ToolStripMenuItem("Stop (Zaustavi kasetu)", null, (_, _) => { _machine.Tape.Stop(); UpdateTapeMenuState(); });
        _miTapeRewind = new ToolStripMenuItem("Premotaj na početak (Rewind)", null, (_, _) => { _machine.Tape.Rewind(); UpdateTapeMenuState(); });
        _miTapeStepBack = new ToolStripMenuItem("Premotaj unazad (-10s)", null, (_, _) => { _machine.Tape.StepTape(-10.0); UpdateTapeMenuState(); });
        _miTapeStepFwd = new ToolStripMenuItem("Premotaj unapred (+10s)", null, (_, _) => { _machine.Tape.StepTape(10.0); UpdateTapeMenuState(); });
        _miTapeResetCounter = new ToolStripMenuItem("Resetuj brojač (000)", null, (_, _) => { _machine.Tape.ResetCounter(); UpdateTapeMenuState(); });
        _miTapeTurbo = new ToolStripMenuItem("Turbo učitavanje / snimanje (brzo)", null, (_, _) =>
        {
            _tapeTurbo = !_tapeTurbo;
            _miTapeTurbo.Checked = _tapeTurbo;
        })
        { Checked = true };

        _miTapeRoot.DropDownItems.AddRange([
            _miTapeInsert, _miTapeEject, _miLoadTap, new ToolStripSeparator(),
            _miTapePlay, _miTapeRecord, _miTapeStop,
            new ToolStripSeparator(),
            _miTapeRewind, _miTapeStepBack, _miTapeStepFwd, _miTapeResetCounter,
            new ToolStripSeparator(), _miTapeTurbo
        ]);

        // Sekcija 5: Memorija (DMP)
        _miMemoryRoot = new ToolStripMenuItem();
        _miDumpLoad = new ToolStripMenuItem(string.Empty, null, (_, _) => LoadMemoryDumpDialog());
        _miDumpSaveSnapshot = new ToolStripMenuItem(string.Empty, null, (_, _) => SaveMemorySnapshot32KDialog());
        _miDumpSaveRaw64K = new ToolStripMenuItem(string.Empty, null, (_, _) => SaveMemoryRaw64KDialog());
        _miDumpSaveText64K = new ToolStripMenuItem(string.Empty, null, (_, _) => SaveMemoryText64KDialog());
        _miMemoryRoot.DropDownItems.AddRange([
            _miDumpLoad, new ToolStripSeparator(),
            _miDumpSaveSnapshot, _miDumpSaveRaw64K, _miDumpSaveText64K
        ]);

        _miLanguageRoot = new ToolStripMenuItem();
        _languageListBox = CreateLanguageListBox();
        _languageMenuHost = new ToolStripControlHost(_languageListBox)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = false,
            Size = _languageListBox.Size
        };
        _miLanguageRoot.DropDown.Padding = new Padding(1);
        _miLanguageRoot.DropDown.BackColor = Color.FromArgb(18, 18, 18);
        _miLanguageRoot.DropDownItems.Add(_languageMenuHost);
        _miLanguageRoot.DropDownOpened += (_, _) =>
        {
            ScrollActiveLanguageIntoView();
            _languageListBox.Focus();
        };
        RebuildLanguageMenu();

        _miCloseMenu = new ToolStripMenuItem(string.Empty, null, (_, _) =>
        {
            CloseSettingsMenu();
            FocusScreen();
        });

        _settingsMenu.Items.AddRange([
            _miComponentsRoot,
            new ToolStripSeparator(),
            _miMonitorRoot,
            _miComputerRoot,
            _miTapeRoot,
            _miMemoryRoot,
            new ToolStripSeparator(),
            _miLanguageRoot,
            new ToolStripSeparator(),
            _miCloseMenu
        ]);

        AttachPersistentMenuBehavior(_settingsMenu);
        _settingsMenu.Closed += (_, _) => FocusScreen();
        _btnSettings.Click += (_, _) =>
        {
            if (_settingsMenu.Visible)
                CloseSettingsMenu();
            else
                _settingsMenu.Show(_btnSettings, new Point(0, _btnSettings.Height));
        };
        _topPanel.Controls.Add(_btnSettings);

        _tapeToolTip = new ToolTip
        {
            AutoPopDelay = 5000,
            InitialDelay = 350,
            ReshowDelay = 150
        };

        _tapeDeckPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.Black,
            Margin = new Padding(0, 0, 12, 2),
            Padding = Padding.Empty
        };

        _cassetteVisual = new DoubleBufferedPanel
        {
            Size = new Size(44, 28),
            Margin = new Padding(0, 1, 6, 0),
            BackColor = Color.FromArgb(24, 24, 26),
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand
        };
        _cassetteVisual.Paint += PaintCassetteVisual;
        _cassetteVisual.Click += (_, _) => ToggleInsertEjectTape();
        _tapeToolTip.SetToolTip(_cassetteVisual, "Kasetofon — klikni za ubacivanje / izbacivanje kasete");

        _btnTapeEject = CreateTapeButton("⏏ Ubaci", 70, "Ubaci kasetu (TAP / WAV)...", (_, _) => ToggleInsertEjectTape());
        _btnTapeRewind = CreateTapeButton("⏮", 32, "Premotaj na početak (Rewind -> 000)", (_, _) => { _machine.Tape.Rewind(); UpdateTapeMenuState(); FocusScreen(); });
        _btnTapeStepBack = CreateTapeButton("⏪", 32, "Premotaj unazad (-10s)", (_, _) => { _machine.Tape.StepTape(-10.0); UpdateTapeMenuState(); FocusScreen(); });
        _btnTapePlay = CreateTapeButton("▶", 34, "Play (Pokreni kasetu)", (_, _) => { _machine.Tape.Play(); UpdateTapeMenuState(); FocusScreen(); });
        _btnTapePause = CreateTapeButton("⏸", 32, "Pause (Pauziraj / Nastavi na trenutnoj poziciji)", (_, _) => { _machine.Tape.TogglePause(); UpdateTapeMenuState(); FocusScreen(); });
        _btnTapeStop = CreateTapeButton("⏹", 32, "Stop (Zaustavi kasetu)", (_, _) => { _machine.Tape.Stop(); UpdateTapeMenuState(); FocusScreen(); });
        _btnTapeStepFwd = CreateTapeButton("⏩", 32, "Premotaj unapred (+10s)", (_, _) => { _machine.Tape.StepTape(10.0); UpdateTapeMenuState(); FocusScreen(); });
        _btnTapeRecord = CreateTapeButton("●", 32, "Record (Snimaj sa SAVE / DMEM)", (_, _) => { _machine.Tape.StartRecording(); UpdateTapeMenuState(); FocusScreen(); });

        _lblTapeCounter = new Label
        {
            Size = new Size(54, 24),
            Margin = new Padding(6, 3, 6, 0),
            BackColor = Color.FromArgb(18, 22, 18),
            ForeColor = Color.FromArgb(110, 240, 120),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "0000",
            Cursor = Cursors.Hand
        };
        _lblTapeCounter.Click += (_, _) => { _machine.Tape.ResetCounter(); UpdateTapeMenuState(); FocusScreen(); };
        _tapeToolTip.SetToolTip(_lblTapeCounter, "Brojač trake (klikni za reset na 0000)");


        _tapeProgressBar = new DoubleBufferedPanel
        {
            Size = new Size(130, 18),
            Margin = new Padding(0, 6, 8, 0),
            BackColor = Color.FromArgb(28, 28, 28),
            BorderStyle = BorderStyle.FixedSingle
        };
        _tapeProgressBar.Paint += (_, e) =>
        {
            if (_machine.Tape.IsRecording)
            {
                bool active = _machine.Tape.RecordedSeconds > 0;
                using var recBrush = new SolidBrush(active ? Color.FromArgb(215, 45, 45) : Color.FromArgb(140, 60, 60));
                int w = active ? _tapeProgressBar.ClientSize.Width : _tapeProgressBar.ClientSize.Width / 4;
                e.Graphics.FillRectangle(recBrush, 0, 0, w, _tapeProgressBar.ClientSize.Height);
                return;
            }

            int pct = _machine.Tape.ProgressPercent;
            if (pct <= 0)
                return;
            int fillW = (int)Math.Round(_tapeProgressBar.ClientSize.Width * (pct / 100.0));
            using var brush = new SolidBrush(_machine.Tape.IsPlaying ? Color.FromArgb(0, 185, 95) : Color.FromArgb(95, 130, 180));
            e.Graphics.FillRectangle(brush, 0, 0, fillW, _tapeProgressBar.ClientSize.Height);
        };

        _lblTapeStatus = new Label
        {
            AutoSize = true,
            Margin = new Padding(0, 7, 0, 0),
            ForeColor = Color.FromArgb(200, 200, 200),
            BackColor = Color.Black,
            Text = string.Empty
        };

        _tapeDeckPanel.Controls.AddRange([
            _cassetteVisual,
            _btnTapeEject,
            _btnTapeRewind, _btnTapeStepBack, _btnTapePlay, _btnTapePause, _btnTapeStop, _btnTapeStepFwd, _btnTapeRecord,
            _lblTapeCounter, _tapeProgressBar, _lblTapeStatus
        ]);
        _topPanel.Controls.Add(_tapeDeckPanel);

        (_diskDeckPanel, _lblDiskTitle, _lblDiskStatus) = CreatePlaceholderPeripheralPanel();
        _diskDeckPanel.Visible = false;
        _topPanel.Controls.Add(_diskDeckPanel);

        _printerDeckPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, 28),
            MaximumSize = new Size(0, 28),
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.FromArgb(20, 20, 24),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 10, 2),
            Padding = new Padding(6, 2, 3, 2),
            Visible = false
        };

        _lblPrinterTitle = new Label { Visible = false };
        _lblPrinterStatus = new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(220, 110, 110),
            BackColor = Color.Transparent,
            Margin = new Padding(0, 3, 6, 0)
        };

        _btnPrinterPower = new NonSelectableButton
        {
            Text = string.Empty,
            AutoSize = false,
            Size = new Size(34, 22),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(145, 38, 38),
            ForeColor = Color.White,
            Padding = Padding.Empty,
            Margin = new Padding(0, 0, 4, 0)
        };
        _btnPrinterPower.FlatAppearance.BorderSize = 1;
        _btnPrinterPower.FlatAppearance.BorderColor = Color.FromArgb(95, 25, 25);
        _btnPrinterPower.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float cx = _btnPrinterPower.ClientSize.Width / 2f;
            float cy = _btnPrinterPower.ClientSize.Height / 2f + 0.5f;
            using var pen = new Pen(Color.White, 1.8f)
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };
            g.DrawArc(pen, cx - 5.5f, cy - 5.5f, 11f, 11f, -55f, 290f);
            g.DrawLine(pen, cx, cy - 7f, cx, cy - 1f);
        };
        _btnPrinterPower.Click += (_, _) =>
        {
            _machine.Printer.IsPoweredOn = !_machine.Printer.IsPoweredOn;
            FocusScreen();
        };

        _btnOpenPrinter = new NonSelectableButton
        {
            Text = string.Empty,
            AutoSize = false,
            Size = new Size(34, 22),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(32, 34, 40),
            ForeColor = Color.White,
            Padding = Padding.Empty,
            Margin = new Padding(0, 0, 0, 0)
        };
        _btnOpenPrinter.FlatAppearance.BorderSize = 1;
        _btnOpenPrinter.FlatAppearance.BorderColor = Color.FromArgb(72, 76, 86);
        _btnOpenPrinter.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int w = _btnOpenPrinter.ClientSize.Width;
            int h = _btnOpenPrinter.ClientSize.Height;
            int x = (w - 18) / 2;
            int y = (h - 16) / 2;

            using var linePen = new Pen(Color.FromArgb(225, 228, 235), 1.3f);
            using var paperBrush = new SolidBrush(Color.FromArgb(235, 238, 242));
            using var bodyBrush = new SolidBrush(Color.FromArgb(70, 74, 84));

            // Gornja ivica papira
            g.FillRectangle(paperBrush, x + 4, y, 10, 5);
            g.DrawRectangle(linePen, x + 4, y, 10, 5);

            // Telo štampača
            g.FillRectangle(bodyBrush, x, y + 4, 18, 8);
            g.DrawRectangle(linePen, x, y + 4, 18, 8);

            // Statusna LED tačka na telu štampača
            Color ledColor = !_machine.Printer.IsPoweredOn
                ? Color.FromArgb(110, 110, 120)
                : (_machine.Printer.IsOnline ? Color.FromArgb(70, 225, 105) : Color.FromArgb(240, 185, 70));
            using (var ledBrush = new SolidBrush(ledColor))
                g.FillEllipse(ledBrush, x + 13, y + 6.5f, 3f, 3f);

            // Donja fioka papira
            g.FillRectangle(paperBrush, x + 3, y + 10, 12, 6);
            g.DrawRectangle(linePen, x + 3, y + 10, 12, 6);
            using var textPen = new Pen(Color.FromArgb(80, 84, 92), 1f);
            g.DrawLine(textPen, x + 5, y + 12, x + 13, y + 12);
            g.DrawLine(textPen, x + 5, y + 14, x + 11, y + 14);
        };
        _btnOpenPrinter.Click += (_, _) =>
        {
            ToggleVirtualPrinter();
            FocusScreen();
        };

        _btnPrintScreen = new NonSelectableButton
        {
            Text = string.Empty,
            AutoSize = false,
            Size = new Size(34, 22),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(32, 34, 40),
            ForeColor = Color.White,
            Padding = Padding.Empty,
            Margin = new Padding(4, 0, 0, 0)
        };
        _btnPrintScreen.FlatAppearance.BorderSize = 1;
        _btnPrintScreen.FlatAppearance.BorderColor = Color.FromArgb(72, 76, 86);
        _btnPrintScreen.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int w = _btnPrintScreen.ClientSize.Width;
            int h = _btnPrintScreen.ClientSize.Height;
            int x = (w - 18) / 2;
            int y = (h - 15) / 2;

            bool ready = _machine.Printer.IsReadyForHandshake;
            Color fg = ready ? Color.FromArgb(225, 228, 235) : Color.FromArgb(125, 128, 138);
            Color accent = ready ? Color.FromArgb(90, 210, 125) : Color.FromArgb(120, 122, 130);

            using var linePen = new Pen(fg, 1.3f);
            using var screenBrush = new SolidBrush(Color.FromArgb(16, 18, 22));
            using var accentPen = new Pen(accent, 1.5f)
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };

            // Okvir mini monitora (PrtSc)
            g.FillRectangle(screenBrush, x + 1, y, 16, 11);
            g.DrawRectangle(linePen, x + 1, y, 16, 11);

            // Postolje monitora
            g.DrawLine(linePen, x + 9, y + 11, x + 9, y + 14);
            g.DrawLine(linePen, x + 5, y + 14, x + 13, y + 14);

            // Strelica nadole za snimak ekrana
            g.DrawLine(accentPen, x + 9, y + 2.5f, x + 9, y + 8f);
            g.DrawLine(accentPen, x + 6.5f, y + 5.8f, x + 9, y + 8.3f);
            g.DrawLine(accentPen, x + 11.5f, y + 5.8f, x + 9, y + 8.3f);
        };
        _btnPrintScreen.Click += (_, _) =>
        {
            PrintScreenToPrinter();
            FocusScreen();
        };

        _printerDeckPanel.Controls.AddRange([_lblPrinterStatus, _btnPrinterPower, _btnOpenPrinter, _btnPrintScreen]);
        _topPanel.Controls.Add(_printerDeckPanel);

        _screenHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black
        };
        _screenHost.Resize += (_, _) => LayoutScreen();

        _screenControl = new OraoScreenControl();
        _screenControl.SetFrameBuffer(_screenBitmap);
        _screenControl.MouseDown += (_, _) => FocusScreen();
        _screenControl.KeyDown += OnScreenKeyDown;
        _screenControl.KeyUp += OnScreenKeyUp;
        _screenControl.LostFocus += (_, _) => _pressedKeys.Clear();
        _keyLatchTicks.Clear();

        _screenHost.Controls.Add(_screenControl);
        Controls.Add(_screenHost);
        Controls.Add(_topPanel);

        SetScreenScale(0);
        SetScreenColor(Color.White);
        SetCpuSpeed(1.0);
        LoadInitialEpromFiles();
        _machine.Printer.StateChanged += UpdatePrinterBarUi;
        ApplyLocalization();
        LOCALIZATION_HELPER.LanguageChanged += OnLanguageChanged;

        _tickTimer = new System.Windows.Forms.Timer { Interval = 20 };
        _tickTimer.Tick += OnTimerTick;
        _printScreenTimer = new System.Windows.Forms.Timer { Interval = 15 };
        _printScreenTimer.Tick += (_, _) => ProcessNextPrintScreenChunk();

        _tickTimer.Start();
    }

    private void TogglePrinterModel(PrinterModel model)
    {
        bool disconnect = _machine.Printer.IsConnected && _machine.Printer.Model == model;
        if (disconnect)
        {
            if (_printerForm != null && !_printerForm.IsDisposed && _printerForm.Visible)
                _printerForm.Close();

            _machine.Printer.IsConnected = false;
            _printerDeckPanel.Visible = false;
            _miShowPrinterDeck.Checked = false;
            _miPrinterP40.Checked = false;
            _miPrinterP80.Checked = false;
            return;
        }

        bool wasConnected = _machine.Printer.IsConnected;
        _machine.Printer.Model = model;
        _machine.Printer.IsConnected = true;
        if (!wasConnected)
            _machine.Printer.IsPoweredOn = false;

        _printerDeckPanel.Visible = true;
        _miShowPrinterDeck.Checked = true;
        _miPrinterP40.Checked = model == PrinterModel.P40;
        _miPrinterP80.Checked = model == PrinterModel.P80;
        UpdatePrinterBarUi();
    }

    private void UpdatePrinterBarUi()
    {
        if (IsDisposed)
            return;
        if (InvokeRequired)
        {
            BeginInvoke(new Action(UpdatePrinterBarUi));
            return;
        }

        string modelName = _machine.Printer.Model == PrinterModel.P80 ? "PEL P-80" : "PEL P-40";
        bool poweredOn = _machine.Printer.IsPoweredOn;
        bool effectivelyOnline = poweredOn && _machine.Printer.IsOnline;
        string state = effectivelyOnline
            ? LOCALIZATION_HELPER.GetString("emu.printer.state.online", "ONLINE")
            : LOCALIZATION_HELPER.GetString("emu.printer.state.offline", "OFFLINE");

        _lblPrinterStatus.Text = $"{modelName} {state}";
        _lblPrinterStatus.ForeColor = !poweredOn
            ? Color.FromArgb(220, 110, 110)
            : (effectivelyOnline ? Color.FromArgb(130, 210, 145) : Color.FromArgb(230, 180, 95));

        _btnPrinterPower.BackColor = poweredOn
            ? Color.FromArgb(38, 128, 58)
            : Color.FromArgb(145, 38, 38);
        _btnPrinterPower.FlatAppearance.BorderColor = poweredOn
            ? Color.FromArgb(25, 90, 40)
            : Color.FromArgb(95, 25, 25);
        _btnPrinterPower.Invalidate();
        _btnOpenPrinter.Invalidate();
        _btnPrintScreen.Invalidate();
        _tapeToolTip.SetToolTip(_btnPrinterPower, LOCALIZATION_HELPER.GetString("emu.printer.tip.power", "Power ON / OFF"));
        _tapeToolTip.SetToolTip(_btnOpenPrinter, LOCALIZATION_HELPER.GetString("emu.printer.tip.open", "Open printer window"));
        _tapeToolTip.SetToolTip(_btnPrintScreen, LOCALIZATION_HELPER.GetString("emu.printer.tip.prtsc", "Štampaj ekran (PrtSc)"));
    }

    private void PrintScreenToPrinter()
    {
        if (_printScreenTimer.Enabled)
            return;

        var printer = _machine.Printer;
        if (!printer.IsConnected)
        {
            MessageBox.Show(
                this,
                LOCALIZATION_HELPER.GetString("emu.printer.err.not_connected", "Štampač nije povezan. Izaberite PEL P-40 ili PEL P-80 u podešavanjima."),
                LOCALIZATION_HELPER.GetString("emu.printer.err.title", "Štampač nije spreman"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!printer.IsPoweredOn)
        {
            MessageBox.Show(
                this,
                LOCALIZATION_HELPER.GetString("emu.printer.err.powered_off", "Štampač je isključen. Uključite ga na dugme ON/OFF pre štampe ekrana."),
                LOCALIZATION_HELPER.GetString("emu.printer.err.title", "Štampač nije spreman"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!printer.IsOnline)
        {
            MessageBox.Show(
                this,
                LOCALIZATION_HELPER.GetString("emu.printer.err.offline", "Štampač je u OFFLINE režimu. Prebacite ga na ONLINE pre štampe ekrana."),
                LOCALIZATION_HELPER.GetString("emu.printer.err.title", "Štampač nije spreman"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        OpenVirtualPrinter();

        // Ako na tekućoj strani već ima štampe, uvuci novu stranu pre početka PrtSc štampe
        int ffDelayMs = 0;
        if (printer.HasContentOnCurrentPage)
        {
            int linesRemaining = printer.LinesRemainingOnPage;
            printer.FormFeed();
            ffDelayMs = Math.Max(220, linesRemaining * 22 + 120);
        }

        // Snimak VRAM-a u trenutku klika da skrolovanje ili igra ne pocepaju sliku tokom štampe
        byte[] vram = new byte[OraoMachine.VideoRamLength];
        Array.Copy(_machine.Memory, OraoMachine.VideoRamStart, vram, 0, OraoMachine.VideoRamLength);

        const int bytesPerRow = 32;   // 256 px / 8 bajtova po redu
        const int totalRows = 256;    // $6000..$7FFF (8 KB video RAM)

        var stream = new List<byte>(printer.Model == PrinterModel.P80 ? 38000 : 8600);

        if (printer.Model == PrinterModel.P80)
        {
            // P-80: centrirano 8 razmaka + ESC L 0 3 (768 kolona, 3x1.5 = tačno 1:1 proporcija)
            ReadOnlySpan<int> rowMap =
            [
                0, 0, 1, 2, 2, 3, 4, 4,
                5, 6, 6, 7, 8, 8, 9, 10,
                10, 11, 12, 12, 13, 14, 14, 15
            ];

            for (int baseRow = 0; baseRow < totalRows; baseRow += 16)
            {
                for (int sub = 0; sub < 24; sub += 8)
                {
                    for (int s = 0; s < 8; s++)
                        stream.Add(0x20);

                    stream.Add(0x1B);
                    stream.Add(0x4C); // ESC L (dvostruka gustina, 12 tačaka/koloni)
                    stream.Add(0x00);
                    stream.Add(0x03); // 768 kolona

                    for (int bx = 0; bx < bytesPerRow; bx++)
                    {
                        for (int bit = 0; bit < 8; bit++)
                        {
                            byte mask = (byte)(1 << bit);
                            byte outByte = 0;
                            for (int p = 0; p < 8; p++)
                            {
                                int srcRow = baseRow + rowMap[sub + p];
                                outByte <<= 1;
                                if ((vram[srcRow * bytesPerRow + bx] & mask) != 0)
                                    outByte |= 1;
                            }
                            stream.Add(outByte);
                            stream.Add(outByte);
                            stream.Add(outByte);
                        }
                    }

                    stream.Add(0x0D);
                    stream.Add(0x0A);
                }
            }

            _printScreenChunkSize = 24; // ~0.5 s po traci (realistična brzina glave)
        }
        else
        {
            // P-40: ESC K 0 1 (256 kolona, 1x1)
            for (int baseRow = 0; baseRow < totalRows; baseRow += 8)
            {
                stream.Add(0x1B);
                stream.Add(0x4B); // ESC K (jednostruka gustina, 6 tačaka/koloni)
                stream.Add(0x00);
                stream.Add(0x01); // 256 kolona

                for (int bx = 0; bx < bytesPerRow; bx++)
                {
                    for (int bit = 0; bit < 8; bit++)
                    {
                        byte mask = (byte)(1 << bit);
                        byte outByte = 0;
                        for (int r = 0; r < 8; r++)
                        {
                            int srcRow = baseRow + r;
                            outByte <<= 1;
                            if ((vram[srcRow * bytesPerRow + bx] & mask) != 0)
                                outByte |= 1;
                        }
                        stream.Add(outByte);
                    }
                }

                stream.Add(0x0D);
                stream.Add(0x0A);
            }

            _printScreenChunkSize = 8; // ~0.5 s po traci (realistična brzina glave)
        }

        // Reset štampača (ESC @) na kraju štampe ekrana
        stream.Add(0x1B);
        stream.Add(0x40);

        _printScreenData = stream.ToArray();
        _printScreenPos = 0;
        _printScreenStartAtMs = Environment.TickCount64 + ffDelayMs;

        _btnPrintScreen.Enabled = false;
        _btnPrintScreen.Invalidate();
        _printScreenTimer.Start();
    }

    private void ProcessNextPrintScreenChunk()
    {
        var printer = _machine.Printer;
        if (_printScreenPos >= _printScreenData.Length || !printer.IsConnected || !printer.IsPoweredOn || !printer.IsOnline)
        {
            _printScreenTimer.Stop();
            _printScreenData = [];
            _printScreenPos = 0;
            _btnPrintScreen.Enabled = true;
            _btnPrintScreen.Invalidate();
            return;
        }

        if (Environment.TickCount64 < _printScreenStartAtMs)
            return;

        int end = Math.Min(_printScreenData.Length, _printScreenPos + _printScreenChunkSize);
        for (int i = _printScreenPos; i < end; i++)
            printer.WriteByte(_printScreenData[i]);
        _printScreenPos = end;

        if (_printScreenPos >= _printScreenData.Length)
        {
            _printScreenTimer.Stop();
            _printScreenData = [];
            _printScreenPos = 0;
            _btnPrintScreen.Enabled = true;
            _btnPrintScreen.Invalidate();
        }
    }

    public void FocusScreen() => _screenControl.Focus();

    public void ClearPressedKeys()
    {
        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
    }

    public void SetPaused(bool paused)
    {
        _paused = paused;
        if (paused)
        {
            _tickTimer.Stop();
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
        }
        else
        {
            _frameClock.Restart();
            _tickTimer.Start();
        }
    }

    public void SetScreenScale(int scale)
    {
        _screenScale = Math.Clamp(scale, 0, 3);
        _miZoomFit.Checked = _screenScale == 0;
        _miZoom1x.Checked = _screenScale == 1;
        _miZoom2x.Checked = _screenScale == 2;
        _miZoom3x.Checked = _screenScale == 3;
        LayoutScreen();
        ScaleRequested?.Invoke(_screenScale);
        FocusScreen();
    }

    private void OnLanguageChanged()
    {
        if (InvokeRequired)
        {
            BeginInvoke(ApplyLocalization);
            return;
        }
        ApplyLocalization();
    }

    private ListBox CreateLanguageListBox()
    {
        var listBox = new ListBox
        {
            Size = new Size(230, 280),
            IntegralHeight = false,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(18, 18, 18),
            ForeColor = Color.FromArgb(230, 230, 230),
            Font = Font,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 24,
            SelectionMode = SelectionMode.One,
            Cursor = Cursors.Hand
        };

        listBox.DrawItem += (_, e) =>
        {
            if (e.Index < 0 || e.Index >= listBox.Items.Count)
                return;

            var entry = (LanguageMenuItem)listBox.Items[e.Index];
            bool isCurrent = string.Equals(entry.Code, LOCALIZATION_HELPER.CurrentLanguage, StringComparison.OrdinalIgnoreCase);
            bool isHovered = e.Index == _hoveredLanguageIndex;

            Color bg = isHovered ? Color.FromArgb(42, 42, 42) : Color.FromArgb(18, 18, 18);
            using (var bgBrush = new SolidBrush(bg))
                e.Graphics.FillRectangle(bgBrush, e.Bounds);

            if (isCurrent)
            {
                var checkRect = new Rectangle(e.Bounds.Left + 6, e.Bounds.Top + (e.Bounds.Height - 16) / 2, 16, 16);
                using var pen = new Pen(Color.White, 2f);
                var prevMode = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.DrawLines(pen, [
                    new Point(checkRect.Left + 3, checkRect.Top + checkRect.Height / 2),
                    new Point(checkRect.Left + checkRect.Width / 2 - 1, checkRect.Bottom - 4),
                    new Point(checkRect.Right - 3, checkRect.Top + 4)
                ]);
                e.Graphics.SmoothingMode = prevMode;
            }

            var textRect = new Rectangle(e.Bounds.Left + 26, e.Bounds.Top, Math.Max(0, e.Bounds.Width - 30), e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                entry.DisplayName,
                e.Font ?? Font,
                textRect,
                Color.FromArgb(230, 230, 230),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        };

        listBox.MouseMove += (_, e) =>
        {
            int idx = listBox.IndexFromPoint(e.Location);
            if (idx != _hoveredLanguageIndex)
            {
                _hoveredLanguageIndex = idx;
                listBox.Invalidate();
            }
        };

        listBox.MouseLeave += (_, _) =>
        {
            if (_hoveredLanguageIndex != -1)
            {
                _hoveredLanguageIndex = -1;
                listBox.Invalidate();
            }
        };

        listBox.MouseEnter += (_, _) => listBox.Focus();

        listBox.MouseClick += (_, e) =>
        {
            int idx = listBox.IndexFromPoint(e.Location);
            if (idx >= 0 && idx < listBox.Items.Count)
            {
                var entry = (LanguageMenuItem)listBox.Items[idx];
                LOCALIZATION_HELPER.SetLanguage(entry.Code);
            }
        };

        listBox.KeyDown += (_, e) =>
        {
            if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) &&
                listBox.SelectedIndex >= 0 && listBox.SelectedIndex < listBox.Items.Count)
            {
                var entry = (LanguageMenuItem)listBox.Items[listBox.SelectedIndex];
                LOCALIZATION_HELPER.SetLanguage(entry.Code);
                e.Handled = true;
            }
        };

        return listBox;
    }

    private void ScrollActiveLanguageIntoView()
    {
        for (int i = 0; i < _languageListBox.Items.Count; i++)
        {
            var entry = (LanguageMenuItem)_languageListBox.Items[i];
            if (string.Equals(entry.Code, LOCALIZATION_HELPER.CurrentLanguage, StringComparison.OrdinalIgnoreCase))
            {
                _languageListBox.SelectedIndex = i;
                _languageListBox.TopIndex = Math.Max(0, i - 5);
                break;
            }
        }
    }

    private void RebuildLanguageMenu()
    {
        var languages = LOCALIZATION_HELPER.GetAvailableLanguages();
        if (_languageListBox.Items.Count != languages.Count)
        {
            _languageListBox.BeginUpdate();
            _languageListBox.Items.Clear();
            foreach (var (code, displayName) in languages)
                _languageListBox.Items.Add(new LanguageMenuItem(code, displayName));
            _languageListBox.EndUpdate();
        }
        else
        {
            _languageListBox.Invalidate();
        }
    }

    private sealed record LanguageMenuItem(string Code, string DisplayName);

    public void ApplyLocalization()
    {
        _btnSettings.Text = LOCALIZATION_HELPER.GetString("emu.btn.settings", "Podešavanja ▾");

        _miComponentsRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.components");
        _miShowTapeDeck.Text = LOCALIZATION_HELPER.GetString("emu.menu.comp.tape");
        _miShowDiskDeck.Text = LOCALIZATION_HELPER.GetString("emu.menu.comp.disk");
        _miShowPrinterDeck.Text = LOCALIZATION_HELPER.GetString("emu.menu.comp.printer");
        _miPrinterP40.Text = LOCALIZATION_HELPER.GetString("emu.menu.comp.printer.p40", "PEL P-40 (40 kolona)");
        _miPrinterP80.Text = LOCALIZATION_HELPER.GetString("emu.menu.comp.printer.p80", "PEL P-80 (80 kolona)");

        _miMonitorRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.monitor");
        _miZoomRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.zoom");
        _miZoomFit.Text = LOCALIZATION_HELPER.GetString("emu.menu.zoom.auto");
        _miZoom1x.Text = LOCALIZATION_HELPER.GetString("emu.menu.zoom.1x");
        _miZoom2x.Text = LOCALIZATION_HELPER.GetString("emu.menu.zoom.2x");
        _miZoom3x.Text = LOCALIZATION_HELPER.GetString("emu.menu.zoom.3x");

        _miColorRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.color");
        _miColorWhite.Text = LOCALIZATION_HELPER.GetString("emu.menu.color.white");
        _miColorGreen.Text = LOCALIZATION_HELPER.GetString("emu.menu.color.green");
        _miColorAmber.Text = LOCALIZATION_HELPER.GetString("emu.menu.color.amber");
        _miColorCyan.Text = LOCALIZATION_HELPER.GetString("emu.menu.color.cyan");
        _miColorCustom.Text = LOCALIZATION_HELPER.GetString("emu.menu.color.custom");

        _miComputerRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.computer");
        _miRomRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.rom");
        _miRom13.Text = LOCALIZATION_HELPER.GetString("emu.menu.rom.orao13");
        _miRom103.Text = LOCALIZATION_HELPER.GetString("emu.menu.rom.orao103");
        _miRom102.Text = LOCALIZATION_HELPER.GetString("emu.menu.rom.orao102");
        _miRomCustom.Text = LOCALIZATION_HELPER.GetString("emu.menu.rom.custom");

        _miSpeedRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.speed");
        _miSpeed100.Text = LOCALIZATION_HELPER.GetString("emu.menu.speed.100");
        _miSpeed200.Text = LOCALIZATION_HELPER.GetString("emu.menu.speed.200");
        _miSpeed500.Text = LOCALIZATION_HELPER.GetString("emu.menu.speed.500");
        _miSpeed1000.Text = LOCALIZATION_HELPER.GetString("emu.menu.speed.1000");
        _miSpeedMax.Text = LOCALIZATION_HELPER.GetString("emu.menu.speed.max");

        _miSoundEnabled.Text = LOCALIZATION_HELPER.GetString("emu.menu.sound");
        _miWarmReset.Text = LOCALIZATION_HELPER.GetString("emu.menu.warm_reset");
        _miColdReset.Text = LOCALIZATION_HELPER.GetString("emu.menu.cold_reset");

        _miTapeRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape");
        _miTapeInsert.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.insert");
        _miTapeEject.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.eject");
        _miLoadTap.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.quick_tap");
        _miTapePlay.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.play");
        _miTapeRecord.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.record");
        _miTapeStop.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.stop");
        _miTapeRewind.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.rewind");
        _miTapeStepBack.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.step_back");
        _miTapeStepFwd.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.step_fwd");
        _miTapeResetCounter.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.reset_counter");
        _miTapeTurbo.Text = LOCALIZATION_HELPER.GetString("emu.menu.tape.turbo");

        _miMemoryRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.memory");
        _miDumpLoad.Text = LOCALIZATION_HELPER.GetString("emu.menu.mem.load");
        _miDumpSaveSnapshot.Text = LOCALIZATION_HELPER.GetString("emu.menu.mem.save_snap");
        _miDumpSaveRaw64K.Text = LOCALIZATION_HELPER.GetString("emu.menu.mem.save_64k");
        _miDumpSaveText64K.Text = LOCALIZATION_HELPER.GetString("emu.menu.mem.save_txt");

        _miLanguageRoot.Text = LOCALIZATION_HELPER.GetString("emu.menu.language", "Language");
        RebuildLanguageMenu();
        _miCloseMenu.Text = LOCALIZATION_HELPER.GetString("emu.menu.close");

        _lblDiskTitle.Text = LOCALIZATION_HELPER.GetString("emu.periph.disk");
        _lblDiskStatus.Text = LOCALIZATION_HELPER.GetString("emu.periph.coming_soon");

        _lblPrinterTitle.Text = LOCALIZATION_HELPER.GetString("emu.periph.printer", "Štampač");
        UpdatePrinterBarUi();

        _tapeToolTip.SetToolTip(_cassetteVisual, LOCALIZATION_HELPER.GetString("emu.tape.tip.cassette"));
        _tapeToolTip.SetToolTip(_btnTapeRewind, LOCALIZATION_HELPER.GetString("emu.tape.tip.rewind"));
        _tapeToolTip.SetToolTip(_btnTapeStepBack, LOCALIZATION_HELPER.GetString("emu.tape.tip.step_back"));
        _tapeToolTip.SetToolTip(_btnTapePlay, LOCALIZATION_HELPER.GetString("emu.tape.tip.play"));
        _tapeToolTip.SetToolTip(_btnTapePause, LOCALIZATION_HELPER.GetString("emu.tape.tip.pause"));
        _tapeToolTip.SetToolTip(_btnTapeStop, LOCALIZATION_HELPER.GetString("emu.tape.tip.stop"));
        _tapeToolTip.SetToolTip(_btnTapeStepFwd, LOCALIZATION_HELPER.GetString("emu.tape.tip.step_fwd"));
        _tapeToolTip.SetToolTip(_btnTapeRecord, LOCALIZATION_HELPER.GetString("emu.tape.tip.record"));
        _tapeToolTip.SetToolTip(_lblTapeCounter, LOCALIZATION_HELPER.GetString("emu.tape.tip.counter"));

        _lastTapeVisualKey = string.Empty;
        UpdateTapeMenuState();
    }

    private void CloseSettingsMenu()
    {
        _allowCloseSettingsMenu = true;
        _settingsMenu.Close();
        _allowCloseSettingsMenu = false;
    }

    private void AttachPersistentMenuBehavior(ToolStripDropDown dropDown)
    {
        dropDown.Closing += (_, e) =>
        {
            if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked && !_allowCloseSettingsMenu)
                e.Cancel = true;
        };

        foreach (ToolStripItem item in dropDown.Items)
        {
            if (item is ToolStripMenuItem menuItem && menuItem.HasDropDownItems)
                AttachPersistentMenuBehavior(menuItem.DropDown);
        }
    }

    private static void ToggleComponentPanel(ToolStripMenuItem menuItem, Control panel)
    {
        panel.Visible = !panel.Visible;
        menuItem.Checked = panel.Visible;
    }

    private static (FlowLayoutPanel Panel, Label TitleLabel, Label StatusLabel) CreatePlaceholderPeripheralPanel()
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.FromArgb(20, 20, 24),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 12, 2),
            Padding = new Padding(6, 3, 8, 3)
        };

        var titleLabel = new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(215, 215, 225),
            BackColor = Color.Transparent,
            Margin = new Padding(0, 2, 6, 0)
        };

        var statusLabel = new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(140, 180, 145),
            BackColor = Color.Transparent,
            Margin = new Padding(0, 2, 0, 0)
        };

        panel.Controls.Add(titleLabel);
        panel.Controls.Add(statusLabel);

        return (panel, titleLabel, statusLabel);
    }

    public void OpenVirtualPrinter()
    {
        if (_printerForm == null || _printerForm.IsDisposed)
            _printerForm = new VirtualPrinterForm(_machine.Printer);

        if (!_printerForm.Visible)
            _printerForm.Show(FindForm());

        if (_printerForm.WindowState == FormWindowState.Minimized)
            _printerForm.WindowState = FormWindowState.Normal;

        _printerForm.BringToFront();
    }

    public void ToggleVirtualPrinter()
    {
        if (_printerForm != null && !_printerForm.IsDisposed && _printerForm.Visible && _printerForm.WindowState != FormWindowState.Minimized)
        {
            _printerForm.WindowState = FormWindowState.Minimized;
            return;
        }

        OpenVirtualPrinter();
    }

    private void LayoutScreen()
    {
        if (_screenScale == 0)
        {
            _screenControl.Dock = DockStyle.Fill;
        }
        else
        {
            _screenControl.Dock = DockStyle.None;
            int side = OraoVideoRenderer.Width * _screenScale;
            int x = Math.Max(0, (_screenHost.ClientSize.Width - side) / 2);
            int y = Math.Max(0, (_screenHost.ClientSize.Height - side) / 2);
            _screenControl.Location = new Point(x, y);
            _screenControl.Size = new Size(side, side);
        }
        _screenControl.Invalidate();
    }

    public void RunBasicCode(string basicSource, bool coldReset = true, bool autoStart = false)
    {
        if (string.IsNullOrWhiteSpace(basicSource))
            return;

        if (coldReset)
        {
            _machine.ColdReset();
            _machine.StepCycles(500_000, 1.0);
            _machine.EnqueueAutoType("BC\r");
            _machine.StepCycles(500_000, 1.0);
            _machine.EnqueueAutoType("\r");
            _machine.StepCycles(500_000, 1.0);
        }

        string normalized = basicSource
        .Replace("\r\n", "\r")
        .Replace("\n", "\r")
        .TrimEnd('\r');

        _machine.EnqueueAutoType(normalized + "\r");

        if (autoStart)
        {
            _machine.EnqueueAutoType("RUN\r");
        }

        SetPaused(false);
        FocusScreen();
    }

    public void RunMachineCode(
        IEnumerable<(ushort Address, byte[] Bytes)> segments,
        ushort execAddress,
        bool coldReset = true,
        bool autoStart = true,
        bool enterBasic = false)
    {
        if (coldReset)
        {
            _machine.ColdReset();
            _machine.StepCycles(500_000, 1.0); // ulazi u Monitor ('*')

            if (enterBasic)
            {
                _machine.EnqueueAutoType("BC\r");
                _machine.UpdateKeyboardState(_ => false);
                _machine.StepCycles(500_000, 1.0); // 'MEM SIZE ?'

                _machine.EnqueueAutoType("\r");
                _machine.UpdateKeyboardState(_ => false);
                _machine.StepCycles(2_500_000, 1.0); // završi RAM test ($AA) i uđi u READY
            }
        }

        foreach (var (address, bytes) in segments)
        {
            if (bytes.Length > 0)
                _machine.LoadCodeToMemory(address, bytes);
        }

        if (autoStart)
        {
            string cmd = enterBasic
            ? $"LNK {execAddress}\r"
            : $"U{execAddress:X4}\r";

            _machine.EnqueueAutoType(cmd);
            _machine.UpdateKeyboardState(_ => false);
        }

        SetPaused(false);
        FocusScreen();
    }

    private void SetScreenColor(Color color)
    {
        _screenColor = color;
        _miColorWhite.Checked = color.ToArgb() == Color.White.ToArgb();
        _miColorGreen.Checked = color.ToArgb() == Color.FromArgb(51, 255, 51).ToArgb();
        _miColorAmber.Checked = color.ToArgb() == Color.FromArgb(255, 176, 0).ToArgb();
        _miColorCyan.Checked = color.ToArgb() == Color.FromArgb(0, 235, 255).ToArgb();
        _miColorCustom.Checked = !(_miColorWhite.Checked || _miColorGreen.Checked || _miColorAmber.Checked || _miColorCyan.Checked);
        _screenControl.Invalidate();
        FocusScreen();
    }

    private void ChooseCustomScreenColor()
    {
        CloseSettingsMenu();
        using var dialog = new ColorDialog { Color = _screenColor, FullOpen = true };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            SetScreenColor(dialog.Color);
        else
            FocusScreen();
    }

    private void SetCpuSpeed(double factor)
    {
        _cpuSpeedFactor = factor;
        _machine.ThrottleKeyRepeat = factor <= 0.0 || factor > 1.01;
        _miSpeed100.Checked = Math.Abs(factor - 1.0) < 0.01;
        _miSpeed200.Checked = Math.Abs(factor - 2.0) < 0.01;
        _miSpeed500.Checked = Math.Abs(factor - 5.0) < 0.01;
        _miSpeed1000.Checked = Math.Abs(factor - 10.0) < 0.01;
        _miSpeedMax.Checked = factor <= 0.0;
        FocusScreen();
    }

    private void LoadInitialEpromFiles()
    {
        if (TryFindRomFile("ORAO13.ROM", out string orao13))
            _machine.LoadRom(orao13);
        else if (TryFindRomFile("BAS13.ROM", out string bas13) && TryFindRomFile("CRT13.ROM", out string crt13))
        {
            _machine.LoadRom(bas13, OraoMemoryMap.RomC000Start, resetAfterLoad: false);
            _machine.LoadRom(crt13, OraoMemoryMap.RomE000Start, resetAfterLoad: true);
        }
        else if (TryFindRomFile("BAS12.ROM", out string bas12) && TryFindRomFile("CRT12.ROM", out string crt12))
        {
            _machine.LoadRom(bas12, OraoMemoryMap.RomC000Start, resetAfterLoad: false);
            _machine.LoadRom(crt12, OraoMemoryMap.RomE000Start, resetAfterLoad: true);
        }
        UpdateRomMenuChecks();
    }

    private void LoadPresetRom16K(string fileName)
    {
        if (TryFindRomFile(fileName, out string path))
        {
            _machine.LoadRom(path);
            UpdateRomMenuChecks();
            UpdateTapeMenuState();
            FocusScreen();
        }
        else
            LoadRomOrCrtDialog();
    }

    private void LoadPresetRomPair(string basFile, string crtFile)
    {
        if (TryFindRomFile(basFile, out string basPath) && TryFindRomFile(crtFile, out string crtPath))
        {
            _machine.LoadRom(basPath, OraoMemoryMap.RomC000Start, resetAfterLoad: false);
            _machine.LoadRom(crtPath, OraoMemoryMap.RomE000Start, resetAfterLoad: true);
            UpdateRomMenuChecks();
            UpdateTapeMenuState();
            FocusScreen();
        }
        else
            LoadRomOrCrtDialog();
    }

    private static bool TryFindRomFile(string fileName, out string foundPath)
    {
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, fileName),
            Path.Combine(AppContext.BaseDirectory, "EPROM", fileName),
            Path.Combine(AppContext.BaseDirectory, "roms", fileName)
        ];

        foreach (string path in candidates)
        {
            if (File.Exists(path))
            {
                foundPath = path;
                return true;
            }
        }
        foundPath = string.Empty;
        return false;
    }

    private void LoadRomOrCrtDialog()
    {
        CloseSettingsMenu();
        string epromDir = Path.Combine(AppContext.BaseDirectory, "EPROM");
        string initialDir = Directory.Exists(epromDir) ? epromDir : AppContext.BaseDirectory;

        using var dialog = new OpenFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.rom.title"),
            InitialDirectory = initialDir,
            Multiselect = true,
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.rom.filter")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        { FocusScreen(); return; }

        string[] files = dialog.FileNames;
        for (int i = 0; i < files.Length; i++)
            _machine.LoadRom(files[i], loadAddress: null, resetAfterLoad: i == files.Length - 1);

        UpdateRomMenuChecks();
        UpdateTapeMenuState();
        FocusScreen();
    }

    private void LoadTapDialog()
    {
        CloseSettingsMenu();
        using var dialog = new OpenFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.tap_ram.title"),
            InitialDirectory = AppContext.BaseDirectory,
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.tap_ram.filter")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            FocusScreen();
            return;
        }

        try
        {
            OraoTapProgram tap = OraoTapLoader.LoadFromFile(dialog.FileName);
            if (tap.Type == OraoTapType.Basic)
            {
                _machine.EnqueueAutoType(tap.BasicText + "\r");
            }
            else
            {
                foreach (OraoTapSegment seg in tap.Segments)
                    _machine.LoadCodeToMemory(seg.StartAddress, seg.Bytes);

                _pressedKeys.Clear();
                _keyLatchTicks.Clear();
                _machine.ClearAutoType();

                if (tap.AutoStartAddress.HasValue)
                    _machine.Cpu.Pc = tap.AutoStartAddress.Value;
                else
                {
                    bool touchesInputVector = tap.Segments.Any(s => s.StartAddress <= 0x0215 && s.StartAddress + s.Bytes.Length > 0x0214);
                    bool touchesOutputVector = tap.Segments.Any(s => s.StartAddress <= 0x0217 && s.StartAddress + s.Bytes.Length > 0x0216);
                    ushort inputVec = (ushort)(_machine.Memory[0x0214] | (_machine.Memory[0x0215] << 8));
                    ushort outputVec = (ushort)(_machine.Memory[0x0216] | (_machine.Memory[0x0217] << 8));

                    if (touchesInputVector && inputVec is not (0xE500 or 0xFFFF or 0x0000) && inputVec < 0xC000)
                        _machine.Cpu.Pc = inputVec;
                    else if (touchesOutputVector && outputVec is not (0xE762 or 0xE745 or 0xFFFF or 0x0000) && outputVec < 0xC000)
                        _machine.Cpu.Pc = outputVec;
                    else if (touchesOutputVector)
                        _machine.EnqueueAutoType("\r");
                    else
                    {
                        string summary = string.Join(Environment.NewLine, tap.Segments.Select(s => $"- '{s.Name}' ({s.Bytes.Length} B) -> ${s.StartAddress:X4} ({s.StartAddress})"));
                        MessageBox.Show(this, LOCALIZATION_HELPER.GetString("emu.dlg.tap_ram.loaded_msg", summary), LOCALIZATION_HELPER.GetString("emu.dlg.tap_ram.loaded_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, LOCALIZATION_HELPER.GetString("emu.dlg.tap_ram.err_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void ToggleInsertEjectTape()
    {
        if (_machine.Tape.IsLoaded)
        {
            _machine.Tape.Eject();
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            UpdateTapeMenuState();
            FocusScreen();
            return;
        }

        InsertTapeDialog();
    }

    private void InsertTapeDialog()
    {
        CloseSettingsMenu();
        using var dialog = new OpenFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.tape_insert.title"),
            InitialDirectory = AppContext.BaseDirectory,
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.tape_insert.filter")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            FocusScreen();
            return;
        }

        try
        { _machine.Tape.LoadTapFile(dialog.FileName); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, LOCALIZATION_HELPER.GetString("emu.dlg.tape_insert.err_title"), MessageBoxButtons.OK, MessageBoxIcon.Error); }

        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
        _frameClock.Restart();
        UpdateTapeMenuState();
        FocusScreen();
    }

    private static string GetDumpDirectory()
    {
        string dumpDir = Path.Combine(AppContext.BaseDirectory, "ORAO DMP");
        try
        {
            Directory.CreateDirectory(dumpDir);
            return dumpDir;
        }
        catch
        {
            return Directory.Exists(dumpDir) ? dumpDir : AppContext.BaseDirectory;
        }
    }

    private void LoadMemoryDumpDialog()
    {
        CloseSettingsMenu();
        using var dialog = new OpenFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_load.title"),
            InitialDirectory = GetDumpDirectory(),
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_load.filter")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            FocusScreen();
            return;
        }

        try
        {
            OraoMemoryDumpLoadResult result = OraoMemoryDump.LoadFromFile(dialog.FileName, _machine);
            OraoVideoRenderer.Render(
                _machine.Memory.AsSpan(OraoMachine.VideoRamStart, OraoMachine.VideoRamLength),
                _screenBitmap,
                _screenColor,
                Color.Black);
            _screenControl.Invalidate();
            UpdateTapeMenuState();

            if (!result.CpuRestored)
            {
                MessageBox.Show(
                    this,
                    LOCALIZATION_HELPER.GetString("emu.dlg.dmp_load.no_cpu_msg", result.BytesLoaded),
                    LOCALIZATION_HELPER.GetString("emu.dlg.dmp_load.ok_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, LOCALIZATION_HELPER.GetString("emu.dlg.dmp_load.err_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void SaveMemorySnapshot32KDialog()
    {
        CloseSettingsMenu();
        using var dialog = new SaveFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_snap.title"),
            InitialDirectory = GetDumpDirectory(),
            DefaultExt = "dmp",
            FileName = "oraostanje.dmp",
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_snap.filter")
        };

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(dialog, "dmp", isTapeProgram: false, owner: this);
        if (outputPath == null)
        {
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            FocusScreen();
            return;
        }

        try
        {
            byte[] data = OraoMemoryDump.CreateSnapshot32KBytes(_machine);
            File.WriteAllBytes(outputPath, data);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_snap.err_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void SaveMemoryRaw64KDialog()
    {
        CloseSettingsMenu();
        using var dialog = new SaveFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_64k.title"),
            InitialDirectory = GetDumpDirectory(),
            DefaultExt = "dmp",
            FileName = "orao64k.dmp",
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_64k.filter")
        };

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(dialog, "dmp", isTapeProgram: false, owner: this);
        if (outputPath == null)
        {
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            FocusScreen();
            return;
        }

        try
        {
            byte[] data = OraoMemoryDump.CreateRaw64KBytes(_machine);
            File.WriteAllBytes(outputPath, data);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_64k.err_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void SaveMemoryText64KDialog()
    {
        CloseSettingsMenu();
        using var dialog = new SaveFileDialog
        {
            Title = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_txt.title"),
            InitialDirectory = GetDumpDirectory(),
            DefaultExt = "txt",
            FileName = "oraomemorija.txt",
            Filter = LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_txt.filter")
        };

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(dialog, "txt", isTapeProgram: false, owner: this);
        if (outputPath == null)
        {
            _pressedKeys.Clear();
            _keyLatchTicks.Clear();
            FocusScreen();
            return;
        }

        try
        {
            string text = OraoMemoryDump.CreateHexText64K(_machine);
            File.WriteAllText(outputPath, text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, LOCALIZATION_HELPER.GetString("emu.dlg.dmp_save_txt.err_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _keyLatchTicks.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private NonSelectableButton CreateTapeButton(string text, int width, string tooltip, EventHandler onClick)
    {
        var btn = new NonSelectableButton
        {
            Text = text,
            Size = new Size(width, 28),
            Margin = new Padding(0, 0, 3, 0),
            Padding = Padding.Empty,
            Font = new Font("Segoe UI Symbol", 9f, FontStyle.Regular)
        };
        btn.Click += onClick;
        _tapeToolTip.SetToolTip(btn, tooltip);
        return btn;
    }

    private void PaintCassetteVisual(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int w = _cassetteVisual.ClientSize.Width;
        int h = _cassetteVisual.ClientSize.Height;

        bool loaded = _machine.Tape.IsLoaded;
        bool recording = _machine.Tape.IsRecording;

        // Gornja traka za etiketu kasete
        Color labelColor = recording
            ? Color.FromArgb(165, 45, 45)
            : (loaded ? Color.FromArgb(45, 110, 170) : Color.FromArgb(55, 55, 60));
        using (var labelBrush = new SolidBrush(labelColor))
        {
            g.FillRectangle(labelBrush, 3, 3, w - 6, 6);
        }

        // Prozorčić za pregled trake
        using (var winBrush = new SolidBrush(Color.FromArgb(14, 14, 16)))
        {
            g.FillRectangle(winBrush, 5, 11, w - 10, 12);
        }

        // Dva kotura kasete
        DrawReel(g, 13, 17, 4.5f, loaded || recording);
        DrawReel(g, w - 13, 17, 4.5f, loaded || recording);
    }

    private void DrawReel(Graphics g, float cx, float cy, float radius, bool hasTape)
    {
        Color reelColor = hasTape ? Color.FromArgb(220, 220, 220) : Color.FromArgb(85, 85, 90);
        using var pen = new Pen(reelColor, 1.3f);
        g.DrawEllipse(pen, cx - radius, cy - radius, radius * 2, radius * 2);

        for (int i = 0; i < 3; i++)
        {
            double rad = (_cassetteReelAngle + i * 120.0) * Math.PI / 180.0;
            float x2 = cx + (float)(Math.Cos(rad) * radius);
            float y2 = cy + (float)(Math.Sin(rad) * radius);
            g.DrawLine(pen, cx, cy, x2, y2);
        }
    }

    private static void StyleTapeButton(NonSelectableButton btn, Color? activeBack = null, Color? activeFore = null)
    {
        btn.Enabled = true;
        btn.FlatAppearance.BorderColor = Color.FromArgb(82, 82, 90);
        if (activeBack.HasValue)
        {
            btn.BackColor = activeBack.Value;
            btn.ForeColor = activeFore ?? Color.White;
        }
        else
        {
            btn.BackColor = Color.FromArgb(26, 26, 30);
            btn.ForeColor = activeFore ?? Color.FromArgb(245, 245, 245);
        }
    }

    private void UpdateTapeMenuState()
    {
        bool loaded = _machine.Tape.IsLoaded;
        bool playing = _machine.Tape.IsPlaying;
        bool paused = _machine.Tape.IsPaused;
        bool recording = _machine.Tape.IsRecording;
        int pct = _machine.Tape.ProgressPercent;

        bool hasData = _machine.Tape.HasTapeData;
        bool canPlay = loaded && !playing && !recording && hasData;
        bool canRecord = loaded && !recording;
        bool canStop = (loaded && (playing || paused)) || recording;
        bool canRewind = loaded && !recording;
        bool canStep = loaded && _machine.Tape.IsWavTape && !recording;

        string visualKey = $"{loaded}|{playing}|{paused}|{recording}|{hasData}|{pct}|{_machine.Tape.Counter}|{_machine.Tape.TapeName}|{(recording ? _machine.Tape.RecordedSeconds.ToString("F1") : string.Empty)}";
        if (visualKey == _lastTapeVisualKey)
            return;
        _lastTapeVisualKey = visualKey;

        _miTapeEject.Enabled = loaded;
        _miTapePlay.Enabled = canPlay;
        _miTapeRecord.Enabled = canRecord;
        _miTapeStop.Enabled = canStop;
        _miTapeRewind.Enabled = canRewind;
        _miTapeStepBack.Enabled = canStep;
        _miTapeStepFwd.Enabled = canStep;
        _miTapeResetCounter.Enabled = loaded || recording;

        _btnTapeEject.Text = loaded
            ? LOCALIZATION_HELPER.GetString("emu.tape.btn.eject", "⏏ Izbaci")
            : LOCALIZATION_HELPER.GetString("emu.tape.btn.insert", "⏏ Ubaci");
        _tapeToolTip.SetToolTip(_btnTapeEject, loaded
            ? LOCALIZATION_HELPER.GetString("emu.tape.tip.eject")
            : LOCALIZATION_HELPER.GetString("emu.tape.tip.insert"));

        StyleTapeButton(_btnTapeEject);
        StyleTapeButton(_btnTapeRewind);
        StyleTapeButton(_btnTapeStepBack);
        StyleTapeButton(_btnTapePlay, playing ? Color.FromArgb(0, 125, 65) : null);
        StyleTapeButton(_btnTapePause, paused ? Color.FromArgb(170, 115, 20) : null);
        StyleTapeButton(_btnTapeStop);
        StyleTapeButton(_btnTapeStepFwd);
        StyleTapeButton(_btnTapeRecord, recording ? Color.FromArgb(170, 32, 32) : null, recording ? Color.White : Color.FromArgb(235, 75, 75));

        _lblTapeCounter.Text = $"{_machine.Tape.Counter:0000}";
        _lblTapeCounter.ForeColor = (loaded || recording) ? Color.FromArgb(110, 240, 120) : Color.FromArgb(75, 110, 80);

        if (recording)
        {
            string state = _machine.Tape.IsPaused
                ? LOCALIZATION_HELPER.GetString("emu.tape.status.rec_pause", _machine.Tape.RecordedSeconds)
                : LOCALIZATION_HELPER.GetString("emu.tape.status.rec", _machine.Tape.RecordedSeconds);
            _lblTapeStatus.Text = $"{_machine.Tape.TapeName} — {state}";
            _tapeProgressBar.Invalidate();
            _cassetteVisual.Invalidate();
            StatusTitleChanged?.Invoke(LOCALIZATION_HELPER.GetString("emu.title_tape", _machine.Tape.TapeName, state));
        }
        else if (!loaded)
        {
            _lblTapeStatus.Text = LOCALIZATION_HELPER.GetString("emu.tape.status.empty_deck");
            _tapeProgressBar.Invalidate();
            _cassetteVisual.Invalidate();
            StatusTitleChanged?.Invoke(LOCALIZATION_HELPER.GetString("emu.title_default"));
        }
        else
        {
            string state = !hasData
                ? LOCALIZATION_HELPER.GetString("emu.tape.status.blank_ready")
                : (playing
                    ? LOCALIZATION_HELPER.GetString("emu.tape.status.play", pct)
                    : (paused
                        ? LOCALIZATION_HELPER.GetString("emu.tape.status.pause", pct)
                        : (pct >= 100
                            ? LOCALIZATION_HELPER.GetString("emu.tape.status.end")
                            : LOCALIZATION_HELPER.GetString("emu.tape.status.stop", pct))));
            _lblTapeStatus.Text = $"{_machine.Tape.TapeName} — {state}";
            _tapeProgressBar.Invalidate();
            _cassetteVisual.Invalidate();
            StatusTitleChanged?.Invoke(LOCALIZATION_HELPER.GetString("emu.title_tape", _machine.Tape.TapeName, state));
        }
    }

    private void UpdateRomMenuChecks()
    {
        var map = _machine.MemoryMap;
        _miRom13.Checked = map.IsRomC000Loaded && map.RomC000Name.Equals("ORAO13.ROM", StringComparison.OrdinalIgnoreCase);
        _miRom103.Checked = map.RomC000Name.Equals("BAS13.ROM", StringComparison.OrdinalIgnoreCase) && map.RomE000Name.Equals("CRT13.ROM", StringComparison.OrdinalIgnoreCase);
        _miRom102.Checked = map.RomC000Name.Equals("BAS12.ROM", StringComparison.OrdinalIgnoreCase) && map.RomE000Name.Equals("CRT12.ROM", StringComparison.OrdinalIgnoreCase);
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_paused)
            return;

        double elapsedSec = Math.Clamp(_frameClock.Elapsed.TotalSeconds, 0.005, 0.05);
        _frameClock.Restart();

        _machine.UpdateKeyboardState(IsEmulatedKeyDown);

        bool turboTape = _tapeTurbo && (_machine.Tape.IsActivelyReading(_machine.Cpu.Cycles) || _machine.Tape.IsActivelyWriting(_machine.Cpu.Cycles));
        bool maxSpeed = _cpuSpeedFactor <= 0.0;
        int cycles = (_machine.IsAutoTyping || turboTape || maxSpeed)
            ? 500_000
            : Math.Max(1_000, (int)Math.Round(elapsedSec * 1_000_000.0 * _cpuSpeedFactor));

        double audioScale = maxSpeed
            ? Math.Max(1.0, cycles / (elapsedSec * 1_000_000.0))
            : Math.Max(1.0, _cpuSpeedFactor);

        bool wasTapeMoving = _machine.Tape.IsPlaying || _machine.Tape.IsRecording;
        _machine.StepCycles(cycles, audioScale);
        DecrementKeyLatches();
        _machine.Tape.AdvanceFreeRun(elapsedSec, _machine.Cpu.Cycles);

        bool isTapeMoving = _machine.Tape.IsPlaying || (_machine.Tape.IsRecording && !_machine.Tape.IsPaused);
        if (_machine.Tape.IsPlaying || (_machine.Tape.IsRecording && _machine.Tape.RecordedSeconds > 0))
        {
            _cassetteReelAngle = (_cassetteReelAngle + 14f) % 360f;
            _cassetteVisual.Invalidate();
        }

        if (isTapeMoving || wasTapeMoving)
            UpdateTapeMenuState();

        OraoVideoRenderer.Render(
            _machine.Memory.AsSpan(OraoMachine.VideoRamStart, OraoMachine.VideoRamLength),
            _screenBitmap,
            _screenColor,
            Color.Black);

        _screenControl.Invalidate();
    }

    private bool IsEmulatedKeyDown(Keys key)
        => _pressedKeys.Contains(key) || _keyLatchTicks.ContainsKey(key);

    private void DecrementKeyLatches()
    {
        if (_keyLatchTicks.Count == 0)
            return;

        List<Keys>? expired = null;
        foreach (var kv in _keyLatchTicks)
        {
            if (kv.Value <= 1)
                (expired ??= []).Add(kv.Key);
            else
                _keyLatchTicks[kv.Key] = kv.Value - 1;
        }

        if (expired != null)
        {
            foreach (Keys k in expired)
                _keyLatchTicks.Remove(k);
        }
    }

    private void OnScreenKeyDown(object? sender, KeyEventArgs e)
    {
        Keys key = NormalizeKey(e.KeyCode);
        if (_pressedKeys.Add(key))
        {
            if (key is not (Keys.LShiftKey or Keys.LControlKey))
                _keyLatchTicks[key] = KeyLatchDurationTicks;
            _machine.NotifyKeyActivity(resetRepeatCooldown: true);
            _machine.UpdateKeyboardState(IsEmulatedKeyDown);
        }
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void OnScreenKeyUp(object? sender, KeyEventArgs e)
    {
        Keys key = NormalizeKey(e.KeyCode);
        _pressedKeys.Remove(key);
        if (_pressedKeys.All(k => k is Keys.LShiftKey or Keys.LControlKey))
            _machine.NotifyKeyActivity(resetRepeatCooldown: true);
        e.Handled = true;
    }

    private static Keys NormalizeKey(Keys key) => key switch
    {
        Keys.ShiftKey => Keys.LShiftKey,
        Keys.ControlKey => Keys.LControlKey,
        _ => key
    };

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            LOCALIZATION_HELPER.LanguageChanged -= OnLanguageChanged;
            _machine.Printer.StateChanged -= UpdatePrinterBarUi;
            _printScreenTimer.Stop();
            _printScreenTimer.Dispose();
            _tickTimer.Stop();
            _tickTimer.Dispose();
            _machine.Tape.Stop();
            _tapeToolTip.Dispose();
            _machine.Dispose();
            _screenBitmap.Dispose();
        }
        base.Dispose(disposing);
    }

    private sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}