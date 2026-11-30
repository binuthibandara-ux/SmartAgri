
using System;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Configuration;

namespace Business
{
    public class EmailService
    {
        public bool SendOfficerRegistrationEmail(
            string officerName,
            string employeeNumber,
            string username,
            string email,
            string temporaryPassword,
            string officeName,
            string district,
            string designation,
            out string errorMessage)
        {
            errorMessage = "";

            try
            {
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12;

                string senderEmail =
                    ConfigurationManager.AppSettings["EmailAddress"];

                string senderPassword =
                    ConfigurationManager.AppSettings["EmailPassword"];

                if (string.IsNullOrWhiteSpace(senderEmail))
                {
                    errorMessage = "EmailAddress is missing in Web.config.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(senderPassword))
                {
                    errorMessage = "EmailPassword is missing in Web.config.";
                    return false;
                }

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(
                        senderEmail, "SmartAgri Administration");

                    mail.To.Add(email);

                    mail.Subject =
                        "Welcome to SmartAgri - Officer Account Registration";

                    mail.IsBodyHtml = true;

                    string safeName = HttpUtility.HtmlEncode(officerName);
                    string safeEmployeeNumber =
                        HttpUtility.HtmlEncode(employeeNumber);
                    string safeUsername =
                        HttpUtility.HtmlEncode(username);
                    string safeEmail =
                        HttpUtility.HtmlEncode(email);
                    string safePassword =
                        HttpUtility.HtmlEncode(temporaryPassword);
                    string safeOffice =
                        HttpUtility.HtmlEncode(officeName);
                    string safeDistrict =
                        HttpUtility.HtmlEncode(district);
                    string safeDesignation =
                        HttpUtility.HtmlEncode(designation);

                    mail.Body = @"
<html>
<body style='font-family:Arial,sans-serif;
             background-color:#f4f7f4;
             padding:25px;'>

    <div style='max-width:650px;
                margin:auto;
                background:#ffffff;
                border-radius:10px;
                overflow:hidden;'>

        <div style='background:#164d32;
                    color:white;
                    padding:25px;
                    text-align:center;'>

            <h1>SmartAgri</h1>
            <p>Agricultural Management System</p>
        </div>

        <div style='padding:30px;'>

            <h2 style='color:#164d32;'>
                Welcome to SmartAgri!
            </h2>

            <p>Dear " + safeName + @",</p>

            <p>
                Your Agricultural Officer account has been
                successfully created by the SmartAgri
                Administration.
            </p>

            <h3 style='color:#164d32;'>Registration Details</h3>

            <table style='width:100%;border-collapse:collapse;'>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        Full Name
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeName + @"
                    </td>
                </tr>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        Employee Number
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeEmployeeNumber + @"
                    </td>
                </tr>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        Username
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeUsername + @"
                    </td>
                </tr>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        Email
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeEmail + @"
                    </td>
                </tr>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        Office Name
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeOffice + @"
                    </td>
                </tr>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        District
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeDistrict + @"
                    </td>
                </tr>

                <tr>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        Designation
                    </td>
                    <td style='padding:10px;border:1px solid #ddd;'>
                        " + safeDesignation + @"
                    </td>
                </tr>

            </table>

            <div style='background:#f0f7f1;
                        padding:20px;
                        margin-top:25px;
                        border-radius:8px;'>

                <h3 style='color:#164d32;'>
                    Your Login Credentials
                </h3>

                <p><strong>Username:</strong> " + safeUsername + @"</p>

                <p><strong>Temporary Password:</strong> " +
                    safePassword + @"</p>

            </div>

            <p style='margin-top:20px;'>
                Please keep your login credentials confidential.
                After your first login, change your temporary
                password to a new secure password.
            </p>

            <p>
                Thank you for joining SmartAgri.
            </p>

            <p>
                Best regards,<br/>
                <strong>SmartAgri Administration</strong>
            </p>

        </div>
    </div>

</body>
</html>";

                    using (SmtpClient smtp =
                        new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.EnableSsl = true;

                        smtp.Credentials = new NetworkCredential(
                            senderEmail, senderPassword);

                        smtp.Send(mail);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
