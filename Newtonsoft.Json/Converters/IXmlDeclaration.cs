using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EB RID: 235
	internal interface IXmlDeclaration : IXmlNode
	{
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000CAD RID: 3245
		string Version { get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000CAE RID: 3246
		// (set) Token: 0x06000CAF RID: 3247
		string Encoding { get; set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000CB0 RID: 3248
		// (set) Token: 0x06000CB1 RID: 3249
		string Standalone { get; set; }
	}
}
