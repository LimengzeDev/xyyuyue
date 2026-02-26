using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000016 RID: 22
	public class xy_reboot_rule : AuthBaseHandler
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x0000BF2C File Offset: 0x0000A12C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getList"))
			{
				if (!(_action == "add"))
				{
					if (!(_action == "getModel"))
					{
						if (_action == "delete")
						{
							result = this.delete();
							result.name = "开关机管理-删除";
						}
					}
					else
					{
						result = this.getModel();
						result.name = "开关机管理-获取详细信息";
					}
				}
				else
				{
					result = this.add();
				}
			}
			else
			{
				result = this.getList();
				result.name = "开关机管理-获取列表";
			}
			base.WriteSysLog(result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000C018 File Offset: 0x0000A218
		private DataResult getList()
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
				_strWhere = new StringBuilder(" ColumnId=" + base.ColumnId.ToString());
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and RuleName like '%" + _name + "%'");
				}
				string _table = "(select Id, ColumnID, ColumnPath, RuleName, Ids, CONVERT(nvarchar(100), BeginDate, 23) as BeginDate, CONVERT(nvarchar(100), EndDate, 23) EndDate, LastEditTime,'' RangeName,'是'IsOnce from xy_reboot_once union\r\n                  select Id, ColumnID, ColumnPath, RuleName, Ids, '' BeginDate, '' EndDate, LastEditTime,'' RangeName,'否'IsOnce from xy_reboot_rule) T";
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
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		private DataResult add()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			result.name = "开关机管理-新增";
			try
			{
				Guid _id = Guid.Empty;
				if (Utils.GetFormString("Id") != "")
				{
					_id = new Guid(Utils.GetFormString("Id"));
					result.name = "开关机管理-编辑";
				}
				string _placeids = Utils.GetFormString("placeids");
				string _ids = "{\"99\":\"" + _placeids.Replace(",", "|") + "\"}";
				if (Utils.GetFormString("IsLinShi") == "on")
				{
					this.model_reboot_once = new YuYue.Model.xy_reboot_once();
					this.model_reboot_once.id = Guid.NewGuid();
					this.model_reboot_once.ColumnID = new int?(base.ColumnId);
					this.model_reboot_once.ColumnPath = base.ColumnPath;
					this.model_reboot_once.RuleName = Utils.GetFormString("RuleName");
					this.model_reboot_once.Ids = _ids;
					this.model_reboot_once.LastEditTime = new DateTime?(DateTime.Now);
					this.model_reboot_once.LastEditor = base.UserId;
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
							result.data1 = this.GetSeriaNO(this.model_reboot_once.Ids);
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
					this.model_reboot_rule.ColumnId = new int?(base.ColumnId);
					this.model_reboot_rule.ColumnPath = base.ColumnPath;
					this.model_reboot_rule.Id = Guid.NewGuid();
					this.model_reboot_rule.RuleName = Utils.GetFormString("RuleName");
					this.model_reboot_rule.Ids = _ids;
					this.model_reboot_rule.ColumnId = new int?(base.ColumnId);
					this.model_reboot_rule.ColumnPath = base.ColumnPath;
					this.model_reboot_rule.LastEditTime = new DateTime?(DateTime.Now);
					this.model_reboot_rule.LastEditor = base.UserId;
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
							result.data1 = this.GetSeriaNO(this.model_reboot_rule.Ids);
							foreach (string week in Utils.GetFormString("hidWeeks").TrimEnd(new char[]
							{
								','
							}).Split(new char[]
							{
								','
							}))
							{
								this.model_reboot_time = new YuYue.Model.xy_reboot_time();
								this.model_reboot_time.RuleId = this.model_reboot_rule.Id;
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

		// Token: 0x060000B7 RID: 183 RVA: 0x0000C9A0 File Offset: 0x0000ABA0
		private DataResult getModel()
		{
			DataResult result = new DataResult();
			YuYue.Web.view.yuyue.ajax.xy_reboot_rule.RebootRule rule = new YuYue.Web.view.yuyue.ajax.xy_reboot_rule.RebootRule();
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
					rule.RuleName = this.model_reboot_once.RuleName;
					rule.Ids = this.model_reboot_once.Ids;
					rule.StaDate = this.model_reboot_once.BeginDate.Value.ToString("yyyy-MM-dd");
					rule.EndDate = this.model_reboot_once.EndDate.Value.ToString("yyyy-MM-dd");
					rule.StaTime = this.model_reboot_once.BeginDate.Value.ToString("HH:mm:ss");
					rule.EndTime = this.model_reboot_once.EndDate.Value.ToString("HH:mm:ss");
					rule.IsOnce = true;
				}
				if (this.model_reboot_rule != null)
				{
					rule.Id = this.model_reboot_rule.Id;
					rule.RuleName = this.model_reboot_rule.RuleName;
					rule.Ids = this.model_reboot_rule.Ids;
					rule.StaDate = DateTime.Now.ToString("yyyy-MM-dd");
					rule.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
					rule.StaTime = "07:00:00";
					rule.EndTime = "17:30:00";
					DataTable dtTimes = this.bll_reboot_time.GetList("RuleId='" + this.model_reboot_rule.Id.ToString() + "'").Tables[0];
					if (dtTimes.Rows.Count > 0)
					{
						if (!string.IsNullOrEmpty(dtTimes.Rows[0]["BootTime"].ToString()))
						{
							rule.StaTime = Convert.ToDateTime(dtTimes.Rows[0]["BootTime"].ToString()).ToString("HH:mm:ss");
						}
						if (!string.IsNullOrEmpty(dtTimes.Rows[0]["OffTime"].ToString()))
						{
							rule.EndTime = Convert.ToDateTime(dtTimes.Rows[0]["OffTime"].ToString()).ToString("HH:mm:ss");
						}
						foreach (object obj in dtTimes.Rows)
						{
							DataRow item = (DataRow)obj;
							YuYue.Web.view.yuyue.ajax.xy_reboot_rule.RebootRule rebootRule = rule;
							rebootRule.WeekDays = rebootRule.WeekDays + item["WeekId"].ToString() + ",";
						}
						rule.WeekDays = rule.WeekDays.TrimEnd(new char[]
						{
							','
						});
						rule.IsOnce = false;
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

		// Token: 0x060000B8 RID: 184 RVA: 0x0000CD5C File Offset: 0x0000AF5C
		private DataResult delete()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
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

		// Token: 0x060000B9 RID: 185 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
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

		// Token: 0x0400004B RID: 75
		private YuYue.Model.xy_kq_temp model_kq_temp = new YuYue.Model.xy_kq_temp();

		// Token: 0x0400004C RID: 76
		private YuYue.BLL.xy_kq_temp bll_kq_temp = new YuYue.BLL.xy_kq_temp();

		// Token: 0x0400004D RID: 77
		private YuYue.BLL.xy_kq_temp_user bll_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();

		// Token: 0x0400004E RID: 78
		private YuYue.BLL.xy_kq_temp_record bll_kq_temp_record = new YuYue.BLL.xy_kq_temp_record();

		// Token: 0x0400004F RID: 79
		private YuYue.Model.xy_reboot_rule model_reboot_rule = new YuYue.Model.xy_reboot_rule();

		// Token: 0x04000050 RID: 80
		private YuYue.BLL.xy_reboot_rule bll_reboot_rule = new YuYue.BLL.xy_reboot_rule();

		// Token: 0x04000051 RID: 81
		private YuYue.Model.xy_reboot_once model_reboot_once = new YuYue.Model.xy_reboot_once();

		// Token: 0x04000052 RID: 82
		private YuYue.BLL.xy_reboot_once bll_reboot_once = new YuYue.BLL.xy_reboot_once();

		// Token: 0x04000053 RID: 83
		private YuYue.Model.xy_reboot_time model_reboot_time = new YuYue.Model.xy_reboot_time();

		// Token: 0x04000054 RID: 84
		private YuYue.BLL.xy_reboot_time bll_reboot_time = new YuYue.BLL.xy_reboot_time();

		// Token: 0x02000038 RID: 56
		public class RebootRule
		{
			// Token: 0x1700004E RID: 78
			// (get) Token: 0x060001F0 RID: 496 RVA: 0x00025197 File Offset: 0x00023397
			// (set) Token: 0x060001F1 RID: 497 RVA: 0x0002519F File Offset: 0x0002339F
			public Guid Id { get; set; }

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x000251A8 File Offset: 0x000233A8
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x000251B0 File Offset: 0x000233B0
			public string RuleName { get; set; }

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060001F4 RID: 500 RVA: 0x000251B9 File Offset: 0x000233B9
			// (set) Token: 0x060001F5 RID: 501 RVA: 0x000251C1 File Offset: 0x000233C1
			public string Ids { get; set; }

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060001F6 RID: 502 RVA: 0x000251CA File Offset: 0x000233CA
			// (set) Token: 0x060001F7 RID: 503 RVA: 0x000251D2 File Offset: 0x000233D2
			public string StaDate { get; set; }

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060001F8 RID: 504 RVA: 0x000251DB File Offset: 0x000233DB
			// (set) Token: 0x060001F9 RID: 505 RVA: 0x000251E3 File Offset: 0x000233E3
			public string EndDate { get; set; }

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060001FA RID: 506 RVA: 0x000251EC File Offset: 0x000233EC
			// (set) Token: 0x060001FB RID: 507 RVA: 0x000251F4 File Offset: 0x000233F4
			public string StaTime { get; set; }

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060001FC RID: 508 RVA: 0x000251FD File Offset: 0x000233FD
			// (set) Token: 0x060001FD RID: 509 RVA: 0x00025205 File Offset: 0x00023405
			public string EndTime { get; set; }

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060001FE RID: 510 RVA: 0x0002520E File Offset: 0x0002340E
			// (set) Token: 0x060001FF RID: 511 RVA: 0x00025216 File Offset: 0x00023416
			public string WeekDays { get; set; }

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x06000200 RID: 512 RVA: 0x0002521F File Offset: 0x0002341F
			// (set) Token: 0x06000201 RID: 513 RVA: 0x00025227 File Offset: 0x00023427
			public bool IsOnce { get; set; }
		}
	}
}
