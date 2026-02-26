using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x0200002B RID: 43
	public class User : AuthBaseHandler
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0001A768 File Offset: 0x00018968
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "用户管理接口";
			string _ModuleName = "用户管理-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 2459367908U)
			{
				if (num <= 2068803863U)
				{
					if (num <= 573852100U)
					{
						if (num != 564498461U)
						{
							if (num == 573852100U)
							{
								if (_action == "avatar")
								{
									result = this.avatar();
									_ModuleName = "用户中心-";
									result.name = "上传头像";
								}
							}
						}
						else if (_action == "Remove")
						{
							result = this.Remove();
							result.name = "删除";
						}
					}
					else if (num != 781104008U)
					{
						if (num == 2068803863U)
						{
							if (_action == "importUser")
							{
								result = this.ImportUser();
								result.name = "导入用户";
							}
						}
					}
					else if (_action == "GetCurrUser")
					{
						result = this.GetCurrUser();
						_ModuleName = "用户中心-";
						result.name = "获取用户信息";
					}
				}
				else if (num <= 2249501166U)
				{
					if (num != 2218834643U)
					{
						if (num == 2249501166U)
						{
							if (_action == "Enable")
							{
								result = this.SwitchEnable();
								result.name = "启用禁用";
							}
						}
					}
					else if (_action == "ResetPwd")
					{
						result = this.ResetPwd();
						result.name = "重置密码";
					}
				}
				else if (num != 2274836339U)
				{
					if (num == 2459367908U)
					{
						if (_action == "GetUser")
						{
							result = this.GetUser();
							result.name = "获取用户信息";
						}
					}
				}
				else if (_action == "RemoveBatch")
				{
					result = this.RemoveBatch();
					result.name = "批量删除";
				}
			}
			else if (num <= 3017730744U)
			{
				if (num <= 2646845972U)
				{
					if (num != 2570575967U)
					{
						if (num == 2646845972U)
						{
							if (_action == "Add")
							{
								result = this.Add();
								result.name = "新增";
							}
						}
					}
					else if (_action == "GetList")
					{
						result = this.GetList();
						result.name = "获取列表";
					}
				}
				else if (num != 2683442080U)
				{
					if (num == 3017730744U)
					{
						if (_action == "EditPwd")
						{
							result = this.EditPwd();
							_ModuleName = "用户中心-";
							result.name = "修改密码";
						}
					}
				}
				else if (_action == "GetListDept")
				{
					result = this.GetListDept();
					result.name = "获取部门";
				}
			}
			else if (num <= 3267849393U)
			{
				if (num != 3118953615U)
				{
					if (num == 3267849393U)
					{
						if (_action == "Edit")
						{
							result = this.Edit();
							result.name = "编辑";
						}
					}
				}
				else if (_action == "CheckUserName")
				{
					result = this.CheckUserName();
					result.name = "检验用户名是否可用";
				}
			}
			else if (num != 3961487851U)
			{
				if (num == 4098021744U)
				{
					if (_action == "CheckEnable")
					{
						result = this.CheckEnable();
						result.name = "检验字段值是否可用";
					}
				}
			}
			else if (_action == "GetListRole")
			{
				result = this.GetListRole();
				result.name = "获取角色";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001ABBC File Offset: 0x00018DBC
		private DataResult GetUser()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("id"));
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				result.data = bll.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001AC40 File Offset: 0x00018E40
		private DataResult GetList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name").Trim();
				StringBuilder _strWhere = new StringBuilder(string.Format(" UserName!='{0}' and isnull(MinRoleType,99)>={1} ", "xyadmin", base.UserInfo.MinRoleType));
				_strWhere.Append(string.Format(" and a.ColumnId={0} ", base.ColumnId));
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (UserName like '",
						_name,
						"%' or Cname like N'",
						_name,
						"%') "
					}));
				}
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				DataSet ds = bll.GetListPage(_limit, _page, "LoginTime desc,AddTime desc", _strWhere.ToString(), " a.*,b.DeptName ", " auth_userinfo a left join auth_dept b on a.deptId=b.Id ");
				result.data = ds.Tables[0];
				result.count = (int)ds.Tables[1].Rows[0][0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001ADB8 File Offset: 0x00018FB8
		private DataResult SwitchEnable()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("id"));
				int _IsEnable = (Utils.GetFormString("IsEnable") == "true") ? 1 : 0;
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				if (!bll.Update(string.Format("IsEnable={0}", _IsEnable), _id))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001AE7C File Offset: 0x0001907C
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("id"));
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				if (!bll.Delete(_id))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001AF14 File Offset: 0x00019114
		private DataResult RemoveBatch()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				if (!bll.DeleteList(_ids))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001AFA4 File Offset: 0x000191A4
		private DataResult ResetPwd()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				string _newPwd = DESEncrypt.Encrypt(Utils.GetFormString("newPwd").Trim(), "Xue@Yun#888~");
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				if (!bll.UpdateList("Pwd='" + _newPwd + "'", _ids))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001B060 File Offset: 0x00019260
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.Model.auth_userInfo model = new YuYue.Model.auth_userInfo();
				model.UserName = Utils.GetFormString("UserName").Trim();
				model.Cname = Utils.GetFormString("Cname").Trim();
				model.Pwd = DESEncrypt.Encrypt("1a3456", "Xue@Yun#888~");
				model.Sex = Utils.GetFormInt("Sex", 1);
				if (Utils.GetFormStringValue("DeptId") != "")
				{
					model.DeptId = new Guid(Utils.GetFormString("DeptId"));
				}
				else
				{
					model.DeptId = Guid.Empty;
				}
				model.MobilePhone = Utils.GetFormString("MobilePhone").Trim();
				model.IdNo = Utils.GetFormString("IdNo").Trim();
				if (model.IdNo.Length == 15)
				{
					string birthday = "1990-" + model.IdNo.Substring(8, 2) + "-" + model.IdNo.Substring(10, 2);
					model.Birthday = new DateTime?(DateTime.Parse(birthday));
				}
				else if (model.IdNo.Length == 18)
				{
					string birthdayStr = model.IdNo.Substring(6, 8);
					model.Birthday = new DateTime?(DateTime.ParseExact(birthdayStr, "yyyyMMdd", null));
					int genderCode = Convert.ToInt32(model.IdNo.Substring(16, 1));
					model.Sex = ((genderCode % 2 == 0) ? 2 : 1);
				}
				model.ColumnId = base.ColumnId;
				model.ColumnPath = base.ColumnPath;
				string _roleIds = Utils.GetFormString("RoleIds");
				if (string.IsNullOrWhiteSpace(_roleIds))
				{
					model.RoleIds = "";
					model.MinRoleType = 99;
				}
				else
				{
					model.RoleIds = JsonHelper.SerializeObject(_roleIds.Split(new char[]
					{
						','
					}).ToList<string>());
					YuYue.BLL.auth_Role bllRole = new YuYue.BLL.auth_Role();
					model.MinRoleType = bllRole.GetMinRoleType(model.RoleIds);
				}
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				if (!bll.Add(model))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001B2D0 File Offset: 0x000194D0
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("id"));
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo model = new YuYue.Model.auth_userInfo();
				model = bll.GetModel(_id);
				model.UserName = Utils.GetFormString("UserName").Trim();
				model.Cname = Utils.GetFormString("Cname").Trim();
				model.Sex = Utils.GetFormInt("Sex", 1);
				if (Utils.GetFormStringValue("DeptId") != "")
				{
					model.DeptId = new Guid(Utils.GetFormString("DeptId"));
				}
				else
				{
					model.DeptId = Guid.Empty;
				}
				model.MobilePhone = Utils.GetFormString("MobilePhone").Trim();
				model.IdNo = Utils.GetFormString("IdNo").Trim();
				if (model.IdNo.Length == 15)
				{
					string birthday = "1990-" + model.IdNo.Substring(8, 2) + "-" + model.IdNo.Substring(10, 2);
					model.Birthday = new DateTime?(DateTime.Parse(birthday));
				}
				else if (model.IdNo.Length == 18)
				{
					string birthdayStr = model.IdNo.Substring(6, 8);
					model.Birthday = new DateTime?(DateTime.ParseExact(birthdayStr, "yyyyMMdd", null));
					int genderCode = Convert.ToInt32(model.IdNo.Substring(16, 1));
					model.Sex = ((genderCode % 2 == 0) ? 2 : 1);
				}
				string _roleIds = Utils.GetFormString("RoleIds");
				if (string.IsNullOrWhiteSpace(_roleIds))
				{
					model.RoleIds = "";
					model.MinRoleType = 99;
				}
				else
				{
					model.RoleIds = JsonHelper.SerializeObject(_roleIds.Split(new char[]
					{
						','
					}).ToList<string>());
					YuYue.BLL.auth_Role bllRole = new YuYue.BLL.auth_Role();
					model.MinRoleType = bllRole.GetMinRoleType(model.RoleIds);
				}
				if (!bll.Update(model))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0001B530 File Offset: 0x00019730
		private DataResult GetListDept()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				StringBuilder _strWhere = new StringBuilder(" 1=1 ");
				_strWhere.Append(string.Format(" and ColumnId={0} ", base.ColumnId));
				DataSet ds = bll.GetList(0, _strWhere.ToString(), "OrderId");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0001B5E4 File Offset: 0x000197E4
		private DataResult GetListRole()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				DataSet ds = bll.GetList(0, string.Format("RoleType >={0}", base.UserInfo.MinRoleType), "OrderId");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001B684 File Offset: 0x00019884
		private DataResult avatar()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "上传成功";
			try
			{
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo model = bll.GetModel(base.UserId);
				if (model != null)
				{
					string base64Data = Utils.GetFormString("base64Data");
					string[] base64DataArr = base64Data.Split(new char[]
					{
						','
					});
					byte[] uploadFileBytes = Convert.FromBase64String(base64DataArr[1]);
					Regex reg = new Regex("/(.+);");
					string fileExt = reg.Match(base64DataArr[0]).Groups[1].Value;
					string newFileName = base.UserInfo.UserName + Utils.GetRamCode() + "." + fileExt;
					string upLoadPath = string.Format(string.Format("{0}{1}/avatar/", ConfigHelper.GetConfigString("FileFolder"), base.UserInfo.ColumnId), Array.Empty<object>());
					string fullUpLoadPath = Utils.GetMapPath(upLoadPath);
					string newFilePath = upLoadPath + newFileName;
					if (!Directory.Exists(fullUpLoadPath))
					{
						Directory.CreateDirectory(fullUpLoadPath);
					}
					File.WriteAllBytes(fullUpLoadPath + newFileName, uploadFileBytes);
					string _oldAvatar = model.Avatar;
					model.Avatar = newFilePath;
					if (bll.Update(model))
					{
						Utils.CookieWrite("auth_UserInfo", DESEncrypt.Encrypt(JsonHelper.SerializeObject(model)), 600);
						Utils.DeleteFile(_oldAvatar);
					}
				}
				else
				{
					result.code = 400;
					result.msg = "用户信息不存在";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001B834 File Offset: 0x00019A34
		private DataResult ImportUser()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "导入成功";
			try
			{
				string _path = Utils.GetFormString("path");
				DataTable dt = DataToExcel.GetExcelData(HttpContext.Current.Server.MapPath(_path), 0, 0);
				if (dt != null && dt.Rows.Count > 0)
				{
					if (!dt.Columns.Contains("姓名"))
					{
						result.code = 500;
						result.msg = "导入数据格式错误：未包含【姓名】列";
					}
					else
					{
						StringBuilder _strSuccess = new StringBuilder();
						StringBuilder _strFail = new StringBuilder();
						YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
						foreach (object obj in dt.Rows)
						{
							DataRow item = (DataRow)obj;
							try
							{
								YuYue.Model.auth_userInfo model = new YuYue.Model.auth_userInfo();
								model.Cname = item["姓名"].ToString();
								model.UserName = PinYin.GetPinYin(model.Cname).ToLower();
								if (bll.GetModel(model.UserName) != null)
								{
									model.UserName += Utils.Number(3);
								}
								model.Pwd = DESEncrypt.Encrypt("1a3456", "Xue@Yun#888~");
								model.Sex = 0;
								model.MobilePhone = "";
								model.IdNo = "";
								model.RoleIds = "";
								model.ColumnId = base.ColumnId;
								model.ColumnPath = base.ColumnPath;
								if (dt.Columns.Contains("手机号"))
								{
									model.MobilePhone = item["手机号"].ToString();
								}
								if (dt.Columns.Contains("身份证号"))
								{
									model.IdNo = item["身份证号"].ToString();
									if (model.IdNo.Length == 15)
									{
										string birthday = "1990-" + model.IdNo.Substring(8, 2) + "-" + model.IdNo.Substring(10, 2);
										model.Birthday = new DateTime?(DateTime.Parse(birthday));
									}
									else if (model.IdNo.Length == 18)
									{
										string birthdayStr = model.IdNo.Substring(6, 8);
										model.Birthday = new DateTime?(DateTime.ParseExact(birthdayStr, "yyyyMMdd", null));
										int genderCode = Convert.ToInt32(model.IdNo.Substring(16, 1));
										model.Sex = ((genderCode % 2 == 0) ? 2 : 1);
									}
								}
								if (dt.Columns.Contains("部门"))
								{
									YuYue.BLL.auth_dept bllDept = new YuYue.BLL.auth_dept();
									YuYue.Model.auth_dept modelDept = bllDept.GetModel(item["部门"].ToString());
									if (modelDept != null)
									{
										model.DeptId = modelDept.Id;
									}
								}
								if (bll.Add(model))
								{
									_strSuccess.AppendLine(model.Cname + " 导入成功；");
								}
								else
								{
									_strFail.AppendLine(model.Cname + " 导入失败；");
								}
							}
							catch
							{
								_strFail.AppendLine(string.Format("{0} 导入失败；", item["姓名"]));
							}
						}
						result.data1 = _strSuccess.ToString();
						result.data2 = _strFail.ToString();
					}
				}
				else
				{
					result.code = 500;
					result.msg = "表格内没有数据";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001BC30 File Offset: 0x00019E30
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

		// Token: 0x0600018B RID: 395 RVA: 0x0001BCA8 File Offset: 0x00019EA8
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

		// Token: 0x0600018C RID: 396 RVA: 0x0001BDA8 File Offset: 0x00019FA8
		private DataResult CheckUserName()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.data = false;
			result.msg = "";
			try
			{
				string _strUserId = Utils.GetQueryString("id");
				string _UserName = Utils.GetQueryString("UserName").Trim();
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				YuYue.Model.auth_userInfo model = new YuYue.Model.auth_userInfo();
				if (!string.IsNullOrEmpty(_UserName))
				{
					DataTable dt = bll.GetList("  UserName='" + _UserName + "' ").Tables[0];
					Guid _UserId;
					if (Guid.TryParse(_strUserId, out _UserId))
					{
						model = bll.GetModel(_UserId);
						if (model != null)
						{
							if (model.UserName != _UserName)
							{
								if (dt.Rows.Count == 0)
								{
									result.data = true;
								}
							}
							else
							{
								result.data = true;
							}
						}
						else
						{
							result.code = 400;
							result.msg = "数据不正确";
						}
					}
					else if (dt.Rows.Count == 0)
					{
						result.data = true;
					}
				}
				else
				{
					result.code = 400;
					result.msg = "参数不正确";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001BF08 File Offset: 0x0001A108
		private DataResult CheckEnable()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.data = false;
			result.msg = "";
			try
			{
				string _fieldName = Utils.GetQueryString("fieldName").Trim();
				string _fieldValueNew = Utils.GetQueryString("fieldValueNew").Trim();
				string _fieldValueOld = Utils.GetQueryString("fieldValueOld").Trim();
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				if (!string.IsNullOrEmpty(_fieldName) && !string.IsNullOrEmpty(_fieldValueNew))
				{
					DataTable dt = bll.GetList(string.Concat(new string[]
					{
						" ",
						_fieldName,
						"= '",
						_fieldValueNew,
						"' and ",
						_fieldName,
						"<> '",
						_fieldValueOld,
						"' "
					})).Tables[0];
					if (dt.Rows.Count == 0)
					{
						result.data = true;
					}
				}
				else
				{
					result.code = 400;
					result.msg = "参数不正确";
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
