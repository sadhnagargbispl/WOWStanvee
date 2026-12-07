using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

public partial class Forgot : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Application["WebStatus"] != null && Application["WebStatus"].ToString() == "N")
        {
            Session.Abandon();
            Response.Write("<big><b>" + Application["WebMessage"] + "</b></big>");
            Response.End();
            return;
        }

        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
        Response.Cache.SetNoStore();
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string idNo = ClearInject(TxtUserID.Text);
            string mobile = TxtMobileNo.Text.Trim();

            if (idNo == "")
            {
                ShowAlert("User ID can not be left blank.");
                return;
            }
            if (mobile == "")
            {
                ShowAlert("Mobile No. can not be left blank.");
                return;
            }
            if (!Regex.IsMatch(mobile, @"^\d{10}$"))
            {
                ShowAlert("Invalid Mobile No.");
                return;
            }

            string sql = @"SELECT TOP 1 (MemFirstName + ' ' + MemLastName) AS MemName, IDNo, Passw, EPassw, Email, Mobl
                           FROM m_membermaster WHERE IDNo = @IDNo";
            DataTable dt = SqlHelper.ExecuteDataset(constr, CommandType.Text, sql,
                new SqlParameter("@IDNo", idNo)).Tables[0];

            if (dt.Rows.Count == 0)
            {
                ShowAlert("Invalid User ID.");
                return;
            }

            DataRow mem = dt.Rows[0];
            if (mem["Mobl"].ToString().Trim() != mobile)
            {
                ShowAlert("Mobile No. does not match with registered Mobile No.");
                return;
            }

            DataRow comp = GetCompany();
            string userId = mem["IDNo"].ToString();
            string memName = mem["MemName"].ToString();
            string password = mem["Passw"].ToString();
            string tranPassword = mem["EPassw"].ToString();
            string email = mem["Email"].ToString().Trim();
            string compWeb = comp == null ? "" : comp["WebSite"].ToString();

            bool smsSent = false;
            bool mailSent = false;

            if (comp != null)
            {
                string sms = "Your Forgot Login password is " + password + " and TXN password is " + tranPassword +
                             " of IDNO " + userId + ".For login go to our site " + compWeb +
                             " .Thank you! Regard: Stanvee Team";
                smsSent = SendSMS(comp, mobile, sms);

                if (email != "")
                    mailSent = SendMail(comp, userId, email, memName, password, tranPassword);
            }

            TxtUserID.Text = "";
            TxtMobileNo.Text = "";

            if (smsSent && mailSent)
                ShowAlert("Your Password has been sent on your registered Mobile No. and E-mail ID.", "Login.aspx");
            else if (smsSent)
                ShowAlert("Your Password has been sent on your registered Mobile No.", "Login.aspx");
            else if (mailSent)
                ShowAlert("Your Password has been sent on your registered E-mail ID.", "Login.aspx");
            else
                ShowAlert("Unable to send password right now. Please try again later.");
        }
        catch (Exception)
        {
            ShowAlert("Something went wrong. Please try again later.");
        }
    }

    private DataRow GetCompany()
    {
        DataTable dt = SqlHelper.ExecuteDataset(constr, CommandType.Text,
            "SELECT TOP 1 CompName, CompMail, WebSite, smsUserNm, smPass, smsSenderId, mailHost, mailPass FROM m_companymaster").Tables[0];
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    private bool SendSMS(DataRow comp, string mobile, string sms)
    {
        try
        {
            string url = "http://www.apiconnecto.com/API/SMSHttp.aspx?UserId=" + Uri.EscapeDataString(comp["smsUserNm"].ToString()) +
                         "&pwd=" + Uri.EscapeDataString(comp["smPass"].ToString()) +
                         "&Message=" + Uri.EscapeDataString(sms) +
                         "&Contacts=" + mobile +
                         "&SenderId=" + Uri.EscapeDataString(comp["smsSenderId"].ToString());

            using (WebClient client = new WebClient())
            using (Stream data = client.OpenRead(url))
            using (StreamReader reader = new StreamReader(data))
            {
                reader.ReadToEnd();
            }
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private bool SendMail(DataRow comp, string idNo, string email, string memName, string password, string ePassword)
    {
        try
        {
            string compWeb = HttpUtility.HtmlEncode(comp["WebSite"].ToString());
            string compName = HttpUtility.HtmlEncode(comp["CompName"].ToString());

            string body =
                "<table style=\"margin:0; padding:10px; font-size:12px; font-family:Verdana, Arial, Helvetica, sans-serif; line-height:23px; text-align:justify; width:100%\">" +
                "<tr><td>" +
                "<span style=\"color:#0099CC; font-weight:bold;\"><h2>Dear " + HttpUtility.HtmlEncode(memName) + ",</h2></span><br />" +
                "Your username and password are found below : <br />" +
                "<span style=\"color:#0099FF; font-weight:bold;\">Password Information</span><br />" +
                "<strong>Login ID: " + HttpUtility.HtmlEncode(idNo) + "</strong><br />" +
                "<strong>Password: " + HttpUtility.HtmlEncode(password) + "</strong><br />" +
                "<strong>Trans. Password: " + HttpUtility.HtmlEncode(ePassword) + "</strong><br />" +
                "You may login to the Member Center at: <a href=\"" + compWeb + "\" target=\"_blank\" style=\"color:#0000FF; text-decoration:underline;\">" + compWeb + "</a><br /><br />" +
                "<span style=\"color:#0099FF; font-weight:bold;\">Regards,</span><br />" +
                "<a href=\"" + compWeb + "\" target=\"_blank\" style=\"color:#0000FF; text-decoration:underline;\">" + compName + "</a><br /><br />" +
                "</td></tr></table>";

            using (MailMessage msg = new MailMessage(new MailAddress(comp["CompMail"].ToString()), new MailAddress(email)))
            {
                msg.Subject = "Forgot Password";
                msg.Body = body;
                msg.IsBodyHtml = true;

                // Titan (smtp.titan.email) accepts only TLS 1.2+
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                using (SmtpClient smtp = new SmtpClient(comp["mailHost"].ToString().Trim()))
                {
                    smtp.Port = 587;
                    smtp.EnableSsl = true;
                    smtp.UseDefaultCredentials = false;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.Credentials = new NetworkCredential(comp["CompMail"].ToString().Trim(), comp["mailPass"].ToString());
                    smtp.Send(msg);
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            string pass = comp["mailPass"] == DBNull.Value ? null : comp["mailPass"].ToString();
            LogMailError(new Exception("Host=[" + comp["mailHost"] + "] User=[" + comp["CompMail"] + "] PassLength=" +
                (pass == null ? "NULL" : pass.Length.ToString()), ex));
            return false;
        }
    }

    private void LogMailError(Exception ex)
    {
        try
        {
            Directory.CreateDirectory(Server.MapPath("~/App_Data"));
            string path = Server.MapPath("~/App_Data/MailError.log");
            File.AppendAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  Forgot: " + ex + Environment.NewLine + Environment.NewLine);
        }
        catch { }
    }

    private void ShowAlert(string message, string redirectUrl = null)
    {
        string js = "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');";
        if (!string.IsNullOrEmpty(redirectUrl))
            js += "location.replace('" + redirectUrl + "');";
        ScriptManager.RegisterStartupScript(this, GetType(), "ForgotAlert", js, true);
    }

    private string ClearInject(string str)
    {
        return str.Replace(";", "").Replace("'", "").Replace("=", "").Trim();
    }
}
