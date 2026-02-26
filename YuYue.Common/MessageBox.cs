using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace YuYue.Common
{
	// Token: 0x02000017 RID: 23
	public class MessageBox
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x000061A0 File Offset: 0x000043A0
		private MessageBox()
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000061A8 File Offset: 0x000043A8
		public static void Show(Page page, string msg)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "Script" + Guid.NewGuid().ToString(), "<script language='javascript' defer>alert('" + msg.Replace("'", "").Replace("\r\n", "") + "');</script>", true);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006212 File Offset: 0x00004412
		public static void ShowConfirm(WebControl Control, string msg)
		{
			Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006234 File Offset: 0x00004434
		public static void ShowConfirmAndRedirect(Page page, string msg, string url)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "Script" + Guid.NewGuid().ToString(), string.Concat(new string[]
			{
				"<script language='javascript' defer>if(confirm('",
				msg,
				"')){window.location=\"",
				url,
				"\";}</script>"
			}));
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000629C File Offset: 0x0000449C
		public static void ShowAndRedirect(Page page, string msg, string url)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "Script" + Guid.NewGuid().ToString(), string.Concat(new string[]
			{
				"<script language='javascript' defer>alert('",
				msg,
				"');window.location=\"",
				url,
				"\"</script>"
			}));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006304 File Offset: 0x00004504
		public static void ShowAndRedirect(Page page, string msg, string url, bool newWindowOpen)
		{
			StringBuilder Builder = new StringBuilder();
			Builder.Append("<script language='javascript' defer>");
			Builder.AppendFormat("alert('{0}');", msg);
			if (newWindowOpen)
			{
				Builder.AppendFormat("top.location.href='{0}'", url);
			}
			else
			{
				Builder.AppendFormat("location.href='{0}'", url);
			}
			Builder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "Script" + Guid.NewGuid().ToString(), Builder.ToString());
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006390 File Offset: 0x00004590
		public static void ShowAndRedirect(Page page, string url, bool newWindowOpen)
		{
			StringBuilder Builder = new StringBuilder();
			Builder.Append("<script language='javascript' defer>");
			if (newWindowOpen)
			{
				Builder.AppendFormat("top.location.href='{0}'", url);
			}
			else
			{
				Builder.AppendFormat("location.href='{0}'", url);
			}
			Builder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "Script" + Guid.NewGuid().ToString(), Builder.ToString());
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006410 File Offset: 0x00004610
		public static void ResponseScript(Page page, string script)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "Script" + Guid.NewGuid().ToString(), "<script language='javascript'>" + script + "</script>");
		}
	}
}
