using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000008 RID: 8
	public class face_logs
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00008AE8 File Offset: 0x00006CE8
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from face_logs");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008B48 File Offset: 0x00006D48
		public bool Add(face_logs model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into face_logs(");
			strSql.Append("Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@CreateDate,@TotalNum,@SucessNum,@FailedNum,@Comment,@SeriaNo)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TotalNum", SqlDbType.Int, 4),
				new SqlParameter("@SucessNum", SqlDbType.Int, 4),
				new SqlParameter("@FailedNum", SqlDbType.Int, 4),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 255)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.CreateDate;
			parameters[4].Value = model.TotalNum;
			parameters[5].Value = model.SucessNum;
			parameters[6].Value = model.FailedNum;
			parameters[7].Value = model.Comment;
			parameters[8].Value = model.SeriaNo;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00008CD4 File Offset: 0x00006ED4
		public bool Update(face_logs model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update face_logs set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("CreateDate=@CreateDate,");
			strSql.Append("TotalNum=@TotalNum,");
			strSql.Append("SucessNum=@SucessNum,");
			strSql.Append("FailedNum=@FailedNum,");
			strSql.Append("Comment=@Comment,");
			strSql.Append("SeriaNo=@SeriaNo");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@TotalNum", SqlDbType.Int, 4),
				new SqlParameter("@SucessNum", SqlDbType.Int, 4),
				new SqlParameter("@FailedNum", SqlDbType.Int, 4),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 255),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.CreateDate;
			parameters[3].Value = model.TotalNum;
			parameters[4].Value = model.SucessNum;
			parameters[5].Value = model.FailedNum;
			parameters[6].Value = model.Comment;
			parameters[7].Value = model.SeriaNo;
			parameters[8].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00008EAC File Offset: 0x000070AC
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from face_logs ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00008F10 File Offset: 0x00007110
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_logs ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00008F4C File Offset: 0x0000714C
		public face_logs GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo from face_logs ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new face_logs();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00008FEC File Offset: 0x000071EC
		public face_logs DataRowToModel(DataRow row)
		{
			face_logs model = new face_logs();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					model.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["TotalNum"] != null && row["TotalNum"].ToString() != "")
				{
					model.TotalNum = new int?(int.Parse(row["TotalNum"].ToString()));
				}
				if (row["SucessNum"] != null && row["SucessNum"].ToString() != "")
				{
					model.SucessNum = new int?(int.Parse(row["SucessNum"].ToString()));
				}
				if (row["FailedNum"] != null && row["FailedNum"].ToString() != "")
				{
					model.FailedNum = new int?(int.Parse(row["FailedNum"].ToString()));
				}
				if (row["Comment"] != null)
				{
					model.Comment = row["Comment"].ToString();
				}
				if (row["SeriaNo"] != null)
				{
					model.SeriaNo = row["SeriaNo"].ToString();
				}
			}
			return model;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00009220 File Offset: 0x00007420
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo ");
			strSql.Append(" FROM face_logs ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000927C File Offset: 0x0000747C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,CreateDate,TotalNum,SucessNum,FailedNum,Comment,SeriaNo ");
			strSql.Append(" FROM face_logs ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00009314 File Offset: 0x00007514
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM face_logs ");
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

		// Token: 0x06000086 RID: 134 RVA: 0x00009370 File Offset: 0x00007570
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
			strSql.Append(")AS Row, T.*  from face_logs T ");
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
