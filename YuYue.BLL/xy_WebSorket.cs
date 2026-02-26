using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200001C RID: 28
	public class xy_WebSorket
	{
		// Token: 0x060001AF RID: 431 RVA: 0x000197FC File Offset: 0x000179FC
		public bool Exists(Guid ID)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_WebSorket");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = ID;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001985C File Offset: 0x00017A5C
		public bool Add(xy_WebSorket model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_WebSorket(");
			strSql.Append("ID,ColumnId,ColumnPath,WebSorket,Port,IsEnable)");
			strSql.Append(" values (");
			strSql.Append("@ID,@ColumnId,@ColumnPath,@WebSorket,@Port,@IsEnable)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@WebSorket", SqlDbType.NVarChar, 50),
				new SqlParameter("@Port", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.WebSorket;
			parameters[4].Value = model.Port;
			parameters[5].Value = model.IsEnable;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00019980 File Offset: 0x00017B80
		public bool Update(xy_WebSorket model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_WebSorket set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("WebSorket=@WebSorket,");
			strSql.Append("Port=@Port,");
			strSql.Append("IsEnable=@IsEnable");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@WebSorket", SqlDbType.NVarChar, 50),
				new SqlParameter("@Port", SqlDbType.Int, 4),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.WebSorket;
			parameters[3].Value = model.Port;
			parameters[4].Value = model.IsEnable;
			parameters[5].Value = model.ID;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00019ACC File Offset: 0x00017CCC
		public bool Delete(Guid ID)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_WebSorket ");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = ID;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00019B30 File Offset: 0x00017D30
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_WebSorket ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00019B6C File Offset: 0x00017D6C
		public xy_WebSorket GetModel(Guid ID)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 ID,ColumnId,ColumnPath,WebSorket,Port,IsEnable from xy_WebSorket ");
			strSql.Append(" where ID=@ID ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = ID;
			new xy_WebSorket();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00019C0C File Offset: 0x00017E0C
		public xy_WebSorket DataRowToModel(DataRow row)
		{
			xy_WebSorket model = new xy_WebSorket();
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
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["WebSorket"] != null)
				{
					model.WebSorket = row["WebSorket"].ToString();
				}
				if (row["Port"] != null && row["Port"].ToString() != "")
				{
					model.Port = new int?(int.Parse(row["Port"].ToString()));
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					model.IsEnable = new int?(int.Parse(row["IsEnable"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00019D8C File Offset: 0x00017F8C
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ID,ColumnId,ColumnPath,WebSorket,Port,IsEnable ");
			strSql.Append(" FROM xy_WebSorket ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00019DE8 File Offset: 0x00017FE8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" ID,ColumnId,ColumnPath,WebSorket,Port,IsEnable ");
			strSql.Append(" FROM xy_WebSorket ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00019E80 File Offset: 0x00018080
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_WebSorket ");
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

		// Token: 0x060001B9 RID: 441 RVA: 0x00019EDC File Offset: 0x000180DC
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
			strSql.Append(")AS Row, T.*  from xy_WebSorket T ");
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
