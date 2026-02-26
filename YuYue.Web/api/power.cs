using System;
using System.Data;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x02000026 RID: 38
	public class power : AuthBaseHandler
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00017AE0 File Offset: 0x00015CE0
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "功能模块接口";
			string _ModuleName = "功能模块-";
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
						if (num != 1160441U)
						{
							if (num != 564498461U)
							{
								if (num == 754218777U)
								{
									if (_action == "GetAuthTree")
									{
										result = this.GetAuthTree();
										result.name = "授权-获取权限树";
									}
								}
							}
							else if (_action == "Remove")
							{
								result = this.Remove();
								result.name = "删除";
							}
						}
						else if (_action == "MoveUp")
						{
							result = this.MoveUp();
							result.name = "上移";
						}
					}
					else if (num != 784210496U)
					{
						if (num != 879683613U)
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
						else if (_action == "GetEnumText")
						{
							result = this.GetEnumText();
							result.name = "获取模块类型文本";
						}
					}
					else if (_action == "MoveDown")
					{
						result = this.MoveDown();
						result.name = "下移";
					}
				}
				else if (num <= 2646845972U)
				{
					if (num != 2249501166U)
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
					else if (_action == "Enable")
					{
						result = this.SwitchEnable();
						result.name = "显示隐藏";
					}
				}
				else if (num <= 3384500810U)
				{
					if (num != 3267849393U)
					{
						if (num == 3384500810U)
						{
							if (_action == "GetEnumList")
							{
								result = this.GetEnumList();
								result.name = "获取模块类型列表";
							}
						}
					}
					else if (_action == "Edit")
					{
						result = this.Edit();
						result.name = "编辑";
					}
				}
				else if (num != 4009993583U)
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
				else if (_action == "GetListChild")
				{
					result = this.GetListChild();
					result.name = "获取子级列表";
				}
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00017E70 File Offset: 0x00016070
		private DataResult GetItem()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				string _id = Utils.GetQueryStringValue("id");
				string _pid = Utils.GetQueryStringValue("pid", "0");
				string _pname = "顶级节点";
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				if (_pid != "0")
				{
					_pname = bll.GetModel(_pid).ModuleName;
				}
				result.data = bll.GetModel(_id);
				result.data1 = _pname;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00017F2C File Offset: 0x0001612C
		private DataResult GetList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _name = Utils.GetQueryString("name").Trim();
				string _ParentId = Utils.GetQueryStringValue("ParentId", "0");
				int _IsSearch = Utils.GetQueryInt("IsSearch", 0);
				StringBuilder _strWhere = new StringBuilder();
				if (_IsSearch == 0)
				{
					_strWhere.Append(" and ParentModuleId='" + _ParentId + "' ");
				}
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and (ModuleName like N'%" + _name + "%') ");
				}
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				DataSet ds = bll.GetList(_ParentId, _strWhere.ToString());
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00018028 File Offset: 0x00016228
		private DataResult GetListChild()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _ParentId = Utils.GetQueryStringValue("ParentId", "0");
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				DataSet ds = bll.GetListChild(_ParentId, "");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000180C0 File Offset: 0x000162C0
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				YuYue.Model.auth_module model = new YuYue.Model.auth_module();
				string _ParentModuleId = Utils.GetFormStringValue("ParentModuleId", "0");
				string _tempId = bll.GetModuleId(_ParentModuleId).ToString("D2");
				string _strModuleId = _tempId.Substring(_tempId.Length - 2);
				if (int.Parse(_strModuleId) > 99)
				{
					result.code = 400;
					result.msg = "节点数量已满";
				}
				else
				{
					if (_ParentModuleId != "0")
					{
						_strModuleId = _ParentModuleId + _strModuleId;
					}
					model.ModuleId = _strModuleId;
					model.ModuleName = Utils.GetFormString("ModuleName");
					model.ParentModuleId = Utils.GetFormString("ParentModuleId");
					model.ModuleIcon = Utils.GetFormString("ModuleIcon");
					model.ModuleType = Utils.GetFormInt("ModuleType");
					model.ModuleUrl = "";
					if (model.ModuleType == 2)
					{
						model.ModuleUrl = Utils.GetFormString("ModuleUrl");
					}
					model.IsShow = ((Utils.GetFormString("IsShow") == "on") ? 1 : 0);
					if (!bll.Add(model))
					{
						result.code = 400;
						result.msg = "操作失败";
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

		// Token: 0x06000152 RID: 338 RVA: 0x0001825C File Offset: 0x0001645C
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormStringValue("ModuleId");
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				YuYue.Model.auth_module model = new YuYue.Model.auth_module();
				model = bll.GetModel(_id);
				model.ModuleName = Utils.GetFormString("ModuleName");
				model.ModuleIcon = Utils.GetFormString("ModuleIcon");
				model.ModuleType = Utils.GetFormInt("ModuleType");
				model.ModuleUrl = "";
				if (model.ModuleType == 2)
				{
					model.ModuleUrl = Utils.GetFormString("ModuleUrl");
				}
				model.IsShow = ((Utils.GetFormString("IsShow") == "on") ? 1 : 0);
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

		// Token: 0x06000153 RID: 339 RVA: 0x00018370 File Offset: 0x00016570
		private DataResult MoveUp()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				bll.MoveUp(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000183EC File Offset: 0x000165EC
		private DataResult MoveDown()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				bll.MoveDown(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00018468 File Offset: 0x00016668
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				int _count = bll.GetRecordCount("ParentModuleId=" + _id);
				if (_count > 0)
				{
					result.code = 400;
					result.msg = "存在子节点，请先清空子节点！！";
				}
				else if (!bll.DeleteProcedure(_id))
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

		// Token: 0x06000156 RID: 342 RVA: 0x00018528 File Offset: 0x00016728
		private DataResult SwitchEnable()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				int _IsShow = (Utils.GetFormString("IsShow") == "true") ? 1 : 0;
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				if (!bll.Update(string.Format("IsShow={0}", _IsShow), _id))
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

		// Token: 0x06000157 RID: 343 RVA: 0x000185E8 File Offset: 0x000167E8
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

		// Token: 0x06000158 RID: 344 RVA: 0x00018664 File Offset: 0x00016864
		private DataResult GetEnumList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				EnumDescription[] enums = EnumDescription.GetFieldTexts(typeof(CodeTable.ModuleType));
				result.data = enums;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000186DC File Offset: 0x000168DC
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
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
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

		// Token: 0x0600015A RID: 346 RVA: 0x0001881C File Offset: 0x00016A1C
		private DataResult GetAuthTree()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				object obj = bll.GetAuthTree("0", base.UserAuth);
				result.data = obj;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001889C File Offset: 0x00016A9C
		private DataResult GetMenuTree(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_module bll = new YuYue.BLL.auth_module();
				object obj = bll.GetMenuTree("0", base.UserAuth);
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
