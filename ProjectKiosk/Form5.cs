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
    public partial class Form5 : Form
    {
        static int TotalPrice;

        private Form mainForm;
        public Form5(Form main)
        {
            InitializeComponent();
            //this.FormBorderStyle = FormBorderStyle.FixedSingle; // 창 테두리 스타일을 고정형으로 설정 (사용자가 창 크기를 조절하지 못하도록)
            this.MaximizeBox = false; // 최대화 버튼을 비활성화 (사용자가 창을 최대화하지 못하도록)

            mainForm = main;

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)  //뒤로가기 버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)  //뒤로가기버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button_6_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)   //button6
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt2.Text}, {lb1.Text}");

            TotalPrice += int.Parse(lb1.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt3.Text}, {lb2.Text}");

            TotalPrice += int.Parse(lb2.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button6_Click(object sender, EventArgs e)   //button8
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt4.Text}, {lb3.Text}");

            TotalPrice += int.Parse(lb3.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("매진되었습니다.");
        }

        private void button_6_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("매진되었습니다.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt6.Text}, {lb4.Text}");

            TotalPrice += int.Parse(lb4.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt7.Text}, {lb5.Text}");

            TotalPrice += int.Parse(lb5.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt8.Text}, {lb19.Text}");

            TotalPrice += int.Parse(lb19.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("선택된 항목이 없습니다.");
                return;
            }

            string select = listBox1.SelectedItem.ToString();
            string[] jjo = select.Split(",");
            string name = jjo[0];
            int price = int.Parse(jjo[1]);


            TotalPrice -= price;
            lbTotalPrice.Text = TotalPrice.ToString();
            name = "";
            price = 0;


            if (listBox1.SelectedIndex != -1) // -1은 아무것도 선택되지 않았음을 의미
            {
                // 선택된 항목의 인덱스 가져오기
                int selectedIndex = listBox1.SelectedIndex;

                // 해당 인덱스의 항목을 ListBox에서 삭제
                listBox1.Items.RemoveAt(selectedIndex);


                MessageBox.Show("선택한 항목이 삭제되었습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("삭제할 항목이 없습니다.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //string select = listBox1.SelectedItem.ToString();
            //string[] jjo = select.Split(",");
            //string name = jjo[0];
            //int price = int.Parse(jjo[1]);

            //if (select == null)
            //{
            //    TotalPrice -= price;
            //    name = "";
            //    price = 0;
            //}
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void btnPayMent_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7(TotalPrice,this);
            form7.Show();
            this.Hide();

        }
    }
}
