using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200000C RID: 12
	public class xy_app_version
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000D954 File Offset: 0x0000BB54
		public bool Exists(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_app_version");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
		public bool Add(xy_app_version model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_app_version(");
			strSql.Append("id,client,appid,version,title,note,url,releaseTime,ColumnPath)");
			strSql.Append(" values (");
			strSql.Append("@id,@client,@appid,@version,@title,@note,@url,@releaseTime,@ColumnPath)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@version", SqlDbType.NVarChar, 50),
				new SqlParameter("@title", SqlDbType.NVarChar, 50),
				new SqlParameter("@note", SqlDbType.NVarChar, -1),
				new SqlParameter("@url", SqlDbType.NVarChar, 500),
				new SqlParameter("@releaseTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.client;
			parameters[2].Value = model.appid;
			parameters[3].Value = model.version;
			parameters[4].Value = model.title;
			parameters[5].Value = model.note;
			parameters[6].Value = model.url;
			parameters[7].Value = model.releaseTime;
			parameters[8].Value = model.ColumnPath;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000DB34 File Offset: 0x0000BD34
		public bool Update(xy_app_version model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_app_version set ");
			strSql.Append("client=@client,");
			strSql.Append("appid=@appid,");
			strSql.Append("version=@version,");
			strSql.Append("title=@title,");
			strSql.Append("note=@note,");
			strSql.Append("url=@url,");
			strSql.Append("releaseTime=@releaseTime,");
			strSql.Append("ColumnPath=@ColumnPath");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@version", SqlDbType.NVarChar, 50),
				new SqlParameter("@title", SqlDbType.NVarChar, 50),
				new SqlParameter("@note", SqlDbType.NVarChar, -1),
				new SqlParameter("@url", SqlDbType.NVarChar, 500),
				new SqlParameter("@releaseTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.client;
			parameters[1].Value = model.appid;
			parameters[2].Value = model.version;
			parameters[3].Value = model.title;
			parameters[4].Value = model.note;
			parameters[5].Value = model.url;
			parameters[6].Value = model.releaseTime;
			parameters[7].Value = model.ColumnPath;
			parameters[8].Value = model.id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000DD00 File Offset: 0x0000BF00
		public bool Delete(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_app_version ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000DD64 File Offset: 0x0000BF64
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_version ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		public xy_app_version GetModel(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 id,client,appid,version,title,note,url,releaseTime,ColumnPath from xy_app_version ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			new xy_app_version();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000DE40 File Offset: 0x0000C040
		public xy_app_version DataRowToModel(DataRow row)
		{
			xy_app_version model = new xy_app_version();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = new Guid(row["id"].ToString());
				}
				if (row["client"] != null)
				{
					model.client = row["client"].ToString();
				}
				if (row["appid"] != null)
				{
					model.appid = row["appid"].ToString();
				}
				if (row["version"] != null)
				{
					model.version = row["version"].ToString();
				}
				if (row["title"] != null)
				{
					model.title = row["title"].ToString();
				}
				if (row["note"] != null)
				{
					model.note = row["note"].ToString();
				}
				if (row["url"] != null)
				{
					model.url = row["url"].ToString();
				}
				if (row["releaseTime"] != null && row["releaseTime"].ToString() != "")
				{
					model.releaseTime = new DateTime?(DateTime.Parse(row["releaseTime"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return model;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000DFDC File Offset: 0x0000C1DC
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id,client,appid,version,title,note,url,releaseTime,ColumnPath ");
			strSql.Append(" FROM xy_app_version ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000E038 File Offset: 0x0000C238
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" id,client,appid,version,title,note,url,releaseTime,ColumnPath ");
			strSql.Append(" FROM xy_app_version ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_app_version ");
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

		// Token: 0x060000D3 RID: 211 RVA: 0x0000E12C File Offset: 0x0000C32C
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
			strSql.Append(")AS Row, T.*  from xy_app_version T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000E1E0 File Offset: 0x0000C3E0
		public xy_app_version GetModel(string appid, string client, int columnid = 1)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select top 1 id, client, appid, version, title, note, url, releaseTime  ");
			strSql.Append("  from xy_app_version ");
			strSql.Append(string.Format(" where appid=@appid and client=@client and ColumnPath='{0}' order by len(ColumnPath) desc", columnid));
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@columnid", SqlDbType.Int)
			};
			parameters[0].Value = appid;
			parameters[1].Value = client;
			parameters[2].Value = columnid;
			xy_app_version model = new xy_app_version();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["id"].ToString() != "")
				{
					model.id = new Guid(ds.Tables[0].Rows[0]["id"].ToString());
				}
				model.client = ds.Tables[0].Rows[0]["client"].ToString();
				model.appid = ds.Tables[0].Rows[0]["appid"].ToString();
				model.version = ds.Tables[0].Rows[0]["version"].ToString();
				model.title = ds.Tables[0].Rows[0]["title"].ToString();
				model.note = ds.Tables[0].Rows[0]["note"].ToString();
				model.url = ds.Tables[0].Rows[0]["url"].ToString();
				if (ds.Tables[0].Rows[0]["releaseTime"].ToString() != "")
				{
					model.releaseTime = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["releaseTime"].ToString()));
				}
				return model;
			}
			return null;
		}
	}
}
