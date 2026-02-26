using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000031 RID: 49
	public class NetSendAppender : AppenderSkeleton
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000077C4 File Offset: 0x000059C4
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x000077DC File Offset: 0x000059DC
		public string Sender
		{
			get
			{
				return this.m_sender;
			}
			set
			{
				this.m_sender = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x000077E8 File Offset: 0x000059E8
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00007800 File Offset: 0x00005A00
		public string Recipient
		{
			get
			{
				return this.m_recipient;
			}
			set
			{
				this.m_recipient = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000780C File Offset: 0x00005A0C
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00007824 File Offset: 0x00005A24
		public string Server
		{
			get
			{
				return this.m_server;
			}
			set
			{
				this.m_server = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00007830 File Offset: 0x00005A30
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00007848 File Offset: 0x00005A48
		public log4net.Core.SecurityContext SecurityContext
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

		// Token: 0x060001BD RID: 445 RVA: 0x00007854 File Offset: 0x00005A54
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.Recipient == null)
			{
				throw new ArgumentNullException("Recipient", "The required property 'Recipient' was not specified.");
			}
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000078B0 File Offset: 0x00005AB0
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		protected override void Append(LoggingEvent loggingEvent)
		{
			NativeError nativeError = null;
			string text = base.RenderLoggingEvent(loggingEvent);
			using (this.m_securityContext.Impersonate(this))
			{
				int num = NetSendAppender.NetMessageBufferSend(this.Server, this.Recipient, this.Sender, text, text.Length * Marshal.SystemDefaultCharSize);
				if (num != 0)
				{
					nativeError = NativeError.GetError(num);
				}
			}
			if (nativeError != null)
			{
				this.ErrorHandler.Error(string.Concat(new string[]
				{
					nativeError.ToString(),
					" (Params: Server=",
					this.Server,
					", Recipient=",
					this.Recipient,
					", Sender=",
					this.Sender,
					")"
				}));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001BF RID: 447 RVA: 0x000079A8 File Offset: 0x00005BA8
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001C0 RID: 448
		[DllImport("netapi32.dll", SetLastError = true)]
		protected static extern int NetMessageBufferSend([MarshalAs(UnmanagedType.LPWStr)] string serverName, [MarshalAs(UnmanagedType.LPWStr)] string msgName, [MarshalAs(UnmanagedType.LPWStr)] string fromName, [MarshalAs(UnmanagedType.LPWStr)] string buffer, int bufferSize);

		// Token: 0x040000CA RID: 202
		private string m_server;

		// Token: 0x040000CB RID: 203
		private string m_sender;

		// Token: 0x040000CC RID: 204
		private string m_recipient;

		// Token: 0x040000CD RID: 205
		private log4net.Core.SecurityContext m_securityContext;
	}
}
