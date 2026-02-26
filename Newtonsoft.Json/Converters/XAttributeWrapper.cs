using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F7 RID: 247
	internal class XAttributeWrapper : XObjectWrapper
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0003362E File Offset: 0x0003182E
		private XAttribute Attribute
		{
			get
			{
				return (XAttribute)base.WrappedNode;
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0003363B File Offset: 0x0003183B
		public XAttributeWrapper(XAttribute attribute) : base(attribute)
		{
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00033644 File Offset: 0x00031844
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00033651 File Offset: 0x00031851
		public override string Value
		{
			get
			{
				return this.Attribute.Value;
			}
			set
			{
				this.Attribute.Value = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0003365F File Offset: 0x0003185F
		public override string LocalName
		{
			get
			{
				return this.Attribute.Name.LocalName;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00033671 File Offset: 0x00031871
		public override string NamespaceUri
		{
			get
			{
				return this.Attribute.Name.NamespaceName;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00033683 File Offset: 0x00031883
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Attribute.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Attribute.Parent);
			}
		}
	}
}
