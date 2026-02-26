using System;
using System.Data;
using System.Reflection;
using System.Text;
using System.Web;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api.mini
{
	// Token: 0x02000032 RID: 50
	public class rebootrule : IHttpHandler
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x00023658 File Offset: 0x00021858
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _ModuleName = "小程序开关机管理-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getList"))
			{
				if (!(_action == "add"))
				{
					if (!(_action == "getModel"))
					{
						if (_action == "delete")
						{
							result = this.delete(context);
							result.name = "删除";
						}
					}
					else
					{
						result = this.getModel(context);
						result.name = "获取对象";
					}
				}
				else
				{
					result = this.add(context);
				}
			}
			else
			{
				result = this.getList(context);
				result.name = "获取列表";
			}
			this.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00023754 File Offset: 0x00021954
		private DataResult getList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _type = Utils.GetQueryString("type");
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					StringBuilder _strWhere = new StringBuilder(" 1=1 ");
					if (columnId > 0)
					{
						_strWhere.Append(" and ColumnId = " + columnId.ToString());
					}
					if (!string.IsNullOrEmpty(_type))
					{
						_strWhere.Append(" and type =" + _type);
					}
					string _table = "( select Id,ColumnId,RuleName,Ids,LastEditTime,'' RangeName,0 type,BeginTime,EndTime FROM\r\n                    (SELECT distinct a.*,CONVERT(char(10), BootTime, 8) BeginTime,CONVERT(char(10), OffTime, 8) EndTime FROM xy_reboot_rule a left JOIN xy_reboot_time b ON a.Id=b.RuleId) t1\r\n                    union \r\n                    select Id,ColumnId,RuleName,Ids,LastEditTime,'' RangeName,1 type,CONVERT(char(10), BeginDate, 8) BeginTime,CONVERT(char(10), EndDate, 8) EndTime from xy_reboot_once) T";
					int count;
					DataTable dt = this.bll_reboot_rule.GetListPage(_limit, _page, "LastEditTime desc", out count, _strWhere.ToString(), "T.*", _table).Tables[0];
					foreach (object obj in dt.Rows)
					{
						DataRow row = (DataRow)obj;
						string _rangeName = "";
						string _jsonDate = row["ids"].ToString();
						if (_jsonDate == "{0}")
						{
							_rangeName = "全体";
						}
						else
						{
							JObject JsonObject = (JObject)JsonConvert.DeserializeObject(_jsonDate);
							if (JsonObject.Property("99") != null && JsonObject["99"].ToString() != "")
							{
								string Ids = JsonObject["99"].ToString().Replace("|", "','");
								DataTable dtPlace = new YuYue.BLL.xy_place().GetList("Id IN ('" + Ids + "')").Tables[0];
								foreach (object obj2 in dtPlace.Rows)
								{
									DataRow item = (DataRow)obj2;
									string str = _rangeName;
									object obj3 = item["Name"];
									_rangeName = str + ((obj3 != null) ? obj3.ToString() : null) + ",";
								}
								_rangeName = _rangeName.TrimEnd(new char[]
								{
									','
								});
							}
						}
						row.SetField("RangeName", _rangeName);
					}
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

		// Token: 0x060001D2 RID: 466 RVA: 0x00023A60 File Offset: 0x00021C60
		private DataResult add(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			result.name = "新增";
			try
			{
				Guid _id = Guid.Empty;
				if (Utils.GetFormString("Id") != "")
				{
					_id = new Guid(Utils.GetFormString("Id"));
					result.name = "编辑";
				}
				int _columnId = Utils.GetFormInt("ColumnId");
				string _columnPath = Utils.GetFormString("ColumnPath");
				string _placeids = Utils.GetFormString("PlaceIds");
				string _ids = "{\"99\":\"" + _placeids.Replace(",", "|") + "\"}";
				string a = Utils.GetFormString("IsLinShi");
				if (Utils.GetFormString("IsLinShi") == "true")
				{
					this.model_reboot_once = new YuYue.Model.xy_reboot_once();
					this.model_reboot_once.id = Guid.NewGuid();
					this.model_reboot_once.ColumnID = new int?(_columnId);
					this.model_reboot_once.ColumnPath = _columnPath;
					this.model_reboot_once.RuleName = Utils.GetFormString("RuleName");
					this.model_reboot_once.Ids = _ids;
					this.model_reboot_once.LastEditTime = new DateTime?(DateTime.Now);
					this.model_reboot_once.LastEditor = new Guid(Utils.GetFormString("UserId"));
					this.model_reboot_once.OnceType = new int?(1);
					this.model_reboot_once.BeginDate = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate") + " " + Utils.GetFormString("StaTime")));
					this.model_reboot_once.EndDate = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate") + " " + Utils.GetFormString("EndTime")));
					YuYue.BLL.xy_reboot_once xy_reboot_once = this.bll_reboot_once;
					string[] array = new string[7];
					array[0] = "Id!='";
					int num = 1;
					Guid guid = _id;
					array[num] = guid.ToString();
					array[2] = "' and ColumnId=";
					array[3] = this.model_reboot_once.ColumnID.ToString();
					array[4] = " and RuleName='";
					array[5] = this.model_reboot_once.RuleName;
					array[6] = "'";
					if (xy_reboot_once.GetRecordCount(string.Concat(array)) > 0)
					{
						result.code = 400;
						result.msg = "操作失败,规则名称已存在！";
					}
					else
					{
						if (_id != Guid.Empty)
						{
							this.bll_reboot_rule.DeleteAll(_id);
						}
						if (!this.bll_reboot_once.Add(this.model_reboot_once))
						{
							result.code = 400;
							result.msg = "操作失败";
						}
						else
						{
							result.data = this.GetSeriaNO(this.model_reboot_once.Ids);
							DateTime date = Convert.ToDateTime(this.model_reboot_once.BeginDate.Value.ToString("yyyy-MM-dd"));
							while (date <= Convert.ToDateTime(this.model_reboot_once.EndDate.Value.ToString("yyyy-MM-dd")))
							{
								this.model_reboot_time = new YuYue.Model.xy_reboot_time();
								this.model_reboot_time.RuleId = this.model_reboot_once.id;
								this.model_reboot_time.WeekId = new int?((Convert.ToInt32(date.DayOfWeek) == 0) ? 7 : Convert.ToInt32(date.DayOfWeek));
								this.model_reboot_time.BootTime = new DateTime?(Convert.ToDateTime(date.ToString("yyyy-MM-dd " + Utils.GetFormString("StaTime"))));
								this.model_reboot_time.OffTime = new DateTime?(Convert.ToDateTime(date.ToString("yyyy-MM-dd " + Utils.GetFormString("EndTime"))));
								this.bll_reboot_time.Add(this.model_reboot_time);
								date = date.AddDays(1.0);
							}
						}
					}
				}
				else
				{
					this.model_reboot_rule = new YuYue.Model.xy_reboot_rule();
					this.model_reboot_rule.Id = Guid.NewGuid();
					this.model_reboot_rule.ColumnId = new int?(_columnId);
					this.model_reboot_rule.ColumnPath = _columnPath;
					this.model_reboot_rule.RuleName = Utils.GetFormString("RuleName");
					this.model_reboot_rule.Ids = _ids;
					this.model_reboot_rule.LastEditTime = new DateTime?(DateTime.Now);
					this.model_reboot_rule.LastEditor = new Guid(Utils.GetFormString("UserId"));
					YuYue.BLL.xy_reboot_rule xy_reboot_rule = this.bll_reboot_rule;
					string[] array2 = new string[7];
					array2[0] = "Id!='";
					int num2 = 1;
					Guid guid = _id;
					array2[num2] = guid.ToString();
					array2[2] = "' and ColumnId=";
					array2[3] = this.model_reboot_rule.ColumnId.ToString();
					array2[4] = " and RuleName='";
					array2[5] = this.model_reboot_rule.RuleName;
					array2[6] = "'";
					if (xy_reboot_rule.GetRecordCount(string.Concat(array2)) > 0)
					{
						result.code = 400;
						result.msg = "操作失败,规则名称已存在！";
					}
					else
					{
						if (_id != Guid.Empty)
						{
							this.bll_reboot_rule.DeleteAll(_id);
						}
						if (!this.bll_reboot_rule.Add(this.model_reboot_rule))
						{
							result.code = 400;
							result.msg = "操作失败";
						}
						else
						{
							result.data = this.GetSeriaNO(this.model_reboot_rule.Ids);
							foreach (string week in Utils.GetFormString("WeekDays").TrimEnd(new char[]
							{
								','
							}).Split(new char[]
							{
								','
							}))
							{
								this.model_reboot_time = new YuYue.Model.xy_reboot_time();
								this.model_reboot_time.RuleId = this.model_reboot_rule.Id;
								string a2 = Utils.GetFormString("WeekDays").TrimEnd(new char[]
								{
									','
								});
								this.model_reboot_time.WeekId = new int?(Convert.ToInt32(week));
								this.model_reboot_time.BootTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaTime")));
								this.model_reboot_time.OffTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndTime")));
								this.bll_reboot_time.Add(this.model_reboot_time);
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

		// Token: 0x060001D3 RID: 467 RVA: 0x00024118 File Offset: 0x00022318
		private DataResult getModel(HttpContext context)
		{
			DataResult result = new DataResult();
			rebootrule.RebootRule rule = new rebootrule.RebootRule();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				this.model_reboot_once = this.bll_reboot_once.GetModel(_id);
				this.model_reboot_rule = this.bll_reboot_rule.GetModel(_id);
				if (this.model_reboot_once != null)
				{
					rule.Id = this.model_reboot_once.id;
					rule.ColumnId = this.model_reboot_once.ColumnID.Value;
					rule.ColumnPath = this.model_reboot_once.ColumnPath;
					rule.RuleName = this.model_reboot_once.RuleName;
					rule.PlaceIds = this.model_reboot_once.Ids;
					rule.StaDate = this.model_reboot_once.BeginDate.Value.ToString("yyyy-MM-dd");
					rule.EndDate = this.model_reboot_once.EndDate.Value.ToString("yyyy-MM-dd");
					rule.StaTime = this.model_reboot_once.BeginDate.Value.ToString("HH:mm");
					rule.EndTime = this.model_reboot_once.EndDate.Value.ToString("HH:mm");
					rule.IsLinShi = true;
				}
				if (this.model_reboot_rule != null)
				{
					rule.Id = this.model_reboot_rule.Id;
					rule.ColumnId = this.model_reboot_rule.ColumnId.Value;
					rule.ColumnPath = this.model_reboot_rule.ColumnPath;
					rule.RuleName = this.model_reboot_rule.RuleName;
					rule.PlaceIds = this.model_reboot_rule.Ids;
					rule.StaDate = "";
					rule.EndDate = "";
					DataTable dtTimes = this.bll_reboot_time.GetList("RuleId='" + this.model_reboot_rule.Id.ToString() + "'").Tables[0];
					if (dtTimes.Rows.Count > 0)
					{
						if (!string.IsNullOrEmpty(dtTimes.Rows[0]["BootTime"].ToString()))
						{
							rule.StaTime = Convert.ToDateTime(dtTimes.Rows[0]["BootTime"].ToString()).ToString("HH:mm");
						}
						if (!string.IsNullOrEmpty(dtTimes.Rows[0]["OffTime"].ToString()))
						{
							rule.EndTime = Convert.ToDateTime(dtTimes.Rows[0]["OffTime"].ToString()).ToString("HH:mm");
						}
						foreach (object obj in dtTimes.Rows)
						{
							DataRow item = (DataRow)obj;
							rebootrule.RebootRule rebootRule = rule;
							rebootRule.WeekDays = rebootRule.WeekDays + item["WeekId"].ToString() + ",";
						}
						rule.WeekDays = rule.WeekDays.TrimEnd(new char[]
						{
							','
						});
						rule.IsLinShi = false;
					}
				}
				if (!string.IsNullOrEmpty(rule.PlaceIds))
				{
					JObject JsonObject = (JObject)JsonConvert.DeserializeObject(rule.PlaceIds);
					if (JsonObject.Property("99") != null && JsonObject["99"].ToString() != "")
					{
						string Ids = JsonObject["99"].ToString().Replace("|", "','");
						DataTable dtPlace = new YuYue.BLL.xy_place().GetList("Id IN ('" + Ids + "')").Tables[0];
						foreach (object obj2 in dtPlace.Rows)
						{
							DataRow item2 = (DataRow)obj2;
							rebootrule.RebootRule rebootRule2 = rule;
							string placeNames = rebootRule2.PlaceNames;
							object obj3 = item2["Name"];
							rebootRule2.PlaceNames = placeNames + ((obj3 != null) ? obj3.ToString() : null) + ",";
						}
						rule.PlaceIds = JsonObject["99"].ToString().Replace("|", ",");
						rule.PlaceNames = rule.PlaceNames.TrimEnd(new char[]
						{
							','
						});
					}
				}
				result.data = rule;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0002465C File Offset: 0x0002285C
		private DataResult delete(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetQueryString("id");
				if (!this.bll_reboot_rule.DeleteAll(new Guid(_id)))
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

		// Token: 0x060001D5 RID: 469 RVA: 0x000246F0 File Offset: 0x000228F0
		protected string GetSeriaNO(string ids)
		{
			string seriaNO = string.Empty;
			string id = string.Empty;
			string _where = "1=2";
			JObject JsonObject = (JObject)JsonConvert.DeserializeObject(ids);
			if (JsonObject.Property("99") != null && JsonObject["99"].ToString() != "")
			{
				id = JsonObject["99"].ToString().Replace("|", "','");
				_where = "PlaceId in ('" + id + "')";
			}
			DataTable dtClassBrands = new YuYue.BLL.xy_classbrands().GetList(_where).Tables[0];
			foreach (object obj in dtClassBrands.Rows)
			{
				DataRow item = (DataRow)obj;
				string str = seriaNO;
				object obj2 = item["SeriaNO"];
				seriaNO = str + ((obj2 != null) ? obj2.ToString() : null) + "|";
			}
			if (seriaNO.Length > 0)
			{
				seriaNO = seriaNO.Substring(0, seriaNO.Length - 1);
			}
			return seriaNO;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00024820 File Offset: 0x00022A20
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006C RID: 108
		private YuYue.Model.xy_reboot_rule model_reboot_rule = new YuYue.Model.xy_reboot_rule();

		// Token: 0x0400006D RID: 109
		private YuYue.BLL.xy_reboot_rule bll_reboot_rule = new YuYue.BLL.xy_reboot_rule();

		// Token: 0x0400006E RID: 110
		private YuYue.Model.xy_reboot_once model_reboot_once = new YuYue.Model.xy_reboot_once();

		// Token: 0x0400006F RID: 111
		private YuYue.BLL.xy_reboot_once bll_reboot_once = new YuYue.BLL.xy_reboot_once();

		// Token: 0x04000070 RID: 112
		private YuYue.Model.xy_reboot_time model_reboot_time = new YuYue.Model.xy_reboot_time();

		// Token: 0x04000071 RID: 113
		private YuYue.BLL.xy_reboot_time bll_reboot_time = new YuYue.BLL.xy_reboot_time();

		// Token: 0x02000046 RID: 70
		public class RebootRule
		{
			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600025B RID: 603 RVA: 0x000255D0 File Offset: 0x000237D0
			// (set) Token: 0x0600025C RID: 604 RVA: 0x000255D8 File Offset: 0x000237D8
			public Guid Id { get; set; }

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600025D RID: 605 RVA: 0x000255E1 File Offset: 0x000237E1
			// (set) Token: 0x0600025E RID: 606 RVA: 0x000255E9 File Offset: 0x000237E9
			public int ColumnId { get; set; }

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600025F RID: 607 RVA: 0x000255F2 File Offset: 0x000237F2
			// (set) Token: 0x06000260 RID: 608 RVA: 0x000255FA File Offset: 0x000237FA
			public string ColumnPath { get; set; }

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000261 RID: 609 RVA: 0x00025603 File Offset: 0x00023803
			// (set) Token: 0x06000262 RID: 610 RVA: 0x0002560B File Offset: 0x0002380B
			public string RuleName { get; set; }

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000263 RID: 611 RVA: 0x00025614 File Offset: 0x00023814
			// (set) Token: 0x06000264 RID: 612 RVA: 0x0002561C File Offset: 0x0002381C
			public string PlaceIds { get; set; }

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000265 RID: 613 RVA: 0x00025625 File Offset: 0x00023825
			// (set) Token: 0x06000266 RID: 614 RVA: 0x0002562D File Offset: 0x0002382D
			public string PlaceNames { get; set; }

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000267 RID: 615 RVA: 0x00025636 File Offset: 0x00023836
			// (set) Token: 0x06000268 RID: 616 RVA: 0x0002563E File Offset: 0x0002383E
			public string StaDate { get; set; }

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000269 RID: 617 RVA: 0x00025647 File Offset: 0x00023847
			// (set) Token: 0x0600026A RID: 618 RVA: 0x0002564F File Offset: 0x0002384F
			public string EndDate { get; set; }

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600026B RID: 619 RVA: 0x00025658 File Offset: 0x00023858
			// (set) Token: 0x0600026C RID: 620 RVA: 0x00025660 File Offset: 0x00023860
			public string StaTime { get; set; }

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600026D RID: 621 RVA: 0x00025669 File Offset: 0x00023869
			// (set) Token: 0x0600026E RID: 622 RVA: 0x00025671 File Offset: 0x00023871
			public string EndTime { get; set; }

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x0600026F RID: 623 RVA: 0x0002567A File Offset: 0x0002387A
			// (set) Token: 0x06000270 RID: 624 RVA: 0x00025682 File Offset: 0x00023882
			public string WeekDays { get; set; }

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000271 RID: 625 RVA: 0x0002568B File Offset: 0x0002388B
			// (set) Token: 0x06000272 RID: 626 RVA: 0x00025693 File Offset: 0x00023893
			public bool IsLinShi { get; set; }
		}
	}
}
