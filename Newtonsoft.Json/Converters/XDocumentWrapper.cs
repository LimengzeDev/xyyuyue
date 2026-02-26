using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F1 RID: 241
	internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x000331CC File Offset: 0x000313CC
		private XDocument Document
		{
			get
			{
				return (XDocument)base.WrappedNode;
			}
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000331D9 File Offset: 0x000313D9
		public XDocumentWrapper(XDocument document) : base(document)
		{
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000331E4 File Offset: 0x000313E4
		public override List<IXmlNode> ChildNodes
		{
			get
			{
				List<IXmlNode> childNodes = base.ChildNodes;
				if (this.Document.Declaration != null && (childNodes.Count == 0 || childNodes[0].NodeType != XmlNodeType.XmlDeclaration))
				{
					childNodes.Insert(0, new XDeclarationWrapper(this.Document.Declaration));
				}
				return childNodes;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x00033235 File Offset: 0x00031435
		protected override bool HasChildNodes
		{
			get
			{
				return base.HasChildNodes || this.Document.Declaration != null;
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003324F File Offset: 0x0003144F
		public IXmlNode CreateComment(string text)
		{
			return new XObjectWrapper(new XComment(text));
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0003325C File Offset: 0x0003145C
		public IXmlNode CreateTextNode(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00033269 File Offset: 0x00031469
		public IXmlNode CreateCDataSection(string data)
		{
			return new XObjectWrapper(new XCData(data));
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00033276 File Offset: 0x00031476
		public IXmlNode CreateWhitespace(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00033283 File Offset: 0x00031483
		public IXmlNode CreateSignificantWhitespace(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00033290 File Offset: 0x00031490
		public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			return new XDeclarationWrapper(new XDeclaration(version, encoding, standalone));
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0003329F File Offset: 0x0003149F
		public IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset)
		{
			return new XDocumentTypeWrapper(new XDocumentType(name, publicId, systemId, internalSubset));
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000332B0 File Offset: 0x000314B0
		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return new XProcessingInstructionWrapper(new XProcessingInstruction(target, data));
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000332BE File Offset: 0x000314BE
		public IXmlElement CreateElement(string elementName)
		{
			return new XElementWrapper(new XElement(elementName));
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x000332D0 File Offset: 0x000314D0
		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			return new XElementWrapper(new XElement(XName.Get(MiscellaneousUtils.GetLocalName(qualifiedName), namespaceUri)));
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x000332E8 File Offset: 0x000314E8
		public IXmlNode CreateAttribute(string name, string value)
		{
			return new XAttributeWrapper(new XAttribute(name, value));
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x000332FB File Offset: 0x000314FB
		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			return new XAttributeWrapper(new XAttribute(XName.Get(MiscellaneousUtils.GetLocalName(qualifiedName), namespaceUri), value));
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00033314 File Offset: 0x00031514
		public IXmlElement DocumentElement
		{
			get
			{
				if (this.Document.Root == null)
				{
					return null;
				}
				return new XElementWrapper(this.Document.Root);
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00033338 File Offset: 0x00031538
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			XDeclarationWrapper xdeclarationWrapper;
			if ((xdeclarationWrapper = (newChild as XDeclarationWrapper)) != null)
			{
				this.Document.Declaration = xdeclarationWrapper.Declaration;
				return xdeclarationWrapper;
			}
			return base.AppendChild(newChild);
		}
	}
}
