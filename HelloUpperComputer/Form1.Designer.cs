namespace HelloUpperComputer
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnHello = new System.Windows.Forms.Button();
            this.txtTemp = new System.Windows.Forms.TextBox();
            this.lblTempResult = new System.Windows.Forms.Label();
            this.lstResult = new System.Windows.Forms.ListBox();
            this.btnRunLoop = new System.Windows.Forms.Button();
            this.btnArray = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(83, 108);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(80, 18);
            this.lblMessage.TabIndex = 0;
            this.lblMessage.Text = "还没点击";
            // 
            // btnHello
            // 
            this.btnHello.Location = new System.Drawing.Point(203, 88);
            this.btnHello.Name = "btnHello";
            this.btnHello.Size = new System.Drawing.Size(94, 38);
            this.btnHello.TabIndex = 1;
            this.btnHello.Text = "点我";
            this.btnHello.UseVisualStyleBackColor = true;
            this.btnHello.Click += new System.EventHandler(this.btnHello_Click);
            // 
            // txtTemp
            // 
            this.txtTemp.Location = new System.Drawing.Point(86, 180);
            this.txtTemp.Name = "txtTemp";
            this.txtTemp.Size = new System.Drawing.Size(100, 28);
            this.txtTemp.TabIndex = 2;
            this.txtTemp.Text = "检查温度";
            this.txtTemp.TextChanged += new System.EventHandler(this.txtTemp_TextChanged);
            // 
            // lblTempResult
            // 
            this.lblTempResult.AutoSize = true;
            this.lblTempResult.Location = new System.Drawing.Point(230, 190);
            this.lblTempResult.Name = "lblTempResult";
            this.lblTempResult.Size = new System.Drawing.Size(98, 18);
            this.lblTempResult.TabIndex = 3;
            this.lblTempResult.Text = "请输入温度";
            // 
            // lstResult
            // 
            this.lstResult.FormattingEnabled = true;
            this.lstResult.ItemHeight = 18;
            this.lstResult.Location = new System.Drawing.Point(324, 7);
            this.lstResult.Name = "lstResult";
            this.lstResult.Size = new System.Drawing.Size(192, 148);
            this.lstResult.TabIndex = 4;
            // 
            // btnRunLoop
            // 
            this.btnRunLoop.Location = new System.Drawing.Point(359, 180);
            this.btnRunLoop.Name = "btnRunLoop";
            this.btnRunLoop.Size = new System.Drawing.Size(157, 41);
            this.btnRunLoop.TabIndex = 5;
            this.btnRunLoop.Text = "生成电机状态";
            this.btnRunLoop.UseVisualStyleBackColor = true;
            this.btnRunLoop.Click += new System.EventHandler(this.btnRunLoop_Click);
            // 
            // btnArray
            // 
            this.btnArray.Location = new System.Drawing.Point(44, 255);
            this.btnArray.Name = "btnArray";
            this.btnArray.Size = new System.Drawing.Size(151, 35);
            this.btnArray.TabIndex = 6;
            this.btnArray.Text = "分析温度数据";
            this.btnArray.UseVisualStyleBackColor = true;
            this.btnArray.Click += new System.EventHandler(this.btnArray_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnArray);
            this.Controls.Add(this.btnRunLoop);
            this.Controls.Add(this.lstResult);
            this.Controls.Add(this.lblTempResult);
            this.Controls.Add(this.txtTemp);
            this.Controls.Add(this.btnHello);
            this.Controls.Add(this.lblMessage);
            this.Name = "Form1";
            this.Text = "上位机练习1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnHello;
        private System.Windows.Forms.TextBox txtTemp;
        private System.Windows.Forms.Label lblTempResult;
        private System.Windows.Forms.ListBox lstResult;
        private System.Windows.Forms.Button btnRunLoop;
        private System.Windows.Forms.Button btnArray;
    }
}

