using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using log4net;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x0200001A RID: 26
	public class auth : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x060000DE RID: 222 RVA: 0x0000FC24 File Offset: 0x0000DE24
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "Login"))
			{
				if (_action == "Logout")
				{
					result = this.Logout(context);
				}
			}
			else
			{
				result = this.Login(context);
			}
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000FCA4 File Offset: 0x0000DEA4
		private DataResult Login(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "用户登录";
			try
			{
				string _name = Utils.GetFormString("name").Trim();
				string _pwd = Utils.GetFormString("pwd");
				string _ckcode = Utils.GetFormString("ckcode").Trim().ToLower();
				if (_name == "" || _pwd == "")
				{
					result.msg = "用户名或密码无效！";
					result.code = 400;
				}
				else if (_ckcode == "")
				{
					result.msg = "验证码无效！";
					result.code = 400;
				}
				else if (context.Session["code_img"] == null || _ckcode != context.Session["code_img"].ToString().ToLower())
				{
					result.msg = "验证码不正确！";
					result.code = 400;
				}
				else
				{
					YuYue.BLL.auth_userInfo bllUser = new YuYue.BLL.auth_userInfo();
					YuYue.Model.auth_userInfo modelUser = new YuYue.Model.auth_userInfo();
					modelUser = bllUser.GetUser(_name);
					if (modelUser == null)
					{
						result.msg = "账号或密码错误！";
						result.code = 400;
					}
					else if (_pwd == DESEncrypt.Decrypt(modelUser.Pwd, "Xue@Yun#888~"))
					{
						if (modelUser.IsEnable == 0)
						{
							result.msg = "账号被禁用，无法登录！";
							result.code = 400;
						}
						else
						{
							string _domain = context.Request.Url.Authority.ToLower();
							YuYue.BLL.sys_config bllConfig = new YuYue.BLL.sys_config();
							YuYue.Model.sys_config modelConfig = bllConfig.GetModelByDomain(_domain);
							if (modelConfig == null || modelConfig.IsEnabled == 0)
							{
								result.code = 400;
								result.msg = "系统配置不存在！";
								return result;
							}
							int _columnId = modelConfig.ColumnId;
							string _columnPath = modelConfig.ColumnPath;
							if (modelUser.ColumnId > 0 && modelUser.ColumnId != _columnId)
							{
								result.code = 400;
								result.msg = "用户名不存在，请重试！";
								return result;
							}
							modelUser.LoginTime = new DateTime?(DateTime.Now);
							bllUser.Update(modelUser);
							this.WriteSysLog("系统认证-" + result.name, result.msg, result.code, modelUser, _columnId, _columnPath);
							int _expires = 600;
							Utils.CookieWrite("auth_UserId", DESEncrypt.Encrypt(modelUser.Id.ToString()), _expires);
							Utils.CookieWrite("auth_UserInfo", DESEncrypt.Encrypt(JsonHelper.SerializeObject(modelUser)), _expires);
							Utils.CookieWrite("auth_ColumnId", DESEncrypt.Encrypt(_columnId.ToString()), _expires);
							Utils.CookieWrite("auth_ColumnPath", DESEncrypt.Encrypt(_columnPath), _expires);
							Utils.CookieWrite("auth_ConfigInfo", DESEncrypt.Encrypt(JsonHelper.SerializeObject(modelConfig)), _expires);
							string _AuthorityStr = "";
							string _AuthorityStrM = "";
							List<string> _auths = new List<string>();
							List<string> _authMs = new List<string>();
							YuYue.BLL.auth_dept bllDept = new YuYue.BLL.auth_dept();
							YuYue.Model.auth_dept modelDept = bllDept.GetModel(modelUser.DeptId);
							if (modelDept != null && !string.IsNullOrWhiteSpace(modelDept.Authority))
							{
								_auths.Add(modelDept.Authority);
								_authMs.Add(modelDept.AuthorityM);
							}
							YuYue.BLL.auth_Role bllRole = new YuYue.BLL.auth_Role();
							DataSet ds = bllRole.GetList(" charindex(convert(varchar(50),Id),'" + modelUser.RoleIds + "')>0  ");
							if (ds != null && ds.Tables[0].Rows.Count > 0)
							{
								List<YuYue.Model.auth_Role> _roles = bllRole.DataTableToList(ds.Tables[0]);
								_auths.AddRange((from t in _roles
								where t.Authority != ""
								select t.Authority).ToList<string>());
								_authMs.AddRange((from t in _roles
								where t.AuthorityM != ""
								select t.AuthorityM).ToList<string>());
							}
							if (_auths.Count > 0)
							{
								string _tempAuthStr = string.Join("", _auths);
								string _tempAuthMStr = string.Join("", _authMs);
								_AuthorityStr = string.Format("|{0}|", string.Join("|", _tempAuthStr.Split(new string[]
								{
									"|"
								}, StringSplitOptions.RemoveEmptyEntries).Distinct<string>().ToList<string>()));
								_AuthorityStrM = string.Format("|{0}|", string.Join("|", _tempAuthMStr.Split(new string[]
								{
									"|"
								}, StringSplitOptions.RemoveEmptyEntries).Distinct<string>().ToList<string>()));
							}
							Utils.CookieWrite("auth_AuthorityStr", DESEncrypt.Encrypt(_AuthorityStr), _expires);
							Utils.CookieWrite("auth_AuthorityMStr", DESEncrypt.Encrypt(_AuthorityStrM), _expires);
						}
					}
					else
					{
						result.msg = "账号或密码错误！";
						result.code = 400;
					}
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00010224 File Offset: 0x0000E424
		private DataResult Logout(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "退出登录";
			if (Utils.CookieGet("auth_UserInfo") != null)
			{
				YuYue.Model.auth_userInfo _userInfo = new YuYue.Model.auth_userInfo();
				_userInfo = JsonHelper.DeserializeObject<YuYue.Model.auth_userInfo>(DESEncrypt.Decrypt(Utils.CookieGet("auth_UserInfo")));
				int _columnId = int.Parse(DESEncrypt.Decrypt(Utils.CookieGet("auth_ColumnId")));
				string _columnPath = DESEncrypt.Decrypt(Utils.CookieGet("auth_ColumnPath"));
				try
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
					return result;
				}
				catch (Exception ex)
				{
					result.code = 500;
					result.msg = "发生错误：" + ex.Message;
					return result;
				}
				finally
				{
					this.WriteSysLog("系统认证-" + result.name, result.msg, result.code, _userInfo, _columnId, _columnPath);
				}
			}
			result.code = 400;
			return result;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000103B4 File Offset: 0x0000E5B4
		public void WriteSysLog(string actionName, string remark, int stausCode, YuYue.Model.auth_userInfo userInfo, int columnId, string columnPath)
		{
			try
			{
				HttpContext context = HttpContext.Current;
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				YuYue.Model.sys_log model = new YuYue.Model.sys_log();
				model.user_id = userInfo.Id;
				model.user_cname = userInfo.Cname;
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
				model.ColumnId = columnId;
				model.ColumnPath = columnPath;
				bll.Add(model);
			}
			catch
			{
				ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
				_log.Info(string.Format("写入日志方法发生错误:WriteSysLog({0},{1},{2});", actionName, remark, stausCode));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
