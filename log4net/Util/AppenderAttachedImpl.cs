using System;
using log4net.Appender;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000ED RID: 237
	public class AppenderAttachedImpl : IAppenderAttachable
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x0001AB68 File Offset: 0x00018D68
		public int AppendLoopOnAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			int result;
			if (this.m_appenderList == null)
			{
				result = 0;
			}
			else
			{
				if (this.m_appenderArray == null)
				{
					this.m_appenderArray = this.m_appenderList.ToArray();
				}
				foreach (IAppender appender in this.m_appenderArray)
				{
					try
					{
						appender.DoAppend(loggingEvent);
					}
					catch (Exception exception)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to append to appender [" + appender.Name + "]", exception);
					}
				}
				result = this.m_appenderList.Count;
			}
			return result;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001AC44 File Offset: 0x00018E44
		public int AppendLoopOnAppenders(LoggingEvent[] loggingEvents)
		{
			if (loggingEvents == null)
			{
				throw new ArgumentNullException("loggingEvents");
			}
			if (loggingEvents.Length == 0)
			{
				throw new ArgumentException("loggingEvents array must not be empty", "loggingEvents");
			}
			int result;
			if (loggingEvents.Length == 1)
			{
				result = this.AppendLoopOnAppenders(loggingEvents[0]);
			}
			else if (this.m_appenderList == null)
			{
				result = 0;
			}
			else
			{
				if (this.m_appenderArray == null)
				{
					this.m_appenderArray = this.m_appenderList.ToArray();
				}
				foreach (IAppender appender in this.m_appenderArray)
				{
					try
					{
						AppenderAttachedImpl.CallAppend(appender, loggingEvents);
					}
					catch (Exception exception)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to append to appender [" + appender.Name + "]", exception);
					}
				}
				result = this.m_appenderList.Count;
			}
			return result;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001AD5C File Offset: 0x00018F5C
		private static void CallAppend(IAppender appender, LoggingEvent[] loggingEvents)
		{
			IBulkAppender bulkAppender = appender as IBulkAppender;
			if (bulkAppender != null)
			{
				bulkAppender.DoAppend(loggingEvents);
			}
			else
			{
				foreach (LoggingEvent loggingEvent in loggingEvents)
				{
					appender.DoAppend(loggingEvent);
				}
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001ADB0 File Offset: 0x00018FB0
		public void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderArray = null;
			if (this.m_appenderList == null)
			{
				this.m_appenderList = new AppenderCollection(1);
			}
			if (!this.m_appenderList.Contains(newAppender))
			{
				this.m_appenderList.Add(newAppender);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001AE1C File Offset: 0x0001901C
		public AppenderCollection Appenders
		{
			get
			{
				AppenderCollection result;
				if (this.m_appenderList == null)
				{
					result = AppenderCollection.EmptyCollection;
				}
				else
				{
					result = AppenderCollection.ReadOnly(this.m_appenderList);
				}
				return result;
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001AE54 File Offset: 0x00019054
		public IAppender GetAppender(string name)
		{
			if (this.m_appenderList != null && name != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					if (name == appender.Name)
					{
						return appender;
					}
				}
			}
			return null;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001AEE4 File Offset: 0x000190E4
		public void RemoveAllAppenders()
		{
			if (this.m_appenderList != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					try
					{
						appender.Close();
					}
					catch (Exception exception)
					{
						LogLog.Error(AppenderAttachedImpl.declaringType, "Failed to Close appender [" + appender.Name + "]", exception);
					}
				}
				this.m_appenderList = null;
				this.m_appenderArray = null;
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001AFA0 File Offset: 0x000191A0
		public IAppender RemoveAppender(IAppender appender)
		{
			if (appender != null && this.m_appenderList != null)
			{
				this.m_appenderList.Remove(appender);
				if (this.m_appenderList.Count == 0)
				{
					this.m_appenderList = null;
				}
				this.m_appenderArray = null;
			}
			return appender;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001AFFC File Offset: 0x000191FC
		public IAppender RemoveAppender(string name)
		{
			return this.RemoveAppender(this.GetAppender(name));
		}

		// Token: 0x04000296 RID: 662
		private AppenderCollection m_appenderList;

		// Token: 0x04000297 RID: 663
		private IAppender[] m_appenderArray;

		// Token: 0x04000298 RID: 664
		private static readonly Type declaringType = typeof(AppenderAttachedImpl);
	}
}
