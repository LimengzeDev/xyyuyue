using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000006 RID: 6
	public class face_delete_log
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00007708 File Offset: 0x00005908
		public bool Exists(Guid ID)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from face_delete_log");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = ID;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007768 File Offset: 0x00005968
		public bool Add(face_delete_log model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into face_delete_log(");
			strSql.Append("ID,ColumnId,UserId,DelType,Name,CreateTime)");
			strSql.Append(" values (");
			strSql.Append("@ID,@ColumnId,@UserId,@DelType,@Name,@CreateTime)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DelType", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = Guid.NewGuid();
			parameters[3].Value = model.DelType;
			parameters[4].Value = model.Name;
			parameters[5].Value = model.CreateTime;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007894 File Offset: 0x00005A94
		public bool Update(face_delete_log model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update face_delete_log set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("UserId=@UserId,");
			strSql.Append("DelType=@DelType,");
			strSql.Append("Name=@Name,");
			strSql.Append("CreateTime=@CreateTime");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DelType", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.UserId;
			parameters[2].Value = model.DelType;
			parameters[3].Value = model.Name;
			parameters[4].Value = model.CreateTime;
			parameters[5].Value = model.ID;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000079E4 File Offset: 0x00005BE4
		public bool Delete(Guid ID)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from face_delete_log ");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = ID;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00007A48 File Offset: 0x00005C48
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_delete_log ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007A84 File Offset: 0x00005C84
		public face_delete_log GetModel(Guid ID)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 ID,ColumnId,UserId,DelType,Name,CreateTime from face_delete_log ");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = ID;
			new face_delete_log();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007B24 File Offset: 0x00005D24
		public face_delete_log DataRowToModel(DataRow row)
		{
			face_delete_log model = new face_delete_log();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					model.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					model.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["DelType"] != null && row["DelType"].ToString() != "")
				{
					model.DelType = new int?(int.Parse(row["DelType"].ToString()));
				}
				if (row["Name"] != null)
				{
					model.Name = row["Name"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					model.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007CC4 File Offset: 0x00005EC4
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ID,ColumnId,UserId,DelType,Name,CreateTime ");
			strSql.Append(" FROM face_delete_log ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00007D20 File Offset: 0x00005F20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" ID,ColumnId,UserId,DelType,Name,CreateTime ");
			strSql.Append(" FROM face_delete_log ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00007DB8 File Offset: 0x00005FB8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM face_delete_log ");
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

		// Token: 0x06000069 RID: 105 RVA: 0x00007E14 File Offset: 0x00006014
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
				strSql.Append("order by T.ID desc");
			}
			strSql.Append(")AS Row, T.*  from face_delete_log T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00007EC8 File Offset: 0x000060C8
		public bool Add(int ColumnId, Guid UserId, string Name, int DelType)
		{
			face_delete_log model = new face_delete_log();
			model.UserId = UserId;
			model.ColumnId = new int?(ColumnId);
			model.CreateTime = new DateTime?(DateTime.Now);
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into face_delete_log(");
			strSql.Append("ID,UserId,CreateTime,ColumnId,Name,DelType)");
			strSql.Append(" values (");
			strSql.Append("@ID,@UserId,@CreateTime,@ColumnId,@Name,@DelType)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@Name", SqlDbType.NVarChar, 255),
				new SqlParameter("@DelType", SqlDbType.Int)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.UserId;
			parameters[2].Value = model.CreateTime;
			parameters[3].Value = model.ColumnId;
			parameters[4].Value = Name;
			parameters[5].Value = DelType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}
	}
}
