namespace ProjectKiosk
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
            button1 = new Button();
            button2 = new Button();
            lb_Timer = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            label2 = new Label();
            button3 = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Noto Sans KR Black", 24F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.Firebrick;
            button1.Location = new Point(32, 457);
            button1.Name = "button1";
            button1.Size = new Size(170, 179);
            button1.TabIndex = 1;
            button1.Text = "운동\r\n보조용품\r\n보기\r\n";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BackgroundImageLayout = ImageLayout.None;
            button2.FlatAppearance.BorderColor = Color.White;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Noto Sans KR Black", 24F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.Firebrick;
            button2.Location = new Point(375, 468);
            button2.Name = "button2";
            button2.Size = new Size(170, 179);
            button2.TabIndex = 1;
            button2.Text = "기구\r\n사용법";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // lb_Timer
            // 
            lb_Timer.AutoSize = true;
            lb_Timer.BackColor = Color.Transparent;
            lb_Timer.Font = new Font("Noto Sans KR Black", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lb_Timer.Location = new Point(151, 103);
            lb_Timer.Name = "lb_Timer";
            lb_Timer.Size = new Size(0, 35);
            lb_Timer.TabIndex = 2;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Noto Sans KR Black", 26.2499962F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(236, 55);
            label1.Name = "label1";
            label1.Size = new Size(75, 51);
            label1.TabIndex = 3;
            label1.Text = "Mo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Noto Sans KR Black", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(302, 60);
            label2.Name = "label2";
            label2.Size = new Size(90, 46);
            label2.TabIndex = 4;
            label2.Text = "GYM";
            label2.Click += label2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ButtonHighlight;
            button3.BackgroundImage = Properties.Resources.스크린샷_30_7_2025_183446_www_google_com_removebg_preview;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(527, 12);
            button3.Name = "button3";
            button3.Size = new Size(45, 37);
            button3.TabIndex = 5;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.banner1;
            pictureBox2.Location = new Point(11, 640);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(561, 69);
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.스크린샷_30_7_2025_152125_www_istockphoto_com;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(584, 711);
            Controls.Add(pictureBox2);
            Controls.Add(button3);
            Controls.Add(label1);
            Controls.Add(lb_Timer);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Kiosk";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label lb_Timer;
        private System.Windows.Forms.Timer timer1;
        private Label label1;
        private Label label2;
        private Button button3;
        private PictureBox pictureBox2;
    }
}
