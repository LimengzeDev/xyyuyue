using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Common.DEncrypt;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x0200001D RID: 29
	public class api : IHttpHandler
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00011838 File Offset: 0x0000FA38
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 1549071081U)
			{
				if (num <= 847070366U)
				{
					if (num <= 312482773U)
					{
						if (num != 74008213U)
						{
							if (num != 269041593U)
							{
								if (num != 312482773U)
								{
									return;
								}
								if (!(_action == "getUserFace"))
								{
									return;
								}
								this.getUserFace(context);
								return;
							}
							else
							{
								if (!(_action == "GetEcbInfoBySeriaNo"))
								{
									return;
								}
								this.GetEcbInfoBySeriaNo(context);
								return;
							}
						}
						else
						{
							if (!(_action == "getDeleteFace"))
							{
								return;
							}
							this.getDeleteFace(context);
							return;
						}
					}
					else if (num != 541971273U)
					{
						if (num != 748595276U)
						{
							if (num != 847070366U)
							{
								return;
							}
							if (!(_action == "UpLoadLog"))
							{
								return;
							}
							this.UpLoadLog(context);
							return;
						}
						else
						{
							if (!(_action == "getUserList"))
							{
								return;
							}
							this.getUserList(context);
							return;
						}
					}
					else
					{
						if (!(_action == "GetWebSorkct"))
						{
							return;
						}
						this.GetWebSorkct(context);
						return;
					}
				}
				else if (num <= 1078164145U)
				{
					if (num != 870090516U)
					{
						if (num != 905891721U)
						{
							if (num != 1078164145U)
							{
								return;
							}
							if (!(_action == "getWeather"))
							{
								return;
							}
							this.getWeather(context);
							return;
						}
						else
						{
							if (!(_action == "getKqTemp"))
							{
								return;
							}
							this.getKqTemp(context);
							return;
						}
					}
					else
					{
						if (!(_action == "getSchoolSpread"))
						{
							return;
						}
						this.getEcbMode(context, 2);
						return;
					}
				}
				else if (num <= 1446798218U)
				{
					if (num != 1152910175U)
					{
						if (num != 1446798218U)
						{
							return;
						}
						if (!(_action == "getClassBrandInfo"))
						{
							return;
						}
						this.GetClassBrandInfo(context);
						return;
					}
					else
					{
						if (!(_action == "ReceiveOpenRecord"))
						{
							return;
						}
						this.ReceiveOpenRecord(context);
						return;
					}
				}
				else if (num != 1483270817U)
				{
					if (num != 1549071081U)
					{
						return;
					}
					if (!(_action == "addActivity"))
					{
						return;
					}
					this.addActivity(context);
					return;
				}
				else
				{
					if (!(_action == "submitKQ"))
					{
						return;
					}
					this.submitTempKQ(context);
					return;
				}
			}
			else if (num <= 3068628806U)
			{
				if (num <= 2271894257U)
				{
					if (num != 1790406372U)
					{
						if (num != 1924034949U)
						{
							if (num != 2271894257U)
							{
								return;
							}
							if (!(_action == "getWarning"))
							{
								return;
							}
							this.getEcbMode(context, 0);
							return;
						}
						else
						{
							if (!(_action == "GetLabAdmin"))
							{
								return;
							}
							this.GetLabAdmin(context);
							return;
						}
					}
					else
					{
						if (!(_action == "getRebootConfig"))
						{
							return;
						}
						this.GetRebootConfig(context);
						return;
					}
				}
				else if (num != 2458196182U)
				{
					if (num != 2911845128U)
					{
						if (num != 3068628806U)
						{
							return;
						}
						if (!(_action == "getActivity"))
						{
							return;
						}
						this.getActivity(context);
						return;
					}
					else
					{
						if (!(_action == "DeleteEcb"))
						{
							return;
						}
						this.DeleteEcbBySeriaNo(context);
						return;
					}
				}
				else
				{
					if (!(_action == "getPlaceInfo"))
					{
						return;
					}
					this.getPlaceInfo(context);
					return;
				}
			}
			else if (num <= 3586447906U)
			{
				if (num != 3411114096U)
				{
					if (num != 3474691394U)
					{
						if (num != 3586447906U)
						{
							return;
						}
						if (!(_action == "cancelActivity"))
						{
							return;
						}
						this.cancelActivity(context);
						return;
					}
					else
					{
						if (!(_action == "SaveEcbInfo"))
						{
							return;
						}
						this.SaveEcbInfo(context);
						return;
					}
				}
				else
				{
					if (!(_action == "getEcbMode"))
					{
						return;
					}
					this.getEcbMode(context, 1);
					return;
				}
			}
			else if (num <= 4007720339U)
			{
				if (num != 3860495410U)
				{
					if (num != 4007720339U)
					{
						return;
					}
					if (!(_action == "getUserByICCard"))
					{
						return;
					}
					this.getUserByICCard(context);
					return;
				}
				else
				{
					if (!(_action == "getPlaceList"))
					{
						return;
					}
					this.getPlaceList(context);
					return;
				}
			}
			else if (num != 4009019281U)
			{
				if (num != 4165746057U)
				{
					return;
				}
				if (!(_action == "CheckVersion"))
				{
					return;
				}
				this.CheckVersion(context);
				return;
			}
			else
			{
				if (!(_action == "AddFaceLog"))
				{
					return;
				}
				this.AddFaceLog(context);
				return;
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00011C68 File Offset: 0x0000FE68
		private void getWeather(HttpContext context)
		{
			string key = ConfigHelper.GetConfigString("WeatherKey");
			int columnid;
			if (int.TryParse(context.Request.QueryString["Id"], out columnid))
			{
				YuYue.BLL.xy_Weather bllWeather = new YuYue.BLL.xy_Weather();
				YuYue.Model.xy_Weather model = bllWeather.GetModel(columnid, DateTime.Now);
				if (model == null)
				{
					YuYue.Model.sys_area modelCity = new YuYue.BLL.sys_area().GetModel(columnid);
					if (modelCity != null)
					{
						string geoApi = "https://geoapi.qweather.com/v2/city/lookup?location=" + modelCity.Name + "&key=" + key;
						HttpWebRequest request = (HttpWebRequest)WebRequest.Create(geoApi);
						HttpWebResponse response = (HttpWebResponse)request.GetResponse();
						Stream myResponseStream = new GZipStream(response.GetResponseStream(), CompressionMode.Decompress);
						StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.UTF8);
						string GeoString = myStreamReader.ReadToEnd();
						JObject jobjGeo = (JObject)JsonConvert.DeserializeObject(GeoString);
						if (jobjGeo["code"].ToString() == "200")
						{
							JArray jarryLocation = (JArray)jobjGeo["location"];
							if (jarryLocation.Count > 0)
							{
								JObject jobjLoaction = (JObject)jarryLocation[0];
								string locationId = jobjLoaction["id"].ToString();
								string weatherAPI = "https://devapi.qweather.com/v7/weather/3d?location=" + locationId + "&key=" + key;
								request = (HttpWebRequest)WebRequest.Create(weatherAPI);
								response = (HttpWebResponse)request.GetResponse();
								myResponseStream = new GZipStream(response.GetResponseStream(), CompressionMode.Decompress);
								myStreamReader = new StreamReader(myResponseStream, Encoding.UTF8);
								string weatherString = myStreamReader.ReadToEnd();
								JObject jobjWeatherData = (JObject)JsonConvert.DeserializeObject(weatherString);
								JArray jarryWeather = (JArray)jobjWeatherData["daily"];
								if (jarryWeather.Count > 0)
								{
									JObject jobjNow = (JObject)jarryWeather[0];
									model = new YuYue.Model.xy_Weather();
									model.Id = Guid.NewGuid();
									model.ColumnId = new int?(columnid);
									model.LastUpdateTime = new DateTime?(DateTime.Now);
									model.WeatherDate = new DateTime?(DateTime.Now);
									model.DataJson = string.Format("{{\"HeWeather6\":[{{\"daily_forecast\":[{{\"cond_code_d\": \"{0}\",\"cond_txt_d\": \"{1}\",\"cond_txt_n\": \"{2}\",\"tmp_max\": \"{3}\",\"tmp_min\": \"{4}\"}}]}}]}}", new object[]
									{
										jobjNow["iconDay"],
										jobjNow["textDay"],
										jobjNow["textNight"],
										jobjNow["tempMax"],
										jobjNow["tempMin"]
									});
									bllWeather.Add(model);
								}
							}
						}
					}
				}
				if (model != null)
				{
					context.Response.Write(HttpUtility.UrlDecode(model.DataJson));
				}
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00011EEC File Offset: 0x000100EC
		private void getDeleteFace(HttpContext context)
		{
			DataResult _result = new DataResult();
			_result.code = 0;
			string _strId = context.Request.QueryString["serialNo"];
			if (!string.IsNullOrEmpty(_strId))
			{
				YuYue.Model.xy_classbrands ecbBrand = new YuYue.BLL.xy_classbrands().GetModelBySeriaNo(_strId);
				if (ecbBrand != null)
				{
					YuYue.BLL.face_logs bllFaceLog = new YuYue.BLL.face_logs();
					YuYue.BLL.face_delete_log bllDeleteFace = new YuYue.BLL.face_delete_log();
					DataTable dtLog = bllFaceLog.GetList(1, "SeriaNo='" + _strId + "'", "CreateDate desc").Tables[0];
					DataTable dtDeleteFace = bllDeleteFace.GetList("DelType>1 and CreateTime>'" + ((dtLog.Rows.Count > 0) ? DateTime.Parse(dtLog.Rows[0]["CreateDate"].ToString()) : DateTime.Now.AddDays(-90.0)).ToString("yyyy-MM-dd hh:mm:ss") + "' and ColumnId=" + ecbBrand.ColumnId.ToString()).Tables[0];
					if (dtDeleteFace.Rows.Count > 0)
					{
						_result.data = dtDeleteFace;
						_result.code = 1;
					}
					else
					{
						_result.msg = "无删除人脸数据";
					}
				}
				else
				{
					_result.msg = "设变编号有误";
				}
			}
			else
			{
				_result.msg = "设变编号有误";
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00012054 File Offset: 0x00010254
		private void getUserFace(HttpContext context)
		{
			DataResult _result = new DataResult();
			string _serialNo = context.Request.QueryString["serialNo"];
			if (!string.IsNullOrEmpty(_serialNo))
			{
				YuYue.Model.xy_classbrands modelEcb = new YuYue.BLL.xy_classbrands().GetModelBySeriaNo(_serialNo);
				if (modelEcb != null)
				{
					DataTable dtface_lib = new DataTable();
					dtface_lib = new YuYue.BLL.xy_classbrands().GetList(0, "a.UserId,a.PicPath,a.[timestamp],b.CName", "face_lib a left join auth_userInfo b on a.UserId=b.Id", "b.Cname is not null and a.ColumnId=" + modelEcb.ColumnId.ToString(), "a.LastEditDate desc").Tables[0];
					_result.data = dtface_lib;
					_result.code = 1;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00012100 File Offset: 0x00010300
		private void GetEcbInfoBySeriaNo(HttpContext context)
		{
			DataResult _result = new DataResult();
			_result.code = 0;
			string _seriaNo = context.Request.QueryString["seriaNo"].ToString();
			if (!string.IsNullOrEmpty(_seriaNo))
			{
				YuYue.Model.xy_classbrands model_classbrands = this.bll_classbrands.GetModelBySeriaNo(_seriaNo);
				if (model_classbrands != null)
				{
					int? columnId = model_classbrands.ColumnId;
					int num = 0;
					if (!(columnId.GetValueOrDefault() == num & columnId != null))
					{
						_result.code = 1;
						_result.data = model_classbrands;
					}
					else
					{
						_result.msg = "没有获取到班牌绑定信息";
					}
				}
				else
				{
					model_classbrands = new YuYue.Model.xy_classbrands();
					model_classbrands.ColumnId = new int?(0);
					model_classbrands.SeriaNo = _seriaNo;
					model_classbrands.LastEditTime = new DateTime?(DateTime.Now);
					this.bll_classbrands.Add(model_classbrands);
					_result.code = 0;
					_result.msg = "没有获取到班牌信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000121E8 File Offset: 0x000103E8
		private void cancelActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			Guid Id;
			if (Guid.TryParse(context.Request.QueryString["Id"], out Id))
			{
				YuYue.Model.xy_kq_temp model = this.bll_kq_temp.GetModel(Id);
				if (model != null)
				{
					model.TempStatus = new int?(2);
					this.bll_kq_temp.Update(model);
					result.code = 1;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0001225C File Offset: 0x0001045C
		private void getPlaceList(HttpContext context)
		{
			DataResult result = new DataResult();
			int ColumnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out ColumnId))
			{
				DataTable dtPlace = new YuYue.BLL.xy_place().GetList(0, "CategoryCode=99 and columnId=" + ColumnId.ToString(), "SortID,Name").Tables[0];
				result.data = dtPlace;
				result.code = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000122DC File Offset: 0x000104DC
		private void getActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			try
			{
				StringBuilder _strWhere = new StringBuilder("TempStatus=1 and BrandsType=99 ");
				int ColumnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out ColumnId))
				{
					_strWhere.Append("and a.ColumnId=" + ColumnId.ToString());
					DataTable dt = this.bll_kq_temp.GetList("a.*,b.CName", _strWhere.ToString() + " order by StaDate desc", "xy_kq_temp a left join auth_userInfo b on a.CreateUserId=b.Id").Tables[0];
					result.data = dt;
					result.code = 1;
				}
				Guid userId;
				if (Guid.TryParse(context.Request.QueryString["userId"], out userId))
				{
					_strWhere.Append(string.Format("and [CreateUserId]='{0}'", userId));
					DataTable dt2 = this.bll_kq_temp.GetList(0, _strWhere.ToString(), "StaDate desc").Tables[0];
					result.data = dt2;
					result.code = 1;
				}
			}
			catch (Exception ex)
			{
				result.code = 0;
				result.msg = "发生错误：" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00012420 File Offset: 0x00010620
		private void getUserByICCard(HttpContext context)
		{
			YuYue.Model.auth_userInfo modelUser = null;
			YuYue.BLL.auth_userInfo bllUser = new YuYue.BLL.auth_userInfo();
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			string _strId = DataSecurity.FilteSQLStrAll(context.Request.QueryString["no"]);
			string ColumnId = context.Request.QueryString["columnId"];
			int columnId;
			if (!string.IsNullOrEmpty(_strId) && int.TryParse(ColumnId, out columnId))
			{
				Guid UserId;
				if (Guid.TryParse(_strId, out UserId))
				{
					modelUser = bllUser.GetModel(UserId);
				}
				else if (_strId.Split(new char[]
				{
					'|'
				}).Length == 2)
				{
					string _userName = _strId.Split(new char[]
					{
						'|'
					})[0];
					string _pwd = _strId.Split(new char[]
					{
						'|'
					})[1];
					if (_pwd == DESEncrypt.Decrypt(modelUser.Pwd, "Xue@Yun#888~"))
					{
						modelUser = bllUser.GetModel(_userName);
					}
					else
					{
						_result.msg = "用户名密码错误！";
					}
				}
				else
				{
					_result.msg = "该卡号没有绑定用户！";
				}
				if (modelUser != null)
				{
					_result.code = 1;
					_result.data = modelUser.Id;
					if (bllUser.GetRoleLevels(UserId).Contains(3.ToString()))
					{
						_result.data1 = 1;
					}
				}
				else
				{
					_result.msg = "用户名或密码有误！";
				}
			}
			else
			{
				_result.msg = "卡号有误！";
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00012590 File Offset: 0x00010790
		private void addActivity(HttpContext context)
		{
			YuYue.Model.xy_kq_temp model_kq_temp = new YuYue.Model.xy_kq_temp();
			YuYue.BLL.xy_kq_temp bll_kq_temp = new YuYue.BLL.xy_kq_temp();
			DataResult result = new DataResult();
			try
			{
				Guid PlaceId;
				if (Guid.TryParse(Utils.GetFormString("placeId"), out PlaceId))
				{
					YuYue.Model.xy_place modelPlace = new YuYue.BLL.xy_place().GetModel(PlaceId);
					if (modelPlace != null)
					{
						model_kq_temp = new YuYue.Model.xy_kq_temp();
						model_kq_temp.Id = Guid.NewGuid();
						model_kq_temp.EventName = Utils.GetFormString("EventName");
						model_kq_temp.PlaceIds = Utils.GetFormString("placeId");
						model_kq_temp.CreateUserId = Guid.Parse(Utils.GetFormString("userId"));
						model_kq_temp.CreateTime = new DateTime?(DateTime.Now);
						string[] dates = Utils.GetFormString("SpanDate").Split(new char[]
						{
							'至'
						});
						if (dates.Length > 1)
						{
							model_kq_temp.StaDate = new DateTime?(Convert.ToDateTime(dates[0]));
							model_kq_temp.EndDate = new DateTime?(Convert.ToDateTime(dates[1]).AddDays(1.0).AddMinutes(-1.0));
						}
						else
						{
							result.code = 400;
							result.msg = "请选择活动日期";
						}
						string[] times = Utils.GetFormString("SpanTime").Split(new char[]
						{
							'-'
						});
						if (times.Length > 1)
						{
							model_kq_temp.StaTime = new DateTime?(Convert.ToDateTime(model_kq_temp.StaDate.Value.ToString("yyyy-MM-dd ") + times[0]));
							model_kq_temp.EndTime = new DateTime?(Convert.ToDateTime(model_kq_temp.StaDate.Value.ToString("yyyy-MM-dd ") + times[1]));
						}
						else
						{
							result.code = 0;
							result.msg = "请选择考勤时间";
						}
						model_kq_temp.BrandsType = 99;
						model_kq_temp.TempType = new int?(Utils.GetFormInt("KqType"));
						if (!string.IsNullOrEmpty(Utils.GetFormString("cbIsOpen")))
						{
							model_kq_temp.IsOpenness = new int?((Utils.GetFormString("cbIsOpen") == "on") ? 1 : 0);
						}
						if (!string.IsNullOrEmpty(Utils.GetFormString("hidWeeks")))
						{
							model_kq_temp.WeekDays = Utils.GetFormString("hidWeeks").Substring(0, Utils.GetFormString("hidWeeks").Length - 1);
						}
						int? tempType = model_kq_temp.TempType;
						int num = 3;
						if (tempType.GetValueOrDefault() == num & tempType != null)
						{
							model_kq_temp.WeekDays = "1,2,3,4,5";
						}
						tempType = model_kq_temp.TempType;
						num = 4;
						if ((tempType.GetValueOrDefault() == num & tempType != null) && model_kq_temp.WeekDays == "")
						{
							result.code = 0;
							result.msg = "请选择考勤周次";
						}
						model_kq_temp.TempStatus = new int?(1);
						model_kq_temp.ColumnId = modelPlace.ColumnId.Value;
						model_kq_temp.ColumnPath = modelPlace.ColumnPath;
						model_kq_temp.ActivityType = "101";
						model_kq_temp.LimitNumber = new int?(0);
						YuYue.BLL.xy_kq_temp xy_kq_temp = bll_kq_temp;
						string fileName = "cast(CONVERT(VARCHAR(10), GETDATE(), 120)+' '+CONVERT(VARCHAR(8), StaTime, 108) as datetime) as StaTime,cast(CONVERT(VARCHAR(10), GETDATE(), 120)+' '+CONVERT(VARCHAR(8), EndTime, 108) as datetime) as  EndTime,TempType,WeekDays";
						string[] array3 = new string[9];
						array3[0] = "TempStatus=1 and Id!='";
						array3[1] = model_kq_temp.Id.ToString();
						array3[2] = "' AND  CHARINDEX( '";
						int num2 = 3;
						Guid guid = PlaceId;
						array3[num2] = guid.ToString();
						array3[4] = "',PlaceIds) > 0 AND StaDate <='";
						array3[5] = model_kq_temp.EndDate.ToString();
						array3[6] = "'  AND EndDate >= '";
						array3[7] = model_kq_temp.StaDate.ToString();
						array3[8] = "'";
						DataTable dtkq_temp = xy_kq_temp.GetList(fileName, string.Concat(array3), "xy_kq_temp").Tables[0];
						foreach (object obj in dtkq_temp.Rows)
						{
							DataRow item = (DataRow)obj;
							tempType = model_kq_temp.TempType;
							num = 3;
							if (!(tempType.GetValueOrDefault() == num & tempType != null))
							{
								tempType = model_kq_temp.TempType;
								num = 4;
								if (!(tempType.GetValueOrDefault() == num & tempType != null))
								{
									goto IL_590;
								}
							}
							if (item["TempType"].ToString() == "3" || item["TempType"].ToString() == "4")
							{
								string[] array = model_kq_temp.WeekDays.Split(new char[]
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
									Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + model_kq_temp.EndTime.Value.ToString("HH:mm:ss")).ToString(),
									"' AND EndTime>='",
									Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + model_kq_temp.StaTime.Value.ToString("HH:mm:ss")).ToString(),
									"'"
								}));
								if (dr.Length != 0)
								{
									result.code = 0;
									result.msg = "操作失败,场地[" + modelPlace.Name + "]在时间内已存在活动，请重新选择！";
									continue;
								}
								continue;
							}
							IL_590:
							DataRow[] dr2 = dtkq_temp.Select(string.Concat(new string[]
							{
								"StaTime<='",
								Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + model_kq_temp.EndTime.Value.ToString("HH:mm:ss")).ToString(),
								"' AND EndTime>='",
								Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + model_kq_temp.StaTime.Value.ToString("HH:mm:ss")).ToString(),
								"'"
							}));
							if (dr2.Length != 0)
							{
								result.code = 0;
								result.msg = "操作失败,场地[" + modelPlace.Name + "]在时间内已存在活动，请重新选择！";
							}
						}
						if (string.IsNullOrEmpty(result.msg))
						{
							if (!bll_kq_temp.Add(model_kq_temp))
							{
								result.code = 0;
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
										this.AddRecord(model_kq_temp, userId, 2);
									}
								}
								result.code = 1;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				result.code = 0;
				result.msg = "发生错误：" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00012D28 File Offset: 0x00010F28
		private void AddRecord(YuYue.Model.xy_kq_temp model_temp, string strUserId, int type)
		{
			Guid UserId;
			if (Guid.TryParse(strUserId, out UserId))
			{
				YuYue.Model.auth_userInfo model = this.bllUser.GetModel(UserId);
				if (model != null)
				{
					YuYue.Model.xy_kq_temp_user modelUser = new YuYue.Model.xy_kq_temp_user();
					modelUser.ColumnId = 1;
					modelUser.ColumnPath = "1";
					modelUser.AtteId = model_temp.Id;
					modelUser.UserId = UserId;
					modelUser.UserType = type;
					modelUser.CName = model.Cname;
					modelUser.MobilePhone = model.MobilePhone;
					this.bll_kq_temp_user.Add(modelUser);
				}
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00012DA8 File Offset: 0x00010FA8
		private void getUserList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int columnId;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					string _strWhere = "ColumnId=" + columnId.ToString();
					YuYue.BLL.auth_userInfo bll = new YuYue.BLL.auth_userInfo();
					DataSet ds = bll.GetList(0, 999, "Cname", _strWhere.ToString(), "Cname,Id");
					result.data = ds.Tables[0];
					result.count = ds.Tables[0].Rows.Count;
					result.code = 1;
				}
				else
				{
					result.code = 0;
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00012EB0 File Offset: 0x000110B0
		private void getPlaceInfo(HttpContext context)
		{
			YuYue.Model.xy_place placeModel = new YuYue.Model.xy_place();
			DataResultMore _result = new DataResultMore();
			string _strId = context.Request.QueryString["id"];
			Guid _id;
			if (!string.IsNullOrEmpty(_strId) && Guid.TryParse(_strId, out _id))
			{
				placeModel = new YuYue.BLL.xy_place().GetModel(_id);
				if (placeModel != null)
				{
					YuYue.Model.sys_config config = new YuYue.BLL.sys_config().GetModel(placeModel.ColumnId.Value);
					if (config != null)
					{
						_result.data1 = config.Company;
					}
					_result.data = placeModel;
					_result.code = 1;
				}
				else
				{
					_result.code = 0;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00012F54 File Offset: 0x00011154
		private void getKqTemp(HttpContext context)
		{
			YuYue.BLL.xy_kq_temp bllTemp = new YuYue.BLL.xy_kq_temp();
			YuYue.BLL.xy_kq_temp_record bllRecord = new YuYue.BLL.xy_kq_temp_record();
			YuYue.BLL.xy_place bllPlace = new YuYue.BLL.xy_place();
			Guid PlaceId = Guid.Empty;
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			if (Guid.TryParse(context.Request.QueryString["id"], out PlaceId))
			{
				DataTable dtTemp = bllTemp.GetModelByPlace_Date(PlaceId, DateTime.Now);
				if (dtTemp != null && dtTemp.Rows.Count > 0)
				{
					YuYue.Model.xy_kq_temp modelTemp = bllTemp.DataRowToModel(dtTemp.Rows[0]);
					_result.code = 1;
					TempAttendanceInfo data = new TempAttendanceInfo();
					int? tempType = modelTemp.TempType;
					int num = 1;
					DateTime dtBegin;
					DateTime dtEnd;
					if (tempType.GetValueOrDefault() == num & tempType != null)
					{
						dtBegin = modelTemp.StaTime.Value;
						dtEnd = modelTemp.EndTime.Value;
					}
					else
					{
						dtBegin = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + modelTemp.StaTime.Value.ToString("HH:mm"));
						dtEnd = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + modelTemp.EndTime.Value.ToString("HH:mm"));
					}
					data.TimeSpan = modelTemp.StaTime.Value.ToString("HH:mm") + "-" + modelTemp.EndTime.Value.ToString("HH:mm");
					data.BeginTime = dtBegin;
					data.EndTime = dtEnd;
					DataTable dtUser = bllTemp.GetAttendceByAtteId(modelTemp.Id);
					data.All = dtUser.Rows.Count;
					data.Lack = dtUser.Select("Status=3").Length;
					data.Actual = data.All - data.Lack;
					data.lstUser = dtUser;
					_result.data = data;
					_result.data1 = modelTemp.EventName;
					_result.data3 = modelTemp.Id;
					if (dtTemp.Rows.Count > 1)
					{
						YuYue.Model.xy_kq_temp modelTempNext = bllTemp.DataRowToModel(dtTemp.Rows[1]);
						_result.data2 = string.Concat(new string[]
						{
							modelTempNext.EventName,
							",",
							DateTime.Now.ToString("yyyy年MM月dd日"),
							" ",
							modelTempNext.StaTime.Value.ToString("HH:mm"),
							"-",
							modelTempNext.EndTime.Value.ToString("HH:mm")
						});
					}
				}
				if (_result.data2 == null)
				{
					for (int i = 1; i < 8; i++)
					{
						dtTemp = bllTemp.GetModelByPlace_Date(PlaceId, DateTime.Now.Date.AddDays((double)i));
						if (dtTemp != null && dtTemp.Rows.Count > 0)
						{
							YuYue.Model.xy_kq_temp modelTempNext2 = bllTemp.DataRowToModel(dtTemp.Rows[0]);
							_result.data2 = string.Concat(new string[]
							{
								modelTempNext2.EventName,
								"， ",
								DateTime.Now.AddDays((double)i).ToString("yyyy年MM月dd日"),
								" ",
								modelTempNext2.StaTime.Value.ToString("HH:mm"),
								"-",
								modelTempNext2.EndTime.Value.ToString("HH:mm")
							});
							break;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00013368 File Offset: 0x00011568
		public void submitTempKQ(HttpContext context)
		{
			string _strId = context.Request.QueryString["no"];
			string _placeId = context.Request.QueryString["placeId"];
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			Guid _PlaceId = Guid.Empty;
			if (!Guid.TryParse(_placeId, out _PlaceId))
			{
				_PlaceId = Guid.Empty;
			}
			YuYue.BLL.xy_kq_temp bllTemp = new YuYue.BLL.xy_kq_temp();
			YuYue.BLL.xy_kq_temp_record bllRecord = new YuYue.BLL.xy_kq_temp_record();
			Guid _userid = Guid.Empty;
			DataTable dtTemp = bllTemp.GetModelByPlace_Date(_PlaceId, DateTime.Now);
			if (dtTemp != null)
			{
				YuYue.Model.xy_kq_temp modelTemp = bllTemp.DataRowToModel(dtTemp.Rows[0]);
				if (!string.IsNullOrEmpty(_strId) && Guid.TryParse(_strId.Replace("_", "-"), out _userid) && new YuYue.BLL.xy_kq_temp_user().GetList(string.Format("AtteId='{0}' and UserId='{1}'", modelTemp.Id, _userid)).Tables[0].Rows.Count == 0)
				{
					_result.msg = "当前用户不存在或已被删除！" + _strId;
					context.Response.Write(JsonConvert.SerializeObject(_result));
					return;
				}
				if (bllRecord.GetAttendceUser(modelTemp.Id, _userid) == null)
				{
					int? tempType = modelTemp.TempType;
					int num = 1;
					DateTime dtBegin;
					DateTime dtEnd;
					if (tempType.GetValueOrDefault() == num & tempType != null)
					{
						dtBegin = modelTemp.StaTime.Value;
						dtEnd = modelTemp.EndTime.Value;
					}
					else
					{
						dtBegin = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + modelTemp.StaTime.Value.ToString("HH:mm"));
						dtEnd = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + modelTemp.EndTime.Value.ToString("HH:mm"));
					}
					if (DateTime.Now >= dtBegin && DateTime.Now <= dtEnd)
					{
						if (bllRecord.Add(new YuYue.Model.xy_kq_temp_record
						{
							Id = Guid.NewGuid(),
							ColumnId = modelTemp.ColumnId,
							ColumnPath = modelTemp.ColumnPath,
							AtteId = modelTemp.Id,
							UserId = _userid,
							Status = 1,
							SignTime = new DateTime?(DateTime.Now),
							PlaceId = _PlaceId,
							BrandsType = 99,
							UserType = 2
						}))
						{
							_result.msg = "考勤成功";
							_result.code = 1;
						}
					}
					else
					{
						_result.msg = "当前时间无需打卡";
					}
				}
				else
				{
					_result.msg = "已打卡";
				}
			}
			else
			{
				_result.msg = "当前地点没有考勤活动";
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00013650 File Offset: 0x00011850
		private void DeleteEcbBySeriaNo(HttpContext context)
		{
			DataResultMore _result = new DataResultMore();
			string _seriaNo = context.Request.QueryString["seriaNo"].ToString();
			if (!string.IsNullOrEmpty(_seriaNo))
			{
				YuYue.Model.xy_classbrands model_classbrands = this.bll_classbrands.GetModelBySeriaNo(_seriaNo);
				if (model_classbrands != null)
				{
					this.bll_classbrands.ResetBySeriaNo(_seriaNo);
					_result.code = 1;
				}
				else
				{
					_result.msg = "没有获取到班牌信息";
				}
			}
			else
			{
				_result.msg = "没有获取到班牌编号";
			}
			if (_result.code != 1)
			{
				LogerHelper.Error("设备初始化失败" + _seriaNo);
			}
			_result.code = 1;
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000136F8 File Offset: 0x000118F8
		private void SaveEcbInfo(HttpContext context)
		{
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			string uid = context.Request.QueryString["uid"];
			if (!string.IsNullOrEmpty(uid))
			{
				YuYue.BLL.xy_classbrands bllEcb = new YuYue.BLL.xy_classbrands();
				DataTable dtEcb = bllEcb.GetList(1, "SeriaNo='" + DataSecurity.FilterSqlKeyword(uid).Trim() + "'", "Id").Tables[0];
				if (dtEcb.Rows.Count > 0)
				{
					YuYue.Model.xy_classbrands model = bllEcb.GetModel(new Guid(dtEcb.Rows[0]["ID"].ToString()));
					Guid PlaceId;
					if (Guid.TryParse(context.Request.QueryString["id"], out PlaceId))
					{
						YuYue.Model.xy_place modelPlace = new YuYue.BLL.xy_place().GetModel(PlaceId);
						if (modelPlace != null)
						{
							model.PlaceId = PlaceId;
							model.Name = modelPlace.Name;
						}
					}
					int BrandType;
					if (int.TryParse(context.Request.QueryString["brandType"], out BrandType))
					{
						model.BrandsType = new int?(BrandType);
					}
					if (bllEcb.Update(model))
					{
						_result.code = 1;
					}
				}
				else
				{
					_result.msg = "设备信息未绑定!";
				}
			}
			else
			{
				_result.msg = "设备编号有误!";
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00013858 File Offset: 0x00011A58
		private void GetWebSorkct(HttpContext context)
		{
			Guid placeId;
			if (Guid.TryParse(context.Request.QueryString["id"], out placeId))
			{
				YuYue.Model.xy_place modelPlace = new YuYue.BLL.xy_place().GetModel(placeId);
				if (modelPlace != null)
				{
					DataTable dt = new YuYue.BLL.xy_classbrands().GetList(1, "[WebSorket],[Port]", "[xy_WebSorket]", " isenable=1 and Protocol='ws'", "ColumnId desc").Tables[0];
					if (dt.Rows.Count > 0)
					{
						string strIp = dt.Rows[0]["WebSorket"].ToString();
						HttpResponse response = context.Response;
						string str = strIp;
						string str2 = ":";
						object obj = dt.Rows[0]["Port"];
						response.Write(str + str2 + ((obj != null) ? obj.ToString() : null));
						return;
					}
				}
			}
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
			{
				YuYue.Model.sys_area modelArea = new YuYue.BLL.sys_area().GetModel(columnId);
				if (modelArea != null)
				{
					DataTable dt2 = new YuYue.BLL.xy_classbrands().GetList(1, "[WebSorket],[Port]", "[xy_WebSorket]", " isenable=1 and Protocol='ws'", "ColumnId desc").Tables[0];
					if (dt2.Rows.Count > 0)
					{
						string strIp2 = dt2.Rows[0]["WebSorket"].ToString();
						HttpResponse response2 = context.Response;
						string str3 = strIp2;
						string str4 = ":";
						object obj2 = dt2.Rows[0]["Port"];
						response2.Write(str3 + str4 + ((obj2 != null) ? obj2.ToString() : null));
						return;
					}
				}
			}
			context.Response.Write("");
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00013A04 File Offset: 0x00011C04
		public static bool ValidateIPAddress(string ipAddress)
		{
			Regex validipregex = new Regex("^((25[0-5]|2[0-4]\\d|((1\\d{2})|([1-9]?\\d)))\\.){3}(25[0-5]|2[0-4]\\d|((1\\d{2})|([1-9]?\\d)))$");
			return ipAddress != "" && validipregex.IsMatch(ipAddress.Trim());
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00013A3C File Offset: 0x00011C3C
		private void CheckVersion(HttpContext context)
		{
			string str_return = "{\"code\":0,\"msg\":\"已是最新版本！\"}";
			string _appid = context.Request.QueryString["appid"];
			string _client = context.Request.QueryString["client"];
			string uid = context.Request.QueryString["uid"];
			try
			{
				Version _clientVer;
				if (!Version.TryParse(context.Request.QueryString["version"], out _clientVer))
				{
					_clientVer = Version.Parse("1.0");
				}
				if (!string.IsNullOrEmpty(uid))
				{
					YuYue.BLL.xy_classbrands bllEcb = new YuYue.BLL.xy_classbrands();
					YuYue.Model.xy_classbrands modelecb = bllEcb.GetModelBySeriaNo(DataSecurity.FilterSqlKeyword(uid).Trim());
					if (modelecb != null && _appid == "FaceModel" && modelecb.FaceModelVersion != context.Request.QueryString["version"])
					{
						modelecb.FaceModelVersion = context.Request.QueryString["version"];
						bllEcb.Update(modelecb);
					}
					else if (modelecb != null && _appid != "FaceModel" && modelecb.Version != context.Request.QueryString["version"])
					{
						modelecb.Version = context.Request.QueryString["version"];
						bllEcb.Update(modelecb);
					}
				}
				YuYue.BLL.xy_app_version bll = new YuYue.BLL.xy_app_version();
				int columnId;
				YuYue.Model.xy_app_version model;
				if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
				{
					model = bll.GetModel(_appid, _client, columnId);
				}
				else
				{
					model = bll.GetModel(_appid, _client, 1);
				}
				if (model != null)
				{
					Version _serverVer = new Version(model.version);
					if (_serverVer > _clientVer)
					{
						str_return = string.Format("{{ \"code\": 1, \"version\": \"{0}\",\"title\": \"{1}\",\"note\":\"{2}\",\"url\": \"{3}\"}}", new object[]
						{
							model.version,
							model.title,
							model.note,
							model.url
						});
						string[] array = new string[7];
						array[0] = uid;
						array[1] = "(";
						array[2] = _appid;
						array[3] = "更新)";
						int num = 4;
						Version version = _clientVer;
						array[num] = ((version != null) ? version.ToString() : null);
						array[5] = "更新版本号:";
						array[6] = model.version;
						LogerHelper.Error(string.Concat(array));
					}
					else
					{
						str_return = string.Format("{{\"code\":0, \"version\": \"{0}\",\"msg\":\"已是最新版本！\"}}", model.version);
					}
				}
			}
			catch (Exception ex)
			{
				str_return = "{\"code\":-1,\"msg\":\"检查更新失败！" + ex.StackTrace + "\"}";
				LogerHelper.Error(string.Concat(new string[]
				{
					uid,
					"(",
					_appid,
					")更新",
					context.Request.QueryString["version"],
					"检查更新失败:",
					ex.StackTrace
				}));
			}
			finally
			{
				context.Response.Write(str_return);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00013D44 File Offset: 0x00011F44
		private void GetClassBrandInfo(HttpContext context)
		{
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			string _seriaNo = context.Request.QueryString["seriaNo"].ToString();
			string _url = context.Request.QueryString["url"].ToString();
			if (!string.IsNullOrEmpty(_seriaNo))
			{
				YuYue.Model.xy_classbrands model_classbrands = this.bll_classbrands.GetModelBySeriaNo(_seriaNo);
				if (model_classbrands != null)
				{
					_result.code = 1;
					_result.data = model_classbrands;
				}
				else
				{
					_result.code = 0;
					_result.msg = "没有获取到班牌绑定信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00013DE0 File Offset: 0x00011FE0
		private void AddFaceLog(HttpContext context)
		{
			string _seriaNo = context.Request.QueryString["seriaNo"].ToString();
			int success;
			int failed;
			if (int.TryParse(context.Request.QueryString["success"], out success) && int.TryParse(context.Request.QueryString["failed"], out failed) && !string.IsNullOrEmpty(_seriaNo))
			{
				YuYue.Model.xy_classbrands model_classbrands = this.bll_classbrands.GetModelBySeriaNo(_seriaNo);
				if (model_classbrands != null)
				{
					YuYue.Model.face_logs modelFacelog = new YuYue.Model.face_logs();
					modelFacelog.ColumnId = model_classbrands.ColumnId;
					modelFacelog.ColumnPath = model_classbrands.ColumnPath;
					modelFacelog.CreateDate = new DateTime?(DateTime.Now);
					modelFacelog.FailedNum = new int?(failed);
					modelFacelog.SeriaNo = _seriaNo;
					modelFacelog.SucessNum = new int?(success);
					modelFacelog.TotalNum = new int?(success + failed);
					modelFacelog.Comment = DataSecurity.FilterSqlKeyword(context.Request.QueryString["comment"]);
					new YuYue.BLL.face_logs().Add(modelFacelog);
				}
			}
			string users = context.Request.Form["users"];
			if (!string.IsNullOrEmpty(users))
			{
				LogerHelper.Error("失败users:" + users);
				string ids = "'" + string.Join("','", users.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries)) + "'";
				YuYue.BLL.face_lib bll_face_Lib = new YuYue.BLL.face_lib();
				bll_face_Lib.ChangeStatus(ids);
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00013F6C File Offset: 0x0001216C
		private void UpLoadLog(HttpContext context)
		{
			try
			{
				HttpPostedFile file = context.Request.Files["log"];
				string no = context.Request.Form["no"];
				LogerHelper.Error("UpLoadLog:" + no);
				if (!string.IsNullOrEmpty(no))
				{
					string mapPath = context.Server.MapPath("/");
					string uploadPath = "/logs/";
					if (!Directory.Exists(mapPath + uploadPath))
					{
						Directory.CreateDirectory(mapPath + uploadPath);
					}
					string _fileExt = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
					string filePath = uploadPath + no + DateTime.Now.ToString("yyyyMMddHHmmsss") + ".txt";
					file.SaveAs(mapPath + filePath);
					LogerHelper.Error("UpLoadLog:" + mapPath + filePath);
					context.Response.Write(filePath);
				}
			}
			catch (Exception ex)
			{
				LogerHelper.Error("UpLoadLog:" + ex.Message);
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0001408C File Offset: 0x0001228C
		private void GetRebootConfig(HttpContext context)
		{
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			Dictionary<string, string> dictTimes = new Dictionary<string, string>();
			string _seriaNo = context.Request.QueryString["SeriaNo"];
			string strtime = context.Request.QueryString["timestamp"];
			long ltime;
			if (!string.IsNullOrEmpty(_seriaNo) && long.TryParse(strtime, out ltime))
			{
				this.EcbNow = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds((double)ltime).ToLocalTime();
				DataTable dt_classbrands = this.bll_classbrands.GetList(1, "SeriaNo='" + _seriaNo + "'", "LastEditTime desc").Tables[0];
				if (dt_classbrands.Rows.Count > 0)
				{
					int brandsType = (int)dt_classbrands.Rows[0]["BrandsType"];
					Guid PlaceId = (Guid)dt_classbrands.Rows[0]["PlaceId"];
					int columnId = (int)dt_classbrands.Rows[0]["ColumnId"];
					if (this.bll_reboot_time.ExistReboot(PlaceId, brandsType, columnId))
					{
						dictTimes = this.GetNextTime(this.EcbNow, dictTimes, brandsType, PlaceId, columnId, 0);
					}
					else
					{
						_result.msg = "未找到该班牌常规开关机数据";
					}
					DataTable dtOnceOff = this.bll_reboot_once.GetOffByDay(this.EcbNow, PlaceId, brandsType, columnId).Tables[0];
					if (!string.IsNullOrEmpty(dtOnceOff.Rows[0]["BootTime"].ToString()) && !string.IsNullOrEmpty(dtOnceOff.Rows[0]["OffTime"].ToString()))
					{
						if (dictTimes.ContainsKey("BootTime"))
						{
							if (DateTime.Parse(dictTimes["BootTime"]) < Convert.ToDateTime(dtOnceOff.Rows[0]["BootTime"]))
							{
								dictTimes["BootTime"] = Convert.ToDateTime(dtOnceOff.Rows[0]["BootTime"]).ToString("yyyy-MM-dd HH:mm:ss");
							}
						}
						else
						{
							dictTimes.Add("BootTime", Convert.ToDateTime(dtOnceOff.Rows[0]["BootTime"]).ToString("yyyy-MM-dd HH:mm:ss"));
						}
					}
					if (dictTimes.Count > 0)
					{
						_result.code = 1;
						if (!dictTimes.ContainsKey("OffTime"))
						{
							_result.data1 = 1;
						}
						else if (dictTimes.ContainsKey("BootTime") && Convert.ToDateTime(dictTimes["OffTime"]) > Convert.ToDateTime(dictTimes["BootTime"]))
						{
							_result.data1 = 1;
						}
						_result.data = dictTimes;
					}
				}
				else
				{
					_result.msg = "未找到该班牌的开关机规则";
				}
			}
			else
			{
				_result.msg = "未获取到班牌编号";
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000143A8 File Offset: 0x000125A8
		public Dictionary<string, string> GetNextTime(DateTime toDay, Dictionary<string, string> dictTimes, int brandsType, Guid classId, int columnId, int Count)
		{
			Count++;
			int _weekDay = Convert.ToInt32(toDay.DayOfWeek);
			if (_weekDay == 0)
			{
				_weekDay = 7;
			}
			DataTable dt_reboot_time = this.bll_reboot_time.GetRebootByDate(toDay, _weekDay, classId, brandsType, columnId).Tables[0];
			if (!dictTimes.ContainsKey("BootTime") && !string.IsNullOrEmpty(dt_reboot_time.Rows[0]["BootTime"].ToString()))
			{
				DateTime _BootTime = Convert.ToDateTime(dt_reboot_time.Rows[0]["BootTime"].ToString());
				if (_BootTime > this.EcbNow)
				{
					dictTimes.Add("BootTime", Convert.ToDateTime(dt_reboot_time.Rows[0]["BootTime"]).ToString("yyyy-MM-dd HH:mm:ss"));
				}
			}
			if (!dictTimes.ContainsKey("OffTime") && !string.IsNullOrEmpty(dt_reboot_time.Rows[0]["OffTime"].ToString()))
			{
				DateTime _OffTime = Convert.ToDateTime(dt_reboot_time.Rows[0]["OffTime"]);
				if (_OffTime > this.EcbNow)
				{
					dictTimes.Add("OffTime", Convert.ToDateTime(dt_reboot_time.Rows[0]["OffTime"]).ToString("yyyy-MM-dd HH:mm:ss"));
				}
			}
			if (dictTimes.Count < 2 && Count < 90)
			{
				this.GetNextTime(toDay.Date.AddDays(1.0), dictTimes, brandsType, classId, columnId, Count);
			}
			return dictTimes;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0001454C File Offset: 0x0001274C
		private void getEcbMode(HttpContext context, int Type)
		{
			DataResultMore _result = new DataResultMore();
			_result.code = 0;
			string where = "1=2";
			Guid _id;
			if (Guid.TryParse(context.Request.QueryString["id"], out _id))
			{
				where = string.Format("type='{0}' and StarTime <= GETDATE() AND GETDATE() <= EndTime AND ( ids='0' OR CHARINDEX('{1}',ids)>0)  and ColumnId in(select ColumnId from xy_place where id='{1}')", Type, _id);
			}
			DataTable dt = new YuYue.BLL.xy_welcome_message().GetList(1, where, "StarTime desc").Tables[0];
			if (dt.Rows.Count > 0)
			{
				_result.data = dt.Rows[0]["MessageContent"];
				_result.code = 1;
				if (dt.Columns.Contains("IsIndex"))
				{
					_result.data1 = dt.Rows[0]["IsIndex"];
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00014630 File Offset: 0x00012830
		private void GetLabAdmin(HttpContext context)
		{
			DataResult _result = new DataResult();
			_result.code = 200;
			_result.msg = "操作成功";
			try
			{
				string columnId = context.Request.QueryString["columnId"].ToString();
				if (!string.IsNullOrEmpty(columnId))
				{
					DataTable dtLabAdmin = new YuYue.BLL.auth_userInfo().GetList("ColumnId='" + columnId + "' and RoleIds like '%'+(select top 1 CAST(Id as nvarchar(50)) from auth_Role where RoleKey='labadmin')+'%'").Tables[0];
					if (dtLabAdmin.Rows.Count > 0)
					{
						_result.data = dtLabAdmin;
					}
				}
			}
			catch (Exception ex)
			{
				_result.code = 500;
				_result.msg = "发生错误：" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00014700 File Offset: 0x00012900
		public void ReceiveOpenRecord(HttpContext context)
		{
			DataResult _result = new DataResult();
			_result.code = 200;
			try
			{
				Guid PlaceId = Guid.Empty;
				DateTime OpenTime = DateTime.Now;
				int ColumnId = 0;
				Guid UserId;
				Guid.TryParse(context.Request.QueryString["UserId"], out UserId);
				Guid.TryParse(context.Request.QueryString["PlaceId"], out PlaceId);
				int IsAdmin;
				int.TryParse(context.Request.QueryString["IsAdmin"], out IsAdmin);
				int UserType;
				int.TryParse(context.Request.QueryString["UserType"], out UserType);
				int.TryParse(context.Request.QueryString["ColumnId"], out ColumnId);
				string SerialNo = context.Request.QueryString["SerialNo"];
				if (!string.IsNullOrEmpty(context.Request.QueryString["OpenTime"]))
				{
					OpenTime = Convert.ToDateTime(context.Request.QueryString["OpenTime"]);
				}
				if (ColumnId != 0 && UserId != Guid.Empty)
				{
					YuYue.Model.sys_area modelAreas = new YuYue.BLL.sys_area().GetModel(ColumnId);
					if (modelAreas != null)
					{
						YuYue.Model.xy_door_open_record modelOpenRecord = new YuYue.Model.xy_door_open_record();
						modelOpenRecord.ColumnId = ColumnId;
						modelOpenRecord.ColumnPath = modelAreas.AreaPath;
						modelOpenRecord.UserId = UserId;
						modelOpenRecord.PlaceId = PlaceId;
						modelOpenRecord.OpenTime = new DateTime?(OpenTime);
						modelOpenRecord.IsAdmin = IsAdmin;
						modelOpenRecord.UserType = UserType;
						modelOpenRecord.SerialNo = SerialNo;
						if (new YuYue.BLL.xy_door_open_record().Add(modelOpenRecord))
						{
							_result.msg = "操作成功！";
						}
						else
						{
							_result.msg = "操作失败！";
							_result.code = 500;
						}
					}
					else
					{
						_result.msg = "参数不正确！";
						_result.code = 500;
					}
				}
				else
				{
					_result.msg = "参数不正确！";
					_result.code = 500;
				}
			}
			catch (Exception ex)
			{
				_result.code = 500;
				_result.msg = "发生错误：" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(_result));
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000059 RID: 89
		private YuYue.BLL.xy_classbrands bll_classbrands = new YuYue.BLL.xy_classbrands();

		// Token: 0x0400005A RID: 90
		private YuYue.BLL.xy_reboot_time bll_reboot_time = new YuYue.BLL.xy_reboot_time();

		// Token: 0x0400005B RID: 91
		private YuYue.BLL.xy_reboot_once bll_reboot_once = new YuYue.BLL.xy_reboot_once();

		// Token: 0x0400005C RID: 92
		private YuYue.BLL.auth_userInfo bllUser = new YuYue.BLL.auth_userInfo();

		// Token: 0x0400005D RID: 93
		private YuYue.BLL.xy_kq_temp_user bll_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();

		// Token: 0x0400005E RID: 94
		private YuYue.BLL.xy_kq_temp bll_kq_temp = new YuYue.BLL.xy_kq_temp();

		// Token: 0x0400005F RID: 95
		public DateTime EcbNow;
	}
}
