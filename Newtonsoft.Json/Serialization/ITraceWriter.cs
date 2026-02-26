using System;
using System.Diagnostics;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200007A RID: 122
	public interface ITraceWriter
	{
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600066F RID: 1647
		TraceLevel LevelFilter { get; }

		// Token: 0x06000670 RID: 1648
		void Trace(TraceLevel level, string message, Exception ex);
	}
}
