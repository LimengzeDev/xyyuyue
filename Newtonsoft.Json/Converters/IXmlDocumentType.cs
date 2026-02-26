using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EC RID: 236
	internal interface IXmlDocumentType : IXmlNode
	{
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000CB2 RID: 3250
		string Name { get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000CB3 RID: 3251
		string System { get; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000CB4 RID: 3252
		string Public { get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000CB5 RID: 3253
		string InternalSubset { get; }
	}
}
