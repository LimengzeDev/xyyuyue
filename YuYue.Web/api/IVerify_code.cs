using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.SessionState;
using YuYue.Common;

namespace YuYue.Web.api
{
	// Token: 0x0200002C RID: 44
	public class IVerify_code : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x0600018F RID: 399 RVA: 0x0001C048 File Offset: 0x0001A248
		public void ProcessRequest(HttpContext context)
		{
			this.type = Utils.GetQueryInt("type");
			int codeW = 100;
			int codeH = 42;
			int fontSize = 20;
			string chkCode = string.Empty;
			Color[] color = new Color[]
			{
				Color.DarkMagenta,
				Color.Red,
				Color.Blue,
				Color.Green,
				Color.Orange,
				Color.Brown,
				Color.DarkGreen,
				Color.Tomato,
				Color.DarkCyan
			};
			string[] font = new string[]
			{
				"Times New Roman",
				"Verdana",
				"Arial",
				"Gungsuh",
				"Impact"
			};
			char[] character = new char[]
			{
				'2',
				'3',
				'4',
				'5',
				'6',
				'7',
				'8',
				'9',
				'a',
				'b',
				'd',
				'e',
				'f',
				'h',
				'k',
				'm',
				'n',
				'r',
				'x',
				'y',
				'2',
				'3',
				'4',
				'5',
				'6',
				'7',
				'8',
				'9',
				'A',
				'B',
				'C',
				'D',
				'E',
				'F',
				'G',
				'H',
				'J',
				'K',
				'2',
				'3',
				'4',
				'5',
				'6',
				'7',
				'8',
				'9',
				'L',
				'M',
				'N',
				'P',
				'R',
				'S',
				'T',
				'W',
				'X',
				'Y'
			};
			if (this.type == 1)
			{
				character = new char[]
				{
					'0',
					'1',
					'2',
					'3',
					'4',
					'5',
					'6',
					'7',
					'8',
					'9'
				};
			}
			else if (this.type == 2)
			{
				character = new char[]
				{
					'a',
					'b',
					'd',
					'e',
					'f',
					'h',
					'k',
					'm',
					'n',
					'r',
					'x',
					'y',
					'A',
					'B',
					'C',
					'D',
					'E',
					'F',
					'G',
					'H',
					'J',
					'K',
					'L',
					'M',
					'N',
					'P',
					'R',
					'S',
					'T',
					'W',
					'X',
					'Y'
				};
			}
			Random rnd = new Random();
			for (int i = 0; i < 4; i++)
			{
				chkCode += character[rnd.Next(character.Length)].ToString();
			}
			context.Session["code_img"] = chkCode;
			Bitmap bmp = new Bitmap(codeW, codeH);
			Graphics g = Graphics.FromImage(bmp);
			g.Clear(Color.White);
			for (int j = 0; j < 2; j++)
			{
				int x = rnd.Next(codeW);
				int y = rnd.Next(codeH);
				int x2 = rnd.Next(codeW);
				int y2 = rnd.Next(codeH);
				Color clr = color[rnd.Next(color.Length)];
				g.DrawLine(new Pen(clr), x, y, x2, y2);
			}
			for (int k = 0; k < chkCode.Length; k++)
			{
				string fnt = font[rnd.Next(font.Length)];
				Font ft = new Font(fnt, (float)fontSize);
				Color clr2 = color[rnd.Next(color.Length)];
				g.DrawString(chkCode[k].ToString(), ft, new SolidBrush(clr2), (float)k * 23f + 2f, 2f);
			}
			for (int l = 0; l < 80; l++)
			{
				int x3 = rnd.Next(bmp.Width);
				int y3 = rnd.Next(bmp.Height);
				Color clr3 = color[rnd.Next(color.Length)];
				bmp.SetPixel(x3, y3, clr3);
			}
			context.Response.Buffer = true;
			context.Response.ExpiresAbsolute = DateTime.Now.AddMilliseconds(0.0);
			context.Response.Expires = 0;
			context.Response.CacheControl = "no-cache";
			context.Response.AppendHeader("Pragma", "No-Cache");
			MemoryStream ms = new MemoryStream();
			try
			{
				bmp.Save(ms, ImageFormat.Png);
				context.Response.ClearContent();
				context.Response.ContentType = "image/Png";
				context.Response.BinaryWrite(ms.ToArray());
			}
			finally
			{
				bmp.Dispose();
				g.Dispose();
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000062 RID: 98
		private int type;
	}
}
