using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000DC RID: 220
	internal class LiteralPatternConverter : PatternConverter
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00019E74 File Offset: 0x00018074
		public override PatternConverter SetNext(PatternConverter pc)
		{
			LiteralPatternConverter literalPatternConverter = pc as LiteralPatternConverter;
			PatternConverter result;
			if (literalPatternConverter != null)
			{
				this.Option += literalPatternConverter.Option;
				result = this;
			}
			else
			{
				result = base.SetNext(pc);
			}
			return result;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00019EB9 File Offset: 0x000180B9
		public override void Format(TextWriter writer, object state)
		{
			writer.Write(this.Option);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00019EC9 File Offset: 0x000180C9
		protected override void Convert(TextWriter writer, object state)
		{
			throw new InvalidOperationException("Should never get here because of the overridden Format method");
		}
	}
}
