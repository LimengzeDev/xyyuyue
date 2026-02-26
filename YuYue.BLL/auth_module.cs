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
	// Token: 0x02000003 RID: 3
	public class auth_module
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002F98 File Offset: 0x00001198
		public bool Exists(string ModuleId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_module");
			strSql.Append(" where ");
			strSql.Append(" ModuleId = @ModuleId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = ModuleId;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003000 File Offset: 0x00001200
		public bool Add(auth_module model)
		{
			int rowsAffected = 0;
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleIcon", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ButtonID", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsShow", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.ModuleId;
			parameters[1].Value = model.ModuleName;
			parameters[2].Value = model.ModuleUrl;
			parameters[3].Value = model.ParentModuleId;
			parameters[4].Value = model.ModuleIcon;
			parameters[5].Value = model.ModuleType;
			parameters[6].Value = model.ButtonID;
			parameters[7].Value = model.IsShow;
			string storedProcName = "UP_Module_Add";
			IDataParameter[] parameters2 = parameters;
			DbHelperSQL.RunProcedure(storedProcName, parameters2, out rowsAffected, null);
			return rowsAffected > 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003130 File Offset: 0x00001330
		public bool Update(string filedSet, string ModuleId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update auth_module set " + filedSet);
			strSql.Append(" where  ModuleId = @ModuleId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = ModuleId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003198 File Offset: 0x00001398
		public bool Update(auth_module model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update auth_module set ");
			strSql.Append(" ModuleId = @ModuleId , ");
			strSql.Append(" IsShow = @IsShow , ");
			strSql.Append(" OrderId = @OrderId , ");
			strSql.Append(" ModuleName = @ModuleName , ");
			strSql.Append(" ModuleUrl = @ModuleUrl , ");
			strSql.Append(" ParentModuleId = @ParentModuleId , ");
			strSql.Append(" ModulePath = @ModulePath , ");
			strSql.Append(" ModuleDepth = @ModuleDepth , ");
			strSql.Append(" ModuleIcon = @ModuleIcon , ");
			strSql.Append(" ModuleType = @ModuleType , ");
			strSql.Append(" ButtonID = @ButtonID  ");
			strSql.Append(" where ModuleId=@ModuleId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsShow", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ModuleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModulePath", SqlDbType.NVarChar, 255),
				new SqlParameter("@ModuleDepth", SqlDbType.Int, 4),
				new SqlParameter("@ModuleIcon", SqlDbType.NVarChar, 50),
				new SqlParameter("@ModuleType", SqlDbType.Int, 4),
				new SqlParameter("@ButtonID", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.ModuleId;
			parameters[1].Value = model.IsShow;
			parameters[2].Value = model.OrderId;
			parameters[3].Value = model.ModuleName;
			parameters[4].Value = model.ModuleUrl;
			parameters[5].Value = model.ParentModuleId;
			parameters[6].Value = model.ModulePath;
			parameters[7].Value = model.ModuleDepth;
			parameters[8].Value = model.ModuleIcon;
			parameters[9].Value = model.ModuleType;
			parameters[10].Value = model.ButtonID;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000033D0 File Offset: 0x000015D0
		public bool Delete(string ModuleId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from auth_module ");
			strSql.Append(" where ModuleId=@ModuleId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = ModuleId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000342F File Offset: 0x0000162F
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from auth_module ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000346C File Offset: 0x0000166C
		public auth_module GetModel(string ModuleId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ModuleId, IsShow, OrderId, ModuleName, ModuleUrl, ParentModuleId, ModulePath, ModuleDepth, ModuleIcon, ModuleType, ButtonID  ");
			strSql.Append("  from auth_module ");
			strSql.Append(" where ModuleId=@ModuleId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = ModuleId;
			auth_module model = new auth_module();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				model.ModuleId = ds.Tables[0].Rows[0]["ModuleId"].ToString();
				if (ds.Tables[0].Rows[0]["IsShow"].ToString() != "")
				{
					model.IsShow = int.Parse(ds.Tables[0].Rows[0]["IsShow"].ToString());
				}
				if (ds.Tables[0].Rows[0]["OrderId"].ToString() != "")
				{
					model.OrderId = int.Parse(ds.Tables[0].Rows[0]["OrderId"].ToString());
				}
				model.ModuleName = ds.Tables[0].Rows[0]["ModuleName"].ToString();
				model.ModuleUrl = ds.Tables[0].Rows[0]["ModuleUrl"].ToString();
				model.ParentModuleId = ds.Tables[0].Rows[0]["ParentModuleId"].ToString();
				model.ModulePath = ds.Tables[0].Rows[0]["ModulePath"].ToString();
				if (ds.Tables[0].Rows[0]["ModuleDepth"].ToString() != "")
				{
					model.ModuleDepth = int.Parse(ds.Tables[0].Rows[0]["ModuleDepth"].ToString());
				}
				model.ModuleIcon = ds.Tables[0].Rows[0]["ModuleIcon"].ToString();
				if (ds.Tables[0].Rows[0]["ModuleType"].ToString() != "")
				{
					model.ModuleType = int.Parse(ds.Tables[0].Rows[0]["ModuleType"].ToString());
				}
				model.ButtonID = ds.Tables[0].Rows[0]["ButtonID"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000037B8 File Offset: 0x000019B8
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from auth_module ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003818 File Offset: 0x00001A18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from auth_module ");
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

		// Token: 0x0600001E RID: 30 RVA: 0x000038C4 File Offset: 0x00001AC4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000038D4 File Offset: 0x00001AD4
		public auth_module GetModelByCache(string ModuleId)
		{
			string CacheKey = "auth_module-Model-" + ModuleId;
			object objModel = DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = this.GetModel(ModuleId);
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
			return (auth_module)objModel;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003944 File Offset: 0x00001B44
		public List<auth_module> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000396C File Offset: 0x00001B6C
		public List<auth_module> DataTableToList(DataTable dt)
		{
			List<auth_module> modelList = new List<auth_module>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					auth_module model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000039B8 File Offset: 0x00001BB8
		public auth_module DataRowToModel(DataRow row)
		{
			auth_module model = new auth_module();
			if (row != null)
			{
				model.ModuleId = row["ModuleId"].ToString();
				if (row["IsShow"] != null && row["IsShow"].ToString() != "")
				{
					model.IsShow = int.Parse(row["IsShow"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					model.OrderId = int.Parse(row["OrderId"].ToString());
				}
				model.ModuleName = row["ModuleName"].ToString();
				model.ModuleUrl = row["ModuleUrl"].ToString();
				model.ParentModuleId = row["ParentModuleId"].ToString();
				model.ModulePath = row["ModulePath"].ToString();
				if (row["ModuleDepth"] != null && row["ModuleDepth"].ToString() != "")
				{
					model.ModuleDepth = int.Parse(row["ModuleDepth"].ToString());
				}
				model.ModuleIcon = row["ModuleIcon"].ToString();
				if (row["ModuleType"] != null && row["ModuleType"].ToString() != "")
				{
					model.ModuleType = int.Parse(row["ModuleType"].ToString());
				}
				model.ButtonID = row["ButtonID"].ToString();
			}
			return model;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003B7C File Offset: 0x00001D7C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_module ");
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

		// Token: 0x06000024 RID: 36 RVA: 0x00003BDC File Offset: 0x00001DDC
		public int GetModuleId(string parentModuleId)
		{
			StringBuilder strSql = new StringBuilder();
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ParentModuleId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = parentModuleId;
			strSql.Append("select isnull(max(ModuleId),0)+1 from auth_module where ParentModuleId=@ParentModuleId");
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters, null);
			if (obj == null)
			{
				return 1;
			}
			return (int)obj;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003C38 File Offset: 0x00001E38
		public DataSet GetList(string ParentId, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  ModuleId, ModuleName, ModuleUrl, ParentModuleId, ModulePath, ModuleDepth, ModuleIcon, ModuleType, IsShow, OrderId, ButtonID,case when ModuleType=1 then 1 else 0 end as isParent  from auth_module ");
			strSql.Append(" where 1=1 ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" order by OrderId,ModuleId  ");
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003C9C File Offset: 0x00001E9C
		public DataSet GetListChild(string ParentId, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  ModuleId, ModuleName, ModuleUrl, ParentModuleId, ModulePath, ModuleDepth, ModuleIcon, ModuleType, IsShow, OrderId, ButtonID,case when ModuleType=1 then 1 else 0 end as isParent  from auth_module ");
			strSql.Append(" where ParentModuleId=@ParentId ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" and " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" order by OrderId,ModuleId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ParentId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = ParentId;
			return DbHelperSQL.Query(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003D2C File Offset: 0x00001F2C
		public object MoveUp(string ModuleId)
		{
			SqlParameter[] parameter = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", ModuleId)
			};
			string storedProcName = "UP_Module_moveup";
			IDataParameter[] parameters = parameter;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003D5C File Offset: 0x00001F5C
		public object MoveDown(string ModuleId)
		{
			SqlParameter[] parameter = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", ModuleId)
			};
			string storedProcName = "UP_Module_movedown";
			IDataParameter[] parameters = parameter;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003D8C File Offset: 0x00001F8C
		public bool DeleteProcedure(string MenuId)
		{
			int rowsAffected = 0;
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = MenuId;
			string storedProcName = "UP_Module_Delete";
			IDataParameter[] parameters2 = parameters;
			DbHelperSQL.RunProcedure(storedProcName, parameters2, out rowsAffected, null);
			return rowsAffected > 0;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003DD4 File Offset: 0x00001FD4
		public DataSet GetModuleTree(string strWhere, int Top = 0)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" ModuleId as id,ParentModuleId as pId,ModuleUrl,ModuleName as name");
			strSql.Append(" FROM auth_module ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by  OrderId ");
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003E64 File Offset: 0x00002064
		public List<auth_module_tree> GetAuthTree(string ParentModuleId, string UserAuthStr)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ModuleId as id,ParentModuleId as parentId,ModuleName as title,'T'+ModuleId as field, ModuleDepth as depth,ModuleUrl as href");
			strSql.Append(" from auth_module where ParentModuleId='" + ParentModuleId + "'  ");
			if (UserAuthStr != null)
			{
				strSql.Append("  and charindex(convert(varchar(50),'|'+ModuleId +'|'),'" + UserAuthStr + "')>0 ");
			}
			strSql.Append(" order by  OrderId ");
			List<auth_module_tree> modelList = JsonHelper.DeserializeObject<List<auth_module_tree>>(JsonHelper.SerializeObject(DbHelperSQL.Query(strSql.ToString(), null).Tables[0]));
			for (int i = 0; i < modelList.Count; i++)
			{
				auth_module_tree model = modelList[i];
				model.children = this.GetAuthTree(model.id, UserAuthStr);
				if (i == 0)
				{
					model.spread = true;
				}
			}
			return modelList;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003F1C File Offset: 0x0000211C
		public List<auth_module_tree> GetAuthTreeM(string ParentModuleId, string UserAuthMStr)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select zd_code as id,parent_code as parentId,zd_name as title,'T'+zd_name as field, 0 as depth,[description] as href");
			strSql.Append(" from xy_zd_value a inner join xy_zd_type b on a.[type_id]=b.id where b.call_index='AuthorityM' and parent_code='" + ParentModuleId + "' ");
			if (UserAuthMStr != null)
			{
				strSql.Append(" and charindex(convert(varchar(50),'|'+zd_code +'|'),'" + UserAuthMStr + "')>0 ");
			}
			strSql.Append(" order by  a.sort_id ");
			List<auth_module_tree> modelList = JsonHelper.DeserializeObject<List<auth_module_tree>>(JsonHelper.SerializeObject(DbHelperSQL.Query(strSql.ToString(), null).Tables[0]));
			for (int i = 0; i < modelList.Count; i++)
			{
				auth_module_tree model = modelList[i];
				model.children = this.GetAuthTreeM(model.id, UserAuthMStr);
				if (i == 0)
				{
					model.spread = true;
				}
			}
			return modelList;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003FD4 File Offset: 0x000021D4
		public List<auth_module_menu> GetMenuTree(string ParentModuleId, string UserAuthStr)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ModuleId as id,ParentModuleId as parentId,ModuleName as title, ModuleDepth as depth,'layui-icon '+ModuleIcon as icon,ModuleType-1 as type,ModuleUrl as href");
			strSql.Append(" from auth_module where IsShow=1 and ParentModuleId='" + ParentModuleId + "' ");
			if (UserAuthStr != null)
			{
				strSql.Append("  and charindex(convert(varchar(50),'|'+ModuleId +'|'),'" + UserAuthStr + "')>0 ");
			}
			strSql.Append(" order by  OrderId ");
			List<auth_module_menu> modelList = JsonHelper.DeserializeObject<List<auth_module_menu>>(JsonHelper.SerializeObject(DbHelperSQL.Query(strSql.ToString(), null).Tables[0]));
			for (int i = 0; i < modelList.Count; i++)
			{
				auth_module_menu model = modelList[i];
				model.children = this.GetMenuTree(model.id, UserAuthStr);
			}
			return modelList;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004080 File Offset: 0x00002280
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from auth_module T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004130 File Offset: 0x00002330
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "auth_module")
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

		// Token: 0x06000030 RID: 48 RVA: 0x000041D4 File Offset: 0x000023D4
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "auth_module")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "auth_module", 360, null);
		}
	}
}
