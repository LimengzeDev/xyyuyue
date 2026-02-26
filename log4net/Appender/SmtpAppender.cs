using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x02000040 RID: 64
	public class SmtpAppender : BufferingAppenderSkeleton
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00009E28 File Offset: 0x00008028
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00009E40 File Offset: 0x00008040
		public string To
		{
			get
			{
				return this.m_to;
			}
			set
			{
				this.m_to = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00009E4C File Offset: 0x0000804C
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00009E64 File Offset: 0x00008064
		public string Cc
		{
			get
			{
				return this.m_cc;
			}
			set
			{
				this.m_cc = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00009E70 File Offset: 0x00008070
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00009E88 File Offset: 0x00008088
		public string Bcc
		{
			get
			{
				return this.m_bcc;
			}
			set
			{
				this.m_bcc = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00009E94 File Offset: 0x00008094
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00009EAC File Offset: 0x000080AC
		public string From
		{
			get
			{
				return this.m_from;
			}
			set
			{
				this.m_from = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00009EB8 File Offset: 0x000080B8
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00009ED0 File Offset: 0x000080D0
		public string Subject
		{
			get
			{
				return this.m_subject;
			}
			set
			{
				this.m_subject = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00009EDC File Offset: 0x000080DC
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00009EF4 File Offset: 0x000080F4
		public string SmtpHost
		{
			get
			{
				return this.m_smtpHost;
			}
			set
			{
				this.m_smtpHost = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00009F00 File Offset: 0x00008100
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00009F13 File Offset: 0x00008113
		[Obsolete("Use the BufferingAppenderSkeleton Fix methods")]
		public bool LocationInfo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00009F18 File Offset: 0x00008118
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00009F30 File Offset: 0x00008130
		public SmtpAppender.SmtpAuthentication Authentication
		{
			get
			{
				return this.m_authentication;
			}
			set
			{
				this.m_authentication = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00009F3C File Offset: 0x0000813C
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00009F54 File Offset: 0x00008154
		public string Username
		{
			get
			{
				return this.m_username;
			}
			set
			{
				this.m_username = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009F60 File Offset: 0x00008160
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00009F78 File Offset: 0x00008178
		public string Password
		{
			get
			{
				return this.m_password;
			}
			set
			{
				this.m_password = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00009F84 File Offset: 0x00008184
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00009F9C File Offset: 0x0000819C
		public int Port
		{
			get
			{
				return this.m_port;
			}
			set
			{
				this.m_port = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00009FA8 File Offset: 0x000081A8
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00009FC0 File Offset: 0x000081C0
		public MailPriority Priority
		{
			get
			{
				return this.m_mailPriority;
			}
			set
			{
				this.m_mailPriority = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00009FCC File Offset: 0x000081CC
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00009FE4 File Offset: 0x000081E4
		public bool EnableSsl
		{
			get
			{
				return this.m_enableSsl;
			}
			set
			{
				this.m_enableSsl = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00009FF0 File Offset: 0x000081F0
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000A008 File Offset: 0x00008208
		public string ReplyTo
		{
			get
			{
				return this.m_replyTo;
			}
			set
			{
				this.m_replyTo = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000A014 File Offset: 0x00008214
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000A02C File Offset: 0x0000822C
		public Encoding SubjectEncoding
		{
			get
			{
				return this.m_subjectEncoding;
			}
			set
			{
				this.m_subjectEncoding = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000A038 File Offset: 0x00008238
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000A050 File Offset: 0x00008250
		public Encoding BodyEncoding
		{
			get
			{
				return this.m_bodyEncoding;
			}
			set
			{
				this.m_bodyEncoding = value;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000A05C File Offset: 0x0000825C
		protected override void SendBuffer(LoggingEvent[] events)
		{
			try
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				string text = this.Layout.Header;
				if (text != null)
				{
					stringWriter.Write(text);
				}
				for (int i = 0; i < events.Length; i++)
				{
					base.RenderLoggingEvent(stringWriter, events[i]);
				}
				text = this.Layout.Footer;
				if (text != null)
				{
					stringWriter.Write(text);
				}
				this.SendEmail(stringWriter.ToString());
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Error occurred while sending e-mail notification.", e);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000A110 File Offset: 0x00008310
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000A124 File Offset: 0x00008324
		protected virtual void SendEmail(string messageBody)
		{
			SmtpClient smtpClient = new SmtpClient();
			if (!string.IsNullOrEmpty(this.m_smtpHost))
			{
				smtpClient.Host = this.m_smtpHost;
			}
			smtpClient.Port = this.m_port;
			smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			smtpClient.EnableSsl = this.m_enableSsl;
			if (this.m_authentication == SmtpAppender.SmtpAuthentication.Basic)
			{
				smtpClient.Credentials = new NetworkCredential(this.m_username, this.m_password);
			}
			else if (this.m_authentication == SmtpAppender.SmtpAuthentication.Ntlm)
			{
				smtpClient.Credentials = CredentialCache.DefaultNetworkCredentials;
			}
			using (MailMessage mailMessage = new MailMessage())
			{
				mailMessage.Body = messageBody;
				mailMessage.BodyEncoding = this.m_bodyEncoding;
				mailMessage.From = new MailAddress(this.m_from);
				mailMessage.To.Add(this.m_to);
				if (!string.IsNullOrEmpty(this.m_cc))
				{
					mailMessage.CC.Add(this.m_cc);
				}
				if (!string.IsNullOrEmpty(this.m_bcc))
				{
					mailMessage.Bcc.Add(this.m_bcc);
				}
				if (!string.IsNullOrEmpty(this.m_replyTo))
				{
					mailMessage.ReplyToList.Add(new MailAddress(this.m_replyTo));
				}
				mailMessage.Subject = this.m_subject;
				mailMessage.SubjectEncoding = this.m_subjectEncoding;
				mailMessage.Priority = this.m_mailPriority;
				smtpClient.Send(mailMessage);
			}
		}

		// Token: 0x04000120 RID: 288
		private string m_to;

		// Token: 0x04000121 RID: 289
		private string m_cc;

		// Token: 0x04000122 RID: 290
		private string m_bcc;

		// Token: 0x04000123 RID: 291
		private string m_from;

		// Token: 0x04000124 RID: 292
		private string m_subject;

		// Token: 0x04000125 RID: 293
		private string m_smtpHost;

		// Token: 0x04000126 RID: 294
		private Encoding m_subjectEncoding = Encoding.UTF8;

		// Token: 0x04000127 RID: 295
		private Encoding m_bodyEncoding = Encoding.UTF8;

		// Token: 0x04000128 RID: 296
		private SmtpAppender.SmtpAuthentication m_authentication = SmtpAppender.SmtpAuthentication.None;

		// Token: 0x04000129 RID: 297
		private string m_username;

		// Token: 0x0400012A RID: 298
		private string m_password;

		// Token: 0x0400012B RID: 299
		private int m_port = 25;

		// Token: 0x0400012C RID: 300
		private MailPriority m_mailPriority = MailPriority.Normal;

		// Token: 0x0400012D RID: 301
		private bool m_enableSsl = false;

		// Token: 0x0400012E RID: 302
		private string m_replyTo;

		// Token: 0x02000041 RID: 65
		public enum SmtpAuthentication
		{
			// Token: 0x04000130 RID: 304
			None,
			// Token: 0x04000131 RID: 305
			Basic,
			// Token: 0x04000132 RID: 306
			Ntlm
		}
	}
}
