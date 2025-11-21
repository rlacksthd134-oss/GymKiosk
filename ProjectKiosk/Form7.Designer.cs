namespace ProjectKiosk
{
    partial class Form7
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form7));
            lbResultPrice = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cbPay = new ComboBox();
            listBox1 = new ListBox();
            btnPay = new Button();
            label4 = new Label();
            lbDisResultPrice = new Label();
            button12 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lbResultPrice
            // 
            lbResultPrice.AutoSize = true;
            lbResultPrice.Font = new Font("Noto Sans KR Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lbResultPrice.ForeColor = Color.Firebrick;
            lbResultPrice.Location = new Point(416, 408);
            lbResultPrice.Name = "lbResultPrice";
            lbResultPrice.Size = new Size(20, 30);
            lbResultPrice.TabIndex = 0;
            lbResultPrice.Text = "-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Noto Sans KR Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Firebrick;
            label1.Location = new Point(300, 408);
            label1.Name = "label1";
            label1.Size = new Size(89, 30);
            label1.TabIndex = 4;
            label1.Text = "결제금액";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Noto Sans KR Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.Firebrick;
            label2.Location = new Point(77, 240);
            label2.Name = "label2";
            label2.Size = new Size(89, 30);
            label2.TabIndex = 4;
            label2.Text = "결제방법";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Noto Sans KR Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Firebrick;
            label3.Location = new Point(290, 240);
            label3.Name = "label3";
            label3.Size = new Size(89, 30);
            label3.TabIndex = 4;
            label3.Text = "결제정보";
            // 
            // cbPay
            // 
            cbPay.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            cbPay.FormattingEnabled = true;
            cbPay.Items.AddRange(new object[] { "신용카드", "체크카드", "간편결제", "현금" });
            cbPay.Location = new Point(51, 285);
            cbPay.Name = "cbPay";
            cbPay.Size = new Size(140, 27);
            cbPay.TabIndex = 5;
            cbPay.Text = "신용카드";
            cbPay.SelectedIndexChanged += cbPay_SelectedIndexChanged;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 19;
            listBox1.Items.AddRange(new object[] { "신용카드", "무통장입금", "포인트" });
            listBox1.Location = new Point(290, 285);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 80);
            listBox1.TabIndex = 6;
            // 
            // btnPay
            // 
            btnPay.BackColor = SystemColors.ControlLight;
            btnPay.Font = new Font("Noto Sans KR", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnPay.ForeColor = SystemColors.ActiveCaptionText;
            btnPay.Location = new Point(464, 285);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(94, 37);
            btnPay.TabIndex = 7;
            btnPay.Text = "결제";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Noto Sans KR Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.Firebrick;
            label4.Location = new Point(258, 461);
            label4.Name = "label4";
            label4.Size = new Size(152, 30);
            label4.TabIndex = 4;
            label4.Text = "할인된 결제금액";
            // 
            // lbDisResultPrice
            // 
            lbDisResultPrice.AutoSize = true;
            lbDisResultPrice.Font = new Font("Noto Sans KR Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lbDisResultPrice.ForeColor = Color.Firebrick;
            lbDisResultPrice.Location = new Point(416, 461);
            lbDisResultPrice.Name = "lbDisResultPrice";
            lbDisResultPrice.Size = new Size(20, 30);
            lbDisResultPrice.TabIndex = 0;
            lbDisResultPrice.Text = "-";
            // 
            // button12
            // 
            button12.BackColor = Color.Transparent;
            button12.BackgroundImageLayout = ImageLayout.Stretch;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("맑은 고딕", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button12.ForeColor = Color.Black;
            button12.Location = new Point(533, -1);
            button12.Name = "button12";
            button12.Size = new Size(50, 45);
            button12.TabIndex = 58;
            button12.Text = "🏠";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(2, 43);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(580, 146);
            pictureBox1.TabIndex = 59;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.banner1;
            pictureBox2.Location = new Point(2, 641);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(580, 69);
            pictureBox2.TabIndex = 60;
            pictureBox2.TabStop = false;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HighlightText;
            ClientSize = new Size(584, 711);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(button12);
            Controls.Add(btnPay);
            Controls.Add(listBox1);
            Controls.Add(cbPay);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(lbDisResultPrice);
            Controls.Add(lbResultPrice);
            Name = "Form7";
            Text = "Form7";
            Load += Form7_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbResultPrice;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cbPay;
        private ListBox listBox1;
        private Button btnPay;
        private Label label4;
        private Label lbDisResultPrice;
        private Button button12;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}