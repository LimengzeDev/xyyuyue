using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000AB RID: 171
	public class Layout2RawLayoutAdapter : IRawLayout
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x00013F6E File Offset: 0x0001216E
		public Layout2RawLayoutAdapter(ILayout layout)
		{
			this.m_layout = layout;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00013F80 File Offset: 0x00012180
		public virtual object Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.m_layout.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		// Token: 0x0400020F RID: 527
		private ILayout m_layout;
	}
}
