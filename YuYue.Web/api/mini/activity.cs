using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using log4net;
using Newtonsoft.Json;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api.mini
{
	// Token: 0x0200002D RID: 45
	public class activity : IHttpHandler
	{
		// Token: 0x06000192 RID: 402 RVA: 0x0001C3BC File Offset: 0x0001A5BC
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _ModuleName = "小程序预约管理-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 1399291575U)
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
								result.name = "删除";
							}
						}
					}
					else if (_action == "getModel")
					{
						result = this.getModel(context);
						result.name = "获取对象";
					}
				}
				else if (num != 748595276U)
				{
					if (num == 1399291575U)
					{
						if (_action == "Stat")
						{
							result = this.Stat(context);
							result.name = "获取预约考勤";
						}
					}
				}
				else if (_action == "getUserList")
				{
					result = this.getUserList(context);
					result.name = "获取用户列表";
				}
			}
			else if (num <= 3068628806U)
			{
				if (num != 1549071081U)
				{
					if (num == 3068628806U)
					{
						if (_action == "getActivity")
						{
							result = this.getActivity(context);
							result.name = "获取列表";
						}
					}
				}
				else if (_action == "addActivity")
				{
					result = this.addActivity(context);
				}
			}
			else if (num != 3309822561U)
			{
				if (num != 3586447906U)
				{
					if (num == 3860495410U)
					{
						if (_action == "getPlaceList")
						{
							result = this.getPlaceList(context);
							result.name = "获取场地列表";
						}
					}
				}
				else if (_action == "cancelActivity")
				{
					result = this.cancelActivity(context);
					result.name = "取消";
				}
			}
			else if (_action == "getzd_value_activity")
			{
				result = this.getzd_value_activity(context);
				result.name = "获取活动类型字典";
			}
			this.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0001C63C File Offset: 0x0001A83C
		private DataResult getActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _userId = Utils.GetQueryString("userId");
				string _status = Utils.GetQueryString("status");
				string _type = Utils.GetQueryString("type");
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					StringBuilder _strWhere = new StringBuilder("BrandsType=99");
					_strWhere.Append(" and ColumnId = " + columnId.ToString());
					if (!string.IsNullOrEmpty(_status))
					{
						_strWhere.Append(" and TempStatus='" + _status + "'");
					}
					if (!string.IsNullOrEmpty(_type))
					{
						_strWhere.Append(" and ActivityType='" + _type + "'");
					}
					string fileName = " T.*,DATEDIFF(second, GETDATE(),T.EndDate) AS TimeDifferenceInDays\r\n                    ,STUFF(( SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(T.PlaceIds,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') as PlaceName\r\n                    ,case when TempType=1 then '单次考勤' when TempType=2 then '每日考勤' when TempType=3 then '周一至周五' when TempType=4 then '自定义考勤' end as TempTypeName\r\n                    ,(SELECT tt.zd_name FROM[xy_zd_value] tt WHERE type_id = (select top 1 id from xy_zd_type where call_index = 'ActivityType') AND zd_code = t.ActivityType) ActivityName";
					int count;
					DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, " TempStatus,CreateTime desc", out count, _strWhere.ToString(), fileName, " xy_kq_temp t").Tables[0];
					result.data = dt;
					result.count = count;
				}
				else
				{
					result.code = 500;
					result.msg = "数据传输错误！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0001C7CC File Offset: 0x0001A9CC
		private DataResult addActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			result.name = "新增";
			try
			{
				Guid _id = Guid.Empty;
				if (!string.IsNullOrEmpty(Utils.GetFormString("Id")))
				{
					_id = Guid.Parse(Utils.GetFormString("Id"));
					this.model_kq_temp = this.bll_kq_temp.GetModel(_id);
					result.name = "编辑";
				}
				else
				{
					this.model_kq_temp = new YuYue.Model.xy_kq_temp();
					this.model_kq_temp.Id = Guid.NewGuid();
					this.model_kq_temp.ColumnId = Utils.GetFormInt("ColumnId");
					this.model_kq_temp.ColumnPath = Utils.GetFormString("ColumnPath");
				}
				this.model_kq_temp.EventName = Utils.GetFormString("EventName");
				this.model_kq_temp.PlaceIds = Utils.GetFormString("PlaceIds");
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
				if (Utils.GetFormString("IsOpenness") == "true")
				{
					this.model_kq_temp.IsOpenness = new int?(1);
					this.model_kq_temp.LimitNumber = new int?(Utils.GetFormInt("LimitNumber"));
				}
				else
				{
					this.model_kq_temp.IsOpenness = new int?(0);
				}
				this.model_kq_temp.ActivityType = Utils.GetFormString("ActivityType");
				this.model_kq_temp.CreateUserId = new Guid(Utils.GetFormString("CreateUserId"));
				this.model_kq_temp.CreateTime = new DateTime?(DateTime.Now);
				string _week = Utils.GetFormString("WeekDays");
				if (!string.IsNullOrEmpty(_week))
				{
					this.model_kq_temp.WeekDays = _week;
				}
				tempType = this.model_kq_temp.TempType;
				num = 3;
				if (tempType.GetValueOrDefault() == num & tempType != null)
				{
					this.model_kq_temp.WeekDays = "1,2,3,4,5";
				}
				this.model_kq_temp.TempStatus = new int?(1);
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
										goto IL_5DC;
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
								IL_5DC:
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
							goto IL_70D;
						}
						goto IL_6F7;
					}
					goto IL_6F7;
					IL_70D:
					i++;
					continue;
					IL_6F7:
					result.code = 400;
					result.msg = "操作失败,活动场地不存在！";
					goto IL_70D;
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
						if (_id != Guid.Empty)
						{
							YuYue.BLL.xy_kq_temp_record xy_kq_temp_record = this.bll_kq_temp_record;
							string str = "AtteId='";
							guid = _id;
							if (xy_kq_temp_record.GetRecordCount(str + guid.ToString() + "'") > 0)
							{
								result.code = 400;
								result.msg = "操作失败,当前活动存在签到不可编辑！";
								goto IL_A96;
							}
						}
						if (_id != Guid.Empty)
						{
							this.bll_kq_temp.DeleteAll(_id);
						}
						if (!this.bll_kq_temp.Add(this.model_kq_temp))
						{
							result.code = 400;
							result.msg = "操作失败";
						}
						else
						{
							if (!string.IsNullOrEmpty(Utils.GetFormString("UserIds")))
							{
								foreach (string userId in Utils.GetFormString("UserIds").Split(new char[]
								{
									','
								}))
								{
									YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(new Guid(userId));
									if (modelUser != null)
									{
										this.AddRecord(this.model_kq_temp, userId, modelUser.Cname, modelUser.MobilePhone);
									}
								}
							}
							if (!string.IsNullOrEmpty(Utils.GetFormString("NessUser")) && Utils.GetFormString("NessUser") != "null")
							{
								DataTable dtUser = JsonConvert.DeserializeObject<DataTable>(Utils.GetFormString("NessUser"));
								foreach (object obj2 in dtUser.Rows)
								{
									DataRow dr3 = (DataRow)obj2;
									this.AddRecord(this.model_kq_temp, dr3["UserId"].ToString(), dr3["CName"].ToString(), dr3["MobilePhone"].ToString());
								}
							}
							DataTable dtRole = new YuYue.BLL.auth_Role().GetList("RoleKey='" + "LabAdmin".ToLower() + "'").Tables[0];
							if (dtRole.Rows.Count > 0)
							{
								YuYue.Model.auth_userInfo modelUser2 = new YuYue.BLL.auth_userInfo().GetModel(this.model_kq_temp.CreateUserId);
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
				IL_A96:;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0001D2E4 File Offset: 0x0001B4E4
		private void AddRecord(YuYue.Model.xy_kq_temp model_temp, string userId, string cname, string mobilePhone)
		{
			YuYue.Model.xy_kq_temp_user modelUser = new YuYue.Model.xy_kq_temp_user();
			modelUser.ColumnId = model_temp.ColumnId;
			modelUser.ColumnPath = model_temp.ColumnPath;
			modelUser.AtteId = model_temp.Id;
			modelUser.UserId = Guid.Parse(userId);
			modelUser.UserType = 2;
			modelUser.CName = cname;
			modelUser.MobilePhone = mobilePhone;
			this.bll_kq_temp_user.Add(modelUser);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0001D34C File Offset: 0x0001B54C
		private DataResult getModel(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				YuYue.BLL.xy_kq_temp xy_kq_temp = this.bll_kq_temp;
				string fileName = "top 1 *,'' UserIds,'' UserNames,'' NessUserNames\r\n                ,STUFF((SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(t.PlaceIds,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') PlaceNames\r\n                ,(SELECT tt.zd_name FROM[xy_zd_value] tt WHERE type_id = (select top 1 id from xy_zd_type where call_index = 'ActivityType') AND zd_code = t.ActivityType) ActivityName";
				string str = "Id='";
				Guid guid = _id;
				DataTable dtTemp = xy_kq_temp.GetList(fileName, str + guid.ToString() + "'", "xy_kq_temp t").Tables[0];
				if (dtTemp.Rows.Count > 0)
				{
					string _userIds = "";
					string _userNames = "";
					string __nessUserNames = "";
					YuYue.BLL.xy_kq_temp_user xy_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();
					string str2 = "AtteId='";
					guid = _id;
					DataTable dtUser = xy_kq_temp_user.GetList(str2 + guid.ToString() + "'").Tables[0];
					foreach (object obj in dtUser.Rows)
					{
						DataRow row = (DataRow)obj;
						string _userId = row["UserId"].ToString();
						string _name = row["CName"].ToString();
						if (row["UserType"].ToString() == "1" || new Guid(_userId) == Guid.Empty)
						{
							__nessUserNames = __nessUserNames + _name + ",";
						}
						else
						{
							_userIds = _userIds + _userId + ",";
							_userNames = _userNames + _name + ",";
						}
					}
					if (!string.IsNullOrEmpty(_userIds))
					{
						dtTemp.Rows[0]["UserIds"] = _userIds.TrimEnd(new char[]
						{
							','
						});
						dtTemp.Rows[0]["UserNames"] = _userNames.TrimEnd(new char[]
						{
							','
						});
					}
					if (!string.IsNullOrEmpty(__nessUserNames))
					{
						dtTemp.Rows[0]["NessUserNames"] = __nessUserNames.TrimEnd(new char[]
						{
							','
						});
					}
					result.data = dtTemp;
					result.data1 = dtUser.Select("UserType=1");
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		private DataResult deleteActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				if (!this.bll_kq_temp.DeleteAll(_id))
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

		// Token: 0x06000198 RID: 408 RVA: 0x0001D808 File Offset: 0x0001BA08
		private DataResult cancelActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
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

		// Token: 0x06000199 RID: 409 RVA: 0x0001DA90 File Offset: 0x0001BC90
		private DataResult Stat(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					string _where = " 1=1";
					if (columnId > 0)
					{
						_where = string.Format(" a.ColumnId={0} and b.ColumnId={1}", columnId, columnId);
					}
					string _order = " GROUP BY a.Id, a.Name ORDER BY count desc";
					DataTable dtTempStat = this.bll_kq_temp.GetList("COUNT(1) count,SUM(case when TempStatus=1 then 1 else 0 END) useNum,SUM(case when TempStatus=2 then 1 else 0 END) cancelNum", _where, "xy_kq_temp a LEFT JOIN xy_place b ON charindex(CAST(b.Id as nvarchar(80)), a.PlaceIds) > 0").Tables[0];
					DataTable dtPlaceStat = this.bll_kq_temp.GetList("a.Id,a.Name,COUNT(1) count,SUM(case when TempStatus=1 then 1 else 0 END) useNum,SUM(case when TempStatus=2 then 1 else 0 END) cancelNum", _where + _order, "xy_place a LEFT JOIN xy_kq_temp b ON charindex(CAST(a.Id as nvarchar(80)), PlaceIds) > 0 ").Tables[0];
					result.data = dtTempStat;
					result.data1 = dtPlaceStat;
				}
				else
				{
					result.code = 500;
					result.msg = "数据传输错误！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0001DBB0 File Offset: 0x0001BDB0
		private DataResult getPlaceList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					string _where = " CategoryCode=99";
					if (columnId > 0)
					{
						_where = _where + " and ColumnId=" + columnId.ToString();
					}
					string fileName = "*";
					DataTable dt = new YuYue.BLL.xy_place().GetAllList(fileName, _where + " order by SortID").Tables[0];
					result.data = dt;
				}
				else
				{
					result.code = 500;
					result.msg = "数据传输错误！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0001DC98 File Offset: 0x0001BE98
		private DataResult getUserList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					string _where = "";
					if (columnId > 0)
					{
						_where = " ColumnId=" + columnId.ToString();
					}
					YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
					DataSet ds = new YuYue.BLL.xy_kq_temp().GetList("*", _where, "auth_userInfo TT");
					result.data = ds.Tables[0];
					result.count = ds.Tables[0].Rows.Count;
				}
				else
				{
					result.code = 500;
					result.msg = "数据传输错误！";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001DD9C File Offset: 0x0001BF9C
		private DataResult getzd_value_activity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				StringBuilder _strWhere = new StringBuilder("type_id=(select top 1 id from xy_zd_type where call_index='ActivityType')");
				YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
				DataSet ds = new YuYue.BLL.xy_kq_temp().GetList("zd_code as value,zd_name as label", _strWhere.ToString(), "[xy_zd_value] TT");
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

		// Token: 0x0600019D RID: 413 RVA: 0x0001DE58 File Offset: 0x0001C058
		public void WriteSysLog(string actionName, string remark, int stausCode)
		{
			try
			{
				HttpContext context = HttpContext.Current;
				string _domain = context.Request.Url.Authority.ToLower();
				YuYue.Model.sys_config modelConfig = new YuYue.BLL.sys_config().GetModelByDomain(_domain);
				YuYue.Model.auth_userInfo userInfo = new YuYue.BLL.auth_userInfo().GetModel(Utils.GetGuid("userId", Guid.Empty));
				if (modelConfig != null && modelConfig.IsEnabled == 1 && userInfo != null)
				{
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
					model.ColumnId = modelConfig.ColumnId;
					model.ColumnPath = modelConfig.ColumnPath;
					bll.Add(model);
				}
				else
				{
					stausCode = 400;
					remark = "系统配置或用户不存在！";
					ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
					_log.Info(string.Format("写入日志方法发生错误:WriteSysLog({0},{1},{2});", actionName, remark, stausCode));
				}
			}
			catch
			{
				ILog _log2 = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
				_log2.Info(string.Format("写入日志方法发生错误:WriteSysLog({0},{1},{2});", actionName, remark, stausCode));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000063 RID: 99
		private YuYue.Model.xy_kq_temp model_kq_temp = new YuYue.Model.xy_kq_temp();

		// Token: 0x04000064 RID: 100
		private YuYue.BLL.xy_kq_temp bll_kq_temp = new YuYue.BLL.xy_kq_temp();

		// Token: 0x04000065 RID: 101
		private YuYue.BLL.xy_kq_temp_user bll_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();

		// Token: 0x04000066 RID: 102
		private YuYue.BLL.xy_kq_temp_record bll_kq_temp_record = new YuYue.BLL.xy_kq_temp_record();
	}
}
