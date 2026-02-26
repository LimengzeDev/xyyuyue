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
	// Token: 0x0200001E RID: 30
	public class dept : AuthBaseHandler
	{
		// Token: 0x06000114 RID: 276 RVA: 0x0001499C File Offset: 0x00012B9C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "部门管理接口";
			string _ModuleName = "部门管理-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 1982999440U)
			{
				if (num <= 564498461U)
				{
					if (num != 416799036U)
					{
						if (num == 564498461U)
						{
							if (_action == "Remove")
							{
								result = this.Remove();
								result.name = "删除";
							}
						}
					}
					else if (_action == "GetAuthTreeM")
					{
						result = this.GetAuthTreeM();
						result.name = "授权-获取移动端权限树";
					}
				}
				else if (num != 590090159U)
				{
					if (num != 754218777U)
					{
						if (num == 1982999440U)
						{
							if (_action == "GetItem")
							{
								result = this.GetItem();
								result.name = "获取部门信息";
							}
						}
					}
					else if (_action == "GetAuthTree")
					{
						result = this.GetAuthTree();
						result.name = "授权-获取PC端权限树";
					}
				}
				else if (_action == "GetListParent")
				{
					result = this.GetListParent();
					result.name = "获取父级部门列表";
				}
			}
			else if (num <= 2646845972U)
			{
				if (num != 2174232001U)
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
						result.name = "获取部门列表";
					}
				}
				else if (_action == "SaveDeptAuth")
				{
					result = this.SaveDeptAuth();
					result.name = "授权-保存部门权限";
				}
			}
			else if (num != 3267849393U)
			{
				if (num != 3853483382U)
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
				else if (_action == "GetDeptAuth")
				{
					result = this.GetDeptAuth();
					result.name = "授权-获取部门权限";
				}
			}
			else if (_action == "Edit")
			{
				result = this.Edit();
				result.name = "编辑";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00014C88 File Offset: 0x00012E88
		private DataResult GetItem()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = Utils.GetQueryGuid("id");
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				result.data = bll.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00014D08 File Offset: 0x00012F08
		private DataResult GetList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				StringBuilder _strWhere = new StringBuilder(" 1=1 ");
				_strWhere.Append(string.Format(" and ColumnId={0} ", base.ColumnId));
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

		// Token: 0x06000117 RID: 279 RVA: 0x00014DBC File Offset: 0x00012FBC
		private DataResult GetListParent()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _typeId = Utils.GetQueryInt("typeId");
				string _parent_code = Utils.GetQueryString("parent_code");
				StringBuilder _strWhere = new StringBuilder(string.Format(" type_id={0} ", _typeId));
				if (!string.IsNullOrEmpty(_parent_code))
				{
					_strWhere.Append(" and parent_code='" + _parent_code + "' ");
				}
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				DataSet ds = bll.GetList(0, _strWhere.ToString(), "sort_id,id");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00014E98 File Offset: 0x00013098
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				if (!bll.Add(new YuYue.Model.auth_dept
				{
					DeptName = Utils.GetFormString("DeptName"),
					ParentId = 0,
					DeptDepth = 1,
					OrderId = Utils.GetFormInt("OrderId"),
					ColumnId = base.ColumnId,
					ColumnPath = base.ColumnPath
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

		// Token: 0x06000119 RID: 281 RVA: 0x00014F6C File Offset: 0x0001316C
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetFormGuid("id");
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				YuYue.Model.auth_dept model = new YuYue.Model.auth_dept();
				model = bll.GetModel(_id);
				model.DeptName = Utils.GetFormString("DeptName");
				model.ParentId = 0;
				model.DeptDepth = 1;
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

		// Token: 0x0600011A RID: 282 RVA: 0x0001503C File Offset: 0x0001323C
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetFormGuid("id");
				YuYue.BLL.auth_userInfo blldata = new YuYue.BLL.auth_userInfo();
				int _count = blldata.GetRecordCount(string.Format("DeptId='{0}'", _id));
				if (_count > 0)
				{
					result.code = 400;
					result.msg = "请先移除部门下的用户！";
				}
				else
				{
					YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
					if (!bll.Delete(_id))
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

		// Token: 0x0600011B RID: 283 RVA: 0x0001510C File Offset: 0x0001330C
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
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				if (!string.IsNullOrEmpty(_fieldName) && !string.IsNullOrEmpty(_fieldValueNew))
				{
					DataTable dt = bll.GetList(string.Format(" ColumnId={0} and {1}= '{2}' and {3}<> '{4}' ", new object[]
					{
						base.ColumnId,
						_fieldName,
						_fieldValueNew,
						_fieldName,
						_fieldValueOld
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

		// Token: 0x0600011C RID: 284 RVA: 0x00015238 File Offset: 0x00013438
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

		// Token: 0x0600011D RID: 285 RVA: 0x000152C4 File Offset: 0x000134C4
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

		// Token: 0x0600011E RID: 286 RVA: 0x00015350 File Offset: 0x00013550
		private DataResult GetDeptAuth()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = Utils.GetQueryGuid("id");
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				YuYue.Model.auth_dept model = new YuYue.Model.auth_dept();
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

		// Token: 0x0600011F RID: 287 RVA: 0x00015480 File Offset: 0x00013680
		private DataResult SaveDeptAuth()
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
				YuYue.BLL.auth_dept bll = new YuYue.BLL.auth_dept();
				YuYue.Model.auth_dept model = new YuYue.Model.auth_dept();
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

		// Token: 0x06000120 RID: 288 RVA: 0x000155D0 File Offset: 0x000137D0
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
