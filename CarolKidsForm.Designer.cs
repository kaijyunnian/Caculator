namespace CarolKids
{
    partial class CarolKidsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // 顯示螢幕 (深色背景，白字)
            this.txtDisplay.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.txtDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.txtDisplay.ForeColor = System.Drawing.Color.White;
            this.txtDisplay.Location = new System.Drawing.Point(12, 12);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.Size = new System.Drawing.Size(296, 43);
            this.txtDisplay.TabIndex = 0;
            this.txtDisplay.Text = "0";
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // 建立按鈕佈局 (X, Y, 文字, 背景顏色, 事件)
            CreateBtn(12, 80, "C", System.Drawing.Color.FromArgb(255, 159, 10), btnClear_Click);
            CreateBtn(88, 80, "«", System.Drawing.Color.FromArgb(165, 165, 165), btnBack_Click);
            CreateBtn(164, 80, "/", System.Drawing.Color.FromArgb(165, 165, 165), operator_Click);
            CreateBtn(240, 80, "*", System.Drawing.Color.FromArgb(165, 165, 165), operator_Click);

            CreateBtn(12, 150, "7", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(88, 150, "8", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(164, 150, "9", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(240, 150, "-", System.Drawing.Color.FromArgb(165, 165, 165), operator_Click);

            CreateBtn(12, 220, "4", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(88, 220, "5", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(164, 220, "6", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(240, 220, "+", System.Drawing.Color.FromArgb(165, 165, 165), operator_Click);

            CreateBtn(12, 290, "1", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(88, 290, "2", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(164, 290, "3", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);
            CreateBtn(240, 290, "=", System.Drawing.Color.FromArgb(255, 159, 10), btnEquals_Click, 70, 110);

            CreateBtn(12, 360, "0", System.Drawing.Color.FromArgb(51, 51, 51), button_Click, 146, 50);
            CreateBtn(164, 360, ".", System.Drawing.Color.FromArgb(51, 51, 51), button_Click);

            // 視窗設定 (現代深色風格)
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(320, 430);
            this.Controls.Add(this.txtDisplay);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CarolKidsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CarolKids Modern Calc";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateBtn(int x, int y, string txt, System.Drawing.Color color, System.EventHandler ev, int w = 70, int h = 60)
        {
            System.Windows.Forms.Button btn = new System.Windows.Forms.Button();
            btn.BackColor = color;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(w, h);
            btn.Text = txt;
            btn.UseVisualStyleBackColor = false;
            btn.Click += ev;
            this.Controls.Add(btn);
        }

        private System.Windows.Forms.TextBox txtDisplay;
    }
}