using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200001D RID: 29
	public class xy_welcome_message
	{
		// Token: 0x060001BB RID: 443 RVA: 0x00019F98 File Offset: 0x00018198
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_welcome_message");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00019FF8 File Offset: 0x000181F8
		public bool Add(xy_welcome_message model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_welcome_message(");
			strSql.Append("Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids,IsIndex)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@MessageContent,@IsEnable,@StarTime,@EndTime,@Type,@SendType,@Ids,@IsIndex)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MessageContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@StarTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsIndex", SqlDbType.Int, 4)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.MessageContent;
			parameters[4].Value = model.IsEnable;
			parameters[5].Value = model.StarTime;
			parameters[6].Value = model.EndTime;
			parameters[7].Value = model.Type;
			parameters[8].Value = model.SendType;
			parameters[9].Value = model.Ids;
			parameters[10].Value = model.IsIndex;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001A1C8 File Offset: 0x000183C8
		public bool Update(xy_welcome_message model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_welcome_message set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("MessageContent=@MessageContent,");
			strSql.Append("IsEnable=@IsEnable,");
			strSql.Append("StarTime=@StarTime,");
			strSql.Append("EndTime=@EndTime,");
			strSql.Append("Type=@Type,");
			strSql.Append("SendType=@SendType,");
			strSql.Append("Ids=@Ids,");
			strSql.Append("IsIndex=@IsIndex");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@MessageContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@StarTime", SqlDbType.DateTime),
				new SqlParameter("@EndTime", SqlDbType.DateTime),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@SendType", SqlDbType.Int, 4),
				new SqlParameter("@Ids", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsIndex", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.MessageContent;
			parameters[3].Value = model.IsEnable;
			parameters[4].Value = model.StarTime;
			parameters[5].Value = model.EndTime;
			parameters[6].Value = model.Type;
			parameters[7].Value = model.SendType;
			parameters[8].Value = model.Ids;
			parameters[9].Value = model.IsIndex;
			parameters[10].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0001A3F8 File Offset: 0x000185F8
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_welcome_message ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0001A45C File Offset: 0x0001865C
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_welcome_message ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0001A498 File Offset: 0x00018698
		public xy_welcome_message GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids,IsIndex from xy_welcome_message ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_welcome_message();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0001A538 File Offset: 0x00018738
		public xy_welcome_message DataRowToModel(DataRow row)
		{
			xy_welcome_message model = new xy_welcome_message();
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
				if (row["MessageContent"] != null)
				{
					model.MessageContent = row["MessageContent"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					model.IsEnable = new int?(int.Parse(row["IsEnable"].ToString()));
				}
				if (row["StarTime"] != null && row["StarTime"].ToString() != "")
				{
					model.StarTime = new DateTime?(DateTime.Parse(row["StarTime"].ToString()));
				}
				if (row["EndTime"] != null && row["EndTime"].ToString() != "")
				{
					model.EndTime = new DateTime?(DateTime.Parse(row["EndTime"].ToString()));
				}
				if (row["Type"] != null && row["Type"].ToString() != "")
				{
					model.Type = new int?(int.Parse(row["Type"].ToString()));
				}
				if (row["SendType"] != null && row["SendType"].ToString() != "")
				{
					model.SendType = new int?(int.Parse(row["SendType"].ToString()));
				}
				if (row["Ids"] != null)
				{
					model.Ids = row["Ids"].ToString();
				}
				if (row["IsIndex"] != null && row["IsIndex"].ToString() != "")
				{
					model.IsIndex = new int?(int.Parse(row["IsIndex"].ToString()));
				}
			}
			return model;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0001A800 File Offset: 0x00018A00
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids,IsIndex ");
			strSql.Append(" FROM xy_welcome_message ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0001A85C File Offset: 0x00018A5C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,MessageContent,IsEnable,StarTime,EndTime,Type,SendType,Ids,IsIndex ");
			strSql.Append(" FROM xy_welcome_message ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0001A8F4 File Offset: 0x00018AF4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_welcome_message ");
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

		// Token: 0x060001C5 RID: 453 RVA: 0x0001A950 File Offset: 0x00018B50
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("SELECT * FROM ( ");
			strSql.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				strSql.Append("order by a." + orderby);
			}
			else
			{
				strSql.Append("order by a.Id desc");
			}
			strSql.Append(")AS Row, a.*,case a.SendType WHEN 0 THEN '全部' WHEN 99 THEN CASE a.Ids WHEN '0' THEN '全体科普牌' ELSE '科普牌：'+ STUFF(( SELECT ',' + v.Name from xy_place v where PATINDEX('%,' + RTRIM(v.Id) + ',%',',' + replace(a.Ids,'|',',') + ',')>0 FOR XML PATH('')), 1, 1, '') end  END as Name,'' as ShowTime,'' as Countdown  from xy_welcome_message a ");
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
