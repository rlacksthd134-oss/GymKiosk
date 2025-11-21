using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectKiosk
{
    public partial class Form7 : Form
    {
        private Form mainForm;

        int totalMoney;
        public Form7()
        {
            InitializeComponent();

            //this.FormBorderStyle = FormBorderStyle.FixedSingle; // 창 테두리 스타일을 고정형으로 설정 (사용자가 창 크기를 조절하지 못하도록)
            this.MaximizeBox = false; // 최대화 버튼을 비활성화 (사용자가 창을 최대화하지 못하도록    
        }

        public Form7(int totalMoney, Form main)
        {
            InitializeComponent();
            this.totalMoney = totalMoney;

            mainForm = main;
        }
        private void Form7_Load(object sender, EventArgs e)
        {
            lbResultPrice.Text = totalMoney.ToString() + "원";

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void cbPay_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            if (cbPay.SelectedIndex == 0)

            {
                listBox1.Items.Add("K은행");
                listBox1.Items.Add("N은행");
                listBox1.Items.Add("H은행");
                listBox1.Items.Add("I은행");
            }
            else if (cbPay.SelectedIndex == 1)
            {
                listBox1.Items.Add("일시불");
                listBox1.Items.Add("3개월 할부");
                listBox1.Items.Add("6개월 할부");
            }
            else if (cbPay.SelectedIndex == 2)            //간편결제
            {
                listBox1.Items.Add("삼성페이");
                listBox1.Items.Add("카카오페이");
                listBox1.Items.Add("토스페이");
                listBox1.Items.Add("애플페이");
            }
            else if (cbPay.SelectedIndex == 3)            // 현금
            {
                listBox1.Items.Add("결제시 ★10%할인★");

            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            int priceeee;
            if (cbPay.Text == "" || listBox1.Text == "") //콤보박스와 리스트박스가 공백이라면
            {
                MessageBox.Show("결재방법 및 정보를 다시 확인해 주세요");
                return;

            }
            if (listBox1.Text == "결제시 ★10%할인★")
            {
                double discountPrice = totalMoney * 0.1;
                priceeee = totalMoney - (int)discountPrice;
                lbDisResultPrice.Text = priceeee.ToString() + "원";
            }
            else
            {
                priceeee = totalMoney;
            }


            DialogResult result = MessageBox.Show(cbPay.Text + "(으)로 " + listBox1.Text + priceeee + "원" + "\n결제를" + "진행하시겠습니까?", "결제 확인",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 사용자가 "예"를 클릭했을 때의 처리
                MessageBox.Show("결제가 완료되었습니다.");
                Form1 form1 = new Form1();
                form1.Show();
                this.Close();
            }

            else
            {
                // 사용자가 "아니오"를 클릭했을 때의 처리
                return;
            }
        }

        private void button8_Click(object sender, EventArgs e)   //홈버튼
        {
            //안씀z z
        }

        private void button12_Click(object sender, EventArgs e)   //홈버튼
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
