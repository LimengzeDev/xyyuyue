using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E5 RID: 229
	internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode
	{
		// Token: 0x06000C74 RID: 3188 RVA: 0x00032C3E File Offset: 0x00030E3E
		public XmlDocumentWrapper(XmlDocument document) : base(document)
		{
			this._document = document;
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00032C4E File Offset: 0x00030E4E
		public IXmlNode CreateComment(string data)
		{
			return new XmlNodeWrapper(this._document.CreateComment(data));
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00032C61 File Offset: 0x00030E61
		public IXmlNode CreateTextNode(string text)
		{
			return new XmlNodeWrapper(this._document.CreateTextNode(text));
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00032C74 File Offset: 0x00030E74
		public IXmlNode CreateCDataSection(string data)
		{
			return new XmlNodeWrapper(this._document.CreateCDataSection(data));
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00032C87 File Offset: 0x00030E87
		public IXmlNode CreateWhitespace(string text)
		{
			return new XmlNodeWrapper(this._document.CreateWhitespace(text));
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00032C9A File Offset: 0x00030E9A
		public IXmlNode CreateSignificantWhitespace(string text)
		{
			return new XmlNodeWrapper(this._document.CreateSignificantWhitespace(text));
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00032CAD File Offset: 0x00030EAD
		public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			return new XmlDeclarationWrapper(this._document.CreateXmlDeclaration(version, encoding, standalone));
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00032CC2 File Offset: 0x00030EC2
		public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset)
		{
			return new XmlDocumentTypeWrapper(this._document.CreateDocumentType(name, publicId, systemId, null));
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00032CD8 File Offset: 0x00030ED8
		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return new XmlNodeWrapper(this._document.CreateProcessingInstruction(target, data));
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00032CEC File Offset: 0x00030EEC
		public IXmlElement CreateElement(string elementName)
		{
			return new XmlElementWrapper(this._document.CreateElement(elementName));
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00032CFF File Offset: 0x00030EFF
		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			return new XmlElementWrapper(this._document.CreateElement(qualifiedName, namespaceUri));
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00032D13 File Offset: 0x00030F13
		public IXmlNode CreateAttribute(string name, string value)
		{
			return new XmlNodeWrapper(this._document.CreateAttribute(name))
			{
				Value = value
			};
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00032D2D File Offset: 0x00030F2D
		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			return new XmlNodeWrapper(this._document.CreateAttribute(qualifiedName, namespaceUri))
			{
				Value = value
			};
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00032D48 File Offset: 0x00030F48
		public IXmlElement DocumentElement
		{
			get
			{
				if (this._document.DocumentElement == null)
				{
					return null;
				}
				return new XmlElementWrapper(this._document.DocumentElement);
			}
		}

		// Token: 0x040003DF RID: 991
		private readonly XmlDocument _document;
	}
}
