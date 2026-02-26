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
	// Token: 0x0200001E RID: 30
	public class xy_zd_type
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x0001AA0C File Offset: 0x00018C0C
		public bool Exists(int id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_zd_type");
			strSql.Append(" where ");
			strSql.Append(" id = @id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0001AA74 File Offset: 0x00018C74
		public bool Add(xy_zd_type model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_zd_type(");
			strSql.Append("type_name,call_index,sort_id,add_time,add_user_id,last_update_time,last_update_user_id");
			strSql.Append(") values (");
			strSql.Append("@type_name,@call_index,@sort_id,@add_time,@add_user_id,@last_update_time,@last_update_user_id");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@type_name", SqlDbType.NVarChar, 50),
				new SqlParameter("@call_index", SqlDbType.NVarChar, 50),
				new SqlParameter("@sort_id", SqlDbType.Int, 4),
				new SqlParameter("@add_time", SqlDbType.DateTime),
				new SqlParameter("@add_user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@last_update_time", SqlDbType.DateTime),
				new SqlParameter("@last_update_user_id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.type_name;
			parameters[1].Value = model.call_index;
			parameters[2].Value = model.sort_id;
			parameters[3].Value = model.add_time;
			parameters[4].Value = model.add_user_id;
			parameters[5].Value = model.last_update_time;
			parameters[6].Value = model.last_update_user_id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0001ABC8 File Offset: 0x00018DC8
		public bool Update(xy_zd_type model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_zd_type set ");
			strSql.Append(" type_name = @type_name , ");
			strSql.Append(" call_index = @call_index , ");
			strSql.Append(" sort_id = @sort_id , ");
			strSql.Append(" add_time = @add_time , ");
			strSql.Append(" add_user_id = @add_user_id , ");
			strSql.Append(" last_update_time = @last_update_time , ");
			strSql.Append(" last_update_user_id = @last_update_user_id  ");
			strSql.Append(" where id=@id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4),
				new SqlParameter("@type_name", SqlDbType.NVarChar, 50),
				new SqlParameter("@call_index", SqlDbType.NVarChar, 50),
				new SqlParameter("@sort_id", SqlDbType.Int, 4),
				new SqlParameter("@add_time", SqlDbType.DateTime),
				new SqlParameter("@add_user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@last_update_time", SqlDbType.DateTime),
				new SqlParameter("@last_update_user_id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.type_name;
			parameters[2].Value = model.call_index;
			parameters[3].Value = model.sort_id;
			parameters[4].Value = model.add_time;
			parameters[5].Value = model.add_user_id;
			parameters[6].Value = model.last_update_time;
			parameters[7].Value = model.last_update_user_id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0001AD70 File Offset: 0x00018F70
		public bool Delete(int id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_zd_type ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0001ADD2 File Offset: 0x00018FD2
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_zd_type ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0001AE10 File Offset: 0x00019010
		public xy_zd_type GetModel(int id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id, type_name, call_index, sort_id, add_time, add_user_id, last_update_time, last_update_user_id  ");
			strSql.Append("  from xy_zd_type ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4)
			};
			parameters[0].Value = id;
			xy_zd_type model = new xy_zd_type();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["id"].ToString() != "")
				{
					model.id = int.Parse(ds.Tables[0].Rows[0]["id"].ToString());
				}
				model.type_name = ds.Tables[0].Rows[0]["type_name"].ToString();
				model.call_index = ds.Tables[0].Rows[0]["call_index"].ToString();
				if (ds.Tables[0].Rows[0]["sort_id"].ToString() != "")
				{
					model.sort_id = int.Parse(ds.Tables[0].Rows[0]["sort_id"].ToString());
				}
				if (ds.Tables[0].Rows[0]["add_time"].ToString() != "")
				{
					model.add_time = DateTime.Parse(ds.Tables[0].Rows[0]["add_time"].ToString());
				}
				if (ds.Tables[0].Rows[0]["add_user_id"].ToString() != "")
				{
					model.add_user_id = new Guid(ds.Tables[0].Rows[0]["add_user_id"].ToString());
				}
				if (ds.Tables[0].Rows[0]["last_update_time"].ToString() != "")
				{
					model.last_update_time = DateTime.Parse(ds.Tables[0].Rows[0]["last_update_time"].ToString());
				}
				if (ds.Tables[0].Rows[0]["last_update_user_id"].ToString() != "")
				{
					model.last_update_user_id = new Guid(ds.Tables[0].Rows[0]["last_update_user_id"].ToString());
				}
				return model;
			}
			return null;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001B148 File Offset: 0x00019348
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from xy_zd_type ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001B1A8 File Offset: 0x000193A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from xy_zd_type ");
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

		// Token: 0x060001CF RID: 463 RVA: 0x0001B254 File Offset: 0x00019454
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0001B264 File Offset: 0x00019464
		public xy_zd_type GetModelByCache(int id)
		{
			string CacheKey = "xy_zd_type-Model-" + id.ToString();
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
			return (xy_zd_type)objModel;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0001B2DC File Offset: 0x000194DC
		public List<xy_zd_type> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001B304 File Offset: 0x00019504
		public List<xy_zd_type> DataTableToList(DataTable dt)
		{
			List<xy_zd_type> modelList = new List<xy_zd_type>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					xy_zd_type model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001B350 File Offset: 0x00019550
		public xy_zd_type DataRowToModel(DataRow row)
		{
			xy_zd_type model = new xy_zd_type();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = int.Parse(row["id"].ToString());
				}
				model.type_name = row["type_name"].ToString();
				model.call_index = row["call_index"].ToString();
				if (row["sort_id"] != null && row["sort_id"].ToString() != "")
				{
					model.sort_id = int.Parse(row["sort_id"].ToString());
				}
				if (row["add_time"] != null && row["add_time"].ToString() != "")
				{
					model.add_time = DateTime.Parse(row["add_time"].ToString());
				}
				if (row["add_user_id"] != null && row["add_user_id"].ToString() != "")
				{
					model.add_user_id = new Guid(row["add_user_id"].ToString());
				}
				if (row["last_update_time"] != null && row["last_update_time"].ToString() != "")
				{
					model.last_update_time = DateTime.Parse(row["last_update_time"].ToString());
				}
				if (row["last_update_user_id"] != null && row["last_update_user_id"].ToString() != "")
				{
					model.last_update_user_id = new Guid(row["last_update_user_id"].ToString());
				}
			}
			return model;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0001B530 File Offset: 0x00019730
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_zd_type ");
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

		// Token: 0x060001D5 RID: 469 RVA: 0x0001B590 File Offset: 0x00019790
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from xy_zd_type T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001B640 File Offset: 0x00019840
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "xy_zd_type")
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

		// Token: 0x060001D7 RID: 471 RVA: 0x0001B6E4 File Offset: 0x000198E4
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "xy_zd_type")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "xy_zd_type", 360, null);
		}
	}
}
