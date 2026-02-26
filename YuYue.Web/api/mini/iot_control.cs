using System;
using System.Data;
using System.Reflection;
using System.Text;
using System.Web;
using log4net;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api.mini
{
	// Token: 0x0200002E RID: 46
	public class iot_control : IHttpHandler
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x0001E0B0 File Offset: 0x0001C2B0
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _ModuleName = "小程序物联管理-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getList"))
			{
				if (!(_action == "getRecordList"))
				{
					if (_action == "delRecord")
					{
						result = this.delRecord(context);
						result.name = "删除开门记录列表";
					}
				}
				else
				{
					result = this.getRecordList(context);
					result.name = "获取开门记录列表";
				}
			}
			else
			{
				result = this.getList(context);
				result.name = "获取会议牌列表";
			}
			this.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0001E198 File Offset: 0x0001C398
		private DataResult getList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				Guid UserId = Utils.GetQueryGuid("userId");
				string _strWhere = "(BrandsType =99  and a.ColumnId=" + Utils.GetQueryInt("columnId").ToString() + ")";
				if (new YuYue.BLL.auth_userInfo().GetRoleLevels(UserId).Contains(1.ToString()))
				{
					_strWhere += " or a.ColumnId =0 ";
				}
				DataTable dt = this.bll_classBrand.GetBrandList("dbo.xy_classbrands a  left join xy_place e on a.PlaceId=e.Id LEFT JOIN sys_area b ON a.ColumnId = b.AreaId", _strWhere).Tables[0];
				result.data = dt;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001E278 File Offset: 0x0001C478
		private DataResult getRecordList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("pageIndex");
				int _limit = Utils.GetQueryInt("pageSize");
				StringBuilder _strWhere = new StringBuilder(" a.ColumnId='" + Utils.GetQueryInt("ColumnId").ToString() + "' ");
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "OpenTime desc", out count, _strWhere.ToString(), "a.Id,Cname,OpenTime,c.Name,DeptName,e.Name as SerialName,a.SerialNo ", "xy_door_open_record a left join auth_userInfo b on a.UserId=b.Id left join xy_place c on a.PlaceId=c.Id LEFT JOIN auth_dept d on b.DeptId=d.Id left join xy_classbrands e on a.SerialNo=e.SeriaNo").Tables[0];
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

		// Token: 0x060001A3 RID: 419 RVA: 0x0001E35C File Offset: 0x0001C55C
		private DataResult delRecord(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetQueryString("id");
				if (!new YuYue.BLL.xy_door_open_record().Delete(new Guid(_id)))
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

		// Token: 0x060001A4 RID: 420 RVA: 0x0001E3F0 File Offset: 0x0001C5F0
		public void WriteSysLog(string actionName, string remark, int stausCode)
		{
			try
			{
				HttpContext context = HttpContext.Current;
				YuYue.Model.auth_userInfo userInfo = new YuYue.BLL.auth_userInfo().GetModel(Utils.GetGuid("userId", Guid.Empty));
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				YuYue.Model.sys_log model = new YuYue.Model.sys_log();
				model.user_id = userInfo.Id;
				model.user_cname = userInfo.Cname;
				string _ip = context.Request.UserHostAddress;
				model.user_ip = ((_ip == "::1") ? "127.0.0.1" : _ip);
				model.browser = Utils.GetBrowserByUserAgent(context.Request.UserAgent);
				model.OS = Utils.GetOSNameByUserAgent(context.Request.UserAgent);
				model.add_time = DateTime.Now;
				model.UrlReferrer = context.Request.UrlReferrer.AbsoluteUri;
				model.CallMethod = context.Request.Url.AbsolutePath;
				model.CallMethodArgs = context.Request.Url.Query;
				model.RequestType = context.Request.HttpMethod;
				model.module_id = "";
				model.action_name = actionName;
				model.remark = remark;
				model.StausText = EnumDescription.GetDescription((CodeTable.ResultCode)stausCode);
				string _domain = context.Request.Url.Authority.ToLower();
				YuYue.Model.sys_config modelConfig = new YuYue.BLL.sys_config().GetModelByDomain(_domain);
				if (modelConfig != null)
				{
					model.ColumnId = modelConfig.ColumnId;
					model.ColumnPath = modelConfig.ColumnPath;
				}
				bll.Add(model);
			}
			catch
			{
				ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
				_log.Info(string.Format("写入日志方法发生错误:WriteSysLog({0},{1},{2});", actionName, remark, stausCode));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000067 RID: 103
		private YuYue.BLL.xy_classbrands bll_classBrand = new YuYue.BLL.xy_classbrands();
	}
}
