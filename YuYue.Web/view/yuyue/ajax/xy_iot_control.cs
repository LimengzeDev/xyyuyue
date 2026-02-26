using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000012 RID: 18
	public class xy_iot_control : AuthBaseHandler
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00005A7C File Offset: 0x00003C7C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _ModuleName = "物联控制-";
			string _action = context.Request.QueryString["action"];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(_action);
			if (num <= 3068628806U)
			{
				if (num <= 1335655167U)
				{
					if (num != 878612202U)
					{
						if (num == 1335655167U)
						{
							if (_action == "getList")
							{
								result = this.getList(context);
								result.name = "获取科普牌列表数据";
							}
						}
					}
					else if (_action == "Del")
					{
						result = this.Del(context);
						result.name = "删除科普牌";
					}
				}
				else if (num != 1934674986U)
				{
					if (num != 2422235357U)
					{
						if (num == 3068628806U)
						{
							if (_action == "getActivity")
							{
								_ModuleName = "考勤统计-";
								result = this.getActivity(context);
								result.name = "获取可选活动下拉列表";
							}
						}
					}
					else if (_action == "ChangeTest")
					{
						result = this.ChangeTest(context);
						result.name = "更改科普牌为测试机或正式使用";
					}
				}
				else if (_action == "getArea")
				{
					result = this.GetArea(context);
					result.name = "获取地区列表";
				}
			}
			else if (num <= 3707741108U)
			{
				if (num != 3236278370U)
				{
					if (num != 3571550177U)
					{
						if (num == 3707741108U)
						{
							if (_action == "Admin")
							{
								result = this.Admin(context);
								result.name = "获取登陆人员角色 ";
							}
						}
					}
					else if (_action == "getChart")
					{
						result = this.GetCharts(context);
						_ModuleName = "考勤统计-";
						result.name = "获取考勤统计图表数据";
					}
				}
				else if (_action == "upadte")
				{
					result = this.Update(context);
					result.name = "更新科普牌信息";
				}
			}
			else if (num != 3866682986U)
			{
				if (num != 3992389209U)
				{
					if (num == 4097543988U)
					{
						if (_action == "getSelectPalce")
						{
							result = this.GetSelectPlace(context);
							result.name = "获取科普牌绑定地点列表";
						}
					}
				}
				else if (_action == "EcbInfo")
				{
					result = this.EcbInfo(context);
					result.name = "获取websorect连接地址 ";
				}
			}
			else if (_action == "getSeriaNo")
			{
				result = this.GetSeriaNo(context);
				result.name = "获取科普牌编号 ";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00005D84 File Offset: 0x00003F84
		private DataResult getActivity(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				StringBuilder _strWhere = new StringBuilder("BrandsType=99 and ColumnId='" + base.ColumnId.ToString() + "'  and TempStatus=1 AND StaDate < GETDATE() AND Id IN (SELECT AtteId FROM xy_kq_temp_user) ");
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

		// Token: 0x06000086 RID: 134 RVA: 0x00005E34 File Offset: 0x00004034
		private DataResult Admin(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				result.data = new YuYue.BLL.auth_userInfo().GetRoleLevels(base.UserId);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005EAC File Offset: 0x000040AC
		private DataResult getList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _onLine = Utils.GetQueryString("ddlLine");
				string _hidonSeriaNo = Utils.GetQueryString("hidonSeriaNo");
				string _hidoffSeriaNo = Utils.GetQueryString("hidoffSeriaNo");
				string _keyword = Utils.GetQueryString("txtSearch");
				string _strWhere = this.GetStrWhere(_onLine, _keyword, _hidonSeriaNo, _hidoffSeriaNo);
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "SeriaNo", out count, _strWhere.ToString(), "a.*,e.Name as placeName ,b.MergerName,CASE WHEN a.IsTest =1 THEN '测试使用' ELSE '正式使用' END StatuText ", "dbo.xy_classbrands a  left join xy_place e on a.PlaceId=e.Id LEFT JOIN sys_area b ON a.ColumnId = b.AreaId ").Tables[0];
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

		// Token: 0x06000088 RID: 136 RVA: 0x00005FA4 File Offset: 0x000041A4
		private string GetStrWhere(string onLine, string keyword, string hidonSeriaNo, string hidoffSeriaNo)
		{
			string _strWhere = "((BrandsType =99  and a.ColumnId=" + base.ColumnId.ToString() + ")";
			if (new YuYue.BLL.auth_userInfo().GetRoleLevels(base.UserId).Contains(1.ToString()))
			{
				_strWhere += " or ( a.ColumnId =0 ))";
			}
			else
			{
				_strWhere += ") ";
			}
			if (onLine == "1")
			{
				if (!string.IsNullOrEmpty(hidonSeriaNo))
				{
					string onSeriaNo = hidonSeriaNo.Substring(0, hidonSeriaNo.Length - 1);
					_strWhere = _strWhere + " AND SeriaNo in ('" + onSeriaNo.Replace("|", "','") + "')";
				}
				else
				{
					_strWhere += " AND 1=2";
				}
			}
			if (onLine == "2")
			{
				if (!string.IsNullOrEmpty(hidoffSeriaNo))
				{
					string offSeriaNo = hidoffSeriaNo.Substring(0, hidoffSeriaNo.Length - 1);
					_strWhere = _strWhere + " AND SeriaNo in ('" + offSeriaNo.Replace("|", "','") + "')";
				}
				else
				{
					_strWhere += " AND 1=2";
				}
			}
			if (!string.IsNullOrEmpty(keyword.Trim()))
			{
				_strWhere += string.Format(" AND (  a.Name like '%{0}%'  OR  charindex('{0}',SeriaNo)>0) ", DataSecurity.FilteSQLStrAll(keyword.Trim()));
			}
			return _strWhere;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000060E0 File Offset: 0x000042E0
		private DataResult EcbInfo(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				DataTable dt = new DataTable();
				if (base.ColumnId != 0)
				{
					dt = this.bllWebSorket.GetList(1, "IsEnable=1 and Protocol='ws' ", "ColumnId").Tables[0];
				}
				foreach (object obj in dt.Rows)
				{
					DataRow item = (DataRow)obj;
					result.data = item["WebSorket"].ToString() + ":" + item["Port"].ToString();
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000061E8 File Offset: 0x000043E8
		private DataResult Del(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				if (!this.bllClassBrande.Delete(new Guid(_id)))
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

		// Token: 0x0600008B RID: 139 RVA: 0x0000627C File Offset: 0x0000447C
		private DataResult ChangeTest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				this.modelClassBrande = this.bllClassBrande.GetModel(new Guid(_id));
				if (this.modelClassBrande != null)
				{
					int? isTest = this.modelClassBrande.IsTest;
					int num = 1;
					if (isTest.GetValueOrDefault() == num & isTest != null)
					{
						this.modelClassBrande.IsTest = new int?(0);
					}
					else
					{
						this.modelClassBrande.IsTest = new int?(1);
					}
					if (!this.bllClassBrande.Update(this.modelClassBrande))
					{
						result.code = 400;
						result.msg = "操作失败";
					}
				}
				else
				{
					result.code = 400;
					result.msg = "参数错误";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00006390 File Offset: 0x00004590
		private DataResult GetSeriaNo(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string SeriaNo = "";
				string _onLine = Utils.GetQueryString("ddlLine");
				string _hidonSeriaNo = Utils.GetQueryString("hidonSeriaNo");
				string _hidoffSeriaNo = Utils.GetQueryString("hidoffSeriaNo");
				string _keyword = Utils.GetQueryString("txtSearch");
				DataTable dtdlClassBrande = this.bllClassBrande.GetBrandList("dbo.xy_classbrands a  left join xy_place e on a.PlaceId=e.Id", this.GetStrWhere(_onLine, _keyword, _hidonSeriaNo, _hidoffSeriaNo)).Tables[0];
				foreach (object obj in dtdlClassBrande.Rows)
				{
					DataRow item = (DataRow)obj;
					SeriaNo = SeriaNo + item["SeriaNo"].ToString() + "|";
				}
				if (!string.IsNullOrEmpty(SeriaNo))
				{
					SeriaNo = SeriaNo.Substring(0, SeriaNo.Length - 1);
				}
				result.data = SeriaNo;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000064D8 File Offset: 0x000046D8
		private DataResult GetSelectPlace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				string _Id = Utils.GetQueryString("Id");
				Guid Id = Guid.Empty;
				StringBuilder _strWhere = new StringBuilder("CategoryCode=99 ");
				_strWhere.Append(" and ColumnId='" + base.ColumnId.ToString() + "'");
				string filed = "*";
				if (Guid.TryParse(_Id, out Id))
				{
					string str = "*,(select COUNT(1)  from xy_classbrands where  Id='";
					Guid guid = Id;
					filed = str + guid.ToString() + "' and PlaceId like '%'+CAST(a.Id as nvarchar(80))+'%') as isSelect ";
				}
				DataTable dt = this.bll_place.GetAllList(filed, _strWhere.ToString() + " order by SortID").Tables[0];
				result.data = dt;
				result.count = this.bll_place.GetRecordCount(_strWhere.ToString());
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000065F8 File Offset: 0x000047F8
		private DataResult Update(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _Id = Utils.GetQueryString("Id");
				Guid Id = Guid.Empty;
				string _placeId = Utils.GetFormString("PlaceId");
				Guid PlaceId = Guid.Empty;
				string _name = Utils.GetFormString("name");
				string _provinceCode = Utils.GetFormString("provinceCode");
				string _cityCode = Utils.GetFormString("cityCode");
				string _countyCode = Utils.GetFormString("countyCode");
				if (Guid.TryParse(_Id, out Id) && Guid.TryParse(_placeId, out PlaceId))
				{
					this.modelClassBrande = this.bllClassBrande.GetModel(Id);
					if (this.modelClassBrande != null)
					{
						this.modelClassBrande.Name = Utils.FilterSqlStrAll(_name.Trim());
						this.modelClassBrande.PlaceId = PlaceId;
						this.modelClassBrande.LastEditTime = new DateTime?(DateTime.Now);
						this.modelClassBrande.BrandsType = new int?(int.Parse(this.bll_place.GetModel(this.modelClassBrande.PlaceId).CategoryCode));
						this.modelClassBrande.ColumnId = new int?(base.ColumnId);
						this.modelClassBrande.ColumnPath = base.ColumnPath;
						if (!string.IsNullOrEmpty(_provinceCode))
						{
							this.sys_Area = this.bll_area.GetModelByCode(_provinceCode);
							if (this.sys_Area != null)
							{
								this.modelClassBrande.ColumnId = new int?(this.sys_Area.AreaId);
								this.modelClassBrande.ColumnPath = this.sys_Area.AreaPath;
							}
						}
						if (!string.IsNullOrEmpty(_cityCode))
						{
							this.sys_Area = this.bll_area.GetModelByCode(_cityCode);
							if (this.sys_Area != null)
							{
								this.modelClassBrande.ColumnId = new int?(this.sys_Area.AreaId);
								this.modelClassBrande.ColumnPath = this.sys_Area.AreaPath;
							}
						}
						if (!string.IsNullOrEmpty(_countyCode))
						{
							this.sys_Area = this.bll_area.GetModelByCode(_countyCode);
							if (this.sys_Area != null)
							{
								this.modelClassBrande.ColumnId = new int?(this.sys_Area.AreaId);
								this.modelClassBrande.ColumnPath = this.sys_Area.AreaPath;
							}
						}
						this.bllClassBrande.Update(this.modelClassBrande);
					}
					else
					{
						result.code = 500;
						result.msg = "发生错误：会议牌不存在！";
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

		// Token: 0x0600008F RID: 143 RVA: 0x000068AC File Offset: 0x00004AAC
		private DataResultMore GetArea(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				DataTable dataTable = this.bll_area.GetList(string.Concat(new string[]
				{
					"AreaPath LIKE '",
					base.ColumnPath.Split(new char[]
					{
						'|'
					})[0],
					"|%' or AreaPath = '",
					base.ColumnPath.Split(new char[]
					{
						'|'
					})[0],
					"'"
				})).Tables[0];
				if (new YuYue.BLL.auth_userInfo().GetRoleLevels(base.UserId).Contains(1.ToString()))
				{
					dataTable = this.bll_area.GetList("1=1").Tables[0];
				}
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					result.data = (from row in dataTable.Select("AreaDepth = 1")
					select new
					{
						Code = row["Code"],
						Name = row["Name"]
					}).ToDictionary(item => item.Code, item => item.Name);
					result.data1 = (from row in dataTable.Select("AreaDepth = 2")
					select new
					{
						Code = row["Code"],
						Name = row["Name"]
					}).ToDictionary(item => item.Code, item => item.Name);
					result.data2 = (from row in dataTable.Select("AreaDepth = 3")
					select new
					{
						Code = row["Code"],
						Name = row["Name"]
					}).ToDictionary(item => item.Code, item => item.Name);
				}
				else
				{
					result.code = 400;
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00006B50 File Offset: 0x00004D50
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
				int usercount = xy_kq_temp_user.GetRecordCount(str2 + guid.ToString() + "' ");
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

		// Token: 0x0400003D RID: 61
		private YuYue.BLL.xy_classbrands bllClassBrande = new YuYue.BLL.xy_classbrands();

		// Token: 0x0400003E RID: 62
		private YuYue.Model.xy_classbrands modelClassBrande = new YuYue.Model.xy_classbrands();

		// Token: 0x0400003F RID: 63
		private YuYue.BLL.xy_WebSorket bllWebSorket = new YuYue.BLL.xy_WebSorket();

		// Token: 0x04000040 RID: 64
		private YuYue.BLL.xy_place bll_place = new YuYue.BLL.xy_place();

		// Token: 0x04000041 RID: 65
		private YuYue.Model.sys_area sys_Area = new YuYue.Model.sys_area();

		// Token: 0x04000042 RID: 66
		private YuYue.BLL.sys_area bll_area = new YuYue.BLL.sys_area();
	}
}
