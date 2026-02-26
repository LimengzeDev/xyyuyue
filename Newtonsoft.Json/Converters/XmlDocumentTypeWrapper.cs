using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E8 RID: 232
	internal class XmlDocumentTypeWrapper : XmlNodeWrapper, IXmlDocumentType, IXmlNode
	{
		// Token: 0x06000C8C RID: 3212 RVA: 0x00032E15 File Offset: 0x00031015
		public XmlDocumentTypeWrapper(XmlDocumentType documentType) : base(documentType)
		{
			this._documentType = documentType;
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00032E25 File Offset: 0x00031025
		public string Name
		{
			get
			{
				return this._documentType.Name;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00032E32 File Offset: 0x00031032
		public string System
		{
			get
			{
				return this._documentType.SystemId;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00032E3F File Offset: 0x0003103F
		public string Public
		{
			get
			{
				return this._documentType.PublicId;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00032E4C File Offset: 0x0003104C
		public string InternalSubset
		{
			get
			{
				return this._documentType.InternalSubset;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00032E59 File Offset: 0x00031059
		public override string LocalName
		{
			get
			{
				return "DOCTYPE";
			}
		}

		// Token: 0x040003E2 RID: 994
		private readonly XmlDocumentType _documentType;
	}
}
