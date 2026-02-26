using System;
using System.IO;
using System.Text;

namespace log4net.Util
{
	// Token: 0x0200010E RID: 270
	public class ReusableStringWriter : StringWriter
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x0001F2F8 File Offset: 0x0001D4F8
		public ReusableStringWriter(IFormatProvider formatProvider) : base(formatProvider)
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001F304 File Offset: 0x0001D504
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0001F308 File Offset: 0x0001D508
		public void Reset(int maxCapacity, int defaultSize)
		{
			StringBuilder stringBuilder = this.GetStringBuilder();
			stringBuilder.Length = 0;
			if (stringBuilder.Capacity > maxCapacity)
			{
				stringBuilder.Capacity = defaultSize;
			}
		}
	}
}
