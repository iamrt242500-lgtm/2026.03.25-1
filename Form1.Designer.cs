namespace 프로젝트만들기수시1
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblname = new System.Windows.Forms.Label();
            this.lblmenu = new System.Windows.Forms.Label();
            this.lblcount = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.name = new System.Windows.Forms.TextBox();
            this.count = new System.Windows.Forms.TextBox();
            this.BtnCalc = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(123, 114);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(73, 12);
            this.lblname.TabIndex = 0;
            this.lblname.Text = "주문자 이름:";
            // 
            // lblmenu
            // 
            this.lblmenu.AutoSize = true;
            this.lblmenu.Location = new System.Drawing.Point(123, 138);
            this.lblmenu.Name = "lblmenu";
            this.lblmenu.Size = new System.Drawing.Size(61, 12);
            this.lblmenu.TabIndex = 1;
            this.lblmenu.Text = "음료 종류:";
            this.lblmenu.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblcount
            // 
            this.lblcount.AutoSize = true;
            this.lblcount.Location = new System.Drawing.Point(123, 162);
            this.lblcount.Name = "lblcount";
            this.lblcount.Size = new System.Drawing.Size(29, 12);
            this.lblcount.TabIndex = 2;
            this.lblcount.Text = "수량";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(216, 135);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 20);
            this.comboBox1.TabIndex = 3;
            // 
            // name
            // 
            this.name.Location = new System.Drawing.Point(216, 111);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(121, 21);
            this.name.TabIndex = 4;
            // 
            // count
            // 
            this.count.Location = new System.Drawing.Point(216, 159);
            this.count.Name = "count";
            this.count.Size = new System.Drawing.Size(121, 21);
            this.count.TabIndex = 5;
            // 
            // BtnCalc
            // 
            this.BtnCalc.Location = new System.Drawing.Point(121, 198);
            this.BtnCalc.Name = "BtnCalc";
            this.BtnCalc.Size = new System.Drawing.Size(75, 23);
            this.BtnCalc.TabIndex = 6;
            this.BtnCalc.Text = "계산";
            this.BtnCalc.UseVisualStyleBackColor = true;
            this.BtnCalc.Click += new System.EventHandler(this.BtnCalc_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(216, 198);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "초기화";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(121, 239);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(216, 144);
            this.textBox1.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(458, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.BtnCalc);
            this.Controls.Add(this.count);
            this.Controls.Add(this.name);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblcount);
            this.Controls.Add(this.lblmenu);
            this.Controls.Add(this.lblname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblmenu;
        private System.Windows.Forms.Label lblcount;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox name;
        private System.Windows.Forms.TextBox count;
        private System.Windows.Forms.Button BtnCalc;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
    }
}

