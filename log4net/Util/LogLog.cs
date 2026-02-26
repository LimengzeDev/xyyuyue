using System;
using System.Collections;
using System.Diagnostics;

namespace log4net.Util
{
	// Token: 0x020000FD RID: 253
	public sealed class LogLog
	{
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000735 RID: 1845 RVA: 0x0001D0D0 File Offset: 0x0001B2D0
		// (remove) Token: 0x06000736 RID: 1846 RVA: 0x0001D10C File Offset: 0x0001B30C
		public static event LogReceivedEventHandler LogReceived;

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0001D148 File Offset: 0x0001B348
		public Type Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0001D160 File Offset: 0x0001B360
		public DateTime TimeStamp
		{
			get
			{
				return this.timeStamp;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0001D178 File Offset: 0x0001B378
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0001D190 File Offset: 0x0001B390
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001D1A8 File Offset: 0x0001B3A8
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001D1C0 File Offset: 0x0001B3C0
		public override string ToString()
		{
			return this.Prefix + this.Source.Name + ": " + this.Message;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0001D1F3 File Offset: 0x0001B3F3
		public LogLog(Type source, string prefix, string message, Exception exception)
		{
			this.timeStamp = DateTime.Now;
			this.source = source;
			this.prefix = prefix;
			this.message = message;
			this.exception = exception;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0001D228 File Offset: 0x0001B428
		static LogLog()
		{
			try
			{
				LogLog.InternalDebugging = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Debug"), false);
				LogLog.QuietMode = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Quiet"), false);
				LogLog.EmitInternalMessages = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Emit"), true);
			}
			catch (Exception ex)
			{
				LogLog.Error(typeof(LogLog), "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", ex);
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0001D2BC File Offset: 0x0001B4BC
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0001D2D3 File Offset: 0x0001B4D3
		public static bool InternalDebugging
		{
			get
			{
				return LogLog.s_debugEnabled;
			}
			set
			{
				LogLog.s_debugEnabled = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0001D2DC File Offset: 0x0001B4DC
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0001D2F3 File Offset: 0x0001B4F3
		public static bool QuietMode
		{
			get
			{
				return LogLog.s_quietMode;
			}
			set
			{
				LogLog.s_quietMode = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0001D2FC File Offset: 0x0001B4FC
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x0001D313 File Offset: 0x0001B513
		public static bool EmitInternalMessages
		{
			get
			{
				return LogLog.s_emitInternalMessages;
			}
			set
			{
				LogLog.s_emitInternalMessages = value;
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001D31C File Offset: 0x0001B51C
		public static void OnLogReceived(Type source, string prefix, string message, Exception exception)
		{
			if (LogLog.LogReceived != null)
			{
				LogLog.LogReceived(null, new LogReceivedEventArgs(new LogLog(source, prefix, message, exception)));
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x0001D354 File Offset: 0x0001B554
		public static bool IsDebugEnabled
		{
			get
			{
				return LogLog.s_debugEnabled && !LogLog.s_quietMode;
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0001D378 File Offset: 0x0001B578
		public static void Debug(Type source, string message)
		{
			if (LogLog.IsDebugEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitOutLine("log4net: " + message);
				}
				LogLog.OnLogReceived(source, "log4net: ", message, null);
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
		public static void Debug(Type source, string message, Exception exception)
		{
			if (LogLog.IsDebugEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitOutLine("log4net: " + message);
					if (exception != null)
					{
						LogLog.EmitOutLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net: ", message, exception);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0001D424 File Offset: 0x0001B624
		public static bool IsWarnEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0001D440 File Offset: 0x0001B640
		public static void Warn(Type source, string message)
		{
			if (LogLog.IsWarnEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:WARN " + message);
				}
				LogLog.OnLogReceived(source, "log4net:WARN ", message, null);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0001D48C File Offset: 0x0001B68C
		public static void Warn(Type source, string message, Exception exception)
		{
			if (LogLog.IsWarnEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:WARN " + message);
					if (exception != null)
					{
						LogLog.EmitErrorLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net:WARN ", message, exception);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0001D4EC File Offset: 0x0001B6EC
		public static bool IsErrorEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001D508 File Offset: 0x0001B708
		public static void Error(Type source, string message)
		{
			if (LogLog.IsErrorEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:ERROR " + message);
				}
				LogLog.OnLogReceived(source, "log4net:ERROR ", message, null);
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0001D554 File Offset: 0x0001B754
		public static void Error(Type source, string message, Exception exception)
		{
			if (LogLog.IsErrorEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:ERROR " + message);
					if (exception != null)
					{
						LogLog.EmitErrorLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net:ERROR ", message, exception);
			}
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0001D5B4 File Offset: 0x0001B7B4
		private static void EmitOutLine(string message)
		{
			try
			{
				Console.Out.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0001D5F0 File Offset: 0x0001B7F0
		private static void EmitErrorLine(string message)
		{
			try
			{
				Console.Error.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x040002B4 RID: 692
		private const string PREFIX = "log4net: ";

		// Token: 0x040002B5 RID: 693
		private const string ERR_PREFIX = "log4net:ERROR ";

		// Token: 0x040002B6 RID: 694
		private const string WARN_PREFIX = "log4net:WARN ";

		// Token: 0x040002B8 RID: 696
		private readonly Type source;

		// Token: 0x040002B9 RID: 697
		private readonly DateTime timeStamp;

		// Token: 0x040002BA RID: 698
		private readonly string prefix;

		// Token: 0x040002BB RID: 699
		private readonly string message;

		// Token: 0x040002BC RID: 700
		private readonly Exception exception;

		// Token: 0x040002BD RID: 701
		private static bool s_debugEnabled = false;

		// Token: 0x040002BE RID: 702
		private static bool s_quietMode = false;

		// Token: 0x040002BF RID: 703
		private static bool s_emitInternalMessages = true;

		// Token: 0x020000FE RID: 254
		public class LogReceivedAdapter : IDisposable
		{
			// Token: 0x06000751 RID: 1873 RVA: 0x0001D62C File Offset: 0x0001B82C
			public LogReceivedAdapter(IList items)
			{
				this.items = items;
				this.handler = new LogReceivedEventHandler(this.LogLog_LogReceived);
				LogLog.LogReceived += this.handler;
			}

			// Token: 0x06000752 RID: 1874 RVA: 0x0001D65C File Offset: 0x0001B85C
			private void LogLog_LogReceived(object source, LogReceivedEventArgs e)
			{
				this.items.Add(e.LogLog);
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x06000753 RID: 1875 RVA: 0x0001D674 File Offset: 0x0001B874
			public IList Items
			{
				get
				{
					return this.items;
				}
			}

			// Token: 0x06000754 RID: 1876 RVA: 0x0001D68C File Offset: 0x0001B88C
			public void Dispose()
			{
				LogLog.LogReceived -= this.handler;
			}

			// Token: 0x040002C0 RID: 704
			private readonly IList items;

			// Token: 0x040002C1 RID: 705
			private readonly LogReceivedEventHandler handler;
		}
	}
}
