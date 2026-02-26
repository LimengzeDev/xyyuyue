using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200001B RID: 27
	public class xy_Weather
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00019010 File Offset: 0x00017210
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_Weather");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00019070 File Offset: 0x00017270
		public bool Add(xy_Weather model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_Weather(");
			strSql.Append("Id,ColumnId,WeatherDate,DataJson,LastUpdateTime)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@WeatherDate,@DataJson,@LastUpdateTime)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@WeatherDate", SqlDbType.Date, 3),
				new SqlParameter("@DataJson", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.WeatherDate;
			parameters[3].Value = model.DataJson;
			parameters[4].Value = model.LastUpdateTime;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00019174 File Offset: 0x00017374
		public bool Update(xy_Weather model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_Weather set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("WeatherDate=@WeatherDate,");
			strSql.Append("DataJson=@DataJson,");
			strSql.Append("LastUpdateTime=@LastUpdateTime");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@WeatherDate", SqlDbType.Date, 3),
				new SqlParameter("@DataJson", SqlDbType.NVarChar, -1),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.WeatherDate;
			parameters[2].Value = model.DataJson;
			parameters[3].Value = model.LastUpdateTime;
			parameters[4].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00019294 File Offset: 0x00017494
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_Weather ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000192F8 File Offset: 0x000174F8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_Weather ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00019334 File Offset: 0x00017534
		public xy_Weather GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,WeatherDate,DataJson,LastUpdateTime from xy_Weather ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_Weather();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000193D4 File Offset: 0x000175D4
		public xy_Weather DataRowToModel(DataRow row)
		{
			xy_Weather model = new xy_Weather();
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
				if (row["WeatherDate"] != null && row["WeatherDate"].ToString() != "")
				{
					model.WeatherDate = new DateTime?(DateTime.Parse(row["WeatherDate"].ToString()));
				}
				if (row["DataJson"] != null)
				{
					model.DataJson = row["DataJson"].ToString();
				}
				if (row["LastUpdateTime"] != null && row["LastUpdateTime"].ToString() != "")
				{
					model.LastUpdateTime = new DateTime?(DateTime.Parse(row["LastUpdateTime"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00019530 File Offset: 0x00017730
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,WeatherDate,DataJson,LastUpdateTime ");
			strSql.Append(" FROM xy_Weather ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0001958C File Offset: 0x0001778C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,WeatherDate,DataJson,LastUpdateTime ");
			strSql.Append(" FROM xy_Weather ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00019624 File Offset: 0x00017824
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_Weather ");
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

		// Token: 0x060001AC RID: 428 RVA: 0x00019680 File Offset: 0x00017880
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
			strSql.Append(")AS Row, T.*  from xy_Weather T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00019734 File Offset: 0x00017934
		public xy_Weather GetModel(int columnid, DateTime datetime)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,WeatherDate,DataJson,LastUpdateTime from xy_Weather ");
			strSql.Append(" where ColumnId=@ColumnId and WeatherDate=@Date");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int),
				new SqlParameter("@Date", SqlDbType.Date)
			};
			parameters[0].Value = columnid;
			parameters[1].Value = datetime.ToString("yyyy-MM-dd");
			new xy_Weather();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
