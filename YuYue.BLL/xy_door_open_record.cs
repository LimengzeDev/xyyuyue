using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200000E RID: 14
	public class xy_door_open_record
	{
		// Token: 0x060000EA RID: 234 RVA: 0x0000F478 File Offset: 0x0000D678
		public bool Add(xy_door_open_record model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_door_open_record(");
			strSql.Append("Id,ColumnId,ColumnPath,UserId,PlaceId,SerialNo,OpenTime,IsAdmin,UserType)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@UserId,@PlaceId,@SerialNo,@OpenTime,@IsAdmin,@UserType)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@OpenTime", SqlDbType.DateTime),
				new SqlParameter("@IsAdmin", SqlDbType.Int, 4),
				new SqlParameter("@UserType", SqlDbType.Int, 4)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.UserId;
			parameters[4].Value = model.PlaceId;
			parameters[5].Value = model.SerialNo;
			parameters[6].Value = model.OpenTime;
			parameters[7].Value = model.IsAdmin;
			parameters[8].Value = model.UserType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000F60C File Offset: 0x0000D80C
		public bool Update(xy_door_open_record model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_door_open_record set ");
			strSql.Append("Id=@Id,");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("UserId=@UserId,");
			strSql.Append("PlaceId=@PlaceId,");
			strSql.Append("SerialNo=@SerialNo,");
			strSql.Append("OpenTime=@OpenTime,");
			strSql.Append("IsAdmin=@IsAdmin,");
			strSql.Append("UserType=@UserType");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@OpenTime", SqlDbType.DateTime),
				new SqlParameter("@IsAdmin", SqlDbType.Int, 4),
				new SqlParameter("@UserType", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.UserId;
			parameters[4].Value = model.PlaceId;
			parameters[5].Value = model.SerialNo;
			parameters[6].Value = model.OpenTime;
			parameters[7].Value = model.IsAdmin;
			parameters[8].Value = model.UserType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000F7F4 File Offset: 0x0000D9F4
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_door_open_record ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000F858 File Offset: 0x0000DA58
		public xy_door_open_record GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,UserId,PlaceId,SerialNo,OpenTime,IsAdmin,UserType from xy_door_open_record ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_door_open_record();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		public xy_door_open_record DataRowToModel(DataRow row)
		{
			xy_door_open_record model = new xy_door_open_record();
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
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					model.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					model.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["SerialNo"] != null)
				{
					model.SerialNo = row["SerialNo"].ToString();
				}
				if (row["OpenTime"] != null && row["OpenTime"].ToString() != "")
				{
					model.OpenTime = new DateTime?(DateTime.Parse(row["OpenTime"].ToString()));
				}
				if (row["IsAdmin"] != null && row["IsAdmin"].ToString() != "")
				{
					model.IsAdmin = int.Parse(row["IsAdmin"].ToString());
				}
				if (row["UserType"] != null && row["UserType"].ToString() != "")
				{
					model.UserType = int.Parse(row["UserType"].ToString());
				}
			}
			return model;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000FB3C File Offset: 0x0000DD3C
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,UserId,PlaceId,SerialNo,OpenTime,IsAdmin,UserType ");
			strSql.Append(" FROM xy_door_open_record ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000FB98 File Offset: 0x0000DD98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,UserId,PlaceId,SerialNo,OpenTime,IsAdmin,UserType ");
			strSql.Append(" FROM xy_door_open_record ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000FC30 File Offset: 0x0000DE30
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_door_open_record ");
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

		// Token: 0x060000F2 RID: 242 RVA: 0x0000FC8C File Offset: 0x0000DE8C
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
				strSql.Append("order by T. desc");
			}
			strSql.Append(")AS Row, T.*  from xy_door_open_record T ");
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
