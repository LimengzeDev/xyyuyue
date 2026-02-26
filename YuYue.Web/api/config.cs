using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x0200001C RID: 28
	public class config : AuthBaseHandler
	{
		// Token: 0x060000EA RID: 234 RVA: 0x000107FC File Offset: 0x0000E9FC
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "系统配置接口";
			string _ModuleName = "系统配置-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 2402517643U)
			{
				if (num <= 1496092135U)
				{
					if (num != 564498461U)
					{
						if (num == 1496092135U)
						{
							if (_action == "Check")
							{
								result = this.CheckEnable();
								result.name = "检验字段值是否可用";
							}
						}
					}
					else if (_action == "Remove")
					{
						result = this.Remove();
						result.name = "删除";
					}
				}
				else if (num != 1982999440U)
				{
					if (num != 2392628021U)
					{
						if (num == 2402517643U)
						{
							if (_action == "CheckDomain")
							{
								result = this.CheckDomain();
								result.name = "检验域名是否可用";
							}
						}
					}
					else if (_action == "GetConfig")
					{
						result = this.GetConfig();
						result.name = "获取系统配置信息";
					}
				}
				else if (_action == "GetItem")
				{
					result = this.GetItem();
					result.name = "获取配置信息";
				}
			}
			else if (num <= 2617689859U)
			{
				if (num != 2570575967U)
				{
					if (num == 2617689859U)
					{
						if (_action == "UploadLogo")
						{
							result = this.UploadLogo(context);
							result.name = "上传logo";
						}
					}
				}
				else if (_action == "GetList")
				{
					result = this.GetList();
					result.name = "获取配置列表";
				}
			}
			else if (num != 2646845972U)
			{
				if (num != 3267849393U)
				{
					if (num == 3656636817U)
					{
						if (_action == "Switch")
						{
							result = this.SwitchEnable();
							result.name = "启用禁用";
						}
					}
				}
				else if (_action == "Edit")
				{
					result = this.Edit();
					result.name = "编辑";
				}
			}
			else if (_action == "Add")
			{
				result = this.Add();
				result.name = "新增";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00010AAC File Offset: 0x0000ECAC
		private DataResult GetConfig()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _avatar = "/admin/images/avatar.jpg";
				if (Utils.FileExists(base.UserInfo.Avatar))
				{
					_avatar = base.UserInfo.Avatar;
				}
				string _logo = "";
				if (Utils.FileExists(base.ConfigInfo.logo))
				{
					_logo = base.ConfigInfo.logo;
				}
				var _config = new
				{
					info = new
					{
						title = base.ConfigInfo.SystemName,
						company = base.ConfigInfo.Company,
						logo = _logo,
						avatar = _avatar
					},
					menu = new
					{
						data = "/api/menu/GetMenuTree",
						method = "GET",
						accordion = true,
						collapse = false,
						control = false,
						select = "10",
						async = true
					},
					tab = new
					{
						enable = true,
						keepState = true,
						session = true,
						preload = false,
						max = "30",
						index = new
						{
							id = "10",
							href = base.ConfigInfo.HomePage,
							title = "首页"
						}
					},
					theme = new
					{
						defaultColor = "2",
						defaultMenu = "dark-theme",
						defaultHeader = "light-theme",
						allowCustom = true,
						banner = false
					},
					colors = new <>f__AnonymousType7<string, string, string>[]
					{
						new
						{
							id = "1",
							color = "#2d8cf0",
							second = "#ecf5ff"
						},
						new
						{
							id = "2",
							color = "#36b368",
							second = "#f0f9eb"
						},
						new
						{
							id = "3",
							color = "#f6ad55",
							second = "#fdf6ec"
						},
						new
						{
							id = "4",
							color = "#f56c6c",
							second = "#fef0f0"
						},
						new
						{
							id = "5",
							color = "#3963bc",
							second = "#ecf5ff"
						}
					},
					other = new
					{
						keepLoad = "1200",
						autoHead = false,
						footer = false
					},
					header = new
					{
						message = ""
					}
				};
				result.data = _config;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00010C74 File Offset: 0x0000EE74
		private DataResult GetItem()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				int _id = Utils.GetQueryInt("id");
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
				YuYue.Model.sys_config model = bll.GetModel(_id);
				result.data = model;
				result.data1 = ((model != null) ? model.AreaPath.Replace("|", "/") : null);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00010D18 File Offset: 0x0000EF18
		private DataResult GetList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _name = Utils.GetQueryString("name").Trim();
				StringBuilder _strWhere = new StringBuilder(" 1=1 ");
				if (base.UserInfo.ColumnId > 0)
				{
					_strWhere.Append(string.Format(" and ColumnId={0} ", base.ColumnId));
				}
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and Company like '%" + _name + "%' ");
				}
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
				DataSet ds = bll.GetList(0, _strWhere.ToString(), "ColumnId");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00010E0C File Offset: 0x0000F00C
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
				YuYue.Model.sys_config model = new YuYue.Model.sys_config();
				int _columnId = bll.GetColumnId();
				model.ColumnId = _columnId;
				model.ColumnPath = _columnId.ToString();
				int provinceId = Utils.GetFormInt("provinceId");
				int cityId = Utils.GetFormInt("cityId");
				int districtId = Utils.GetFormInt("districtId");
				model.AreaId = ((districtId == 0) ? ((cityId == 0) ? provinceId : cityId) : districtId);
				model.AreaPath = Utils.GetFormString("AreaPath").Replace("/", "|");
				model.DomainName = Utils.GetFormString("DomainName").Trim();
				model.SystemName = Utils.GetFormString("SystemName").Trim();
				model.HomePage = Utils.GetFormString("HomePage").Trim();
				if (Utils.GetFormInt("LogoDel") == 0)
				{
					string _logoPath = Utils.GetFormString("LogoPath").Trim();
					string _logoName = Utils.GetFormString("LogoName").Trim();
					string _filePath = string.Format(string.Format("{0}{1}/logo/", ConfigHelper.GetConfigString("FileFolder"), model.ColumnId), Array.Empty<object>());
					Utils.CreateDirectory(_filePath);
					string _logo = _filePath + _logoName;
					if (Utils.MoveFile(_logoPath, _logo))
					{
						model.logo = _logo;
					}
				}
				model.Company = Utils.GetFormString("Company").Trim();
				model.Address = Utils.GetFormString("Address").Trim();
				model.ContactPerson = Utils.GetFormString("ContactPerson").Trim();
				model.ContactMobile = Utils.GetFormString("ContactMobile").Trim();
				model.ContactPhone = Utils.GetFormString("ContactPhone").Trim();
				model.ContactEmail = Utils.GetFormString("ContactEmail").Trim();
				model.IsEnabled = 1;
				model.AddTime = DateTime.Now;
				model.AddUserId = base.UserId;
				model.LastUpdateTime = DateTime.Now;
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

		// Token: 0x060000EF RID: 239 RVA: 0x00011084 File Offset: 0x0000F284
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("ColumnId");
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
				YuYue.Model.sys_config model = new YuYue.Model.sys_config();
				model = bll.GetModel(_id);
				int provinceId = Utils.GetFormInt("provinceId");
				int cityId = Utils.GetFormInt("cityId");
				int districtId = Utils.GetFormInt("districtId");
				model.AreaId = ((districtId == 0) ? ((cityId == 0) ? provinceId : cityId) : districtId);
				model.AreaPath = Utils.GetFormString("AreaPath").Replace("/", "|");
				model.DomainName = Utils.GetFormString("DomainName").Trim();
				model.SystemName = Utils.GetFormString("SystemName").Trim();
				model.Company = Utils.GetFormString("Company").Trim();
				model.Address = Utils.GetFormString("Address").Trim();
				model.HomePage = Utils.GetFormString("HomePage").Trim();
				int _logoDel = Utils.GetFormInt("LogoDel");
				if (_logoDel == 1)
				{
					if (!string.IsNullOrEmpty(model.logo))
					{
						Utils.DeleteFile(model.logo);
					}
					model.logo = "";
				}
				else
				{
					string _logoPath = Utils.GetFormString("LogoPath").Trim();
					string _logoName = Utils.GetFormString("LogoName").Trim();
					string _filePath = string.Format(string.Format("{0}{1}/logo/", ConfigHelper.GetConfigString("FileFolder"), model.ColumnId), Array.Empty<object>());
					Utils.CreateDirectory(_filePath);
					string _logo = _filePath + _logoName;
					if (Utils.MoveFile(_logoPath, _logo))
					{
						if (!string.IsNullOrEmpty(model.logo))
						{
							Utils.DeleteFile(model.logo);
						}
						model.logo = _logo;
					}
				}
				model.ContactPerson = Utils.GetFormString("ContactPerson").Trim();
				model.ContactMobile = Utils.GetFormString("ContactMobile").Trim();
				model.ContactPhone = Utils.GetFormString("ContactPhone").Trim();
				model.ContactEmail = Utils.GetFormString("ContactEmail").Trim();
				model.LastUpdateTime = DateTime.Now;
				model.LastUpdateUserId = base.UserId;
				if (bll.Update(model))
				{
					if (base.ConfigInfo.ColumnId == model.ColumnId)
					{
						result.msg = "操作成功，编辑当前配置需要重新登录";
						result.count = 401;
					}
				}
				else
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

		// Token: 0x060000F0 RID: 240 RVA: 0x00011350 File Offset: 0x0000F550
		private DataResult SwitchEnable()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				int _IsEnable = (Utils.GetFormString("IsEnabled") == "true") ? 1 : 0;
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
				if (!bll.Update(string.Format("IsEnabled={0}", _IsEnable), _id))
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

		// Token: 0x060000F1 RID: 241 RVA: 0x00011410 File Offset: 0x0000F610
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
				string _logo = bll.GetModel(_id).logo;
				if (bll.Delete(_id))
				{
					if (!string.IsNullOrEmpty(_logo))
					{
						Utils.DeleteFile(_logo);
					}
				}
				else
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

		// Token: 0x060000F2 RID: 242 RVA: 0x000114C0 File Offset: 0x0000F6C0
		private DataResult UploadLogo(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _delfile = Utils.GetString("DelFilePath");
				HttpPostedFile _upfile = context.Request.Files["file"];
				if (_upfile == null)
				{
					result.code = 400;
					result.msg = "请选择要上传文件";
				}
				else
				{
					string _filePath = "/temp/logo/";
					UpLoad upFiles = new UpLoad();
					object res = upFiles.UpLoadFile(_upfile, _filePath);
					result.data = res;
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00011580 File Offset: 0x0000F780
		private DataResult CheckDomain()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.data = false;
			result.msg = "";
			try
			{
				int _id = Utils.GetQueryInt("id");
				string _fieldValueNew = Utils.GetQueryString("fieldValueNew").Trim();
				List<string> _domainList = _fieldValueNew.Split(new string[]
				{
					"\n"
				}, StringSplitOptions.RemoveEmptyEntries).Distinct<string>().ToList<string>();
				if (_domainList.Count > 0)
				{
					YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
					using (List<string>.Enumerator enumerator = _domainList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string _domain = enumerator.Current;
							DataTable dt = bll.GetList(string.Format(" ColumnId!={0} and charindex('{1}',DomainName)>0 ", _id, _domain.Trim())).Tables[0];
							if (dt.Rows.Count != 0)
							{
								result.data = false;
								result.msg = "域名：" + _domain + " 已被占用，请更换！";
								break;
							}
							result.data = true;
						}
						goto IL_124;
					}
				}
				result.code = 400;
				result.msg = "参数不正确";
				IL_124:;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000116F8 File Offset: 0x0000F8F8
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
				YuYue.BLL.sys_config bll = new YuYue.BLL.sys_config();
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
