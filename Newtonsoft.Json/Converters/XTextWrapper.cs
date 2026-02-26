using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F2 RID: 242
	internal class XTextWrapper : XObjectWrapper
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x00033369 File Offset: 0x00031569
		private XText Text
		{
			get
			{
				return (XText)base.WrappedNode;
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00033376 File Offset: 0x00031576
		public XTextWrapper(XText text) : base(text)
		{
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0003337F File Offset: 0x0003157F
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x0003338C File Offset: 0x0003158C
		public override string Value
		{
			get
			{
				return this.Text.Value;
			}
			set
			{
				this.Text.Value = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0003339A File Offset: 0x0003159A
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Text.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Text.Parent);
			}
		}
	}
}
