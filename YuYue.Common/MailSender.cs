using System;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace YuYue.Common
{
	// Token: 0x02000016 RID: 22
	public class MailSender
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00005F40 File Offset: 0x00004140
		public static bool Send(string server, int port, string sender, string pwd, string displayName, string to, string subject, string body, bool isSsl = false, bool isBodyHtml = true, params string[] files)
		{
			Encoding encoding = Encoding.UTF8;
			MailMessage message = new MailMessage(sender, to);
			MailAddress mailAddress = new MailAddress(sender, displayName, encoding);
			message.From = mailAddress;
			message.Subject = subject;
			message.Body = body;
			message.SubjectEncoding = encoding;
			message.BodyEncoding = encoding;
			message.IsBodyHtml = isBodyHtml;
			message.Priority = MailPriority.Normal;
			message.Attachments.Clear();
			if (files != null && files.Length != 0)
			{
				for (int i = 0; i < files.Length; i++)
				{
					Attachment attach = new Attachment(files[i]);
					message.Attachments.Add(attach);
				}
			}
			SmtpClient smtpClient = new SmtpClient();
			smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			smtpClient.Host = server;
			smtpClient.Port = port;
			smtpClient.Credentials = new NetworkCredential(sender, pwd);
			smtpClient.EnableSsl = isSsl;
			bool result;
			try
			{
				smtpClient.Send(message);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00006030 File Offset: 0x00004230
		public static bool Send(string to, string subject, string body, params string[] files)
		{
			return MailSender.Send("smtp.exmail.qq.com", 587, "service@jxncxy.com", "Abwgowcpqzcqechj1", "学云课后服务", to, subject, body, true, true, files);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00006064 File Offset: 0x00004264
		public static bool SendForQQ(string server, int port, string sender, string pwd, string displayName, string to, string subject, string body, bool isBodyHtml = true, params string[] files)
		{
			SmtpClient smtpClient = new SmtpClient();
			smtpClient.EnableSsl = true;
			smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			smtpClient.Host = server;
			smtpClient.Port = port;
			smtpClient.Credentials = new NetworkCredential(sender, pwd);
			MailMessage mailMessage = new MailMessage(sender, to);
			MailAddress mailSender = new MailAddress(sender, displayName, Encoding.UTF8);
			mailMessage.From = mailSender;
			mailMessage.Subject = subject;
			mailMessage.Body = body;
			mailMessage.BodyEncoding = Encoding.UTF8;
			mailMessage.IsBodyHtml = isBodyHtml;
			mailMessage.Priority = MailPriority.Normal;
			mailMessage.Attachments.Clear();
			if (files != null && files.Length != 0)
			{
				for (int i = 0; i < files.Length; i++)
				{
					Attachment attach = new Attachment(files[i]);
					mailMessage.Attachments.Add(attach);
				}
			}
			bool result;
			try
			{
				smtpClient.Send(mailMessage);
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006168 File Offset: 0x00004368
		public static bool SendForQQ(string to, string subject, string body, params string[] files)
		{
			return MailSender.SendForQQ("smtp.exmail.qq.com", 587, "service@jxncxy.com", "Abwgowcpqzcqechj1", "学云课后服务", to, subject, body, true, files);
		}
	}
}
