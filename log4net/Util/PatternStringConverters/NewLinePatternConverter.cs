using System;
using System.Globalization;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000DD RID: 221
	internal sealed class NewLinePatternConverter : LiteralPatternConverter, IOptionHandler
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x00019EE0 File Offset: 0x000180E0
		public void ActivateOptions()
		{
			if (string.Compare(this.Option, "DOS", true, CultureInfo.InvariantCulture) == 0)
			{
				this.Option = "\r\n";
			}
			else if (string.Compare(this.Option, "UNIX", true, CultureInfo.InvariantCulture) == 0)
			{
				this.Option = "\n";
			}
			else
			{
				this.Option = SystemInfo.NewLine;
			}
		}
	}
}
