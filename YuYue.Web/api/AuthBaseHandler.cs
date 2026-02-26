using System;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using log4net;
using Newtonsoft.Json;
using YuYue.Authority;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x0200001B RID: 27
	public class AuthBaseHandler : AdminBase, IHttpHandler, IRequiresSessionState
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00010544 File Offset: 0x0000E744
		public override void ProcessRequest(HttpContext context)
		{
			Guid _UserId;
			if (!Guid.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("auth_UserId")), out _UserId))
			{
				this.Clear(context);
				DataResult result = new DataResult();
				result.code = 401;
				result.msg = "没有登录";
				context.Response.Write(JsonConvert.SerializeObject(result));
				context.Response.End();
			}
			this.AjaxRequest(context);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000105B0 File Offset: 0x0000E7B0
		private void Clear(HttpContext context)
		{
			context.Session.Clear();
			context.Session.Abandon();
			int limit = context.Request.Cookies.Count;
			for (int i = 0; i < limit; i++)
			{
				string cookieName = context.Request.Cookies[i].Name;
				HttpCookie aCookie = new HttpCookie(cookieName);
				aCookie.Value = "";
				aCookie.Expires = DateTime.Now.AddDays(-1.0);
				context.Response.Cookies.Add(aCookie);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00010648 File Offset: 0x0000E848
		public void WriteSysLog(string actionName, string remark, int stausCode)
		{
			try
			{
				HttpContext context = HttpContext.Current;
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				YuYue.Model.sys_log model = new YuYue.Model.sys_log();
				model.user_id = base.UserInfo.Id;
				model.user_cname = base.UserInfo.Cname;
				string _ip = context.Request.UserHostAddress;
				model.user_ip = ((_ip == "::1") ? "127.0.0.1" : _ip);
				model.browser = Utils.GetBrowserByUserAgent(context.Request.UserAgent);
				model.OS = Utils.GetOSNameByUserAgent(context.Request.UserAgent);
				model.add_time = DateTime.Now;
				YuYue.Model.sys_log sys_log = model;
				Uri urlReferrer = context.Request.UrlReferrer;
				sys_log.UrlReferrer = ((urlReferrer != null) ? urlReferrer.AbsoluteUri : null);
				model.CallMethod = context.Request.Url.AbsolutePath;
				model.CallMethodArgs = context.Request.Url.Query.TrimStart(new char[]
				{
					'?'
				});
				model.RequestType = context.Request.HttpMethod;
				model.module_id = "";
				model.action_name = actionName;
				model.remark = remark;
				model.StausText = EnumDescription.GetDescription((CodeTable.ResultCode)stausCode);
				model.ColumnId = base.ColumnId;
				model.ColumnPath = base.ColumnPath;
				bll.Add(model);
			}
			catch (Exception ex)
			{
				ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
				_log.Error(string.Format("写入日志方法发生错误:WriteSysLog({0},{1},{2});", actionName, ex.Message, 500));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000037C0 File Offset: 0x000019C0
		public virtual void AjaxRequest(HttpContext context)
		{
		}
	}
}
