namespace BannedWordsSearchInFilesTool
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtBannedWords = new TextBox();
            label1 = new Label();
            rtxtBannedWords = new RichTextBox();
            label2 = new Label();
            btStart = new Button();
            SuspendLayout();
            // 
            // txtBannedWords
            // 
            txtBannedWords.Location = new Point(773, 56);
            txtBannedWords.Name = "txtBannedWords";
            txtBannedWords.Size = new Size(269, 23);
            txtBannedWords.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 38);
            label1.Name = "label1";
            label1.Size = new Size(183, 15);
            label1.TabIndex = 1;
            label1.Text = "Banned Words (split words by ','):";
            // 
            // rtxtBannedWords
            // 
            rtxtBannedWords.Location = new Point(12, 56);
            rtxtBannedWords.Name = "rtxtBannedWords";
            rtxtBannedWords.Size = new Size(215, 235);
            rtxtBannedWords.TabIndex = 2;
            rtxtBannedWords.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(773, 38);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 3;
            label2.Text = "Path:";
            // 
            // btStart
            // 
            btStart.BackColor = Color.FromArgb(192, 255, 192);
            btStart.Font = new Font("Segoe UI Black", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btStart.Location = new Point(12, 499);
            btStart.Name = "btStart";
            btStart.Size = new Size(271, 82);
            btStart.TabIndex = 4;
            btStart.Text = "Start";
            btStart.UseVisualStyleBackColor = false;
            btStart.Click += btStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 593);
            Controls.Add(btStart);
            Controls.Add(label2);
            Controls.Add(rtxtBannedWords);
            Controls.Add(label1);
            Controls.Add(txtBannedWords);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBannedWords;
        private Label label1;
        private RichTextBox rtxtBannedWords;
        private Label label2;
        private Button btStart;
    }
}
