using System;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000C4 RID: 196
	public abstract class Logger : IAppenderAttachable, ILogger
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x000161B4 File Offset: 0x000143B4
		protected Logger(string name)
		{
			this.m_name = string.Intern(name);
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x000161E0 File Offset: 0x000143E0
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x000161F8 File Offset: 0x000143F8
		public virtual Logger Parent
		{
			get
			{
				return this.m_parent;
			}
			set
			{
				this.m_parent = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00016204 File Offset: 0x00014404
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001621C File Offset: 0x0001441C
		public virtual bool Additivity
		{
			get
			{
				return this.m_additive;
			}
			set
			{
				this.m_additive = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00016228 File Offset: 0x00014428
		public virtual Level EffectiveLevel
		{
			get
			{
				for (Logger logger = this; logger != null; logger = logger.m_parent)
				{
					Level level = logger.m_level;
					if (level != null)
					{
						return level;
					}
				}
				return null;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00016268 File Offset: 0x00014468
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00016280 File Offset: 0x00014480
		public virtual Hierarchy Hierarchy
		{
			get
			{
				return this.m_hierarchy;
			}
			set
			{
				this.m_hierarchy = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001628C File Offset: 0x0001448C
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x000162A4 File Offset: 0x000144A4
		public virtual Level Level
		{
			get
			{
				return this.m_level;
			}
			set
			{
				this.m_level = value;
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000162B0 File Offset: 0x000144B0
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00016330 File Offset: 0x00014530
		public virtual AppenderCollection Appenders
		{
			get
			{
				this.m_appenderLock.AcquireReaderLock();
				AppenderCollection result;
				try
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
				finally
				{
					this.m_appenderLock.ReleaseReaderLock();
				}
				return result;
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00016394 File Offset: 0x00014594
		public virtual IAppender GetAppender(string name)
		{
			this.m_appenderLock.AcquireReaderLock();
			IAppender result;
			try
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
			finally
			{
				this.m_appenderLock.ReleaseReaderLock();
			}
			return result;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x000163FC File Offset: 0x000145FC
		public virtual void RemoveAllAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001645C File Offset: 0x0001465C
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000164C4 File Offset: 0x000146C4
		public virtual IAppender RemoveAppender(string name)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001652C File Offset: 0x0001472C
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00016544 File Offset: 0x00014744
		public virtual void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			try
			{
				if (this.IsEnabledFor(level))
				{
					this.ForcedLog((callerStackBoundaryDeclaringType != null) ? callerStackBoundaryDeclaringType : Logger.declaringType, level, message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000165AC File Offset: 0x000147AC
		public virtual void Log(LoggingEvent logEvent)
		{
			try
			{
				if (logEvent != null)
				{
					if (this.IsEnabledFor(logEvent.Level))
					{
						this.ForcedLog(logEvent);
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001660C File Offset: 0x0001480C
		public virtual bool IsEnabledFor(Level level)
		{
			try
			{
				if (level != null)
				{
					if (this.m_hierarchy.IsDisabled(level))
					{
						return false;
					}
					return level >= this.EffectiveLevel;
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", exception);
			}
			return false;
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00016684 File Offset: 0x00014884
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_hierarchy;
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001669C File Offset: 0x0001489C
		protected virtual void CallAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			int num = 0;
			for (Logger logger = this; logger != null; logger = logger.m_parent)
			{
				if (logger.m_appenderAttachedImpl != null)
				{
					logger.m_appenderLock.AcquireReaderLock();
					try
					{
						if (logger.m_appenderAttachedImpl != null)
						{
							num += logger.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
						}
					}
					finally
					{
						logger.m_appenderLock.ReleaseReaderLock();
					}
				}
				if (!logger.m_additive)
				{
					break;
				}
			}
			if (!this.m_hierarchy.EmittedNoAppenderWarning && num == 0)
			{
				LogLog.Debug(Logger.declaringType, string.Concat(new string[]
				{
					"No appenders could be found for logger [",
					this.Name,
					"] repository [",
					this.Repository.Name,
					"]"
				}));
				LogLog.Debug(Logger.declaringType, "Please initialize the log4net system properly.");
				try
				{
					LogLog.Debug(Logger.declaringType, "    Current AppDomain context information: ");
					LogLog.Debug(Logger.declaringType, "       BaseDirectory   : " + SystemInfo.ApplicationBaseDirectory);
					LogLog.Debug(Logger.declaringType, "       FriendlyName    : " + AppDomain.CurrentDomain.FriendlyName);
					LogLog.Debug(Logger.declaringType, "       DynamicDirectory: " + AppDomain.CurrentDomain.DynamicDirectory);
				}
				catch (SecurityException)
				{
				}
				this.m_hierarchy.EmittedNoAppenderWarning = true;
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00016848 File Offset: 0x00014A48
		public virtual void CloseNestedAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					AppenderCollection appenders = this.m_appenderAttachedImpl.Appenders;
					foreach (IAppender appender in appenders)
					{
						if (appender is IAppenderAttachable)
						{
							appender.Close();
						}
					}
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00016900 File Offset: 0x00014B00
		public virtual void Log(Level level, object message, Exception exception)
		{
			if (this.IsEnabledFor(level))
			{
				this.ForcedLog(Logger.declaringType, level, message, exception);
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001692D File Offset: 0x00014B2D
		protected virtual void ForcedLog(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			this.CallAppenders(new LoggingEvent(callerStackBoundaryDeclaringType, this.Hierarchy, this.Name, level, message, exception));
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001694D File Offset: 0x00014B4D
		protected virtual void ForcedLog(LoggingEvent logEvent)
		{
			logEvent.EnsureRepository(this.Hierarchy);
			this.CallAppenders(logEvent);
		}

		// Token: 0x04000248 RID: 584
		private static readonly Type declaringType = typeof(Logger);

		// Token: 0x04000249 RID: 585
		private readonly string m_name;

		// Token: 0x0400024A RID: 586
		private Level m_level;

		// Token: 0x0400024B RID: 587
		private Logger m_parent;

		// Token: 0x0400024C RID: 588
		private Hierarchy m_hierarchy;

		// Token: 0x0400024D RID: 589
		private AppenderAttachedImpl m_appenderAttachedImpl;

		// Token: 0x0400024E RID: 590
		private bool m_additive = true;

		// Token: 0x0400024F RID: 591
		private readonly ReaderWriterLock m_appenderLock = new ReaderWriterLock();
	}
}
