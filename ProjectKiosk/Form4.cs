using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProjectKiosk
{

    public partial class Form4 : Form
    {
        static int TotalPrice;

        private Form mainForm;
        public Form4(Form main)
        {
            InitializeComponent();

           // this.FormBorderStyle = FormBorderStyle.FixedSingle; // 창 테두리 스타일을 고정형으로 설정 (사용자가 창 크기를 조절하지 못하도록)
            this.MaximizeBox = false; // 최대화 버튼을 비활성화 (사용자가 창을 최대화하지 못하도록)

            mainForm = main;

        }

        private void button8_Click(object sender, EventArgs e)   //가슴창뒤로가기버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)  //어깨창뒤로가기버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)　　　//등창뒤로가기버튼
        {
            mainForm.Show();
            this.Hide();
        }

        private void label43_Click(object sender, EventArgs e)
        {

        }

        private void lb7_Click(object sender, EventArgs e)
        {

        }

        private void button_1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt1.Text}, {lb1.Text}");

            TotalPrice += int.Parse(lb1.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt2.Text}, {lb2.Text}");

            TotalPrice += int.Parse(lb2.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt3.Text}, {lb3.Text}");

            TotalPrice += int.Parse(lb3.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt4.Text}, {lb4.Text}");

            TotalPrice += int.Parse(lb4.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt5.Text}, {lb5.Text}");

            TotalPrice += int.Parse(lb5.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt6.Text}, {lb6.Text}");

            TotalPrice += int.Parse(lb6.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt7.Text}, {lb7.Text}");

            TotalPrice += int.Parse(lb7.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt8.Text}, {lb8.Text}");

            TotalPrice += int.Parse(lb8.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_9_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt9.Text}, {lb9.Text}");

            TotalPrice += int.Parse(lb9.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt10.Text}, {lb10.Text}");

            TotalPrice += int.Parse(lb10.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_11_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt11.Text}, {lb11.Text}");

            TotalPrice += int.Parse(lb11.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_12_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt12.Text}, {lb12.Text}");

            TotalPrice += int.Parse(lb12.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }

        private void button_13_Click(object sender, EventArgs e)
        {
            MessageBox.Show("장바구니에 추가되었습니다.");
            listBox1.Items.Add($"{lbt13.Text}, {lb13.Text}");

            TotalPrice += int.Parse(lb13.Text);
            lbTotalPrice.Text = TotalPrice.ToString();
        }





        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void btnPayMent_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7(TotalPrice,this);
            form7.Show();
            this.Hide();
        }
    }
}
