using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;

namespace YuYue.Common
{
	// Token: 0x02000022 RID: 34
	public class WordMLHelper
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000EF19 File Offset: 0x0000D119
		public string WordWidth
		{
			get
			{
				return ConfigurationSettings.AppSettings["WordWidth"].ToString();
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000EF2F File Offset: 0x0000D12F
		public string WordHeight
		{
			get
			{
				return ConfigurationSettings.AppSettings["WordHeight"].ToString();
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000EF45 File Offset: 0x0000D145
		public XmlNamespaceManager Nsmgr
		{
			get
			{
				return this.nsmgr;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000EF50 File Offset: 0x0000D150
		public void CreateXmlDom(string xmlPath)
		{
			this.xdoc = new XmlDocument();
			this.xdoc.Load(xmlPath);
			this.nsmgr = new XmlNamespaceManager(this.xdoc.NameTable);
			this.nsmgr.AddNamespace("w", "http://schemas.microsoft.com/office/word/2003/wordml");
			this.nsmgr.AddNamespace("v", "urn:schemas-microsoft-com:vml");
			this.nsmgr.AddNamespace("aml", "http://schemas.microsoft.com/aml/2001/core");
			this.nsmgr.AddNamespace("wx", "http://schemas.microsoft.com/office/word/2003/auxHint");
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000EFE0 File Offset: 0x0000D1E0
		public string GetDocSection()
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:body", this.nsmgr);
			StringBuilder sb = new StringBuilder();
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				sb.Append(node.InnerXml);
			}
			return sb.ToString();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000F05C File Offset: 0x0000D25C
		private void SetTablesHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables, string currKey)
		{
			XmlElement tagtable = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
			node.AppendChild(tagtable);
			this.SetImportTableBorder(ref xdoc, ref tagtable);
			XmlElement tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
			tagtable.AppendChild(tagtr);
			foreach (string headstr in wordtables[currKey].TableHeads)
			{
				this.SetTableTitle(ref tagtr, headstr);
			}
			for (int i = 0; i < wordtables[currKey].TableValues.GetLength(0); i++)
			{
				tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
				tagtable.AppendChild(tagtr);
				for (int j = 0; j < wordtables[currKey].TableValues.GetLength(1); j++)
				{
					string content = wordtables[currKey].TableValues[i, j];
					this.SetTableContent(ref tagtr, content);
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000F174 File Offset: 0x0000D374
		public void MerginDoc(ArrayList sectList)
		{
			XmlNode rootNode = this.xdoc.SelectSingleNode("//w:body", this.nsmgr);
			if (rootNode != null)
			{
				rootNode.RemoveAll();
				foreach (object obj in sectList)
				{
					string section = (string)obj;
					XmlNode xmlNode = rootNode;
					xmlNode.InnerXml += section;
				}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000F1F4 File Offset: 0x0000D3F4
		public void ReplaceNodeText(Dictionary<string, string> bookNameValues)
		{
			foreach (object obj in this.xdoc.SelectNodes("//w:t", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (node.InnerText.Trim() != "" && bookNameValues.ContainsKey(node.InnerText.Trim()))
				{
					string keyValue = node.InnerText.Trim();
					bookNameValues.TryGetValue(node.InnerText.Trim(), out keyValue);
					string[] contents = keyValue.Split(new string[]
					{
						"\n"
					}, StringSplitOptions.RemoveEmptyEntries);
					if (contents.Length > 1)
					{
						node.InnerText = "";
						for (int i = 0; i < contents.Length; i++)
						{
							XmlNode nodeText = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
							nodeText.Value = contents[i];
							node.AppendChild(nodeText);
							if (i != contents.Length - 1)
							{
								XmlNode node2 = this.xdoc.CreateElement("w:br", "http://schemas.microsoft.com/office/word/2003/wordml");
								node.AppendChild(node2);
							}
						}
					}
					else
					{
						node.InnerText = keyValue;
					}
				}
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000F360 File Offset: 0x0000D560
		public string ReplaceNodeText(XmlNode rootNode, Dictionary<string, string> bookNameValues)
		{
			foreach (object obj in rootNode.SelectNodes("//w:t", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (node.InnerText.Trim() != "" && bookNameValues.ContainsKey(node.InnerText.Trim()))
				{
					string keyValue = node.InnerText.Trim();
					bookNameValues.TryGetValue(node.InnerText.Trim(), out keyValue);
					node.InnerText = keyValue;
				}
			}
			return rootNode.OuterXml;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000F414 File Offset: 0x0000D614
		public void DeleteNode(string key)
		{
			foreach (object obj in this.xdoc.SelectNodes("//w:t", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (node.InnerText.Trim() != "" && node.InnerText.Trim() == key)
				{
					XmlNode parentNode = node.ParentNode;
					while (parentNode.Name != "w:tr")
					{
						parentNode = parentNode.ParentNode;
					}
					if (parentNode.Name == "w:tr")
					{
						parentNode.ParentNode.RemoveChild(parentNode);
					}
				}
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		public void ReplaceNodeTable(DataTable dtStudents, Dictionary<string, string> bookmarks)
		{
			XmlNodeList xmlNodeList = this.xdoc.SelectNodes("//w:tbl", this.nsmgr);
			Dictionary<string, string> keyValues = new Dictionary<string, string>();
			foreach (object obj in xmlNodeList)
			{
				XmlNode node = (XmlNode)obj;
				foreach (object obj2 in node.ChildNodes)
				{
					XmlNode childNode = (XmlNode)obj2;
					if (childNode.Name == "w:tr")
					{
						string copyXml = childNode.InnerXml;
						foreach (object obj3 in dtStudents.Rows)
						{
							DataRow row = (DataRow)obj3;
							keyValues.Clear();
							foreach (KeyValuePair<string, string> mark in bookmarks)
							{
								keyValues.Add(mark.Key, row[mark.Value].ToString());
							}
							XmlNode xmlNode = node;
							xmlNode.InnerXml += this.ReplaceNodeText(childNode, keyValues);
							childNode.InnerXml = copyXml;
						}
					}
				}
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
		public void InsertImage(string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectNodes("//w:t", this.nsmgr);
			int index = 1;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xnode = (XmlNode)obj;
				if (xnode.InnerText.Trim() != "" && wordPic.ContainsKey(xnode.InnerText))
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xnode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						if (parentNode.Name == "w:r")
						{
							parentNode.RemoveAll();
							XmlNode pictNode = this.CreateBarCode(parentNode, wordPic[xnode.InnerText].PicPath, wordPic[xnode.InnerText].Height, wordPic[xnode.InnerText].Width, this.nsmgr.LookupNamespace("w"), index++);
							parentNode.AppendChild(pictNode);
						}
					}
					else
					{
						xnode.InnerText = defaultPicName;
					}
				}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000F810 File Offset: 0x0000DA10
		public void InsertImage(string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName, int i)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			foreach (object obj in this.xdoc.DocumentElement.SelectNodes("//w:t", this.nsmgr))
			{
				XmlNode xnode = (XmlNode)obj;
				if (xnode.InnerText.Trim() != "" && wordPic.ContainsKey(xnode.InnerText))
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xnode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						if (parentNode.Name == "w:r")
						{
							parentNode.RemoveAll();
							XmlNode pictNode = this.CreateBarCode(parentNode, wordPic[xnode.InnerText].PicPath, wordPic[xnode.InnerText].Height, wordPic[xnode.InnerText].Width, this.nsmgr.LookupNamespace("w"), i);
							parentNode.AppendChild(pictNode);
						}
					}
					else
					{
						xnode.InnerText = defaultPicName;
					}
				}
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000F958 File Offset: 0x0000DB58
		public void InsertImage(XmlNode rootNode, string ImagePath, Dictionary<string, WordMLHelper.WordPic> wordPic, bool ExistsPicture, string defaultPicName, int i)
		{
			XmlNameTable nameTable = this.xdoc.NameTable;
			foreach (object obj in rootNode.SelectNodes("//w:t", this.nsmgr))
			{
				XmlNode xnode = (XmlNode)obj;
				if (xnode.InnerText.Trim() != "" && wordPic.ContainsKey(xnode.InnerText))
				{
					if (ExistsPicture)
					{
						XmlNode parentNode = xnode.ParentNode;
						while (parentNode.Name != "w:r")
						{
							parentNode = parentNode.ParentNode;
						}
						if (parentNode.Name == "w:r")
						{
							parentNode.RemoveAll();
							XmlNode pictNode = this.CreateBarCode(parentNode, wordPic[xnode.InnerText].PicPath, wordPic[xnode.InnerText].Height, wordPic[xnode.InnerText].Width, this.nsmgr.LookupNamespace("w"), i);
							parentNode.AppendChild(pictNode);
						}
					}
					else
					{
						xnode.InnerText = defaultPicName;
					}
				}
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000FA98 File Offset: 0x0000DC98
		private XmlNode CreateBarCode(XmlNode node, string spath, int height, int width, string strURI, int index)
		{
			if (spath != "")
			{
				string ImageCode = this.Module64String(spath);
				Image image = Image.FromFile(spath);
				int w = width;
				int h = height;
				image.Dispose();
				XmlElement pict = node.OwnerDocument.CreateElement("w:pict", strURI);
				XmlElement shapetype = node.OwnerDocument.CreateElement("v", "shapetype", "urn:schemas-microsoft-com:vml");
				XmlAttribute id = node.OwnerDocument.CreateAttribute("id");
				id.Value = "_x0000_t" + index.ToString();
				shapetype.Attributes.Append(id);
				XmlElement binData = node.OwnerDocument.CreateElement("w:binData", strURI);
				XmlAttribute wName = node.OwnerDocument.CreateAttribute("w:name", strURI);
				wName.Value = "wordml://0300000" + index.ToString() + ".png";
				binData.Attributes.Append(wName);
				binData.InnerText = ImageCode;
				XmlElement shape = node.OwnerDocument.CreateElement("v", "shape", "urn:schemas-microsoft-com:vml");
				XmlAttribute style = node.OwnerDocument.CreateAttribute("style");
				style.Value = string.Concat(new string[]
				{
					"width:",
					w.ToString(),
					"px;height:",
					h.ToString(),
					"px"
				});
				XmlElement imagedata = node.OwnerDocument.CreateElement("v", "imagedata", "urn:schemas-microsoft-com:vml");
				XmlAttribute src = node.OwnerDocument.CreateAttribute("src");
				src.Value = "wordml://0300000" + index.ToString() + ".png";
				imagedata.Attributes.Append(src);
				XmlAttribute shapeid = node.OwnerDocument.CreateAttribute("id");
				shapeid.Value = "_x0000_t" + index.ToString();
				shape.Attributes.Append(shapeid);
				shape.Attributes.Append(style);
				shape.AppendChild(imagedata);
				pict.AppendChild(shapetype);
				pict.AppendChild(binData);
				pict.AppendChild(shape);
				return pict;
			}
			return null;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000FCC8 File Offset: 0x0000DEC8
		private XmlNode CreateBarCode(XmlNode node, string spath, int height, int width, string strURI)
		{
			if (spath != "")
			{
				string ImageCode = this.Module64String(spath);
				Image image = Image.FromFile(spath);
				int w = width;
				int h = height;
				image.Dispose();
				XmlElement pict = node.OwnerDocument.CreateElement("w:pict", strURI);
				XmlElement shapetype = node.OwnerDocument.CreateElement("v", "shapetype", "urn:schemas-microsoft-com:vml");
				XmlAttribute id = node.OwnerDocument.CreateAttribute("id");
				id.Value = "_x0000_t75";
				shapetype.Attributes.Append(id);
				XmlElement binData = node.OwnerDocument.CreateElement("w:binData", strURI);
				XmlAttribute wName = node.OwnerDocument.CreateAttribute("w:name", strURI);
				wName.Value = "wordml://03000001.png";
				binData.Attributes.Append(wName);
				binData.InnerText = ImageCode;
				XmlElement shape = node.OwnerDocument.CreateElement("v", "shape", "urn:schemas-microsoft-com:vml");
				XmlAttribute style = node.OwnerDocument.CreateAttribute("style");
				style.Value = string.Concat(new string[]
				{
					"width:",
					w.ToString(),
					"px;height:",
					h.ToString(),
					"px"
				});
				XmlElement imagedata = node.OwnerDocument.CreateElement("v", "imagedata", "urn:schemas-microsoft-com:vml");
				XmlAttribute src = node.OwnerDocument.CreateAttribute("src");
				src.Value = "wordml://03000001.png";
				imagedata.Attributes.Append(src);
				XmlAttribute shapeid = node.OwnerDocument.CreateAttribute("id");
				shapeid.Value = "_x0000_t75";
				shape.Attributes.Append(shapeid);
				shape.Attributes.Append(style);
				shape.AppendChild(imagedata);
				pict.AppendChild(shapetype);
				pict.AppendChild(binData);
				pict.AppendChild(shape);
				return pict;
			}
			return null;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		private string Module64String(string strPath)
		{
			FileStream fs = new FileStream(strPath, FileMode.Open);
			byte[] b = new byte[fs.Length];
			fs.Position = 0L;
			fs.Read(b, 0, (int)fs.Length);
			fs.Close();
			object obj = Convert.ToBase64String(b);
			fs.Close();
			fs.Dispose();
			return obj.ToString();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000FF18 File Offset: 0x0000E118
		public void AddCell(int count, int nCount = 2)
		{
			XmlNode tblNode = this.xdoc.DocumentElement.SelectSingleNode("//w:body//w:tbl", this.nsmgr);
			if (tblNode.SelectNodes("w:tc", this.nsmgr).Count >= count)
			{
				return;
			}
			XmlNode tagtr = tblNode.SelectNodes("w:tr", this.nsmgr)[0];
			count -= nCount;
			if (count % nCount == 0)
			{
				count /= nCount;
			}
			else
			{
				count = count / nCount + 1;
			}
			for (int i = 0; i < count; i++)
			{
				XmlNode newtagtr = tagtr.Clone();
				tblNode.AppendChild(newtagtr);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000FFA8 File Offset: 0x0000E1A8
		public void InsertStudentInfo(List<WordMLHelper.BM_UserPicInfos> userpicinfoList, string studentinfoTemplate)
		{
			int i = 0;
			foreach (WordMLHelper.BM_UserPicInfos userinfopic in userpicinfoList)
			{
				XmlNode tcNode = this.GetCurrentNode(i, 2);
				tcNode.InnerXml = studentinfoTemplate;
				Dictionary<string, string> wordTexts = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> wordPic = new Dictionary<string, WordMLHelper.WordPic>();
				WordMLHelper.WordPic myWordPic = new WordMLHelper.WordPic();
				wordTexts.Clear();
				wordTexts.Add("cnname", userinfopic.CnName);
				wordTexts.Add("entranceid", userinfopic.EntranceId);
				wordTexts.Add("cardid", userinfopic.CardId);
				wordTexts.Add("seatnumber", userinfopic.SeatNumber.ToString());
				wordTexts.Add("course", userinfopic.Courses);
				this.ReplaceNodeText(wordTexts);
				string photoPath = userinfopic.PhotoPath;
				myWordPic.Height = int.Parse(this.WordHeight);
				myWordPic.Width = int.Parse(this.WordWidth);
				myWordPic.PicPath = photoPath;
				wordPic.Clear();
				wordPic.Add("studentphoto", myWordPic);
				if (File.Exists(photoPath))
				{
					this.InsertImage(tcNode, photoPath, wordPic, true, "", i + 1);
				}
				else
				{
					this.InsertImage(tcNode, photoPath, wordPic, false, "照片", i + 1);
				}
				i++;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00010120 File Offset: 0x0000E320
		public void InsertStudentInfos(List<WordMLHelper.PKC_UserPicInfos> userpicinfoList, string studentinfoTemplate)
		{
			int i = 0;
			foreach (WordMLHelper.PKC_UserPicInfos userinfopic in userpicinfoList)
			{
				XmlNode tcNode = this.GetCurrentNode(i, 2);
				tcNode.InnerXml = studentinfoTemplate;
				Dictionary<string, string> wordTexts = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> wordPic = new Dictionary<string, WordMLHelper.WordPic>();
				WordMLHelper.WordPic myWordPic = new WordMLHelper.WordPic();
				wordTexts.Clear();
				wordTexts.Add("TestName", userinfopic.TestName);
				wordTexts.Add("StudentName", userinfopic.StudentName);
				wordTexts.Add("TicketNumber", userinfopic.TicketNumber);
				wordTexts.Add("RoomTitle", userinfopic.RoomTitle);
				wordTexts.Add("SeatNumber", userinfopic.SeatNumber.ToString());
				this.ReplaceNodeText(wordTexts);
				string photoPath = userinfopic.PhotoPath;
				myWordPic.Height = int.Parse(this.WordHeight);
				myWordPic.Width = int.Parse(this.WordWidth);
				myWordPic.PicPath = photoPath;
				wordPic.Clear();
				wordPic.Add("Pic", myWordPic);
				if (File.Exists(photoPath))
				{
					this.InsertImage(tcNode, photoPath, wordPic, true, "", i + 1);
				}
				else
				{
					this.InsertImage(tcNode, photoPath, wordPic, false, "照片", i + 1);
				}
				i++;
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00010298 File Offset: 0x0000E498
		public void InsertStudentInfoss(DataTable tbl, string studentinfoTemplate)
		{
			Dictionary<string, WordMLHelper.WordTable> dictionary = new Dictionary<string, WordMLHelper.WordTable>();
			int i = 0;
			this.GetCurrentNode(i, 2).InnerXml = studentinfoTemplate;
			dictionary.Clear();
			Dictionary<string, string> bookmarks = new Dictionary<string, string>();
			foreach (object obj in tbl.Columns)
			{
				DataColumn column = (DataColumn)obj;
				bookmarks.Add(column.ColumnName, column.ColumnName);
			}
			this.ReplaceNodeTable(tbl, bookmarks);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00010328 File Offset: 0x0000E528
		public XmlNode GetCurrentNode(int cellindex, int nCount = 2)
		{
			XmlNodeList xmlNodeList = this.xdoc.DocumentElement.SelectSingleNode("//w:body//w:tbl", this.nsmgr).SelectNodes("w:tr", this.nsmgr);
			int i = 1;
			int j = cellindex;
			foreach (object obj in xmlNodeList)
			{
				XmlNode trNode = (XmlNode)obj;
				if (cellindex < i * nCount)
				{
					using (IEnumerator enumerator2 = trNode.SelectNodes("w:tc", this.nsmgr).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							XmlNode currNode = (XmlNode)obj2;
							if (j % nCount == 0)
							{
								return currNode;
							}
							j++;
						}
						break;
					}
				}
				i++;
			}
			return null;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00010418 File Offset: 0x0000E618
		public void SetNodeText(Dictionary<string, string> bookmarks)
		{
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTexts(this.xdoc, node, bookmarks);
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00010488 File Offset: 0x0000E688
		public void SetNodeTextDataSet(DataSet ds)
		{
			Dictionary<string, string> bookmarkValues = new Dictionary<string, string>();
			foreach (object obj in ds.Tables)
			{
				DataTable dt = (DataTable)obj;
				foreach (object obj2 in dt.Columns)
				{
					DataColumn dc = (DataColumn)obj2;
					if (dt.Rows.Count > 0)
					{
						bookmarkValues.Add(dt.TableName + "_" + dc.ColumnName, dt.Rows[0][dc.ColumnName].ToString());
					}
				}
			}
			this.SetNodeText(bookmarkValues);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00010580 File Offset: 0x0000E780
		public void SetNodeTextDataTable(DataTable dt)
		{
			Dictionary<string, string> bookmarkValues = new Dictionary<string, string>();
			foreach (object obj in dt.Columns)
			{
				DataColumn dc = (DataColumn)obj;
				if (dt.Rows.Count > 0)
				{
					bookmarkValues.Add(dt.TableName + "_" + dc.ColumnName, dt.Rows[0][dc.ColumnName].ToString());
				}
			}
			this.SetNodeText(bookmarkValues);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00010628 File Offset: 0x0000E828
		public void SetNodeTable(Dictionary<string, DataTable> tables)
		{
			Dictionary<string, WordMLHelper.WordTable> wordtables = new Dictionary<string, WordMLHelper.WordTable>();
			foreach (KeyValuePair<string, DataTable> table in tables)
			{
				wordtables.Add(table.Key, WordMLHelper.WordTable.GetWordTabelFromDataTable(table.Value));
			}
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000106F4 File Offset: 0x0000E8F4
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00010764 File Offset: 0x0000E964
		public void SetNodeTable(Dictionary<string, DataTable> tables, bool IsHorizontal)
		{
			Dictionary<string, WordMLHelper.WordTable> wordtables = new Dictionary<string, WordMLHelper.WordTable>();
			foreach (KeyValuePair<string, DataTable> table in tables)
			{
				wordtables.Add(table.Key, WordMLHelper.WordTable.GetWordTabelFromDataTable(table.Value));
			}
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, wordtables);
				}
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00010844 File Offset: 0x0000EA44
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables, bool IsHorizontal)
		{
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, wordtables);
				}
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x000108C8 File Offset: 0x0000EAC8
		public void SetNodeTable(Dictionary<string, DataTable> tables, bool IsHorizontal, bool ExistPicture)
		{
			Dictionary<string, WordMLHelper.WordTable> wordtables = new Dictionary<string, WordMLHelper.WordTable>();
			foreach (KeyValuePair<string, DataTable> table in tables)
			{
				wordtables.Add(table.Key, WordMLHelper.WordTable.GetWordTabelFromDataTable(table.Value));
			}
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (ExistPicture)
				{
					if (IsHorizontal)
					{
						this.SetBookMarkTablesPictureHorizontal(this.xdoc, node, wordtables);
					}
					else
					{
						this.SetBookMarkTablesPictureVertical(this.xdoc, node, wordtables);
					}
				}
				else if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, wordtables);
				}
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000109D0 File Offset: 0x0000EBD0
		public void SetNodeTable(Dictionary<string, WordMLHelper.WordTable> wordtables, bool IsHorizontal, bool ExistPicture)
		{
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				if (ExistPicture)
				{
					if (IsHorizontal)
					{
						this.SetBookMarkTablesPictureHorizontal(this.xdoc, node, wordtables);
					}
					else
					{
						this.SetBookMarkTablesPictureVertical(this.xdoc, node, wordtables);
					}
				}
				else if (IsHorizontal)
				{
					this.SetBookMarkTablesHorizontal(this.xdoc, node, wordtables);
				}
				else
				{
					this.SetBookMarkTablesVertical(this.xdoc, node, wordtables);
				}
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00010A7C File Offset: 0x0000EC7C
		public void SetNodePic(Dictionary<string, WordMLHelper.WordPic> picpaths)
		{
			foreach (object obj in this.xdoc.SelectNodes("//aml:annotation[@w:type='Word.Bookmark.Start']", this.nsmgr))
			{
				XmlNode node = (XmlNode)obj;
				this.SetBookMarkPics(this.xdoc, node, picpaths);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00010AEC File Offset: 0x0000ECEC
		public void Save(string docPath)
		{
			this.xdoc.Save(docPath);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00010AFC File Offset: 0x0000ECFC
		private void SetBookMarkTexts(XmlDocument xdoc, XmlNode node, Dictionary<string, string> bookmarks)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation" && bookmarks.ContainsKey(node.Attributes["w:name"].Value))
			{
				XmlNode nodeStyle;
				if (node.PreviousSibling != null)
				{
					nodeStyle = node.PreviousSibling.CloneNode(true);
				}
				else
				{
					nodeStyle = node.ParentNode.SelectNodes("//w:r", this.nsmgr)[0].CloneNode(true);
				}
				XmlNode parentNode = node.ParentNode;
				XmlElement tagRun = xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
				parentNode.AppendChild(tagRun);
				if (nodeStyle.SelectSingleNode("//w:rPr", this.nsmgr) != null)
				{
					tagRun.AppendChild(nodeStyle.SelectSingleNode("//w:rPr", this.nsmgr));
				}
				XmlElement tagText = xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
				tagRun.AppendChild(tagText);
				if (bookmarks[node.Attributes["w:name"].Value] == null)
				{
					return;
				}
				XmlNode nodeText = xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
				nodeText.Value = bookmarks[node.Attributes["w:name"].Value].ToString();
				tagText.AppendChild(nodeText);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00010C68 File Offset: 0x0000EE68
		private void SetBookMarkTablesHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation" && wordtables.ContainsKey(node.Attributes["w:name"].Value))
			{
				XmlNode bookmrkParent = node.ParentNode;
				XmlNode parentNode = node.ParentNode.ParentNode;
				XmlElement tagtable = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
				parentNode.InsertAfter(tagtable, bookmrkParent);
				XmlElement tagP = xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
				parentNode.InsertAfter(tagP, tagtable);
				XmlElement tagRun = xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
				tagP.AppendChild(tagRun);
				XmlElement tagBr = xdoc.CreateElement("w:br", this.nsmgr.LookupNamespace("w"));
				tagRun.AppendChild(tagBr);
				XmlAttribute BrAttr = xdoc.CreateAttribute("w:type", this.nsmgr.LookupNamespace("w"));
				BrAttr.Value = "page";
				tagBr.Attributes.Append(BrAttr);
				XmlElement tblW = xdoc.CreateElement("w:tblW", this.nsmgr.LookupNamespace("w"));
				tagtable.AppendChild(tblW);
				XmlAttribute tblWAtrr = xdoc.CreateAttribute("w:w", this.nsmgr.LookupNamespace("w"));
				tblWAtrr.Value = "5000";
				tblW.Attributes.Append(tblWAtrr);
				XmlAttribute tblWAtrr2 = xdoc.CreateAttribute("w:type", this.nsmgr.LookupNamespace("w"));
				tblWAtrr2.Value = "pct";
				tblW.Attributes.Append(tblWAtrr2);
				this.SetImportTableBorder(ref xdoc, ref tagtable);
				XmlElement tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
				tagtable.AppendChild(tagtr);
				foreach (string headstr in wordtables[node.Attributes["w:name"].Value].TableHeads)
				{
					this.SetTableTitle(ref tagtr, headstr);
				}
				for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); i++)
				{
					tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
					tagtable.AppendChild(tagtr);
					for (int j = 0; j < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1); j++)
					{
						string content = wordtables[node.Attributes["w:name"].Value].TableValues[i, j];
						this.SetTableContent(ref tagtr, content);
					}
				}
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00010F68 File Offset: 0x0000F168
		private void SetBookMarkTablesVertical(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation" && wordtables.ContainsKey(node.Attributes["w:name"].Value))
			{
				XmlNode bookmrkParent = node.ParentNode;
				XmlNode parentNode = node.ParentNode.ParentNode;
				XmlElement tagtable = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
				parentNode.InsertAfter(tagtable, bookmrkParent);
				this.SetImportTableBorder(ref xdoc, ref tagtable);
				for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); i++)
				{
					for (int j = 0; j < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1); j++)
					{
						XmlElement tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						tagtable.AppendChild(tagtr);
						if (wordtables[node.Attributes["w:name"].Value].TableHeads[j] == null)
						{
							return;
						}
						string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[j];
						this.SetTableTitle(ref tagtr, headstr);
						if (wordtables[node.Attributes["w:name"].Value].TableValues[i, j] == null)
						{
							return;
						}
						string content = wordtables[node.Attributes["w:name"].Value].TableValues[i, j];
						this.SetTableContent(ref tagtr, content);
					}
				}
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00011138 File Offset: 0x0000F338
		private void SetBookMarkTablesPictureHorizontal(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation" && wordtables.ContainsKey(node.Attributes["w:name"].Value))
			{
				XmlNode bookmrkParent = node.ParentNode;
				XmlNode parentNode = node.ParentNode.ParentNode;
				XmlElement tagtable = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
				parentNode.InsertAfter(tagtable, bookmrkParent);
				this.SetImportTableBorder(ref xdoc, ref tagtable);
				XmlElement tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
				tagtable.AppendChild(tagtr);
				for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableHeads.Length - 1; i++)
				{
					string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[i];
					this.SetTableTitle(ref tagtr, headstr);
				}
				for (int j = 0; j < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); j++)
				{
					tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
					tagtable.AppendChild(tagtr);
					int colLength = wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1);
					for (int k = 0; k < colLength - 1; k++)
					{
						string content = wordtables[node.Attributes["w:name"].Value].TableValues[j, k];
						this.SetTableContent(ref tagtr, content);
					}
					tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
					tagtable.AppendChild(tagtr);
					this.SetTablePicture(ref tagtr, wordtables[node.Attributes["w:name"].Value].TableValues[j, colLength - 1], (colLength - 1).ToString());
				}
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00011378 File Offset: 0x0000F578
		private void SetBookMarkTablesPictureVertical(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordTable> wordtables)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation" && wordtables.ContainsKey(node.Attributes["w:name"].Value))
			{
				XmlNode bookmrkParent = node.ParentNode;
				XmlNode parentNode = node.ParentNode.ParentNode;
				XmlElement tagtable = xdoc.CreateElement("w:tbl", this.nsmgr.LookupNamespace("w"));
				parentNode.InsertAfter(tagtable, bookmrkParent);
				this.SetImportTableBorder(ref xdoc, ref tagtable);
				for (int i = 0; i < wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(0); i++)
				{
					int colLength = wordtables[node.Attributes["w:name"].Value].TableValues.GetLength(1);
					XmlElement tagtr;
					for (int j = 0; j < colLength - 1; j++)
					{
						tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
						tagtable.AppendChild(tagtr);
						string headstr = wordtables[node.Attributes["w:name"].Value].TableHeads[j];
						this.SetTableTitle(ref tagtr, headstr);
						string content = wordtables[node.Attributes["w:name"].Value].TableValues[i, j];
						this.SetTableContent(ref tagtr, content);
					}
					tagtr = xdoc.CreateElement("w:tr", this.nsmgr.LookupNamespace("w"));
					tagtable.AppendChild(tagtr);
					this.SetTablePicture(ref tagtr, wordtables[node.Attributes["w:name"].Value].TableValues[i, colLength - 1]);
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001155C File Offset: 0x0000F75C
		private void SetTableTitle(ref XmlElement tagtr, string headstr)
		{
			XmlElement tagtc = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(tagtc);
			XmlElement tagP = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			tagtc.AppendChild(tagP);
			XmlElement tagpPr = this.xdoc.CreateElement("w:pPr", this.nsmgr.LookupNamespace("w"));
			tagP.AppendChild(tagpPr);
			XmlElement tagjc = this.xdoc.CreateElement("w:jc", this.nsmgr.LookupNamespace("w"));
			tagjc.SetAttribute("val", this.nsmgr.LookupNamespace("w"), "center");
			tagpPr.AppendChild(tagjc);
			XmlElement tagSpacing = this.xdoc.CreateElement("w:spacing", this.nsmgr.LookupNamespace("w"));
			tagpPr.AppendChild(tagSpacing);
			XmlAttribute tblSZAtrr = this.xdoc.CreateAttribute("w:line", this.nsmgr.LookupNamespace("w"));
			tblSZAtrr.Value = "280";
			tagSpacing.Attributes.Append(tblSZAtrr);
			XmlAttribute tblCSAtrr = this.xdoc.CreateAttribute("w:line-rule", this.nsmgr.LookupNamespace("w"));
			tblCSAtrr.Value = "exact";
			tagSpacing.Attributes.Append(tblCSAtrr);
			XmlElement tagRun = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			tagP.AppendChild(tagRun);
			XmlElement tagPr = this.xdoc.CreateElement("w:rPr", this.nsmgr.LookupNamespace("w"));
			tagRun.AppendChild(tagPr);
			XmlElement tagB = this.xdoc.CreateElement("w:b", this.nsmgr.LookupNamespace("w"));
			tagPr.AppendChild(tagB);
			XmlElement tagText = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			tagRun.AppendChild(tagText);
			XmlNode nodeText = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
			nodeText.Value = headstr;
			tagText.AppendChild(nodeText);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000117B8 File Offset: 0x0000F9B8
		private void SetTableContent(ref XmlElement tagtr, string content)
		{
			XmlElement tagtc = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(tagtc);
			XmlElement tagP = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			tagtc.AppendChild(tagP);
			XmlElement tagPr = this.xdoc.CreateElement("w:pPr", this.nsmgr.LookupNamespace("w"));
			tagP.AppendChild(tagPr);
			XmlElement tagjc = this.xdoc.CreateElement("w:jc", this.nsmgr.LookupNamespace("w"));
			tagjc.SetAttribute("val", this.nsmgr.LookupNamespace("w"), "center");
			tagPr.AppendChild(tagjc);
			XmlElement tagSpacing = this.xdoc.CreateElement("w:spacing", this.nsmgr.LookupNamespace("w"));
			tagPr.AppendChild(tagSpacing);
			XmlAttribute tblSpacingAtrr = this.xdoc.CreateAttribute("w:line", this.nsmgr.LookupNamespace("w"));
			tblSpacingAtrr.Value = "260";
			tagSpacing.Attributes.Append(tblSpacingAtrr);
			XmlAttribute tblSpacingAtrr2 = this.xdoc.CreateAttribute("w:line-rule", this.nsmgr.LookupNamespace("w"));
			tblSpacingAtrr2.Value = "exact";
			tagSpacing.Attributes.Append(tblSpacingAtrr2);
			XmlElement tagRun = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			tagP.AppendChild(tagRun);
			XmlElement tagrPr = this.xdoc.CreateElement("w:rPr", this.nsmgr.LookupNamespace("w"));
			tagRun.AppendChild(tagrPr);
			XmlElement tagSZ = this.xdoc.CreateElement("w:sz", this.nsmgr.LookupNamespace("w"));
			tagrPr.AppendChild(tagSZ);
			XmlAttribute tblSZAtrr = this.xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
			tblSZAtrr.Value = "18";
			tagSZ.Attributes.Append(tblSZAtrr);
			XmlElement tagCS = this.xdoc.CreateElement("w:sz-cs", this.nsmgr.LookupNamespace("w"));
			tagrPr.AppendChild(tagCS);
			XmlAttribute tblCSAtrr = this.xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
			tblCSAtrr.Value = "18";
			tagCS.Attributes.Append(tblCSAtrr);
			XmlElement tagText = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			tagRun.AppendChild(tagText);
			string[] contents = content.Split(new string[]
			{
				"\n"
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < contents.Length; i++)
			{
				XmlNode nodeText = this.xdoc.CreateNode(XmlNodeType.Text, "w:t", this.nsmgr.LookupNamespace("w"));
				nodeText.Value = contents[i];
				tagText.AppendChild(nodeText);
				if (i != contents.Length - 1)
				{
					XmlNode node = this.xdoc.CreateElement("w:br", "http://schemas.microsoft.com/office/word/2003/wordml");
					tagText.AppendChild(node);
				}
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00011B14 File Offset: 0x0000FD14
		private void SetTablePicture(ref XmlElement tagtr, string path)
		{
			path = this.serverPath + path.Replace("../", "\\").Replace("/", "\\");
			XmlElement tagtc = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(tagtc);
			XmlElement tagP = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			tagtc.AppendChild(tagP);
			XmlElement tagRun = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			tagP.AppendChild(tagRun);
			XmlElement tagText = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			tagRun.AppendChild(tagText);
			if (File.Exists(path))
			{
				new Bitmap(path);
				XmlElement tagPic = this.xdoc.CreateElement("w:pict", this.nsmgr.LookupNamespace("w"));
				tagRun.AppendChild(tagPic);
				XmlElement tagbindData = this.xdoc.CreateElement("w:binData", this.nsmgr.LookupNamespace("w"));
				tagPic.AppendChild(tagbindData);
				XmlAttribute nodeAttr = this.xdoc.CreateAttribute("w:name", this.nsmgr.LookupNamespace("w"));
				nodeAttr.Value = "wordml://" + Path.GetFileName(path);
				tagbindData.Attributes.Append(nodeAttr);
				nodeAttr = this.xdoc.CreateAttribute("xml:space");
				nodeAttr.Value = "preserve";
				tagbindData.Attributes.Append(nodeAttr);
				XmlNode nodePicValue = this.xdoc.CreateNode(XmlNodeType.Text, "w:binData", this.nsmgr.LookupNamespace("w"));
				nodePicValue.Value = this.ImgToBase64String(path);
				tagbindData.AppendChild(nodePicValue);
				XmlElement tagShape = this.xdoc.CreateElement("v:shape", this.nsmgr.LookupNamespace("v"));
				tagPic.AppendChild(tagShape);
				XmlAttribute tagStyle = this.xdoc.CreateAttribute("style");
				tagStyle.Value = string.Concat(new string[]
				{
					"width:",
					this.WordWidth,
					"pt;height:",
					this.WordHeight,
					"pt;"
				});
				tagShape.Attributes.Append(tagStyle);
				XmlElement tagimagedata = this.xdoc.CreateElement("v:imagedata", this.nsmgr.LookupNamespace("v"));
				tagShape.AppendChild(tagimagedata);
				nodeAttr = this.xdoc.CreateAttribute("src");
				nodeAttr.Value = "wordml://" + Path.GetFileName(path);
				tagimagedata.Attributes.Append(nodeAttr);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00011DF8 File Offset: 0x0000FFF8
		private void SetTablePicture(ref XmlElement tagtr, string path, string colNum)
		{
			path = this.serverPath + path.Replace("../", "\\").Replace("/", "\\");
			XmlElement tagtc = this.xdoc.CreateElement("w:tc", this.nsmgr.LookupNamespace("w"));
			tagtr.AppendChild(tagtc);
			if (colNum != string.Empty)
			{
				XmlElement tagtcPr = this.xdoc.CreateElement("w:tcPr", this.nsmgr.LookupNamespace("w"));
				tagtc.AppendChild(tagtcPr);
				XmlElement tagtcW = this.xdoc.CreateElement("w:tcW", this.nsmgr.LookupNamespace("w"));
				tagtcPr.AppendChild(tagtcW);
				XmlAttribute nodew = this.xdoc.CreateAttribute("w:w", this.nsmgr.LookupNamespace("w"));
				nodew.Value = "0";
				tagtcW.Attributes.Append(nodew);
				XmlAttribute nodetype = this.xdoc.CreateAttribute("w:type", this.nsmgr.LookupNamespace("w"));
				nodetype.Value = "auto";
				tagtcW.Attributes.Append(nodetype);
				XmlElement taggridSpan = this.xdoc.CreateElement("w:gridSpan", this.nsmgr.LookupNamespace("w"));
				tagtcPr.AppendChild(taggridSpan);
				XmlAttribute nodegridSpan = this.xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
				nodegridSpan.Value = colNum;
				taggridSpan.Attributes.Append(nodegridSpan);
			}
			XmlElement tagP = this.xdoc.CreateElement("w:p", this.nsmgr.LookupNamespace("w"));
			tagtc.AppendChild(tagP);
			XmlElement tagRun = this.xdoc.CreateElement("w:r", this.nsmgr.LookupNamespace("w"));
			tagP.AppendChild(tagRun);
			XmlElement tagText = this.xdoc.CreateElement("w:t", this.nsmgr.LookupNamespace("w"));
			tagRun.AppendChild(tagText);
			if (File.Exists(path))
			{
				new Bitmap(path);
				XmlElement tagPic = this.xdoc.CreateElement("w:pict", this.nsmgr.LookupNamespace("w"));
				tagRun.AppendChild(tagPic);
				XmlElement tagbindData = this.xdoc.CreateElement("w:binData", this.nsmgr.LookupNamespace("w"));
				tagPic.AppendChild(tagbindData);
				XmlAttribute nodeAttr = this.xdoc.CreateAttribute("w:name", this.nsmgr.LookupNamespace("w"));
				nodeAttr.Value = "wordml://" + Path.GetFileName(path);
				tagbindData.Attributes.Append(nodeAttr);
				nodeAttr = this.xdoc.CreateAttribute("xml:space");
				nodeAttr.Value = "preserve";
				tagbindData.Attributes.Append(nodeAttr);
				XmlNode nodePicValue = this.xdoc.CreateNode(XmlNodeType.Text, "w:binData", this.nsmgr.LookupNamespace("w"));
				nodePicValue.Value = this.ImgToBase64String(path);
				tagbindData.AppendChild(nodePicValue);
				XmlElement tagShape = this.xdoc.CreateElement("v:shape", this.nsmgr.LookupNamespace("v"));
				tagPic.AppendChild(tagShape);
				XmlAttribute tagStyle = this.xdoc.CreateAttribute("style");
				tagStyle.Value = string.Concat(new string[]
				{
					"width:",
					this.WordWidth,
					"pt;height:",
					this.WordHeight,
					"pt;"
				});
				tagShape.Attributes.Append(tagStyle);
				XmlElement tagimagedata = this.xdoc.CreateElement("v:imagedata", this.nsmgr.LookupNamespace("v"));
				tagShape.AppendChild(tagimagedata);
				nodeAttr = this.xdoc.CreateAttribute("src");
				nodeAttr.Value = "wordml://" + Path.GetFileName(path);
				tagimagedata.Attributes.Append(nodeAttr);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00012224 File Offset: 0x00010424
		private void SetImportTableBorder(ref XmlDocument xdoc, ref XmlElement tagtable)
		{
			XmlElement tagborder = xdoc.CreateElement("w:tblBorders", this.nsmgr.LookupNamespace("w"));
			tagtable.AppendChild(tagborder);
			XmlElement tagtop = xdoc.CreateElement("w:top", this.nsmgr.LookupNamespace("w"));
			tagborder.AppendChild(tagtop);
			XmlAttribute borderValAtrr = xdoc.CreateAttribute("w:val", this.nsmgr.LookupNamespace("w"));
			borderValAtrr.Value = "single";
			tagtop.Attributes.Append(borderValAtrr);
			XmlAttribute borderSzAtrr = xdoc.CreateAttribute("w:sz", this.nsmgr.LookupNamespace("w"));
			borderSzAtrr.Value = "4";
			tagtop.Attributes.Append(borderSzAtrr);
			XmlAttribute borderwidthAtrr = xdoc.CreateAttribute("wx:bdrwidth", this.nsmgr.LookupNamespace("wx"));
			borderwidthAtrr.Value = "10";
			tagtop.Attributes.Append(borderwidthAtrr);
			XmlAttribute borderspaceAtrr = xdoc.CreateAttribute("w:space", this.nsmgr.LookupNamespace("w"));
			borderspaceAtrr.Value = "0";
			tagtop.Attributes.Append(borderspaceAtrr);
			XmlAttribute bordercolorAtrr = xdoc.CreateAttribute("w:color", this.nsmgr.LookupNamespace("w"));
			bordercolorAtrr.Value = "auto";
			tagtop.Attributes.Append(bordercolorAtrr);
			XmlElement tagleft = xdoc.CreateElement("w:left", this.nsmgr.LookupNamespace("w"));
			tagborder.AppendChild(tagleft);
			tagleft.Attributes.Append(borderValAtrr.Clone() as XmlAttribute);
			tagleft.Attributes.Append(borderSzAtrr.Clone() as XmlAttribute);
			tagleft.Attributes.Append(borderwidthAtrr.Clone() as XmlAttribute);
			tagleft.Attributes.Append(borderspaceAtrr.Clone() as XmlAttribute);
			tagleft.Attributes.Append(bordercolorAtrr.Clone() as XmlAttribute);
			XmlElement tagbottom = xdoc.CreateElement("w:bottom", this.nsmgr.LookupNamespace("w"));
			tagborder.AppendChild(tagbottom);
			tagbottom.Attributes.Append(borderValAtrr.Clone() as XmlAttribute);
			tagbottom.Attributes.Append(borderSzAtrr.Clone() as XmlAttribute);
			tagbottom.Attributes.Append(borderwidthAtrr.Clone() as XmlAttribute);
			tagbottom.Attributes.Append(borderspaceAtrr.Clone() as XmlAttribute);
			tagbottom.Attributes.Append(bordercolorAtrr.Clone() as XmlAttribute);
			XmlElement tagright = xdoc.CreateElement("w:right", this.nsmgr.LookupNamespace("w"));
			tagborder.AppendChild(tagright);
			tagright.Attributes.Append(borderValAtrr.Clone() as XmlAttribute);
			tagright.Attributes.Append(borderSzAtrr.Clone() as XmlAttribute);
			tagright.Attributes.Append(borderwidthAtrr.Clone() as XmlAttribute);
			tagright.Attributes.Append(borderspaceAtrr.Clone() as XmlAttribute);
			tagright.Attributes.Append(bordercolorAtrr.Clone() as XmlAttribute);
			XmlElement taginsideH = xdoc.CreateElement("w:insideH", this.nsmgr.LookupNamespace("w"));
			tagborder.AppendChild(taginsideH);
			taginsideH.Attributes.Append(borderValAtrr.Clone() as XmlAttribute);
			taginsideH.Attributes.Append(borderSzAtrr.Clone() as XmlAttribute);
			taginsideH.Attributes.Append(borderwidthAtrr.Clone() as XmlAttribute);
			taginsideH.Attributes.Append(borderspaceAtrr.Clone() as XmlAttribute);
			taginsideH.Attributes.Append(bordercolorAtrr.Clone() as XmlAttribute);
			XmlElement taginsideV = xdoc.CreateElement("w:insideV", this.nsmgr.LookupNamespace("w"));
			tagborder.AppendChild(taginsideV);
			taginsideV.Attributes.Append(borderValAtrr.Clone() as XmlAttribute);
			taginsideV.Attributes.Append(borderSzAtrr.Clone() as XmlAttribute);
			taginsideV.Attributes.Append(borderwidthAtrr.Clone() as XmlAttribute);
			taginsideV.Attributes.Append(borderspaceAtrr.Clone() as XmlAttribute);
			taginsideV.Attributes.Append(bordercolorAtrr.Clone() as XmlAttribute);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000126B8 File Offset: 0x000108B8
		private void SetBookMarkPics(XmlDocument xdoc, XmlNode node, Dictionary<string, WordMLHelper.WordPic> picpaths)
		{
			if (node.NextSibling.Name.ToString() == "aml:annotation" && picpaths.ContainsKey(node.Attributes["w:name"].Value))
			{
				XmlNode bookmrkParent = node.ParentNode;
				XmlNode parentNode = node.ParentNode.ParentNode;
				XmlElement tagPic = xdoc.CreateElement("w:pict", this.nsmgr.LookupNamespace("w"));
				parentNode.InsertAfter(tagPic, bookmrkParent);
				XmlElement tagbindData = xdoc.CreateElement("w:binData", this.nsmgr.LookupNamespace("w"));
				tagPic.AppendChild(tagbindData);
				XmlAttribute nodeAttr = xdoc.CreateAttribute("w:name", this.nsmgr.LookupNamespace("w"));
				nodeAttr.Value = "wordml://" + Path.GetFileName(picpaths[node.Attributes["w:name"].Value].PicPath);
				tagbindData.Attributes.Append(nodeAttr);
				nodeAttr = xdoc.CreateAttribute("xml:space");
				nodeAttr.Value = "preserve";
				tagbindData.Attributes.Append(nodeAttr);
				XmlNode nodePicValue = xdoc.CreateNode(XmlNodeType.Text, "w:binData", this.nsmgr.LookupNamespace("w"));
				nodePicValue.Value = this.ImgToBase64String(picpaths[node.Attributes["w:name"].Value].PicPath);
				tagbindData.AppendChild(nodePicValue);
				XmlElement tagShape = xdoc.CreateElement("v:shape", this.nsmgr.LookupNamespace("v"));
				tagPic.AppendChild(tagShape);
				XmlAttribute tagStyle = xdoc.CreateAttribute("style");
				tagStyle.Value = string.Concat(new string[]
				{
					"width:",
					picpaths[node.Attributes["w:name"].Value].Width.ToString(),
					"pt;height:",
					picpaths[node.Attributes["w:name"].Value].Height.ToString(),
					"pt;"
				});
				tagShape.Attributes.Append(tagStyle);
				XmlElement tagimagedata = xdoc.CreateElement("v:imagedata", this.nsmgr.LookupNamespace("v"));
				tagShape.AppendChild(tagimagedata);
				nodeAttr = xdoc.CreateAttribute("src");
				nodeAttr.Value = "wordml://" + Path.GetFileName(picpaths[node.Attributes["w:name"].Value].PicPath);
				tagimagedata.Attributes.Append(nodeAttr);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00012970 File Offset: 0x00010B70
		private string ImgToBase64String(string Imagefilename)
		{
			MemoryStream i = new MemoryStream();
			string result;
			try
			{
				new Bitmap(Imagefilename).Save(i, ImageFormat.Jpeg);
				result = Convert.ToBase64String(i.GetBuffer());
			}
			finally
			{
				i.Close();
			}
			return result;
		}

		// Token: 0x04000068 RID: 104
		private XmlNamespaceManager nsmgr;

		// Token: 0x04000069 RID: 105
		public XmlDocument xdoc;

		// Token: 0x0400006A RID: 106
		private string serverPath = HttpContext.Current.Server.MapPath("~");

		// Token: 0x02000039 RID: 57
		[Serializable]
		public class BM_UserPicInfos
		{
			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000238 RID: 568 RVA: 0x00013B92 File Offset: 0x00011D92
			// (set) Token: 0x06000237 RID: 567 RVA: 0x00013B89 File Offset: 0x00011D89
			public string PhotoPath
			{
				get
				{
					return this._photopath;
				}
				set
				{
					this._photopath = value;
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600023A RID: 570 RVA: 0x00013BA3 File Offset: 0x00011DA3
			// (set) Token: 0x06000239 RID: 569 RVA: 0x00013B9A File Offset: 0x00011D9A
			public string CnName
			{
				get
				{
					return this._cnname;
				}
				set
				{
					this._cnname = value;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600023C RID: 572 RVA: 0x00013BB4 File Offset: 0x00011DB4
			// (set) Token: 0x0600023B RID: 571 RVA: 0x00013BAB File Offset: 0x00011DAB
			public string EntranceId
			{
				get
				{
					return this._entranceid;
				}
				set
				{
					this._entranceid = value;
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600023E RID: 574 RVA: 0x00013BC5 File Offset: 0x00011DC5
			// (set) Token: 0x0600023D RID: 573 RVA: 0x00013BBC File Offset: 0x00011DBC
			public string CardId
			{
				get
				{
					return this._cardid;
				}
				set
				{
					this._cardid = value;
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000240 RID: 576 RVA: 0x00013BD6 File Offset: 0x00011DD6
			// (set) Token: 0x0600023F RID: 575 RVA: 0x00013BCD File Offset: 0x00011DCD
			public int SeatNumber
			{
				get
				{
					return this._seatnumber;
				}
				set
				{
					this._seatnumber = value;
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000242 RID: 578 RVA: 0x00013BE7 File Offset: 0x00011DE7
			// (set) Token: 0x06000241 RID: 577 RVA: 0x00013BDE File Offset: 0x00011DDE
			public string Courses
			{
				get
				{
					return this._courses;
				}
				set
				{
					this._courses = value;
				}
			}

			// Token: 0x040000AE RID: 174
			private string _photopath;

			// Token: 0x040000AF RID: 175
			private string _cardid;

			// Token: 0x040000B0 RID: 176
			private string _cnname;

			// Token: 0x040000B1 RID: 177
			private string _entranceid;

			// Token: 0x040000B2 RID: 178
			private int _seatnumber;

			// Token: 0x040000B3 RID: 179
			private string _courses;
		}

		// Token: 0x0200003A RID: 58
		[Serializable]
		public class PKC_UserPicInfos
		{
			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000245 RID: 581 RVA: 0x00013C00 File Offset: 0x00011E00
			// (set) Token: 0x06000244 RID: 580 RVA: 0x00013BF7 File Offset: 0x00011DF7
			public string TestName
			{
				get
				{
					return this._testtitle;
				}
				set
				{
					this._testtitle = value;
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000247 RID: 583 RVA: 0x00013C11 File Offset: 0x00011E11
			// (set) Token: 0x06000246 RID: 582 RVA: 0x00013C08 File Offset: 0x00011E08
			public string PhotoPath
			{
				get
				{
					return this._photopath;
				}
				set
				{
					this._photopath = value;
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000249 RID: 585 RVA: 0x00013C22 File Offset: 0x00011E22
			// (set) Token: 0x06000248 RID: 584 RVA: 0x00013C19 File Offset: 0x00011E19
			public string TicketNumber
			{
				get
				{
					return this._ticketnumber;
				}
				set
				{
					this._ticketnumber = value;
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600024B RID: 587 RVA: 0x00013C33 File Offset: 0x00011E33
			// (set) Token: 0x0600024A RID: 586 RVA: 0x00013C2A File Offset: 0x00011E2A
			public string RoomTitle
			{
				get
				{
					return this._roomtitle;
				}
				set
				{
					this._roomtitle = value;
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600024D RID: 589 RVA: 0x00013C44 File Offset: 0x00011E44
			// (set) Token: 0x0600024C RID: 588 RVA: 0x00013C3B File Offset: 0x00011E3B
			public string StudentName
			{
				get
				{
					return this._studentname;
				}
				set
				{
					this._studentname = value;
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600024F RID: 591 RVA: 0x00013C55 File Offset: 0x00011E55
			// (set) Token: 0x0600024E RID: 590 RVA: 0x00013C4C File Offset: 0x00011E4C
			public int SeatNumber
			{
				get
				{
					return this._seatnumber;
				}
				set
				{
					this._seatnumber = value;
				}
			}

			// Token: 0x040000B4 RID: 180
			private string _testtitle;

			// Token: 0x040000B5 RID: 181
			private string _photopath;

			// Token: 0x040000B6 RID: 182
			private string _studentname;

			// Token: 0x040000B7 RID: 183
			private string _ticketnumber;

			// Token: 0x040000B8 RID: 184
			private string _roomtitle;

			// Token: 0x040000B9 RID: 185
			private int _seatnumber;
		}

		// Token: 0x0200003B RID: 59
		[Serializable]
		public class PKC_UserTicket
		{
			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000252 RID: 594 RVA: 0x00013C6E File Offset: 0x00011E6E
			// (set) Token: 0x06000251 RID: 593 RVA: 0x00013C65 File Offset: 0x00011E65
			public string RoomLoaction
			{
				get
				{
					return this._roomlocation;
				}
				set
				{
					this._roomlocation = value;
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000254 RID: 596 RVA: 0x00013C7F File Offset: 0x00011E7F
			// (set) Token: 0x06000253 RID: 595 RVA: 0x00013C76 File Offset: 0x00011E76
			public string PhotoPath
			{
				get
				{
					return this._photopath;
				}
				set
				{
					this._photopath = value;
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000256 RID: 598 RVA: 0x00013C90 File Offset: 0x00011E90
			// (set) Token: 0x06000255 RID: 597 RVA: 0x00013C87 File Offset: 0x00011E87
			public string TicketNumber
			{
				get
				{
					return this._ticketnumber;
				}
				set
				{
					this._ticketnumber = value;
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000258 RID: 600 RVA: 0x00013CA1 File Offset: 0x00011EA1
			// (set) Token: 0x06000257 RID: 599 RVA: 0x00013C98 File Offset: 0x00011E98
			public string RoomTitle
			{
				get
				{
					return this._roomtitle;
				}
				set
				{
					this._roomtitle = value;
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600025A RID: 602 RVA: 0x00013CB2 File Offset: 0x00011EB2
			// (set) Token: 0x06000259 RID: 601 RVA: 0x00013CA9 File Offset: 0x00011EA9
			public string StudentName
			{
				get
				{
					return this._studentname;
				}
				set
				{
					this._studentname = value;
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600025C RID: 604 RVA: 0x00013CC3 File Offset: 0x00011EC3
			// (set) Token: 0x0600025B RID: 603 RVA: 0x00013CBA File Offset: 0x00011EBA
			public int SeatNumber
			{
				get
				{
					return this._seatnumber;
				}
				set
				{
					this._seatnumber = value;
				}
			}

			// Token: 0x040000BA RID: 186
			private string _roomlocation;

			// Token: 0x040000BB RID: 187
			private string _photopath;

			// Token: 0x040000BC RID: 188
			private string _studentname;

			// Token: 0x040000BD RID: 189
			private string _ticketnumber;

			// Token: 0x040000BE RID: 190
			private string _roomtitle;

			// Token: 0x040000BF RID: 191
			private int _seatnumber;
		}

		// Token: 0x0200003C RID: 60
		public class WordTable
		{
			// Token: 0x1700002C RID: 44
			// (get) Token: 0x0600025D RID: 605 RVA: 0x00013CCB File Offset: 0x00011ECB
			// (set) Token: 0x0600025E RID: 606 RVA: 0x00013CD3 File Offset: 0x00011ED3
			public string[] TableHeads
			{
				get
				{
					return this._tableHeads;
				}
				set
				{
					this._tableHeads = value;
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600025F RID: 607 RVA: 0x00013CDC File Offset: 0x00011EDC
			// (set) Token: 0x06000260 RID: 608 RVA: 0x00013CE4 File Offset: 0x00011EE4
			public string[,] TableValues
			{
				get
				{
					return this._tableValues;
				}
				set
				{
					this._tableValues = value;
				}
			}

			// Token: 0x06000261 RID: 609 RVA: 0x00013CF0 File Offset: 0x00011EF0
			public static WordMLHelper.WordTable GetWordTabelFromDataTable(DataTable table)
			{
				WordMLHelper.WordTable wordtable = new WordMLHelper.WordTable();
				if (table != null)
				{
					string[] tableheads = new string[table.Columns.Count];
					int i = 0;
					foreach (object obj in table.Columns)
					{
						DataColumn dc = (DataColumn)obj;
						tableheads[i] = dc.ColumnName;
						i++;
					}
					wordtable.TableHeads = tableheads;
					string[,] tablevalues = new string[table.Rows.Count, table.Columns.Count];
					for (int j = 0; j < table.Rows.Count; j++)
					{
						for (int k = 0; k < table.Columns.Count; k++)
						{
							tablevalues[j, k] = table.Rows[j][k].ToString();
						}
					}
					wordtable.TableValues = tablevalues;
				}
				return wordtable;
			}

			// Token: 0x040000C0 RID: 192
			private string[] _tableHeads;

			// Token: 0x040000C1 RID: 193
			private string[,] _tableValues;
		}

		// Token: 0x0200003D RID: 61
		public class WordPic
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000263 RID: 611 RVA: 0x00013E04 File Offset: 0x00012004
			// (set) Token: 0x06000264 RID: 612 RVA: 0x00013E0C File Offset: 0x0001200C
			public int Height
			{
				get
				{
					return this._height;
				}
				set
				{
					this._height = value;
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000265 RID: 613 RVA: 0x00013E15 File Offset: 0x00012015
			// (set) Token: 0x06000266 RID: 614 RVA: 0x00013E1D File Offset: 0x0001201D
			public int Width
			{
				get
				{
					return this._width;
				}
				set
				{
					this._width = value;
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000267 RID: 615 RVA: 0x00013E26 File Offset: 0x00012026
			// (set) Token: 0x06000268 RID: 616 RVA: 0x00013E2E File Offset: 0x0001202E
			public string PicPath
			{
				get
				{
					return this._picpath;
				}
				set
				{
					this._picpath = value;
				}
			}

			// Token: 0x040000C2 RID: 194
			private int _height;

			// Token: 0x040000C3 RID: 195
			private int _width;

			// Token: 0x040000C4 RID: 196
			private string _picpath;
		}
	}
}
