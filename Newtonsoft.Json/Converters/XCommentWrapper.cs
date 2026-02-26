using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F3 RID: 243
	internal class XCommentWrapper : XObjectWrapper
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x000333BB File Offset: 0x000315BB
		private XComment Text
		{
			get
			{
				return (XComment)base.WrappedNode;
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000333C8 File Offset: 0x000315C8
		public XCommentWrapper(XComment text) : base(text)
		{
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x000333D1 File Offset: 0x000315D1
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x000333DE File Offset: 0x000315DE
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x000333EC File Offset: 0x000315EC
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
