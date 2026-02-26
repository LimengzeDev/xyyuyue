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
	// Token: 0x02000027 RID: 39
	public class role : AuthBaseHandler
	{
		// Token: 0x0600015D RID: 349 RVA: 0x0001891C File Offset: 0x00016B1C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "角色管理接口";
			string _ModuleName = "角色管理-";
			if (base.UserInfo.MinRoleType > 1)
			{
				result.code = 403;
				result.msg = "没有超级管理员权限！";
			}
			else
			{
				string _action = context.Request.QueryString["action"];
				uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
				if (num <= 1982999440U)
				{
					if (num <= 754218777U)
					{
						if (num != 416799036U)
						{
							if (num != 564498461U)
							{
								if (num == 754218777U)
								{
									if (_action == "GetAuthTree")
									{
										result = this.GetAuthTree();
										result.name = "授权-获取PC端权限树";
									}
								}
							}
							else if (_action == "Remove")
							{
								result = this.Remove();
								result.name = "删除";
							}
						}
						else if (_action == "GetAuthTreeM")
						{
							result = this.GetAuthTreeM();
							result.name = "授权-获取移动端权限树";
						}
					}
					else if (num != 879683613U)
					{
						if (num != 1033622653U)
						{
							if (num == 1982999440U)
							{
								if (_action == "GetItem")
								{
									result = this.GetItem();
									result.name = "获取详细信息";
								}
							}
						}
						else if (_action == "GetRoleAuth")
						{
							result = this.GetRoleAuth();
							result.name = "获取角色权限";
						}
					}
					else if (_action == "GetEnumText")
					{
						result = this.GetEnumText();
						result.name = "获取角色类型文本";
					}
				}
				else if (num <= 2646845972U)
				{
					if (num != 2015759478U)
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
					else if (_action == "SaveRoleAuth")
					{
						result = this.SaveRoleAuth();
						result.name = "保存角色权限";
					}
				}
				else if (num != 3267849393U)
				{
					if (num != 3384500810U)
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
					else if (_action == "GetEnumList")
					{
						result = this.GetEnumList();
						result.name = "获取角色类型列表";
					}
				}
				else if (_action == "Edit")
				{
					result = this.Edit();
					result.name = "编辑";
				}
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00018C68 File Offset: 0x00016E68
		private DataResult GetItem()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = Utils.GetQueryGuid("id");
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				result.data = bll.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00018CE8 File Offset: 0x00016EE8
		private DataResult GetList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _name = Utils.GetQueryString("name").Trim();
				StringBuilder _strWhere = new StringBuilder(string.Format(" RoleType>={0} ", base.UserInfo.MinRoleType));
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (RoleKey like '",
						_name,
						"%' or RoleName like N'",
						_name,
						"%') "
					}));
				}
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				DataSet ds = bll.GetList(0, _strWhere.ToString(), "OrderId,Id");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00018DE4 File Offset: 0x00016FE4
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				if (!bll.Add(new YuYue.Model.auth_Role
				{
					RoleKey = Utils.GetFormString("RoleKey"),
					RoleName = Utils.GetFormString("RoleName"),
					RoleType = Utils.GetFormInt("RoleType"),
					Authority = "",
					OrderId = Utils.GetFormInt("OrderId")
				}))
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

		// Token: 0x06000161 RID: 353 RVA: 0x00018EBC File Offset: 0x000170BC
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetFormGuid("id");
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				YuYue.Model.auth_Role model = new YuYue.Model.auth_Role();
				model = bll.GetModel(_id);
				model.RoleKey = Utils.GetFormString("RoleKey");
				model.RoleName = Utils.GetFormString("RoleName");
				model.RoleType = Utils.GetFormInt("RoleType");
				model.Authority = "";
				model.OrderId = Utils.GetFormInt("OrderId");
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

		// Token: 0x06000162 RID: 354 RVA: 0x00018FA8 File Offset: 0x000171A8
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetFormGuid("id");
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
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

		// Token: 0x06000163 RID: 355 RVA: 0x00019038 File Offset: 0x00017238
		private DataResult GetEnumText()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _RoleType = Utils.GetQueryInt("value");
				result.data = EnumDescription.GetDescription((CodeTable.RoleLevel)_RoleType);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000190B4 File Offset: 0x000172B4
		private DataResult GetEnumList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				EnumDescription[] enums = EnumDescription.GetFieldTexts(typeof(CodeTable.RoleLevel));
				result.data = from t in enums
				where t.EnumValue >= base.UserInfo.MinRoleType
				select t;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0001913C File Offset: 0x0001733C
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
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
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

		// Token: 0x06000166 RID: 358 RVA: 0x0001927C File Offset: 0x0001747C
		private DataResult GetAuthTree()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				object obj = bll.GetAuthTree("0", base.IsAdmin ? null : base.UserAuth);
				result.data = obj;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00019308 File Offset: 0x00017508
		private DataResult GetAuthTreeM()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				object obj = bll.GetAuthTreeM("0", base.IsAdmin ? null : base.UserAuthM);
				result.data = obj;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00019394 File Offset: 0x00017594
		private DataResult GetRoleAuth()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetQueryGuid("id");
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				YuYue.Model.auth_Role model = new YuYue.Model.auth_Role();
				model = bll.GetModel(_id);
				string _Authority = JsonHelper.SerializeObject(model.Authority.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries));
				string _AuthorityM = JsonHelper.SerializeObject(model.AuthorityM.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries));
				result.data = _Authority.Replace("\"", "").Replace("[", "").Replace("]", "");
				result.data1 = _AuthorityM.Replace("\"", "").Replace("[", "").Replace("]", "");
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000194C4 File Offset: 0x000176C4
		private DataResult SaveRoleAuth()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetFormGuid("id");
				string AuthChecked = Utils.GetFormString("AuthChecked");
				string AuthMChecked = Utils.GetFormString("AuthMChecked");
				List<auth_module_dtree> _modelList = JsonHelper.DeserializeObject<List<auth_module_dtree>>(AuthChecked);
				List<string> _authList = this.GetAuthList(_modelList, new List<string>());
				string _Authority = string.Join("|", _authList);
				if (!string.IsNullOrEmpty(_Authority))
				{
					_Authority = "|" + _Authority + "|";
				}
				List<auth_module_dtree> _modelListM = JsonHelper.DeserializeObject<List<auth_module_dtree>>(AuthMChecked);
				List<string> _authListM = this.GetAuthList(_modelListM, new List<string>());
				string _AuthorityM = string.Join("|", _authListM);
				if (!string.IsNullOrEmpty(_AuthorityM))
				{
					_AuthorityM = "|" + _AuthorityM + "|";
				}
				YuYue.BLL.auth_Role bll = new YuYue.BLL.auth_Role();
				YuYue.Model.auth_Role model = new YuYue.Model.auth_Role();
				model = bll.GetModel(_id);
				model.Authority = _Authority;
				model.AuthorityM = _AuthorityM;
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

		// Token: 0x0600016A RID: 362 RVA: 0x00019614 File Offset: 0x00017814
		private List<string> GetAuthList(List<auth_module_dtree> obj, List<string> _result)
		{
			_result = (from t in obj
			select t.nodeId).ToList<string>();
			List<string> _childs = new List<string>();
			foreach (auth_module_dtree model in obj)
			{
				if (model.children.Count > 0)
				{
					_childs = this.GetAuthList(model.children, _result);
					_result = _result.Union(_childs).ToList<string>();
				}
			}
			return _result;
		}
	}
}
