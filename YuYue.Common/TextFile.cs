using System;
using System.IO;
using System.Text;

namespace YuYue.Common
{
	// Token: 0x0200001E RID: 30
	public class TextFile
	{
		// Token: 0x06000110 RID: 272 RVA: 0x0000B4F4 File Offset: 0x000096F4
		public static void WriteFile(string str, string FileName)
		{
			StreamWriter sr;
			if (File.Exists(FileName))
			{
				sr = File.CreateText(FileName);
			}
			else
			{
				sr = File.CreateText(FileName);
			}
			sr.WriteLine(str);
			sr.Close();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000B528 File Offset: 0x00009728
		public static void WriteToFile(string message, string filePath)
		{
			try
			{
				FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate);
				byte[] buff = Encoding.GetEncoding("GB18030").GetBytes(message);
				fileStream.Write(buff, 0, buff.Length);
				fileStream.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000B574 File Offset: 0x00009774
		public static string ReadToString(string filePath)
		{
			FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate);
			byte[] bt = new byte[fs.Length];
			fs.Read(bt, 0, bt.Length);
			string @string = Encoding.GetEncoding("GB18030").GetString(bt);
			fs.Close();
			return @string;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000B5B8 File Offset: 0x000097B8
		public static void WriteToFile1(string message, string filePath)
		{
			try
			{
				FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.Write(message);
				streamWriter.Flush();
				streamWriter.Close();
				fileStream.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000B600 File Offset: 0x00009800
		public static string ReadToString1(string filePath)
		{
			StreamReader din = new StreamReader(filePath, Encoding.GetEncoding("utf-8"));
			string html = "";
			while (din.Peek() > -1)
			{
				html += din.ReadToEnd();
			}
			din.Close();
			return html;
		}
	}
}
