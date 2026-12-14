namespace BTCN_LTMCB
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPass;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.Label lblBody;
        private System.Windows.Forms.RichTextBox rtbBody;
        private System.Windows.Forms.Label lblAttach;
        private System.Windows.Forms.Button btnAttach;
        private System.Windows.Forms.Button btnRemoveAttach;
        private System.Windows.Forms.ListBox lstAttachments;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSend;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFrom = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPass = new System.Windows.Forms.CheckBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.lblBody = new System.Windows.Forms.Label();
            this.rtbBody = new System.Windows.Forms.RichTextBox();
            this.lblAttach = new System.Windows.Forms.Label();
            this.btnAttach = new System.Windows.Forms.Button();
            this.btnRemoveAttach = new System.Windows.Forms.Button();
            this.lstAttachments = new System.Windows.Forms.ListBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSend = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblFrom & txtFrom
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(20, 20);
            this.lblFrom.Text = "Gmail gửi:";

            this.txtFrom.Location = new System.Drawing.Point(135, 17);
            this.txtFrom.Size = new System.Drawing.Size(420, 23);

            // lblPassword, txtPassword & chkShowPass
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 55);
            this.lblPassword.Text = "App Password:";

            this.txtPassword.Location = new System.Drawing.Point(135, 52);
            this.txtPassword.Size = new System.Drawing.Size(305, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            this.chkShowPass.AutoSize = true;
            this.chkShowPass.Location = new System.Drawing.Point(450, 54);
            this.chkShowPass.Text = "Hiện mật khẩu";
            this.chkShowPass.CheckedChanged += new System.EventHandler(this.chkShowPass_CheckedChanged);

            // lblTo & txtTo
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(20, 90);
            this.lblTo.Text = "Email nhận:";

            this.txtTo.Location = new System.Drawing.Point(135, 87);
            this.txtTo.Size = new System.Drawing.Size(420, 23);

            // lblSubject & txtSubject
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(20, 125);
            this.lblSubject.Text = "Tiêu đề:";

            this.txtSubject.Location = new System.Drawing.Point(135, 122);
            this.txtSubject.Size = new System.Drawing.Size(420, 23);

            // lblBody & rtbBody
            this.lblBody.AutoSize = true;
            this.lblBody.Location = new System.Drawing.Point(20, 160);
            this.lblBody.Text = "Nội dung (hỗ trợ tiếng Việt):";

            this.rtbBody.Location = new System.Drawing.Point(20, 183);
            this.rtbBody.Size = new System.Drawing.Size(535, 160);

            // Attachments
            this.lblAttach.AutoSize = true;
            this.lblAttach.Location = new System.Drawing.Point(20, 358);
            this.lblAttach.Text = "Tệp đính kèm:";

            this.btnAttach.Location = new System.Drawing.Point(135, 352);
            this.btnAttach.Size = new System.Drawing.Size(130, 28);
            this.btnAttach.Text = "Chọn tệp...";
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);

            this.btnRemoveAttach.Location = new System.Drawing.Point(275, 352);
            this.btnRemoveAttach.Size = new System.Drawing.Size(120, 28);
            this.btnRemoveAttach.Text = "Xóa tệp đã chọn";
            this.btnRemoveAttach.Click += new System.EventHandler(this.btnRemoveAttach_Click);

            this.lstAttachments.Location = new System.Drawing.Point(20, 388);
            this.lstAttachments.Size = new System.Drawing.Size(535, 94);

            // Status & Send button
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(20, 505);
            this.lblStatus.Text = "Trạng thái: Sẵn sàng";

            this.btnSend.BackColor = System.Drawing.Color.FromArgb(26, 115, 232);
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(415, 495);
            this.btnSend.Size = new System.Drawing.Size(140, 38);
            this.btnSend.Text = "Gửi Email";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(575, 550);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.txtFrom);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPass);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.txtSubject);
            this.Controls.Add(this.lblBody);
            this.Controls.Add(this.rtbBody);
            this.Controls.Add(this.lblAttach);
            this.Controls.Add(this.btnAttach);
            this.Controls.Add(this.btnRemoveAttach);
            this.Controls.Add(this.lstAttachments);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSend);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chương trình Gửi Email (Gmail SMTP)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}