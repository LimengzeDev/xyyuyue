using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000011 RID: 17
	public class xy_kq_temp_user
	{
		// Token: 0x06000111 RID: 273 RVA: 0x00011878 File Offset: 0x0000FA78
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_kq_temp_user");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000118D8 File Offset: 0x0000FAD8
		public bool Add(xy_kq_temp_user model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_kq_temp_user(");
			strSql.Append("Id,ColumnId,ColumnPath,AtteId,UserId,UserType,CName,MobilePhone)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@AtteId,@UserId,@UserType,@CName,@MobilePhone)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AtteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserType", SqlDbType.Int, 4),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 20)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.AtteId;
			parameters[4].Value = model.UserId;
			parameters[5].Value = model.UserType;
			parameters[6].Value = model.CName;
			parameters[7].Value = model.MobilePhone;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00011A44 File Offset: 0x0000FC44
		public bool Update(xy_kq_temp_user model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_kq_temp_user set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("AtteId=@AtteId,");
			strSql.Append("UserId=@UserId,");
			strSql.Append("UserType=@UserType,");
			strSql.Append("CName=@CName,");
			strSql.Append("MobilePhone=@MobilePhone");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AtteId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserType", SqlDbType.Int, 4),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.AtteId;
			parameters[3].Value = model.UserId;
			parameters[4].Value = model.UserType;
			parameters[5].Value = model.CName;
			parameters[6].Value = model.MobilePhone;
			parameters[7].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00011BEC File Offset: 0x0000FDEC
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_kq_temp_user ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00011C50 File Offset: 0x0000FE50
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_kq_temp_user ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00011C8C File Offset: 0x0000FE8C
		public xy_kq_temp_user GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,AtteId,UserId,UserType,CName,MobilePhone from xy_kq_temp_user ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_kq_temp_user();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00011D2C File Offset: 0x0000FF2C
		public xy_kq_temp_user DataRowToModel(DataRow row)
		{
			xy_kq_temp_user model = new xy_kq_temp_user();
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
				if (row["UserType"] != null && row["UserType"].ToString() != "")
				{
					model.UserType = int.Parse(row["UserType"].ToString());
				}
				if (row["CName"] != null)
				{
					model.CName = row["CName"].ToString();
				}
				if (row["MobilePhone"] != null)
				{
					model.MobilePhone = row["MobilePhone"].ToString();
				}
			}
			return model;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00011F04 File Offset: 0x00010104
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,AtteId,UserId,UserType,CName,MobilePhone ");
			strSql.Append(" FROM xy_kq_temp_user ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00011F60 File Offset: 0x00010160
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,AtteId,UserId,UserType,CName,MobilePhone ");
			strSql.Append(" FROM xy_kq_temp_user ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00011FF8 File Offset: 0x000101F8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_kq_temp_user ");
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

		// Token: 0x0600011B RID: 283 RVA: 0x00012054 File Offset: 0x00010254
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
			strSql.Append(")AS Row, T.*  from xy_kq_temp_user T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}
	}
}
