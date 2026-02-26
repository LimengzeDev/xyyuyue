using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000F0 RID: 240
	internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode
	{
		// Token: 0x06000CCB RID: 3275 RVA: 0x00033181 File Offset: 0x00031381
		public XDocumentTypeWrapper(XDocumentType documentType) : base(documentType)
		{
			this._documentType = documentType;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x00033191 File Offset: 0x00031391
		public string Name
		{
			get
			{
				return this._documentType.Name;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0003319E File Offset: 0x0003139E
		public string System
		{
			get
			{
				return this._documentType.SystemId;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x000331AB File Offset: 0x000313AB
		public string Public
		{
			get
			{
				return this._documentType.PublicId;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x000331B8 File Offset: 0x000313B8
		public string InternalSubset
		{
			get
			{
				return this._documentType.InternalSubset;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x000331C5 File Offset: 0x000313C5
		public override string LocalName
		{
			get
			{
				return "DOCTYPE";
			}
		}

		// Token: 0x040003E7 RID: 999
		private readonly XDocumentType _documentType;
	}
}
