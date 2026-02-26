using System;
using System.Data;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api.mini
{
	// Token: 0x02000031 RID: 49
	public class mode : IHttpHandler
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x000215F4 File Offset: 0x0001F7F4
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _ModuleName = "小程序模式发布-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 1387074156U)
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
					if (num != 1335655167U)
					{
						if (num == 1387074156U)
						{
							if (_action == "delFile")
							{
								result = this.delFile(context);
								result.name = "删除上传文件";
							}
						}
					}
					else if (_action == "getList")
					{
						result = this.getList(context);
						result.name = "获取模式列表";
					}
				}
				else if (_action == "editPublicity")
				{
					result = this.editPublicity(context);
					result.name = "编辑宣传模式";
				}
			}
			else if (num <= 2999547815U)
			{
				if (num != 1740784714U)
				{
					if (num != 2435897019U)
					{
						if (num == 2999547815U)
						{
							if (_action == "editWelcome")
							{
								result = this.editWelcome(context);
								result.name = "编辑欢迎模式列表";
							}
						}
					}
					else if (_action == "addPublicity")
					{
						result = this.addPublicity(context);
						result.name = "新增校宣模式";
					}
				}
				else if (_action == "delete")
				{
					result = this.delete(context);
					result.name = "删除模式列表";
				}
			}
			else if (num != 3093484122U)
			{
				if (num != 3212106288U)
				{
					if (num == 3217460060U)
					{
						if (_action == "stopshow")
						{
							result = this.stopshow(context);
							result.name = "停止发布模式";
						}
					}
				}
				else if (_action == "addWelcome")
				{
					result = this.addWelcome(context);
					result.name = "新增欢迎模式";
				}
			}
			else if (_action == "editEmergent")
			{
				result = this.editEmergent(context);
				result.name = "编辑紧急模式";
			}
			this.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000218EC File Offset: 0x0001FAEC
		private DataResult delFile(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "删除成功";
			try
			{
				string filePath = Utils.GetFormString("path");
				if (Utils.GetFileInfo(filePath) != null)
				{
					string uploadPath = Utils.GetFileInfo(filePath).DirectoryName;
					if (Directory.Exists(uploadPath))
					{
						Utils.DeleteFile(filePath);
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

		// Token: 0x060001C2 RID: 450 RVA: 0x0002197C File Offset: 0x0001FB7C
		private DataResultMore getList(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _pageSize = Utils.GetQueryInt("pageSize");
				string _ColumnId = Utils.GetQueryString("columnId");
				string type = Utils.GetQueryString("type");
				string _where = "ColumnId ='" + _ColumnId + "' ";
				if (!string.IsNullOrEmpty(type))
				{
					_where = _where + " and type='" + type + "'";
				}
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_pageSize, _page, "a.EndTime  desc,a.StarTime DESC", out count, _where, "a.*,case a.SendType WHEN 0 THEN '全部' WHEN 99 THEN CASE a.Ids WHEN '0' THEN '全体科普牌' ELSE '科普牌：'+ STUFF(( SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') end  END as Name,'' as publicity ", "xy_welcome_message a").Tables[0];
				foreach (object obj in dt.Rows)
				{
					DataRow row = (DataRow)obj;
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

		// Token: 0x060001C3 RID: 451 RVA: 0x00021B38 File Offset: 0x0001FD38
		private DataResult addWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_message = new YuYue.Model.xy_welcome_message();
				string DateType = Utils.GetFormString("DateType");
				int num = Utils.GetFormInt("num");
				string _content = Utils.FilterSqlKeyword(HttpUtility.UrlDecode(Utils.GetFormString("MessageContent")));
				_content = _content.Replace(" ", "&nbsp;");
				_content = _content.Replace("\r\n", "<br/>");
				_content = _content.Replace("\n", "<br/>");
				this.model_message.Id = Guid.NewGuid();
				this.model_message.MessageContent = _content;
				if (Utils.GetFormString("StaDate") == "请选择" && Utils.GetFormString("EndDate") == "请选择")
				{
					this.model_message.StarTime = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
					if (!(DateType == "天"))
					{
						if (!(DateType == "时"))
						{
							if (DateType == "分")
							{
								this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddMinutes((double)num));
							}
						}
						else
						{
							this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddHours((double)num));
						}
					}
					else
					{
						this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddDays((double)num));
					}
				}
				else
				{
					this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
					this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				}
				this.model_message.Type = new int?(1);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("sendAreaCode");
				this.model_message.ColumnId = new int?(Utils.GetFormInt("columnId"));
				this.model_message.ColumnPath = Utils.GetFormString("columnPath");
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

		// Token: 0x060001C4 RID: 452 RVA: 0x00021E5C File Offset: 0x0002005C
		private DataResult addEmergent(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_message = new YuYue.Model.xy_welcome_message();
				string DateType = Utils.GetFormString("DateType");
				int num = Utils.GetFormInt("num");
				string _content = Utils.FilterSqlKeyword(HttpUtility.UrlDecode(Utils.GetFormString("MessageContent")));
				_content = "<h1 style='text-align: center;line-height: 110px;font-size: 60px;font-family: MicrosoftYaHei;margin: 80px 100px 30px 100px;font-weight: 400;letter-spacing: 5px;color: #fff100;'>" + StringHelper.FilterIllegalWords(_content) + "</h1>";
				this.model_message.Id = Guid.NewGuid();
				this.model_message.MessageContent = _content;
				if (Utils.GetFormString("StaDate") == "请选择" && Utils.GetFormString("EndDate") == "请选择")
				{
					this.model_message.StarTime = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
					if (!(DateType == "天"))
					{
						if (!(DateType == "时"))
						{
							if (DateType == "分")
							{
								this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddMinutes((double)num));
							}
						}
						else
						{
							this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddHours((double)num));
						}
					}
					else
					{
						this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddDays((double)num));
					}
				}
				else
				{
					this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
					this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				}
				this.model_message.Type = new int?(0);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("sendAreaCode");
				this.model_message.ColumnId = new int?(Utils.GetFormInt("columnId"));
				this.model_message.ColumnPath = Utils.GetFormString("columnPath");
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

		// Token: 0x060001C5 RID: 453 RVA: 0x00022160 File Offset: 0x00020360
		private DataResult addPublicity(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.model_message = new YuYue.Model.xy_welcome_message();
				string _content = "";
				string _Path = Utils.GetFormString("data");
				string _h = "";
				string _s = "";
				string _v = "";
				if (!string.IsNullOrEmpty(_Path))
				{
					JArray jobj = (JArray)JsonConvert.DeserializeObject(_Path);
					foreach (JToken jtoken in jobj)
					{
						JObject item = (JObject)jtoken;
						if ((string)item["type"] == "hengban")
						{
							_h = _h + "|" + item["url"].ToString();
						}
						else if ((string)item["type"] == "shuban")
						{
							_s = _s + "|" + item["url"].ToString();
						}
						else if ((string)item["type"] == "video")
						{
							_v += item["url"].ToString();
						}
					}
					if (_h.Length > 0 || _s.Length > 0)
					{
						_content = string.Concat(new string[]
						{
							"{\"hengban\":[\"",
							_h.Trim(new char[]
							{
								'|'
							}),
							"\"],\"shuban\":[\"",
							_s.Trim(new char[]
							{
								'|'
							}),
							"\"]}"
						});
					}
					if (_v.Length > 0)
					{
						_content = "{\"video\":\"" + _v + "\"}";
					}
					this.model_message.Id = Guid.NewGuid();
					this.model_message.MessageContent = _content;
					this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("startime")));
					this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("endtime")));
					this.model_message.Type = new int?(2);
					this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
					this.model_message.SendType = new int?(99);
					this.model_message.Ids = Utils.GetFormString("ids");
					this.model_message.ColumnId = new int?(Utils.GetFormInt("columnId"));
					this.model_message.ColumnPath = Utils.GetFormString("columnPath");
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
				else
				{
					result.code = 400;
					result.msg = "内容未能上传成功";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000224D8 File Offset: 0x000206D8
		private DataResult editWelcome(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				string DateType = Utils.GetFormString("DateType");
				string Type = Utils.GetFormString("type");
				int num = Utils.GetFormInt("num");
				this.model_message = this.bll_message.GetModel(_id);
				string _content = Utils.FilterSqlKeyword(HttpUtility.UrlDecode(Utils.GetFormString("MessageContent")));
				_content = _content.Replace(" ", "&nbsp;");
				_content = _content.Replace("\r\n", "<br/>");
				_content = _content.Replace("\n", "<br/>");
				this.model_message.MessageContent = _content;
				if (Utils.GetFormString("StaDate") == "请选择" && Utils.GetFormString("EndDate") == "请选择")
				{
					this.model_message.StarTime = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
					if (!(DateType == "天"))
					{
						if (!(DateType == "时"))
						{
							if (DateType == "分")
							{
								this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddMinutes((double)num));
							}
						}
						else
						{
							this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddHours((double)num));
						}
					}
					else
					{
						this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddDays((double)num));
					}
				}
				else
				{
					this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
					this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				}
				this.model_message.Type = new int?(1);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("sendAreaCode");
				this.model_message.ColumnId = new int?(Utils.GetFormInt("columnId"));
				this.model_message.ColumnPath = Utils.GetFormString("columnPath");
				this.model_message.IsEnable = new int?(1);
				if (Type == "againShow")
				{
					this.model_message.Id = Guid.NewGuid();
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
				else if (!this.bll_message.Update(this.model_message))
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

		// Token: 0x060001C7 RID: 455 RVA: 0x0002287C File Offset: 0x00020A7C
		private DataResult editEmergent(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				string DateType = Utils.GetFormString("DateType");
				string Type = Utils.GetFormString("type");
				int num = Utils.GetFormInt("num");
				this.model_message = this.bll_message.GetModel(_id);
				string _content = Utils.FilterSqlKeyword(HttpUtility.UrlDecode(Utils.GetFormString("MessageContent")));
				_content = "<h1 style='text-align: center;line-height: 110px;font-size: 60px;font-family: MicrosoftYaHei;margin: 80px 100px 30px 100px;font-weight: 400;letter-spacing: 5px;color: #fff100;'>" + StringHelper.FilterIllegalWords(_content) + "</h1>";
				this.model_message.MessageContent = _content;
				if (Utils.GetFormString("StaDate") == "请选择" && Utils.GetFormString("EndDate") == "请选择")
				{
					this.model_message.StarTime = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
					if (!(DateType == "天"))
					{
						if (!(DateType == "时"))
						{
							if (DateType == "分")
							{
								this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddMinutes((double)num));
							}
						}
						else
						{
							this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddHours((double)num));
						}
					}
					else
					{
						this.model_message.EndTime = new DateTime?(this.model_message.StarTime.Value.AddDays((double)num));
					}
				}
				else
				{
					this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("StaDate")));
					this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("EndDate")));
				}
				this.model_message.Type = new int?(0);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("sendAreaCode");
				this.model_message.ColumnId = new int?(Utils.GetFormInt("columnId"));
				this.model_message.ColumnPath = Utils.GetFormString("columnPath");
				this.model_message.IsEnable = new int?(1);
				if (Type == "againShow")
				{
					this.model_message.Id = Guid.NewGuid();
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
				else if (!this.bll_message.Update(this.model_message))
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

		// Token: 0x060001C8 RID: 456 RVA: 0x00022BFC File Offset: 0x00020DFC
		private DataResult editPublicity(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.model_message = this.bll_message.GetModel(_id);
				string _content = "";
				string _Path = Utils.GetFormString("data");
				string _h = "";
				string _s = "";
				string _v = "";
				if (!string.IsNullOrEmpty(_Path))
				{
					JArray jobj = (JArray)JsonConvert.DeserializeObject(_Path);
					foreach (JToken jtoken in jobj)
					{
						JObject item = (JObject)jtoken;
						if ((string)item["type"] == "hengban")
						{
							_h = _h + "|" + item["url"].ToString();
						}
						else if ((string)item["type"] == "shuban")
						{
							_s = _s + "|" + item["url"].ToString();
						}
						else if ((string)item["type"] == "video")
						{
							_v += item["url"].ToString();
						}
					}
					if (_h.Length > 0 || _s.Length > 0)
					{
						_content = string.Concat(new string[]
						{
							"{\"hengban\":[\"",
							_h.Trim(new char[]
							{
								'|'
							}),
							"\"],\"shuban\":[\"",
							_s.Trim(new char[]
							{
								'|'
							}),
							"\"]}"
						});
					}
					if (_v.Length > 0)
					{
						_content = "{\"video\":\"" + _v + "\"}";
					}
				}
				this.model_message.MessageContent = _content;
				this.model_message.StarTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("startime")));
				this.model_message.EndTime = new DateTime?(Convert.ToDateTime(Utils.GetFormString("endtime")));
				this.model_message.Type = new int?(2);
				this.model_message.IsIndex = new int?(Utils.GetFormInt("IsIndex"));
				this.model_message.SendType = new int?(99);
				this.model_message.Ids = Utils.GetFormString("ids");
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

		// Token: 0x060001C9 RID: 457 RVA: 0x00022F3C File Offset: 0x0002113C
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
					result.data1 = jo2["video"].ToString();
				}
				string names = "";
				if (this.model_message.Ids != "0")
				{
					string[] ids = this.model_message.Ids.TrimEnd(new char[]
					{
						','
					}).Split(new char[]
					{
						','
					});
					foreach (string s in ids)
					{
						YuYue.Model.xy_place modelPlace = new YuYue.BLL.xy_place().GetModel(new Guid(s));
						if (modelPlace != null)
						{
							names = names + modelPlace.Name + ",";
						}
					}
				}
				else
				{
					names = "全体科普牌";
				}
				result.data4 = names;
				result.data = this.model_message;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0002318C File Offset: 0x0002138C
		private DataResult delete(HttpContext context)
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

		// Token: 0x060001CB RID: 459 RVA: 0x00023220 File Offset: 0x00021420
		private DataResult stopshow(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetString("Id");
				string _mode = Utils.GetString("mode");
				this.model_message = this.bll_message.GetModel(new Guid(_id));
				if (this.model_message != null)
				{
					if (_mode == "0")
					{
						this.model_message.EndTime = new DateTime?(DateTime.Now.AddSeconds(-10.0));
					}
					else
					{
						this.model_message.StarTime = new DateTime?(DateTime.Now.AddSeconds(-10.0));
					}
					if (!this.bll_message.Update(this.model_message))
					{
						result.code = 400;
						result.msg = "操作失败";
					}
					else
					{
						result.data = this.GetSeriaNO(this.model_message.Ids);
					}
				}
				else
				{
					result.code = 400;
					result.msg = "该模式已不存在";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00023370 File Offset: 0x00021570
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

		// Token: 0x060001CD RID: 461 RVA: 0x00023460 File Offset: 0x00021660
		public void WriteSysLog(string actionName, string remark, int stausCode)
		{
			try
			{
				HttpContext context = HttpContext.Current;
				YuYue.BLL.sys_log bll = new YuYue.BLL.sys_log();
				YuYue.Model.sys_log model = new YuYue.Model.sys_log();
				YuYue.Model.auth_userInfo userInfo = new YuYue.BLL.auth_userInfo().GetModel(Utils.GetGuid("userId", Guid.Empty));
				model.user_id = userInfo.Id;
				model.user_cname = userInfo.Cname;
				string _ip = context.Request.UserHostAddress;
				model.user_ip = ((_ip == "::1") ? "127.0.0.1" : _ip);
				model.browser = Utils.GetBrowserByUserAgent(context.Request.UserAgent);
				model.OS = Utils.GetOSNameByUserAgent(context.Request.UserAgent);
				model.add_time = DateTime.Now;
				if (context.Request.UrlReferrer != null)
				{
					model.UrlReferrer = context.Request.UrlReferrer.AbsoluteUri;
				}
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006A RID: 106
		private YuYue.Model.xy_welcome_message model_message = new YuYue.Model.xy_welcome_message();

		// Token: 0x0400006B RID: 107
		private YuYue.BLL.xy_welcome_message bll_message = new YuYue.BLL.xy_welcome_message();
	}
}
