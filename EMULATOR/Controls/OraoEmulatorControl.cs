using ORAO_BASKET.EMULATOR.Emulation;
using ORAO_BASKET.EMULATOR.IO;
using System.Diagnostics;

namespace ORAO_BASKET.EMULATOR.Controls;

public sealed class OraoEmulatorControl : UserControl
{
    private readonly OraoMachine _machine = new();
    private readonly Bitmap _screenBitmap = new(OraoVideoRenderer.Width, OraoVideoRenderer.Height);
    private readonly HashSet<Keys> _pressedKeys = [];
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
    private readonly ToolStripMenuItem _miShowTapeDeck;
    private readonly ToolStripMenuItem _miShowDiskDeck;
    private readonly ToolStripMenuItem _miShowPrinterDeck;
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
        var miComponentsRoot = new ToolStripMenuItem("Komponente (UI kontrole)");
        _miShowTapeDeck = new ToolStripMenuItem("Kasetofon (TAP / WAV)", null, (_, _) => ToggleComponentPanel(_miShowTapeDeck, _tapeDeckPanel)) { Checked = true };
        _miShowDiskDeck = new ToolStripMenuItem("Disketna jedinica (Flopi)", null, (_, _) => ToggleComponentPanel(_miShowDiskDeck, _diskDeckPanel)) { Checked = false };
        _miShowPrinterDeck = new ToolStripMenuItem("Štampač", null, (_, _) => ToggleComponentPanel(_miShowPrinterDeck, _printerDeckPanel)) { Checked = false };
        miComponentsRoot.DropDownItems.AddRange([_miShowTapeDeck, _miShowDiskDeck, _miShowPrinterDeck]);

        // Sekcija 2: Monitor (Ekran i boja)
        var miMonitorRoot = new ToolStripMenuItem("Monitor (Ekran)");
        var miZoomRoot = new ToolStripMenuItem("Veličina (Zoom)");
        _miZoomFit = new ToolStripMenuItem("Auto (Prilagodi tabu)", null, (_, _) => SetScreenScale(0));
        _miZoom1x = new ToolStripMenuItem("1x (256×256)", null, (_, _) => SetScreenScale(1));
        _miZoom2x = new ToolStripMenuItem("2x (512×512)", null, (_, _) => SetScreenScale(2));
        _miZoom3x = new ToolStripMenuItem("3x (768×768)", null, (_, _) => SetScreenScale(3));
        miZoomRoot.DropDownItems.AddRange([_miZoomFit, _miZoom1x, _miZoom2x, _miZoom3x]);

        var miColorRoot = new ToolStripMenuItem("Boja ekrana");
        _miColorWhite = new ToolStripMenuItem("Bela (klasična)", null, (_, _) => SetScreenColor(Color.White));
        _miColorGreen = new ToolStripMenuItem("Zelena (fosfor)", null, (_, _) => SetScreenColor(Color.FromArgb(51, 255, 51)));
        _miColorAmber = new ToolStripMenuItem("Ćilibarska (Amber)", null, (_, _) => SetScreenColor(Color.FromArgb(255, 176, 0)));
        _miColorCyan = new ToolStripMenuItem("Svetloplava (Cijan)", null, (_, _) => SetScreenColor(Color.FromArgb(0, 235, 255)));
        _miColorCustom = new ToolStripMenuItem("Izaberi boju...", null, (_, _) => ChooseCustomScreenColor());
        miColorRoot.DropDownItems.AddRange([
            _miColorWhite, _miColorGreen, _miColorAmber, _miColorCyan,
            new ToolStripSeparator(), _miColorCustom
        ]);
        miMonitorRoot.DropDownItems.AddRange([miZoomRoot, miColorRoot]);

        // Sekcija 3: Računar ORAO (CPU, ROM, Zvuk, Reset)
        var miComputerRoot = new ToolStripMenuItem("Računar (ORAO)");
        var miRomRoot = new ToolStripMenuItem("Vrsta ROM-a");
        _miRom13 = new ToolStripMenuItem("ORAO 13 (16 KB — ORAO13.ROM)", null, (_, _) => LoadPresetRom16K("ORAO13.ROM"));
        _miRom103 = new ToolStripMenuItem("ORAO 103 (BAS13 + CRT13)", null, (_, _) => LoadPresetRomPair("BAS13.ROM", "CRT13.ROM"));
        _miRom102 = new ToolStripMenuItem("ORAO 102 (BAS12 + CRT12)", null, (_, _) => LoadPresetRomPair("BAS12.ROM", "CRT12.ROM"));
        var miRomCustom = new ToolStripMenuItem("Učitaj ROM/CRT iz fajla...", null, (_, _) => LoadRomOrCrtDialog());
        miRomRoot.DropDownItems.AddRange([_miRom13, _miRom103, _miRom102, new ToolStripSeparator(), miRomCustom]);

        var miSpeedRoot = new ToolStripMenuItem("Brzina CPU");
        _miSpeed100 = new ToolStripMenuItem("100% (1 MHz — normalno)", null, (_, _) => SetCpuSpeed(1.0));
        _miSpeed200 = new ToolStripMenuItem("200% (2 MHz)", null, (_, _) => SetCpuSpeed(2.0));
        _miSpeed500 = new ToolStripMenuItem("500% (5 MHz)", null, (_, _) => SetCpuSpeed(5.0));
        _miSpeed1000 = new ToolStripMenuItem("1000% (10 MHz)", null, (_, _) => SetCpuSpeed(10.0));
        _miSpeedMax = new ToolStripMenuItem("Maksimalno (bez ograničenja)", null, (_, _) => SetCpuSpeed(0.0));
        miSpeedRoot.DropDownItems.AddRange([_miSpeed100, _miSpeed200, _miSpeed500, _miSpeed1000, _miSpeedMax]);

        _miSoundEnabled = new ToolStripMenuItem("Zvuk (Beeper)", null, (_, _) =>
        {
            _machine.Audio.Enabled = !_machine.Audio.Enabled;
            _miSoundEnabled.Checked = _machine.Audio.Enabled;
        })
        { Checked = true };

        var miWarmReset = new ToolStripMenuItem("Warm Reset", null, (_, _) => { _machine.WarmReset(); UpdateTapeMenuState(); });
        var miColdReset = new ToolStripMenuItem("Cold Reset", null, (_, _) => { _machine.ColdReset(); UpdateTapeMenuState(); });
        miComputerRoot.DropDownItems.AddRange([
            miRomRoot, miSpeedRoot, _miSoundEnabled,
            new ToolStripSeparator(), miWarmReset, miColdReset
        ]);

        // Sekcija 4: Kasetofon (TAP / WAV)
        var miTapeRoot = new ToolStripMenuItem("Kasetofon (TAP / WAV)");
        var miTapeInsert = new ToolStripMenuItem("Ubaci kasetu (TAP / WAV)...", null, (_, _) => InsertTapeDialog());
        _miTapeEject = new ToolStripMenuItem("Izbaci kasetu", null, (_, _) => { _machine.Tape.Eject(); UpdateTapeMenuState(); });
        var miLoadTap = new ToolStripMenuItem("Brzo učitaj TAP u RAM...", null, (_, _) => LoadTapDialog());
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

        miTapeRoot.DropDownItems.AddRange([
            miTapeInsert, _miTapeEject, miLoadTap, new ToolStripSeparator(),
            _miTapePlay, _miTapeRecord, _miTapeStop,
            new ToolStripSeparator(),
            _miTapeRewind, _miTapeStepBack, _miTapeStepFwd, _miTapeResetCounter,
            new ToolStripSeparator(), _miTapeTurbo
        ]);

        // Sekcija 5: Memorija (DMP)
        var miMemoryRoot = new ToolStripMenuItem("Memorija (DMP)");
        var miDumpLoad = new ToolStripMenuItem("Učitaj dump memorije (DMP / BIN / TXT)...", null, (_, _) => LoadMemoryDumpDialog());
        var miDumpSaveSnapshot = new ToolStripMenuItem("Sačuvaj stanje emulatora (.dmp — 32 KB + CPU)...", null, (_, _) => SaveMemorySnapshot32KDialog());
        var miDumpSaveRaw64K = new ToolStripMenuItem("Sačuvaj pun dump memorije (.dmp / .bin — 64 KB)...", null, (_, _) => SaveMemoryRaw64KDialog());
        var miDumpSaveText64K = new ToolStripMenuItem("Sačuvaj tekstualni dump memorije (.txt — 64 KB)...", null, (_, _) => SaveMemoryText64KDialog());
        miMemoryRoot.DropDownItems.AddRange([
            miDumpLoad, new ToolStripSeparator(),
            miDumpSaveSnapshot, miDumpSaveRaw64K, miDumpSaveText64K
        ]);

        var miCloseMenu = new ToolStripMenuItem("✕ Zatvori meni", null, (_, _) =>
        {
            CloseSettingsMenu();
            FocusScreen();
        });

        _settingsMenu.Items.AddRange([
            miComponentsRoot,
            new ToolStripSeparator(),
            miMonitorRoot,
            miComputerRoot,
            miTapeRoot,
            miMemoryRoot,
            new ToolStripSeparator(),
            miCloseMenu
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
            Size = new Size(44, 24),
            Margin = new Padding(6, 3, 6, 0),
            BackColor = Color.FromArgb(18, 22, 18),
            ForeColor = Color.FromArgb(110, 240, 120),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "000",
            Cursor = Cursors.Hand
        };
        _lblTapeCounter.Click += (_, _) => { _machine.Tape.ResetCounter(); UpdateTapeMenuState(); FocusScreen(); };
        _tapeToolTip.SetToolTip(_lblTapeCounter, "Brojač trake (klikni za reset na 000)");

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

        _diskDeckPanel = CreatePlaceholderPeripheralPanel("Disketna jedinica:", "U pripremi");
        _diskDeckPanel.Visible = false;
        _topPanel.Controls.Add(_diskDeckPanel);

        _printerDeckPanel = CreatePlaceholderPeripheralPanel("Štampač:", "U pripremi");
        _printerDeckPanel.Visible = false;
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

        _screenHost.Controls.Add(_screenControl);
        Controls.Add(_screenHost);
        Controls.Add(_topPanel);

        SetScreenScale(0);
        SetScreenColor(Color.White);
        SetCpuSpeed(1.0);
        LoadInitialEpromFiles();
        UpdateTapeMenuState();

        _tickTimer = new System.Windows.Forms.Timer { Interval = 20 };
        _tickTimer.Tick += OnTimerTick;
        _tickTimer.Start();
    }

    public void FocusScreen() => _screenControl.Focus();

    public void ClearPressedKeys() => _pressedKeys.Clear();

    public void SetPaused(bool paused)
    {
        _paused = paused;
        if (paused)
        {
            _tickTimer.Stop();
            _pressedKeys.Clear();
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

    private static FlowLayoutPanel CreatePlaceholderPeripheralPanel(string title, string statusText)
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

        panel.Controls.Add(new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(215, 215, 225),
            BackColor = Color.Transparent,
            Margin = new Padding(0, 2, 6, 0),
            Text = title
        });

        panel.Controls.Add(new Label
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(140, 180, 145),
            BackColor = Color.Transparent,
            Margin = new Padding(0, 2, 0, 0),
            Text = statusText
        });

        return panel;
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
            Title = "Izaberi jedan ili oba 8KB ROM/CRT fajla (BAS + CRT) ili 16KB ROM",
            InitialDirectory = initialDir,
            Multiselect = true,
            Filter = "Orao ROM/CRT fajlovi (*.rom;*.bin)|*.rom;*.bin|Svi fajlovi (*.*)|*.*"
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
            Title = "Izaberi ORAO TAP datoteku",
            InitialDirectory = AppContext.BaseDirectory,
            Filter = "ORAO TAP fajlovi (*.tap)|*.tap|Svi fajlovi (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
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
                        MessageBox.Show(this, $"Objektni kod je učitan u RAM:{Environment.NewLine}{summary}", "TAP učitan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Greška pri učitavanju TAP fajla", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void ToggleInsertEjectTape()
    {
        if (_machine.Tape.IsLoaded)
        {
            _machine.Tape.Eject();
            _pressedKeys.Clear();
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
            Title = "Izaberi ORAO kasetu (TAP ili WAV)",
            InitialDirectory = AppContext.BaseDirectory,
            Filter = "ORAO kasete (*.tap;*.wav)|*.tap;*.wav|ORAO TAP fajlovi (*.tap)|*.tap|ORAO WAV fajlovi (*.wav)|*.wav|Svi fajlovi (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            FocusScreen();
            return;
        }

        try
        { _machine.Tape.LoadTapFile(dialog.FileName); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Greška pri ubacivanju kasete", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        _pressedKeys.Clear();
        _frameClock.Restart();
        UpdateTapeMenuState();
        FocusScreen();
    }

    private void LoadMemoryDumpDialog()
    {
        CloseSettingsMenu();
        using var dialog = new OpenFileDialog
        {
            Title = "Učitaj dump memorije (DMP / BIN / TXT)",
            InitialDirectory = AppContext.BaseDirectory,
            Filter = "ORAO dump memorije (*.dmp;*.bin;*.txt)|*.dmp;*.bin;*.txt|ORAO DMP fajlovi (*.dmp)|*.dmp|Binarni fajlovi (*.bin)|*.bin|Tekstualni dump (*.txt)|*.txt|Svi fajlovi (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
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
                    $"Učitano je {result.BytesLoaded} bajtova u memoriju ($0000–$7FFF). Stanje CPU registara nije bilo u fajlu.",
                    "Dump memorije učitan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Greška pri učitavanju DMP fajla", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void SaveMemorySnapshot32KDialog()
    {
        CloseSettingsMenu();
        using var dialog = new SaveFileDialog
        {
            Title = "Sačuvaj stanje emulatora (32 KB RAM + CPU)",
            InitialDirectory = AppContext.BaseDirectory,
            DefaultExt = "dmp",
            FileName = "orao_stanje.dmp",
            Filter = "ORAO DMP fajlovi (*.dmp)|*.dmp|Svi fajlovi (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            FocusScreen();
            return;
        }

        try
        {
            byte[] data = OraoMemoryDump.CreateSnapshot32KBytes(_machine);
            File.WriteAllBytes(dialog.FileName, data);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Greška pri čuvanju DMP fajla", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void SaveMemoryRaw64KDialog()
    {
        CloseSettingsMenu();
        using var dialog = new SaveFileDialog
        {
            Title = "Sačuvaj pun dump memorije (64 KB)",
            InitialDirectory = AppContext.BaseDirectory,
            DefaultExt = "dmp",
            FileName = "orao_64k.dmp",
            Filter = "ORAO DMP / BIN fajlovi (*.dmp;*.bin)|*.dmp;*.bin|Svi fajlovi (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            FocusScreen();
            return;
        }

        try
        {
            byte[] data = OraoMemoryDump.CreateRaw64KBytes(_machine);
            File.WriteAllBytes(dialog.FileName, data);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Greška pri čuvanju 64 KB dumpa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
        _frameClock.Restart();
        FocusScreen();
    }

    private void SaveMemoryText64KDialog()
    {
        CloseSettingsMenu();
        using var dialog = new SaveFileDialog
        {
            Title = "Sačuvaj tekstualni dump memorije (64 KB)",
            InitialDirectory = AppContext.BaseDirectory,
            DefaultExt = "txt",
            FileName = "orao_memorija.txt",
            Filter = "Tekstualni dump (*.txt)|*.txt|Svi fajlovi (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            _pressedKeys.Clear();
            FocusScreen();
            return;
        }

        try
        {
            string text = OraoMemoryDump.CreateHexText64K(_machine);
            File.WriteAllText(dialog.FileName, text);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Greška pri čuvanju TXT dumpa", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        _pressedKeys.Clear();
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

        // Top label strip
        Color labelColor = recording
            ? Color.FromArgb(165, 45, 45)
            : (loaded ? Color.FromArgb(45, 110, 170) : Color.FromArgb(55, 55, 60));
        using (var labelBrush = new SolidBrush(labelColor))
        {
            g.FillRectangle(labelBrush, 3, 3, w - 6, 6);
        }

        // Tape window
        using (var winBrush = new SolidBrush(Color.FromArgb(14, 14, 16)))
        {
            g.FillRectangle(winBrush, 5, 11, w - 10, 12);
        }

        // Two cassette reels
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

        _btnTapeEject.Text = loaded ? "⏏ Izbaci" : "⏏ Ubaci";
        _tapeToolTip.SetToolTip(_btnTapeEject, loaded ? "Izbaci kasetu i resetuj kasetofon" : "Ubaci kasetu (TAP / WAV)...");

        StyleTapeButton(_btnTapeEject);
        StyleTapeButton(_btnTapeRewind);
        StyleTapeButton(_btnTapeStepBack);
        StyleTapeButton(_btnTapePlay, playing ? Color.FromArgb(0, 125, 65) : null);
        StyleTapeButton(_btnTapePause, paused ? Color.FromArgb(170, 115, 20) : null);
        StyleTapeButton(_btnTapeStop);
        StyleTapeButton(_btnTapeStepFwd);
        StyleTapeButton(_btnTapeRecord, recording ? Color.FromArgb(170, 32, 32) : null, recording ? Color.White : Color.FromArgb(235, 75, 75));

        _lblTapeCounter.Text = $"{_machine.Tape.Counter:000}";
        _lblTapeCounter.ForeColor = (loaded || recording) ? Color.FromArgb(110, 240, 120) : Color.FromArgb(75, 110, 80);

        if (recording)
        {
            string state = _machine.Tape.IsPaused
                ? $"REC PAUZA {_machine.Tape.RecordedSeconds:F1}s"
                : $"REC {_machine.Tape.RecordedSeconds:F1}s";
            _lblTapeStatus.Text = $"{_machine.Tape.TapeName} — {state}";
            _tapeProgressBar.Invalidate();
            _cassetteVisual.Invalidate();
            StatusTitleChanged?.Invoke($"ORAO Emulator — Kasetofon: {_machine.Tape.TapeName} [{state}]");
        }
        else if (!loaded)
        {
            _lblTapeStatus.Text = "Nema kasete (klikni ⏏ Ubaci)";
            _tapeProgressBar.Invalidate();
            _cassetteVisual.Invalidate();
            StatusTitleChanged?.Invoke("ORAO Emulator — C# WinForms (.NET 10)");
        }
        else
        {
            string state = !hasData
                ? "PRAZNA (spremna za REC)"
                : (playing ? $"PLAY {pct}%" : (paused ? $"PAUZA {pct}%" : (pct >= 100 ? "KRAJ 100%" : $"STOP {pct}%")));
            _lblTapeStatus.Text = $"{_machine.Tape.TapeName} — {state}";
            _tapeProgressBar.Invalidate();
            _cassetteVisual.Invalidate();
            StatusTitleChanged?.Invoke($"ORAO Emulator — Kasetofon: {_machine.Tape.TapeName} [{state}]");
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

        _machine.UpdateKeyboardState(_pressedKeys.Contains);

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

    private void OnScreenKeyDown(object? sender, KeyEventArgs e)
    {
        Keys key = NormalizeKey(e.KeyCode);
        if (_pressedKeys.Add(key))
            _machine.NotifyKeyActivity(resetRepeatCooldown: true);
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