using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000019 RID: 25
	public class xy_reboot_time
	{
		// Token: 0x06000186 RID: 390 RVA: 0x00017D90 File Offset: 0x00015F90
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_reboot_time");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00017DF0 File Offset: 0x00015FF0
		public bool Add(xy_reboot_time model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_reboot_time(");
			strSql.Append("Id,RuleId,WeekId,BootTime,OffTime)");
			strSql.Append(" values (");
			strSql.Append("@Id,@RuleId,@WeekId,@BootTime,@OffTime)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@BootTime", SqlDbType.DateTime),
				new SqlParameter("@OffTime", SqlDbType.DateTime)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.RuleId;
			parameters[2].Value = model.WeekId;
			parameters[3].Value = model.BootTime;
			parameters[4].Value = model.OffTime;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00017EF8 File Offset: 0x000160F8
		public bool Update(xy_reboot_time model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_reboot_time set ");
			strSql.Append("RuleId=@RuleId,");
			strSql.Append("WeekId=@WeekId,");
			strSql.Append("BootTime=@BootTime,");
			strSql.Append("OffTime=@OffTime");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@RuleId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@WeekId", SqlDbType.Int, 4),
				new SqlParameter("@BootTime", SqlDbType.DateTime),
				new SqlParameter("@OffTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.RuleId;
			parameters[1].Value = model.WeekId;
			parameters[2].Value = model.BootTime;
			parameters[3].Value = model.OffTime;
			parameters[4].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001801C File Offset: 0x0001621C
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_reboot_time ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00018080 File Offset: 0x00016280
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_reboot_time ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000180BC File Offset: 0x000162BC
		public xy_reboot_time GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,RuleId,WeekId,BootTime,OffTime from xy_reboot_time ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_reboot_time();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001815C File Offset: 0x0001635C
		public xy_reboot_time DataRowToModel(DataRow row)
		{
			xy_reboot_time model = new xy_reboot_time();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				if (row["RuleId"] != null && row["RuleId"].ToString() != "")
				{
					model.RuleId = new Guid(row["RuleId"].ToString());
				}
				if (row["WeekId"] != null && row["WeekId"].ToString() != "")
				{
					model.WeekId = new int?(int.Parse(row["WeekId"].ToString()));
				}
				if (row["BootTime"] != null && row["BootTime"].ToString() != "")
				{
					model.BootTime = new DateTime?(DateTime.Parse(row["BootTime"].ToString()));
				}
				if (row["OffTime"] != null && row["OffTime"].ToString() != "")
				{
					model.OffTime = new DateTime?(DateTime.Parse(row["OffTime"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000182DC File Offset: 0x000164DC
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,RuleId,WeekId,BootTime,OffTime ");
			strSql.Append(" FROM xy_reboot_time ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00018338 File Offset: 0x00016538
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,RuleId,WeekId,BootTime,OffTime ");
			strSql.Append(" FROM xy_reboot_time ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000183D0 File Offset: 0x000165D0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_reboot_time ");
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

		// Token: 0x06000190 RID: 400 RVA: 0x0001842C File Offset: 0x0001662C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("SELECT * FROM ( ");
			strSql.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				strSql.Append("order by T." + orderby);
			}
			else
			{
				strSql.Append("order by T.Id desc");
			}
			strSql.Append(")AS Row, T.*  from xy_reboot_time T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000184E0 File Offset: 0x000166E0
		public bool ExistReboot(Guid PlaceId, int BrandsType, int columnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  BootTime,OffTime \r\n                            from xy_reboot_rule a  left join xy_reboot_time b on a.Id=b.RuleId \r\n                            where ");
			strSql.Append("a.ColumnId=@ColumnId AND (CHARINDEX(cast(@PlaceId as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(@BrandsType as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}')  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@BrandsType", SqlDbType.Int)
			};
			parameters[0].Value = PlaceId;
			parameters[1].Value = columnId;
			parameters[2].Value = BrandsType;
			return DbHelperSQL.Query(strSql.ToString(), parameters, null).Tables[0].Rows.Count > 0;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00018590 File Offset: 0x00016790
		public DataSet GetRebootByDate(DateTime date, int weekId, Guid PlaceId, int BrandsType, int columnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("SELECT MIN(BootTime) as BootTime,\r\n                            Max(OffTime)OffTime FROM \r\n                            (\r\n                            select REPLACE(CONVERT(char(24),BootTime,21),CONVERT(char(10),BootTime,23),CONVERT(char(10),@date,23)) as BootTime,\r\n                            REPLACE(CONVERT(char(24),OffTime,21),CONVERT(char(10),OffTime,23),CONVERT(char(10),@date,23)) as OffTime \r\n                            from xy_reboot_rule a  left join xy_reboot_time b on a.Id=b.RuleId \r\n                            where WeekId=@WeekId and a.ColumnId=@ColumnId AND  ");
			strSql.Append("(CHARINDEX(cast(@PlaceId as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(@BrandsType as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}') ");
			strSql.Append("UNION ALL\r\n                            select REPLACE(CONVERT(char(24), BootTime, 21), CONVERT(char(10), BootTime, 23), CONVERT(char(10), @date, 23)) as BootTime,\r\n                            REPLACE(CONVERT(char(24), OffTime, 21), CONVERT(char(10), OffTime, 23), CONVERT(char(10), @date, 23)) as OffTime\r\n                            from xy_reboot_once a  left\r\n                            join xy_reboot_time b on a.Id = b.RuleId\r\n                            where BeginDate <= @date and @date <= DATEADD(dd,1,EndDate) AND OnceType = 1 and ");
			strSql.Append("a.ColumnId=@ColumnId AND (CHARINDEX(cast(@PlaceId as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(@BrandsType as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}') AND datediff(day,BootTime,@date)=0 )a ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@WeekId", SqlDbType.Int),
				new SqlParameter("@BrandsType", SqlDbType.Int),
				new SqlParameter("@date", SqlDbType.DateTime)
			};
			parameters[0].Value = PlaceId;
			parameters[1].Value = columnId;
			parameters[2].Value = weekId;
			parameters[3].Value = BrandsType;
			parameters[4].Value = date;
			return DbHelperSQL.Query(strSql.ToString(), parameters, null);
		}
	}
}
