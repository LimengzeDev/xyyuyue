using System;
using System.Runtime.Serialization;

namespace log4net.Core
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class LogException : ApplicationException
	{
		// Token: 0x06000165 RID: 357 RVA: 0x000069E0 File Offset: 0x00004BE0
		public LogException()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000069EB File Offset: 0x00004BEB
		public LogException(string message) : base(message)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000069F7 File Offset: 0x00004BF7
		public LogException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006A04 File Offset: 0x00004C04
		protected LogException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
