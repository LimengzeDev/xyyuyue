using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F3 RID: 243
	public class CountingQuietTextWriter : QuietTextWriter
	{
		// Token: 0x060006BF RID: 1727 RVA: 0x0001B541 File Offset: 0x00019741
		public CountingQuietTextWriter(TextWriter writer, IErrorHandler errorHandler) : base(writer, errorHandler)
		{
			this.m_countBytes = 0L;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001B558 File Offset: 0x00019758
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
				this.m_countBytes += (long)this.Encoding.GetByteCount(new char[]
				{
					value
				});
			}
			catch (Exception e)
			{
				base.ErrorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001B5D0 File Offset: 0x000197D0
		public override void Write(char[] buffer, int index, int count)
		{
			if (count > 0)
			{
				try
				{
					base.Write(buffer, index, count);
					this.m_countBytes += (long)this.Encoding.GetByteCount(buffer, index, count);
				}
				catch (Exception e)
				{
					base.ErrorHandler.Error("Failed to write buffer.", e, ErrorCode.WriteFailure);
				}
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001B640 File Offset: 0x00019840
		public override void Write(string str)
		{
			if (str != null && str.Length > 0)
			{
				try
				{
					base.Write(str);
					this.m_countBytes += (long)this.Encoding.GetByteCount(str);
				}
				catch (Exception e)
				{
					base.ErrorHandler.Error("Failed to write [" + str + "].", e, ErrorCode.WriteFailure);
				}
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001B6C0 File Offset: 0x000198C0
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0001B6D8 File Offset: 0x000198D8
		public long Count
		{
			get
			{
				return this.m_countBytes;
			}
			set
			{
				this.m_countBytes = value;
			}
		}

		// Token: 0x040002A1 RID: 673
		private long m_countBytes;
	}
}
