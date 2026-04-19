using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace CaptchaGenerator
{
    public partial class Form1 : Form
    {
        // ── State ────────────────────────────────────────────────────────────
        private string _textCaptcha = "";
        private string _audioCaptcha = "";
        private readonly SpeechSynthesizer _synth = new SpeechSynthesizer();
        private bool _recaptchaVerified;
        private DateTime _recaptchaResetTime;

        // ── Constructor ──────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
            GenerateTextCaptcha();
            GenerateAudioCaptcha();
            ResetRecaptchaState();
        }

        // ════════════════════════════════════════════════════════════════════
        //  TAB 1 — TEXT-BASED CAPTCHA
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Creates a new 6-char alphanumeric code and renders a distorted image.</summary>
        private void GenerateTextCaptcha()
        {
            const string pool = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no 0/O/I/1 confusion
            var rnd = new Random();
            char[] buf = new char[6];
            for (int i = 0; i < 6; i++) buf[i] = pool[rnd.Next(pool.Length)];
            _textCaptcha = new string(buf);

            picText.Image?.Dispose();
            picText.Image = RenderTextCaptcha(_textCaptcha, picText.Width, picText.Height);
            txtTextInput.Clear();
            SetResult(lblTextResult, "", ResultType.Warning);
        }

        /// <summary>GDI+ renders a CAPTCHA image: gradient bg, bezier noise, rotated characters.</summary>
        private static Bitmap RenderTextCaptcha(string code, int w, int h)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            var rnd = new Random();

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // ── Background gradient ──────────────────────────────────────
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, w, h),
                    Color.FromArgb(230, 240, 255), Color.FromArgb(205, 222, 248),
                    LinearGradientMode.ForwardDiagonal))
                    g.FillRectangle(br, 0, 0, w, h);

                // ── Noise dots ───────────────────────────────────────────────
                for (int i = 0; i < 130; i++)
                    using (var br = new SolidBrush(Color.FromArgb(rnd.Next(50, 140), 110, 145, 200)))
                        g.FillEllipse(br, rnd.Next(w), rnd.Next(h), 2, 2);

                // ── Bezier noise lines ───────────────────────────────────────
                for (int i = 0; i < 5; i++)
                    using (var pen = new Pen(Color.FromArgb(50, rnd.Next(50, 180),
                        rnd.Next(50, 180), rnd.Next(150, 255)), 1.5f))
                        g.DrawBezier(pen,
                            new PointF(0, rnd.Next(h)),
                            new PointF(w * 0.33f, rnd.Next(h)),
                            new PointF(w * 0.66f, rnd.Next(h)),
                            new PointF(w, rnd.Next(h)));

                // ── Characters ───────────────────────────────────────────────
                Color[] palette =
                {
                    Color.FromArgb(25,  55, 130),
                    Color.FromArgb(140, 20,  20),
                    Color.FromArgb(15, 100,  50),
                    Color.FromArgb(90,  20, 120),
                    Color.FromArgb(150, 80,   0),
                    Color.FromArgb(0,   80, 120)
                };

                float slot = (w - 30f) / code.Length;

                for (int i = 0; i < code.Length; i++)
                {
                    float cx = 15 + i * slot + slot / 2;
                    float cy = h / 2f + rnd.Next(-8, 9);
                    float angle = rnd.Next(-28, 29);
                    int fs = rnd.Next(22, 30);

                    g.ResetTransform();
                    g.TranslateTransform(cx, cy);
                    g.RotateTransform(angle);

                    using (var f = new Font("Arial Black", fs, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var shadow = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    using (var br = new SolidBrush(palette[i % palette.Length]))
                    {
                        SizeF sz = g.MeasureString(code[i].ToString(), f);
                        g.DrawString(code[i].ToString(), f, shadow, -sz.Width / 2 + 1.5f, -sz.Height / 2 + 1.5f);
                        g.DrawString(code[i].ToString(), f, br, -sz.Width / 2, -sz.Height / 2);
                    }
                }

                // ── Border ────────────────────────────────────────────────────
                g.ResetTransform();
                using (var pen = new Pen(Color.FromArgb(160, 85, 125, 205), 2f))
                    g.DrawRectangle(pen, 1, 1, w - 3, h - 3);
            }
            return bmp;
        }

        private void btnTextVerify_Click(object sender, EventArgs e)
        {
            string input = txtTextInput.Text.Trim().ToUpper();
            if (input.Length == 0)
            {
                SetResult(lblTextResult, "⚠   Please enter the CAPTCHA characters.", ResultType.Warning);
                return;
            }
            bool ok = input == _textCaptcha;
            SetResult(lblTextResult,
                ok ? "✔   Access Granted — CAPTCHA verified successfully!"
                   : "✘   Incorrect characters. Please try again.",
                ok ? ResultType.Success : ResultType.Error);
        }

        private void btnTextRefresh_Click(object sender, EventArgs e) => GenerateTextCaptcha();

        // ════════════════════════════════════════════════════════════════════
        //  TAB 2 — AUDIO-BASED CAPTCHA
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Creates a new 6-digit audio code and redraws the waveform visual.</summary>
        private void GenerateAudioCaptcha()
        {
            var rnd = new Random();
            char[] buf = new char[6];
            for (int i = 0; i < 6; i++) buf[i] = (char)('0' + rnd.Next(10));
            _audioCaptcha = new string(buf);

            DrawAudioWaveform();
            txtAudioInput.Clear();
            SetResult(lblAudioResult, "", ResultType.Warning);
            lblAudioHint.Text = "Click  🔊 Play  to hear the 6 digits, then type them below.";
        }

        /// <summary>Draws a synthetic audio-waveform bar chart as eye candy in the picturebox.</summary>
        private void DrawAudioWaveform()
        {
            int pw = picAudio.Width, ph = picAudio.Height;
            var bmp = new Bitmap(pw, ph);
            var rnd = new Random(7919); // fixed seed for consistent look

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var br = new LinearGradientBrush(new Rectangle(0, 0, pw, ph),
                    Color.FromArgb(22, 32, 50), Color.FromArgb(38, 50, 72), LinearGradientMode.Vertical))
                    g.FillRectangle(br, 0, 0, pw, ph);

                const int bars = 52;
                float bw = (pw - 20f) / bars;

                for (int i = 0; i < bars; i++)
                {
                    float barH = rnd.Next(6, ph - 8);
                    float x = 10 + i * bw;
                    float y = (ph - barH) / 2f;
                    float t = (float)i / bars;
                    int a = (int)(135 + 120 * Math.Sin(t * Math.PI));

                    using (var brush = new LinearGradientBrush(
                        new RectangleF(x, y, bw - 1, barH),
                        Color.FromArgb(a, 110, 190, 255),
                        Color.FromArgb(a - 50, 60, 120, 220),
                        LinearGradientMode.Vertical))
                        g.FillRectangle(brush, x, y, Math.Max(1, bw - 1), barH);
                }

                using (var f = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var br = new SolidBrush(Color.FromArgb(190, 215, 255)))
                {
                    const string label = "◉  AUDIO CAPTCHA";
                    SizeF sz = g.MeasureString(label, f);
                    g.DrawString(label, f, br, (pw - sz.Width) / 2, (ph - sz.Height) / 2);
                }

                using (var pen = new Pen(Color.FromArgb(85, 105, 175, 255), 2))
                    g.DrawRectangle(pen, 1, 1, pw - 3, ph - 3);
            }

            picAudio.Image?.Dispose();
            picAudio.Image = bmp;
        }

        private void btnAudioPlay_Click(object sender, EventArgs e)
        {
            _synth.SpeakAsyncCancelAll();
            _synth.Rate = -3;  // slower for clarity
            _synth.Volume = 100;
            // Speak each digit separately with comma-pauses for clarity
            _synth.SpeakAsync(string.Join(",  ", _audioCaptcha.ToCharArray()));
            lblAudioHint.Text = "🔊 Playing...  Listen carefully and enter all 6 digits.";
        }

        private void btnAudioVerify_Click(object sender, EventArgs e)
        {
            string input = txtAudioInput.Text.Trim();
            if (input.Length == 0)
            {
                SetResult(lblAudioResult, "⚠   Please enter the digits you heard.", ResultType.Warning);
                return;
            }
            bool ok = input == _audioCaptcha;
            SetResult(lblAudioResult,
                ok ? "✔   Access Granted — CAPTCHA verified successfully!"
                   : "✘   Incorrect digits. Click Play to listen again.",
                ok ? ResultType.Success : ResultType.Error);
        }

        private void btnAudioRefresh_Click(object sender, EventArgs e) => GenerateAudioCaptcha();

        /// <summary>Restricts audio textbox to digits only.</summary>
        private void txtAudioInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
                e.Handled = true;
        }

        // ════════════════════════════════════════════════════════════════════
        //  TAB 3 — reCAPTCHA CHECKBOX SIMULATION
        // ════════════════════════════════════════════════════════════════════

        private void ResetRecaptchaState()
        {
            _recaptchaVerified = false;
            _recaptchaResetTime = DateTime.Now;
        }

        private void chkNotRobot_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkNotRobot.Checked)
            {
                _recaptchaVerified = false;
                UpdateCheckboxLabel(verified: false);
                return;
            }

            // Bot-detection heuristic: a real human needs at least ~1.5 s to
            // read the prompt, move the mouse, and click the checkbox.
            double elapsed = (DateTime.Now - _recaptchaResetTime).TotalSeconds;

            if (elapsed >= 1.5)
            {
                _recaptchaVerified = true;
                UpdateCheckboxLabel(verified: true);
                lblRecaptchaResult.Text = "";
            }
            else
            {
                // Respond too fast  → treat as suspicious
                chkNotRobot.Checked = false;
                _recaptchaVerified = false;
                SetResult(lblRecaptchaResult,
                    "✘   Suspicious behavior detected. Please wait a moment and try again.",
                    ResultType.Error);
            }
        }

        private void UpdateCheckboxLabel(bool verified)
        {
            if (verified)
            {
                lblCheckboxStatus.Text = "✔   Verified";
                lblCheckboxStatus.ForeColor = Color.FromArgb(0, 148, 68);
                lblCheckboxStatus.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            }
            else
            {
                lblCheckboxStatus.Text = "I'm not a robot";
                lblCheckboxStatus.ForeColor = Color.FromArgb(55, 55, 55);
                lblCheckboxStatus.Font = new Font("Segoe UI", 11f, FontStyle.Regular);
            }
        }

        private void btnRecaptchaVerify_Click(object sender, EventArgs e)
        {
            bool ok = _recaptchaVerified;
            SetResult(lblRecaptchaResult,
                ok ? "✔   Access Granted — Human identity verified successfully!"
                   : "✘   Please check the box to confirm you are not a robot.",
                ok ? ResultType.Success : ResultType.Error);
        }

        private void btnRecaptchaReset_Click(object sender, EventArgs e)
        {
            chkNotRobot.Checked = false;
            ResetRecaptchaState();
            UpdateCheckboxLabel(verified: false);
            lblRecaptchaResult.Text = "";
        }

        // ════════════════════════════════════════════════════════════════════
        //  SHARED HELPERS
        // ════════════════════════════════════════════════════════════════════

        private enum ResultType { Success, Error, Warning }

        private static void SetResult(Label lbl, string msg, ResultType type)
        {
            lbl.Text = msg;
            lbl.ForeColor = type == ResultType.Success ? Color.FromArgb(0, 138, 58)
                          : type == ResultType.Error ? Color.FromArgb(198, 28, 28)
                                                       : Color.FromArgb(175, 115, 0);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _synth.SpeakAsyncCancelAll();
            _synth.Dispose();
            base.OnFormClosing(e);
        }
    }
}