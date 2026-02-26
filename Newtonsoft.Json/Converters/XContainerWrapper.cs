using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F5 RID: 245
	internal class XContainerWrapper : XObjectWrapper
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0003344B File Offset: 0x0003164B
		private XContainer Container
		{
			get
			{
				return (XContainer)base.WrappedNode;
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00033458 File Offset: 0x00031658
		public XContainerWrapper(XContainer container) : base(container)
		{
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x00033464 File Offset: 0x00031664
		public override List<IXmlNode> ChildNodes
		{
			get
			{
				if (this._childNodes == null)
				{
					if (!this.HasChildNodes)
					{
						this._childNodes = XmlNodeConverter.EmptyChildNodes;
					}
					else
					{
						this._childNodes = new List<IXmlNode>();
						foreach (XNode node in this.Container.Nodes())
						{
							this._childNodes.Add(XContainerWrapper.WrapNode(node));
						}
					}
				}
				return this._childNodes;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x000334F0 File Offset: 0x000316F0
		protected virtual bool HasChildNodes
		{
			get
			{
				return this.Container.LastNode != null;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00033500 File Offset: 0x00031700
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Container.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Container.Parent);
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00033524 File Offset: 0x00031724
		internal static IXmlNode WrapNode(XObject node)
		{
			XDocument document;
			if ((document = (node as XDocument)) != null)
			{
				return new XDocumentWrapper(document);
			}
			XElement element;
			if ((element = (node as XElement)) != null)
			{
				return new XElementWrapper(element);
			}
			XContainer container;
			if ((container = (node as XContainer)) != null)
			{
				return new XContainerWrapper(container);
			}
			XProcessingInstruction processingInstruction;
			if ((processingInstruction = (node as XProcessingInstruction)) != null)
			{
				return new XProcessingInstructionWrapper(processingInstruction);
			}
			XText text;
			if ((text = (node as XText)) != null)
			{
				return new XTextWrapper(text);
			}
			XComment text2;
			if ((text2 = (node as XComment)) != null)
			{
				return new XCommentWrapper(text2);
			}
			XAttribute attribute;
			if ((attribute = (node as XAttribute)) != null)
			{
				return new XAttributeWrapper(attribute);
			}
			XDocumentType documentType;
			if ((documentType = (node as XDocumentType)) != null)
			{
				return new XDocumentTypeWrapper(documentType);
			}
			return new XObjectWrapper(node);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000335C7 File Offset: 0x000317C7
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			this.Container.Add(newChild.WrappedNode);
			this._childNodes = null;
			return newChild;
		}

		// Token: 0x040003E8 RID: 1000
		private List<IXmlNode> _childNodes;
	}
}
