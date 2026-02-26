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
	// Token: 0x0200001F RID: 31
	public class xy_zd_value
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x0001B7C0 File Offset: 0x000199C0
		public bool Exists(int id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_zd_value");
			strSql.Append(" where ");
			strSql.Append(" id = @id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001B828 File Offset: 0x00019A28
		public bool Add(xy_zd_value model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_zd_value(");
			strSql.Append("type_id,zd_name,zd_code,description,parent_code,sort_id,add_time,add_user_id,last_update_time,last_update_user_id");
			strSql.Append(") values (");
			strSql.Append("@type_id,@zd_name,@zd_code,@description,@parent_code,@sort_id,@add_time,@add_user_id,@last_update_time,@last_update_user_id");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@type_id", SqlDbType.Int, 4),
				new SqlParameter("@zd_name", SqlDbType.NVarChar, 50),
				new SqlParameter("@zd_code", SqlDbType.NVarChar, 50),
				new SqlParameter("@description", SqlDbType.NVarChar, -1),
				new SqlParameter("@parent_code", SqlDbType.NVarChar, 50),
				new SqlParameter("@sort_id", SqlDbType.Int, 4),
				new SqlParameter("@add_time", SqlDbType.DateTime),
				new SqlParameter("@add_user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@last_update_time", SqlDbType.DateTime),
				new SqlParameter("@last_update_user_id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.type_id;
			parameters[1].Value = model.zd_name;
			parameters[2].Value = model.zd_code;
			parameters[3].Value = model.description;
			parameters[4].Value = model.parent_code;
			parameters[5].Value = model.sort_id;
			parameters[6].Value = model.add_time;
			parameters[7].Value = model.add_user_id;
			parameters[8].Value = model.last_update_time;
			parameters[9].Value = model.last_update_user_id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0001B9E0 File Offset: 0x00019BE0
		public bool Update(xy_zd_value model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_zd_value set ");
			strSql.Append(" type_id = @type_id , ");
			strSql.Append(" zd_name = @zd_name , ");
			strSql.Append(" zd_code = @zd_code , ");
			strSql.Append(" description = @description , ");
			strSql.Append(" parent_code = @parent_code , ");
			strSql.Append(" sort_id = @sort_id , ");
			strSql.Append(" add_time = @add_time , ");
			strSql.Append(" add_user_id = @add_user_id , ");
			strSql.Append(" last_update_time = @last_update_time , ");
			strSql.Append(" last_update_user_id = @last_update_user_id  ");
			strSql.Append(" where id=@id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4),
				new SqlParameter("@type_id", SqlDbType.Int, 4),
				new SqlParameter("@zd_name", SqlDbType.NVarChar, 50),
				new SqlParameter("@zd_code", SqlDbType.NVarChar, 50),
				new SqlParameter("@description", SqlDbType.NVarChar, -1),
				new SqlParameter("@parent_code", SqlDbType.NVarChar, 50),
				new SqlParameter("@sort_id", SqlDbType.Int, 4),
				new SqlParameter("@add_time", SqlDbType.DateTime),
				new SqlParameter("@add_user_id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@last_update_time", SqlDbType.DateTime),
				new SqlParameter("@last_update_user_id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.type_id;
			parameters[2].Value = model.zd_name;
			parameters[3].Value = model.zd_code;
			parameters[4].Value = model.description;
			parameters[5].Value = model.parent_code;
			parameters[6].Value = model.sort_id;
			parameters[7].Value = model.add_time;
			parameters[8].Value = model.add_user_id;
			parameters[9].Value = model.last_update_time;
			parameters[10].Value = model.last_update_user_id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0001BC10 File Offset: 0x00019E10
		public bool Delete(int id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_zd_value ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0001BC72 File Offset: 0x00019E72
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_zd_value ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0001BCB0 File Offset: 0x00019EB0
		public xy_zd_value GetModel(int id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id, type_id, zd_name, zd_code, description, parent_code, sort_id, add_time, add_user_id, last_update_time, last_update_user_id  ");
			strSql.Append("  from xy_zd_value ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.Int, 4)
			};
			parameters[0].Value = id;
			xy_zd_value model = new xy_zd_value();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["id"].ToString() != "")
				{
					model.id = int.Parse(ds.Tables[0].Rows[0]["id"].ToString());
				}
				if (ds.Tables[0].Rows[0]["type_id"].ToString() != "")
				{
					model.type_id = int.Parse(ds.Tables[0].Rows[0]["type_id"].ToString());
				}
				model.zd_name = ds.Tables[0].Rows[0]["zd_name"].ToString();
				model.zd_code = ds.Tables[0].Rows[0]["zd_code"].ToString();
				model.description = ds.Tables[0].Rows[0]["description"].ToString();
				model.parent_code = ds.Tables[0].Rows[0]["parent_code"].ToString();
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

		// Token: 0x060001DF RID: 479 RVA: 0x0001C0A4 File Offset: 0x0001A2A4
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from xy_zd_value ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0001C104 File Offset: 0x0001A304
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from xy_zd_value ");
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

		// Token: 0x060001E1 RID: 481 RVA: 0x0001C1B0 File Offset: 0x0001A3B0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		public xy_zd_value GetModelByCache(int id)
		{
			string CacheKey = "xy_zd_value-Model-" + id.ToString();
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
			return (xy_zd_value)objModel;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0001C238 File Offset: 0x0001A438
		public List<xy_zd_value> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0001C260 File Offset: 0x0001A460
		public List<xy_zd_value> DataTableToList(DataTable dt)
		{
			List<xy_zd_value> modelList = new List<xy_zd_value>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					xy_zd_value model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001C2AC File Offset: 0x0001A4AC
		public xy_zd_value DataRowToModel(DataRow row)
		{
			xy_zd_value model = new xy_zd_value();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = int.Parse(row["id"].ToString());
				}
				if (row["type_id"] != null && row["type_id"].ToString() != "")
				{
					model.type_id = int.Parse(row["type_id"].ToString());
				}
				model.zd_name = row["zd_name"].ToString();
				model.zd_code = row["zd_code"].ToString();
				model.description = row["description"].ToString();
				model.parent_code = row["parent_code"].ToString();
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

		// Token: 0x060001E6 RID: 486 RVA: 0x0001C4FC File Offset: 0x0001A6FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_zd_value ");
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

		// Token: 0x060001E7 RID: 487 RVA: 0x0001C55C File Offset: 0x0001A75C
		public string GetZdCode(int type_id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select isnull(max(zd_code),100)+1 zd_code from xy_zd_value  where [type_id]=@type_id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@type_id", SqlDbType.Int, 4)
			};
			parameters[0].Value = type_id;
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters, null);
			if (obj == null)
			{
				return "";
			}
			return obj.ToString();
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001C5BC File Offset: 0x0001A7BC
		public DataSet GetZdList(string call_index, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select b.[type_name],a.* from xy_zd_value a inner join xy_zd_type b on a.[type_id]=b.id where b.call_index=@call_index ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" and " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" order by sort_id,id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@call_index", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = call_index;
			return DbHelperSQL.Query(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001C640 File Offset: 0x0001A840
		public DataSet GetTreeListChild(string parent_code, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  id, zd_code,zd_name, parent_code, [type_id],  sort_id,last_update_time,case when parent_code='0'  then 1 else 0 end as isParent  from xy_zd_value ");
			strSql.Append(" where parent_code=@parent_code ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" and " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" order by sort_id,id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@parent_code", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = parent_code;
			return DbHelperSQL.Query(strSql.ToString(), parameters, null);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0001C6D0 File Offset: 0x0001A8D0
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from xy_zd_value T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0001C780 File Offset: 0x0001A980
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "xy_zd_value")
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

		// Token: 0x060001EC RID: 492 RVA: 0x0001C824 File Offset: 0x0001AA24
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "xy_zd_value")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "xy_zd_value", 360, null);
		}
	}
}
