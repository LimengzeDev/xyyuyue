using System;
using System.Web;
using YuYue.BLL;
using YuYue.Common;

namespace YuYue.Web.api
{
	// Token: 0x02000024 RID: 36
	public class menu : AuthBaseHandler
	{
		// Token: 0x06000143 RID: 323 RVA: 0x000173EC File Offset: 0x000155EC
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			string _action = context.Request.QueryString["action"];
			if (_action == "GetMenuTree")
			{
				result = this.GetMenuTree(context);
				result.name = "获取菜单树数据";
			}
			base.WriteSysLog(result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00017474 File Offset: 0x00015674
		private DataResult GetMenuTree(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				auth_module bll = new auth_module();
				object obj = bll.GetMenuTree("0", base.IsAdmin ? null : base.UserAuth);
				result.data = obj;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}
	}
}
