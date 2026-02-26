using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000029 RID: 41
	public class ForwardingAppender : AppenderSkeleton, IAppenderAttachable
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00006E38 File Offset: 0x00005038
		protected override void OnClose()
		{
			lock (this)
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006E94 File Offset: 0x00005094
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006EC0 File Offset: 0x000050C0
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvents);
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006EEC File Offset: 0x000050EC
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			lock (this)
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00006F70 File Offset: 0x00005170
		public virtual AppenderCollection Appenders
		{
			get
			{
				AppenderCollection result;
				lock (this)
				{
					if (this.m_appenderAttachedImpl == null)
					{
						result = AppenderCollection.EmptyCollection;
					}
					else
					{
						result = this.m_appenderAttachedImpl.Appenders;
					}
				}
				return result;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006FD8 File Offset: 0x000051D8
		public virtual IAppender GetAppender(string name)
		{
			IAppender result;
			lock (this)
			{
				if (this.m_appenderAttachedImpl == null || name == null)
				{
					result = null;
				}
				else
				{
					result = this.m_appenderAttachedImpl.GetAppender(name);
				}
			}
			return result;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007040 File Offset: 0x00005240
		public virtual void RemoveAllAppenders()
		{
			lock (this)
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000070A4 File Offset: 0x000052A4
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			lock (this)
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			return null;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007110 File Offset: 0x00005310
		public virtual IAppender RemoveAppender(string name)
		{
			lock (this)
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			return null;
		}

		// Token: 0x04000098 RID: 152
		private AppenderAttachedImpl m_appenderAttachedImpl;
	}
}
