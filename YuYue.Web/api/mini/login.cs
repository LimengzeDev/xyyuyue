using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using log4net;
using Newtonsoft.Json;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Web.api.mini
{
	// Token: 0x02000030 RID: 48
	public class login : IHttpHandler
	{
		// Token: 0x060001AE RID: 430 RVA: 0x0001F690 File Offset: 0x0001D890
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 2272946699U)
			{
				if (num <= 959213106U)
				{
					if (num != 201556419U)
					{
						if (num != 569692699U)
						{
							if (num == 959213106U)
							{
								if (_action == "getAccessToken")
								{
									result = this.getAccessToken(context);
								}
							}
						}
						else if (_action == "scanSuccess")
						{
							result = this.scanSuccess(context);
						}
					}
					else if (_action == "delFace")
					{
						result = this.delFace(context);
					}
				}
				else if (num != 1441655762U)
				{
					if (num != 1573770551U)
					{
						if (num == 2272946699U)
						{
							if (_action == "Logout")
							{
								result = this.Logout(context);
							}
						}
					}
					else if (_action == "Version")
					{
						result = this.Version(context);
					}
				}
				else if (_action == "Login")
				{
					result = this.Login(context);
				}
			}
			else if (num <= 3174000037U)
			{
				if (num != 2724976831U)
				{
					if (num != 3017730744U)
					{
						if (num == 3174000037U)
						{
							if (_action == "UpdateFace")
							{
								result = this.UpdateFace(context);
							}
						}
					}
					else if (_action == "EditPwd")
					{
						result = this.EditPwd(context);
					}
				}
				else if (_action == "getNewList")
				{
					result = this.getNewList(context);
				}
			}
			else if (num <= 3486326387U)
			{
				if (num != 3456560244U)
				{
					if (num == 3486326387U)
					{
						if (_action == "GetModule")
						{
							result = this.GetModule(context);
						}
					}
				}
				else if (_action == "getNewModel")
				{
					result = this.getNewModel(context);
				}
			}
			else if (num != 3682309701U)
			{
				if (num == 3841862224U)
				{
					if (_action == "ScanCheck")
					{
						result = this.ScanCheck(context);
					}
				}
			}
			else if (_action == "UpLoadAvatar")
			{
				result = this.UpLoadAvatar(context);
			}
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0001F938 File Offset: 0x0001DB38
		private DataResult getAccessToken(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "获取微信AccessToken";
			login.WxAccessToken token = new login.WxAccessToken();
			try
			{
				string url = "https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid=" + this.AppId + "&secret=" + this.secret;
				string res = new RequestHelper().RequestWithGet(url);
				result.msg = "获取微信AccessToken：" + res;
				if (!string.IsNullOrWhiteSpace(res))
				{
					token = JsonConvert.DeserializeObject<login.WxAccessToken>(res);
					if (token == null || string.IsNullOrEmpty(token.access_token))
					{
						result.code = 500;
						result.msg = "获取微信AccessToken：" + res;
					}
					else
					{
						token.ExpireTime = DateTime.Now.AddSeconds((double)(token.expires_in - 30L));
					}
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "获取微信AccessToken失败：" + ex.Message;
			}
			result.data = token;
			return result;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001FA48 File Offset: 0x0001DC48
		private DataResult GetModule(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "获取模块";
			try
			{
				Guid userId = Utils.GetQueryGuid("userId");
				YuYue.BLL.auth_userInfo bllUser = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo modelUser = new YuYue.Model.auth_userInfo();
				login.OnlineUserInfo _onlineUser = new login.OnlineUserInfo();
				modelUser = bllUser.GetModel(userId);
				string _AuthorityStr = "";
				List<string> _auths = new List<string>();
				YuYue.BLL.auth_dept bllDept = new YuYue.BLL.auth_dept();
				YuYue.Model.auth_dept modelDept = bllDept.GetModel(modelUser.DeptId);
				if (modelDept != null && !string.IsNullOrWhiteSpace(modelDept.AuthorityM))
				{
					_auths.Add(modelDept.AuthorityM);
				}
				YuYue.BLL.auth_Role bllRole = new YuYue.BLL.auth_Role();
				DataSet ds = bllRole.GetList(" charindex(convert(varchar(50),Id),'" + modelUser.RoleIds + "')>0  ");
				if (ds != null && ds.Tables[0].Rows.Count > 0)
				{
					List<YuYue.Model.auth_Role> roles = bllRole.DataTableToList(ds.Tables[0]);
					_auths.AddRange((from t in roles
					where t.AuthorityM != ""
					select t.AuthorityM).ToList<string>());
				}
				if (_auths.Count > 0)
				{
					string _tempAuthStr = string.Join("", _auths);
					_AuthorityStr = string.Format("|{0}|", string.Join("|", _tempAuthStr.Split(new string[]
					{
						"|"
					}, StringSplitOptions.RemoveEmptyEntries).Distinct<string>().ToList<string>()));
					_onlineUser.Authority = _AuthorityStr;
				}
				string in_auth = _AuthorityStr.Trim(new char[]
				{
					'|'
				}).Replace('|', ',');
				DataTable dt_list = new YuYue.BLL.xy_zd_value().GetZdList("AuthorityM", "a.zd_code in (" + in_auth + ")").Tables[0];
				_onlineUser.AppList = new List<login.ModelAppList>();
				if (dt_list != null && dt_list.Rows.Count > 0)
				{
					foreach (DataRow item in dt_list.Select("parent_code=0"))
					{
						login.ModelAppList modelAppList = new login.ModelAppList
						{
							name = item["zd_name"].ToString(),
							Code = item["zd_code"].ToString(),
							desc = ((item["Description"].ToString() != "") ? item["Description"].ToString() : null)
						};
						DataRow[] _dschilds = dt_list.Select("parent_code=" + modelAppList.Code);
						if (_dschilds != null && _dschilds.Length != 0)
						{
							foreach (DataRow dr in _dschilds)
							{
								login.ModelAppList childsAppList = new login.ModelAppList
								{
									name = dr["zd_name"].ToString(),
									Code = dr["zd_code"].ToString(),
									desc = ((dr["Description"].ToString() != "") ? dr["Description"].ToString() : null)
								};
								modelAppList.childs.Add(childsAppList);
							}
						}
						_onlineUser.AppList.Add(modelAppList);
						result.data = _onlineUser;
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

		// Token: 0x060001B1 RID: 433 RVA: 0x0001FE1C File Offset: 0x0001E01C
		private DataResult delFace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 400;
			result.msg = "失败";
			result.name = "删除人脸";
			try
			{
				Guid _userId = Utils.GetFormGuid("userId");
				string _msg = "";
				YuYue.Model.face_lib mode_face = new YuYue.BLL.face_lib().GetModel(_userId);
				if (mode_face != null)
				{
					string PicPath = "/userfiles" + mode_face.PicPath.Split(new string[]
					{
						"/userfiles"
					}, StringSplitOptions.None)[1];
					PicPath = HttpContext.Current.Server.MapPath(PicPath);
					if (File.Exists(PicPath))
					{
						File.Delete(PicPath);
					}
					string _folder = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, mode_face.ColumnId.ToString(), "user");
					string filename = mode_face.PicPath.Split(new string[]
					{
						"/user/"
					}, StringSplitOptions.None)[1];
					filename = "thumb_" + filename;
					string thumbPicPath = HttpContext.Current.Server.MapPath(_folder + filename);
					if (File.Exists(thumbPicPath))
					{
						File.Delete(thumbPicPath);
					}
					if (new YuYue.BLL.face_lib().Delete(_userId))
					{
						YuYue.Model.auth_userInfo modelUserInfo = new YuYue.BLL.auth_userInfo().GetModel(_userId);
						if (modelUserInfo != null)
						{
							new YuYue.BLL.face_delete_log().Add(modelUserInfo.ColumnId, _userId, modelUserInfo.Cname, 3);
							_msg = _msg + "【" + modelUserInfo.Cname + "】人脸数据删除成功！！<br/>";
						}
						result.code = 200;
					}
				}
				result.msg = _msg;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		private DataResult UpdateFace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 400;
			result.msg = "失败";
			result.name = "上传人脸";
			try
			{
				string _siteUrl = Utils.GetFormString("siteUrl");
				string _imgBase64 = Utils.GetFormString("img");
				Guid _userId = Utils.GetFormGuid("userId");
				if (_userId == Guid.Empty)
				{
					result.msg = "缺少用户id";
					return result;
				}
				if (string.IsNullOrEmpty(_siteUrl))
				{
					result.msg = "缺少站点url信息";
					return result;
				}
				if (string.IsNullOrEmpty(_imgBase64))
				{
					result.msg = "缺少人脸信息";
					return result;
				}
				YuYue.Model.auth_userInfo model_Membership = new YuYue.BLL.auth_userInfo().GetModel(_userId);
				if (model_Membership == null)
				{
					result.msg = "用户不存在";
					return result;
				}
				byte[] imageBytes = Convert.FromBase64String(_imgBase64);
				MemoryStream memoryStream = new MemoryStream(imageBytes, 0, imageBytes.Length);
				memoryStream.Write(imageBytes, 0, imageBytes.Length);
				Image image = Image.FromStream(memoryStream);
				string imgFileName = _userId.ToString().ToLower() + ".png";
				string _folder = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, model_Membership.ColumnId.ToString(), "user");
				string uploadPath = HttpContext.Current.Server.MapPath(_folder) + "\\";
				if (!Directory.Exists(uploadPath))
				{
					Directory.CreateDirectory(uploadPath);
				}
				if (File.Exists(uploadPath + imgFileName))
				{
					File.Delete(uploadPath + imgFileName);
				}
				image.Save(uploadPath + imgFileName);
				string PathImg = uploadPath + imgFileName;
				string thumbName = PathImg.Replace(Path.GetFileName(PathImg), "thumb_" + Path.GetFileName(PathImg));
				Thumbnail.MakeThumbnailImage(PathImg, thumbName, 150, 150, "Cut");
				DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
				long timeStamp = (long)(DateTime.Now - startTime).TotalSeconds;
				string PicPath = _siteUrl + _folder + imgFileName;
				if (!PicPath.Contains("http"))
				{
					PicPath = "http://" + PicPath;
				}
				YuYue.Model.face_lib modelFace = new YuYue.BLL.face_lib().GetModel(_userId);
				if (modelFace == null)
				{
					modelFace = new YuYue.Model.face_lib();
					modelFace.UserId = _userId;
					modelFace.ColumnId = new int?(model_Membership.ColumnId);
					modelFace.ColumnPath = model_Membership.ColumnPath;
					modelFace.PicPath = PicPath;
					modelFace.CreateDate = new DateTime?(DateTime.Now);
					modelFace.LastEditDate = new DateTime?(DateTime.Now);
					modelFace.timestamp = new long?(timeStamp);
					modelFace.status = new int?(0);
					if (new YuYue.BLL.face_lib().Add(modelFace))
					{
						result.code = 200;
						result.msg = "上传成功";
						result.data = PicPath;
					}
				}
				else
				{
					modelFace.LastEditDate = new DateTime?(DateTime.Now);
					modelFace.timestamp = new long?(timeStamp);
					modelFace.status = new int?(0);
					modelFace.PicPath = PicPath;
					if (new YuYue.BLL.face_lib().Update(modelFace))
					{
						result.code = 200;
						result.msg = "上传成功";
						result.data = PicPath;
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

		// Token: 0x060001B3 RID: 435 RVA: 0x00020390 File Offset: 0x0001E590
		private DataResult scanSuccess(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "扫码确认";
			try
			{
				Guid _userId = Utils.GetFormGuid("userId");
				Guid _sid = Utils.GetFormGuid("sid");
				string type = Utils.GetFormString("type");
				long _s_timeStamp = long.Parse(Utils.GetFormString("s_time"));
				DateTime _s_time = DateTime.Parse(TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddMilliseconds((double)_s_timeStamp).ToString("yyyy-MM-dd HH:mm:ss.ffff"));
				YuYue.BLL.xy_scan bll_scan = new YuYue.BLL.xy_scan();
				YuYue.BLL.xy_scan xy_scan = bll_scan;
				string str = "[sid]='";
				Guid guid = _sid;
				if (xy_scan.GetRecordCount(str + guid.ToString() + "' AND isok !=1") > 0)
				{
					YuYue.Model.xy_scan xy_Scan = new YuYue.BLL.xy_scan().GetModel(_sid);
					xy_Scan.s_time = new DateTime?(_s_time);
					bll_scan.Update(xy_Scan);
				}
				else
				{
					YuYue.BLL.xy_scan xy_scan2 = bll_scan;
					string str2 = "[sid]='";
					guid = _sid;
					if (xy_scan2.GetRecordCount(str2 + guid.ToString() + "' ") == 0)
					{
						bll_scan.Add(new YuYue.Model.xy_scan
						{
							sid = _sid,
							user_id = _userId,
							stype = type,
							isok = new int?(0),
							s_time = new DateTime?(_s_time),
							memo = "扫码登录 "
						});
					}
					else
					{
						result.code = 403;
						result.msg = "二维码失效，请重新扫码！";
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

		// Token: 0x060001B4 RID: 436 RVA: 0x0002055C File Offset: 0x0001E75C
		private DataResult ScanCheck(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "扫码确认";
			try
			{
				Guid _userId = Utils.GetFormGuid("userId");
				Guid _sid = Utils.GetFormGuid("sid");
				string _memo = Utils.GetString("memo");
				YuYue.Model.xy_scan xy_Scan = new YuYue.BLL.xy_scan().GetModel(_sid);
				if (xy_Scan != null)
				{
					xy_Scan.c_time = new DateTime?(DateTime.Now);
					xy_Scan.memo = (_memo ?? "");
					xy_Scan.isok = new int?(1);
					new YuYue.BLL.xy_scan().Update(xy_Scan);
				}
				else
				{
					result.code = 500;
					result.msg = "登录失败，请重新扫码！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00020650 File Offset: 0x0001E850
		private DataResult UpLoadAvatar(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "上传头像";
			try
			{
				Guid _userId = Utils.GetFormGuid("userId");
				string _path = Utils.GetFormString("path").ToString();
				YuYue.Model.auth_userInfo auth_UserInfo = new YuYue.BLL.auth_userInfo().GetModel(_userId);
				if (auth_UserInfo != null && !string.IsNullOrEmpty(_path))
				{
					auth_UserInfo.Avatar = _path;
				}
				else
				{
					result.code = 400;
					result.msg = "上传失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00020710 File Offset: 0x0001E910
		private DataResult Login(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "用户登录";
			try
			{
				string _name = Utils.GetFormString("username").Trim();
				string _pwd = Utils.GetFormString("password");
				string _phone = Utils.GetFormString("phone").Trim();
				if ((_name == "" || _pwd == "") && _phone == "")
				{
					result.msg = "用户名和密码无效！";
					result.code = 400;
				}
				else
				{
					YuYue.BLL.auth_userInfo bllUser = new YuYue.BLL.auth_userInfo();
					YuYue.Model.auth_userInfo modelUser = new YuYue.Model.auth_userInfo();
					if (!string.IsNullOrEmpty(_name))
					{
						modelUser = bllUser.GetUser(_name);
					}
					if (!string.IsNullOrEmpty(_phone))
					{
						modelUser = bllUser.GetModel(_phone);
						result.name = "微信手机登录";
					}
					if (modelUser == null)
					{
						result.msg = "账号或密码错误！";
						result.code = 400;
						if (!string.IsNullOrEmpty(_phone))
						{
							result.msg = "手机号不存在，请使用账号密码登陆！";
						}
					}
					else
					{
						if (_phone == "" && _pwd != DESEncrypt.Decrypt(modelUser.Pwd, "Xue@Yun#888~"))
						{
							result.msg = "账号或密码错误！";
							result.code = 400;
							return result;
						}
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
							this.WriteSysLog("系统认证(移动端)-" + result.name, result.msg, result.code, modelUser);
							try
							{
								login.OnlineUserInfo _onlineUser = this.GetUserInfo(modelUser, modelConfig);
								if (_onlineUser == null)
								{
									result.code = 500;
								}
								else
								{
									result.code = 200;
									result.data = _onlineUser;
								}
							}
							catch (Exception ex)
							{
								result.msg = ex.Message;
								result.code = 500;
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex2.Message;
			}
			return result;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00020A1C File Offset: 0x0001EC1C
		private DataResult Logout(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "成功";
			result.name = "退出登录";
			Guid _UserId;
			if (Guid.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("auth_UserId")), out _UserId))
			{
				YuYue.Model.auth_userInfo _userInfo = new YuYue.BLL.auth_userInfo().GetModel(_UserId);
				try
				{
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
					this.WriteSysLog("系统认证(移动端)-" + result.name, result.msg, result.code, _userInfo);
				}
			}
			result.code = 400;
			return result;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00020B68 File Offset: 0x0001ED68
		public void WriteSysLog(string actionName, string remark, int stausCode, YuYue.Model.auth_userInfo userInfo)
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
				if (context.Request.UrlReferrer != null)
				{
					model.UrlReferrer = context.Request.UrlReferrer.AbsoluteUri;
				}
				model.CallMethod = context.Request.Url.AbsolutePath;
				model.CallMethodArgs = context.Request.Url.Query;
				model.RequestType = context.Request.HttpMethod;
				model.module_id = "";
				model.action_name = actionName;
				model.remark = remark;
				model.StausText = EnumDescription.GetDescription((CodeTable.ResultCode)stausCode);
				string _domain = context.Request.Url.Authority.ToLower();
				YuYue.Model.sys_config modelConfig = new YuYue.BLL.sys_config().GetModelByDomain(_domain);
				if (modelConfig != null)
				{
					model.ColumnId = modelConfig.ColumnId;
					model.ColumnPath = modelConfig.ColumnPath;
				}
				bll.Add(model);
			}
			catch
			{
				ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
				_log.Info(string.Format("写入日志方法发生错误:WriteSysLog({0},{1},{2});", actionName, remark, stausCode));
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00020D28 File Offset: 0x0001EF28
		public login.OnlineUserInfo GetUserInfo(YuYue.Model.auth_userInfo model, YuYue.Model.sys_config modelConfig)
		{
			YuYue.BLL.auth_userInfo auth_UserInfo = new YuYue.BLL.auth_userInfo();
			YuYue.BLL.xy_WebSorket bll_WebSorket = new YuYue.BLL.xy_WebSorket();
			login.OnlineUserInfo _onlineUser = new login.OnlineUserInfo();
			if (model != null)
			{
				_onlineUser.AreaName = modelConfig.Company;
				_onlineUser.ColumnId = modelConfig.ColumnId;
				_onlineUser.ColumnPath = modelConfig.ColumnPath;
				_onlineUser.CName = model.Cname;
				_onlineUser.UserName = model.UserName;
				_onlineUser.UserId = model.Id.ToString();
				_onlineUser.ICardNo = model.IdNo;
				if (!string.IsNullOrEmpty(model.MobilePhone))
				{
					_onlineUser.MobilePhone = model.MobilePhone;
				}
				_onlineUser.Photo = model.Avatar;
				DataTable dt_sorket = bll_WebSorket.GetList(1, "IsEnable=1 and Protocol='wss' ", "ColumnId").Tables[0];
				if (dt_sorket != null && dt_sorket.Rows.Count > 0)
				{
					_onlineUser.WebSorket = dt_sorket.Rows[0]["WebSorket"].ToString() + ":" + dt_sorket.Rows[0]["Port"].ToString();
				}
				string _AuthorityStr = "";
				List<string> _auths = new List<string>();
				YuYue.BLL.auth_dept bllDept = new YuYue.BLL.auth_dept();
				YuYue.Model.auth_dept modelDept = bllDept.GetModel(model.DeptId);
				if (modelDept != null && !string.IsNullOrWhiteSpace(modelDept.AuthorityM))
				{
					_auths.Add(modelDept.AuthorityM);
				}
				YuYue.BLL.auth_Role bllRole = new YuYue.BLL.auth_Role();
				DataSet ds = bllRole.GetList(" charindex(convert(varchar(50),Id),'" + model.RoleIds + "')>0  ");
				if (ds != null && ds.Tables[0].Rows.Count > 0)
				{
					List<YuYue.Model.auth_Role> roles = bllRole.DataTableToList(ds.Tables[0]);
					_auths.AddRange((from t in roles
					where t.AuthorityM != ""
					select t.AuthorityM).ToList<string>());
				}
				if (_auths.Count > 0)
				{
					string _tempAuthStr = string.Join("", _auths);
					_AuthorityStr = string.Format("|{0}|", string.Join("|", _tempAuthStr.Split(new string[]
					{
						"|"
					}, StringSplitOptions.RemoveEmptyEntries).Distinct<string>().ToList<string>()));
					_onlineUser.Authority = _AuthorityStr;
				}
				string in_auth = _AuthorityStr.Trim(new char[]
				{
					'|'
				}).Replace('|', ',');
				DataTable dt_list = new DataTable();
				if (!string.IsNullOrEmpty(in_auth))
				{
					dt_list = new YuYue.BLL.xy_zd_value().GetZdList("AuthorityM", "a.zd_code in (" + in_auth + ")").Tables[0];
				}
				_onlineUser.AppList = new List<login.ModelAppList>();
				if (dt_list != null && dt_list.Rows.Count > 0)
				{
					foreach (DataRow item in dt_list.Select("parent_code=0"))
					{
						login.ModelAppList modelAppList = new login.ModelAppList
						{
							name = item["zd_name"].ToString(),
							Code = item["zd_code"].ToString(),
							desc = ((item["Description"].ToString() != "") ? item["Description"].ToString() : null)
						};
						DataRow[] _dschilds = dt_list.Select("parent_code=" + modelAppList.Code);
						if (_dschilds != null && _dschilds.Length != 0)
						{
							foreach (DataRow dr in _dschilds)
							{
								login.ModelAppList childsAppList = new login.ModelAppList
								{
									name = dr["zd_name"].ToString(),
									Code = dr["zd_code"].ToString(),
									desc = ((dr["Description"].ToString() != "") ? dr["Description"].ToString() : null)
								};
								modelAppList.childs.Add(childsAppList);
							}
						}
						_onlineUser.AppList.Add(modelAppList);
					}
				}
				if (modelDept != null)
				{
					_onlineUser.DeptName = modelDept.DeptName;
					_onlineUser.DeptId = model.DeptId;
				}
				string _roleLevel = auth_UserInfo.GetRoleLevels(model.Id);
				if (_roleLevel == null)
				{
					_roleLevel = "";
				}
				_onlineUser.RoleLevel = _roleLevel.TrimEnd(new char[]
				{
					','
				});
				string _roleName = auth_UserInfo.GetRoleNames(model.Id);
				if (_roleName == null)
				{
					_roleName = "";
				}
				_onlineUser.RolesName = _roleName.TrimEnd(new char[]
				{
					','
				});
				string _roleDesc = auth_UserInfo.GetRoleDesc(model.Id);
				if (_roleDesc == null)
				{
					_roleDesc = "";
				}
				_onlineUser.RolesDesc = _roleDesc.TrimEnd(new char[]
				{
					','
				});
				if (_roleLevel.Contains(1.ToString()))
				{
					_onlineUser.IsSuperAdmin = true;
				}
				else
				{
					_onlineUser.IsSuperAdmin = false;
				}
			}
			else
			{
				_onlineUser = null;
			}
			return _onlineUser;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00021278 File Offset: 0x0001F478
		private DataResult EditPwd(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "密码修改成功";
			try
			{
				Guid _userId = Utils.GetFormGuid("userId");
				string _oldPwd = Utils.GetFormString("oldPassword");
				string _newPwd = DESEncrypt.Encrypt(Utils.GetFormString("newPassword").Trim(), "Xue@Yun#888~");
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo model = bll.GetModel(_userId);
				if (DESEncrypt.Encrypt(_oldPwd, "Xue@Yun#888~") != model.Pwd)
				{
					result.code = 400;
					result.msg = "旧密码不正确，请重新输入！";
				}
				else if (!bll.Update("Pwd='" + _newPwd + "'", _userId))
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

		// Token: 0x060001BB RID: 443 RVA: 0x0002137C File Offset: 0x0001F57C
		private DataResult Version(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _userId = Utils.GetQueryGuid("userId");
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo model = bll.GetModel(_userId);
				if (model != null)
				{
					YuYue.BLL.xy_app_version bll_version = new YuYue.BLL.xy_app_version();
					DataTable dtVersion = bll_version.GetList(5, "ColumnPath+'|' like '" + model.ColumnPath + "|%'", "version desc").Tables[0];
					result.data = dtVersion;
				}
				else
				{
					result.code = 400;
					result.msg = "用户不存在";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00021450 File Offset: 0x0001F650
		private DataResult getNewList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					string _where = " 1=1";
					if (columnId > 0)
					{
						_where = " ColumnId=" + columnId.ToString();
					}
					DataTable dtNew = new YuYue.BLL.xy_news().GetList(0, _where, "UpdateTime DESC,AddTime desc").Tables[0];
					result.data = dtNew;
				}
				else
				{
					result.code = 500;
					result.msg = "数据传输错误！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00021528 File Offset: 0x0001F728
		private DataResult getNewModel(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid Id;
				if (Guid.TryParse(context.Request.QueryString["Id"], out Id))
				{
					YuYue.Model.xy_news modelNew = new YuYue.BLL.xy_news().GetModel(Id);
					result.data = modelNew;
				}
				else
				{
					result.code = 500;
					result.msg = "数据传输错误！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000068 RID: 104
		public string AppId = "wx998abd0290fc1a48";

		// Token: 0x04000069 RID: 105
		public string secret = "e9cfd306ad8c192384464e4d0126dc86";

		// Token: 0x02000042 RID: 66
		public class OnlineUserInfo
		{
			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000222 RID: 546 RVA: 0x00025419 File Offset: 0x00023619
			// (set) Token: 0x06000223 RID: 547 RVA: 0x00025421 File Offset: 0x00023621
			public string AreaName { get; set; }

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000224 RID: 548 RVA: 0x0002542A File Offset: 0x0002362A
			// (set) Token: 0x06000225 RID: 549 RVA: 0x00025432 File Offset: 0x00023632
			public int ColumnId { get; set; }

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000226 RID: 550 RVA: 0x0002543B File Offset: 0x0002363B
			// (set) Token: 0x06000227 RID: 551 RVA: 0x00025443 File Offset: 0x00023643
			public string ColumnPath { get; set; }

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000228 RID: 552 RVA: 0x0002544C File Offset: 0x0002364C
			// (set) Token: 0x06000229 RID: 553 RVA: 0x00025454 File Offset: 0x00023654
			public string CName { get; set; }

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x0600022A RID: 554 RVA: 0x0002545D File Offset: 0x0002365D
			// (set) Token: 0x0600022B RID: 555 RVA: 0x00025465 File Offset: 0x00023665
			public string UserId { get; set; }

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x0600022C RID: 556 RVA: 0x0002546E File Offset: 0x0002366E
			// (set) Token: 0x0600022D RID: 557 RVA: 0x00025476 File Offset: 0x00023676
			public string UserName { get; set; }

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x0600022E RID: 558 RVA: 0x0002547F File Offset: 0x0002367F
			// (set) Token: 0x0600022F RID: 559 RVA: 0x00025487 File Offset: 0x00023687
			public string ICardNo { get; set; }

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000230 RID: 560 RVA: 0x00025490 File Offset: 0x00023690
			// (set) Token: 0x06000231 RID: 561 RVA: 0x00025498 File Offset: 0x00023698
			public string Photo { get; set; }

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000232 RID: 562 RVA: 0x000254A1 File Offset: 0x000236A1
			// (set) Token: 0x06000233 RID: 563 RVA: 0x000254A9 File Offset: 0x000236A9
			public Guid DeptId { get; set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000234 RID: 564 RVA: 0x000254B2 File Offset: 0x000236B2
			// (set) Token: 0x06000235 RID: 565 RVA: 0x000254BA File Offset: 0x000236BA
			public string DeptName { get; set; }

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000236 RID: 566 RVA: 0x000254C3 File Offset: 0x000236C3
			// (set) Token: 0x06000237 RID: 567 RVA: 0x000254CB File Offset: 0x000236CB
			public string RoleLevel { get; set; }

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000238 RID: 568 RVA: 0x000254D4 File Offset: 0x000236D4
			// (set) Token: 0x06000239 RID: 569 RVA: 0x000254DC File Offset: 0x000236DC
			public string RolesName { get; set; }

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x0600023A RID: 570 RVA: 0x000254E5 File Offset: 0x000236E5
			// (set) Token: 0x0600023B RID: 571 RVA: 0x000254ED File Offset: 0x000236ED
			public string RolesDesc { get; set; }

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x0600023C RID: 572 RVA: 0x000254F6 File Offset: 0x000236F6
			// (set) Token: 0x0600023D RID: 573 RVA: 0x000254FE File Offset: 0x000236FE
			public string Authority { get; set; }

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x0600023E RID: 574 RVA: 0x00025507 File Offset: 0x00023707
			// (set) Token: 0x0600023F RID: 575 RVA: 0x0002550F File Offset: 0x0002370F
			public bool IsSuperAdmin { get; set; }

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000240 RID: 576 RVA: 0x00025518 File Offset: 0x00023718
			// (set) Token: 0x06000241 RID: 577 RVA: 0x00025520 File Offset: 0x00023720
			public string MobilePhone { get; set; }

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000242 RID: 578 RVA: 0x00025529 File Offset: 0x00023729
			// (set) Token: 0x06000243 RID: 579 RVA: 0x00025531 File Offset: 0x00023731
			public string WebSorket { get; set; }

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000244 RID: 580 RVA: 0x0002553A File Offset: 0x0002373A
			// (set) Token: 0x06000245 RID: 581 RVA: 0x00025542 File Offset: 0x00023742
			public List<login.ModelAppList> AppList { get; set; }
		}

		// Token: 0x02000043 RID: 67
		public class ModelAppList
		{
			// Token: 0x17000069 RID: 105
			// (get) Token: 0x06000247 RID: 583 RVA: 0x0002554B File Offset: 0x0002374B
			// (set) Token: 0x06000248 RID: 584 RVA: 0x00025553 File Offset: 0x00023753
			public string name { get; set; }

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000249 RID: 585 RVA: 0x0002555C File Offset: 0x0002375C
			// (set) Token: 0x0600024A RID: 586 RVA: 0x00025564 File Offset: 0x00023764
			public string Code { get; set; }

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x0600024B RID: 587 RVA: 0x0002556D File Offset: 0x0002376D
			// (set) Token: 0x0600024C RID: 588 RVA: 0x00025575 File Offset: 0x00023775
			public string desc { get; set; }

			// Token: 0x040000B5 RID: 181
			public List<login.ModelAppList> childs = new List<login.ModelAppList>();
		}

		// Token: 0x02000044 RID: 68
		public class WxAccessToken
		{
			// Token: 0x1700006C RID: 108
			// (get) Token: 0x0600024E RID: 590 RVA: 0x00025591 File Offset: 0x00023791
			// (set) Token: 0x0600024F RID: 591 RVA: 0x00025599 File Offset: 0x00023799
			public string access_token { get; set; }

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000250 RID: 592 RVA: 0x000255A2 File Offset: 0x000237A2
			// (set) Token: 0x06000251 RID: 593 RVA: 0x000255AA File Offset: 0x000237AA
			public long expires_in { get; set; }

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000252 RID: 594 RVA: 0x000255B3 File Offset: 0x000237B3
			// (set) Token: 0x06000253 RID: 595 RVA: 0x000255BB File Offset: 0x000237BB
			public DateTime ExpireTime { get; set; }
		}
	}
}
