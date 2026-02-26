using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E7 RID: 231
	internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
	{
		// Token: 0x06000C86 RID: 3206 RVA: 0x00032DC2 File Offset: 0x00030FC2
		public XmlDeclarationWrapper(XmlDeclaration declaration) : base(declaration)
		{
			this._declaration = declaration;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00032DD2 File Offset: 0x00030FD2
		public string Version
		{
			get
			{
				return this._declaration.Version;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00032DDF File Offset: 0x00030FDF
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00032DEC File Offset: 0x00030FEC
		public string Encoding
		{
			get
			{
				return this._declaration.Encoding;
			}
			set
			{
				this._declaration.Encoding = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00032DFA File Offset: 0x00030FFA
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x00032E07 File Offset: 0x00031007
		public string Standalone
		{
			get
			{
				return this._declaration.Standalone;
			}
			set
			{
				this._declaration.Standalone = value;
			}
		}

		// Token: 0x040003E1 RID: 993
		private readonly XmlDeclaration _declaration;
	}
}
