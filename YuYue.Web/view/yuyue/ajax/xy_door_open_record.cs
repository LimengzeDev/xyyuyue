using System;
using System.Data;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000010 RID: 16
	public class xy_door_open_record : AuthBaseHandler
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00004AFC File Offset: 0x00002CFC
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "开门记录接口";
			string _ModuleName = "门禁-";
			string _action = context.Request.QueryString["action"];
			if (_action == "getList")
			{
				result = this.getList(context);
				result.name = "获取开门记录信息列表";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004B9C File Offset: 0x00002D9C
		private DataResult getList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name");
				StringBuilder _strWhere = new StringBuilder("1=1");
				_strWhere.Append(" and  a.ColumnId = '" + base.ColumnId.ToString() + "'");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (Cname like '%",
						_name,
						"%' OR Name like '%",
						_name,
						"%') "
					}));
				}
				int count;
				DataTable dt = new face_lib().GetListPage(_limit, _page, "OpenTime desc", out count, _strWhere.ToString(), "Cname,OpenTime,c.Name,DeptName,e.Name as SerialName ", "xy_door_open_record a left join auth_userInfo b on a.UserId=b.Id left join xy_place c on a.PlaceId=c.Id LEFT JOIN auth_dept d on b.DeptId=d.Id left join xy_classbrands e on a.SerialNo=e.SeriaNo").Tables[0];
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
