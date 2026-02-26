using System;
using System.Data;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x0200001F RID: 31
	public class Dict : AuthBaseHandler
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00015674 File Offset: 0x00013874
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "字典管理接口";
			string _ModuleName = "字典管理接口-";
			if (base.UserInfo.MinRoleType > 1)
			{
				result.code = 403;
				result.msg = "没有超级管理员权限！";
			}
			else
			{
				string _action = context.Request.QueryString["action"];
				uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
				if (num <= 2103515285U)
				{
					if (num <= 564498461U)
					{
						if (num <= 198935128U)
						{
							if (num != 189167481U)
							{
								if (num == 198935128U)
								{
									if (_action == "CheckEnableType")
									{
										result = this.CheckEnableType();
										result.name = "字典类型-检验字段值是否可用";
									}
								}
							}
							else if (_action == "EditType")
							{
								result = this.EditType();
								result.name = "编辑类型";
							}
						}
						else if (num != 454667803U)
						{
							if (num == 564498461U)
							{
								if (_action == "Remove")
								{
									result = this.Remove();
									result.name = "删除字典";
								}
							}
						}
						else if (_action == "GetTreeListChild")
						{
							result = this.GetTreeListChild();
							result.name = "获取字典树子列表";
						}
					}
					else if (num <= 1071722680U)
					{
						if (num != 590090159U)
						{
							if (num == 1071722680U)
							{
								if (_action == "GetItemType")
								{
									result = this.GetItemType();
									result.name = "获取字典类型信息";
								}
							}
						}
						else if (_action == "GetListParent")
						{
							result = this.GetListParent();
							result.name = "获取父级字典列表";
						}
					}
					else if (num != 1982999440U)
					{
						if (num == 2103515285U)
						{
							if (_action == "RemoveType")
							{
								result = this.RemoveType();
								result.name = "删除类型";
							}
						}
					}
					else if (_action == "GetItem")
					{
						result = this.GetItem();
						result.name = "获取字典信息";
					}
				}
				else if (num <= 2646845972U)
				{
					if (num <= 2528349888U)
					{
						if (num != 2410999751U)
						{
							if (num == 2528349888U)
							{
								if (_action == "GetZdCode")
								{
									result = this.GetZdCode();
									result.name = "获取字典Code";
								}
							}
						}
						else if (_action == "GetListType")
						{
							result = this.GetListType();
							result.name = "获取字典类型列表";
						}
					}
					else if (num != 2570575967U)
					{
						if (num == 2646845972U)
						{
							if (_action == "Add")
							{
								result = this.Add();
								result.name = "新增字典";
							}
						}
					}
					else if (_action == "GetList")
					{
						result = this.GetList();
						result.name = "获取字典信息";
					}
				}
				else if (num <= 3267849393U)
				{
					if (num != 2833320387U)
					{
						if (num == 3267849393U)
						{
							if (_action == "Edit")
							{
								result = this.Edit();
								result.name = "编辑字典";
							}
						}
					}
					else if (_action == "GetTreeList")
					{
						result = this.GetTreeList();
						result.name = "获取字典树列表";
					}
				}
				else if (num != 4005390748U)
				{
					if (num == 4098021744U)
					{
						if (_action == "CheckEnable")
						{
							result = this.CheckEnable();
							result.name = "字典-检验字段值是否可用";
						}
					}
				}
				else if (_action == "AddType")
				{
					result = this.AddType();
					result.name = "新增类型";
				}
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00015ADC File Offset: 0x00013CDC
		private DataResult GetItemType()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _id = Utils.GetQueryInt("id");
				YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
				result.data = bll.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00015B5C File Offset: 0x00013D5C
		private DataResult GetListType()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name").Trim();
				StringBuilder _strWhere = new StringBuilder("1=1 ");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (call_index like '",
						_name,
						"%' or type_name like N'",
						_name,
						"%') "
					}));
				}
				YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
				DataSet ds = bll.GetListPage(_limit, _page, "sort_id,id", _strWhere.ToString(), "*", "xy_zd_type");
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

		// Token: 0x06000125 RID: 293 RVA: 0x00015C90 File Offset: 0x00013E90
		private DataResult AddType()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.Model.xy_zd_type model = new YuYue.Model.xy_zd_type();
				model.type_name = Utils.GetFormString("type_name");
				model.call_index = Utils.GetFormString("call_index");
				model.sort_id = Utils.GetFormInt("sort_id");
				model.add_time = DateTime.Now;
				model.add_user_id = base.UserInfo.Id;
				model.last_update_time = DateTime.Now;
				YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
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

		// Token: 0x06000126 RID: 294 RVA: 0x00015D74 File Offset: 0x00013F74
		private DataResult EditType()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
				YuYue.Model.xy_zd_type model = new YuYue.Model.xy_zd_type();
				model = bll.GetModel(_id);
				model.type_name = Utils.GetFormString("type_name");
				model.call_index = Utils.GetFormString("call_index");
				model.sort_id = Utils.GetFormInt("sort_id");
				model.last_update_time = DateTime.Now;
				model.last_update_user_id = base.UserInfo.Id;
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

		// Token: 0x06000127 RID: 295 RVA: 0x00015E60 File Offset: 0x00014060
		private DataResult RemoveType()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				YuYue.BLL.xy_zd_value blldata = new YuYue.BLL.xy_zd_value();
				int _count = blldata.GetRecordCount(string.Format("type_id={0}", _id));
				if (_count > 0)
				{
					result.code = 400;
					result.msg = "请先删除字典数据！";
				}
				else
				{
					YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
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

		// Token: 0x06000128 RID: 296 RVA: 0x00015F30 File Offset: 0x00014130
		private DataResult RemoveTypeBatch()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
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

		// Token: 0x06000129 RID: 297 RVA: 0x00015FC0 File Offset: 0x000141C0
		private DataResult CheckEnableType()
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
				YuYue.BLL.xy_zd_type bll = new YuYue.BLL.xy_zd_type();
				if (!string.IsNullOrEmpty(_fieldName) && !string.IsNullOrEmpty(_fieldValueNew))
				{
					DataTable dt = bll.GetList(string.Concat(new string[]
					{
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

		// Token: 0x0600012A RID: 298 RVA: 0x000160F8 File Offset: 0x000142F8
		private DataResult GetItem()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _id = Utils.GetQueryInt("id");
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				result.data = bll.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00016178 File Offset: 0x00014378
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
				int _typeId = Utils.GetQueryInt("typeId");
				StringBuilder _strWhere = new StringBuilder(string.Format(" type_id={0} ", _typeId));
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (zd_code like '%",
						_name,
						"%' or zd_name like N'%",
						_name,
						"%') "
					}));
				}
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				DataSet ds = bll.GetListPage(_limit, _page, "case when parent_code='0' then zd_code+convert(nvarchar(50),sort_id) else parent_code+convert(nvarchar(50),sort_id) end,id", _strWhere.ToString(), "*", "xy_zd_value");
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

		// Token: 0x0600012C RID: 300 RVA: 0x000162C4 File Offset: 0x000144C4
		private DataResult GetTreeList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name").Trim();
				int _typeId = Utils.GetQueryInt("typeId");
				string _parent_code = Utils.GetQueryStringValue("parent_code", "0");
				int _IsSearch = Utils.GetQueryInt("IsSearch", 0);
				StringBuilder _strWhere = new StringBuilder(string.Format(" type_id={0} ", _typeId));
				if (_IsSearch == 0)
				{
					_strWhere.Append(" and parent_code='" + _parent_code + "' ");
				}
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (zd_code like '%",
						_name,
						"%' or zd_name like N'%",
						_name,
						"%') "
					}));
				}
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				DataSet ds = bll.GetListPage(_limit, _page, "sort_id,id", _strWhere.ToString(), "id, zd_code,zd_name, parent_code, [type_id],  sort_id,last_update_time,case when parent_code='0'  then 1 else 0 end as isParent ", "xy_zd_value");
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

		// Token: 0x0600012D RID: 301 RVA: 0x00016458 File Offset: 0x00014658
		private DataResult GetTreeListChild()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _typeId = Utils.GetQueryInt("typeId");
				string _parent_code = Utils.GetQueryString("parent_code");
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				DataSet ds = bll.GetTreeListChild(_parent_code, string.Format(" type_id={0} ", _typeId));
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00016504 File Offset: 0x00014704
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

		// Token: 0x0600012F RID: 303 RVA: 0x000165E0 File Offset: 0x000147E0
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.Model.xy_zd_value model = new YuYue.Model.xy_zd_value();
				model.type_id = Utils.GetFormInt("type_id");
				model.zd_name = Utils.GetFormString("zd_name");
				model.zd_code = Utils.GetFormString("zd_code");
				model.description = Utils.GetFormString("description");
				model.parent_code = Utils.GetFormString("parent_code");
				model.sort_id = Utils.GetFormInt("sort_id");
				model.add_time = DateTime.Now;
				model.add_user_id = base.UserInfo.Id;
				model.last_update_time = DateTime.Now;
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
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

		// Token: 0x06000130 RID: 304 RVA: 0x000166F4 File Offset: 0x000148F4
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				YuYue.Model.xy_zd_value model = new YuYue.Model.xy_zd_value();
				model = bll.GetModel(_id);
				model.type_id = Utils.GetFormInt("type_id");
				model.zd_name = Utils.GetFormString("zd_name");
				model.zd_code = Utils.GetFormString("zd_code");
				model.description = Utils.GetFormString("description");
				model.parent_code = Utils.GetFormString("parent_code");
				model.sort_id = Utils.GetFormInt("sort_id");
				model.last_update_time = DateTime.Now;
				model.last_update_user_id = base.UserInfo.Id;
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

		// Token: 0x06000131 RID: 305 RVA: 0x00016810 File Offset: 0x00014A10
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				string _parent_code = Utils.GetFormString("parent_code");
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				int _count = bll.GetRecordCount("parent_code='" + _parent_code + "'");
				if (_count > 0)
				{
					result.code = 400;
					result.msg = "存在子节点，请先清空子节点！！";
				}
				else if (!bll.Delete(_id))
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

		// Token: 0x06000132 RID: 306 RVA: 0x000168E4 File Offset: 0x00014AE4
		private DataResult RemoveBatch()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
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

		// Token: 0x06000133 RID: 307 RVA: 0x00016974 File Offset: 0x00014B74
		private DataResult CheckEnable()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.data = false;
			result.msg = "";
			try
			{
				int _typeId = Utils.GetQueryInt("typeId");
				string _fieldName = Utils.GetQueryString("fieldName").Trim();
				string _fieldValueNew = Utils.GetQueryString("fieldValueNew").Trim();
				string _fieldValueOld = Utils.GetQueryString("fieldValueOld").Trim();
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				if (!string.IsNullOrEmpty(_fieldName) && !string.IsNullOrEmpty(_fieldValueNew))
				{
					DataTable dt = bll.GetList(string.Format("type_id={0} and {1}= '{2}' and {3}<> '{4}' ", new object[]
					{
						_typeId,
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

		// Token: 0x06000134 RID: 308 RVA: 0x00016AA8 File Offset: 0x00014CA8
		private DataResult GetZdCode()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _typeId = Utils.GetQueryInt("typeId");
				YuYue.BLL.xy_zd_value bll = new YuYue.BLL.xy_zd_value();
				result.data = bll.GetZdCode(_typeId);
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
