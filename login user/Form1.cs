using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login_user
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            login login1 = new login();
            login1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            btn_register register1 = new btn_register();
            register1.ShowDialog();
        }

        private void btnforgetpass_Click(object sender, EventArgs e)
        {
            ForgotPassword pass = new ForgotPassword();
            pass.ShowDialog();

        }
    }
}
