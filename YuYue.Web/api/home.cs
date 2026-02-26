using System;
using System.Data;
using System.Web;
using YuYue.BLL;
using YuYue.Common;

namespace YuYue.Web.api
{
	// Token: 0x02000022 RID: 34
	public class home : AuthBaseHandler
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00016E4C File Offset: 0x0001504C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _action = context.Request.QueryString["action"];
			if (_action == "getList")
			{
				result = this.getList(context);
				result.name = "首页-获取统计";
			}
			base.WriteSysLog(result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00016EE0 File Offset: 0x000150E0
		private DataResult getList(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string countWhere = "1=1";
				string _where = "  a.ColumnId=" + base.ColumnId.ToString();
				countWhere = "  ColumnId=" + base.ColumnId.ToString();
				DayOfWeek dayOfWeek = (DateTime.Now.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : DateTime.Now.DayOfWeek;
				DataTable dt = new face_lib().GetList("a.*,e.Name as placeName ,k.Id as tempId,k.EventName,REPLACE(CONVERT(char(24),StaTime, 21), CONVERT(char(10), StaTime, 23), CONVERT(char(10), GETDATE(), 23)) as StaTime,REPLACE(CONVERT(char(24),EndTime, 21), CONVERT(char(10), EndTime, 23), CONVERT(char(10), GETDATE(), 23)) as EndTime,'0' as sum,'0' as Lack,'0' as Actual", " dbo.xy_classbrands a left join xy_place e on a.PlaceId = e.Id left join(SELECT TOP 1 * FROM xy_kq_temp WHERE TempStatus = 1 AND StaDate <= GETDATE() AND EndDate >= GETDATE() and REPLACE(CONVERT(char(24), EndTime, 21), CONVERT(char(10), EndTime, 23), CONVERT(char(10), GETDATE(), 23)) >= GETDATE() and (TempType in (1, 2) or(tempType in (3, 4) and charindex(CAST(3 as nvarchar(2)), WeekDays) > 0)) ORDER BY xy_kq_temp.StaTime) k on  charindex(CAST(a.PlaceId as nvarchar(80)), PlaceIds) > 0  ", "a.BrandsType =99 and " + _where, "a.IsOnline desc,k.StaTime,SeriaNo").Tables[0];
				foreach (object obj in dt.Rows)
				{
					DataRow row = (DataRow)obj;
					if (!string.IsNullOrEmpty(row["tempId"].ToString()))
					{
						DataTable dtUser = new xy_kq_temp().GetAttendceByAtteId(new Guid(row["tempId"].ToString()));
						row.SetField("sum", dtUser.Rows.Count.ToString());
						row.SetField("Actual", dtUser.Select("Status=1").Length.ToString());
						row.SetField("Lack", dtUser.Rows.Count - dtUser.Select("Status=1").Length);
					}
				}
				result.data = dt;
				DataTable dtTemp = new xy_kq_temp().GetList(countWhere).Tables[0];
				result.data1 = dtTemp.Rows.Count;
				result.data2 = dtTemp.Select("TempStatus=1").Length;
				result.data3 = dtTemp.Select("TempStatus=2").Length;
				DataTable dtModule = new auth_module().GetList("ModuleName='物联控制'").Tables[0];
				if (dtModule.Rows.Count > 0)
				{
					result.data4 = dtModule.Rows[0]["ModuleId"];
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
