namespace CaptchaGenerator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ── Instantiate all controls ─────────────────────────────────────
            tabControl = new System.Windows.Forms.TabControl();
            tabText = new System.Windows.Forms.TabPage();
            tabAudio = new System.Windows.Forms.TabPage();
            tabRecaptcha = new System.Windows.Forms.TabPage();

            // Tab 1
            lblTextTitle = new System.Windows.Forms.Label();
            lblTextInstr = new System.Windows.Forms.Label();
            picText = new System.Windows.Forms.PictureBox();
            btnTextRefresh = new System.Windows.Forms.Button();
            lblTextPrompt = new System.Windows.Forms.Label();
            txtTextInput = new System.Windows.Forms.TextBox();
            btnTextVerify = new System.Windows.Forms.Button();
            lblTextResult = new System.Windows.Forms.Label();

            // Tab 2
            lblAudioTitle = new System.Windows.Forms.Label();
            lblAudioInstr = new System.Windows.Forms.Label();
            picAudio = new System.Windows.Forms.PictureBox();
            btnAudioPlay = new System.Windows.Forms.Button();
            btnAudioRefresh = new System.Windows.Forms.Button();
            lblAudioHint = new System.Windows.Forms.Label();
            lblAudioPrompt = new System.Windows.Forms.Label();
            txtAudioInput = new System.Windows.Forms.TextBox();
            btnAudioVerify = new System.Windows.Forms.Button();
            lblAudioResult = new System.Windows.Forms.Label();

            // Tab 3
            lblRecaptchaTitle = new System.Windows.Forms.Label();
            lblRecaptchaInstr = new System.Windows.Forms.Label();
            lblRecaptchaHint = new System.Windows.Forms.Label();
            panelRecaptcha = new System.Windows.Forms.Panel();
            chkNotRobot = new System.Windows.Forms.CheckBox();
            lblCheckboxStatus = new System.Windows.Forms.Label();
            pnlBrand = new System.Windows.Forms.Panel();
            lblBrandTop = new System.Windows.Forms.Label();
            lblBrandBottom = new System.Windows.Forms.Label();
            btnRecaptchaVerify = new System.Windows.Forms.Button();
            btnRecaptchaReset = new System.Windows.Forms.Button();
            lblRecaptchaResult = new System.Windows.Forms.Label();

            // ── Suspend layouts ───────────────────────────────────────────────
            tabControl.SuspendLayout();
            tabText.SuspendLayout();
            tabAudio.SuspendLayout();
            tabRecaptcha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picText).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAudio).BeginInit();
            panelRecaptcha.SuspendLayout();
            pnlBrand.SuspendLayout();
            SuspendLayout();

            // ════════════════════════════════════════════════════════════════
            //  tabControl
            // ════════════════════════════════════════════════════════════════
            tabControl.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            tabControl.Controls.Add(tabText);
            tabControl.Controls.Add(tabAudio);
            tabControl.Controls.Add(tabRecaptcha);
            tabControl.Font = new System.Drawing.Font("Segoe UI", 10f);
            tabControl.Location = new System.Drawing.Point(10, 10);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new System.Drawing.Size(664, 522);
            tabControl.TabIndex = 0;

            // ════════════════════════════════════════════════════════════════
            //  TAB 1 — TEXT CAPTCHA
            // ════════════════════════════════════════════════════════════════
            tabText.BackColor = System.Drawing.Color.FromArgb(248, 250, 255);
            tabText.Controls.Add(lblTextTitle);
            tabText.Controls.Add(lblTextInstr);
            tabText.Controls.Add(picText);
            tabText.Controls.Add(btnTextRefresh);
            tabText.Controls.Add(lblTextPrompt);
            tabText.Controls.Add(txtTextInput);
            tabText.Controls.Add(btnTextVerify);
            tabText.Controls.Add(lblTextResult);
            tabText.Location = new System.Drawing.Point(4, 30);
            tabText.Name = "tabText";
            tabText.Padding = new System.Windows.Forms.Padding(3);
            tabText.Size = new System.Drawing.Size(656, 488);
            tabText.TabIndex = 0;
            tabText.Text = "  🔤 Text CAPTCHA  ";

            // lblTextTitle
            lblTextTitle.AutoSize = false;
            lblTextTitle.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
            lblTextTitle.ForeColor = System.Drawing.Color.FromArgb(22, 52, 120);
            lblTextTitle.Location = new System.Drawing.Point(18, 18);
            lblTextTitle.Name = "lblTextTitle";
            lblTextTitle.Size = new System.Drawing.Size(618, 38);
            lblTextTitle.TabIndex = 0;
            lblTextTitle.Text = "Text-Based CAPTCHA";
            lblTextTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblTextInstr
            lblTextInstr.AutoSize = false;
            lblTextInstr.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            lblTextInstr.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95);
            lblTextInstr.Location = new System.Drawing.Point(18, 60);
            lblTextInstr.Name = "lblTextInstr";
            lblTextInstr.Size = new System.Drawing.Size(618, 22);
            lblTextInstr.TabIndex = 1;
            lblTextInstr.Text = "Type the distorted characters shown in the image below. Input is not case-sensitive.";
            lblTextInstr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // picText
            picText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            picText.Location = new System.Drawing.Point(18, 92);
            picText.Name = "picText";
            picText.Size = new System.Drawing.Size(400, 95);
            picText.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            picText.TabIndex = 2;
            picText.TabStop = false;

            // btnTextRefresh
            StyleButton(btnTextRefresh, "🔄   New CAPTCHA",
                System.Drawing.Color.FromArgb(64, 125, 200),
                System.Drawing.Color.White);
            btnTextRefresh.Location = new System.Drawing.Point(432, 92);
            btnTextRefresh.Name = "btnTextRefresh";
            btnTextRefresh.Size = new System.Drawing.Size(148, 42);
            btnTextRefresh.TabIndex = 3;
            btnTextRefresh.Click += btnTextRefresh_Click;

            // lblTextPrompt
            lblTextPrompt.AutoSize = false;
            lblTextPrompt.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            lblTextPrompt.ForeColor = System.Drawing.Color.FromArgb(45, 45, 45);
            lblTextPrompt.Location = new System.Drawing.Point(18, 205);
            lblTextPrompt.Name = "lblTextPrompt";
            lblTextPrompt.Size = new System.Drawing.Size(360, 24);
            lblTextPrompt.TabIndex = 4;
            lblTextPrompt.Text = "Enter the characters shown above:";

            // txtTextInput
            txtTextInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTextInput.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtTextInput.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
            txtTextInput.Location = new System.Drawing.Point(18, 235);
            txtTextInput.MaxLength = 6;
            txtTextInput.Name = "txtTextInput";
            txtTextInput.Size = new System.Drawing.Size(200, 40);
            txtTextInput.TabIndex = 5;
            txtTextInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // btnTextVerify
            StyleButton(btnTextVerify, "✔   Verify",
                System.Drawing.Color.FromArgb(32, 155, 72),
                System.Drawing.Color.White);
            btnTextVerify.Location = new System.Drawing.Point(232, 235);
            btnTextVerify.Name = "btnTextVerify";
            btnTextVerify.Size = new System.Drawing.Size(138, 40);
            btnTextVerify.TabIndex = 6;
            btnTextVerify.Click += btnTextVerify_Click;

            // lblTextResult
            lblTextResult.AutoSize = false;
            lblTextResult.Font = new System.Drawing.Font("Segoe UI", 11.5f, System.Drawing.FontStyle.Bold);
            lblTextResult.Location = new System.Drawing.Point(18, 292);
            lblTextResult.Name = "lblTextResult";
            lblTextResult.Size = new System.Drawing.Size(618, 30);
            lblTextResult.TabIndex = 7;
            lblTextResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ════════════════════════════════════════════════════════════════
            //  TAB 2 — AUDIO CAPTCHA
            // ════════════════════════════════════════════════════════════════
            tabAudio.BackColor = System.Drawing.Color.FromArgb(248, 250, 255);
            tabAudio.Controls.Add(lblAudioTitle);
            tabAudio.Controls.Add(lblAudioInstr);
            tabAudio.Controls.Add(picAudio);
            tabAudio.Controls.Add(btnAudioPlay);
            tabAudio.Controls.Add(btnAudioRefresh);
            tabAudio.Controls.Add(lblAudioHint);
            tabAudio.Controls.Add(lblAudioPrompt);
            tabAudio.Controls.Add(txtAudioInput);
            tabAudio.Controls.Add(btnAudioVerify);
            tabAudio.Controls.Add(lblAudioResult);
            tabAudio.Location = new System.Drawing.Point(4, 30);
            tabAudio.Name = "tabAudio";
            tabAudio.Size = new System.Drawing.Size(656, 488);
            tabAudio.TabIndex = 1;
            tabAudio.Text = "  🔊 Audio CAPTCHA  ";

            // lblAudioTitle
            lblAudioTitle.AutoSize = false;
            lblAudioTitle.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
            lblAudioTitle.ForeColor = System.Drawing.Color.FromArgb(22, 52, 120);
            lblAudioTitle.Location = new System.Drawing.Point(18, 18);
            lblAudioTitle.Name = "lblAudioTitle";
            lblAudioTitle.Size = new System.Drawing.Size(618, 38);
            lblAudioTitle.TabIndex = 0;
            lblAudioTitle.Text = "Audio-Based CAPTCHA";
            lblAudioTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblAudioInstr
            lblAudioInstr.AutoSize = false;
            lblAudioInstr.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            lblAudioInstr.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95);
            lblAudioInstr.Location = new System.Drawing.Point(18, 60);
            lblAudioInstr.Name = "lblAudioInstr";
            lblAudioInstr.Size = new System.Drawing.Size(618, 22);
            lblAudioInstr.TabIndex = 1;
            lblAudioInstr.Text = "Press Play to hear 6 spoken digits. Type exactly what you hear (numbers only).";
            lblAudioInstr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // picAudio  (waveform visual drawn programmatically)
            picAudio.Location = new System.Drawing.Point(18, 92);
            picAudio.Name = "picAudio";
            picAudio.Size = new System.Drawing.Size(400, 95);
            picAudio.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            picAudio.TabIndex = 2;
            picAudio.TabStop = false;

            // btnAudioPlay
            StyleButton(btnAudioPlay, "🔊   Play",
                System.Drawing.Color.FromArgb(22, 98, 195),
                System.Drawing.Color.White);
            btnAudioPlay.Location = new System.Drawing.Point(432, 92);
            btnAudioPlay.Name = "btnAudioPlay";
            btnAudioPlay.Size = new System.Drawing.Size(148, 42);
            btnAudioPlay.TabIndex = 3;
            btnAudioPlay.Click += btnAudioPlay_Click;

            // btnAudioRefresh
            StyleButton(btnAudioRefresh, "🔄   New CAPTCHA",
                System.Drawing.Color.FromArgb(64, 125, 200),
                System.Drawing.Color.White);
            btnAudioRefresh.Location = new System.Drawing.Point(432, 145);
            btnAudioRefresh.Name = "btnAudioRefresh";
            btnAudioRefresh.Size = new System.Drawing.Size(148, 42);
            btnAudioRefresh.TabIndex = 4;
            btnAudioRefresh.Click += btnAudioRefresh_Click;

            // lblAudioHint
            lblAudioHint.AutoSize = false;
            lblAudioHint.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Italic);
            lblAudioHint.ForeColor = System.Drawing.Color.FromArgb(75, 75, 155);
            lblAudioHint.Location = new System.Drawing.Point(18, 200);
            lblAudioHint.Name = "lblAudioHint";
            lblAudioHint.Size = new System.Drawing.Size(618, 24);
            lblAudioHint.TabIndex = 5;
            lblAudioHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblAudioPrompt
            lblAudioPrompt.AutoSize = false;
            lblAudioPrompt.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            lblAudioPrompt.ForeColor = System.Drawing.Color.FromArgb(45, 45, 45);
            lblAudioPrompt.Location = new System.Drawing.Point(18, 232);
            lblAudioPrompt.Name = "lblAudioPrompt";
            lblAudioPrompt.Size = new System.Drawing.Size(360, 24);
            lblAudioPrompt.TabIndex = 6;
            lblAudioPrompt.Text = "Enter the 6 digits you heard:";

            // txtAudioInput
            txtAudioInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtAudioInput.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
            txtAudioInput.Location = new System.Drawing.Point(18, 262);
            txtAudioInput.MaxLength = 6;
            txtAudioInput.Name = "txtAudioInput";
            txtAudioInput.Size = new System.Drawing.Size(200, 40);
            txtAudioInput.TabIndex = 7;
            txtAudioInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtAudioInput.KeyPress += txtAudioInput_KeyPress;

            // btnAudioVerify
            StyleButton(btnAudioVerify, "✔   Verify",
                System.Drawing.Color.FromArgb(32, 155, 72),
                System.Drawing.Color.White);
            btnAudioVerify.Location = new System.Drawing.Point(232, 262);
            btnAudioVerify.Name = "btnAudioVerify";
            btnAudioVerify.Size = new System.Drawing.Size(138, 40);
            btnAudioVerify.TabIndex = 8;
            btnAudioVerify.Click += btnAudioVerify_Click;

            // lblAudioResult
            lblAudioResult.AutoSize = false;
            lblAudioResult.Font = new System.Drawing.Font("Segoe UI", 11.5f, System.Drawing.FontStyle.Bold);
            lblAudioResult.Location = new System.Drawing.Point(18, 320);
            lblAudioResult.Name = "lblAudioResult";
            lblAudioResult.Size = new System.Drawing.Size(618, 30);
            lblAudioResult.TabIndex = 9;
            lblAudioResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ════════════════════════════════════════════════════════════════
            //  TAB 3 — reCAPTCHA CHECKBOX
            // ════════════════════════════════════════════════════════════════
            tabRecaptcha.BackColor = System.Drawing.Color.FromArgb(248, 250, 255);
            tabRecaptcha.Controls.Add(lblRecaptchaTitle);
            tabRecaptcha.Controls.Add(lblRecaptchaInstr);
            tabRecaptcha.Controls.Add(lblRecaptchaHint);
            tabRecaptcha.Controls.Add(panelRecaptcha);
            tabRecaptcha.Controls.Add(btnRecaptchaVerify);
            tabRecaptcha.Controls.Add(btnRecaptchaReset);
            tabRecaptcha.Controls.Add(lblRecaptchaResult);
            tabRecaptcha.Location = new System.Drawing.Point(4, 30);
            tabRecaptcha.Name = "tabRecaptcha";
            tabRecaptcha.Size = new System.Drawing.Size(656, 488);
            tabRecaptcha.TabIndex = 2;
            tabRecaptcha.Text = "  ☑ reCAPTCHA  ";

            // lblRecaptchaTitle
            lblRecaptchaTitle.AutoSize = false;
            lblRecaptchaTitle.Font = new System.Drawing.Font("Segoe UI", 17f, System.Drawing.FontStyle.Bold);
            lblRecaptchaTitle.ForeColor = System.Drawing.Color.FromArgb(22, 52, 120);
            lblRecaptchaTitle.Location = new System.Drawing.Point(18, 18);
            lblRecaptchaTitle.Name = "lblRecaptchaTitle";
            lblRecaptchaTitle.Size = new System.Drawing.Size(618, 38);
            lblRecaptchaTitle.TabIndex = 0;
            lblRecaptchaTitle.Text = "Checkbox CAPTCHA  (reCAPTCHA Simulation)";
            lblRecaptchaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblRecaptchaInstr
            lblRecaptchaInstr.AutoSize = false;
            lblRecaptchaInstr.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            lblRecaptchaInstr.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95);
            lblRecaptchaInstr.Location = new System.Drawing.Point(18, 60);
            lblRecaptchaInstr.Name = "lblRecaptchaInstr";
            lblRecaptchaInstr.Size = new System.Drawing.Size(618, 22);
            lblRecaptchaInstr.TabIndex = 1;
            lblRecaptchaInstr.Text = "Simulates behavioral analysis: checking too quickly after page load is flagged as a bot.";
            lblRecaptchaInstr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblRecaptchaHint
            lblRecaptchaHint.AutoSize = false;
            lblRecaptchaHint.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);
            lblRecaptchaHint.ForeColor = System.Drawing.Color.FromArgb(75, 75, 155);
            lblRecaptchaHint.Location = new System.Drawing.Point(18, 88);
            lblRecaptchaHint.Name = "lblRecaptchaHint";
            lblRecaptchaHint.Size = new System.Drawing.Size(618, 22);
            lblRecaptchaHint.TabIndex = 2;
            lblRecaptchaHint.Text = "ℹ  Wait at least 1–2 seconds before checking the box to simulate human interaction.";
            lblRecaptchaHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── panelRecaptcha  (mimics Google reCAPTCHA widget) ─────────────
            panelRecaptcha.BackColor = System.Drawing.Color.FromArgb(244, 244, 244);
            panelRecaptcha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelRecaptcha.Controls.Add(chkNotRobot);
            panelRecaptcha.Controls.Add(lblCheckboxStatus);
            panelRecaptcha.Controls.Add(pnlBrand);
            panelRecaptcha.Location = new System.Drawing.Point(128, 122);
            panelRecaptcha.Name = "panelRecaptcha";
            panelRecaptcha.Size = new System.Drawing.Size(400, 80);
            panelRecaptcha.TabIndex = 3;

            // chkNotRobot  (the actual checkbox)
            chkNotRobot.AutoSize = false;
            chkNotRobot.Location = new System.Drawing.Point(20, 28);
            chkNotRobot.Name = "chkNotRobot";
            chkNotRobot.Size = new System.Drawing.Size(22, 22);
            chkNotRobot.TabIndex = 0;
            chkNotRobot.CheckedChanged += chkNotRobot_CheckedChanged;

            // lblCheckboxStatus  ("I'm not a robot" / "✔ Verified")
            lblCheckboxStatus.AutoSize = false;
            lblCheckboxStatus.Font = new System.Drawing.Font("Segoe UI", 11f);
            lblCheckboxStatus.ForeColor = System.Drawing.Color.FromArgb(55, 55, 55);
            lblCheckboxStatus.Location = new System.Drawing.Point(54, 23);
            lblCheckboxStatus.Name = "lblCheckboxStatus";
            lblCheckboxStatus.Size = new System.Drawing.Size(200, 32);
            lblCheckboxStatus.TabIndex = 1;
            lblCheckboxStatus.Text = "I'm not a robot";

            // pnlBrand  (right-side reCAPTCHA branding)
            pnlBrand.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            pnlBrand.Controls.Add(lblBrandTop);
            pnlBrand.Controls.Add(lblBrandBottom);
            pnlBrand.Location = new System.Drawing.Point(278, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new System.Drawing.Size(120, 78);
            pnlBrand.TabIndex = 2;

            // lblBrandTop  ("reCAPTCHA")
            lblBrandTop.AutoSize = false;
            lblBrandTop.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            lblBrandTop.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            lblBrandTop.Dock = System.Windows.Forms.DockStyle.None;
            lblBrandTop.Location = new System.Drawing.Point(0, 16);
            lblBrandTop.Name = "lblBrandTop";
            lblBrandTop.Size = new System.Drawing.Size(120, 22);
            lblBrandTop.TabIndex = 0;
            lblBrandTop.Text = "reCAPTCHA";
            lblBrandTop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblBrandBottom  ("Privacy · Terms")
            lblBrandBottom.AutoSize = false;
            lblBrandBottom.Font = new System.Drawing.Font("Segoe UI", 7.5f);
            lblBrandBottom.ForeColor = System.Drawing.Color.FromArgb(130, 130, 130);
            lblBrandBottom.Location = new System.Drawing.Point(0, 40);
            lblBrandBottom.Name = "lblBrandBottom";
            lblBrandBottom.Size = new System.Drawing.Size(120, 22);
            lblBrandBottom.TabIndex = 1;
            lblBrandBottom.Text = "Privacy · Terms";
            lblBrandBottom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnRecaptchaVerify
            StyleButton(btnRecaptchaVerify, "✔   Verify",
                System.Drawing.Color.FromArgb(32, 155, 72),
                System.Drawing.Color.White);
            btnRecaptchaVerify.Location = new System.Drawing.Point(128, 225);
            btnRecaptchaVerify.Name = "btnRecaptchaVerify";
            btnRecaptchaVerify.Size = new System.Drawing.Size(148, 42);
            btnRecaptchaVerify.TabIndex = 4;
            btnRecaptchaVerify.Click += btnRecaptchaVerify_Click;

            // btnRecaptchaReset
            StyleButton(btnRecaptchaReset, "🔄   Reset",
                System.Drawing.Color.FromArgb(64, 125, 200),
                System.Drawing.Color.White);
            btnRecaptchaReset.Location = new System.Drawing.Point(292, 225);
            btnRecaptchaReset.Name = "btnRecaptchaReset";
            btnRecaptchaReset.Size = new System.Drawing.Size(148, 42);
            btnRecaptchaReset.TabIndex = 5;
            btnRecaptchaReset.Click += btnRecaptchaReset_Click;

            // lblRecaptchaResult
            lblRecaptchaResult.AutoSize = false;
            lblRecaptchaResult.Font = new System.Drawing.Font("Segoe UI", 11.5f, System.Drawing.FontStyle.Bold);
            lblRecaptchaResult.Location = new System.Drawing.Point(18, 285);
            lblRecaptchaResult.Name = "lblRecaptchaResult";
            lblRecaptchaResult.Size = new System.Drawing.Size(618, 32);
            lblRecaptchaResult.TabIndex = 6;
            lblRecaptchaResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ════════════════════════════════════════════════════════════════
            //  Resume layouts
            // ════════════════════════════════════════════════════════════════
            tabText.ResumeLayout(false);
            tabAudio.ResumeLayout(false);
            tabRecaptcha.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            panelRecaptcha.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picText).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAudio).EndInit();
            tabControl.ResumeLayout(false);

            // ── Form-level properties ────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(240, 244, 255);
            ClientSize = new System.Drawing.Size(684, 542);
            Controls.Add(tabControl);
            Font = new System.Drawing.Font("Segoe UI", 9.5f);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "CAPTCHA Generator  —  Eng. Nesma Abdelgawad  |  Cybersecurity";

            ResumeLayout(false);
        }

        /// <summary>Applies a consistent flat-style look to every button.</summary>
        private static void StyleButton(
            System.Windows.Forms.Button btn,
            string text,
            System.Drawing.Color back,
            System.Drawing.Color fore)
        {
            btn.BackColor = back;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            btn.ForeColor = fore;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        #endregion

        // ── Control declarations ─────────────────────────────────────────────
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabText;
        private System.Windows.Forms.TabPage tabAudio;
        private System.Windows.Forms.TabPage tabRecaptcha;

        // Tab 1
        private System.Windows.Forms.Label lblTextTitle;
        private System.Windows.Forms.Label lblTextInstr;
        private System.Windows.Forms.PictureBox picText;
        private System.Windows.Forms.Button btnTextRefresh;
        private System.Windows.Forms.Label lblTextPrompt;
        private System.Windows.Forms.TextBox txtTextInput;
        private System.Windows.Forms.Button btnTextVerify;
        private System.Windows.Forms.Label lblTextResult;

        // Tab 2
        private System.Windows.Forms.Label lblAudioTitle;
        private System.Windows.Forms.Label lblAudioInstr;
        private System.Windows.Forms.PictureBox picAudio;
        private System.Windows.Forms.Button btnAudioPlay;
        private System.Windows.Forms.Button btnAudioRefresh;
        private System.Windows.Forms.Label lblAudioHint;
        private System.Windows.Forms.Label lblAudioPrompt;
        private System.Windows.Forms.TextBox txtAudioInput;
        private System.Windows.Forms.Button btnAudioVerify;
        private System.Windows.Forms.Label lblAudioResult;

        // Tab 3
        private System.Windows.Forms.Label lblRecaptchaTitle;
        private System.Windows.Forms.Label lblRecaptchaInstr;
        private System.Windows.Forms.Label lblRecaptchaHint;
        private System.Windows.Forms.Panel panelRecaptcha;
        private System.Windows.Forms.CheckBox chkNotRobot;
        private System.Windows.Forms.Label lblCheckboxStatus;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandTop;
        private System.Windows.Forms.Label lblBrandBottom;
        private System.Windows.Forms.Button btnRecaptchaVerify;
        private System.Windows.Forms.Button btnRecaptchaReset;
        private System.Windows.Forms.Label lblRecaptchaResult;
    }
}