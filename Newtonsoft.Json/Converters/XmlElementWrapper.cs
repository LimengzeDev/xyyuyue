using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E6 RID: 230
	internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x06000C82 RID: 3202 RVA: 0x00032D69 File Offset: 0x00030F69
		public XmlElementWrapper(XmlElement element) : base(element)
		{
			this._element = element;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00032D7C File Offset: 0x00030F7C
		public void SetAttributeNode(IXmlNode attribute)
		{
			XmlNodeWrapper xmlNodeWrapper = (XmlNodeWrapper)attribute;
			this._element.SetAttributeNode((XmlAttribute)xmlNodeWrapper.WrappedNode);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00032DA7 File Offset: 0x00030FA7
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return this._element.GetPrefixOfNamespace(namespaceUri);
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00032DB5 File Offset: 0x00030FB5
		public bool IsEmpty
		{
			get
			{
				return this._element.IsEmpty;
			}
		}

		// Token: 0x040003E0 RID: 992
		private readonly XmlElement _element;
	}
}
