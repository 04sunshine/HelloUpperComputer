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

        private void btnArray_Click(object sender, EventArgs e)
        {
            lstResult.Items.Clear();

            double[] temps = new double[] { 72.5, 85.0, 79.5, 92.3, 68.0 };

            double maxTemp = temps[0];
            double sum = 0;
            int alarmCount = 0;

            for (int i = 0; i < temps.Length; i++)
            {
                sum = sum + temps[i];

                if (temps[i] > maxTemp)
                {
                    maxTemp = temps[i];
                }

                if (temps[i] > 80)
                {
                    alarmCount = alarmCount + 1;
                }

                lstResult.Items.Add("传感器" + (i + 1) + "：" + temps[i] + "℃");
            }

            double average = sum / temps.Length;

            lstResult.Items.Add("最高温度：" + maxTemp + "℃");
            lstResult.Items.Add("报警个数：" + alarmCount);
            lstResult.Items.Add("平均温度：" + average.ToString("F1") + "℃");
            List<double> tempList = new List<double>(temps);
            tempList.Add(88.8);
            lstResult.Items.Add("加入新读数后共" + tempList.Count + "个");
            lstResult.Items.Add("最新读数：" + tempList[tempList.Count - 1] + "℃");
        }
    }
}
