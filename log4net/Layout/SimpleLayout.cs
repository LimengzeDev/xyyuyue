using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000B1 RID: 177
	public class SimpleLayout : LayoutSkeleton
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x000140C1 File Offset: 0x000122C1
		public SimpleLayout()
		{
			this.IgnoresException = true;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000140D4 File Offset: 0x000122D4
		public override void ActivateOptions()
		{
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000140D8 File Offset: 0x000122D8
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			writer.Write(loggingEvent.Level.DisplayName);
			writer.Write(" - ");
			loggingEvent.WriteRenderedMessage(writer);
			writer.WriteLine();
		}
	}
}
