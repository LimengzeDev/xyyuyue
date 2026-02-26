using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000013 RID: 19
	public class xy_kq_temp : AuthBaseHandler
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00007160 File Offset: 0x00005360
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "活动接口";
			string _ModuleName = "活动-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 1406619360U)
			{
				if (num <= 427186039U)
				{
					if (num != 48080564U)
					{
						if (num == 427186039U)
						{
							if (_action == "deleteActivity")
							{
								result = this.deleteActivity(context);
								result.name = "删除活动信息";
							}
						}
					}
					else if (_action == "getModel")
					{
						result = this.getModel(context);
						result.name = "获取活动信息对象";
					}
				}
				else if (num != 822557775U)
				{
					if (num != 949563248U)
					{
						if (num == 1406619360U)
						{
							if (_action == "excelAttend")
							{
								result = this.excelAttend(context);
								result.name = "导出活动考勤excel";
							}
						}
					}
					else if (_action == "editActivity")
					{
						result = this.editActivity(context);
						result.name = "编辑活动信息";
					}
				}
				else if (_action == "AttendStatis")
				{
					result = this.AttendStatis(context);
					result.name = "获取活动考勤信息";
				}
			}
			else if (num <= 3068628806U)
			{
				if (num != 1549071081U)
				{
					if (num != 2673119471U)
					{
						if (num == 3068628806U)
						{
							if (_action == "getActivity")
							{
								result = this.getActivity(context);
								result.name = "获取活动信息列表";
							}
						}
					}
					else if (_action == "ImportExcel")
					{
						result = this.ImportExcel(context);
						result.name = "导入会议考勤名单";
					}
				}
				else if (_action == "addActivity")
				{
					result = this.addActivity(context);
					result.name = "新增活动信息";
				}
			}
			else if (num != 3309822561U)
			{
				if (num != 3511080397U)
				{
					if (num == 3586447906U)
					{
						if (_action == "cancelActivity")
						{
							result = this.cancelActivity(context);
							result.name = "取消活动信息";
						}
					}
				}
				else if (_action == "excelActivity")
				{
					result = this.excelActivity(context);
					result.name = "导出活动excel";
				}
			}
			else if (_action == "getzd_value_activity")
			{
				result = this.getzd_value_activity(context);
				result.name = "获取活动类型字典";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000745C File Offset: 0x0000565C
		private DataResult getActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name");
				string _tempStatus = Utils.GetQueryString("tempStatus");
				string _activityType = Utils.GetQueryString("ActivityType");
				StringBuilder _strWhere = new StringBuilder("BrandsType=99");
				_strWhere.Append(" and T.ColumnId='" + base.ColumnId.ToString() + "'");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and (EventName like '%" + _name + "%') ");
				}
				if (!string.IsNullOrEmpty(_tempStatus))
				{
					_strWhere.Append(" and TempStatus='" + _tempStatus + "' ");
				}
				if (!string.IsNullOrEmpty(_activityType))
				{
					_strWhere.Append(" and ActivityType='" + _activityType + "' ");
				}
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "TempStatus,CreateTime desc", out count, _strWhere.ToString(), "T.*,Cname,case T.BrandsType WHEN 0 THEN '全部' WHEN 99 THEN CASE T.PlaceIds WHEN '0' THEN '全体科普牌' ELSE STUFF(( SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(T.PlaceIds,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') end  END as PlaceName,case when TempType=1 then '单次考勤' when TempType=2 then '每日考勤' when TempType=3 then '周一至周五' when TempType=4 then '自定义考勤' end as TempTypeName,DATEDIFF(second, GETDATE(),T.EndDate) AS TimeDifferenceInDays ,zd_name ", "xy_kq_temp T left join xy_zd_value b on t.ActivityType=zd_code AND b.type_id=(select top 1 id from xy_zd_type where call_index='ActivityType') left join auth_userInfo c on T.CreateUserId=C.Id").Tables[0];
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

		// Token: 0x06000094 RID: 148 RVA: 0x000075DC File Offset: 0x000057DC
		private DataResult addActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_kq_temp = new YuYue.Model.xy_kq_temp();
				this.model_kq_temp.Id = Guid.NewGuid();
				this.model_kq_temp.EventName = Utils.GetFormString("EventName");
				this.model_kq_temp.PlaceIds = Utils.GetFormString("placeids");
				this.model_kq_temp.StaDate = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
				this.model_kq_temp.EndDate = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				this.model_kq_temp.BrandsType = 99;
				this.model_kq_temp.TempType = new int?(Utils.GetFormInt("TempType"));
				int? tempType = this.model_kq_temp.TempType;
				int num = 1;
				if (!(tempType.GetValueOrDefault() == num & tempType != null))
				{
					this.model_kq_temp.StaTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaTime")));
					this.model_kq_temp.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndTime")));
				}
				else
				{
					this.model_kq_temp.StaTime = this.model_kq_temp.StaDate;
					this.model_kq_temp.EndTime = this.model_kq_temp.EndDate;
				}
				this.model_kq_temp.LimitNumber = new int?(0);
				if (!string.IsNullOrEmpty(Utils.GetFormString("IsOpenness")))
				{
					this.model_kq_temp.IsOpenness = new int?(1);
					this.model_kq_temp.LimitNumber = new int?(Utils.GetFormInt("LimitNumber"));
				}
				else
				{
					this.model_kq_temp.IsOpenness = new int?(0);
				}
				this.model_kq_temp.ActivityType = Utils.GetFormString("ActivityType");
				this.model_kq_temp.CreateUserId = base.UserId;
				this.model_kq_temp.CreateTime = new DateTime?(DateTime.Now);
				string _week = Utils.GetFormString("hidWeeks");
				if (!string.IsNullOrEmpty(_week))
				{
					if (_week[_week.Length - 1] == ',')
					{
						this.model_kq_temp.WeekDays = Utils.GetFormString("hidWeeks").Substring(0, Utils.GetFormString("hidWeeks").Length - 1);
					}
					else
					{
						this.model_kq_temp.WeekDays = Utils.GetFormString("hidWeeks");
					}
				}
				tempType = this.model_kq_temp.TempType;
				num = 3;
				if (tempType.GetValueOrDefault() == num & tempType != null)
				{
					this.model_kq_temp.WeekDays = "1,2,3,4,5";
				}
				this.model_kq_temp.TempStatus = new int?(1);
				this.model_kq_temp.ColumnId = base.ColumnId;
				this.model_kq_temp.ColumnPath = base.ColumnPath;
				string[] plaeIdsList = this.model_kq_temp.PlaceIds.Split(new char[]
				{
					','
				});
				string[] array3 = plaeIdsList;
				int i = 0;
				while (i < array3.Length)
				{
					string PlaceId = array3[i];
					YuYue.Model.xy_place modelPlae = new YuYue.BLL.xy_place().GetModel(new Guid(PlaceId));
					if (modelPlae != null)
					{
						DataTable dtkq_temp = this.bll_kq_temp.GetList("cast(CONVERT(VARCHAR(10), GETDATE(), 120)+' '+CONVERT(VARCHAR(8), StaTime, 108) as datetime) as StaTime,cast(CONVERT(VARCHAR(10), GETDATE(), 120)+' '+CONVERT(VARCHAR(8), EndTime, 108) as datetime) as  EndTime,TempType,WeekDays", string.Concat(new string[]
						{
							"Id!='",
							this.model_kq_temp.Id.ToString(),
							"' AND  CHARINDEX( '",
							PlaceId,
							"',PlaceIds) > 0 AND StaDate <='",
							this.model_kq_temp.EndDate.ToString(),
							"'  AND EndDate >= '",
							this.model_kq_temp.StaDate.ToString(),
							"' AND TempStatus=1"
						}), "xy_kq_temp").Tables[0];
						using (IEnumerator enumerator = dtkq_temp.Rows.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								DataRow item = (DataRow)obj;
								tempType = this.model_kq_temp.TempType;
								num = 3;
								if (!(tempType.GetValueOrDefault() == num & tempType != null))
								{
									tempType = this.model_kq_temp.TempType;
									num = 4;
									if (!(tempType.GetValueOrDefault() == num & tempType != null))
									{
										goto IL_5BA;
									}
								}
								if (item["TempType"].ToString() == "3" || item["TempType"].ToString() == "4")
								{
									string[] array = this.model_kq_temp.WeekDays.Split(new char[]
									{
										','
									});
									string[] array2 = item["WeekDays"].ToString().Split(new char[]
									{
										','
									});
									IEnumerable<string> commonValues = array.Intersect(array2);
									if (!commonValues.Any<string>())
									{
										continue;
									}
									DataRow[] dr = dtkq_temp.Select(string.Concat(new string[]
									{
										"StaTime<='",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.EndTime.Value.ToString("HH:mm:ss")).ToString(),
										"' AND EndTime>='",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.StaTime.Value.ToString("HH:mm:ss")).ToString(),
										"'"
									}));
									if (dr.Length != 0)
									{
										result.code = 400;
										result.msg = "操作失败,场地[" + modelPlae.Name + "]在时间内已存在活动安排，请重新选择！";
										continue;
									}
									continue;
								}
								IL_5BA:
								DataRow[] dr2 = dtkq_temp.Select(string.Concat(new string[]
								{
									"StaTime<='",
									Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.EndTime.Value.ToString("HH:mm:ss")).ToString(),
									"' AND EndTime>='",
									Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.StaTime.Value.ToString("HH:mm:ss")).ToString(),
									"'"
								}));
								if (dr2.Length != 0)
								{
									result.code = 400;
									result.msg = "操作失败,场地[" + modelPlae.Name + "]在时间内已存在活动安排，请重新选择！";
								}
							}
							goto IL_6EB;
						}
						goto IL_6D5;
					}
					goto IL_6D5;
					IL_6EB:
					i++;
					continue;
					IL_6D5:
					result.code = 400;
					result.msg = "操作失败,活动场地不存在！";
					goto IL_6EB;
				}
				if (result.code != 400)
				{
					if (this.bll_kq_temp.GetRecordCount(string.Concat(new string[]
					{
						"ColumnId='",
						base.ColumnId.ToString(),
						"' and EventName='",
						this.model_kq_temp.EventName,
						"'"
					})) > 0)
					{
						result.code = 400;
						result.msg = "操作失败,活动名称已存在！";
					}
					else if (!this.bll_kq_temp.Add(this.model_kq_temp))
					{
						result.code = 400;
						result.msg = "操作失败";
					}
					else
					{
						if (!string.IsNullOrEmpty(Utils.GetFormString("userIds")))
						{
							foreach (string userId in Utils.GetFormString("userIds").Split(new char[]
							{
								','
							}))
							{
								YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(new Guid(userId));
								if (modelUser != null)
								{
									this.AddRecord(this.model_kq_temp, new Guid(userId), modelUser.Cname, modelUser.MobilePhone, 2);
								}
							}
						}
						if (!string.IsNullOrEmpty(Utils.GetFormString("hidUserId")))
						{
							DataTable dtUser = JsonConvert.DeserializeObject<DataTable>(Utils.GetFormString("hidUserId"));
							foreach (object obj2 in dtUser.Rows)
							{
								DataRow dr3 = (DataRow)obj2;
								this.AddRecord(this.model_kq_temp, Guid.NewGuid(), dr3["CName"].ToString(), dr3["MobilePhone"].ToString(), (dr3["UserId"].ToString() == Guid.Empty.ToString()) ? 1 : 2);
							}
						}
						DataTable dtRole = new YuYue.BLL.auth_Role().GetList("RoleKey='" + "LabAdmin".ToLower() + "'").Tables[0];
						if (dtRole.Rows.Count > 0)
						{
							YuYue.Model.auth_userInfo modelUser2 = new YuYue.BLL.auth_userInfo().GetModel(base.UserId);
							if (modelUser2 != null)
							{
								if (modelUser2.RoleIds.IndexOf(dtRole.Rows[0]["Id"].ToString()) < 0)
								{
									if (!string.IsNullOrEmpty(modelUser2.RoleIds))
									{
										modelUser2.RoleIds = modelUser2.RoleIds.Insert(modelUser2.RoleIds.Length - 1, ",\"" + dtRole.Rows[0]["Id"].ToString() + "\"");
									}
									else
									{
										modelUser2.RoleIds = "[\"" + dtRole.Rows[0]["Id"].ToString() + "\"]";
									}
								}
								new YuYue.BLL.auth_userInfo().Update(modelUser2);
							}
						}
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

		// Token: 0x06000095 RID: 149 RVA: 0x00008070 File Offset: 0x00006270
		private DataResult getModel(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				result.data = this.bll_kq_temp.GetModel(_id);
				YuYue.BLL.xy_kq_temp_user xy_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();
				string str = "AtteId='";
				Guid guid = _id;
				DataTable dtUser = xy_kq_temp_user.GetList(str + guid.ToString() + "' and  UserType=1").Tables[0];
				if (dtUser.Rows.Count > 0)
				{
					result.data1 = dtUser;
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00008140 File Offset: 0x00006340
		private DataResult editActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.model_kq_temp = this.bll_kq_temp.GetModel(_id);
				this.model_kq_temp.EventName = Utils.GetFormString("EventName");
				this.model_kq_temp.PlaceIds = Utils.GetFormString("placeids");
				this.model_kq_temp.StaDate = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
				this.model_kq_temp.EndDate = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				this.model_kq_temp.BrandsType = 99;
				this.model_kq_temp.TempType = new int?(Utils.GetFormInt("TempType"));
				int? tempType = this.model_kq_temp.TempType;
				int num = 1;
				if (!(tempType.GetValueOrDefault() == num & tempType != null))
				{
					this.model_kq_temp.StaTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaTime")));
					this.model_kq_temp.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndTime")));
				}
				else
				{
					this.model_kq_temp.StaTime = this.model_kq_temp.StaDate;
					this.model_kq_temp.EndTime = this.model_kq_temp.EndDate;
				}
				string _week = Utils.GetFormString("hidWeeks");
				if (!string.IsNullOrEmpty(_week))
				{
					if (_week[_week.Length - 1] == ',')
					{
						this.model_kq_temp.WeekDays = Utils.GetFormString("hidWeeks").Substring(0, Utils.GetFormString("hidWeeks").Length - 1);
					}
					else
					{
						this.model_kq_temp.WeekDays = Utils.GetFormString("hidWeeks");
					}
				}
				tempType = this.model_kq_temp.TempType;
				num = 3;
				if (tempType.GetValueOrDefault() == num & tempType != null)
				{
					this.model_kq_temp.WeekDays = "1,2,3,4,5";
				}
				this.model_kq_temp.ActivityType = Utils.GetFormString("ActivityType");
				this.model_kq_temp.ColumnId = base.ColumnId;
				this.model_kq_temp.ColumnPath = base.ColumnPath;
				this.model_kq_temp.CreateUserId = base.UserId;
				this.model_kq_temp.CreateTime = new DateTime?(DateTime.Now);
				this.model_kq_temp.LimitNumber = new int?(0);
				if (!string.IsNullOrEmpty(Utils.GetFormString("IsOpenness")))
				{
					this.model_kq_temp.IsOpenness = new int?(1);
					this.model_kq_temp.LimitNumber = new int?(Utils.GetFormInt("LimitNumber"));
				}
				else
				{
					this.model_kq_temp.IsOpenness = new int?(0);
				}
				string[] plaeIdsList = this.model_kq_temp.PlaceIds.Split(new char[]
				{
					','
				});
				string[] array3 = plaeIdsList;
				int i = 0;
				while (i < array3.Length)
				{
					string PlaceId = array3[i];
					YuYue.Model.xy_place modelPlae = new YuYue.BLL.xy_place().GetModel(new Guid(PlaceId));
					if (modelPlae != null)
					{
						DataTable dtkq_temp = this.bll_kq_temp.GetList("cast(CONVERT(VARCHAR(10), GETDATE(), 120)+' '+CONVERT(VARCHAR(8), StaTime, 108) as datetime) as StaTime,cast(CONVERT(VARCHAR(10), GETDATE(), 120)+' '+CONVERT(VARCHAR(8), EndTime, 108) as datetime) as  EndTime,TempType,WeekDays", string.Concat(new string[]
						{
							"Id!='",
							this.model_kq_temp.Id.ToString(),
							"' AND  CHARINDEX( '",
							PlaceId,
							"',PlaceIds) > 0 AND StaDate <='",
							this.model_kq_temp.EndDate.ToString(),
							"'  AND EndDate >= '",
							this.model_kq_temp.StaDate.ToString(),
							"'  AND TempStatus=1"
						}), "xy_kq_temp").Tables[0];
						using (IEnumerator enumerator = dtkq_temp.Rows.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								DataRow item = (DataRow)obj;
								tempType = this.model_kq_temp.TempType;
								num = 3;
								if (!(tempType.GetValueOrDefault() == num & tempType != null))
								{
									tempType = this.model_kq_temp.TempType;
									num = 4;
									if (!(tempType.GetValueOrDefault() == num & tempType != null))
									{
										goto IL_5B5;
									}
								}
								if (item["TempType"].ToString() == "3" || item["TempType"].ToString() == "4")
								{
									string[] array = this.model_kq_temp.WeekDays.Split(new char[]
									{
										','
									});
									string[] array2 = item["WeekDays"].ToString().Split(new char[]
									{
										','
									});
									IEnumerable<string> commonValues = array.Intersect(array2);
									if (!commonValues.Any<string>())
									{
										continue;
									}
									DataRow[] dr = dtkq_temp.Select(string.Concat(new string[]
									{
										"StaTime<='",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.EndTime.Value.ToString("HH:mm:ss")).ToString(),
										"' AND EndTime>='",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.StaTime.Value.ToString("HH:mm:ss")).ToString(),
										"'"
									}));
									if (dr.Length != 0)
									{
										result.code = 400;
										result.msg = "操作失败,场地[" + modelPlae.Name + "]在时间内已存在其他活动，请重新选择！";
										continue;
									}
									continue;
								}
								IL_5B5:
								DataRow[] dr2 = dtkq_temp.Select(string.Concat(new string[]
								{
									"StaTime<='",
									Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.EndTime.Value.ToString("HH:mm:ss")).ToString(),
									"' AND EndTime>='",
									Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + this.model_kq_temp.StaTime.Value.ToString("HH:mm:ss")).ToString(),
									"'"
								}));
								if (dr2.Length != 0)
								{
									result.code = 400;
									result.msg = "操作失败,场地[" + modelPlae.Name + "]在时间内已存在其他活动，请重新选择！";
								}
							}
							goto IL_6E6;
						}
						goto IL_6D0;
					}
					goto IL_6D0;
					IL_6E6:
					i++;
					continue;
					IL_6D0:
					result.code = 400;
					result.msg = "操作失败,活动场地不存在！";
					goto IL_6E6;
				}
				if (result.code != 400)
				{
					YuYue.BLL.xy_kq_temp xy_kq_temp = this.bll_kq_temp;
					string[] array4 = new string[5];
					array4[0] = "Id!='";
					int num2 = 1;
					Guid guid = _id;
					array4[num2] = guid.ToString();
					array4[2] = "' AND EventName='";
					array4[3] = this.model_kq_temp.EventName;
					array4[4] = "'";
					if (xy_kq_temp.GetRecordCount(string.Concat(array4)) > 0)
					{
						result.code = 400;
						result.msg = "操作失败,活动名称已存在！";
					}
					else
					{
						YuYue.BLL.xy_kq_temp_record xy_kq_temp_record = this.bll_kq_temp_record;
						string str = "AtteId='";
						guid = _id;
						if (xy_kq_temp_record.GetRecordCount(str + guid.ToString() + "'") > 0)
						{
							result.code = 400;
							result.msg = "操作失败,当前活动存在签到不可编辑！";
						}
						else
						{
							this.bll_kq_temp.DeleteAll(_id);
							if (!this.bll_kq_temp.Add(this.model_kq_temp))
							{
								result.code = 400;
								result.msg = "操作失败";
							}
							else
							{
								if (!string.IsNullOrEmpty(Utils.GetFormString("userIds")))
								{
									foreach (string userId in Utils.GetFormString("userIds").Split(new char[]
									{
										','
									}))
									{
										YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(new Guid(userId));
										if (modelUser != null)
										{
											this.AddRecord(this.model_kq_temp, new Guid(userId), modelUser.Cname, modelUser.MobilePhone, 2);
										}
									}
								}
								if (!string.IsNullOrEmpty(Utils.GetFormString("hidUserId")))
								{
									DataTable dtUser = JsonConvert.DeserializeObject<DataTable>(Utils.GetFormString("hidUserId"));
									foreach (object obj2 in dtUser.Rows)
									{
										DataRow dr3 = (DataRow)obj2;
										this.AddRecord(this.model_kq_temp, Guid.NewGuid(), dr3["CName"].ToString(), dr3["MobilePhone"].ToString(), (dr3["UserId"].ToString() == Guid.Empty.ToString()) ? 1 : 2);
									}
								}
								DataTable dtRole = new YuYue.BLL.auth_Role().GetList("RoleKey='" + "LabAdmin".ToLower() + "'").Tables[0];
								if (dtRole.Rows.Count > 0)
								{
									YuYue.Model.auth_userInfo modelUser2 = new YuYue.BLL.auth_userInfo().GetModel(base.UserId);
									if (modelUser2 != null)
									{
										if (modelUser2.RoleIds.IndexOf(dtRole.Rows[0]["Id"].ToString()) < 0)
										{
											if (!string.IsNullOrEmpty(modelUser2.RoleIds))
											{
												modelUser2.RoleIds = modelUser2.RoleIds.Insert(modelUser2.RoleIds.Length - 1, ",\"" + dtRole.Rows[0]["Id"].ToString() + "\"");
											}
											else
											{
												modelUser2.RoleIds = "[\"" + dtRole.Rows[0]["Id"].ToString() + "\"]";
											}
										}
										new YuYue.BLL.auth_userInfo().Update(modelUser2);
									}
								}
							}
						}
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

		// Token: 0x06000097 RID: 151 RVA: 0x00008C24 File Offset: 0x00006E24
		private DataResult deleteActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				this.model_kq_temp = this.bll_kq_temp.GetModel(new Guid(_id));
				if (!this.bll_kq_temp.DeleteAll(new Guid(_id)))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					DataTable dtRole = new YuYue.BLL.auth_Role().GetList("RoleKey='" + "LabAdmin".ToLower() + "'").Tables[0];
					if (dtRole.Rows.Count > 0 && this.bll_kq_temp.GetRecordCount("CreateUserId='" + this.model_kq_temp.CreateUserId.ToString() + "'") <= 0)
					{
						YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(this.model_kq_temp.CreateUserId);
						if (modelUser != null)
						{
							string[] items = modelUser.RoleIds.TrimStart(new char[]
							{
								'['
							}).TrimEnd(new char[]
							{
								']'
							}).Split(new char[]
							{
								','
							});
							List<Guid> _role = new List<Guid>();
							foreach (string item2 in items)
							{
								string trimmedItem = item2.TrimStart(new char[]
								{
									'"'
								}).TrimEnd(new char[]
								{
									'"'
								});
								Guid guid;
								if (Guid.TryParseExact(trimmedItem, "D", out guid))
								{
									_role.Add(guid);
								}
							}
							_role.RemoveAll((Guid item) => item == new Guid(dtRole.Rows[0]["Id"].ToString()));
							modelUser.RoleIds = JsonHelper.SerializeObject(_role);
							new YuYue.BLL.auth_userInfo().Update(modelUser);
						}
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

		// Token: 0x06000098 RID: 152 RVA: 0x00008E54 File Offset: 0x00007054
		private DataResult cancelActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				YuYue.BLL.xy_kq_temp_record xy_kq_temp_record = new YuYue.BLL.xy_kq_temp_record();
				string str = "AtteId='";
				Guid guid2 = _id;
				if (xy_kq_temp_record.GetRecordCount(str + guid2.ToString() + "'") <= 0)
				{
					this.model_kq_temp = this.bll_kq_temp.GetModel(_id);
					this.model_kq_temp.TempStatus = new int?(2);
					if (!this.bll_kq_temp.Update(this.model_kq_temp))
					{
						result.code = 400;
						result.msg = "操作失败";
					}
					else
					{
						DataTable dtRole = new YuYue.BLL.auth_Role().GetList("RoleKey='" + "LabAdmin".ToLower() + "'").Tables[0];
						if (dtRole.Rows.Count > 0 && this.bll_kq_temp.GetRecordCount("CreateUserId='" + this.model_kq_temp.CreateUserId.ToString() + "'") <= 0)
						{
							YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(this.model_kq_temp.CreateUserId);
							if (modelUser != null)
							{
								string[] items = modelUser.RoleIds.TrimStart(new char[]
								{
									'['
								}).TrimEnd(new char[]
								{
									']'
								}).Split(new char[]
								{
									','
								});
								List<Guid> _role = new List<Guid>();
								foreach (string item2 in items)
								{
									string trimmedItem = item2.TrimStart(new char[]
									{
										'"'
									}).TrimEnd(new char[]
									{
										'"'
									});
									Guid guid;
									if (Guid.TryParseExact(trimmedItem, "D", out guid))
									{
										_role.Add(guid);
									}
								}
								_role.RemoveAll((Guid item) => item == new Guid(dtRole.Rows[0]["Id"].ToString()));
								modelUser.RoleIds = JsonHelper.SerializeObject(_role);
								new YuYue.BLL.auth_userInfo().Update(modelUser);
							}
						}
					}
				}
				else
				{
					result.code = 400;
					result.msg = "已经存在考勤，不允许取消活动！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000090DC File Offset: 0x000072DC
		private DataResult AttendStatis(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _activityid = Utils.GetQueryString("activityid");
				string _statu = Utils.GetQueryString("statu");
				StringBuilder _strWhere = new StringBuilder(string.Concat(new string[]
				{
					"a.BrandsType=99 and a.ColumnId='",
					base.ColumnId.ToString(),
					"' and b.Id='",
					_activityid,
					"'"
				}));
				DataTable dt_kq_user = new YuYue.BLL.xy_kq_temp().GetList(" a.UserId,CName,b.*", "a.AtteId='" + _activityid + "'", " xy_kq_temp_user a LEFT JOIN xy_kq_temp b ON a.AtteId = b.Id ").Tables[0];
				DataTable dt = new YuYue.BLL.xy_kq_temp().GetList(" a.UserId,CName,EventName,CONVERT(varchar(11),a.SignTime,20 ) AS RecordDate,a.SignTime,CASE WHEN a.[Status]=1 THEN '已签到' ELSE '未签到' END Statutext", _strWhere.ToString(), "xy_kq_temp_record a left join xy_kq_temp b on a.AtteId=b.Id  left join xy_kq_temp_user c on a.UserId=c.UserId  and a.AtteId=c.AtteId").Tables[0];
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
												if (item["WeekDays"].ToString().Contains(dayOfWeek.ToString().ToString()) && dt.Select(string.Concat(new string[]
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
														item["CName"],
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
												item["CName"],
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
											item["CName"],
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
								item["CName"],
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
				view.Sort = "SignTime desc,CName, RecordDate DESC";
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

		// Token: 0x0600009A RID: 154 RVA: 0x00009860 File Offset: 0x00007A60
		private DataResult ImportExcel(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _path = Utils.GetQueryString("path");
				DataTable dt = DataToExcel.GetExcelData(HttpContext.Current.Server.MapPath(_path), 0, 0);
				if (dt != null && dt.Rows.Count > 0)
				{
					if (!dt.Columns.Contains("姓名"))
					{
						result.code = 500;
						result.msg = "导入数据格式错误：未包含【姓名】列";
					}
					else if (!dt.Columns.Contains("手机号"))
					{
						result.code = 500;
						result.msg = "导入数据格式错误：未包含【手机号】列";
					}
					else
					{
						dt.Columns["姓名"].ColumnName = "CName";
						dt.Columns["手机号"].ColumnName = "MobilePhone";
						DataColumn column = new DataColumn();
						column.DataType = Type.GetType("System.String");
						column.ColumnName = "UserId";
						dt.Columns.Add(column);
						Guid _userId = Guid.NewGuid();
						foreach (object obj in dt.Rows)
						{
							DataRow item = (DataRow)obj;
							if (!string.IsNullOrEmpty(item["CName"].ToString()) && !string.IsNullOrEmpty(item["MobilePhone"].ToString()))
							{
								YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(item["MobilePhone"].ToString());
								if (modelUser != null)
								{
									_userId = modelUser.Id;
								}
							}
							item.SetField("UserId", _userId.ToString());
						}
						result.data = dt;
						result.msg = _path;
					}
				}
				else
				{
					result.code = 500;
					result.msg = "表格内没有数据";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00009AC0 File Offset: 0x00007CC0
		private DataResult getzd_value_activity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				StringBuilder _strWhere = new StringBuilder("type_id=(select top 1 id from xy_zd_type where call_index='ActivityType')");
				string _activityId = Utils.GetQueryString("activityId");
				string fileName = "*";
				if (!string.IsNullOrEmpty(_activityId))
				{
					fileName = "*,(select COUNT(1)  from xy_kq_temp where Id ='" + _activityId + "' AND ActivityType=TT.zd_code) as isSelect";
				}
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				DataSet ds = new YuYue.BLL.xy_kq_temp().GetList(fileName, _strWhere.ToString(), "[xy_zd_value] TT");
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

		// Token: 0x0600009C RID: 156 RVA: 0x00009BA8 File Offset: 0x00007DA8
		private DataResult excelActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "导出成功";
			try
			{
				string _name = Utils.GetQueryString("name");
				string _tempStatus = Utils.GetQueryString("tempStatus");
				string _activityType = Utils.GetQueryString("ActivityType");
				StringBuilder _strWhere = new StringBuilder("BrandsType=99 and ColumnId='" + base.ColumnId.ToString() + "'");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and (EventName like '%" + _name + "%') ");
				}
				if (!string.IsNullOrEmpty(_tempStatus))
				{
					_strWhere.Append(" and TempStatus='" + _tempStatus + "' ");
				}
				if (!string.IsNullOrEmpty(_activityType))
				{
					_strWhere.Append(" and ActivityType='" + _activityType + "' ");
				}
				DataTable dt = new YuYue.BLL.xy_kq_temp().GetList("EventName as '活动名称', CONVERT(varchar(16), StaDate, 20)+' 至 '+CONVERT(varchar(16), EndDate, 20) as '活动时间', CONVERT(varchar(5), StaTime, 24)+' 至 '+CONVERT(varchar(5), EndTime, 24) as '考勤时间',     case T.BrandsType WHEN 0 THEN '全部' WHEN 99 THEN CASE T.PlaceIds WHEN '0' THEN '全体科普牌' ELSE STUFF(( SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(T.PlaceIds,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') end  END as '活动地点',case when TempType=1 then '单次考勤' when TempType=2 then '每日考勤' when TempType=3 then '周一至周五' when TempType=4 then '自定义考勤' end as '考勤类型' ,zd_name as '活动类型',case when TempStatus=1 then '正常' else '取消' end as '活动状态'", _strWhere.ToString() + "  ORDER BY TempStatus,CreateTime desc", "xy_kq_temp T left join xy_zd_value b on t.ActivityType=zd_code AND b.type_id=(select top 1 id from xy_zd_type where call_index='ActivityType')").Tables[0];
				if (dt != null && dt.Rows.Count > 0)
				{
					string _filePath = CodeTable.GetDirectoryTemp(base.ColumnId, base.UserInfo.UserName) + "/活动预约表" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
					string sheetName = "活动预约表";
					HSSFWorkbook workbook = new HSSFWorkbook();
					IDataFormat dataformat = workbook.CreateDataFormat();
					HSSFCellStyle cellStyle = (HSSFCellStyle)workbook.CreateCellStyle();
					cellStyle.BorderBottom = BorderStyle.Thin;
					cellStyle.BorderLeft = BorderStyle.Thin;
					cellStyle.BorderRight = BorderStyle.Thin;
					cellStyle.BorderTop = BorderStyle.Thin;
					cellStyle.VerticalAlignment = VerticalAlignment.Center;
					cellStyle.Alignment = HorizontalAlignment.Left;
					cellStyle.WrapText = true;
					cellStyle.DataFormat = dataformat.GetFormat("@");
					HSSFFont fontcell = (HSSFFont)workbook.CreateFont();
					fontcell.FontHeight = 200.0;
					cellStyle.SetFont(fontcell);
					HSSFSheet sheet = (HSSFSheet)workbook.CreateSheet(sheetName);
					int ColumnNum = dt.Columns.Count;
					sheet.SetColumnWidth(0, 15360);
					sheet.SetColumnWidth(1, 12800);
					sheet.SetColumnWidth(2, 10240);
					sheet.SetColumnWidth(3, 15360);
					sheet.SetColumnWidth(4, 7680);
					sheet.SetColumnWidth(5, 6400);
					sheet.SetColumnWidth(6, 6400);
					HSSFRow dataRowTitle = (HSSFRow)sheet.CreateRow(0);
					for (int i = 0; i < ColumnNum; i++)
					{
						HSSFCell cell = (HSSFCell)dataRowTitle.CreateCell(i);
					}
					dataRowTitle.Height = 700;
					sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, ColumnNum - 1));
					HSSFCellStyle excelTitle = (HSSFCellStyle)workbook.CreateCellStyle();
					excelTitle.VerticalAlignment = VerticalAlignment.Center;
					excelTitle.Alignment = HorizontalAlignment.Center;
					HSSFFont font = (HSSFFont)workbook.CreateFont();
					font.FontHeight = 360.0;
					excelTitle.SetFont(font);
					dataRowTitle.GetCell(0).CellStyle = excelTitle;
					dataRowTitle.GetCell(0).SetCellValue("活动预约表");
					HSSFRow dr = (HSSFRow)sheet.CreateRow(1);
					dr.Height = 630;
					for (int j = 0; j < ColumnNum; j++)
					{
						HSSFCell cell2 = (HSSFCell)dr.CreateCell(j);
						cell2.SetCellValue(dt.Columns[j].ColumnName);
						cell2.CellStyle = cellStyle;
					}
					int count = 1;
					for (int k = 0; k < dt.Rows.Count; k++)
					{
						DataRow dr2 = dt.Rows[k];
						HSSFRow drs = (HSSFRow)sheet.CreateRow(count + 1);
						drs.Height = 360;
						this.CreateCellCustom(drs, cellStyle, ColumnNum);
						for (int x = 0; x < ColumnNum; x++)
						{
							drs.GetCell(x).SetCellValue(dr2[x].ToString());
						}
						count++;
					}
					string tmpDesDir = context.Server.MapPath("/");
					foreach (string tmpDir in _filePath.Split(new char[]
					{
						'/'
					}))
					{
						if (!tmpDir.Equals("") && !tmpDir.Contains(".") && !tmpDir.Contains(":"))
						{
							tmpDesDir = tmpDesDir + "\\" + tmpDir;
							if (!Directory.Exists(tmpDesDir.Replace("\\\\", "\\")))
							{
								Directory.CreateDirectory(tmpDesDir);
							}
						}
					}
					using (new MemoryStream())
					{
						using (FileStream fs = new FileStream((context.Server.MapPath("/") + _filePath.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
						{
							workbook.Write(fs);
						}
					}
					result.data = _filePath;
				}
				else
				{
					result.code = 500;
					result.msg = "没有预约活动！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A148 File Offset: 0x00008348
		private DataResult excelAttend(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "导出成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("activityId"));
				YuYue.Model.xy_kq_temp modelKqTemp = new YuYue.BLL.xy_kq_temp().GetModel(_id);
				if (modelKqTemp != null)
				{
					DataTable dtRecord = new DataTable();
					DataColumn column = new DataColumn();
					column.DataType = Type.GetType("System.String");
					column.ColumnName = "姓名";
					dtRecord.Columns.Add(column);
					column = new DataColumn();
					column.DataType = Type.GetType("System.String");
					column.ColumnName = "活动日期";
					dtRecord.Columns.Add(column);
					column = new DataColumn();
					column.DataType = Type.GetType("System.String");
					column.ColumnName = "签到时间";
					dtRecord.Columns.Add(column);
					column = new DataColumn();
					column.DataType = Type.GetType("System.String");
					column.ColumnName = "签到状态";
					dtRecord.Columns.Add(column);
					column = new DataColumn();
					column.DataType = Type.GetType("System.String");
					column.ColumnName = "签到场地";
					dtRecord.Columns.Add(column);
					YuYue.BLL.xy_kq_temp_user xy_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();
					string str = "AtteId='";
					Guid guid = _id;
					DataTable dtKqUser = xy_kq_temp_user.GetList(str + guid.ToString() + "'").Tables[0];
					YuYue.BLL.xy_kq_temp xy_kq_temp = this.bll_kq_temp;
					string fileName = "CASE WHEN a.[Status]=1 THEN '已签到' ELSE '未签到' END Statutext,b.Name,CONVERT(varchar(11),a.SignTime,20 ) AS RecordDate,CONVERT(varchar(50),a.SignTime,120 ) as SignTime,UserId";
					string str2 = "AtteId='";
					guid = _id;
					DataTable dtKqRecord = xy_kq_temp.GetList(fileName, str2 + guid.ToString() + "'", "xy_kq_temp_record a left join xy_place b on a.PlaceId=b.Id").Tables[0];
					foreach (object obj in dtKqUser.Rows)
					{
						DataRow item = (DataRow)obj;
						int? tempType = modelKqTemp.TempType;
						int num = 1;
						if (tempType.GetValueOrDefault() == num & tempType != null)
						{
							DataTable dataTable = dtKqRecord;
							string str3 = string.Format("SignTime>=#{0}# and UserId='", modelKqTemp.StaTime.Value);
							object obj2 = item["UserId"];
							DataRow[] drRecord = dataTable.Select(str3 + ((obj2 != null) ? obj2.ToString() : null) + "'");
							if (drRecord.Length == 0)
							{
								dtRecord.Rows.Add(new object[]
								{
									item["CName"].ToString(),
									modelKqTemp.StaTime.Value.ToString("yyyy-MM-dd"),
									"",
									"未签到",
									""
								});
							}
							else
							{
								dtRecord.Rows.Add(new object[]
								{
									item["CName"].ToString(),
									modelKqTemp.StaTime.Value.ToString("yyyy-MM-dd"),
									drRecord[0]["SignTime"],
									drRecord[0]["Statutext"],
									drRecord[0]["Name"]
								});
							}
						}
						else
						{
							DateTime date = modelKqTemp.StaDate.Value;
							while (date <= modelKqTemp.EndDate)
							{
								bool isNow = false;
								tempType = modelKqTemp.TempType;
								num = 2;
								if (tempType.GetValueOrDefault() == num & tempType != null)
								{
									isNow = true;
								}
								else if (!string.IsNullOrEmpty(modelKqTemp.WeekDays))
								{
									int nowWeek = (int)date.DayOfWeek;
									nowWeek = ((nowWeek == 0) ? 7 : nowWeek);
									if (modelKqTemp.WeekDays.Contains(nowWeek.ToString()))
									{
										isNow = true;
									}
								}
								if (isNow)
								{
									DataTable dataTable2 = dtKqRecord;
									string[] array = new string[7];
									array[0] = "SignTime>=#";
									array[1] = date.ToString("yyyy-MM-dd");
									array[2] = "# and SignTime<=#";
									array[3] = date.ToString("yyyy-MM-dd 23:59:59");
									array[4] = "# and UserId='";
									int num2 = 5;
									object obj3 = item["UserId"];
									array[num2] = ((obj3 != null) ? obj3.ToString() : null);
									array[6] = "'";
									DataRow[] drRecord2 = dataTable2.Select(string.Concat(array));
									if (drRecord2.Length == 0)
									{
										dtRecord.Rows.Add(new object[]
										{
											item["CName"].ToString(),
											date.ToString("yyyy-MM-dd"),
											"",
											"未签到",
											""
										});
									}
									else
									{
										dtRecord.Rows.Add(new object[]
										{
											item["CName"].ToString(),
											date.ToString("yyyy-MM-dd"),
											drRecord2[0]["SignTime"],
											drRecord2[0]["Statutext"],
											drRecord2[0]["Name"]
										});
									}
								}
								date = date.AddDays(1.0);
							}
						}
					}
					dtRecord = new DataView(dtRecord)
					{
						Sort = "活动日期 ASC,姓名"
					}.ToTable();
					if (dtRecord != null && dtRecord.Rows.Count > 0)
					{
						string _filePath = string.Concat(new string[]
						{
							CodeTable.GetDirectoryTemp(base.ColumnId, base.UserInfo.UserName),
							"/活动【",
							modelKqTemp.EventName,
							"】签到记录表",
							DateTime.Now.ToString("yyyyMMddHHmmss"),
							".xls"
						});
						string sheetName = "活动【" + modelKqTemp.EventName + "】签到记录表";
						HSSFWorkbook workbook = new HSSFWorkbook();
						IDataFormat dataformat = workbook.CreateDataFormat();
						HSSFCellStyle cellStyle = (HSSFCellStyle)workbook.CreateCellStyle();
						cellStyle.BorderBottom = BorderStyle.Thin;
						cellStyle.BorderLeft = BorderStyle.Thin;
						cellStyle.BorderRight = BorderStyle.Thin;
						cellStyle.BorderTop = BorderStyle.Thin;
						cellStyle.VerticalAlignment = VerticalAlignment.Center;
						cellStyle.Alignment = HorizontalAlignment.Left;
						cellStyle.WrapText = true;
						cellStyle.DataFormat = dataformat.GetFormat("@");
						HSSFFont fontcell = (HSSFFont)workbook.CreateFont();
						fontcell.FontHeight = 200.0;
						cellStyle.SetFont(fontcell);
						HSSFSheet sheet = (HSSFSheet)workbook.CreateSheet(sheetName);
						int ColumnNum = dtRecord.Columns.Count;
						sheet.SetColumnWidth(0, 6400);
						sheet.SetColumnWidth(1, 6400);
						sheet.SetColumnWidth(2, 6400);
						sheet.SetColumnWidth(3, 6400);
						sheet.SetColumnWidth(4, 6400);
						HSSFRow dataRowTitle = (HSSFRow)sheet.CreateRow(0);
						for (int i = 0; i < ColumnNum; i++)
						{
							HSSFCell cell = (HSSFCell)dataRowTitle.CreateCell(i);
						}
						dataRowTitle.Height = 700;
						sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, ColumnNum - 1));
						HSSFCellStyle excelTitle = (HSSFCellStyle)workbook.CreateCellStyle();
						excelTitle.VerticalAlignment = VerticalAlignment.Center;
						excelTitle.Alignment = HorizontalAlignment.Center;
						HSSFFont font = (HSSFFont)workbook.CreateFont();
						font.FontHeight = 360.0;
						excelTitle.SetFont(font);
						dataRowTitle.GetCell(0).CellStyle = excelTitle;
						dataRowTitle.GetCell(0).SetCellValue("活动【" + modelKqTemp.EventName + "】签到记录表");
						HSSFRow dr = (HSSFRow)sheet.CreateRow(1);
						dr.Height = 630;
						for (int j = 0; j < ColumnNum; j++)
						{
							HSSFCell cell2 = (HSSFCell)dr.CreateCell(j);
							cell2.SetCellValue(dtRecord.Columns[j].ColumnName);
							cell2.CellStyle = cellStyle;
						}
						int count = 1;
						for (int k = 0; k < dtRecord.Rows.Count; k++)
						{
							DataRow dr2 = dtRecord.Rows[k];
							HSSFRow drs = (HSSFRow)sheet.CreateRow(count + 1);
							drs.Height = 360;
							this.CreateCellCustom(drs, cellStyle, ColumnNum);
							for (int x = 0; x < ColumnNum; x++)
							{
								drs.GetCell(x).SetCellValue(dr2[x].ToString());
							}
							count++;
						}
						string tmpDesDir = context.Server.MapPath("/");
						foreach (string tmpDir in _filePath.Split(new char[]
						{
							'/'
						}))
						{
							if (!tmpDir.Equals("") && !tmpDir.Contains(".") && !tmpDir.Contains(":"))
							{
								tmpDesDir = tmpDesDir + "\\" + tmpDir;
								if (!Directory.Exists(tmpDesDir.Replace("\\\\", "\\")))
								{
									Directory.CreateDirectory(tmpDesDir);
								}
							}
						}
						using (new MemoryStream())
						{
							using (FileStream fs = new FileStream((context.Server.MapPath("/") + _filePath.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
							{
								workbook.Write(fs);
							}
						}
						result.data = _filePath;
					}
					else
					{
						result.code = 500;
						result.msg = "没有签到记录！";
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

		// Token: 0x0600009E RID: 158 RVA: 0x0000AB78 File Offset: 0x00008D78
		private void AddRecord(YuYue.Model.xy_kq_temp model_temp, Guid userId, string cname, string mobilePhone, int type)
		{
			YuYue.BLL.xy_kq_temp_user xy_kq_temp_user = this.bll_kq_temp_user;
			string[] array = new string[5];
			array[0] = "AtteId='";
			array[1] = model_temp.Id.ToString();
			array[2] = "' and UserId='";
			int num = 3;
			Guid guid = userId;
			array[num] = guid.ToString();
			array[4] = "'";
			if (xy_kq_temp_user.GetRecordCount(string.Concat(array)) <= 0)
			{
				YuYue.Model.xy_kq_temp_user modelUser = new YuYue.Model.xy_kq_temp_user();
				modelUser.ColumnId = base.ColumnId;
				modelUser.ColumnPath = base.ColumnPath;
				modelUser.AtteId = model_temp.Id;
				modelUser.UserId = userId;
				modelUser.UserType = type;
				modelUser.CName = cname;
				modelUser.MobilePhone = mobilePhone;
				this.bll_kq_temp_user.Add(modelUser);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000AC34 File Offset: 0x00008E34
		private void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell cell = (HSSFCell)dr.CreateCell(i);
				cell.SetCellType(CellType.String);
				cell.CellStyle = cellStyle;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000043 RID: 67
		private YuYue.Model.xy_kq_temp model_kq_temp = new YuYue.Model.xy_kq_temp();

		// Token: 0x04000044 RID: 68
		private YuYue.BLL.xy_kq_temp bll_kq_temp = new YuYue.BLL.xy_kq_temp();

		// Token: 0x04000045 RID: 69
		private YuYue.BLL.xy_kq_temp_user bll_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();

		// Token: 0x04000046 RID: 70
		private YuYue.BLL.xy_kq_temp_record bll_kq_temp_record = new YuYue.BLL.xy_kq_temp_record();
	}
}
