using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F4 RID: 244
	internal class XProcessingInstructionWrapper : XObjectWrapper
	{
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x0003340D File Offset: 0x0003160D
		private XProcessingInstruction ProcessingInstruction
		{
			get
			{
				return (XProcessingInstruction)base.WrappedNode;
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0003341A File Offset: 0x0003161A
		public XProcessingInstructionWrapper(XProcessingInstruction processingInstruction) : base(processingInstruction)
		{
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x00033423 File Offset: 0x00031623
		public override string LocalName
		{
			get
			{
				return this.ProcessingInstruction.Target;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00033430 File Offset: 0x00031630
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0003343D File Offset: 0x0003163D
		public override string Value
		{
			get
			{
				return this.ProcessingInstruction.Data;
			}
			set
			{
				this.ProcessingInstruction.Data = value;
			}
		}
	}
}
