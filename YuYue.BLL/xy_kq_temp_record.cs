using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000010 RID: 16
	public class xy_kq_temp_record
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00010D44 File Offset: 0x0000EF44
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_kq_temp_record");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00010DA4 File Offset: 0x0000EFA4
		public bool Add(xy_kq_temp_record model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_kq_temp_record(");
			strSql.Append("Id,ColumnId,ColumnPath,AtteId,UserId,SignTime,Status,BrandsType,PlaceId,UserType)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@AtteId,@UserId,@SignTime,@Status,@BrandsType,@PlaceId,@UserType)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AtteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserType", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.AtteId;
			parameters[4].Value = model.UserId;
			parameters[5].Value = model.SignTime;
			parameters[6].Value = model.Status;
			parameters[7].Value = model.BrandsType;
			parameters[8].Value = model.PlaceId;
			parameters[9].Value = model.UserType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00010F5C File Offset: 0x0000F15C
		public bool Update(xy_kq_temp_record model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_kq_temp_record set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("AtteId=@AtteId,");
			strSql.Append("UserId=@UserId,");
			strSql.Append("SignTime=@SignTime,");
			strSql.Append("Status=@Status,");
			strSql.Append("BrandsType=@BrandsType,");
			strSql.Append("PlaceId=@PlaceId,");
			strSql.Append("UserType=@UserType");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AtteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserType", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.AtteId;
			parameters[3].Value = model.UserId;
			parameters[4].Value = model.SignTime;
			parameters[5].Value = model.Status;
			parameters[6].Value = model.BrandsType;
			parameters[7].Value = model.PlaceId;
			parameters[8].Value = model.UserType;
			parameters[9].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00011168 File Offset: 0x0000F368
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_kq_temp_record ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000111CC File Offset: 0x0000F3CC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_kq_temp_record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00011208 File Offset: 0x0000F408
		public xy_kq_temp_record GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,AtteId,UserId,SignTime,Status,BrandsType,PlaceId,UserType from xy_kq_temp_record ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_kq_temp_record();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000112A8 File Offset: 0x0000F4A8
		public xy_kq_temp_record DataRowToModel(DataRow row)
		{
			xy_kq_temp_record model = new xy_kq_temp_record();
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
				if (row["AtteId"] != null && row["AtteId"].ToString() != "")
				{
					model.AtteId = new Guid(row["AtteId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					model.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["SignTime"] != null && row["SignTime"].ToString() != "")
				{
					model.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					model.Status = int.Parse(row["Status"].ToString());
				}
				if (row["BrandsType"] != null && row["BrandsType"].ToString() != "")
				{
					model.BrandsType = int.Parse(row["BrandsType"].ToString());
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					model.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["UserType"] != null && row["UserType"].ToString() != "")
				{
					model.UserType = int.Parse(row["UserType"].ToString());
				}
			}
			return model;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00011550 File Offset: 0x0000F750
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,AtteId,UserId,SignTime,Status,BrandsType,PlaceId,UserType ");
			strSql.Append(" FROM xy_kq_temp_record ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000115AC File Offset: 0x0000F7AC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,AtteId,UserId,SignTime,Status,BrandsType,PlaceId,UserType ");
			strSql.Append(" FROM xy_kq_temp_record ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00011644 File Offset: 0x0000F844
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_kq_temp_record ");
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

		// Token: 0x0600010D RID: 269 RVA: 0x000116A0 File Offset: 0x0000F8A0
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
			strSql.Append(")AS Row, T.*  from xy_kq_temp_record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00011754 File Offset: 0x0000F954
		public xy_kq_temp_record GetAttendceUser(Guid AtteId, Guid UserId)
		{
			string sql = string.Format("SELECT top 1 c.*\r\n\t\t\tFROM    xy_kq_temp_user b\r\n\t\t\t\t   LEFT JOIN xy_kq_temp_record c\r\n\t\t\t\t\t\tON  b.UserId = c.UserId\r\n\t\t\t\t\t\tAND b.AtteId = c.AtteId\r\n\t\t\t\t\t\tAnd c.SignTime >= '{1}' and c.SignTime<'{3}'\r\n\t\t\tWHERE  b.AtteId = '{0}' AND B.userid='{2}' and c.Id is not null", new object[]
			{
				AtteId,
				DateTime.Now.ToString("yyyy-MM-dd"),
				UserId,
				DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd")
			});
			if (DbHelperSQL.Query(sql, null).Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(DbHelperSQL.Query(sql, null).Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00011804 File Offset: 0x0000FA04
		public int GetAttendCount(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(UserId) FROM xy_kq_temp_record ");
			strSql.Append(" where AtteId=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters, null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj);
		}
	}
}
