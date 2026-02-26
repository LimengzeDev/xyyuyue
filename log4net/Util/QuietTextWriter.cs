using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F2 RID: 242
	public class QuietTextWriter : TextWriterAdapter
	{
		// Token: 0x060006B7 RID: 1719 RVA: 0x0001B3A8 File Offset: 0x000195A8
		public QuietTextWriter(TextWriter writer, IErrorHandler errorHandler) : base(writer)
		{
			if (errorHandler == null)
			{
				throw new ArgumentNullException("errorHandler");
			}
			this.ErrorHandler = errorHandler;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001B3E8 File Offset: 0x000195E8
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0001B400 File Offset: 0x00019600
		public IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_errorHandler = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0001B42C File Offset: 0x0001962C
		public bool Closed
		{
			get
			{
				return this.m_closed;
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001B444 File Offset: 0x00019644
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001B498 File Offset: 0x00019698
		public override void Write(char[] buffer, int index, int count)
		{
			try
			{
				base.Write(buffer, index, count);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write buffer.", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001B4E0 File Offset: 0x000196E0
		public override void Write(string value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001B530 File Offset: 0x00019730
		public override void Close()
		{
			this.m_closed = true;
			base.Close();
		}

		// Token: 0x0400029F RID: 671
		private IErrorHandler m_errorHandler;

		// Token: 0x040002A0 RID: 672
		private bool m_closed = false;
	}
}
