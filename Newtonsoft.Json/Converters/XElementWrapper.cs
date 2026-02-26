using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F8 RID: 248
	internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x000336A4 File Offset: 0x000318A4
		private XElement Element
		{
			get
			{
				return (XElement)base.WrappedNode;
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x000336B1 File Offset: 0x000318B1
		public XElementWrapper(XElement element) : base(element)
		{
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x000336BC File Offset: 0x000318BC
		public void SetAttributeNode(IXmlNode attribute)
		{
			XObjectWrapper xobjectWrapper = (XObjectWrapper)attribute;
			this.Element.Add(xobjectWrapper.WrappedNode);
			this._attributes = null;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000336E8 File Offset: 0x000318E8
		public override List<IXmlNode> Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					if (!this.Element.HasAttributes && !this.HasImplicitNamespaceAttribute(this.NamespaceUri))
					{
						this._attributes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._attributes = new List<IXmlNode>();
						foreach (XAttribute attribute in this.Element.Attributes())
						{
							this._attributes.Add(new XAttributeWrapper(attribute));
						}
						string namespaceUri = this.NamespaceUri;
						if (this.HasImplicitNamespaceAttribute(namespaceUri))
						{
							this._attributes.Insert(0, new XAttributeWrapper(new XAttribute("xmlns", namespaceUri)));
						}
					}
				}
				return this._attributes;
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x000337BC File Offset: 0x000319BC
		private bool HasImplicitNamespaceAttribute(string namespaceUri)
		{
			if (!string.IsNullOrEmpty(namespaceUri))
			{
				IXmlNode parentNode = this.ParentNode;
				if (namespaceUri != ((parentNode != null) ? parentNode.NamespaceUri : null) && string.IsNullOrEmpty(this.GetPrefixOfNamespace(namespaceUri)))
				{
					bool flag = false;
					if (this.Element.HasAttributes)
					{
						foreach (XAttribute xattribute in this.Element.Attributes())
						{
							if (xattribute.Name.LocalName == "xmlns" && string.IsNullOrEmpty(xattribute.Name.NamespaceName) && xattribute.Value == namespaceUri)
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003388C File Offset: 0x00031A8C
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			IXmlNode result = base.AppendChild(newChild);
			this._attributes = null;
			return result;
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x0003389C File Offset: 0x00031A9C
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x000338A9 File Offset: 0x00031AA9
		public override string Value
		{
			get
			{
				return this.Element.Value;
			}
			set
			{
				this.Element.Value = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x000338B7 File Offset: 0x00031AB7
		public override string LocalName
		{
			get
			{
				return this.Element.Name.LocalName;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x000338C9 File Offset: 0x00031AC9
		public override string NamespaceUri
		{
			get
			{
				return this.Element.Name.NamespaceName;
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x000338DB File Offset: 0x00031ADB
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return this.Element.GetPrefixOfNamespace(namespaceUri);
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x000338EE File Offset: 0x00031AEE
		public bool IsEmpty
		{
			get
			{
				return this.Element.IsEmpty;
			}
		}

		// Token: 0x040003EA RID: 1002
		private List<IXmlNode> _attributes;
	}
}
