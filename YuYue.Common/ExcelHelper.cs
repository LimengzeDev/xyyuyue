using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using HtmlAgilityPack;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace YuYue.Common
{
	// Token: 0x02000012 RID: 18
	public class ExcelHelper
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00005038 File Offset: 0x00003238
		private HtmlNodeCollection GetHtmlNodeColl(string s_html)
		{
			HtmlDocument htmlDoc = new HtmlDocument();
			HtmlNodeCollection htmlNodeColl;
			try
			{
				htmlDoc.LoadHtml(s_html);
				htmlNodeColl = htmlDoc.DocumentNode.SelectNodes("//table");
			}
			catch
			{
				htmlNodeColl = null;
			}
			return htmlNodeColl;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000507C File Offset: 0x0000327C
		private List<ExcelCellInfo> ConvertToCells(int pnStartX, int pnStartY, HtmlNodeCollection phnTables, ref Hashtable htDataType)
		{
			List<ExcelCellInfo> lstCells = new List<ExcelCellInfo>();
			int _y = 0;
			foreach (HtmlNode phnTable in ((IEnumerable<HtmlNode>)phnTables))
			{
				HtmlNodeCollection trNodes = new HtmlNodeCollection(null);
				HtmlNode thNode = phnTable.SelectSingleNode("thead");
				HtmlNode tbNode = phnTable.SelectSingleNode("tbody");
				if (thNode != null)
				{
					foreach (HtmlNode trNode in ((IEnumerable<HtmlNode>)thNode.SelectNodes("tr")))
					{
						trNodes.Append(trNode);
					}
				}
				if (tbNode != null)
				{
					foreach (HtmlNode trNode2 in ((IEnumerable<HtmlNode>)tbNode.SelectNodes("tr")))
					{
						trNodes.Append(trNode2);
					}
				}
				if (phnTable.SelectNodes("tr") != null)
				{
					foreach (HtmlNode trNode3 in ((IEnumerable<HtmlNode>)phnTable.SelectNodes("tr")))
					{
						trNodes.Append(trNode3);
					}
				}
				for (int y = 0; y < trNodes.Count; y++)
				{
					HtmlNodeCollection tdNodes = trNodes[y].SelectNodes("td");
					if (tdNodes != null)
					{
						for (int x = 0; x < tdNodes.Count; x++)
						{
							lstCells.Add(new ExcelCellInfo
							{
								_nStartY = pnStartY + _y,
								_nStartX = pnStartX + this.HorizontalDeduction(tdNodes[x]),
								_nColSpan = tdNodes[x].GetAttributeValue("colspan", 1),
								_nRowSpan = tdNodes[x].GetAttributeValue("rowspan", 1),
								_sContent = tdNodes[x].InnerText.Trim().Replace("&nbsp;", ""),
								_sAlignment = tdNodes[x].GetAttributeValue("align", ""),
								_sColType = tdNodes[x].GetAttributeValue("TDataType", ""),
								_sRowHeight = int.Parse(trNodes[y].GetAttributeValue("TRowHeight", "21")),
								_sCellFontSize = int.Parse(tdNodes[x].GetAttributeValue("TFontSize", "10")),
								_sCellFontWeight = bool.Parse(tdNodes[x].GetAttributeValue("TFontWeight", "false"))
							});
						}
					}
					HtmlNodeCollection thNodes = trNodes[y].SelectNodes("th");
					if (thNodes != null)
					{
						for (int x2 = 0; x2 < thNodes.Count; x2++)
						{
							lstCells.Add(new ExcelCellInfo
							{
								_nStartY = pnStartY + _y,
								_nStartX = pnStartX + this.HorizontalDeduction(thNodes[x2]),
								_nColSpan = thNodes[x2].GetAttributeValue("colspan", 1),
								_nRowSpan = thNodes[x2].GetAttributeValue("rowspan", 1),
								_sContent = thNodes[x2].InnerText.Trim().Replace("&nbsp;", ""),
								_sAlignment = thNodes[x2].GetAttributeValue("align", ""),
								_sColType = thNodes[x2].GetAttributeValue("TDataType", ""),
								_sRowHeight = int.Parse(trNodes[y].GetAttributeValue("TRowHeight", "21")),
								_sCellFontSize = int.Parse(thNodes[x2].GetAttributeValue("TFontSize", "10")),
								_sCellFontWeight = bool.Parse(thNodes[x2].GetAttributeValue("TFontWeight", "false"))
							});
						}
					}
					_y++;
				}
				this.VerticalDeduction(lstCells);
			}
			for (int i = 0; i < lstCells.Count; i++)
			{
				ExcelCellInfo oNewCell = lstCells[i];
				if (oNewCell._nColSpan == 1)
				{
					string strDataType = oNewCell._sColType;
					int intTemp = Encoding.GetEncoding(936).GetBytes(oNewCell._sContent).Length;
					ExcelCellStyle oCellStyle;
					if (htDataType[oNewCell._nStartX] != null)
					{
						oCellStyle = (ExcelCellStyle)htDataType[oNewCell._nStartX];
						if (!string.IsNullOrEmpty(strDataType) && string.IsNullOrEmpty(oCellStyle._sColType))
						{
							oCellStyle._sColType = strDataType;
						}
						if (intTemp > oCellStyle._nColWidth)
						{
							oCellStyle._nColWidth = intTemp;
							oCellStyle._sContent = oNewCell._sContent;
						}
					}
					else
					{
						oCellStyle = new ExcelCellStyle();
						oCellStyle._nColWidth = intTemp;
						oCellStyle._sColType = strDataType;
					}
					htDataType[oNewCell._nStartX] = oCellStyle;
				}
			}
			return lstCells;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005618 File Offset: 0x00003818
		private int HorizontalDeduction(HtmlNode phnTd)
		{
			HtmlNode hnPreviousSibling = phnTd.PreviousSibling;
			while (hnPreviousSibling != null && hnPreviousSibling.Name != phnTd.Name)
			{
				hnPreviousSibling = hnPreviousSibling.PreviousSibling;
			}
			if (hnPreviousSibling != null)
			{
				int nColSpan = hnPreviousSibling.GetAttributeValue("colspan", 1);
				return this.HorizontalDeduction(hnPreviousSibling) + nColSpan;
			}
			return 0;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005668 File Offset: 0x00003868
		private void VerticalDeduction(List<ExcelCellInfo> plstCells)
		{
			for (int i = 0; i < plstCells.Count; i++)
			{
				ExcelCellInfo oCurrentCell = plstCells[i];
				bool bActedPush;
				do
				{
					int nComparedItemIndex = -1;
					for (int j = i - 1; j >= 0; j--)
					{
						if (plstCells[j]._nStartX == oCurrentCell._nStartX)
						{
							nComparedItemIndex = j;
							break;
						}
					}
					if (nComparedItemIndex >= 0)
					{
						if (plstCells[nComparedItemIndex]._nRowSpan > oCurrentCell._nStartY - plstCells[nComparedItemIndex]._nStartY)
						{
							oCurrentCell._nStartX += plstCells[nComparedItemIndex]._nColSpan;
							bActedPush = true;
							for (int k = i + 1; k < plstCells.Count; k++)
							{
								if (plstCells[k]._nStartY == oCurrentCell._nStartY)
								{
									plstCells[k]._nStartX += plstCells[nComparedItemIndex]._nColSpan;
								}
							}
						}
						else
						{
							bActedPush = false;
						}
					}
					else
					{
						bActedPush = false;
					}
				}
				while (bActedPush);
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005764 File Offset: 0x00003964
		private ICellStyle GetCellStyle(HSSFWorkbook workbook, string strCellType, string strAlignType, int CellFontSize, bool CellFontWeight, ref Hashtable htCellStyle)
		{
			string strHashKey = "1|";
			strHashKey = strHashKey + ((strCellType == "") ? "1" : "0") + "|";
			strHashKey = strHashKey + ((strAlignType == "center") ? "1" : ((strAlignType == "right") ? "2" : "0")) + "|";
			strHashKey = strHashKey + CellFontSize.ToString() + "|";
			strHashKey += (CellFontWeight ? "1" : "0|");
			ICellStyle dataStyle;
			if (htCellStyle[strHashKey] == null)
			{
				dataStyle = workbook.CreateCellStyle();
				dataStyle.BorderBottom = BorderStyle.Thin;
				dataStyle.BorderLeft = BorderStyle.Thin;
				dataStyle.BorderRight = BorderStyle.Thin;
				dataStyle.BorderTop = BorderStyle.Thin;
				dataStyle.VerticalAlignment = VerticalAlignment.Center;
				IFont cellFont = workbook.CreateFont();
				cellFont.FontHeight = (double)((short)(CellFontSize * 20));
				cellFont.IsBold = CellFontWeight;
				dataStyle.SetFont(cellFont);
				if (strCellType == "")
				{
					IDataFormat format = workbook.CreateDataFormat();
					dataStyle.DataFormat = format.GetFormat("@");
				}
				if (strAlignType == "center")
				{
					dataStyle.Alignment = HorizontalAlignment.Center;
				}
				else if (strAlignType == "right")
				{
					dataStyle.Alignment = HorizontalAlignment.Right;
				}
				short idx = workbook.NumCellStyles;
				htCellStyle[strHashKey] = idx - 1;
			}
			else
			{
				short idx2 = (short)htCellStyle[strHashKey];
				dataStyle = workbook.GetCellStyleAt(idx2);
			}
			return dataStyle;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000058E0 File Offset: 0x00003AE0
		private Hashtable SetCellIndex(Hashtable htCellStyle)
		{
			ArrayList arrayList = new ArrayList(htCellStyle.Keys);
			arrayList.Sort();
			int nColIndex = 0;
			foreach (object obj in arrayList)
			{
				int nStartX = (int)obj;
				if (htCellStyle[nStartX] != null)
				{
					ExcelCellStyle oCellStyle = (ExcelCellStyle)htCellStyle[nStartX];
					oCellStyle._sStartX = nStartX.ToString();
					oCellStyle._nColIndex = nColIndex;
					htCellStyle[nStartX] = oCellStyle;
					nColIndex++;
				}
			}
			return htCellStyle;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005988 File Offset: 0x00003B88
		private MemoryStream ExportMS(string strHtml)
		{
			HtmlNodeCollection htmlNodeColl = this.GetHtmlNodeColl(strHtml);
			Hashtable htDataType = new Hashtable();
			Hashtable htDataStyle = new Hashtable();
			List<ExcelCellInfo> plstCells = this.ConvertToCells(this._nStartX, this._nStartY, htmlNodeColl, ref htDataType);
			if (plstCells != null && plstCells.Count > 0)
			{
				HSSFWorkbook workbook = new HSSFWorkbook();
				ISheet sheet = workbook.CreateSheet("Sheet1");
				sheet.DefaultRowHeight = 420;
				int _MaxX = 0;
				for (int i = 0; i < plstCells.Count; i++)
				{
					ExcelCellInfo plstCell = plstCells[i];
					_MaxX = ((plstCell._nStartX > _MaxX) ? plstCell._nStartX : _MaxX);
					for (int j = 0; j < plstCell._nRowSpan; j++)
					{
						for (int k = 0; k < plstCell._nColSpan; k++)
						{
							string strCellType = "";
							int i_rowIndex = plstCell._nStartY + j;
							int i_cellIndex = plstCell._nStartX + k;
							IRow dataRow = sheet.GetRow(i_rowIndex);
							if (dataRow == null)
							{
								dataRow = sheet.CreateRow(i_rowIndex);
							}
							dataRow.HeightInPoints = (float)((short)plstCell._sRowHeight);
							ICell newCell = dataRow.CreateCell(i_cellIndex);
							if (k == 0 && j == 0)
							{
								string strCellValue = plstCell._sContent;
								if (htDataType[plstCell._nStartX] != null)
								{
									strCellType = ((ExcelCellStyle)htDataType[plstCell._nStartX])._sColType;
								}
								if (!(strCellType == "Int"))
								{
									if (!(strCellType == "Float"))
									{
										strCellType = "";
										newCell.SetCellValue(strCellValue);
									}
									else
									{
										double doubV = 0.0;
										if (double.TryParse(strCellValue, out doubV))
										{
											newCell.SetCellValue(doubV);
										}
										else
										{
											newCell.SetCellValue(strCellValue);
										}
									}
								}
								else
								{
									int intV = 0;
									if (int.TryParse(strCellValue, out intV))
									{
										newCell.SetCellValue((double)intV);
									}
									else
									{
										newCell.SetCellValue(strCellValue);
									}
								}
							}
							else
							{
								newCell.SetCellValue("");
							}
							newCell.CellStyle = this.GetCellStyle(workbook, strCellType, plstCell._sAlignment, plstCell._sCellFontSize, plstCell._sCellFontWeight, ref htDataStyle);
						}
					}
					int i_rowFrom = plstCell._nStartY;
					int i_rowTo = plstCell._nStartY + plstCell._nRowSpan - 1;
					int i_columnFrom = plstCell._nStartX;
					int i_columnTo = plstCell._nStartX + plstCell._nColSpan - 1;
					sheet.AddMergedRegion(new CellRangeAddress(i_rowFrom, i_rowTo, i_columnFrom, i_columnTo));
				}
				htDataType = this.SetCellIndex(htDataType);
				foreach (object obj in htDataType.Values)
				{
					ExcelCellStyle oCellStyle = (ExcelCellStyle)obj;
					sheet.SetColumnWidth(oCellStyle._nColIndex, (oCellStyle._nColWidth + 6) * 256);
				}
				using (MemoryStream ms = new MemoryStream())
				{
					workbook.Write(ms);
					ms.Flush();
					ms.Position = 0L;
					return ms;
				}
			}
			return null;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005CC0 File Offset: 0x00003EC0
		public void ExportByWeb(string strHtml, string strFileName)
		{
			if (strFileName.IndexOf(".xls") == -1)
			{
				strFileName += ".xls";
			}
			HttpContext httpContext = HttpContext.Current;
			httpContext.Response.ContentType = "application/vnd.ms-excel";
			httpContext.Response.ContentEncoding = Encoding.UTF8;
			httpContext.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(strFileName, Encoding.UTF8));
			httpContext.Response.Clear();
			httpContext.Response.BinaryWrite(this.ExportMS(strHtml).GetBuffer());
			httpContext.Response.End();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00005D60 File Offset: 0x00003F60
		public string GetUrlResponse(string psUrl)
		{
			HttpWebRequest oRequest = WebRequest.Create(psUrl) as HttpWebRequest;
			if (oRequest == null)
			{
				return null;
			}
			HttpWebResponse oResponse = (HttpWebResponse)oRequest.GetResponse();
			string sResponseContent = string.Empty;
			if (oResponse.StatusCode == HttpStatusCode.OK)
			{
				using (StreamReader sr = new StreamReader(oResponse.GetResponseStream(), Encoding.UTF8))
				{
					sResponseContent = sr.ReadToEnd();
					sr.Close();
				}
			}
			oResponse.Close();
			sResponseContent = Regex.Replace(sResponseContent, "[\n\r\t]", "");
			return sResponseContent;
		}

		// Token: 0x04000051 RID: 81
		public string _sTableName = "default report name";

		// Token: 0x04000052 RID: 82
		public int _nWhickSheet = 1;

		// Token: 0x04000053 RID: 83
		public int _nStartX;

		// Token: 0x04000054 RID: 84
		public int _nStartY;
	}
}
