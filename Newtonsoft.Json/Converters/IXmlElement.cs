using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000ED RID: 237
	internal interface IXmlElement : IXmlNode
	{
		// Token: 0x06000CB6 RID: 3254
		void SetAttributeNode(IXmlNode attribute);

		// Token: 0x06000CB7 RID: 3255
		string GetPrefixOfNamespace(string namespaceUri);

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000CB8 RID: 3256
		bool IsEmpty { get; }
	}
}
