using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000018 RID: 24
	public class xy_welcome : AuthBaseHandler
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "场地接口";
			string _ModuleName = "模式发布-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 2385333886U)
			{
				if (num <= 203939515U)
				{
					if (num != 48080564U)
					{
						if (num == 203939515U)
						{
							if (_action == "addEmergent")
							{
								result = this.addEmergent(context);
								result.name = "新增紧急模式";
							}
						}
					}
					else if (_action == "getModel")
					{
						result = this.getModel(context);
						result.name = "获取模式对象";
					}
				}
				else if (num != 220217656U)
				{
					if (num != 427923293U)
					{
						if (num == 2385333886U)
						{
							if (_action == "deleteWelcome")
							{
								result = this.deleteWelcome(context);
								result.name = "删除模式列表";
							}
						}
					}
					else if (_action == "getWelcome")
					{
						result = this.getWelcome(context);
						result.name = "获取模式列表";
					}
				}
				else if (_action == "editPublicity")
				{
					result = this.editPublicity(context);
					result.name = "编辑宣传模式";
				}
			}
			else if (num <= 2767184009U)
			{
				if (num != 2435897019U)
				{
					if (num == 2767184009U)
					{
						if (_action == "republishWelcome")
						{
							result = this.republishWelcome(context);
							result.name = "再次发布模式";
						}
					}
				}
				else if (_action == "addPublicity")
				{
					result = this.addPublicity(context);
					result.name = "新增宣传模式";
				}
			}
			else if (num != 2999547815U)
			{
				if (num != 3093484122U)
				{
					if (num == 3212106288U)
					{
						if (_action == "addWelcome")
						{
							result = this.addWelcome(context);
							result.name = "新增欢迎模式";
						}
					}
				}
				else if (_action == "editEmergent")
				{
					result = this.editEmergent(context);
					result.name = "编辑紧急模式";
				}
			}
			else if (_action == "editWelcome")
			{
				result = this.editWelcome(context);
				result.name = "编辑欢迎模式列表";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000D994 File Offset: 0x0000BB94
		private DataResultMore getWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string type = Utils.GetQueryString("type");
				string _where = "1=1";
				_where = _where + " and ColumnId='" + base.ColumnId.ToString() + "'";
				if (!string.IsNullOrEmpty(type))
				{
					_where = _where + " and type='" + type + "'";
				}
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "a.EndTime  desc,a.StarTime DESC", out count, _where, "a.*,case a.SendType WHEN 0 THEN '全部' WHEN 99 THEN CASE a.Ids WHEN '0' THEN '全体科普牌' ELSE '科普牌：'+ STUFF(( SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') end  END as Name,'' as ShowTime,'' as Countdown,'0' as sum,'0' as Online,'0' as Onoff,'' as publicity ", "xy_welcome_message a").Tables[0];
				foreach (object obj in dt.Rows)
				{
					DataRow row = (DataRow)obj;
					row.SetField("ShowTime", this.checkTime(Convert.ToDateTime(row["EndTime"]) - Convert.ToDateTime(row["StarTime"])));
					row.SetField("Countdown", (Convert.ToDateTime(row["EndTime"]) - DateTime.Now).TotalSeconds.ToString());
					if (!string.IsNullOrEmpty(row["Ids"].ToString()) && row["Ids"].ToString() != "0")
					{
						DataTable dtBrands = new YuYue.BLL.xy_classbrands().GetList(0, "PlaceId in ('" + row["Ids"].ToString().Replace(",", "','") + "')", "Name").Tables[0];
						row.SetField("sum", dtBrands.Rows.Count.ToString());
						row.SetField("Onoff", dtBrands.Select("IsOnline<>1").Length.ToString());
						row.SetField("Online", dtBrands.Rows.Count - dtBrands.Select("IsOnline=0").Length);
					}
					if (row["Type"].ToString() == "2")
					{
						if (row["MessageContent"].ToString().IndexOf("hengban") >= 0)
						{
							row.SetField("publicity", "img");
						}
						else
						{
							row.SetField("publicity", "video");
						}
					}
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

		// Token: 0x060000C5 RID: 197 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		private DataResult addWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_message = new YuYue.Model.xy_welcome_message();
				string _content = Utils.GetFormString("MessageContent");
				_content = _content.Replace(" ", "&nbsp;");
				_content = _content.Replace("\r\n", "<br/>");
				_content = _content.Replace("\n", "<br/>");
				this.model_message.Id = Guid.NewGuid();
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				this.model_message.Type = new int?(1);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("placeids");
				this.model_message.ColumnId = new int?(base.ColumnId);
				this.model_message.ColumnPath = base.ColumnPath;
				this.model_message.IsEnable = new int?(1);
				if (!this.bll_message.Add(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000DEA0 File Offset: 0x0000C0A0
		private DataResult addEmergent(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_message = new YuYue.Model.xy_welcome_message();
				string _content = Utils.GetFormString("MessageContent");
				_content = "<h1 style='text-align: center;line-height: 110px;font-size: 60px;font-family: MicrosoftYaHei;margin: 80px 100px 30px 100px;font-weight: 400;letter-spacing: 5px;color: #fff100;'>" + StringHelper.FilterIllegalWords(_content) + "</h1>";
				this.model_message.Id = Guid.NewGuid();
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				this.model_message.Type = new int?(0);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("placeids");
				this.model_message.ColumnId = new int?(base.ColumnId);
				this.model_message.ColumnPath = base.ColumnPath;
				this.model_message.IsEnable = new int?(1);
				if (!this.bll_message.Add(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000E060 File Offset: 0x0000C260
		private DataResult addPublicity(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_message = new YuYue.Model.xy_welcome_message();
				string _videoPath = Utils.GetFormString("hidPaths");
				string _content;
				if (!string.IsNullOrEmpty(_videoPath))
				{
					_content = "{\"video\":\"" + _videoPath + "\"}";
				}
				else
				{
					string _H = Utils.GetFormString("hidImgPaths_H");
					string _V = Utils.GetFormString("hidImgPaths_V");
					string hengban = "{\"hengban\":[\"";
					string shuban = "\"shuban\":[\"";
					if (!string.IsNullOrEmpty(_H))
					{
						_H = _H.Substring(0, _H.Length - 1);
					}
					if (!string.IsNullOrEmpty(_V))
					{
						_V = _V.Substring(0, _V.Length - 1);
					}
					hengban += _H;
					hengban += "\"],";
					shuban += _V;
					shuban += "\"]}";
					_content = hengban.ToString() + shuban.ToString();
				}
				this.model_message.Id = Guid.NewGuid();
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				this.model_message.Type = new int?(2);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("placeids");
				this.model_message.ColumnId = new int?(base.ColumnId);
				this.model_message.ColumnPath = base.ColumnPath;
				this.model_message.IsEnable = new int?(1);
				if (!this.bll_message.Add(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000E2CC File Offset: 0x0000C4CC
		private DataResult editWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.model_message = this.bll_message.GetModel(_id);
				string _content = Utils.GetFormString("MessageContent");
				_content = _content.Replace(" ", "&nbsp;");
				_content = _content.Replace("\r\n", "<br/>");
				_content = _content.Replace("\n", "<br/>");
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StarTime")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndTime")));
				this.model_message.Type = new int?(1);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("placeids");
				this.model_message.ColumnId = new int?(base.ColumnId);
				this.model_message.ColumnPath = base.ColumnPath;
				this.model_message.IsEnable = new int?(1);
				if (!this.bll_message.Update(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000E4B0 File Offset: 0x0000C6B0
		private DataResult editEmergent(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.model_message = this.bll_message.GetModel(_id);
				string _content = Utils.GetFormString("MessageContent");
				_content = "<h1 style='text-align: center;line-height: 110px;font-size: 60px;font-family: MicrosoftYaHei;margin: 80px 100px 30px 100px;font-weight: 400;letter-spacing: 5px;color: #fff100;'>" + StringHelper.FilterIllegalWords(_content) + "</h1>";
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StarTime")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndTime")));
				this.model_message.Type = new int?(0);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("placeids");
				this.model_message.ColumnId = new int?(base.ColumnId);
				this.model_message.ColumnPath = base.ColumnPath;
				this.model_message.IsEnable = new int?(1);
				if (!this.bll_message.Update(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000E678 File Offset: 0x0000C878
		private DataResult editPublicity(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.model_message = this.bll_message.GetModel(_id);
				string _videoPath = Utils.GetFormString("hidPaths");
				string _content;
				if (!string.IsNullOrEmpty(_videoPath))
				{
					_content = "{\"video\":\"" + _videoPath + "\"}";
				}
				else
				{
					string _H = Utils.GetFormString("hidImgPaths_H");
					string _V = Utils.GetFormString("hidImgPaths_V");
					string hengban = "{\"hengban\":[\"";
					string shuban = "\"shuban\":[\"";
					if (!string.IsNullOrEmpty(_H))
					{
						_H = _H.Substring(0, _H.Length - 1);
					}
					if (!string.IsNullOrEmpty(_V))
					{
						_V = _V.Substring(0, _V.Length - 1);
					}
					hengban += _H;
					hengban += "\"],";
					shuban += _V;
					shuban += "\"]}";
					_content = hengban.ToString() + shuban.ToString();
				}
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StarTime")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndTime")));
				this.model_message.Type = new int?(2);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("placeids");
				this.model_message.ColumnId = new int?(base.ColumnId);
				this.model_message.ColumnPath = base.ColumnPath;
				this.model_message.IsEnable = new int?(1);
				if (!this.bll_message.Update(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		private DataResult getModel(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				this.model_message = this.bll_message.GetModel(_id);
				int? type = this.model_message.Type;
				int num = 2;
				if (!(type.GetValueOrDefault() == num & type != null))
				{
					this.model_message.MessageContent = Regex.Replace(this.model_message.MessageContent, "<(.[^>]*)>", string.Empty, RegexOptions.IgnoreCase);
				}
				else if (this.model_message.MessageContent.IndexOf("hengban") >= 0)
				{
					JObject jo = (JObject)JsonConvert.DeserializeObject(this.model_message.MessageContent);
					string hengban = jo["hengban"][0].ToString();
					string shuban = jo["shuban"][0].ToString();
					result.data2 = hengban;
					result.data3 = shuban;
				}
				else if (this.model_message.MessageContent.IndexOf("video") >= 0)
				{
					JObject jo2 = (JObject)JsonConvert.DeserializeObject(this.model_message.MessageContent);
					this.model_message.MessageContent = jo2["video"].ToString();
				}
				result.data = this.model_message;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		private DataResult deleteWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				if (!this.bll_message.Delete(new Guid(_id)))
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

		// Token: 0x060000CD RID: 205 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		private DataResult republishWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				DateTime _nowTime = DateTime.Now;
				this.model_message = this.bll_message.GetModel(new Guid(_id));
				this.model_message.StarTime = new DateTime?(_nowTime);
				this.model_message.EndTime = new DateTime?(_nowTime.AddMinutes(10.0));
				if (!this.bll_message.Add(this.model_message))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
				else
				{
					result.data1 = this.GetSeriaNO(this.model_message.Ids);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000EC38 File Offset: 0x0000CE38
		public string checkTime(TimeSpan time)
		{
			string times = "";
			int day = time.Days;
			int hours = time.Hours;
			int Minutes = time.Minutes;
			int Seconds = time.Seconds;
			if (day > 0)
			{
				times = times + day.ToString() + "天";
			}
			if (hours > 0)
			{
				times = times + hours.ToString() + "时";
			}
			if (Minutes > 0)
			{
				times = times + this.check(Minutes) + "分";
			}
			if (Seconds > 0)
			{
				times = times + this.check(Seconds) + "秒";
			}
			return times;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000ECCC File Offset: 0x0000CECC
		public string check(int i)
		{
			string result;
			if (i < 10 && i > 0)
			{
				result = "0" + i.ToString();
			}
			else
			{
				result = i.ToString();
			}
			return result;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000ED08 File Offset: 0x0000CF08
		protected string GetSeriaNO(string ids)
		{
			string seriaNO = string.Empty;
			string id = string.Empty;
			string _where = "1=2";
			if (!string.IsNullOrEmpty(ids))
			{
				id = ids.Replace("|", "','");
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000057 RID: 87
		private YuYue.Model.xy_welcome_message model_message = new YuYue.Model.xy_welcome_message();

		// Token: 0x04000058 RID: 88
		private YuYue.BLL.xy_welcome_message bll_message = new YuYue.BLL.xy_welcome_message();
	}
}
