using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace عملي1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private bool IsAllowedChar(char c)//داله تعمل عمل keypress
        {
            if((c < '0' || c > '9')&& c !='\b' && c != '.'&& c != '-')
                return false;
            return true;
        }
       
      

        private void Form1_Load(object sender, EventArgs e)
        {
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);

           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
         
            button7.Enabled = button8.Enabled = button9.Enabled = button10.Enabled = (textBox4.Text != "") && (textBox5.Text != "");
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
           // throw new NotImplementedException();
            button7.Enabled = button8.Enabled = button9.Enabled = button10.Enabled = (textBox4.Text != "") && (textBox5.Text != "");

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           double x=0, y=0, result=0;

            bool flg = double.TryParse(textBox1.Text.Trim(), out x);
                  
               if(!flg)
                {

                MessageBox.Show("خطأ في الصندوق الاول,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Text = null;
                textBox1.Focus();
                return;
              
               }
                flg= double.TryParse(textBox2.Text.Trim(),out y);
            if (!flg)
            {

                MessageBox.Show("خطأ في الصنجوق الثاني,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Text = null;
                textBox2.Focus();
                return;

            }
            result = x + y;
            textBox3.Text = Convert.ToString(result);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double x = 0, y = 0, result = 0;
            try
            {

                x = double.Parse(textBox1.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندوق الاول,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Text = null;
                textBox1.Focus();
                return;
            }
            try
            {
                //  int.TryParse(textBox2.Text.Trim(), out y);
                y = double.Parse(textBox2.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندق الثاني,",",",MessageBoxButtons.OK,MessageBoxIcon.Error);
                textBox2.Text = null;
                textBox2.Focus();
                return;
            }

            result = x -  y;
            textBox3.Text = result.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            double x = 0, y = 0, result = 0;
            try
            {

                x = double.Parse(textBox1.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندوق الاول,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Text = null;
                textBox1.Focus();
                return;
            }
            try
            {
                //  int.TryParse(textBox2.Text.Trim(), out y);
                y = double.Parse(textBox2.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندق الثاني,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Text = null;
                textBox2.Focus();
                return;
            }

            result = x * y;
            textBox3.Text = result.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double x, y, result;
            if (double.TryParse(textBox1.Text.Trim(), out x) && double.TryParse(textBox2.Text.Trim(), out y))
            {
                if (y != 0)
                {
                    result = x / y;
                    textBox3.Text = result.ToString();
                }
                else
                {
                    MessageBox.Show("لايمكن القسمه على الصفر,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("الرجاء ادخال قيم صحيحه,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

                

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Text=null;
            textBox3.Text="";
            textBox1.Focus();
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if((e.KeyChar < 48 || e.KeyChar > 57) && (e.KeyChar !=8) && (e.KeyChar!=45) && (e.KeyChar!=46))
            //    e.Handled = true;
            if (!IsAllowedChar(e.KeyChar))// استدعاء الداله من داخل keypress
                e.Handled = true;
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if ((e.KeyChar < 48 || e.KeyChar > 57) && (e.KeyChar != 8) && (e.KeyChar != 45) && (e.KeyChar != 46))
            //    e.Handled = true;
            if(!IsAllowedChar(e.KeyChar))// استدعاء الداله من داخل keypress
                e.Handled = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            double x = 0, y = 0, result = 0;
            try
            {

                x = double.Parse(textBox4.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندوق الاول,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Text = null;
                textBox4.Focus();
                return;
            }
            try
            {
                //  int.TryParse(textBox2.Text.Trim(), out y);
                y = double.Parse(textBox5.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندق الثاني,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Text = null;
                textBox5.Focus();
                return;
            }

            result = x + y;
            textBox6.Text = result.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {

            double x = 0, y = 0, result = 0;
            try
            {

                x = double.Parse(textBox4.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندوق الاول,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Text = null;
                textBox4.Focus();
                return;
            }
            try
            {
                //  int.TryParse(textBox2.Text.Trim(), out y);
                y = double.Parse(textBox5.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندق الثاني,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Text = null;
                textBox5.Focus();
                return;
            }

            result = x * y;
            textBox6.Text = result.ToString();
        }

        private void button9_Click(object sender, EventArgs e)
        {

            double x = 0, y = 0, result = 0;
            try
            {

                x = double.Parse(textBox4.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندوق الاول,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Text = null;
                textBox4.Focus();
                return;
            }
            try
            {
                //  int.TryParse(textBox2.Text.Trim(), out y);
                y = double.Parse(textBox5.Text.Trim());

            }
            catch (Exception)
            {
                MessageBox.Show("خطأ في الصندق الثاني,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Text = null;
                textBox5.Focus();
                return;
            }

            result = x - y;
            textBox6.Text = result.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            double x, y, result;
            if (double.TryParse(textBox4.Text.Trim(), out x) && double.TryParse(textBox5.Text.Trim(), out y))
            {
                if (y != 0)
                {
                    result = x / y;
                    textBox6.Text = result.ToString();
                }
                else
                {
                    MessageBox.Show("لايمكن القسمه على الصفر,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("الرجاء ادخال قيم صحيحه,", ",", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox4.Clear();
            textBox5.Text = null;
            textBox6.Text = "";
            textBox4.Focus();
        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
     
}
