using System;
using System.Data;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x02000028 RID: 40
	public class sign_attend : IHttpHandler
	{
		// Token: 0x0600016D RID: 365 RVA: 0x000196D0 File Offset: 0x000178D0
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "活动接口";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getSignModel"))
			{
				if (_action == "SignInAttend")
				{
					result = this.SignInAttend(context);
					result.name = "签到";
				}
			}
			else
			{
				result = this.getSignModel(context);
				result.name = "获取签到前数据";
			}
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00019770 File Offset: 0x00017970
		private DataResult getSignModel(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("activityId"));
				Guid _placeId = new Guid(Utils.GetQueryString("placeId"));
				result.data = new YuYue.BLL.xy_kq_temp().GetModel(_id);
				result.data1 = new YuYue.BLL.xy_place().GetModel(_placeId);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00019814 File Offset: 0x00017A14
		private DataResult SignInAttend(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "签到成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("activityId"));
				Guid _placeId = new Guid(Utils.GetFormString("placeId"));
				string _cname = Utils.GetFormString("CName");
				string _mobilePhone = Utils.GetFormString("MobilePhone");
				DateTime _nowTime = DateTime.Now;
				YuYue.Model.xy_kq_temp modelKqTemp = new YuYue.BLL.xy_kq_temp().GetModel(_id);
				if (modelKqTemp != null)
				{
					bool isAddUser = false;
					YuYue.Model.auth_userInfo modelUser = new YuYue.BLL.auth_userInfo().GetModel(_mobilePhone);
					Guid guid;
					if (modelUser != null)
					{
						YuYue.BLL.xy_kq_temp_user xy_kq_temp_user = new YuYue.BLL.xy_kq_temp_user();
						string[] array = new string[5];
						array[0] = "AtteId='";
						int num = 1;
						guid = _id;
						array[num] = guid.ToString();
						array[2] = "' AND UserId='";
						array[3] = modelUser.Id.ToString();
						array[4] = "' and MobilePhone=''";
						DataTable dtUser = xy_kq_temp_user.GetList(string.Concat(array)).Tables[0];
						if (dtUser.Rows.Count > 0)
						{
							YuYue.Model.xy_kq_temp_user modelTempUser = new YuYue.BLL.xy_kq_temp_user().DataRowToModel(dtUser.Rows[0]);
							modelTempUser.MobilePhone = modelUser.MobilePhone;
							new YuYue.BLL.xy_kq_temp_user().Update(modelTempUser);
						}
					}
					YuYue.BLL.xy_kq_temp_user xy_kq_temp_user2 = new YuYue.BLL.xy_kq_temp_user();
					string[] array2 = new string[5];
					array2[0] = "AtteId='";
					int num2 = 1;
					guid = _id;
					array2[num2] = guid.ToString();
					array2[2] = "' AND MobilePhone='";
					array2[3] = _mobilePhone;
					array2[4] = "'";
					DataTable dtKqUser = xy_kq_temp_user2.GetList(string.Concat(array2)).Tables[0];
					if (dtKqUser.Rows.Count == 0)
					{
						int? num3 = modelKqTemp.IsOpenness;
						int num4 = 0;
						if (num3.GetValueOrDefault() <= num4 & num3 != null)
						{
							result.code = 500;
							result.msg = "不允许外来人员签到！";
							return result;
						}
						isAddUser = true;
					}
					DateTime dtBegin = DateTime.Now.AddDays(-1.0);
					DateTime dtEnd = DateTime.Now.AddDays(-1.0);
					modelKqTemp.StaDate = new DateTime?((modelKqTemp.StaDate.Value > DateTime.Now) ? modelKqTemp.StaDate.Value : DateTime.Now);
					YuYue.BLL.xy_kq_temp xy_kq_temp = new YuYue.BLL.xy_kq_temp();
					string fileName = "SignTime,UserId,UserType";
					string str = "AtteId='";
					guid = _id;
					DataTable dtKqRecord = xy_kq_temp.GetList(fileName, str + guid.ToString() + "'", "xy_kq_temp_record a").Tables[0];
					DateTime date = modelKqTemp.StaDate.Value;
					while (date <= modelKqTemp.EndDate)
					{
						int? num3 = modelKqTemp.TempType;
						int num4 = 1;
						if (num3.GetValueOrDefault() == num4 & num3 != null)
						{
							dtBegin = modelKqTemp.StaTime.Value;
							dtEnd = modelKqTemp.EndTime.Value;
							break;
						}
						num3 = modelKqTemp.TempType;
						num4 = 2;
						if (num3.GetValueOrDefault() == num4 & num3 != null)
						{
							dtBegin = DateTime.Parse(date.ToString("yyyy-MM-dd ") + modelKqTemp.StaTime.Value.ToString("HH:mm"));
							dtEnd = DateTime.Parse(date.ToString("yyyy-MM-dd ") + modelKqTemp.EndTime.Value.ToString("HH:mm"));
							break;
						}
						if (!string.IsNullOrEmpty(modelKqTemp.WeekDays))
						{
							int nowWeek = (int)date.DayOfWeek;
							nowWeek = ((nowWeek == 0) ? 7 : nowWeek);
							if (modelKqTemp.WeekDays.Contains(nowWeek.ToString()))
							{
								dtBegin = DateTime.Parse(date.ToString("yyyy-MM-dd ") + modelKqTemp.StaTime.Value.ToString("HH:mm"));
								dtEnd = DateTime.Parse(date.ToString("yyyy-MM-dd ") + modelKqTemp.EndTime.Value.ToString("HH:mm"));
								break;
							}
						}
						date = date.AddDays(1.0);
					}
					if (dtBegin <= DateTime.Now && DateTime.Now <= dtEnd)
					{
						Guid _userId = Guid.NewGuid();
						int _userType = 3;
						if (!isAddUser)
						{
							_userId = new Guid(dtKqUser.Rows[0]["UserId"].ToString());
							_userType = Convert.ToInt32(dtKqUser.Rows[0]["UserType"].ToString());
						}
						DataTable dataTable = dtKqRecord;
						string[] array3 = new string[5];
						array3[0] = "SignTime>=#";
						array3[1] = DateTime.Now.ToString("yyyy-MM-dd");
						array3[2] = "# and UserId='";
						int num5 = 3;
						guid = _userId;
						array3[num5] = guid.ToString();
						array3[4] = "'";
						DataRow[] drRecord = dataTable.Select(string.Concat(array3));
						int? num3 = modelKqTemp.LimitNumber;
						int num4 = 0;
						if (num3.GetValueOrDefault() > num4 & num3 != null)
						{
							int num6 = dtKqRecord.Select("UserType=3").Length;
							num3 = modelKqTemp.LimitNumber;
							if (num6 > num3.GetValueOrDefault() & num3 != null)
							{
								result.code = 500;
								result.msg = "活动名额已满，无法签到！";
								goto IL_6AE;
							}
						}
						if (drRecord.Length == 0)
						{
							YuYue.Model.xy_kq_temp_record modelRecord = new YuYue.Model.xy_kq_temp_record();
							modelRecord.Id = Guid.NewGuid();
							modelRecord.ColumnId = modelKqTemp.ColumnId;
							modelRecord.ColumnPath = modelKqTemp.ColumnPath;
							modelRecord.AtteId = modelKqTemp.Id;
							modelRecord.UserId = _userId;
							modelRecord.Status = 1;
							modelRecord.SignTime = new DateTime?(_nowTime);
							modelRecord.PlaceId = _placeId;
							modelRecord.BrandsType = 99;
							modelRecord.UserType = _userType;
							if (new YuYue.BLL.xy_kq_temp_record().Add(modelRecord))
							{
								if (isAddUser)
								{
									this.AddRecord(modelKqTemp, _userId, _cname, _mobilePhone, 3);
								}
								result.data = modelKqTemp;
								YuYue.Model.xy_place modelPlace = new YuYue.BLL.xy_place().GetModel(_placeId);
								if (modelPlace != null)
								{
									result.data1 = modelPlace.Name;
								}
								result.data2 = _nowTime;
							}
						}
						else
						{
							result.code = 500;
							result.msg = "你已签到！";
						}
					}
					else
					{
						result.code = 500;
						result.msg = "当前时间无需签到！";
					}
				}
				else
				{
					result.code = 500;
					result.msg = "活动不存在！";
				}
				IL_6AE:;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00019F18 File Offset: 0x00018118
		private void AddRecord(YuYue.Model.xy_kq_temp model_temp, Guid userId, string cname, string mobilePhone, int type)
		{
			YuYue.Model.xy_kq_temp_user modelUser = new YuYue.Model.xy_kq_temp_user();
			modelUser.ColumnId = model_temp.ColumnId;
			modelUser.ColumnPath = model_temp.ColumnPath;
			modelUser.AtteId = model_temp.Id;
			modelUser.UserId = userId;
			modelUser.UserType = type;
			modelUser.CName = cname;
			modelUser.MobilePhone = mobilePhone;
			new YuYue.BLL.xy_kq_temp_user().Add(modelUser);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
