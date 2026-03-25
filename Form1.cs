using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 프로젝트만들기수시1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("아메리카노");
            comboBox1.Items.Add("카페라떼");
            comboBox1.Items.Add("카푸치노");

            ComboBox[] cBox = { comboBox1};
            comboBox1.SelectedIndex = 0;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            int count1 = int.Parse(count.Text);
            string name1 = String.Format("{0}", name.Text);
            int price1 = 0;
            int SalePrice = 0;
            double totalPrice = 0;

            if (name.Text == "")
                return;
            if (count.Text == "")
                return;
            
            if (comboBox1.SelectedIndex == 0)
            {
                price1 = 3000*count1;
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                price1 = 4000*count1;
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                price1 = 4500*count1;
            }

            if (count1 >= 3) {
                totalPrice = price1 * 0.9;
                SalePrice = price1 - Convert.ToInt16(totalPrice);
            }

         

            textBox1.Text = String.Format("주문자: {0}\r\n주문 내용: {1} x {2}\r\n주문 금액: {3}\r\n할인금액: {4}\r\n결제금액:{5}",
                name1,comboBox1.SelectedItem,count1,price1,SalePrice,totalPrice);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            name.Text = "";
            comboBox1.SelectedIndex = 0;
            count.Text = "";
            textBox1.Text = "";

        }
    }
}
