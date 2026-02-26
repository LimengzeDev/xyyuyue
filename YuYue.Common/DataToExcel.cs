using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using COM.Excel;
using Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace YuYue.Common
{
	// Token: 0x0200000B RID: 11
	public class DataToExcel
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000032E1 File Offset: 0x000014E1
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000032D8 File Offset: 0x000014D8
		public int TitleColorIndex
		{
			get
			{
				return this.titleColorindex;
			}
			set
			{
				this.titleColorindex = value;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000032EC File Offset: 0x000014EC
		public void CreateExcel()
		{
			ApplicationClass applicationClass = new ApplicationClass();
			((_Application)applicationClass).Application.Workbooks.Add(true);
			((_Application)applicationClass).Cells[1, 1] = "第1行第1列";
			((_Application)applicationClass).Cells[1, 2] = "第1行第2列";
			((_Application)applicationClass).Cells[2, 1] = "第2行第1列";
			((_Application)applicationClass).Cells[2, 2] = "第2行第2列";
			((_Application)applicationClass).Cells[3, 1] = "第3行第1列";
			((_Application)applicationClass).Cells[3, 2] = "第3行第2列";
			((_Application)applicationClass).ActiveWorkbook.SaveAs("./tt.xls", XlFileFormat.xlExcel9795, null, null, false, false, XlSaveAsAccessMode.xlNoChange, null, null, null, null, null);
			((_Application)applicationClass).Visible = true;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000033F0 File Offset: 0x000015F0
		public string OutputExcel(System.Data.DataTable dt, string strTitle, string FilePath)
		{
			this.beforeTime = DateTime.Now;
			int rowIndex = 4;
			int colIndex = 1;
			Application excel = new ApplicationClass();
			_Workbook xBk = excel.Workbooks.Add(true);
			_Worksheet xSt = (_Worksheet)xBk.ActiveSheet;
			foreach (object obj in dt.Columns)
			{
				DataColumn col = (DataColumn)obj;
				colIndex++;
				excel.Cells[4, colIndex] = col.ColumnName;
				xSt.get_Range(excel.Cells[4, colIndex], excel.Cells[4, colIndex]).Font.Bold = true;
				xSt.get_Range(excel.Cells[4, colIndex], excel.Cells[4, colIndex]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				xSt.get_Range(excel.Cells[4, colIndex], excel.Cells[4, colIndex]).Select();
				xSt.get_Range(excel.Cells[4, colIndex], excel.Cells[4, colIndex]).Interior.ColorIndex = this.titleColorindex;
			}
			foreach (object obj2 in dt.Rows)
			{
				DataRow row = (DataRow)obj2;
				rowIndex++;
				colIndex = 1;
				foreach (object obj3 in dt.Columns)
				{
					DataColumn col2 = (DataColumn)obj3;
					colIndex++;
					if (col2.DataType == Type.GetType("System.DateTime"))
					{
						excel.Cells[rowIndex, colIndex] = Convert.ToDateTime(row[col2.ColumnName].ToString()).ToString("yyyy-MM-dd");
						xSt.get_Range(excel.Cells[rowIndex, colIndex], excel.Cells[rowIndex, colIndex]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
					}
					else if (col2.DataType == Type.GetType("System.String"))
					{
						excel.Cells[rowIndex, colIndex] = "'" + row[col2.ColumnName].ToString();
						xSt.get_Range(excel.Cells[rowIndex, colIndex], excel.Cells[rowIndex, colIndex]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
					}
					else
					{
						excel.Cells[rowIndex, colIndex] = row[col2.ColumnName].ToString();
					}
				}
			}
			int rowSum = rowIndex + 1;
			int colSum = 2;
			excel.Cells[rowSum, 2] = "合计";
			xSt.get_Range(excel.Cells[rowSum, 2], excel.Cells[rowSum, 2]).HorizontalAlignment = XlHAlign.xlHAlignCenter;
			xSt.get_Range(excel.Cells[rowSum, colSum], excel.Cells[rowSum, colIndex]).Select();
			excel.Cells[2, 2] = strTitle;
			xSt.get_Range(excel.Cells[2, 2], excel.Cells[2, 2]).Font.Bold = true;
			xSt.get_Range(excel.Cells[2, 2], excel.Cells[2, 2]).Font.Size = 22;
			xSt.get_Range(excel.Cells[4, 2], excel.Cells[rowSum, colIndex]).Select();
			xSt.get_Range(excel.Cells[4, 2], excel.Cells[rowSum, colIndex]).Columns.AutoFit();
			xSt.get_Range(excel.Cells[2, 2], excel.Cells[2, colIndex]).Select();
			xSt.get_Range(excel.Cells[2, 2], excel.Cells[2, colIndex]).HorizontalAlignment = XlHAlign.xlHAlignCenterAcrossSelection;
			xSt.get_Range(excel.Cells[4, 2], excel.Cells[rowSum, colIndex]).Borders.LineStyle = 1;
			xSt.get_Range(excel.Cells[4, 2], excel.Cells[rowSum, 2]).Borders[XlBordersIndex.xlEdgeLeft].Weight = XlBorderWeight.xlThick;
			xSt.get_Range(excel.Cells[4, 2], excel.Cells[4, colIndex]).Borders[XlBordersIndex.xlEdgeTop].Weight = XlBorderWeight.xlThick;
			xSt.get_Range(excel.Cells[4, colIndex], excel.Cells[rowSum, colIndex]).Borders[XlBordersIndex.xlEdgeRight].Weight = XlBorderWeight.xlThick;
			xSt.get_Range(excel.Cells[rowSum, 2], excel.Cells[rowSum, colIndex]).Borders[XlBordersIndex.xlEdgeBottom].Weight = XlBorderWeight.xlThick;
			this.afterTime = DateTime.Now;
			this.ClearFile(FilePath);
			string filename = DateTime.Now.ToString("yyyyMMddHHmmssff") + ".xls";
			excel.ActiveWorkbook.SaveAs(FilePath + filename, XlFileFormat.xlExcel9795, null, null, false, false, XlSaveAsAccessMode.xlNoChange, null, null, null, null, null);
			xBk.Close(null, null, null);
			excel.Workbooks.Close();
			excel.Quit();
			if (xSt != null)
			{
				Marshal.ReleaseComObject(xSt);
				xSt = null;
			}
			if (xBk != null)
			{
				Marshal.ReleaseComObject(xBk);
				xBk = null;
			}
			if (excel != null)
			{
				Marshal.ReleaseComObject(excel);
				excel = null;
			}
			GC.Collect();
			return filename;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003C4C File Offset: 0x00001E4C
		public void KillExcelProcess()
		{
			foreach (Process myProcess in Process.GetProcessesByName("Excel"))
			{
				DateTime startTime = myProcess.StartTime;
				if (startTime > this.beforeTime && startTime < this.afterTime)
				{
					myProcess.Kill();
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003CA0 File Offset: 0x00001EA0
		public string DataExcel(System.Data.DataTable dt, string strTitle, string FilePath, Hashtable nameList)
		{
			cExcelFile excel = new cExcelFile();
			this.ClearFile(FilePath);
			string filename = DateTime.Now.ToString("yyyyMMddHHmmssff") + ".xls";
			excel.CreateFile(FilePath + filename);
			excel.PrintGridLines = false;
			cExcelFile.MarginTypes mt = cExcelFile.MarginTypes.xlsTopMargin;
			cExcelFile.MarginTypes mt2 = cExcelFile.MarginTypes.xlsLeftMargin;
			cExcelFile.MarginTypes mt3 = cExcelFile.MarginTypes.xlsRightMargin;
			cExcelFile.MarginTypes mt4 = cExcelFile.MarginTypes.xlsBottomMargin;
			double height = 1.5;
			excel.SetMargin(ref mt, ref height);
			excel.SetMargin(ref mt2, ref height);
			excel.SetMargin(ref mt3, ref height);
			excel.SetMargin(ref mt4, ref height);
			cExcelFile.FontFormatting ff = cExcelFile.FontFormatting.xlsNoFormat;
			string font = "宋体";
			short fontsize = 9;
			excel.SetFont(ref font, ref fontsize, ref ff);
			byte b = 1;
			byte b2 = 12;
			short s3 = 12;
			excel.SetColumnWidth(ref b, ref b2, ref s3);
			string header = "页眉";
			string footer = "页脚";
			excel.SetHeader(ref header);
			excel.SetFooter(ref footer);
			cExcelFile.ValueTypes vt = cExcelFile.ValueTypes.xlsText;
			cExcelFile.CellFont cf = cExcelFile.CellFont.xlsFont0;
			cExcelFile.CellAlignment ca = cExcelFile.CellAlignment.xlsCentreAlign;
			cExcelFile.CellHiddenLocked chl = cExcelFile.CellHiddenLocked.xlsNormal;
			int cellformat = 1;
			int rowIndex = 1;
			int colIndex = 0;
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				colIndex++;
				string name = dataColumn.ColumnName.Trim();
				object namestr = name;
				IDictionaryEnumerator Enum = nameList.GetEnumerator();
				while (Enum.MoveNext())
				{
					if (Enum.Key.ToString().Trim() == name)
					{
						namestr = Enum.Value;
					}
				}
				excel.WriteValue(ref vt, ref cf, ref ca, ref chl, ref rowIndex, ref colIndex, ref namestr, ref cellformat);
			}
			foreach (object obj2 in dt.Rows)
			{
				DataRow row = (DataRow)obj2;
				rowIndex++;
				colIndex = 0;
				foreach (object obj3 in dt.Columns)
				{
					DataColumn col = (DataColumn)obj3;
					colIndex++;
					if (col.DataType == Type.GetType("System.DateTime"))
					{
						object str = Convert.ToDateTime(row[col.ColumnName].ToString()).ToString("yyyy-MM-dd");
						excel.WriteValue(ref vt, ref cf, ref ca, ref chl, ref rowIndex, ref colIndex, ref str, ref cellformat);
					}
					else
					{
						object str2 = row[col.ColumnName].ToString();
						excel.WriteValue(ref vt, ref cf, ref ca, ref chl, ref rowIndex, ref colIndex, ref str2, ref cellformat);
					}
				}
			}
			excel.CloseFile();
			return filename;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003F84 File Offset: 0x00002184
		public string DataExcelCustom(System.Data.DataTable dt, string strTitle, string FilePath, Hashtable nameList)
		{
			cExcelFile excel = new cExcelFile();
			string filename = strTitle + ".xls";
			excel.CreateFile(FilePath + filename);
			excel.PrintGridLines = false;
			cExcelFile.MarginTypes mt = cExcelFile.MarginTypes.xlsTopMargin;
			cExcelFile.MarginTypes mt2 = cExcelFile.MarginTypes.xlsLeftMargin;
			cExcelFile.MarginTypes mt3 = cExcelFile.MarginTypes.xlsRightMargin;
			cExcelFile.MarginTypes mt4 = cExcelFile.MarginTypes.xlsBottomMargin;
			double height = 1.5;
			excel.SetMargin(ref mt, ref height);
			excel.SetMargin(ref mt2, ref height);
			excel.SetMargin(ref mt3, ref height);
			excel.SetMargin(ref mt4, ref height);
			cExcelFile.FontFormatting ff = cExcelFile.FontFormatting.xlsNoFormat;
			string font = "宋体";
			short fontsize = 9;
			excel.SetFont(ref font, ref fontsize, ref ff);
			byte b = 1;
			byte b2 = 12;
			short s3 = 12;
			excel.SetColumnWidth(ref b, ref b2, ref s3);
			string header = "页眉";
			string footer = "页脚";
			excel.SetHeader(ref header);
			excel.SetFooter(ref footer);
			cExcelFile.ValueTypes vt = cExcelFile.ValueTypes.xlsText;
			cExcelFile.CellFont cf = cExcelFile.CellFont.xlsFont0;
			cExcelFile.CellAlignment ca = cExcelFile.CellAlignment.xlsCentreAlign;
			cExcelFile.CellHiddenLocked chl = cExcelFile.CellHiddenLocked.xlsNormal;
			int cellformat = 1;
			int rowIndex = 1;
			int colIndex = 0;
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				colIndex++;
				string name = dataColumn.ColumnName.Trim();
				object namestr = name;
				IDictionaryEnumerator Enum = nameList.GetEnumerator();
				while (Enum.MoveNext())
				{
					if (Enum.Key.ToString().Trim() == name)
					{
						namestr = Enum.Value;
					}
				}
				excel.WriteValue(ref vt, ref cf, ref ca, ref chl, ref rowIndex, ref colIndex, ref namestr, ref cellformat);
			}
			foreach (object obj2 in dt.Rows)
			{
				DataRow row = (DataRow)obj2;
				rowIndex++;
				colIndex = 0;
				foreach (object obj3 in dt.Columns)
				{
					DataColumn col = (DataColumn)obj3;
					colIndex++;
					if (col.DataType == Type.GetType("System.DateTime"))
					{
						object str = Convert.ToDateTime(row[col.ColumnName].ToString()).ToString("yyyy-MM-dd");
						excel.WriteValue(ref vt, ref cf, ref ca, ref chl, ref rowIndex, ref colIndex, ref str, ref cellformat);
					}
					else
					{
						object str2 = row[col.ColumnName].ToString();
						excel.WriteValue(ref vt, ref cf, ref ca, ref chl, ref rowIndex, ref colIndex, ref str2, ref cellformat);
					}
				}
			}
			excel.CloseFile();
			return filename;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004250 File Offset: 0x00002450
		private void ClearFile(string FilePath)
		{
			string[] Files = Directory.GetFiles(FilePath);
			if (Files.Length > 10)
			{
				for (int i = 0; i < 10; i++)
				{
					try
					{
						File.Delete(Files[i]);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004298 File Offset: 0x00002498
		private void excel_(string fileautoname, string filepath, string sql_qian, string sql_hou, string sql_ChineseToEnglish)
		{
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000429A File Offset: 0x0000249A
		public string yesorno(string name, string sql)
		{
			return "";
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000042A4 File Offset: 0x000024A4
		public static void ExportEasy(System.Data.DataTable dtSource, string strFieldName, string strFileName, string rootPath)
		{
			HSSFWorkbook workbook = new HSSFWorkbook();
			HSSFSheet sheet = (HSSFSheet)workbook.CreateSheet("Sheet1");
			HSSFRow dataRow = (HSSFRow)sheet.CreateRow(0);
			if (strFieldName.Equals(""))
			{
				using (IEnumerator enumerator = dtSource.Columns.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataColumn column = (DataColumn)obj;
						dataRow.CreateCell(column.Ordinal).SetCellValue(column.ColumnName);
					}
					goto IL_CC;
				}
			}
			int i = 0;
			foreach (string strColumnName in strFieldName.Split(new char[]
			{
				','
			}))
			{
				dataRow.CreateCell(i).SetCellValue(strColumnName);
				i++;
			}
			IL_CC:
			for (int j = 0; j < dtSource.Rows.Count; j++)
			{
				dataRow = (HSSFRow)sheet.CreateRow(j + 1);
				for (int k = 0; k < dtSource.Columns.Count; k++)
				{
					dataRow.CreateCell(k).SetCellValue(dtSource.Rows[j][k].ToString());
				}
			}
			string tmpDesDir = rootPath;
			foreach (string tmpDir in strFileName.Split(new char[]
			{
				'/'
			}))
			{
				if (!tmpDir.Equals("") && !tmpDir.Contains(".") && !tmpDir.Contains(":"))
				{
					tmpDesDir = tmpDesDir + "\\" + tmpDir;
					if (!Directory.Exists(tmpDesDir.Replace("\\\\", "\\")))
					{
						Directory.CreateDirectory(tmpDesDir);
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fs = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
				{
					workbook.Write(fs);
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000044EC File Offset: 0x000026EC
		public static System.Data.DataTable GetExcelData(string Path, int sheetIndex = 0, int rowIndex = 0)
		{
			HSSFWorkbook hssfworkbook;
			using (FileStream file = new FileStream(Path, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(file);
			}
			IEnumerator rows = ((HSSFSheet)hssfworkbook.GetSheetAt(sheetIndex)).GetRowEnumerator();
			System.Data.DataTable dt = new System.Data.DataTable();
			if (rows.MoveNext())
			{
				HSSFRow rowTitle = (HSSFRow)rows.Current;
				for (int i = rowIndex; i < (int)rowTitle.LastCellNum; i++)
				{
					HSSFCell cell = (HSSFCell)rowTitle.GetCell(i);
					if (cell != null)
					{
						dt.Columns.Add(cell.ToString().Trim());
					}
				}
				while (rows.MoveNext())
				{
					object obj = rows.Current;
					HSSFRow row = (HSSFRow)obj;
					DataRow dr = dt.NewRow();
					for (int j = 0; j < (int)row.LastCellNum; j++)
					{
						try
						{
							HSSFCell cell2 = (HSSFCell)row.GetCell(j);
							if (cell2 == null)
							{
								dr[j] = null;
							}
							else
							{
								try
								{
									switch (cell2.CellType)
									{
									case CellType.Numeric:
										if (DateUtil.IsCellDateFormatted(cell2))
										{
											dr[j] = cell2.DateCellValue;
											goto IL_170;
										}
										dr[j] = cell2.NumericCellValue;
										goto IL_170;
									case CellType.String:
										dr[j] = cell2.ToString().Trim();
										goto IL_170;
									case CellType.Boolean:
										dr[j] = cell2.BooleanCellValue;
										goto IL_170;
									}
									dr[j] = cell2.ToString();
									IL_170:;
								}
								catch
								{
									CellType cachedFormulaResultType = cell2.CachedFormulaResultType;
									if (cachedFormulaResultType != CellType.Numeric)
									{
										if (cachedFormulaResultType != CellType.Boolean)
										{
											if (cachedFormulaResultType == CellType.Error)
											{
												dr[j] = ErrorEval.GetText((int)cell2.ErrorCellValue);
											}
										}
										else
										{
											dr[j] = cell2.BooleanCellValue;
										}
									}
									else if (DateUtil.IsCellDateFormatted(cell2))
									{
										dr[j] = cell2.DateCellValue.ToString("yyyy-MM-dd hh:MM:ss");
									}
									else
									{
										dr[j] = cell2.NumericCellValue;
									}
								}
							}
						}
						catch
						{
						}
					}
					dt.Rows.Add(dr);
				}
				return dt;
			}
			throw new Exception("无效格式");
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004784 File Offset: 0x00002984
		public static System.Data.DataTable getExcelData(string fileName, out int errCode)
		{
			HSSFWorkbook hssfworkbook;
			using (FileStream file = new FileStream(fileName, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(file);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rows = hssfsheet.GetRowEnumerator();
			System.Data.DataTable dt = new System.Data.DataTable();
			errCode = 0;
			if (hssfsheet.LastRowNum > 0)
			{
				int i = 0;
				while (rows.MoveNext())
				{
					i++;
					if (i == 1)
					{
						HSSFRow row = (HSSFRow)rows.Current;
						DataRow dr = dt.NewRow();
						for (int j = 0; j <= (int)row.LastCellNum; j++)
						{
							HSSFCell cell = (HSSFCell)row.GetCell(j);
							if (cell == null)
							{
								dr[0] = null;
							}
							else
							{
								dt.Columns.Add(cell.ToString());
							}
						}
					}
					else
					{
						HSSFRow row2 = (HSSFRow)rows.Current;
						DataRow dr2 = dt.NewRow();
						bool bAllEmpty = true;
						try
						{
							for (int k = 0; k < dt.Columns.Count; k++)
							{
								HSSFCell cell2 = (HSSFCell)row2.GetCell(k);
								if (cell2 == null)
								{
									dr2[k] = null;
								}
								else
								{
									bAllEmpty = false;
									dr2[k] = cell2.ToString();
								}
							}
						}
						catch (Exception)
						{
							throw;
						}
						if (!bAllEmpty)
						{
							dt.Rows.Add(dr2);
						}
					}
				}
			}
			else
			{
				errCode = 11;
			}
			return dt;
		}

		// Token: 0x04000010 RID: 16
		private int titleColorindex = 15;

		// Token: 0x04000011 RID: 17
		private DateTime beforeTime;

		// Token: 0x04000012 RID: 18
		private DateTime afterTime;
	}
}
