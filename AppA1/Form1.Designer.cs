namespace AppA1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTensp = new System.Windows.Forms.TextBox();
            this.txtGiasp = new System.Windows.Forms.TextBox();
            this.btnThemsp = new System.Windows.Forms.Button();
            this.btnDBsp = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(304, 138);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Nhập tên sản phẩm";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(304, 220);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Nhập giá";
            // 
            // txtTensp
            // 
            this.txtTensp.Location = new System.Drawing.Point(438, 138);
            this.txtTensp.Name = "txtTensp";
            this.txtTensp.Size = new System.Drawing.Size(100, 20);
            this.txtTensp.TabIndex = 2;
            // 
            // txtGiasp
            // 
            this.txtGiasp.Location = new System.Drawing.Point(438, 217);
            this.txtGiasp.Name = "txtGiasp";
            this.txtGiasp.Size = new System.Drawing.Size(100, 20);
            this.txtGiasp.TabIndex = 3;
            // 
            // btnThemsp
            // 
            this.btnThemsp.Location = new System.Drawing.Point(183, 306);
            this.btnThemsp.Name = "btnThemsp";
            this.btnThemsp.Size = new System.Drawing.Size(75, 23);
            this.btnThemsp.TabIndex = 4;
            this.btnThemsp.Text = "Thêm";
            this.btnThemsp.UseVisualStyleBackColor = true;
            this.btnThemsp.Click += new System.EventHandler(this.btnThemsp_Click);
            // 
            // btnDBsp
            // 
            this.btnDBsp.Location = new System.Drawing.Point(532, 306);
            this.btnDBsp.Name = "btnDBsp";
            this.btnDBsp.Size = new System.Drawing.Size(75, 23);
            this.btnDBsp.TabIndex = 5;
            this.btnDBsp.Text = "Đồng Bộ";
            this.btnDBsp.UseVisualStyleBackColor = true;
            this.btnDBsp.Click += new System.EventHandler(this.btnDBsp_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(785, 463);
            this.Controls.Add(this.btnDBsp);
            this.Controls.Add(this.btnThemsp);
            this.Controls.Add(this.txtGiasp);
            this.Controls.Add(this.txtTensp);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Name = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDB;
        private System.Windows.Forms.Label txtTen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtNamesp;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTensp;
        private System.Windows.Forms.TextBox txtGiasp;
        private System.Windows.Forms.Button btnThemsp;
        private System.Windows.Forms.Button btnDBsp;
    }
}

