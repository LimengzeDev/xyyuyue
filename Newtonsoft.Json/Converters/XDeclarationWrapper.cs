using System;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EF RID: 239
	internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x00033122 File Offset: 0x00031322
		internal XDeclaration Declaration { get; }

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0003312A File Offset: 0x0003132A
		public XDeclarationWrapper(XDeclaration declaration) : base(null)
		{
			this.Declaration = declaration;
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0003313A File Offset: 0x0003133A
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.XmlDeclaration;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0003313E File Offset: 0x0003133E
		public string Version
		{
			get
			{
				return this.Declaration.Version;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x0003314B File Offset: 0x0003134B
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x00033158 File Offset: 0x00031358
		public string Encoding
		{
			get
			{
				return this.Declaration.Encoding;
			}
			set
			{
				this.Declaration.Encoding = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x00033166 File Offset: 0x00031366
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x00033173 File Offset: 0x00031373
		public string Standalone
		{
			get
			{
				return this.Declaration.Standalone;
			}
			set
			{
				this.Declaration.Standalone = value;
			}
		}
	}
}
