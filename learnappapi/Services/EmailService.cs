using System.Net;
using System.Net.Mail;

namespace learnappapi.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        private async Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody)
        {
            try
            {
                var host = _config["Smtp:Host"]!;
                var port = int.Parse(_config["Smtp:Port"]!);
                var username = _config["Smtp:Username"]!;
                var password = _config["Smtp:Password"]!;
                var fromEmail = _config["Smtp:FromEmail"]!;
                var fromName = _config["Smtp:FromName"]!;

                using var client = new SmtpClient(host, port)
                {
                    Credentials = new NetworkCredential(username, password),
                    EnableSsl = true // Always true for Gmail and most providers
                };

                var message = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                message.To.Add(new MailAddress(toEmail, toName));

                await client.SendMailAsync(message);
                _logger.LogInformation("Email sent to {Email}: {Subject}", toEmail, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                // Do not throw — email failure should not break the main flow
            }
        }

        public async Task SendOtpEmailAsync(string email, string name, string otp)
        {
            var subject = "Your InternConnect Verification Code";
            var body = $@"
<!DOCTYPE html>
<html>
<body style='margin:0;padding:0;background:#f0f4f8;font-family:Inter,Arial,sans-serif;'>
  <div style='max-width:560px;margin:40px auto;background:#0D1B2A;border-radius:20px;overflow:hidden;'>
    <div style='background:linear-gradient(135deg,#1B2A3B,#0D1B2A);padding:40px 40px 30px;text-align:center;'>
      <div style='display:inline-block;background:#4A90D9;border-radius:12px;padding:12px 20px;margin-bottom:16px;'>
        <span style='color:#fff;font-size:22px;font-weight:700;letter-spacing:1px;'>InternConnect</span>
      </div>
      <h2 style='color:#fff;margin:0;font-size:22px;font-weight:600;'>Email Verification</h2>
    </div>
    <div style='padding:36px 40px;'>
      <p style='color:#a0b4c8;margin:0 0 16px;font-size:15px;'>Hi <strong style='color:#fff;'>{name}</strong>,</p>
      <p style='color:#a0b4c8;margin:0 0 28px;font-size:15px;line-height:1.6;'>
        Use the code below to verify your email address. This code expires in <strong style='color:#4A90D9;'>10 minutes</strong>.
      </p>
      <div style='background:#1B2A3B;border:2px solid #4A90D9;border-radius:16px;padding:28px;text-align:center;margin-bottom:28px;'>
        <span style='font-size:48px;font-weight:800;letter-spacing:12px;color:#4A90D9;'>{otp}</span>
      </div>
      <p style='color:#6b7f93;font-size:13px;text-align:center;margin:0;'>
        If you didn't create an InternConnect account, you can safely ignore this email.
      </p>
    </div>
  </div>
</body>
</html>";
            await SendEmailAsync(email, name, subject, body);
        }

        public async Task SendAcceptanceEmailAsync(string email, string name, string internshipTitle)
        {
            var subject = $"🎉 Congratulations! You've Been Accepted — {internshipTitle}";
            var body = $@"
<!DOCTYPE html>
<html>
<body style='margin:0;padding:0;background:#f0f4f8;font-family:Inter,Arial,sans-serif;'>
  <div style='max-width:560px;margin:40px auto;background:#0D1B2A;border-radius:20px;overflow:hidden;'>
    <div style='background:linear-gradient(135deg,#1a3a2a,#0D1B2A);padding:40px 40px 30px;text-align:center;'>
      <div style='font-size:48px;margin-bottom:12px;'>🎉</div>
      <h2 style='color:#27AE60;margin:0;font-size:24px;font-weight:700;'>Application Accepted!</h2>
    </div>
    <div style='padding:36px 40px;'>
      <p style='color:#a0b4c8;margin:0 0 16px;font-size:15px;'>Hi <strong style='color:#fff;'>{name}</strong>,</p>
      <p style='color:#a0b4c8;margin:0 0 20px;font-size:15px;line-height:1.6;'>
        We are thrilled to inform you that your application for:
      </p>
      <div style='background:#1B2A3B;border-left:4px solid #27AE60;border-radius:8px;padding:16px 20px;margin-bottom:24px;'>
        <strong style='color:#27AE60;font-size:17px;'>{internshipTitle}</strong>
      </div>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        has been <strong style='color:#27AE60;'>ACCEPTED</strong>! 🚀
      </p>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        Please log in to the InternConnect portal to view study materials and begin your internship journey.
      </p>
      <p style='color:#6b7f93;font-size:13px;margin:0;'>Best regards,<br/>The InternConnect Team</p>
    </div>
  </div>
</body>
</html>";
            await SendEmailAsync(email, name, subject, body);
        }

        public async Task SendRejectionEmailAsync(string email, string name, string internshipTitle)
        {
            var subject = $"Update on Your Application — {internshipTitle}";
            var body = $@"
<!DOCTYPE html>
<html>
<body style='margin:0;padding:0;background:#f0f4f8;font-family:Inter,Arial,sans-serif;'>
  <div style='max-width:560px;margin:40px auto;background:#0D1B2A;border-radius:20px;overflow:hidden;'>
    <div style='background:linear-gradient(135deg,#2a1a1a,#0D1B2A);padding:40px 40px 30px;text-align:center;'>
      <h2 style='color:#E74C3C;margin:0;font-size:22px;font-weight:600;'>Application Update</h2>
    </div>
    <div style='padding:36px 40px;'>
      <p style='color:#a0b4c8;margin:0 0 16px;font-size:15px;'>Hi <strong style='color:#fff;'>{name}</strong>,</p>
      <p style='color:#a0b4c8;margin:0 0 20px;font-size:15px;line-height:1.6;'>
        Thank you for applying for <strong style='color:#fff;'>{internshipTitle}</strong>.
      </p>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        After careful review, we regret to inform you that your application has not been selected at this time. 
        We encourage you to continue building your skills and apply for other internships that match your profile.
      </p>
      <p style='color:#6b7f93;font-size:13px;margin:0;'>Best regards,<br/>The InternConnect Team</p>
    </div>
  </div>
</body>
</html>";
            await SendEmailAsync(email, name, subject, body);
        }

        public async Task SendCertificateEmailAsync(string email, string name, string internshipTitle, string certUrl)
        {
            var subject = $"🏆 Your Internship Certificate is Ready — {internshipTitle}";
            var body = $@"
<!DOCTYPE html>
<html>
<body style='margin:0;padding:0;background:#f0f4f8;font-family:Inter,Arial,sans-serif;'>
  <div style='max-width:560px;margin:40px auto;background:#0D1B2A;border-radius:20px;overflow:hidden;'>
    <div style='background:linear-gradient(135deg,#1B2A3B,#0D1B2A);padding:40px 40px 30px;text-align:center;'>
      <div style='font-size:48px;margin-bottom:12px;'>🏆</div>
      <h2 style='color:#4A90D9;margin:0;font-size:24px;font-weight:700;'>Certificate Ready!</h2>
    </div>
    <div style='padding:36px 40px;'>
      <p style='color:#a0b4c8;margin:0 0 16px;font-size:15px;'>Hi <strong style='color:#fff;'>{name}</strong>,</p>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        Congratulations on successfully completing <strong style='color:#fff;'>{internshipTitle}</strong>! 
        Your certificate of completion is now ready.
      </p>
      <div style='text-align:center;margin-bottom:24px;'>
        <a href='{certUrl}' style='display:inline-block;background:#4A90D9;color:#fff;text-decoration:none;padding:14px 32px;border-radius:10px;font-weight:600;font-size:15px;'>Download Certificate</a>
      </div>
      <p style='color:#6b7f93;font-size:13px;margin:0;'>Best regards,<br/>The InternConnect Team</p>
    </div>
  </div>
</body>
</html>";
            await SendEmailAsync(email, name, subject, body);
        }

        public async Task SendApplicationConfirmationToStudentAsync(string email, string name, string internshipTitle)
        {
            var subject = $"✅ Application Submitted Successfully — {internshipTitle}";
            var body = $@"
<!DOCTYPE html>
<html>
<body style='margin:0;padding:0;background:#f0f4f8;font-family:Inter,Arial,sans-serif;'>
  <div style='max-width:560px;margin:40px auto;background:#0D1B2A;border-radius:20px;overflow:hidden;'>
    <div style='background:linear-gradient(135deg,#1B2A3B,#0D1B2A);padding:40px 40px 30px;text-align:center;'>
      <div style='font-size:48px;margin-bottom:12px;'>✅</div>
      <h2 style='color:#4A90D9;margin:0;font-size:24px;font-weight:700;'>Application Received!</h2>
    </div>
    <div style='padding:36px 40px;'>
      <p style='color:#a0b4c8;margin:0 0 16px;font-size:15px;'>Hi <strong style='color:#fff;'>{name}</strong>,</p>
      <p style='color:#a0b4c8;margin:0 0 20px;font-size:15px;line-height:1.6;'>
        Thank you for applying for the <strong style='color:#fff;'>{internshipTitle}</strong> internship!
      </p>
      <div style='background:#1B2A3B;border-left:4px solid #4A90D9;border-radius:8px;padding:16px 20px;margin-bottom:24px;'>
        <p style='color:#a0b4c8;margin:0;font-size:15px;'>Your application has been successfully submitted and is now under review by our admin team.</p>
      </div>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        You will receive another email notification as soon as a decision is made on your application. In the meantime, keep building your skills!
      </p>
      <p style='color:#6b7f93;font-size:13px;margin:0;'>Best regards,<br/>The InternConnect Team</p>
    </div>
  </div>
</body>
</html>";
            await SendEmailAsync(email, name, subject, body);
        }

        public async Task SendApplicationNotificationToAdminAsync(string studentName, string studentEmail, string internshipTitle, string studentCollege, string studentDepartment)
        {
            var subject = $"📋 New Application Received — {internshipTitle}";
            var adminEmail = _config["Smtp:AdminEmail"]!;
            var adminName = _config["Smtp:AdminName"]!;
            var body = $@"
<!DOCTYPE html>
<html>
<body style='margin:0;padding:0;background:#f0f4f8;font-family:Inter,Arial,sans-serif;'>
  <div style='max-width:560px;margin:40px auto;background:#0D1B2A;border-radius:20px;overflow:hidden;'>
    <div style='background:linear-gradient(135deg,#1B2A3B,#0D1B2A);padding:40px 40px 30px;text-align:center;'>
      <div style='font-size:48px;margin-bottom:12px;'>📋</div>
      <h2 style='color:#4A90D9;margin:0;font-size:24px;font-weight:700;'>New Application Alert</h2>
    </div>
    <div style='padding:36px 40px;'>
      <p style='color:#a0b4c8;margin:0 0 16px;font-size:15px;'>Hi <strong style='color:#fff;'>{adminName}</strong>,</p>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        A new application has been submitted for <strong style='color:#fff;'>{internshipTitle}</strong>.
      </p>
      <div style='background:#1B2A3B;border-radius:8px;padding:20px;margin-bottom:24px;'>
        <p style='color:#4A90D9;font-size:14px;font-weight:600;margin:0 0 12px;'>Student Details:</p>
        <p style='color:#a0b4c8;margin:0 0 8px;font-size:14px;'><strong>Name:</strong> {studentName}</p>
        <p style='color:#a0b4c8;margin:0 0 8px;font-size:14px;'><strong>Email:</strong> {studentEmail}</p>
        <p style='color:#a0b4c8;margin:0 0 8px;font-size:14px;'><strong>College:</strong> {studentCollege}</p>
        <p style='color:#a0b4c8;margin:0 0;font-size:14px;'><strong>Department:</strong> {studentDepartment}</p>
      </div>
      <p style='color:#a0b4c8;margin:0 0 24px;font-size:15px;line-height:1.6;'>
        Please review this application on the admin dashboard and take appropriate action (Accept/Reject).
      </p>
      <p style='color:#6b7f93;font-size:13px;margin:0;'>Best regards,<br/>The InternConnect System</p>
    </div>
  </div>
</body>
</html>";
            await SendEmailAsync(adminEmail, adminName, subject, body);
        }
    }
}