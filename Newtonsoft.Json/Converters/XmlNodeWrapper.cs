using System;
using System.Collections.Generic;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E9 RID: 233
	internal class XmlNodeWrapper : IXmlNode
	{
		// Token: 0x06000C92 RID: 3218 RVA: 0x00032E60 File Offset: 0x00031060
		public XmlNodeWrapper(XmlNode node)
		{
			this._node = node;
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00032E6F File Offset: 0x0003106F
		public object WrappedNode
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00032E77 File Offset: 0x00031077
		public XmlNodeType NodeType
		{
			get
			{
				return this._node.NodeType;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00032E84 File Offset: 0x00031084
		public virtual string LocalName
		{
			get
			{
				return this._node.LocalName;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00032E94 File Offset: 0x00031094
		public List<IXmlNode> ChildNodes
		{
			get
			{
				if (this._childNodes == null)
				{
					if (!this._node.HasChildNodes)
					{
						this._childNodes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._childNodes = new List<IXmlNode>(this._node.ChildNodes.Count);
						foreach (object obj in this._node.ChildNodes)
						{
							XmlNode node = (XmlNode)obj;
							this._childNodes.Add(XmlNodeWrapper.WrapNode(node));
						}
					}
				}
				return this._childNodes;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x00032F44 File Offset: 0x00031144
		protected virtual bool HasChildNodes
		{
			get
			{
				return this._node.HasChildNodes;
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00032F54 File Offset: 0x00031154
		internal static IXmlNode WrapNode(XmlNode node)
		{
			XmlNodeType nodeType = node.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				return new XmlElementWrapper((XmlElement)node);
			}
			if (nodeType == XmlNodeType.DocumentType)
			{
				return new XmlDocumentTypeWrapper((XmlDocumentType)node);
			}
			if (nodeType != XmlNodeType.XmlDeclaration)
			{
				return new XmlNodeWrapper(node);
			}
			return new XmlDeclarationWrapper((XmlDeclaration)node);
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x00032FA4 File Offset: 0x000311A4
		public List<IXmlNode> Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					if (!this.HasAttributes)
					{
						this._attributes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._attributes = new List<IXmlNode>(this._node.Attributes.Count);
						foreach (object obj in this._node.Attributes)
						{
							XmlAttribute node = (XmlAttribute)obj;
							this._attributes.Add(XmlNodeWrapper.WrapNode(node));
						}
					}
				}
				return this._attributes;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0003304C File Offset: 0x0003124C
		private bool HasAttributes
		{
			get
			{
				XmlElement xmlElement;
				if ((xmlElement = (this._node as XmlElement)) != null)
				{
					return xmlElement.HasAttributes;
				}
				XmlAttributeCollection attributes = this._node.Attributes;
				return attributes != null && attributes.Count > 0;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x00033088 File Offset: 0x00031288
		public IXmlNode ParentNode
		{
			get
			{
				XmlAttribute xmlAttribute;
				XmlNode xmlNode = ((xmlAttribute = (this._node as XmlAttribute)) != null) ? xmlAttribute.OwnerElement : this._node.ParentNode;
				if (xmlNode == null)
				{
					return null;
				}
				return XmlNodeWrapper.WrapNode(xmlNode);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x000330C3 File Offset: 0x000312C3
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x000330D0 File Offset: 0x000312D0
		public string Value
		{
			get
			{
				return this._node.Value;
			}
			set
			{
				this._node.Value = value;
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000330E0 File Offset: 0x000312E0
		public IXmlNode AppendChild(IXmlNode newChild)
		{
			XmlNodeWrapper xmlNodeWrapper = (XmlNodeWrapper)newChild;
			this._node.AppendChild(xmlNodeWrapper._node);
			this._childNodes = null;
			this._attributes = null;
			return newChild;
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x00033115 File Offset: 0x00031315
		public string NamespaceUri
		{
			get
			{
				return this._node.NamespaceURI;
			}
		}

		// Token: 0x040003E3 RID: 995
		private readonly XmlNode _node;

		// Token: 0x040003E4 RID: 996
		private List<IXmlNode> _childNodes;

		// Token: 0x040003E5 RID: 997
		private List<IXmlNode> _attributes;
	}
}
