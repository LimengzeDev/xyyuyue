using System;

namespace log4net.Util
{
	// Token: 0x020000F9 RID: 249
	public static class ILogExtensions
	{
		// Token: 0x060006F6 RID: 1782 RVA: 0x0001BF98 File Offset: 0x0001A198
		public static void DebugExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001BFEC File Offset: 0x0001A1EC
		public static void DebugExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001C040 File Offset: 0x0001A240
		public static void DebugExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001C090 File Offset: 0x0001A290
		public static void DebugExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001C0E0 File Offset: 0x0001A2E0
		public static void DebugFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001C130 File Offset: 0x0001A330
		public static void DebugFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0001C180 File Offset: 0x0001A380
		public static void DebugFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001C1D0 File Offset: 0x0001A3D0
		public static void DebugFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001C220 File Offset: 0x0001A420
		public static void DebugFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0001C274 File Offset: 0x0001A474
		public static void InfoExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0001C2C8 File Offset: 0x0001A4C8
		public static void InfoExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001C31C File Offset: 0x0001A51C
		public static void InfoExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001C36C File Offset: 0x0001A56C
		public static void InfoExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001C3BC File Offset: 0x0001A5BC
		public static void InfoFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001C40C File Offset: 0x0001A60C
		public static void InfoFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001C45C File Offset: 0x0001A65C
		public static void InfoFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001C4AC File Offset: 0x0001A6AC
		public static void InfoFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001C4FC File Offset: 0x0001A6FC
		public static void InfoFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001C550 File Offset: 0x0001A750
		public static void WarnExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0001C5A4 File Offset: 0x0001A7A4
		public static void WarnExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0001C5F8 File Offset: 0x0001A7F8
		public static void WarnExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001C648 File Offset: 0x0001A848
		public static void WarnExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0001C698 File Offset: 0x0001A898
		public static void WarnFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001C6E8 File Offset: 0x0001A8E8
		public static void WarnFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0001C738 File Offset: 0x0001A938
		public static void WarnFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001C788 File Offset: 0x0001A988
		public static void WarnFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0001C7D8 File Offset: 0x0001A9D8
		public static void WarnFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001C82C File Offset: 0x0001AA2C
		public static void ErrorExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001C880 File Offset: 0x0001AA80
		public static void ErrorExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001C8D4 File Offset: 0x0001AAD4
		public static void ErrorExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0001C924 File Offset: 0x0001AB24
		public static void ErrorExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0001C974 File Offset: 0x0001AB74
		public static void ErrorFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0001C9C4 File Offset: 0x0001ABC4
		public static void ErrorFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0001CA14 File Offset: 0x0001AC14
		public static void ErrorFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0001CA64 File Offset: 0x0001AC64
		public static void ErrorFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		public static void ErrorFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0001CB08 File Offset: 0x0001AD08
		public static void FatalExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0001CB5C File Offset: 0x0001AD5C
		public static void FatalExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0001CBB0 File Offset: 0x0001ADB0
		public static void FatalExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0001CC00 File Offset: 0x0001AE00
		public static void FatalExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001CC50 File Offset: 0x0001AE50
		public static void FatalFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001CCA0 File Offset: 0x0001AEA0
		public static void FatalFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0001CCF0 File Offset: 0x0001AEF0
		public static void FatalFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001CD40 File Offset: 0x0001AF40
		public static void FatalFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001CD90 File Offset: 0x0001AF90
		public static void FatalFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x040002AE RID: 686
		private static readonly Type declaringType = typeof(ILogExtensions);
	}
}
