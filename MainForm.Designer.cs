namespace The_Hanged_Man
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelMain = new System.Windows.Forms.Panel();
            this.pictureBoxSettings = new System.Windows.Forms.PictureBox();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.labelTries = new System.Windows.Forms.Label();
            this.panelAlphabet = new System.Windows.Forms.Panel();
            this.panelLetters = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panelSettings = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonBack = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSettings)).BeginInit();
            this.panelLetters.SuspendLayout();
            this.panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.buttonBack)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.pictureBoxSettings);
            this.panelMain.Controls.Add(this.panelButtons);
            this.panelMain.Controls.Add(this.labelTries);
            this.panelMain.Controls.Add(this.panelAlphabet);
            this.panelMain.Controls.Add(this.panelLetters);
            this.panelMain.Location = new System.Drawing.Point(12, 12);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(736, 429);
            this.panelMain.TabIndex = 0;
            // 
            // pictureBoxSettings
            // 
            this.pictureBoxSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBoxSettings.ImageLocation = "imgs/settings.png";
            this.pictureBoxSettings.Location = new System.Drawing.Point(671, 11);
            this.pictureBoxSettings.Name = "pictureBoxSettings";
            this.pictureBoxSettings.Size = new System.Drawing.Size(40, 35);
            this.pictureBoxSettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxSettings.TabIndex = 7;
            this.pictureBoxSettings.TabStop = false;
            this.pictureBoxSettings.Click += new System.EventHandler(this.pictureBoxSettings_Click);
            // 
            // panelButtons
            // 
            this.panelButtons.Location = new System.Drawing.Point(481, 273);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(224, 135);
            this.panelButtons.TabIndex = 6;
            // 
            // labelTries
            // 
            this.labelTries.AutoSize = true;
            this.labelTries.Font = new System.Drawing.Font("Reem Kufi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTries.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.labelTries.Location = new System.Drawing.Point(327, 11);
            this.labelTries.Name = "labelTries";
            this.labelTries.Size = new System.Drawing.Size(91, 32);
            this.labelTries.TabIndex = 3;
            this.labelTries.Text = "TRIES: 20";
            // 
            // panelAlphabet
            // 
            this.panelAlphabet.BackColor = System.Drawing.Color.Transparent;
            this.panelAlphabet.Location = new System.Drawing.Point(26, 273);
            this.panelAlphabet.Name = "panelAlphabet";
            this.panelAlphabet.Size = new System.Drawing.Size(419, 135);
            this.panelAlphabet.TabIndex = 1;
            // 
            // panelLetters
            // 
            this.panelLetters.BackColor = System.Drawing.Color.Transparent;
            this.panelLetters.Controls.Add(this.label2);
            this.panelLetters.Controls.Add(this.label1);
            this.panelLetters.Location = new System.Drawing.Point(26, 76);
            this.panelLetters.Name = "panelLetters";
            this.panelLetters.Size = new System.Drawing.Size(679, 77);
            this.panelLetters.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Reem Kufi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(280, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 32);
            this.label1.TabIndex = 7;
            this.label1.Text = "YOUR WORD:";
            // 
            // panelSettings
            // 
            this.panelSettings.Controls.Add(this.labelTitle);
            this.panelSettings.Controls.Add(this.buttonBack);
            this.panelSettings.Location = new System.Drawing.Point(754, 12);
            this.panelSettings.Name = "panelSettings";
            this.panelSettings.Size = new System.Drawing.Size(74, 429);
            this.panelSettings.TabIndex = 1;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Reem Kufi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.labelTitle.Location = new System.Drawing.Point(5, 121);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(66, 32);
            this.labelTitle.TabIndex = 8;
            this.labelTitle.Text = "TITLE";
            // 
            // buttonBack
            // 
            this.buttonBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBack.ImageLocation = "imgs/back-arrow.png";
            this.buttonBack.Location = new System.Drawing.Point(8, 8);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(40, 35);
            this.buttonBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.buttonBack.TabIndex = 8;
            this.buttonBack.TabStop = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Reem Kufi", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(271, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 32);
            this.label2.TabIndex = 8;
            this.label2.Text = "*you are guessing";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 500);
            this.Controls.Add(this.panelSettings);
            this.Controls.Add(this.panelMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "The Hanged Man";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSettings)).EndInit();
            this.panelLetters.ResumeLayout(false);
            this.panelLetters.PerformLayout();
            this.panelSettings.ResumeLayout(false);
            this.panelSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.buttonBack)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label labelTries;
        private System.Windows.Forms.Panel panelAlphabet;
        private System.Windows.Forms.Panel panelLetters;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBoxSettings;
        private System.Windows.Forms.Panel panelSettings;
        private System.Windows.Forms.PictureBox buttonBack;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label label2;
    }
}

