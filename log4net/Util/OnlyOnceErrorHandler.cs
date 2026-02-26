using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000104 RID: 260
	public class OnlyOnceErrorHandler : IErrorHandler
	{
		// Token: 0x06000771 RID: 1905 RVA: 0x0001D933 File Offset: 0x0001BB33
		public OnlyOnceErrorHandler()
		{
			this.m_prefix = "";
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001D965 File Offset: 0x0001BB65
		public OnlyOnceErrorHandler(string prefix)
		{
			this.m_prefix = prefix;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001D993 File Offset: 0x0001BB93
		public void Reset()
		{
			this.m_enabledDate = DateTime.MinValue;
			this.m_errorCode = ErrorCode.GenericFailure;
			this.m_exception = null;
			this.m_message = null;
			this.m_firstTime = true;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001D9C0 File Offset: 0x0001BBC0
		public void Error(string message, Exception e, ErrorCode errorCode)
		{
			if (this.m_firstTime)
			{
				this.FirstError(message, e, errorCode);
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0001D9E8 File Offset: 0x0001BBE8
		public virtual void FirstError(string message, Exception e, ErrorCode errorCode)
		{
			this.m_enabledDate = DateTime.Now;
			this.m_errorCode = errorCode;
			this.m_exception = e;
			this.m_message = message;
			this.m_firstTime = false;
			if (LogLog.InternalDebugging && !LogLog.QuietMode)
			{
				LogLog.Error(OnlyOnceErrorHandler.declaringType, string.Concat(new string[]
				{
					"[",
					this.m_prefix,
					"] ErrorCode: ",
					errorCode.ToString(),
					". ",
					message
				}), e);
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0001DA7E File Offset: 0x0001BC7E
		public void Error(string message, Exception e)
		{
			this.Error(message, e, ErrorCode.GenericFailure);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0001DA8B File Offset: 0x0001BC8B
		public void Error(string message)
		{
			this.Error(message, null, ErrorCode.GenericFailure);
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0001DA98 File Offset: 0x0001BC98
		public bool IsEnabled
		{
			get
			{
				return this.m_firstTime;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0001DAB0 File Offset: 0x0001BCB0
		public DateTime EnabledDate
		{
			get
			{
				return this.m_enabledDate;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0001DAC8 File Offset: 0x0001BCC8
		public string ErrorMessage
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x0001DAE0 File Offset: 0x0001BCE0
		public Exception Exception
		{
			get
			{
				return this.m_exception;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0001DAF8 File Offset: 0x0001BCF8
		public ErrorCode ErrorCode
		{
			get
			{
				return this.m_errorCode;
			}
		}

		// Token: 0x040002C8 RID: 712
		private DateTime m_enabledDate;

		// Token: 0x040002C9 RID: 713
		private bool m_firstTime = true;

		// Token: 0x040002CA RID: 714
		private string m_message = null;

		// Token: 0x040002CB RID: 715
		private Exception m_exception = null;

		// Token: 0x040002CC RID: 716
		private ErrorCode m_errorCode = ErrorCode.GenericFailure;

		// Token: 0x040002CD RID: 717
		private readonly string m_prefix;

		// Token: 0x040002CE RID: 718
		private static readonly Type declaringType = typeof(OnlyOnceErrorHandler);
	}
}
