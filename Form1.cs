using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace BTCN_LTMCB
{
    public partial class Form1 : Form
    {
        private readonly List<string> _attachmentPaths = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                ofd.Multiselect = true;
                ofd.Filter = "Tất cả tệp (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string filePath in ofd.FileNames)
                    {
                        if (!_attachmentPaths.Contains(filePath))
                        {
                            _attachmentPaths.Add(filePath);
                            lstAttachments.Items.Add(Path.GetFileName(filePath));
                        }
                    }
                }
            }
        }

        private void btnRemoveAttach_Click(object sender, EventArgs e)
        {
            int index = lstAttachments.SelectedIndex;
            if (index >= 0)
            {
                _attachmentPaths.RemoveAt(index);
                lstAttachments.Items.RemoveAt(index);
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Replace(" ", "").Trim();
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = rtbBody.Text;

            if (string.IsNullOrEmpty(fromEmail) ||
                string.IsNullOrEmpty(appPassword) ||
                string.IsNullOrEmpty(toEmail) ||
                string.IsNullOrEmpty(subject))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Gmail gửi, App Password, Email nhận và Tiêu đề.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            lblStatus.ForeColor = Color.DarkBlue;
            lblStatus.Text = "Trạng thái: Đang gửi email...";

            try
            {
                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress(fromEmail);
                    message.To.Add(toEmail);

                    // Đảm bảo hiển thị đúng tiếng Việt có dấu cho tiêu đề, nội dung và header
                    message.Subject = subject;
                    message.SubjectEncoding = Encoding.UTF8;
                    message.Body = body;
                    message.BodyEncoding = Encoding.UTF8;
                    message.HeadersEncoding = Encoding.UTF8;
                    message.IsBodyHtml = false;

                    // Đính kèm tệp và hỗ trợ tên tệp có dấu tiếng Việt
                    foreach (string filePath in _attachmentPaths)
                    {
                        if (File.Exists(filePath))
                        {
                            Attachment attachment = new Attachment(filePath);
                            attachment.Name = Path.GetFileName(filePath);
                            attachment.NameEncoding = Encoding.UTF8;
                            message.Attachments.Add(attachment);
                        }
                    }

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.EnableSsl = true; // Kích hoạt STARTTLS
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(fromEmail, appPassword);

                        await smtp.SendMailAsync(message);
                    }
                }

                lblStatus.ForeColor = Color.ForestGreen;
                lblStatus.Text = "Trạng thái: Đã gửi email thành công!";
                MessageBox.Show("Gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Crimson;
                lblStatus.Text = "Trạng thái: Gửi thất bại.";
                MessageBox.Show("Lỗi khi gửi email:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }
    }
}