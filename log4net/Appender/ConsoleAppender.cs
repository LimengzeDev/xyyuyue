using System;
using System.Globalization;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x0200001C RID: 28
	public class ConsoleAppender : AppenderSkeleton
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00005198 File Offset: 0x00003398
		public ConsoleAppender()
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000051AA File Offset: 0x000033AA
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public ConsoleAppender(ILayout layout) : this(layout, false)
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000051B7 File Offset: 0x000033B7
		[Obsolete("Instead use the default constructor and set the Layout & Target properties")]
		public ConsoleAppender(ILayout layout, bool writeToErrorStream)
		{
			this.Layout = layout;
			this.m_writeToErrorStream = writeToErrorStream;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x000051D8 File Offset: 0x000033D8
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00005200 File Offset: 0x00003400
		public virtual string Target
		{
			get
			{
				return this.m_writeToErrorStream ? "Console.Error" : "Console.Out";
			}
			set
			{
				string strB = value.Trim();
				if (string.Compare("Console.Error", strB, true, CultureInfo.InvariantCulture) == 0)
				{
					this.m_writeToErrorStream = true;
				}
				else
				{
					this.m_writeToErrorStream = false;
				}
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005244 File Offset: 0x00003444
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_writeToErrorStream)
			{
				Console.Error.Write(base.RenderLoggingEvent(loggingEvent));
			}
			else
			{
				Console.Write(base.RenderLoggingEvent(loggingEvent));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00005284 File Offset: 0x00003484
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000072 RID: 114
		public const string ConsoleOut = "Console.Out";

		// Token: 0x04000073 RID: 115
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000074 RID: 116
		private bool m_writeToErrorStream = false;
	}
}
