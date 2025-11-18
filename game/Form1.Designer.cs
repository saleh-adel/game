namespace game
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            timer1 = new System.Windows.Forms.Timer(components);
            pictureBox4 = new PictureBox();
            label1 = new Label();
            player = new PictureBox();
            b_3 = new PictureBox();
            b_2 = new PictureBox();
            b_1 = new PictureBox();
            Arrow = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)b_3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)b_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)b_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Arrow).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = SystemColors.ActiveCaptionText;
            pictureBox4.Location = new Point(-5, -1);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(684, 63);
            pictureBox4.TabIndex = 5;
            pictureBox4.TabStop = false;
            // 
            // label1
            // 
            label1.AccessibleRole = AccessibleRole.None;
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(28, 24);
            label1.Name = "label1";
            label1.Size = new Size(24, 25);
            label1.TabIndex = 6;
            label1.Text = "0";
            // 
            // player
            // 
            player.Image = Properties.Resources.idle;
            player.Location = new Point(28, 100);
            player.Name = "player";
            player.Size = new Size(105, 124);
            player.SizeMode = PictureBoxSizeMode.AutoSize;
            player.TabIndex = 7;
            player.TabStop = false;
            // 
            // b_3
            // 
            b_3.Image = (Image)resources.GetObject("b_3.Image");
            b_3.Location = new Point(440, 218);
            b_3.Name = "b_3";
            b_3.Size = new Size(31, 45);
            b_3.SizeMode = PictureBoxSizeMode.AutoSize;
            b_3.TabIndex = 8;
            b_3.TabStop = false;
            // 
            // b_2
            // 
            b_2.Image = (Image)resources.GetObject("b_2.Image");
            b_2.Location = new Point(329, 88);
            b_2.Name = "b_2";
            b_2.Size = new Size(31, 45);
            b_2.SizeMode = PictureBoxSizeMode.AutoSize;
            b_2.TabIndex = 9;
            b_2.TabStop = false;
            // 
            // b_1
            // 
            b_1.Image = (Image)resources.GetObject("b_1.Image");
            b_1.Location = new Point(551, 141);
            b_1.Name = "b_1";
            b_1.Size = new Size(31, 45);
            b_1.SizeMode = PictureBoxSizeMode.AutoSize;
            b_1.TabIndex = 10;
            b_1.TabStop = false;
            // 
            // Arrow
            // 
            Arrow.Image = (Image)resources.GetObject("Arrow.Image");
            Arrow.Location = new Point(188, 68);
            Arrow.Name = "Arrow";
            Arrow.Size = new Size(63, 17);
            Arrow.SizeMode = PictureBoxSizeMode.AutoSize;
            Arrow.TabIndex = 11;
            Arrow.TabStop = false;
            Arrow.Click += Arrow_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 361);
            Controls.Add(Arrow);
            Controls.Add(b_1);
            Controls.Add(b_2);
            Controls.Add(b_3);
            Controls.Add(player);
            Controls.Add(label1);
            Controls.Add(pictureBox4);
            KeyPreview = true;
            MaximumSize = new Size(700, 400);
            MinimumSize = new Size(700, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)player).EndInit();
            ((System.ComponentModel.ISupportInitialize)b_3).EndInit();
            ((System.ComponentModel.ISupportInitialize)b_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)b_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Arrow).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private PictureBox pictureBox4;
        private Label label1;
        private PictureBox player;
        private PictureBox b_3;
        private PictureBox b_2;
        private PictureBox b_1;
        private PictureBox Arrow;
    }
}
