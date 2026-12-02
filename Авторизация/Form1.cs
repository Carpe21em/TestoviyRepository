using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Авторизация
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string da = textBox1.Text;
            string YES = "login";
            string net = textBox2.Text;
            string NO = "password";
            if(da==YES && net==NO)
            {
                Form2 newForm = new Form2();
                newForm.Show();
            }
            //Если видно этот комментарий, то все работате как надо и даже лучше :)
        }
    }
}
