using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000042 RID: 66
	public class SmtpPickupDirAppender : BufferingAppenderSkeleton
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000A2D0 File Offset: 0x000084D0
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000A2E8 File Offset: 0x000084E8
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000A2F4 File Offset: 0x000084F4
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000A30C File Offset: 0x0000850C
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000A318 File Offset: 0x00008518
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000A330 File Offset: 0x00008530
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000A33C File Offset: 0x0000853C
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000A354 File Offset: 0x00008554
		public string PickupDir
		{
			get
			{
				return this.m_pickupDir;
			}
			set
			{
				this.m_pickupDir = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000A360 File Offset: 0x00008560
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000A378 File Offset: 0x00008578
		public SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000A384 File Offset: 0x00008584
		protected override void SendBuffer(LoggingEvent[] events)
		{
			try
			{
				string text = null;
				StreamWriter streamWriter = null;
				using (this.SecurityContext.Impersonate(this))
				{
					text = Path.Combine(this.m_pickupDir, SystemInfo.NewGuid().ToString("N"));
					streamWriter = File.CreateText(text);
				}
				if (streamWriter == null)
				{
					this.ErrorHandler.Error("Failed to create output file for writing [" + text + "]", null, ErrorCode.FileOpenFailure);
				}
				else
				{
					using (streamWriter)
					{
						streamWriter.WriteLine("To: " + this.m_to);
						streamWriter.WriteLine("From: " + this.m_from);
						streamWriter.WriteLine("Subject: " + this.m_subject);
						streamWriter.WriteLine("");
						string text2 = this.Layout.Header;
						if (text2 != null)
						{
							streamWriter.Write(text2);
						}
						for (int i = 0; i < events.Length; i++)
						{
							base.RenderLoggingEvent(streamWriter, events[i]);
						}
						text2 = this.Layout.Footer;
						if (text2 != null)
						{
							streamWriter.Write(text2);
						}
						streamWriter.WriteLine("");
						streamWriter.WriteLine(".");
					}
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Error occurred while sending e-mail notification.", e);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000A568 File Offset: 0x00008768
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			using (this.SecurityContext.Impersonate(this))
			{
				this.m_pickupDir = SmtpPickupDirAppender.ConvertToFullPath(this.m_pickupDir.Trim());
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000A5E8 File Offset: 0x000087E8
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000A5FC File Offset: 0x000087FC
		protected static string ConvertToFullPath(string path)
		{
			return SystemInfo.ConvertToFullPath(path);
		}

		// Token: 0x04000133 RID: 307
		private string m_to;

		// Token: 0x04000134 RID: 308
		private string m_from;

		// Token: 0x04000135 RID: 309
		private string m_subject;

		// Token: 0x04000136 RID: 310
		private string m_pickupDir;

		// Token: 0x04000137 RID: 311
		private SecurityContext m_securityContext;
	}
}
