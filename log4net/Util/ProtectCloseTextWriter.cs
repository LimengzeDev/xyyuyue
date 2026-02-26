using System;
using System.IO;

namespace log4net.Util
{
	// Token: 0x0200010C RID: 268
	public class ProtectCloseTextWriter : TextWriterAdapter
	{
		// Token: 0x060007D3 RID: 2003 RVA: 0x0001F28C File Offset: 0x0001D48C
		public ProtectCloseTextWriter(TextWriter writer) : base(writer)
		{
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001F298 File Offset: 0x0001D498
		public void Attach(TextWriter writer)
		{
			base.Writer = writer;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001F2A3 File Offset: 0x0001D4A3
		public override void Close()
		{
		}
	}
}
