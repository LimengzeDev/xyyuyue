using System;
using System.Data;
using System.IO;
using System.Text;
using System.Xml;

namespace YuYue.Common
{
	// Token: 0x02000024 RID: 36
	public class XmlUtility
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x00012CF8 File Offset: 0x00010EF8
		public XmlUtility(string XmlFile)
		{
			try
			{
				if (!File.Exists(XmlFile))
				{
					this.CreatXmlFile(XmlFile);
				}
				this.objXmlDoc.Load(XmlFile);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			this.strXmlFile = XmlFile;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00012D4C File Offset: 0x00010F4C
		protected void CreatXmlFile(string file)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(file, Encoding.UTF8);
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteStartElement("Root");
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Close();
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00012D7C File Offset: 0x00010F7C
		public DataSet GetData(string XmlPathNode)
		{
			DataSet ds = new DataSet();
			foreach (object obj in this.objXmlDoc.SelectNodes(XmlPathNode))
			{
				StringReader read = new StringReader(((XmlNode)obj).OuterXml);
				ds.ReadXml(read);
			}
			return ds;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00012DF0 File Offset: 0x00010FF0
		public DataSet GetDataSingle(string XmlPathNode)
		{
			DataSet dataSet = new DataSet();
			StringReader read = new StringReader(this.objXmlDoc.SelectSingleNode(XmlPathNode).OuterXml);
			dataSet.ReadXml(read);
			return dataSet;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00012E21 File Offset: 0x00011021
		public void Replace(string XmlPathNode, string Content)
		{
			this.objXmlDoc.SelectSingleNode(XmlPathNode).InnerText = Content;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00012E38 File Offset: 0x00011038
		public void Delete(string Node)
		{
			string mainNode = Node.Substring(0, Node.LastIndexOf("/"));
			this.objXmlDoc.SelectSingleNode(mainNode).RemoveChild(this.objXmlDoc.SelectSingleNode(Node));
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00012E78 File Offset: 0x00011078
		public void InsertNode(string MainNode, string ChildNode, string Element, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement objChildNode = this.objXmlDoc.CreateElement(ChildNode);
			xmlNode.AppendChild(objChildNode);
			XmlElement objElement = this.objXmlDoc.CreateElement(Element);
			objElement.InnerText = Content;
			objChildNode.AppendChild(objElement);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00012EC4 File Offset: 0x000110C4
		public void InsertElement(string MainNode, string Element, string Attrib, string AttribContent, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement objElement = this.objXmlDoc.CreateElement(Element);
			objElement.SetAttribute(Attrib, AttribContent);
			objElement.InnerText = Content;
			xmlNode.AppendChild(objElement);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00012F04 File Offset: 0x00011104
		public void InsertElement(string MainNode, string Element, string Content)
		{
			XmlNode xmlNode = this.objXmlDoc.SelectSingleNode(MainNode);
			XmlElement objElement = this.objXmlDoc.CreateElement(Element);
			objElement.InnerText = Content;
			xmlNode.AppendChild(objElement);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00012F38 File Offset: 0x00011138
		public void Save()
		{
			try
			{
				this.objXmlDoc.Save(this.strXmlFile);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			this.objXmlDoc = null;
		}

		// Token: 0x0400006D RID: 109
		protected string strXmlFile;

		// Token: 0x0400006E RID: 110
		protected XmlDocument objXmlDoc = new XmlDocument();
	}
}
