using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F6 RID: 246
	internal class XObjectWrapper : IXmlNode
	{
		// Token: 0x06000CF9 RID: 3321 RVA: 0x000335E2 File Offset: 0x000317E2
		public XObjectWrapper(XObject xmlObject)
		{
			this._xmlObject = xmlObject;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x000335F1 File Offset: 0x000317F1
		public object WrappedNode
		{
			get
			{
				return this._xmlObject;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x000335F9 File Offset: 0x000317F9
		public virtual XmlNodeType NodeType
		{
			get
			{
				return this._xmlObject.NodeType;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00033606 File Offset: 0x00031806
		public virtual string LocalName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00033609 File Offset: 0x00031809
		public virtual List<IXmlNode> ChildNodes
		{
			get
			{
				return XmlNodeConverter.EmptyChildNodes;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00033610 File Offset: 0x00031810
		public virtual List<IXmlNode> Attributes
		{
			get
			{
				return XmlNodeConverter.EmptyChildNodes;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00033617 File Offset: 0x00031817
		public virtual IXmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0003361A File Offset: 0x0003181A
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0003361D File Offset: 0x0003181D
		public virtual string Value
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00033624 File Offset: 0x00031824
		public virtual IXmlNode AppendChild(IXmlNode newChild)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x0003362B File Offset: 0x0003182B
		public virtual string NamespaceUri
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040003E9 RID: 1001
		private readonly XObject _xmlObject;
	}
}
