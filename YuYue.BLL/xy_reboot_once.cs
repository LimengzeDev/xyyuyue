using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000017 RID: 23
	public class xy_reboot_once
	{
		// Token: 0x0600016B RID: 363 RVA: 0x000169A4 File Offset: 0x00014BA4
		public bool Exists(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_reboot_once");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00016A04 File Offset: 0x00014C04
		public bool Add(xy_reboot_once model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_reboot_once(");
			strSql.Append("id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor,OnceType)");
			strSql.Append(" values (");
			strSql.Append("@id,@ColumnID,@ColumnPath,@RuleName,@BeginDate,@EndDate,@Ids,@LastEditTime,@LastEditor,@OnceType)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OnceType", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.ColumnID;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.RuleName;
			parameters[4].Value = model.BeginDate;
			parameters[5].Value = model.EndDate;
			parameters[6].Value = model.Ids;
			parameters[7].Value = model.LastEditTime;
			parameters[8].Value = model.LastEditor;
			parameters[9].Value = model.OnceType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00016BB4 File Offset: 0x00014DB4
		public bool Update(xy_reboot_once model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_reboot_once set ");
			strSql.Append("ColumnID=@ColumnID,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("RuleName=@RuleName,");
			strSql.Append("BeginDate=@BeginDate,");
			strSql.Append("EndDate=@EndDate,");
			strSql.Append("Ids=@Ids,");
			strSql.Append("LastEditTime=@LastEditTime,");
			strSql.Append("LastEditor=@LastEditor,");
			strSql.Append("OnceType=@OnceType");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RuleName", SqlDbType.NVarChar, 255),
				new SqlParameter("@BeginDate", SqlDbType.DateTime),
				new SqlParameter("@EndDate", SqlDbType.DateTime),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OnceType", SqlDbType.Int, 4),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnID;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.RuleName;
			parameters[3].Value = model.BeginDate;
			parameters[4].Value = model.EndDate;
			parameters[5].Value = model.Ids;
			parameters[6].Value = model.LastEditTime;
			parameters[7].Value = model.LastEditor;
			parameters[8].Value = model.OnceType;
			parameters[9].Value = model.id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00016DB8 File Offset: 0x00014FB8
		public bool Delete(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_reboot_once ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00016E1C File Offset: 0x0001501C
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_reboot_once ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00016E58 File Offset: 0x00015058
		public xy_reboot_once GetModel(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor,OnceType from xy_reboot_once ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			new xy_reboot_once();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00016EF8 File Offset: 0x000150F8
		public xy_reboot_once DataRowToModel(DataRow row)
		{
			xy_reboot_once model = new xy_reboot_once();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = new Guid(row["id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					model.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RuleName"] != null)
				{
					model.RuleName = row["RuleName"].ToString();
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					model.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					model.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["Ids"] != null)
				{
					model.Ids = row["Ids"].ToString();
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					model.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					model.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["OnceType"] != null && row["OnceType"].ToString() != "")
				{
					model.OnceType = new int?(int.Parse(row["OnceType"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00017170 File Offset: 0x00015370
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor,OnceType ");
			strSql.Append(" FROM xy_reboot_once ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000171CC File Offset: 0x000153CC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" id,ColumnID,ColumnPath,RuleName,BeginDate,EndDate,Ids,LastEditTime,LastEditor,OnceType ");
			strSql.Append(" FROM xy_reboot_once ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00017264 File Offset: 0x00015464
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_reboot_once ");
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

		// Token: 0x06000175 RID: 373 RVA: 0x000172C0 File Offset: 0x000154C0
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
				strSql.Append("order by T.id desc");
			}
			strSql.Append(")AS Row, T.*  from xy_reboot_once T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00017374 File Offset: 0x00015574
		public DataSet GetOffByDay(DateTime date, Guid ClassId, int BrandsType, int columnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append(" select MIN(CONVERT(char(24),BeginDate,21)) as OffTime,MAX(CONVERT(char(24),EndDate,21)) as BootTime ");
			strSql.Append(" from xy_reboot_once ");
			strSql.Append(string.Concat(new string[]
			{
				" where( BeginDate<='",
				date.ToString(),
				"' and '",
				date.ToString(),
				"'<=EndDate) and ColumnId='",
				columnId.ToString(),
				"' AND OnceType=2 And"
			}));
			StringBuilder stringBuilder = strSql;
			string[] array = new string[5];
			array[0] = " (CHARINDEX(cast('";
			int num = 1;
			Guid guid = ClassId;
			array[num] = guid.ToString();
			array[2] = "' as varchar(36)),ids)>0 or CHARINDEX('\"'+cast(";
			array[3] = BrandsType.ToString();
			array[4] = " as varchar(10))+'\":\"0\"',ids)>0 or Ids='{0}') ";
			stringBuilder.Append(string.Concat(array));
			return DbHelperSQL.Query(strSql.ToString(), null);
		}
	}
}
