using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectKiosk
{
    public partial class Form3 : Form
    {
        private Form mainForm;
        ProcessStartInfo startInfo = new ProcessStartInfo("C:\\Program Files (x86)\\\\Microsoft\\\\Edge\\\\Application\\\\msedge.exe");
        public Form3(Form main)
        {
            InitializeComponent();

           // this.FormBorderStyle = FormBorderStyle.FixedSingle; // 창 테두리 스타일을 고정형으로 설정 (사용자가 창 크기를 조절하지 못하도록)
            this.MaximizeBox = false; // 최대화 버튼을 비활성화 (사용자가 창을 최대화하지 못하도록)

            mainForm = main;
            timer1.Start();
            timer1.Interval = 1000;


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lb_Timer1.Text = DateTime.Now.ToString();
        }

        private void button8_Click(object sender, EventArgs e)    //홈버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "https://zerotohero.co.kr/?gad_source=1&gad_campaignid=21916117179&gbraid=0AAAAADAYsanltuSL6825jhPSTO0KWHIRT&gclid=Cj0KCQjwhafEBhCcARIsAEGZEKK1mGkCRsxBQX86OACPFORysoIp3KjXUdKvXYsogahgyee-Y8tPqRoaAvo-EALw_wcB";
            Process.Start(startInfo);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)      //기타용품
        {
            Form6 form = new Form6(this);
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)      //상체
        {
            Form4 form = new Form4(this);
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)         //하체
        {
            Form5 form = new Form5(this);
            form.Show();
            this.Hide();
        }
    }
}
