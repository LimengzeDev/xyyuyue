using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000A5 RID: 165
	public interface ILayout
	{
		// Token: 0x060004C2 RID: 1218
		void Format(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004C3 RID: 1219
		string ContentType { get; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004C4 RID: 1220
		string Header { get; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004C5 RID: 1221
		string Footer { get; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004C6 RID: 1222
		bool IgnoresException { get; }
	}
}
