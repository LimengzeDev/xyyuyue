using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000093 RID: 147
	public class MemoryTraceWriter : ITraceWriter
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00023B3A File Offset: 0x00021D3A
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x00023B42 File Offset: 0x00021D42
		public TraceLevel LevelFilter { get; set; }

		// Token: 0x06000800 RID: 2048 RVA: 0x00023B4B File Offset: 0x00021D4B
		public MemoryTraceWriter()
		{
			this.LevelFilter = TraceLevel.Verbose;
			this._traceMessages = new Queue<string>();
			this._lock = new object();
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00023B70 File Offset: 0x00021D70
		public void Trace(TraceLevel level, string message, Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff", CultureInfo.InvariantCulture));
			stringBuilder.Append(" ");
			stringBuilder.Append(level.ToString("g"));
			stringBuilder.Append(" ");
			stringBuilder.Append(message);
			string item = stringBuilder.ToString();
			object @lock = this._lock;
			lock (@lock)
			{
				if (this._traceMessages.Count >= 1000)
				{
					this._traceMessages.Dequeue();
				}
				this._traceMessages.Enqueue(item);
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00023C34 File Offset: 0x00021E34
		public IEnumerable<string> GetTraceMessages()
		{
			return this._traceMessages;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00023C3C File Offset: 0x00021E3C
		public override string ToString()
		{
			object @lock = this._lock;
			string result;
			lock (@lock)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string value in this._traceMessages)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.AppendLine();
					}
					stringBuilder.Append(value);
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x040002BB RID: 699
		private readonly Queue<string> _traceMessages;

		// Token: 0x040002BC RID: 700
		private readonly object _lock;
	}
}
