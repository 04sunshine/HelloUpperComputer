using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelloUpperComputer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "你好，上位机";
        }

        private void txtTemp_TextChanged(object sender, EventArgs e)
        {
            double temp;
            bool ok = double.TryParse(txtTemp.Text, out temp);

            if(!ok)
            {
                lblTempResult.Text = "请输入数字";
                lblTempResult.ForeColor = Color.Black;
                return;
            }

            if(temp > 80)
            {
                lblTempResult.Text = "温度过高，报警";
                lblTempResult.ForeColor = Color.Red;
            }
            else
            {
                lblTempResult.Text = "温度正常";
                lblTempResult.ForeColor = Color.Green;
            }
        }
    }
}
