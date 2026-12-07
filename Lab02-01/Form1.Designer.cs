namespace Lab02_01
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoa;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private ListBox lstLichSu;


        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoa = new Button();
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            lstLichSu = new ListBox();
            lblKetQua = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(238, 54);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "So Thu 1 :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(238, 103);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 1;
            label2.Text = "So Thu 2 :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(238, 203);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "Ket Qua :";
            // 
            // label4
            // 
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(238, 240);
            label5.Name = "label5";
            label5.Size = new Size(107, 15);
            label5.TabIndex = 4;
            label5.Text = "Lich Su Tinh Toan :";
            // 
            // btnCong
            // 
            btnCong.Location = new Point(238, 150);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(75, 23);
            btnCong.TabIndex = 5;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnCong_Click;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(319, 150);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(75, 23);
            btnTru.TabIndex = 6;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_Click;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(400, 150);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(75, 23);
            btnNhan.TabIndex = 7;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_Click;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(481, 150);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(75, 23);
            btnChia.TabIndex = 8;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(463, 199);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(93, 23);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xoa Lich Su";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(303, 54);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(253, 23);
            txtSo1.TabIndex = 10;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(303, 103);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(253, 23);
            txtSo2.TabIndex = 11;
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(238, 267);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(318, 139);
            lstLichSu.TabIndex = 13;
            lstLichSu.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(303, 203);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(22, 15);
            lblKetQua.TabIndex = 2;
            lblKetQua.Text = "---";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstLichSu);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(btnXoa);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblKetQua);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion


        private Label lblKetQua;
    }
}
