using System;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x02000023 RID: 35
	public class index : AuthBaseHandler
	{
		// Token: 0x0600013F RID: 319 RVA: 0x000171B0 File Offset: 0x000153B0
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "首页接口";
			string _ModuleName = "首页-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "GetCurrUser"))
			{
				if (_action == "EditPwd")
				{
					result = this.EditPwd();
					result.name = "修改密码";
				}
			}
			else
			{
				result = this.GetCurrUser();
				result.name = "获取用户信息";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00017274 File Offset: 0x00015474
		private DataResult GetCurrUser()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				result.data = bll.GetUserInfo(base.UserId);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000172EC File Offset: 0x000154EC
		private DataResult EditPwd()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "密码修改成功";
			try
			{
				string _oldPwd = Utils.GetFormString("oldPwd");
				string _newPwd = DESEncrypt.Encrypt(Utils.GetFormString("newPwd").Trim(), "Xue@Yun#888~");
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo model = bll.GetModel(base.UserId);
				if (DESEncrypt.Encrypt(_oldPwd, "Xue@Yun#888~") != model.Pwd)
				{
					result.code = 400;
					result.msg = "旧密码不正确，请重新输入！";
				}
				else if (!bll.Update("Pwd='" + _newPwd + "'", base.UserId))
				{
					result.code = 400;
					result.msg = "密码修改失败，请重试";
				}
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
