using System;
using System.Data;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000015 RID: 21
	public class xy_place : AuthBaseHandler
	{
		// Token: 0x060000AA RID: 170 RVA: 0x0000B4C0 File Offset: 0x000096C0
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "场地接口";
			string _ModuleName = "场地-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 1016485533U)
			{
				if (num != 48080564U)
				{
					if (num != 110664213U)
					{
						if (num == 1016485533U)
						{
							if (_action == "getAllPlace")
							{
								result = this.getAllPlace(context);
								result.name = "获取所有场地信息";
							}
						}
					}
					else if (_action == "deletePlace")
					{
						result = this.deletePlace(context);
						result.name = "删除信息";
					}
				}
				else if (_action == "getModel")
				{
					result = this.getModel(context);
					result.name = "获取场地对象信息";
				}
			}
			else if (num <= 2466112518U)
			{
				if (num != 2136356716U)
				{
					if (num == 2466112518U)
					{
						if (_action == "getPlace")
						{
							result = this.getPlace(context);
							result.name = "获取场地列表信息";
						}
					}
				}
				else if (_action == "GetUserList")
				{
					result = this.GetUserList(context);
					result.name = "获取所有用户信息";
				}
			}
			else if (num != 3045910607U)
			{
				if (num == 3969426400U)
				{
					if (_action == "editPlace")
					{
						result = this.editPlace(context);
						result.name = "编辑场地信息";
					}
				}
			}
			else if (_action == "addPlace")
			{
				result = this.addPlace(context);
				result.name = "新增场地信息";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000B6CC File Offset: 0x000098CC
		private DataResult getPlace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name");
				StringBuilder _strWhere = new StringBuilder("CategoryCode=99 ");
				_strWhere.Append(" and ColumnId='" + base.ColumnId.ToString() + "'");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (Name like '%",
						_name,
						"%' or ShortName like N'%",
						_name,
						"%'  or Location like N'%",
						_name,
						"%') "
					}));
				}
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "SortID", out count, _strWhere.ToString(), "* ", "xy_place a").Tables[0];
				result.data = dt;
				result.count = count;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000B80C File Offset: 0x00009A0C
		private DataResult addPlace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_place = new YuYue.Model.xy_place();
				this.model_place.ColumnId = new int?(base.ColumnId);
				this.model_place.ColumnPath = base.ColumnPath;
				this.model_place.Name = Utils.GetFormString("Name");
				this.model_place.Location = Utils.GetFormString("Location");
				this.model_place.ShortName = Utils.GetFormString("ShortName");
				this.model_place.CategoryCode = "99";
				if (this.bll_place.GetRecordCount("Name='" + this.model_place.Name + "' and ColumnId=" + base.ColumnId.ToString()) > 0)
				{
					result.code = 400;
					result.msg = "操作失败,当前场地名称已经存在！";
				}
				else if (this.bll_place.Add(this.model_place) <= 0)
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

		// Token: 0x060000AD RID: 173 RVA: 0x0000B968 File Offset: 0x00009B68
		private DataResult getModel(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				result.data = this.bll_place.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000B9EC File Offset: 0x00009BEC
		private DataResult editPlace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.model_place = this.bll_place.GetModel(_id);
				this.model_place.Name = Utils.GetFormString("Name");
				this.model_place.Location = Utils.GetFormString("Location");
				this.model_place.ShortName = Utils.GetFormString("ShortName");
				this.model_place.CategoryCode = "99";
				this.model_place.ColumnId = new int?(base.ColumnId);
				this.model_place.ColumnPath = base.ColumnPath;
				YuYue.BLL.xy_place xy_place = this.bll_place;
				string[] array = new string[6];
				array[0] = "Id!='";
				int num = 1;
				Guid guid = _id;
				array[num] = guid.ToString();
				array[2] = "' AND Name='";
				array[3] = this.model_place.Name;
				array[4] = "' and ColumnId=";
				array[5] = base.ColumnId.ToString();
				if (xy_place.GetRecordCount(string.Concat(array)) > 0)
				{
					result.code = 400;
					result.msg = "操作失败,当前场地名称已经存在！";
				}
				else if (!this.bll_place.Update(this.model_place))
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

		// Token: 0x060000AF RID: 175 RVA: 0x0000BB98 File Offset: 0x00009D98
		private DataResult deletePlace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				if (new YuYue.BLL.xy_classbrands().GetRecordCount("PlaceId in (" + _ids + ") ") > 0)
				{
					result.code = 400;
					result.msg = "操作失败,存在相关关联数据，不允许删除！";
				}
				else if (!this.bll_place.DeleteList(_ids))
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

		// Token: 0x060000B0 RID: 176 RVA: 0x0000BC5C File Offset: 0x00009E5C
		private DataResult getAllPlace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _activityId = Utils.GetQueryString("activityId");
				string _welcomeId = Utils.GetQueryString("welcomeId");
				string _ruleId = Utils.GetQueryString("ruleId");
				StringBuilder _strWhere = new StringBuilder("CategoryCode=99 ");
				_strWhere.Append(" and ColumnId='" + base.ColumnId.ToString() + "'");
				string fileName = "*";
				if (!string.IsNullOrEmpty(_activityId))
				{
					fileName = "*,(select COUNT(1)  from xy_kq_temp where  Id='" + _activityId + "' and PlaceIds like '%'+CAST(a.Id as nvarchar(80))+'%') as isSelect ";
				}
				if (!string.IsNullOrEmpty(_welcomeId))
				{
					fileName = "*,(select COUNT(1)  from xy_welcome_message where  Id='" + _welcomeId + "' and Ids like '%'+CAST(a.Id as nvarchar(80))+'%') as isSelect ";
				}
				if (!string.IsNullOrEmpty(_ruleId))
				{
					string _table = "xy_reboot_rule";
					YuYue.Model.xy_reboot_once model_reboot_once = new YuYue.BLL.xy_reboot_once().GetModel(Guid.Parse(_ruleId));
					if (model_reboot_once != null)
					{
						_table = "xy_reboot_once";
					}
					fileName = string.Concat(new string[]
					{
						"*,(select COUNT(1)  from ",
						_table,
						" where Id='",
						_ruleId,
						"' and Ids like '%'+CAST(a.Id as nvarchar(80))+'%') as isSelect "
					});
				}
				DataTable dt = this.bll_place.GetAllList(fileName, _strWhere.ToString() + " order by SortID").Tables[0];
				result.data = dt;
				result.count = this.bll_place.GetRecordCount(_strWhere.ToString());
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000BE00 File Offset: 0x0000A000
		private DataResult GetUserList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				StringBuilder _strWhere = new StringBuilder("1=1");
				_strWhere.Append(" and ColumnId='" + base.ColumnId.ToString() + "'");
				string _activityId = Utils.GetQueryString("activityId");
				string fileName = "*";
				if (!string.IsNullOrEmpty(_activityId))
				{
					fileName = "*,(select COUNT(1)  from xy_kq_temp_user where AtteId ='" + _activityId + "' AND UserId=TT.Id) as isSelect";
				}
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				DataSet ds = new YuYue.BLL.xy_kq_temp().GetList(fileName, _strWhere.ToString(), "auth_userInfo TT");
				result.data = ds.Tables[0];
				result.count = ds.Tables[0].Rows.Count;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000049 RID: 73
		private YuYue.Model.xy_place model_place = new YuYue.Model.xy_place();

		// Token: 0x0400004A RID: 74
		private YuYue.BLL.xy_place bll_place = new YuYue.BLL.xy_place();
	}
}
