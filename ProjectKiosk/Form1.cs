namespace ProjectKiosk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

           // this.FormBorderStyle = FormBorderStyle.FixedSingle; // 창 테두리 스타일을 고정형으로 설정 (사용자가 창 크기를 조절하지 못하도록)
            this.MaximizeBox = false; // 최대화 버튼을 비활성화 (사용자가 창을 최대화하지 못하도록)

            timer1.Start();
            timer1.Interval = 1000;

            


        }


        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3(this);
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2(this);
            form.Show();
            this.Hide();
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            lb_Timer.Text = DateTime.Now.ToString();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)     //종료버튼
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
