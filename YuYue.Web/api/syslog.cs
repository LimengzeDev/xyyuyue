using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x02000029 RID: 41
	public class syslog : AuthBaseHandler
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00019F7C File Offset: 0x0001817C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "操作日志接口";
			string _ModuleName = "操作日志管理-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "GetItem"))
			{
				if (!(_action == "GetList"))
				{
					if (!(_action == "Clear"))
					{
						if (!(_action == "RemoveBatch"))
						{
							if (_action == "GetEnumList")
							{
								result = this.GetEnumList();
								result.name = "";
							}
						}
						else
						{
							result = this.RemoveBatch();
							result.name = "批量删除";
						}
					}
					else
					{
						result = this.Clear();
						result.name = "清空数据";
					}
				}
				else
				{
					result = this.GetList();
					result.name = "";
				}
			}
			else
			{
				result = this.GetItem();
				result.name = "";
			}
			if (!string.IsNullOrEmpty(result.name))
			{
				base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			}
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001A0B0 File Offset: 0x000182B0
		private DataResult GetItem()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("id"));
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				YuYue.Model.sys_log model = bll.GetModel(_id);
				YuYue.BLL.sys_config bllConfig = new YuYue.BLL.sys_config();
				result.data = model;
				DataResultMore dataResultMore = result;
				YuYue.Model.sys_config model2 = bllConfig.GetModel(model.ColumnId);
				dataResultMore.data1 = ((model2 != null) ? model2.Company : null);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001A160 File Offset: 0x00018360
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
				string _status = Utils.GetQueryString("status");
				StringBuilder _strWhere = new StringBuilder(" 1=1 ");
				if (base.UserInfo.ColumnId > 0)
				{
					_strWhere.Append(string.Format(" and a.ColumnId={0} ", base.ColumnId));
				}
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (action_name like '%",
						_name,
						"%' or user_cname like '%",
						_name,
						"%') "
					}));
				}
				if (!string.IsNullOrEmpty(_status))
				{
					_strWhere.Append(" and charindex('" + _status + "', StausText)>0 ");
				}
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				DataSet ds = bll.GetListPage(_limit, _page, "add_time desc", _strWhere.ToString(), "a.*,b.Company", "sys_log a left join sys_config b on a.ColumnId=b.ColumnId");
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

		// Token: 0x06000176 RID: 374 RVA: 0x0001A2F8 File Offset: 0x000184F8
		private DataResult Clear()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				StringBuilder _strWhere = new StringBuilder(" add_time<dateadd(day,-7,getdate())  ");
				if (base.UserInfo.ColumnId > 0)
				{
					_strWhere.Append(string.Format(" and ColumnId={0} ", base.ColumnId));
				}
				if (!bll.Clear(_strWhere.ToString()))
				{
					result.code = 400;
					result.msg = "操作失败，没有要清空的数据";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001A3B8 File Offset: 0x000185B8
		private DataResult RemoveBatch()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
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

		// Token: 0x06000178 RID: 376 RVA: 0x0001A448 File Offset: 0x00018648
		private DataResult GetEnumList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				EnumDescription[] enums = EnumDescription.GetFieldTexts(typeof(CodeTable.ResultCode));
				result.data = from t in enums
				where t.EnumValue != 401
				select t;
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
