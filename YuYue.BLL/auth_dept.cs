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
	// Token: 0x02000002 RID: 2
	public class auth_dept
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_dept");
			strSql.Append(" where ");
			strSql.Append(" Id = @Id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(auth_dept model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into auth_dept(");
			strSql.Append("Id,DeptName,OrderId,ParentId,DeptPath,DeptDepth,ColumnId,ColumnPath,Authority,AuthorityM");
			strSql.Append(") values (");
			strSql.Append("@Id,@DeptName,@OrderId,@ParentId,@DeptPath,@DeptDepth,@ColumnId,@ColumnPath,@Authority,@AuthorityM");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@DeptDepth", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Authority", SqlDbType.NVarChar, -1),
				new SqlParameter("@AuthorityM", SqlDbType.NVarChar, -1)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.DeptName;
			parameters[2].Value = model.OrderId;
			parameters[3].Value = model.ParentId;
			parameters[4].Value = model.DeptPath;
			parameters[5].Value = model.DeptDepth;
			parameters[6].Value = model.ColumnId;
			parameters[7].Value = model.ColumnPath;
			parameters[8].Value = model.Authority;
			parameters[9].Value = model.AuthorityM;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002278 File Offset: 0x00000478
		public bool Update(auth_dept model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update auth_dept set ");
			strSql.Append(" Id = @Id , ");
			strSql.Append(" DeptName = @DeptName , ");
			strSql.Append(" OrderId = @OrderId , ");
			strSql.Append(" ParentId = @ParentId , ");
			strSql.Append(" DeptPath = @DeptPath , ");
			strSql.Append(" DeptDepth = @DeptDepth , ");
			strSql.Append(" ColumnId = @ColumnId , ");
			strSql.Append(" ColumnPath = @ColumnPath, ");
			strSql.Append(" Authority = @Authority,  ");
			strSql.Append(" AuthorityM = @AuthorityM  ");
			strSql.Append(" where Id=@Id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@DeptPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@DeptDepth", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Authority", SqlDbType.NVarChar, -1),
				new SqlParameter("@AuthorityM", SqlDbType.NVarChar, -1)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.DeptName;
			parameters[2].Value = model.OrderId;
			parameters[3].Value = model.ParentId;
			parameters[4].Value = model.DeptPath;
			parameters[5].Value = model.DeptDepth;
			parameters[6].Value = model.ColumnId;
			parameters[7].Value = model.ColumnPath;
			parameters[8].Value = model.Authority;
			parameters[9].Value = model.AuthorityM;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002480 File Offset: 0x00000680
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from auth_dept ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000024E4 File Offset: 0x000006E4
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from auth_dept ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002520 File Offset: 0x00000720
		public auth_dept GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id, DeptName, OrderId, ParentId, DeptPath, DeptDepth, ColumnId, ColumnPath,Authority,AuthorityM  ");
			strSql.Append("  from auth_dept ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			auth_dept model = new auth_dept();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["Id"].ToString() != "")
				{
					model.Id = new Guid(ds.Tables[0].Rows[0]["Id"].ToString());
				}
				model.DeptName = ds.Tables[0].Rows[0]["DeptName"].ToString();
				if (ds.Tables[0].Rows[0]["OrderId"].ToString() != "")
				{
					model.OrderId = int.Parse(ds.Tables[0].Rows[0]["OrderId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["ParentId"].ToString() != "")
				{
					model.ParentId = int.Parse(ds.Tables[0].Rows[0]["ParentId"].ToString());
				}
				model.DeptPath = ds.Tables[0].Rows[0]["DeptPath"].ToString();
				if (ds.Tables[0].Rows[0]["DeptDepth"].ToString() != "")
				{
					model.DeptDepth = int.Parse(ds.Tables[0].Rows[0]["DeptDepth"].ToString());
				}
				if (ds.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(ds.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				model.ColumnPath = ds.Tables[0].Rows[0]["ColumnPath"].ToString();
				model.Authority = ds.Tables[0].Rows[0]["Authority"].ToString();
				model.AuthorityM = ds.Tables[0].Rows[0]["AuthorityM"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000287C File Offset: 0x00000A7C
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from auth_dept ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000028DC File Offset: 0x00000ADC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from auth_dept ");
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002988 File Offset: 0x00000B88
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002998 File Offset: 0x00000B98
		public auth_dept GetModelByCache(Guid Id)
		{
			string str = "auth_dept-Model-";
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
			return (auth_dept)objModel;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002A18 File Offset: 0x00000C18
		public List<auth_dept> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002A40 File Offset: 0x00000C40
		public List<auth_dept> DataTableToList(DataTable dt)
		{
			List<auth_dept> modelList = new List<auth_dept>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					auth_dept model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002A8C File Offset: 0x00000C8C
		public auth_dept DataRowToModel(DataRow row)
		{
			auth_dept model = new auth_dept();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				model.DeptName = row["DeptName"].ToString();
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					model.OrderId = int.Parse(row["OrderId"].ToString());
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					model.ParentId = int.Parse(row["ParentId"].ToString());
				}
				model.DeptPath = row["DeptPath"].ToString();
				if (row["DeptDepth"] != null && row["DeptDepth"].ToString() != "")
				{
					model.DeptDepth = int.Parse(row["DeptDepth"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				model.ColumnPath = row["ColumnPath"].ToString();
				model.Authority = row["Authority"].ToString();
				model.AuthorityM = row["AuthorityM"].ToString();
			}
			return model;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002C68 File Offset: 0x00000E68
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_dept ");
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

		// Token: 0x06000010 RID: 16 RVA: 0x00002CC8 File Offset: 0x00000EC8
		public auth_dept GetModel(string DeptName)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select top 1 Id, DeptName, OrderId, ParentId, DeptPath, DeptDepth, ColumnId, ColumnPath,Authority,AuthorityM  ");
			strSql.Append("  from auth_dept ");
			strSql.Append(" where DeptName=@DeptName ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@DeptName", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = DeptName;
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002D68 File Offset: 0x00000F68
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from auth_dept T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002E18 File Offset: 0x00001018
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "auth_dept")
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

		// Token: 0x06000013 RID: 19 RVA: 0x00002EBC File Offset: 0x000010BC
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "auth_dept")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "auth_dept", 360, null);
		}
	}
}
