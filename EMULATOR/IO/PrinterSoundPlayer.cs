/******************************************************************************
 * Class name    : PrinterSoundPlayer                                         *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Proceduralni sintetizator zvuka 9-igličnog matričnog štampača              *
 * (PEL P-40 / P-80) bez spoljnih WAV resursa.                                *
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

using System.Media;

namespace ORAO_BASKET.EMULATOR.IO
{
    /// <summary>
    /// Proceduralni sintetizator zvuka 9-igličnog matričnog štampača (PEL P-40 / P-80)
    /// bez spoljnih WAV fajlova. Reprodukuje se direktno preko PC audio izlaza putem
    /// System.Media.SoundPlayer, potpuno nezavisno od ORAO zvučnika (beeper).
    ///
    /// Akustični profil modelovan prema starim 9-igličnim udarnim štampačima:
    /// - Udarci štampe: oštri metalni udarci iglica (~3.8-5.8 kHz) + zvuk valjka (~1.9 kHz)
    /// - Pomak reda (CR): kratko mehaničko zaustavljanje + tih zvuk papira/motora
    /// - Premotavanje papira (FF): neprekidan šum trenja traktorskog papira
    /// - Inicijalizacija pri uključivanju: zatezanje papira + spor prolaz glave + klik na početak
    /// </summary>
    public sealed class PrinterSoundPlayer : IDisposable
    {
        private const int SampleRate = 22050;

        private readonly object _sync = new object();
        private readonly SoundPlayer? _printTickPlayer;
        private readonly SoundPlayer? _carriageReturnPlayer;
        private readonly SoundPlayer? _formFeedPlayer;

        private long _lastTickUtcMs;
        private bool _disposed;

        /// <summary>
        /// Minimalni razmak između poziva zvuka iglica (ms).
        /// Odgovara brzom zujanju 9-iglične glave štampača pri ispisu iz BASIC-a.
        /// </summary>
        public int MinTickIntervalMs { get; set; } = 32;

        /// <summary>
        /// Uključuje ili isključuje zvučne efekte virtuelnog štampača na PC zvučnicima.
        /// </summary>
        public bool Enabled { get; set; } = true;

        public PrinterSoundPlayer(
            float printVolume = 0.34f,
            float carriageVolume = 0.34f,
            float scrollVolume = 0.28f)
        {
            try
            {
                _printTickPlayer = CreateMemoryPlayer(GenerateNeedleBurstWav(printVolume));
                _carriageReturnPlayer = CreateMemoryPlayer(GenerateLineStepWav(carriageVolume));
                _formFeedPlayer = CreateMemoryPlayer(GeneratePaperScrollWav(scrollVolume));
            }
            catch
            {
                Enabled = false;
            }
        }

        public void PlayCharTick()
        {
            if (!Enabled || _disposed || _printTickPlayer == null)
                return;

            long now = Environment.TickCount64;
            lock (_sync)
            {
                if (now - _lastTickUtcMs < MinTickIntervalMs)
                    return;
                _lastTickUtcMs = now;
            }

            SafePlay(_printTickPlayer);
        }

        public void PlayCarriageReturn()
        {
            if (!Enabled || _disposed || _carriageReturnPlayer == null)
                return;

            lock (_sync)
            {
                _lastTickUtcMs = Environment.TickCount64 + 85;
            }

            SafePlay(_carriageReturnPlayer);
        }

        /// <summary>
        /// Pokreće glatku, neprekidnu petlju zvuka pomeranja papira za Form Feed / uključivanje.
        /// Zaustavi preko StopPaperScroll() kada se animacija završi radi tačne sinhronizacije.
        /// </summary>
        public void StartPaperScroll()
        {
            if (!Enabled || _disposed || _formFeedPlayer == null)
                return;

            lock (_sync)
            {
                _lastTickUtcMs = Environment.TickCount64 + 3000;
            }

            try
            {
                _formFeedPlayer.PlayLooping();
            }
            catch
            {
                // Ignoriši greške reprodukcije na sistemima bez audio uređaja
            }
        }

        /// <summary>
        /// Čisto zaustavlja neprekidnu petlju zvuka pomeranja papira na kraju skrolovanja.
        /// </summary>
        public void StopPaperScroll()
        {
            if (_disposed || _formFeedPlayer == null)
                return;

            try
            {
                _formFeedPlayer.Stop();
            }
            catch
            {
                // Ignoriši greške pri zaustavljanju reprodukcije
            }

            lock (_sync)
            {
                _lastTickUtcMs = Environment.TickCount64;
            }
        }

        public void PlayScrollStep()
        {
            StartPaperScroll();
        }

        public void PlayFormFeed()
        {
            if (!Enabled || _disposed || _formFeedPlayer == null)
                return;

            lock (_sync)
            {
                _lastTickUtcMs = Environment.TickCount64 + 850;
            }

            SafePlay(_formFeedPlayer);
        }

        public void PlayInitCharTicks()
        {
            if (!Enabled || _disposed)
                return;

            Task.Run(async () =>
            {
                for (int i = 0; i < 5; i++) // inicijalizacija glave: samo 5 karaktera bez pomeranja
                {
                    if (!Enabled || _disposed)
                        break;

                    PlayCharTick();
                    await Task.Delay(35);
                }
            });
        }

        public void PlayPowerOnInit(bool feedNewPage)
        {
            if (!feedNewPage)
                PlayInitCharTicks();
        }

        private static SoundPlayer CreateMemoryPlayer(byte[] wavBytes)
        {
            var ms = new MemoryStream(wavBytes, writable: false);
            var player = new SoundPlayer(ms);
            player.Load();
            return player;
        }

        private static void SafePlay(SoundPlayer player)
        {
            try
            {
                player.Play();
            }
            catch
            {
                // Ignoriši greške reprodukcije na sistemima bez audio uređaja
            }
        }

        /// <summary>
        /// Dvopolni rezonantni biquad bandpass filter za oštre metalne/papirne prelaze.
        /// </summary>
        private static void ApplyBandPass(double[] buf, double centerHz, double q)
        {
            double omega = 2.0 * Math.PI * centerHz / SampleRate;
            double alpha = Math.Sin(omega) / (2.0 * q);
            double cosW = Math.Cos(omega);

            double b0 = alpha;
            double b1 = 0.0;
            double b2 = -alpha;
            double a0 = 1.0 + alpha;
            double a1 = -2.0 * cosW;
            double a2 = 1.0 - alpha;

            b0 /= a0;
            b1 /= a0;
            b2 /= a0;
            a1 /= a0;
            a2 /= a0;

            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (int i = 0; i < buf.Length; i++)
            {
                double x0 = buf[i];
                double y0 = b0 * x0 + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1;
                x1 = x0;
                y2 = y1;
                y1 = y0;
                buf[i] = y0;
            }
        }

        /// <summary>
        /// Jednostavan jednopolni high-pass filter za uklanjanje dubokih mutnih tonova.
        /// </summary>
        private static void ApplyHighPass(double[] buf, double cutoffHz)
        {
            double rc = 1.0 / (2.0 * Math.PI * cutoffHz);
            double dt = 1.0 / SampleRate;
            double alpha = rc / (rc + dt);

            double prevX = 0.0;
            double prevY = 0.0;
            for (int i = 0; i < buf.Length; i++)
            {
                double y = alpha * (prevY + buf[i] - prevX);
                prevX = buf[i];
                prevY = y;
                buf[i] = y;
            }
        }

        /// <summary>
        /// Oštar, visokofrekventni prasak udaraca 9-iglične glave (~52 ms):
        /// brzi impulsi iglica kroz visokofrekventni šum uz oštar udarac o valjak.
        /// </summary>
        private static byte[] GenerateNeedleBurstWav(float volume)
        {
            int samples = (int)(SampleRate * 0.052);
            var crispPins = new double[samples];
            var platenSnap = new double[samples];
            var buzzHarm = new double[samples];
            var rng = new Random(1986);

            const double pinRateHz = 1150.0;
            double phase = 0.0;

            for (int i = 0; i < samples; i++)
            {
                double t = (double)i / SampleRate;
                phase += pinRateHz / SampleRate;
                double frac = phase - Math.Floor(phase);

                double strike = frac < 0.32 ? Math.Exp(-frac * 10.5) : 0.0;
                double pinDensity = 0.80 + 0.20 * Math.Sin(2.0 * Math.PI * 190.0 * t);

                double rawNoise = rng.NextDouble() * 2.0 - 1.0;
                double spike = (frac < 0.08 ? (rng.NextDouble() > 0.20 ? 1.0 : -1.0) : 0.0);

                double env = Math.Min(1.0, t / 0.0005) * Math.Min(1.0, (0.052 - t) / 0.003);
                crispPins[i] = (rawNoise * 0.80 + spike * 0.70) * strike * pinDensity * env;
                platenSnap[i] = (rng.NextDouble() * 2.0 - 1.0) * strike * env;
                buzzHarm[i] = (
                    Math.Sin(2.0 * Math.PI * pinRateHz * t) * 0.26 +
                    Math.Sin(2.0 * Math.PI * pinRateHz * 2.0 * t) * 0.18 +
                    Math.Sin(2.0 * Math.PI * pinRateHz * 3.0 * t) * 0.10
                ) * strike * env;
            }

            ApplyBandPass(crispPins, 6400.0, 1.15);
            ApplyBandPass(platenSnap, 2850.0, 1.80);
            ApplyHighPass(buzzHarm, 1200.0);

            var pcm = new short[samples];
            for (int i = 0; i < samples; i++)
            {
                double mixed = crispPins[i] * 1.20 + platenSnap[i] * 0.65 + buzzHarm[i] * 0.75;
                mixed = Math.Tanh(mixed * 2.1);
                pcm[i] = ClampToInt16(mixed * volume);
            }

            return BuildWavBytes(pcm);
        }

        /// <summary>
        /// Tih pomak reda / korak kolica (~95 ms): kratko povlačenje papira + blagi klik zaustavljanja.
        /// </summary>
        private static byte[] GenerateLineStepWav(float volume)
        {
            int samples = (int)(SampleRate * 0.095);
            var paperStep = new double[samples];
            var stopClick = new double[samples];
            var rng = new Random(1985);

            for (int i = 0; i < samples; i++)
            {
                double t = (double)i / SampleRate;
                if (t < 0.072)
                {
                    double u = t / 0.072;
                    double teeth = 0.40 + 0.60 * Math.Pow(Math.Max(0.0, Math.Sin(2.0 * Math.PI * 52.0 * t)), 3.0);
                    double env = Math.Sin(Math.PI * u);
                    paperStep[i] = (rng.NextDouble() * 2.0 - 1.0) * teeth * env;
                }
                else
                {
                    double dt = t - 0.072;
                    double env = Math.Exp(-dt * 340.0);
                    stopClick[i] = (rng.NextDouble() * 2.0 - 1.0) * env;
                }
            }

            ApplyBandPass(paperStep, 1750.0, 1.1);
            ApplyBandPass(stopClick, 920.0, 1.4);

            var pcm = new short[samples];
            for (int i = 0; i < samples; i++)
            {
                double mixed = paperStep[i] * 0.65 + stopClick[i] * 0.50;
                pcm[i] = ClampToInt16(mixed * volume);
            }

            return BuildWavBytes(pcm);
        }

        /// <summary>
        /// Glatka, neprekidna petlja zvuka pomeranja papira (~0.85 s) bez oštrih klikova.
        /// Kombinacija trenja papira i višeg opsega (~2.35 kHz / ~3.6 kHz) za realističan zvuk na stolu.
        /// </summary>
        private static byte[] GeneratePaperScrollWav(float volume)
        {
            const double duration = 0.85;
            int samples = (int)(SampleRate * duration);
            var body = new double[samples];
            var air = new double[samples];
            var rng = new Random(7);

            double b0 = 0.0, b1 = 0.0;
            double motorPhase = 0.0;
            double quietScale = volume * 0.10;

            for (int i = 0; i < samples; i++)
            {
                double t = (double)i / SampleRate;
                double w = rng.NextDouble() * 2.0 - 1.0;

                // Blaža mešavina ružičastog i suvog belog šuma za zvuk papira izbliza
                b0 = 0.990 * b0 + w * 0.05;
                b1 = 0.940 * b1 + w * 0.12;
                double dryPaper = (b0 + b1) * 0.55 + w * 0.45;

                // Glatko talasanje valjka (bez grubog krčanja)
                double flow = 0.80 + 0.20 * Math.Sin(2.0 * Math.PI * 10.0 * t);

                // Suptilno zujanje motora izbliza (~340 Hz, manje šuplje od 225 Hz)
                motorPhase += 340.0 / SampleRate;
                if (motorPhase >= 1.0)
                    motorPhase -= 1.0;
                double whir = (Math.Sin(2.0 * Math.PI * motorPhase) * 0.75 +
                               Math.Sin(4.0 * Math.PI * motorPhase) * 0.25) * 0.045;

                body[i] = dryPaper * flow + whir;
                air[i] = w * flow;
            }

            // Odseci šuplje donje srednje tonove i približi prisutnost slušaocu
            ApplyBandPass(body, 2250.0, 0.60);
            ApplyHighPass(body, 900.0);

            // Fina oštrina suvog papira (~3.7 kHz) za utisak zvuka na stolu
            ApplyBandPass(air, 3700.0, 0.95);

            var raw = new double[samples];
            for (int i = 0; i < samples; i++)
            {
                raw[i] = body[i] * 0.88 + air[i] * 0.34;
            }

            // Kratko preklapanje na spoju petlje da bi PlayLooping() tekao bez prekida
            int fadeLen = (int)(SampleRate * 0.045);
            for (int i = 0; i < fadeLen; i++)
            {
                double u = (double)i / fadeLen;
                double inGain = Math.Sin(u * Math.PI * 0.5);
                double outGain = Math.Cos(u * Math.PI * 0.5);
                int tailIdx = samples - fadeLen + i;
                raw[i] = raw[i] * inGain + raw[tailIdx] * outGain;
                raw[tailIdx] = raw[i];
            }

            var pcm = new short[samples];
            for (int i = 0; i < samples; i++)
            {
                pcm[i] = ClampToInt16(raw[i] * quietScale);
            }

            return BuildWavBytes(pcm);
        }

        private static short ClampToInt16(double sample)
        {
            if (sample > 1.0)
                sample = 1.0;
            if (sample < -1.0)
                sample = -1.0;
            return (short)(sample * short.MaxValue);
        }

        private static byte[] BuildWavBytes(short[] pcm)
        {
            int dataBytes = pcm.Length * 2;
            using var ms = new MemoryStream(44 + dataBytes);
            using var bw = new BinaryWriter(ms);

            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataBytes);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(SampleRate);
            bw.Write(SampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(dataBytes);

            for (int i = 0; i < pcm.Length; i++)
                bw.Write(pcm[i]);

            return ms.ToArray();
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            _printTickPlayer?.Dispose();
            _carriageReturnPlayer?.Dispose();
            _formFeedPlayer?.Dispose();
        }
    }
}