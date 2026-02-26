using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200000F RID: 15
	public class xy_kq_temp
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x0000FD48 File Offset: 0x0000DF48
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_kq_temp");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000FDA8 File Offset: 0x0000DFA8
		public bool Add(xy_kq_temp model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_kq_temp(");
			strSql.Append("Id,ColumnId,ColumnPath,EventName,BrandsType,PlaceIds,StaDate,EndDate,StaTime,EndTime,TempType,WeekDays,CreateUserId,CreateTime,TempStatus,IsOpenness,LimitNumber,ActivityType)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@EventName,@BrandsType,@PlaceIds,@StaDate,@EndDate,@StaTime,@EndTime,@TempType,@WeekDays,@CreateUserId,@CreateTime,@TempStatus,@IsOpenness,@LimitNumber,@ActivityType)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@EventName", SqlDbType.NVarChar, 50),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@PlaceIds", SqlDbType.NVarChar, -1),
				new SqlParameter("@StaDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@TempType", SqlDbType.Int, 4),
				new SqlParameter("@WeekDays", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TempStatus", SqlDbType.Int, 4),
				new SqlParameter("@IsOpenness", SqlDbType.Int, 4),
				new SqlParameter("@LimitNumber", SqlDbType.Int, 4),
				new SqlParameter("@ActivityType", SqlDbType.NVarChar, 10)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.EventName;
			parameters[4].Value = model.BrandsType;
			parameters[5].Value = model.PlaceIds;
			parameters[6].Value = model.StaDate;
			parameters[7].Value = model.EndDate;
			parameters[8].Value = model.StaTime;
			parameters[9].Value = model.EndTime;
			parameters[10].Value = model.TempType;
			parameters[11].Value = model.WeekDays;
			parameters[12].Value = model.CreateUserId;
			parameters[13].Value = model.CreateTime;
			parameters[14].Value = model.TempStatus;
			parameters[15].Value = model.IsOpenness;
			parameters[16].Value = model.LimitNumber;
			parameters[17].Value = model.ActivityType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0001006C File Offset: 0x0000E26C
		public bool Update(xy_kq_temp model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_kq_temp set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("EventName=@EventName,");
			strSql.Append("BrandsType=@BrandsType,");
			strSql.Append("PlaceIds=@PlaceIds,");
			strSql.Append("StaDate=@StaDate,");
			strSql.Append("EndDate=@EndDate,");
			strSql.Append("StaTime=@StaTime,");
			strSql.Append("EndTime=@EndTime,");
			strSql.Append("TempType=@TempType,");
			strSql.Append("WeekDays=@WeekDays,");
			strSql.Append("CreateUserId=@CreateUserId,");
			strSql.Append("CreateTime=@CreateTime,");
			strSql.Append("TempStatus=@TempStatus,");
			strSql.Append("IsOpenness=@IsOpenness,");
			strSql.Append("LimitNumber=@LimitNumber,");
			strSql.Append("ActivityType=@ActivityType");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@EventName", SqlDbType.NVarChar, 50),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@PlaceIds", SqlDbType.NVarChar, -1),
				new SqlParameter("@StaDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@StaTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@TempType", SqlDbType.Int, 4),
				new SqlParameter("@WeekDays", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TempStatus", SqlDbType.Int, 4),
				new SqlParameter("@IsOpenness", SqlDbType.Int, 4),
				new SqlParameter("@LimitNumber", SqlDbType.Int, 4),
				new SqlParameter("@ActivityType", SqlDbType.NVarChar, 10),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.EventName;
			parameters[3].Value = model.BrandsType;
			parameters[4].Value = model.PlaceIds;
			parameters[5].Value = model.StaDate;
			parameters[6].Value = model.EndDate;
			parameters[7].Value = model.StaTime;
			parameters[8].Value = model.EndTime;
			parameters[9].Value = model.TempType;
			parameters[10].Value = model.WeekDays;
			parameters[11].Value = model.CreateUserId;
			parameters[12].Value = model.CreateTime;
			parameters[13].Value = model.TempStatus;
			parameters[14].Value = model.IsOpenness;
			parameters[15].Value = model.LimitNumber;
			parameters[16].Value = model.ActivityType;
			parameters[17].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000103E4 File Offset: 0x0000E5E4
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_kq_temp ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00010448 File Offset: 0x0000E648
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_kq_temp ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00010484 File Offset: 0x0000E684
		public xy_kq_temp GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,EventName,BrandsType,PlaceIds,StaDate,EndDate,StaTime,EndTime,TempType,WeekDays,CreateUserId,CreateTime,TempStatus,IsOpenness,LimitNumber,ActivityType from xy_kq_temp ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_kq_temp();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00010524 File Offset: 0x0000E724
		public xy_kq_temp DataRowToModel(DataRow row)
		{
			xy_kq_temp model = new xy_kq_temp();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["EventName"] != null)
				{
					model.EventName = row["EventName"].ToString();
				}
				if (row["BrandsType"] != null && row["BrandsType"].ToString() != "")
				{
					model.BrandsType = int.Parse(row["BrandsType"].ToString());
				}
				if (row["PlaceIds"] != null)
				{
					model.PlaceIds = row["PlaceIds"].ToString();
				}
				if (row["StaDate"] != null && row["StaDate"].ToString() != "")
				{
					model.StaDate = new DateTime?(DateTime.Parse(row["StaDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					model.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["StaTime"] != null && row["StaTime"].ToString() != "")
				{
					model.StaTime = new DateTime?(DateTime.Parse(row["StaTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					model.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["TempType"] != null && row["TempType"].ToString() != "")
				{
					model.TempType = new int?(int.Parse(row["TempType"].ToString()));
				}
				if (row["WeekDays"] != null)
				{
					model.WeekDays = row["WeekDays"].ToString();
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					model.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					model.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["TempStatus"] != null && row["TempStatus"].ToString() != "")
				{
					model.TempStatus = new int?(int.Parse(row["TempStatus"].ToString()));
				}
				if (row["IsOpenness"] != null && row["IsOpenness"].ToString() != "")
				{
					model.IsOpenness = new int?(int.Parse(row["IsOpenness"].ToString()));
				}
				if (row["LimitNumber"] != null && row["LimitNumber"].ToString() != "")
				{
					model.LimitNumber = new int?(int.Parse(row["LimitNumber"].ToString()));
				}
				if (row["ActivityType"] != null)
				{
					model.ActivityType = row["ActivityType"].ToString();
				}
			}
			return model;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00010990 File Offset: 0x0000EB90
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,EventName,BrandsType,PlaceIds,StaDate,EndDate,StaTime,EndTime,TempType,WeekDays,CreateUserId,CreateTime,TempStatus,IsOpenness,LimitNumber,ActivityType ");
			strSql.Append(" FROM xy_kq_temp ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000109EC File Offset: 0x0000EBEC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,EventName,BrandsType,PlaceIds,StaDate,EndDate,StaTime,EndTime,TempType,WeekDays,CreateUserId,CreateTime,TempStatus,IsOpenness,LimitNumber,ActivityType ");
			strSql.Append(" FROM xy_kq_temp ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00010A84 File Offset: 0x0000EC84
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_kq_temp ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		public DataTable GetModelByPlace_Date(Guid PlaceId, DateTime date)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * from xy_kq_temp ");
			strSql.Append(" where TempStatus=1 and charindex(@PlaceId,PlaceIds)>0  AND EndDate >= @Date and REPLACE(CONVERT(char(24),EndTime, 21), CONVERT(char(10), EndTime, 23), CONVERT(char(10), @Date, 23))>=@BeginTime and (TempType =1 and @Date<=EndTime or TempType =2 or tempType in(3,4) and charindex(@Week,WeekDays)>0) order by REPLACE(CONVERT(char(24),EndTime, 21), CONVERT(char(10), EndTime, 23), CONVERT(char(10), @Date, 23))");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.NVarChar),
				new SqlParameter("@Week", SqlDbType.NVarChar),
				new SqlParameter("@Date", SqlDbType.DateTime),
				new SqlParameter("@BeginTime", SqlDbType.DateTime)
			};
			parameters[0].Value = PlaceId.ToString();
			parameters[1].Value = (int)((DateTime.Now.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : DateTime.Now.DayOfWeek);
			parameters[2].Value = date;
			parameters[3].Value = date.AddMinutes(-10.0);
			new xy_kq_temp();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return ds.Tables[0];
			}
			return null;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00010BF4 File Offset: 0x0000EDF4
		public DataTable GetAttendceByAtteId(Guid AtteId)
		{
			return DbHelperSQL.Query(string.Format("SELECT ISNULL(c.[Status], '3')[Status],\r\n\t\t\t\t   b.UserType,\r\n\t\t\t\t   CName,\r\n\t\t\t\t   b.UserId\r\n\t\t\tFROM    xy_kq_temp_user b\r\n\t\t\t\t   LEFT JOIN xy_kq_temp_record c\r\n\t\t\t\t\t\tON  b.UserId = c.UserId\r\n\t\t\t\t\t\tAND b.AtteId = c.AtteId\r\n\t\t\t\t\t\tAnd convert(date,c.SignTime) {1}'\r\n\t\t\tWHERE  b.AtteId = '{0}' order by Status", AtteId, "='" + DateTime.Now.ToString("yyyy-MM-dd")), null).Tables[0];
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00010C40 File Offset: 0x0000EE40
		public bool DeleteAll(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_kq_temp ");
			strSql.Append(" where Id=@Id ");
			strSql.Append("delete from xy_kq_temp_user ");
			strSql.Append(" where AtteId=@Id ");
			strSql.Append("delete from xy_kq_temp_record ");
			strSql.Append(" where AtteId=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00010CD4 File Offset: 0x0000EED4
		public DataSet GetList(string fileName, string strWhere, string tabName)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + fileName);
			strSql.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}
	}
}
