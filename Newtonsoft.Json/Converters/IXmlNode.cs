using System;
using System.Collections.Generic;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EE RID: 238
	internal interface IXmlNode
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000CB9 RID: 3257
		XmlNodeType NodeType { get; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000CBA RID: 3258
		string LocalName { get; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000CBB RID: 3259
		List<IXmlNode> ChildNodes { get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000CBC RID: 3260
		List<IXmlNode> Attributes { get; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000CBD RID: 3261
		IXmlNode ParentNode { get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000CBE RID: 3262
		// (set) Token: 0x06000CBF RID: 3263
		string Value { get; set; }

		// Token: 0x06000CC0 RID: 3264
		IXmlNode AppendChild(IXmlNode newChild);

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000CC1 RID: 3265
		string NamespaceUri { get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000CC2 RID: 3266
		object WrappedNode { get; }
	}
}
