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

    public partial class Form2 : Form
    {
        private Form mainForm;

        ProcessStartInfo startInfo = new ProcessStartInfo("C:\\Program Files (x86)\\\\Microsoft\\\\Edge\\\\Application\\\\msedge.exe");
        public Form2(Form main)
        {
            InitializeComponent();
           // this.FormBorderStyle = FormBorderStyle.FixedSingle; // 창 테두리 스타일을 고정형으로 설정 (사용자가 창 크기를 조절하지 못하도록)
            this.MaximizeBox = false; // 최대화 버튼을 비활성화 (사용자가 창을 최대화하지 못하도록)
            mainForm = main;
            
        }

        //private void button7_Click(object sender, EventArgs e)   //종료버튼
        //{
        //    Application.Exit();
        //}

         private void button8_Click(object sender, EventArgs e)  //홈버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)   //뉴텍 체스트프레스 영상
        {
            startInfo.Arguments = "https://www.youtube.com/shorts/Z2cq8BUk3ks";
            Process.Start(startInfo);
        }

        private void button3_Click(object sender, EventArgs e)  //인클라인 벤치프레스 영상
        {
            startInfo.Arguments = "https://www.youtube.com/shorts/xQmc3DPM_pA";
            Process.Start(startInfo);
        }


        private void button2_Click(object sender, EventArgs e)    //랫 풀 다운 영상
        {
            startInfo.Arguments = "https://www.youtube.com/shorts/YU7GnQl0_l0";
            Process.Start(startInfo);
        }

        private void button4_Click(object sender, EventArgs e)    //숄더프레스 영상
        {
            startInfo.Arguments = "https://www.youtube.com/shorts/3lCP7bk_Rtg";
            Process.Start(startInfo);
        }


        private void button5_Click(object sender, EventArgs e)    //레그프레스 영상
        {
            startInfo.Arguments = "https://www.youtube.com/shorts/xTf67OCcPYY";
            Process.Start(startInfo);
        }


        private void button6_Click(object sender, EventArgs e)    //시티드 로우 영상
        {
            startInfo.Arguments = "https://www.youtube.com/shorts/urPVRNaRxT0";
            Process.Start(startInfo);
        }












        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

       
    }
}
