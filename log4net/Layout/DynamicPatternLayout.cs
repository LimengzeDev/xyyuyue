using System;
using log4net.Util;

namespace log4net.Layout
{
	// Token: 0x020000A8 RID: 168
	public class DynamicPatternLayout : PatternLayout
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x00013E63 File Offset: 0x00012063
		public DynamicPatternLayout()
		{
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00013E8E File Offset: 0x0001208E
		public DynamicPatternLayout(string pattern) : base(pattern)
		{
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00013EBC File Offset: 0x000120BC
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00013ED9 File Offset: 0x000120D9
		public override string Header
		{
			get
			{
				return this.m_headerPatternString.Format();
			}
			set
			{
				base.Header = value;
				this.m_headerPatternString = new PatternString(value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00013EF0 File Offset: 0x000120F0
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00013F0D File Offset: 0x0001210D
		public override string Footer
		{
			get
			{
				return this.m_footerPatternString.Format();
			}
			set
			{
				base.Footer = value;
				this.m_footerPatternString = new PatternString(value);
			}
		}

		// Token: 0x0400020D RID: 525
		private PatternString m_headerPatternString = new PatternString("");

		// Token: 0x0400020E RID: 526
		private PatternString m_footerPatternString = new PatternString("");
	}
}
