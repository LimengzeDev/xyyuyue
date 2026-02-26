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
	// Token: 0x0200002F RID: 47
	public class kaoqin : IHttpHandler
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x0001E5CC File Offset: 0x0001C7CC
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _ModuleName = "小程序考勤管理-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getActivity"))
			{
				if (!(_action == "getChart"))
				{
					if (_action == "AttendStatis")
					{
						result = this.AttendStatis(context);
						result.name = "获取活动考勤信息";
					}
				}
				else
				{
					result = this.GetCharts(context);
					_ModuleName = "考勤统计-";
					result.name = "获取考勤统计图表数据";
				}
			}
			else
			{
				result = this.getActivity(context);
				result.name = "获取可选活动下拉列表";
			}
			this.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0001E6B8 File Offset: 0x0001C8B8
		private DataResult getActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				StringBuilder _strWhere = new StringBuilder("BrandsType=99   and TempStatus=1 AND StaDate < GETDATE() and ColumnId='" + Utils.GetQueryInt("ColumnId").ToString() + "'  ");
				DataTable dt = new YuYue.BLL.xy_kq_temp().GetList(0, _strWhere.ToString(), "CreateTime desc").Tables[0];
				result.data = dt;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0001E76C File Offset: 0x0001C96C
		private DataResult GetCharts(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("activityId"));
				YuYue.BLL.xy_kq_temp xy_kq_temp = new YuYue.BLL.xy_kq_temp();
				string str = " Id='";
				Guid guid = _id;
				DataTable dt_event = xy_kq_temp.GetList(str + guid.ToString() + "'").Tables[0];
				YuYue.BLL.xy_kq_temp_user xy_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();
				string str2 = "AtteId='";
				guid = _id;
				int usercount = xy_kq_temp_user.GetRecordCount(str2 + guid.ToString() + "'");
				if (dt_event != null && dt_event.Rows.Count > 0)
				{
					DataTable dt = new DataTable();
					dt.Columns.Add("Id", typeof(Guid));
					dt.Columns.Add("EventName", typeof(string));
					dt.Columns.Add("Attend", typeof(string));
					dt.Columns.Add("Absent", typeof(string));
					dt.Columns.Add("AbseceReat", typeof(string));
					foreach (object obj in dt_event.Rows)
					{
						DataRow item = (DataRow)obj;
						int Total = 0;
						YuYue.BLL.xy_kq_temp_record xy_kq_temp_record = new YuYue.BLL.xy_kq_temp_record();
						string str3 = "AtteId='";
						guid = _id;
						int Attend = xy_kq_temp_record.GetRecordCount(str3 + guid.ToString() + "'");
						DateTime end = DateTime.Parse(item["endDate"].ToString());
						if (end >= DateTime.Now)
						{
							end = DateTime.Now;
						}
						string a = item["TempType"].ToString();
						if (!(a == "1"))
						{
							if (!(a == "2"))
							{
								if (!(a == "3"))
								{
									if (a == "4")
									{
										int count = 0;
										DateTime start = DateTime.Parse(item["staDate"].ToString());
										while (start < end)
										{
											int dayOfWeek = (int)start.DayOfWeek;
											if (dayOfWeek == 0)
											{
												dayOfWeek = 7;
											}
											if (!string.IsNullOrEmpty(item["WeekDays"].ToString()) && item["WeekDays"].ToString().Contains(dayOfWeek.ToString()))
											{
												count++;
											}
											start = start.AddDays(1.0);
										}
										Total = ((count > 0) ? (count * usercount) : 0);
										int Absent = Total - Attend;
										dt.Rows.Add(new object[]
										{
											item["Id"],
											item["EventName"],
											Attend,
											Absent,
											Math.Round((Total == 0) ? 0.0 : ((double)Absent / (double)Total), 2)
										});
									}
								}
								else
								{
									int count2 = 0;
									DateTime start2 = DateTime.Parse(item["staDate"].ToString());
									DayOfWeek startDay = start2.DayOfWeek;
									if (startDay == DayOfWeek.Saturday || startDay == DayOfWeek.Sunday)
									{
										count2--;
										start2 = start2.AddDays(2.0);
									}
									while (start2 < end)
									{
										if (start2.DayOfWeek != DayOfWeek.Saturday && start2.DayOfWeek != DayOfWeek.Sunday)
										{
											count2++;
										}
										start2 = start2.AddDays(1.0);
									}
									Total = ((count2 > 0) ? (count2 * usercount) : 0);
									int Absent = Total - Attend;
									dt.Rows.Add(new object[]
									{
										item["Id"],
										item["EventName"],
										Attend,
										Absent,
										Math.Round((Total == 0) ? 0.0 : ((double)Absent / (double)Total), 2)
									});
								}
							}
							else
							{
								DateTime date = DateTime.Parse(item["staDate"].ToString());
								while (date <= end)
								{
									Total++;
									date = date.AddDays(1.0);
								}
								Total *= usercount;
								int Absent = Total - Attend;
								dt.Rows.Add(new object[]
								{
									item["Id"],
									item["EventName"],
									Attend,
									Absent,
									Math.Round((double)Absent / (double)Total, 2)
								});
							}
						}
						else
						{
							Total = usercount;
							int Absent = Total - Attend;
							dt.Rows.Add(new object[]
							{
								item["Id"],
								item["EventName"],
								Attend,
								Absent,
								Math.Round((double)Absent / (double)Total, 2)
							});
						}
					}
					result.data = dt;
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001ED24 File Offset: 0x0001CF24
		private DataResult AttendStatis(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _columnId = Utils.GetQueryInt("ColumnId");
				string _activityid = Utils.GetQueryString("activityid");
				string _statu = Utils.GetQueryString("statu");
				StringBuilder _strWhere = new StringBuilder(string.Concat(new string[]
				{
					"a.BrandsType=99 and b.Id='",
					_activityid,
					"' and a.ColumnId='",
					_columnId.ToString(),
					"'"
				}));
				DataTable dt_kq_user = new YuYue.BLL.xy_kq_temp().GetList(" a.UserId,c.Cname,c.Avatar,b.*", "a.AtteId='" + _activityid + "'", " xy_kq_temp_user a LEFT JOIN xy_kq_temp b ON a.AtteId = b.Id LEFT JOIN auth_userInfo c ON a.UserId = c.Id").Tables[0];
				DataTable dt = new YuYue.BLL.xy_kq_temp().GetList(" a.UserId,d.Cname,c.Avatar,EventName,CONVERT(varchar(11),a.SignTime,20 ) AS RecordDate,a.SignTime,CASE WHEN a.[Status]=1 THEN '已签到' ELSE '未签到' END Statutext", _strWhere.ToString(), "xy_kq_temp_record a left join xy_kq_temp b on a.AtteId=b.Id left join auth_userInfo c on a.UserId=c.Id left join xy_kq_temp_user d on a.UserId=d.UserId").Tables[0];
				DataTable dt_user = dt.Clone();
				if (_statu != "1")
				{
					foreach (object obj in dt_kq_user.Rows)
					{
						DataRow item = (DataRow)obj;
						DateTime end = DateTime.Parse(item["endDate"].ToString());
						if (end >= DateTime.Now)
						{
							end = DateTime.Now;
						}
						DateTime? singletime = null;
						string a = item["TempType"].ToString();
						if (!(a == "1"))
						{
							if (!(a == "2"))
							{
								if (!(a == "3"))
								{
									if (a == "4")
									{
										DateTime date = DateTime.Parse(item["staDate"].ToString());
										while (date <= end)
										{
											if (!string.IsNullOrEmpty(item["WeekDays"].ToString()))
											{
												int dayOfWeek = (int)date.DayOfWeek;
												if (dayOfWeek == 0)
												{
													dayOfWeek = 7;
												}
												if (item["WeekDays"].ToString().Contains(dayOfWeek.ToString()) && dt.Select(string.Concat(new string[]
												{
													"UserId ='",
													item["UserId"].ToString(),
													"' and EventName='",
													item["EventName"].ToString(),
													"'  and RecordDate='",
													date.ToString("yyyy-MM-dd"),
													"'"
												})).Length == 0)
												{
													dt_user.Rows.Add(new object[]
													{
														item["UserId"],
														item["Cname"],
														item["Avatar"],
														item["EventName"],
														date.ToString("yyyy-MM-dd"),
														singletime,
														"未签到"
													});
												}
											}
											date = date.AddDays(1.0);
										}
									}
								}
								else
								{
									DateTime date2 = DateTime.Parse(item["staDate"].ToString());
									while (date2 <= end)
									{
										if (date2.DayOfWeek != DayOfWeek.Saturday && date2.DayOfWeek != DayOfWeek.Sunday && dt.Select(string.Concat(new string[]
										{
											"UserId ='",
											item["UserId"].ToString(),
											"' and EventName='",
											item["EventName"].ToString(),
											"'  and RecordDate='",
											date2.ToString("yyyy-MM-dd"),
											"'"
										})).Length == 0)
										{
											dt_user.Rows.Add(new object[]
											{
												item["UserId"],
												item["Cname"],
												item["Avatar"],
												item["EventName"],
												date2.ToString("yyyy-MM-dd"),
												singletime,
												"未签到"
											});
										}
										date2 = date2.AddDays(1.0);
									}
								}
							}
							else
							{
								DateTime date3 = DateTime.Parse(item["staDate"].ToString());
								while (date3 <= end)
								{
									if (dt.Select(string.Concat(new string[]
									{
										"UserId ='",
										item["UserId"].ToString(),
										"' and EventName='",
										item["EventName"].ToString(),
										"'  and RecordDate='",
										date3.ToString("yyyy-MM-dd"),
										"'"
									})).Length == 0)
									{
										dt_user.Rows.Add(new object[]
										{
											item["UserId"],
											item["Cname"],
											item["Avatar"],
											item["EventName"],
											date3.ToString("yyyy-MM-dd"),
											singletime,
											"未签到"
										});
									}
									date3 = date3.AddDays(1.0);
								}
							}
						}
						else if (dt.Select(string.Concat(new string[]
						{
							"UserId ='",
							item["UserId"].ToString(),
							"' and EventName='",
							item["EventName"].ToString(),
							"'  "
						})).Length == 0)
						{
							dt_user.Rows.Add(new object[]
							{
								item["UserId"],
								item["Cname"],
								item["Avatar"],
								item["EventName"],
								DateTime.Parse(item["staDate"].ToString()).ToString("yyyy-MM-dd"),
								singletime,
								"未签到"
							});
						}
					}
				}
				if (_statu == "2")
				{
					dt.Clear();
				}
				DataTable mergedTable = new DataTable();
				mergedTable.Merge(dt);
				mergedTable.Merge(dt_user);
				mergedTable.Columns.Add("rowId", typeof(int));
				DataView view = new DataView(mergedTable);
				view.Sort = "SignTime,Cname, RecordDate DESC";
				int sequence = 1;
				mergedTable = view.ToTable();
				foreach (object obj2 in mergedTable.Rows)
				{
					DataRow row = (DataRow)obj2;
					row["rowId"] = sequence;
					sequence++;
				}
				result.data = mergedTable;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0001F4C8 File Offset: 0x0001D6C8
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
