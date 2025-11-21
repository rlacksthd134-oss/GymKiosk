namespace ProjectKiosk
{
    partial class Form3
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lb_Timer1 = new Label();
            button8 = new Button();
            pictureBox2 = new PictureBox();
            button3 = new Button();
            button4 = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(80, 184);
            button1.Name = "button1";
            button1.Size = new Size(159, 160);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.스크린샷_31_7_2025_10419_www_google_com_removebg_preview;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(364, 197);
            button2.Name = "button2";
            button2.Size = new Size(149, 135);
            button2.TabIndex = 0;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Noto Sans KR Black", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(130, 343);
            label1.Name = "label1";
            label1.Size = new Size(59, 35);
            label1.TabIndex = 1;
            label1.Text = "상체";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Noto Sans KR Black", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.IndianRed;
            label2.Location = new Point(415, 341);
            label2.Name = "label2";
            label2.Size = new Size(59, 35);
            label2.TabIndex = 1;
            label2.Text = "하체";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Noto Sans KR Black", 26.2499962F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(218, 71);
            label3.Name = "label3";
            label3.Size = new Size(75, 51);
            label3.TabIndex = 4;
            label3.Text = "Mo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Noto Sans KR Black", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(285, 76);
            label4.Name = "label4";
            label4.Size = new Size(90, 46);
            label4.TabIndex = 5;
            label4.Text = "GYM";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lb_Timer1
            // 
            lb_Timer1.AutoSize = true;
            lb_Timer1.Font = new Font("Noto Sans KR Black", 20.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            lb_Timer1.Location = new Point(130, 125);
            lb_Timer1.Name = "lb_Timer1";
            lb_Timer1.Size = new Size(0, 39);
            lb_Timer1.TabIndex = 6;
            // 
            // button8
            // 
            button8.BackColor = Color.Transparent;
            button8.BackgroundImageLayout = ImageLayout.Stretch;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("맑은 고딕", 18F, FontStyle.Regular, GraphicsUnit.Point);
            button8.ForeColor = Color.Black;
            button8.Location = new Point(522, 12);
            button8.Name = "button8";
            button8.Size = new Size(50, 45);
            button8.TabIndex = 7;
            button8.Text = "🏠";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.banner1;
            pictureBox2.Location = new Point(11, 639);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(561, 69);
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Noto Sans KR Black", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button3.Location = new Point(253, 569);
            button3.Name = "button3";
            button3.Size = new Size(99, 58);
            button3.TabIndex = 9;
            button3.Text = " 사이트\r\n바로가기";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(220, 377);
            button4.Name = "button4";
            button4.Size = new Size(159, 160);
            button4.TabIndex = 10;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Noto Sans KR Black", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.IndianRed;
            label5.Location = new Point(252, 509);
            label5.Name = "label5";
            label5.Size = new Size(103, 35);
            label5.TabIndex = 1;
            label5.Text = "기타용품";
            label5.Click += label5_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(584, 711);
            Controls.Add(label5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(pictureBox2);
            Controls.Add(button8);
            Controls.Add(lb_Timer1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private System.Windows.Forms.Timer timer1;
        private Label lb_Timer1;
        private Button button8;
        private PictureBox pictureBox2;
        private Button button3;
        private Button button4;
        private Label label5;
    }
}