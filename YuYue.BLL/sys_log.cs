using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.Common;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200000B RID: 11
	public class sys_log
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0000C654 File Offset: 0x0000A854
		public bool Exists(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from sys_log");
			strSql.Append(" where ");
			strSql.Append(" id = @id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000C6C0 File Offset: 0x0000A8C0
		public bool Add(sys_log model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into sys_log(");
			strSql.Append("id,UrlReferrer,UrlReferrerArgs,CallMethod,CallMethodArgs,RequestType,add_time,StausText,ColumnId,ColumnPath,user_id,user_cname,module_id,action_name,remark,user_ip,browser,OS");
			strSql.Append(") values (");
			strSql.Append("@id,@UrlReferrer,@UrlReferrerArgs,@CallMethod,@CallMethodArgs,@RequestType,@add_time,@StausText,@ColumnId,@ColumnPath,@user_id,@user_cname,@module_id,@action_name,@remark,@user_ip,@browser,@OS");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UrlReferrer", SqlDbType.NVarChar, -1),
				new SqlParameter("@UrlReferrerArgs", SqlDbType.NVarChar, -1),
				new SqlParameter("@CallMethod", SqlDbType.NVarChar, -1),
				new SqlParameter("@CallMethodArgs", SqlDbType.NVarChar, -1),
				new SqlParameter("@RequestType", SqlDbType.NVarChar, 50),
				new SqlParameter("@add_time", SqlDbType.DateTime),
				new SqlParameter("@StausText", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@user_cname", SqlDbType.NVarChar, 100),
				new SqlParameter("@module_id", SqlDbType.NVarChar, 50),
				new SqlParameter("@action_name", SqlDbType.NVarChar, 100),
				new SqlParameter("@remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@user_ip", SqlDbType.NVarChar, 30),
				new SqlParameter("@browser", SqlDbType.NVarChar, 50),
				new SqlParameter("@OS", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.UrlReferrer;
			parameters[2].Value = model.UrlReferrerArgs;
			parameters[3].Value = model.CallMethod;
			parameters[4].Value = model.CallMethodArgs;
			parameters[5].Value = model.RequestType;
			parameters[6].Value = model.add_time;
			parameters[7].Value = model.StausText;
			parameters[8].Value = model.ColumnId;
			parameters[9].Value = model.ColumnPath;
			parameters[10].Value = model.user_id;
			parameters[11].Value = model.user_cname;
			parameters[12].Value = model.module_id;
			parameters[13].Value = model.action_name;
			parameters[14].Value = model.remark;
			parameters[15].Value = model.user_ip;
			parameters[16].Value = model.browser;
			parameters[17].Value = model.OS;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000C974 File Offset: 0x0000AB74
		public bool Update(sys_log model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update sys_log set ");
			strSql.Append(" id = @id , ");
			strSql.Append(" UrlReferrer = @UrlReferrer , ");
			strSql.Append(" UrlReferrerArgs = @UrlReferrerArgs , ");
			strSql.Append(" CallMethod = @CallMethod , ");
			strSql.Append(" CallMethodArgs = @CallMethodArgs , ");
			strSql.Append(" RequestType = @RequestType , ");
			strSql.Append(" add_time = @add_time , ");
			strSql.Append(" StausText = @StausText , ");
			strSql.Append(" ColumnId = @ColumnId , ");
			strSql.Append(" ColumnPath = @ColumnPath , ");
			strSql.Append(" user_id = @user_id , ");
			strSql.Append(" user_cname = @user_cname , ");
			strSql.Append(" module_id = @module_id , ");
			strSql.Append(" action_name = @action_name , ");
			strSql.Append(" remark = @remark , ");
			strSql.Append(" user_ip = @user_ip , ");
			strSql.Append(" browser = @browser , ");
			strSql.Append(" OS = @OS  ");
			strSql.Append(" where id=@id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UrlReferrer", SqlDbType.NVarChar, -1),
				new SqlParameter("@UrlReferrerArgs", SqlDbType.NVarChar, -1),
				new SqlParameter("@CallMethod", SqlDbType.NVarChar, -1),
				new SqlParameter("@CallMethodArgs", SqlDbType.NVarChar, -1),
				new SqlParameter("@RequestType", SqlDbType.NVarChar, 50),
				new SqlParameter("@add_time", SqlDbType.DateTime),
				new SqlParameter("@StausText", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@user_cname", SqlDbType.NVarChar, 100),
				new SqlParameter("@module_id", SqlDbType.NVarChar, 50),
				new SqlParameter("@action_name", SqlDbType.NVarChar, 100),
				new SqlParameter("@remark", SqlDbType.NVarChar, -1),
				new SqlParameter("@user_ip", SqlDbType.NVarChar, 30),
				new SqlParameter("@browser", SqlDbType.NVarChar, 50),
				new SqlParameter("@OS", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.UrlReferrer;
			parameters[2].Value = model.UrlReferrerArgs;
			parameters[3].Value = model.CallMethod;
			parameters[4].Value = model.CallMethodArgs;
			parameters[5].Value = model.RequestType;
			parameters[6].Value = model.add_time;
			parameters[7].Value = model.StausText;
			parameters[8].Value = model.ColumnId;
			parameters[9].Value = model.ColumnPath;
			parameters[10].Value = model.user_id;
			parameters[11].Value = model.user_cname;
			parameters[12].Value = model.module_id;
			parameters[13].Value = model.action_name;
			parameters[14].Value = model.remark;
			parameters[15].Value = model.user_ip;
			parameters[16].Value = model.browser;
			parameters[17].Value = model.OS;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000CCDC File Offset: 0x0000AEDC
		public bool Delete(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from sys_log ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000CD40 File Offset: 0x0000AF40
		public bool Clear(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from sys_log ");
			if (!string.IsNullOrEmpty(strWhere))
			{
				strSql.Append(" where  " + DataSecurity.FilteSQLStr(strWhere) + " ");
			}
			return DbHelperSQL.ExecuteSql(strSql.ToString(), null) > 0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000CD95 File Offset: 0x0000AF95
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sys_log ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
		public sys_log GetModel(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id, UrlReferrer, UrlReferrerArgs, CallMethod, CallMethodArgs, RequestType, add_time, StausText, ColumnId, ColumnPath, user_id, user_cname, module_id, action_name, remark, user_ip, browser, OS  ");
			strSql.Append("  from sys_log ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			sys_log model = new sys_log();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["id"].ToString() != "")
				{
					model.id = new Guid(ds.Tables[0].Rows[0]["id"].ToString());
				}
				model.UrlReferrer = ds.Tables[0].Rows[0]["UrlReferrer"].ToString();
				model.UrlReferrerArgs = ds.Tables[0].Rows[0]["UrlReferrerArgs"].ToString();
				model.CallMethod = ds.Tables[0].Rows[0]["CallMethod"].ToString();
				model.CallMethodArgs = ds.Tables[0].Rows[0]["CallMethodArgs"].ToString();
				model.RequestType = ds.Tables[0].Rows[0]["RequestType"].ToString();
				if (ds.Tables[0].Rows[0]["add_time"].ToString() != "")
				{
					model.add_time = DateTime.Parse(ds.Tables[0].Rows[0]["add_time"].ToString());
				}
				model.StausText = ds.Tables[0].Rows[0]["StausText"].ToString();
				if (ds.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(ds.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				model.ColumnPath = ds.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (ds.Tables[0].Rows[0]["user_id"].ToString() != "")
				{
					model.user_id = new Guid(ds.Tables[0].Rows[0]["user_id"].ToString());
				}
				model.user_cname = ds.Tables[0].Rows[0]["user_cname"].ToString();
				model.module_id = ds.Tables[0].Rows[0]["module_id"].ToString();
				model.action_name = ds.Tables[0].Rows[0]["action_name"].ToString();
				model.remark = ds.Tables[0].Rows[0]["remark"].ToString();
				model.user_ip = ds.Tables[0].Rows[0]["user_ip"].ToString();
				model.browser = ds.Tables[0].Rows[0]["browser"].ToString();
				model.OS = ds.Tables[0].Rows[0]["OS"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000D254 File Offset: 0x0000B454
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from sys_log ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000D2B4 File Offset: 0x0000B4B4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from sys_log ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			if (filedOrder.Trim() != "")
			{
				strSql.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000D360 File Offset: 0x0000B560
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000D370 File Offset: 0x0000B570
		public sys_log GetModelByCache(Guid id)
		{
			string str = "sys_log-Model-";
			Guid guid = id;
			string CacheKey = str + guid.ToString();
			object objModel = DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = this.GetModel(id);
					if (objModel != null)
					{
						int ModelCache = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(CacheKey, objModel, DateTime.Now.AddMinutes((double)ModelCache), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (sys_log)objModel;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		public List<sys_log> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000D418 File Offset: 0x0000B618
		public List<sys_log> DataTableToList(DataTable dt)
		{
			List<sys_log> modelList = new List<sys_log>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					sys_log model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000D464 File Offset: 0x0000B664
		public sys_log DataRowToModel(DataRow row)
		{
			sys_log model = new sys_log();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = new Guid(row["id"].ToString());
				}
				model.UrlReferrer = row["UrlReferrer"].ToString();
				model.UrlReferrerArgs = row["UrlReferrerArgs"].ToString();
				model.CallMethod = row["CallMethod"].ToString();
				model.CallMethodArgs = row["CallMethodArgs"].ToString();
				model.RequestType = row["RequestType"].ToString();
				if (row["add_time"] != null && row["add_time"].ToString() != "")
				{
					model.add_time = DateTime.Parse(row["add_time"].ToString());
				}
				model.StausText = row["StausText"].ToString();
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				model.ColumnPath = row["ColumnPath"].ToString();
				if (row["user_id"] != null && row["user_id"].ToString() != "")
				{
					model.user_id = new Guid(row["user_id"].ToString());
				}
				model.user_cname = row["user_cname"].ToString();
				model.module_id = row["module_id"].ToString();
				model.action_name = row["action_name"].ToString();
				model.remark = row["remark"].ToString();
				model.user_ip = row["user_ip"].ToString();
				model.browser = row["browser"].ToString();
				model.OS = row["OS"].ToString();
			}
			return model;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000D6C4 File Offset: 0x0000B8C4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from sys_log ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000D724 File Offset: 0x0000B924
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from sys_log T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "sys_log")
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

		// Token: 0x060000C7 RID: 199 RVA: 0x0000D878 File Offset: 0x0000BA78
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "sys_log")
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.NVarChar, -1),
				new SqlParameter("@pageSize", SqlDbType.Int),
				new SqlParameter("@pageIndex", SqlDbType.Int),
				new SqlParameter("@filedOrder", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, -1),
				new SqlParameter("@filedShow", SqlDbType.NVarChar, -1)
			};
			parameters[0].Value = tbName;
			parameters[1].Value = pageSize;
			parameters[2].Value = pageIndex;
			parameters[3].Value = filedOrder;
			parameters[4].Value = DataSecurity.FilteSQLStr(strWhere);
			parameters[5].Value = filedShow;
			string storedProcName = "UP_GetListByPage";
			IDataParameter[] parameters2 = parameters;
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "sys_log", 360, null);
		}
	}
}
