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
	// Token: 0x02000004 RID: 4
	public class auth_Role
	{
		// Token: 0x06000032 RID: 50 RVA: 0x000042B0 File Offset: 0x000024B0
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_Role");
			strSql.Append(" where ");
			strSql.Append(" Id = @Id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000431C File Offset: 0x0000251C
		public bool Add(auth_Role model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into auth_Role(");
			strSql.Append("Id,RoleKey,RoleName,RoleType,Authority,AuthorityM,CreateTime,OrderId");
			strSql.Append(") values (");
			strSql.Append("@Id,@RoleKey,@RoleName,@RoleType,@Authority,@AuthorityM,@CreateTime,@OrderId");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleKey", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleType", SqlDbType.Int, 4),
				new SqlParameter("@Authority", SqlDbType.NVarChar, -1),
				new SqlParameter("@AuthorityM", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.RoleKey;
			parameters[2].Value = model.RoleName;
			parameters[3].Value = model.RoleType;
			parameters[4].Value = model.Authority;
			parameters[5].Value = model.AuthorityM;
			parameters[6].Value = model.CreateTime;
			parameters[7].Value = model.OrderId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004488 File Offset: 0x00002688
		public bool Update(auth_Role model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update auth_Role set ");
			strSql.Append(" Id = @Id , ");
			strSql.Append(" RoleKey = @RoleKey , ");
			strSql.Append(" RoleName = @RoleName , ");
			strSql.Append(" RoleType = @RoleType , ");
			strSql.Append(" Authority = @Authority , ");
			strSql.Append(" AuthorityM = @AuthorityM , ");
			strSql.Append(" CreateTime = @CreateTime , ");
			strSql.Append(" OrderId = @OrderId  ");
			strSql.Append(" where Id=@Id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleKey", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleName", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleType", SqlDbType.Int, 4),
				new SqlParameter("@Authority", SqlDbType.NVarChar, -1),
				new SqlParameter("@AuthorityM", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.RoleKey;
			parameters[2].Value = model.RoleName;
			parameters[3].Value = model.RoleType;
			parameters[4].Value = model.Authority;
			parameters[5].Value = model.AuthorityM;
			parameters[6].Value = model.CreateTime;
			parameters[7].Value = model.OrderId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004630 File Offset: 0x00002830
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from auth_Role ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004694 File Offset: 0x00002894
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from auth_Role ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000046D0 File Offset: 0x000028D0
		public auth_Role GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id, RoleKey, RoleName, RoleType, Authority,AuthorityM, CreateTime, OrderId  ");
			strSql.Append("  from auth_Role ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			auth_Role model = new auth_Role();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["Id"].ToString() != "")
				{
					model.Id = new Guid(ds.Tables[0].Rows[0]["Id"].ToString());
				}
				model.RoleKey = ds.Tables[0].Rows[0]["RoleKey"].ToString();
				model.RoleName = ds.Tables[0].Rows[0]["RoleName"].ToString();
				if (ds.Tables[0].Rows[0]["RoleType"].ToString() != "")
				{
					model.RoleType = int.Parse(ds.Tables[0].Rows[0]["RoleType"].ToString());
				}
				model.Authority = ds.Tables[0].Rows[0]["Authority"].ToString();
				model.AuthorityM = ds.Tables[0].Rows[0]["AuthorityM"].ToString();
				if (ds.Tables[0].Rows[0]["CreateTime"].ToString() != "")
				{
					model.CreateTime = DateTime.Parse(ds.Tables[0].Rows[0]["CreateTime"].ToString());
				}
				if (ds.Tables[0].Rows[0]["OrderId"].ToString() != "")
				{
					model.OrderId = int.Parse(ds.Tables[0].Rows[0]["OrderId"].ToString());
				}
				return model;
			}
			return null;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000499C File Offset: 0x00002B9C
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from auth_Role ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000049FC File Offset: 0x00002BFC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from auth_Role ");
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

		// Token: 0x0600003A RID: 58 RVA: 0x00004AA8 File Offset: 0x00002CA8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004AB8 File Offset: 0x00002CB8
		public auth_Role GetModelByCache(Guid Id)
		{
			string str = "auth_Role-Model-";
			Guid guid = Id;
			string CacheKey = str + guid.ToString();
			object objModel = DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = this.GetModel(Id);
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
			return (auth_Role)objModel;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004B38 File Offset: 0x00002D38
		public List<auth_Role> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004B60 File Offset: 0x00002D60
		public List<auth_Role> DataTableToList(DataTable dt)
		{
			List<auth_Role> modelList = new List<auth_Role>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					auth_Role model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004BAC File Offset: 0x00002DAC
		public auth_Role DataRowToModel(DataRow row)
		{
			auth_Role model = new auth_Role();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				model.RoleKey = row["RoleKey"].ToString();
				model.RoleName = row["RoleName"].ToString();
				if (row["RoleType"] != null && row["RoleType"].ToString() != "")
				{
					model.RoleType = int.Parse(row["RoleType"].ToString());
				}
				model.Authority = row["Authority"].ToString();
				model.AuthorityM = row["AuthorityM"].ToString();
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					model.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					model.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return model;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004D30 File Offset: 0x00002F30
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_Role ");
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

		// Token: 0x06000040 RID: 64 RVA: 0x00004D90 File Offset: 0x00002F90
		public int GetMinRoleType(string RoleIds)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  isnull(min(RoleType),99) from auth_Role ");
			strSql.Append(" where charindex(convert(nvarchar(50), Id), @RoleIds) > 0");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@RoleIds", SqlDbType.NVarChar, -1)
			};
			parameters[0].Value = RoleIds;
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters, null);
			if (obj == null)
			{
				return 99;
			}
			return Convert.ToInt32(obj);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from auth_Role T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004EA8 File Offset: 0x000030A8
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "auth_Role")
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

		// Token: 0x06000043 RID: 67 RVA: 0x00004F4C File Offset: 0x0000314C
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "auth_Role")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "auth_Role", 360, null);
		}
	}
}
