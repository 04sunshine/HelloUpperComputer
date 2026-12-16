using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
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

        private void btnRunLoop_Click(object sender, EventArgs e)
        {
            lstResult.Items.Clear();

            int motorCount = 8;

            for (int i = 1; i <= motorCount; i++)
            {
                string status;

                if (i == 6)
                {
                    status = "故障";
                }
                else
                {
                    status = "运行中";
                }
                lstResult.Items.Add("电机" + 1 +  ":" + status);
            }

        }
    }
}
