using System;
using System.Xml;

namespace YuYue.Common
{
	// Token: 0x02000023 RID: 35
	public class XMLDoc
	{
		// Token: 0x17000016 RID: 22
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x000129DE File Offset: 0x00010BDE
		public string FilePath
		{
			set
			{
				this.xmlFileName = value;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000129E7 File Offset: 0x00010BE7
		public void OpenXML()
		{
			this.xmlDoc.Load(this.xmlFileName);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000129FC File Offset: 0x00010BFC
		public string GetXmlNodeValue(string strNode, string strAttribute)
		{
			string strReturn = "";
			try
			{
				XmlAttributeCollection xmlAttr = this.xmlDoc.SelectSingleNode(strNode).Attributes;
				for (int i = 0; i < xmlAttr.Count; i++)
				{
					if (xmlAttr.Item(i).Name == strAttribute)
					{
						strReturn = xmlAttr.Item(i).Value;
					}
				}
			}
			catch (XmlException ex)
			{
				throw ex;
			}
			return strReturn;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00012A68 File Offset: 0x00010C68
		public string GetXmlNodeValue(string strNode)
		{
			string strReturn = string.Empty;
			try
			{
				strReturn = this.xmlDoc.SelectSingleNode(strNode).InnerText;
			}
			catch (XmlException ex)
			{
				Console.WriteLine(ex.Message);
			}
			return strReturn;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00012AAC File Offset: 0x00010CAC
		public void SetXmlNodeValue(string xmlNodePath, string xmlNodeValue)
		{
			try
			{
				this.xmlDoc.SelectSingleNode(xmlNodePath).InnerText = xmlNodeValue;
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00012AE0 File Offset: 0x00010CE0
		public void SetXmlNodeValue(string xmlNodePath, string xmlNodeAttribute, string xmlNodeAttributeValue)
		{
			try
			{
				XmlAttributeCollection xmlAttr = this.xmlDoc.SelectSingleNode(xmlNodePath).Attributes;
				for (int i = 0; i < xmlAttr.Count; i++)
				{
					if (xmlAttr.Item(i).Name == xmlNodeAttribute)
					{
						xmlAttr.Item(i).Value = xmlNodeAttributeValue;
						break;
					}
				}
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00012B48 File Offset: 0x00010D48
		public XmlNode GetXmlRoot()
		{
			return this.xmlDoc.DocumentElement;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00012B58 File Offset: 0x00010D58
		public void AddParentNode(string parentNode)
		{
			XmlNode xmlRoot = this.GetXmlRoot();
			XmlNode parentXmlNode = this.xmlDoc.CreateElement(parentNode);
			xmlRoot.AppendChild(parentXmlNode);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00012B80 File Offset: 0x00010D80
		public void AddChildNode(string parentNodePath, string childNodePath)
		{
			XmlNode xmlNode = this.xmlDoc.SelectSingleNode(parentNodePath);
			XmlNode childXmlNode = this.xmlDoc.CreateElement(childNodePath);
			xmlNode.AppendChild(childXmlNode);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00012BB0 File Offset: 0x00010DB0
		public void AddAttribute(string NodePath, string NodeAttribute)
		{
			XmlAttribute nodeAttribute = this.xmlDoc.CreateAttribute(NodeAttribute);
			this.xmlDoc.SelectSingleNode(NodePath).Attributes.Append(nodeAttribute);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00012BE4 File Offset: 0x00010DE4
		public void DeleteAttribute(string NodePath, string NodeAttribute, string NodeAttributeValue)
		{
			foreach (object obj in this.xmlDoc.SelectSingleNode(NodePath).ChildNodes)
			{
				XmlElement xe = (XmlElement)((XmlNode)obj);
				if (xe.GetAttribute(NodeAttribute) == NodeAttributeValue)
				{
					xe.RemoveAttribute(NodeAttribute);
				}
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00012C5C File Offset: 0x00010E5C
		public void DeleteXmlNode(string tempXmlNode)
		{
			XmlNode xmlNodePath = this.xmlDoc.SelectSingleNode(tempXmlNode);
			xmlNodePath.ParentNode.RemoveChild(xmlNodePath);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00012C84 File Offset: 0x00010E84
		public void SaveXmlDocument()
		{
			try
			{
				this.xmlDoc.Save(this.xmlFileName);
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00012CB8 File Offset: 0x00010EB8
		public void SaveXmlDocument(string tempXMLFilePath)
		{
			try
			{
				this.xmlDoc.Save(tempXMLFilePath);
			}
			catch (XmlException ex)
			{
				throw ex;
			}
		}

		// Token: 0x0400006B RID: 107
		private XmlDocument xmlDoc = new XmlDocument();

		// Token: 0x0400006C RID: 108
		private string xmlFileName;
	}
}
