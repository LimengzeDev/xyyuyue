using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200001A RID: 26
	public class xy_scan
	{
		// Token: 0x06000194 RID: 404 RVA: 0x00018680 File Offset: 0x00016880
		public bool Exists(Guid sid)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_scan");
			strSql.Append(" where sid=@sid ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = sid;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000186E0 File Offset: 0x000168E0
		public bool Add(xy_scan model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_scan(");
			strSql.Append("sid,user_id,token,stype,s_time,c_time,isok,memo)");
			strSql.Append(" values (");
			strSql.Append("@sid,@user_id,@token,@stype,@s_time,@c_time,@isok,@memo)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@token", SqlDbType.NVarChar, 50),
				new SqlParameter("@stype", SqlDbType.NVarChar, 50),
				new SqlParameter("@s_time", SqlDbType.DateTime),
				new SqlParameter("@c_time", SqlDbType.DateTime),
				new SqlParameter("@isok", SqlDbType.Int, 4),
				new SqlParameter("@memo", SqlDbType.NVarChar, -1)
			};
			parameters[0].Value = model.sid;
			parameters[1].Value = model.user_id;
			parameters[2].Value = model.token;
			parameters[3].Value = model.stype;
			parameters[4].Value = model.s_time;
			parameters[5].Value = model.c_time;
			parameters[6].Value = model.isok;
			parameters[7].Value = model.memo;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00018848 File Offset: 0x00016A48
		public bool Update(xy_scan model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_scan set ");
			strSql.Append("user_id=@user_id,");
			strSql.Append("token=@token,");
			strSql.Append("stype=@stype,");
			strSql.Append("s_time=@s_time,");
			strSql.Append("c_time=@c_time,");
			strSql.Append("isok=@isok,");
			strSql.Append("memo=@memo");
			strSql.Append(" where sid=@sid ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@token", SqlDbType.NVarChar, 50),
				new SqlParameter("@stype", SqlDbType.NVarChar, 50),
				new SqlParameter("@s_time", SqlDbType.DateTime),
				new SqlParameter("@c_time", SqlDbType.DateTime),
				new SqlParameter("@isok", SqlDbType.Int, 4),
				new SqlParameter("@memo", SqlDbType.NVarChar, -1),
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.user_id;
			parameters[1].Value = model.token;
			parameters[2].Value = model.stype;
			parameters[3].Value = model.s_time;
			parameters[4].Value = model.c_time;
			parameters[5].Value = model.isok;
			parameters[6].Value = model.memo;
			parameters[7].Value = model.sid;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000189EC File Offset: 0x00016BEC
		public bool Delete(Guid sid)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_scan ");
			strSql.Append(" where sid=@sid ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = sid;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00018A50 File Offset: 0x00016C50
		public bool DeleteList(string sidlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_scan ");
			stringBuilder.Append(" where sid in (" + sidlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00018A8C File Offset: 0x00016C8C
		public xy_scan GetModel(Guid sid)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 sid,user_id,token,stype,s_time,c_time,isok,memo from xy_scan ");
			strSql.Append(" where sid=@sid ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = sid;
			new xy_scan();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00018B2C File Offset: 0x00016D2C
		public xy_scan DataRowToModel(DataRow row)
		{
			xy_scan model = new xy_scan();
			if (row != null)
			{
				if (row["sid"] != null && row["sid"].ToString() != "")
				{
					model.sid = new Guid(row["sid"].ToString());
				}
				if (row["user_id"] != null && row["user_id"].ToString() != "")
				{
					model.user_id = new Guid(row["user_id"].ToString());
				}
				if (row["token"] != null)
				{
					model.token = row["token"].ToString();
				}
				if (row["stype"] != null)
				{
					model.stype = row["stype"].ToString();
				}
				if (row["s_time"] != null && row["s_time"].ToString() != "")
				{
					model.s_time = new DateTime?(DateTime.Parse(row["s_time"].ToString()));
				}
				if (row["c_time"] != null && row["c_time"].ToString() != "")
				{
					model.c_time = new DateTime?(DateTime.Parse(row["c_time"].ToString()));
				}
				if (row["isok"] != null && row["isok"].ToString() != "")
				{
					model.isok = new int?(int.Parse(row["isok"].ToString()));
				}
				if (row["memo"] != null)
				{
					model.memo = row["memo"].ToString();
				}
			}
			return model;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00018D14 File Offset: 0x00016F14
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select sid,user_id,token,stype,s_time,c_time,isok,memo ");
			strSql.Append(" FROM xy_scan ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00018D70 File Offset: 0x00016F70
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" sid,user_id,token,stype,s_time,c_time,isok,memo ");
			strSql.Append(" FROM xy_scan ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00018E08 File Offset: 0x00017008
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_scan ");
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

		// Token: 0x0600019E RID: 414 RVA: 0x00018E64 File Offset: 0x00017064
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
				strSql.Append("order by T.sid desc");
			}
			strSql.Append(")AS Row, T.*  from xy_scan T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00018F18 File Offset: 0x00017118
		public bool ExistsCheck(Guid sid)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_scan");
			strSql.Append(" where ");
			strSql.Append(" sid = @sid  and isok<>1");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = sid;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00018F84 File Offset: 0x00017184
		public bool Delete(Guid sid, int isok)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_scan ");
			strSql.Append(" where sid=@sid and isok=@isok ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@sid", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isok", SqlDbType.Int, 4)
			};
			parameters[0].Value = sid;
			parameters[1].Value = isok;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}
	}
}
