using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000015 RID: 21
	public class xy_news
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00015414 File Offset: 0x00013614
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_news");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00015474 File Offset: 0x00013674
		public bool Add(xy_news model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_news(");
			strSql.Append("Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@CategoryId,@ImgUrl,@Title,@ZhaiYao,@Content,@Author,@AddTime,@UpdateUser,@UpdateTime,@Sort)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CategoryId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Sort", SqlDbType.Int, 4)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.CategoryId;
			parameters[4].Value = model.ImgUrl;
			parameters[5].Value = model.Title;
			parameters[6].Value = model.ZhaiYao;
			parameters[7].Value = model.Content;
			parameters[8].Value = model.Author;
			parameters[9].Value = model.AddTime;
			parameters[10].Value = model.UpdateUser;
			parameters[11].Value = model.UpdateTime;
			parameters[12].Value = model.Sort;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00015694 File Offset: 0x00013894
		public bool Update(xy_news model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_news set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("CategoryId=@CategoryId,");
			strSql.Append("ImgUrl=@ImgUrl,");
			strSql.Append("Title=@Title,");
			strSql.Append("ZhaiYao=@ZhaiYao,");
			strSql.Append("Content=@Content,");
			strSql.Append("Author=@Author,");
			strSql.Append("AddTime=@AddTime,");
			strSql.Append("UpdateUser=@UpdateUser,");
			strSql.Append("UpdateTime=@UpdateTime,");
			strSql.Append("Sort=@Sort");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CategoryId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.CategoryId;
			parameters[3].Value = model.ImgUrl;
			parameters[4].Value = model.Title;
			parameters[5].Value = model.ZhaiYao;
			parameters[6].Value = model.Content;
			parameters[7].Value = model.Author;
			parameters[8].Value = model.AddTime;
			parameters[9].Value = model.UpdateUser;
			parameters[10].Value = model.UpdateTime;
			parameters[11].Value = model.Sort;
			parameters[12].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001592C File Offset: 0x00013B2C
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_news ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00015990 File Offset: 0x00013B90
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_news ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000159CC File Offset: 0x00013BCC
		public xy_news GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort from xy_news ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_news();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00015A6C File Offset: 0x00013C6C
		public xy_news DataRowToModel(DataRow row)
		{
			xy_news model = new xy_news();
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
				if (row["CategoryId"] != null && row["CategoryId"].ToString() != "")
				{
					model.CategoryId = int.Parse(row["CategoryId"].ToString());
				}
				if (row["ImgUrl"] != null)
				{
					model.ImgUrl = row["ImgUrl"].ToString();
				}
				if (row["Title"] != null)
				{
					model.Title = row["Title"].ToString();
				}
				if (row["ZhaiYao"] != null)
				{
					model.ZhaiYao = row["ZhaiYao"].ToString();
				}
				if (row["Content"] != null)
				{
					model.Content = row["Content"].ToString();
				}
				if (row["Author"] != null && row["Author"].ToString() != "")
				{
					model.Author = new Guid(row["Author"].ToString());
				}
				if (row["AddTime"] != null && row["AddTime"].ToString() != "")
				{
					model.AddTime = DateTime.Parse(row["AddTime"].ToString());
				}
				if (row["UpdateUser"] != null && row["UpdateUser"].ToString() != "")
				{
					model.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					model.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["Sort"] != null && row["Sort"].ToString() != "")
				{
					model.Sort = int.Parse(row["Sort"].ToString());
				}
			}
			return model;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00015D5C File Offset: 0x00013F5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort ");
			strSql.Append(" FROM xy_news ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00015DB8 File Offset: 0x00013FB8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort ");
			strSql.Append(" FROM xy_news ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00015E50 File Offset: 0x00014050
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_news ");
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

		// Token: 0x0600015D RID: 349 RVA: 0x00015EAC File Offset: 0x000140AC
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
			strSql.Append(")AS Row, T.*  from xy_news T ");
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
