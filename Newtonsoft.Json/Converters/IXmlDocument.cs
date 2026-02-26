using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000EA RID: 234
	internal interface IXmlDocument : IXmlNode
	{
		// Token: 0x06000CA0 RID: 3232
		IXmlNode CreateComment(string text);

		// Token: 0x06000CA1 RID: 3233
		IXmlNode CreateTextNode(string text);

		// Token: 0x06000CA2 RID: 3234
		IXmlNode CreateCDataSection(string data);

		// Token: 0x06000CA3 RID: 3235
		IXmlNode CreateWhitespace(string text);

		// Token: 0x06000CA4 RID: 3236
		IXmlNode CreateSignificantWhitespace(string text);

		// Token: 0x06000CA5 RID: 3237
		IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);

		// Token: 0x06000CA6 RID: 3238
		IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset);

		// Token: 0x06000CA7 RID: 3239
		IXmlNode CreateProcessingInstruction(string target, string data);

		// Token: 0x06000CA8 RID: 3240
		IXmlElement CreateElement(string elementName);

		// Token: 0x06000CA9 RID: 3241
		IXmlElement CreateElement(string qualifiedName, string namespaceUri);

		// Token: 0x06000CAA RID: 3242
		IXmlNode CreateAttribute(string name, string value);

		// Token: 0x06000CAB RID: 3243
		IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000CAC RID: 3244
		IXmlElement DocumentElement { get; }
	}
}
