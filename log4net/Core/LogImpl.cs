using System;
using System.Globalization;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000071 RID: 113
	public class LogImpl : LoggerWrapperImpl, ILog, ILoggerWrapper
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		public LogImpl(ILogger logger) : base(logger)
		{
			logger.Repository.ConfigurationChanged += this.LoggerRepositoryConfigurationChanged;
			this.ReloadLevels(logger.Repository);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00010B1C File Offset: 0x0000ED1C
		protected virtual void ReloadLevels(ILoggerRepository repository)
		{
			LevelMap levelMap = repository.LevelMap;
			this.m_levelDebug = levelMap.LookupWithDefault(Level.Debug);
			this.m_levelInfo = levelMap.LookupWithDefault(Level.Info);
			this.m_levelWarn = levelMap.LookupWithDefault(Level.Warn);
			this.m_levelError = levelMap.LookupWithDefault(Level.Error);
			this.m_levelFatal = levelMap.LookupWithDefault(Level.Fatal);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00010B86 File Offset: 0x0000ED86
		public virtual void Debug(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, message, null);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00010BA2 File Offset: 0x0000EDA2
		public virtual void Debug(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, message, exception);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00010BC0 File Offset: 0x0000EDC0
		public virtual void DebugFormat(string format, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00010C04 File Offset: 0x0000EE04
		public virtual void DebugFormat(string format, object arg0)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00010C50 File Offset: 0x0000EE50
		public virtual void DebugFormat(string format, object arg0, object arg1)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00010CA0 File Offset: 0x0000EEA0
		public virtual void DebugFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		public virtual void DebugFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00010D35 File Offset: 0x0000EF35
		public virtual void Info(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, message, null);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00010D51 File Offset: 0x0000EF51
		public virtual void Info(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, message, exception);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00010D70 File Offset: 0x0000EF70
		public virtual void InfoFormat(string format, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00010DB4 File Offset: 0x0000EFB4
		public virtual void InfoFormat(string format, object arg0)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00010E00 File Offset: 0x0000F000
		public virtual void InfoFormat(string format, object arg0, object arg1)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00010E50 File Offset: 0x0000F050
		public virtual void InfoFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00010EA8 File Offset: 0x0000F0A8
		public virtual void InfoFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00010EE5 File Offset: 0x0000F0E5
		public virtual void Warn(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, message, null);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00010F01 File Offset: 0x0000F101
		public virtual void Warn(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, message, exception);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00010F20 File Offset: 0x0000F120
		public virtual void WarnFormat(string format, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00010F64 File Offset: 0x0000F164
		public virtual void WarnFormat(string format, object arg0)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00010FB0 File Offset: 0x0000F1B0
		public virtual void WarnFormat(string format, object arg0, object arg1)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00011000 File Offset: 0x0000F200
		public virtual void WarnFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00011058 File Offset: 0x0000F258
		public virtual void WarnFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00011095 File Offset: 0x0000F295
		public virtual void Error(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, message, null);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000110B1 File Offset: 0x0000F2B1
		public virtual void Error(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, message, exception);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000110D0 File Offset: 0x0000F2D0
		public virtual void ErrorFormat(string format, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00011114 File Offset: 0x0000F314
		public virtual void ErrorFormat(string format, object arg0)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00011160 File Offset: 0x0000F360
		public virtual void ErrorFormat(string format, object arg0, object arg1)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000111B0 File Offset: 0x0000F3B0
		public virtual void ErrorFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00011208 File Offset: 0x0000F408
		public virtual void ErrorFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00011245 File Offset: 0x0000F445
		public virtual void Fatal(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, message, null);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00011261 File Offset: 0x0000F461
		public virtual void Fatal(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, message, exception);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00011280 File Offset: 0x0000F480
		public virtual void FatalFormat(string format, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000112C4 File Offset: 0x0000F4C4
		public virtual void FatalFormat(string format, object arg0)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0
				}), null);
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00011310 File Offset: 0x0000F510
		public virtual void FatalFormat(string format, object arg0, object arg1)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1
				}), null);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00011360 File Offset: 0x0000F560
		public virtual void FatalFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[]
				{
					arg0,
					arg1,
					arg2
				}), null);
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000113B8 File Offset: 0x0000F5B8
		public virtual void FatalFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(provider, format, args), null);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x000113F8 File Offset: 0x0000F5F8
		public virtual bool IsDebugEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelDebug);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0001141C File Offset: 0x0000F61C
		public virtual bool IsInfoEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelInfo);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00011440 File Offset: 0x0000F640
		public virtual bool IsWarnEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelWarn);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00011464 File Offset: 0x0000F664
		public virtual bool IsErrorEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelError);
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00011488 File Offset: 0x0000F688
		public virtual bool IsFatalEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelFatal);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000114AC File Offset: 0x0000F6AC
		private void LoggerRepositoryConfigurationChanged(object sender, EventArgs e)
		{
			ILoggerRepository loggerRepository = sender as ILoggerRepository;
			if (loggerRepository != null)
			{
				this.ReloadLevels(loggerRepository);
			}
		}

		// Token: 0x040001BF RID: 447
		private static readonly Type ThisDeclaringType = typeof(LogImpl);

		// Token: 0x040001C0 RID: 448
		private Level m_levelDebug;

		// Token: 0x040001C1 RID: 449
		private Level m_levelInfo;

		// Token: 0x040001C2 RID: 450
		private Level m_levelWarn;

		// Token: 0x040001C3 RID: 451
		private Level m_levelError;

		// Token: 0x040001C4 RID: 452
		private Level m_levelFatal;
	}
}
