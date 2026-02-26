using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.Common;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000007 RID: 7
	public class face_lib
	{
		// Token: 0x0600006C RID: 108 RVA: 0x0000801C File Offset: 0x0000621C
		public bool Exists(Guid UserId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from face_lib");
			strSql.Append(" where UserId=@UserId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = UserId;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000807C File Offset: 0x0000627C
		public bool Add(face_lib model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into face_lib(");
			strSql.Append("UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status)");
			strSql.Append(" values (");
			strSql.Append("@UserId,@ColumnId,@ColumnPath,@PicPath,@CreateDate,@LastEditDate,@timestamp,@status)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@PicPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@timestamp", SqlDbType.BigInt, 8),
				new SqlParameter("@status", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.UserId;
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.PicPath;
			parameters[4].Value = model.CreateDate;
			parameters[5].Value = model.LastEditDate;
			parameters[6].Value = model.timestamp;
			parameters[7].Value = model.status;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000081E8 File Offset: 0x000063E8
		public bool Update(face_lib model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update face_lib set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("PicPath=@PicPath,");
			strSql.Append("CreateDate=@CreateDate,");
			strSql.Append("LastEditDate=@LastEditDate,");
			strSql.Append("timestamp=@timestamp,");
			strSql.Append("status=@status");
			strSql.Append(" where UserId=@UserId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@PicPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@timestamp", SqlDbType.BigInt, 8),
				new SqlParameter("@status", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.PicPath;
			parameters[3].Value = model.CreateDate;
			parameters[4].Value = model.LastEditDate;
			parameters[5].Value = model.timestamp;
			parameters[6].Value = model.status;
			parameters[7].Value = model.UserId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00008390 File Offset: 0x00006590
		public bool Delete(Guid UserId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from face_lib ");
			strSql.Append(" where UserId=@UserId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = UserId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000083F4 File Offset: 0x000065F4
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_lib ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00008430 File Offset: 0x00006630
		public face_lib GetModel(Guid UserId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status from face_lib ");
			strSql.Append(" where UserId=@UserId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = UserId;
			new face_lib();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000084D0 File Offset: 0x000066D0
		public face_lib DataRowToModel(DataRow row)
		{
			face_lib model = new face_lib();
			if (row != null)
			{
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					model.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["PicPath"] != null)
				{
					model.PicPath = row["PicPath"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					model.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					model.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["timestamp"] != null && row["timestamp"].ToString() != "")
				{
					model.timestamp = new long?(long.Parse(row["timestamp"].ToString()));
				}
				if (row["status"] != null && row["status"].ToString() != "")
				{
					model.status = new int?(int.Parse(row["status"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000086E4 File Offset: 0x000068E4
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status ");
			strSql.Append(" FROM face_lib ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00008740 File Offset: 0x00006940
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status ");
			strSql.Append(" FROM face_lib ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000087D8 File Offset: 0x000069D8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM face_lib ");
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

		// Token: 0x06000076 RID: 118 RVA: 0x00008834 File Offset: 0x00006A34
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
				strSql.Append("order by T.UserId desc");
			}
			strSql.Append(")AS Row, T.*  from face_lib T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000088E8 File Offset: 0x00006AE8
		public bool ChangeStatus(string ids)
		{
			return DbHelperSQL.ExecuteSql("  update [face_lib] set [status] = 1 where UserId in(" + DataSecurity.FilterSqlKeyword(ids) + ")", null) > 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000890C File Offset: 0x00006B0C
		public DataSet GetFaceListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("SELECT * FROM ( ");
			strSql.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				strSql.Append("order by " + orderby);
			}
			else
			{
				strSql.Append("order by T.UserId desc");
			}
			strSql.Append(")AS Row, T.*,case ISNULL(b.status,99) when 99 then '未上传' when 0 then '已上传' when 1 then '下发失败' end faceStatus,c.DeptName  from auth_userInfo T left join face_lib b on T.Id=b.UserId left join auth_dept c on t.DeptId=c.Id");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000089C0 File Offset: 0x00006BC0
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "auth_userInfo")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append(string.Concat(new string[]
			{
				"select ",
				filedShow,
				" from  ",
				tbName,
				" "
			}));
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString()), null));
			return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder), null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00008A64 File Offset: 0x00006C64
		public DataSet GetList(string fileName, string tabName, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + fileName);
			strSql.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}
	}
}
