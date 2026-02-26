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
	// Token: 0x02000009 RID: 9
	public class sys_area
	{
		// Token: 0x06000088 RID: 136 RVA: 0x0000942C File Offset: 0x0000762C
		public bool Exists(int AreaId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from sys_area");
			strSql.Append(" where ");
			strSql.Append(" AreaId = @AreaId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4)
			};
			parameters[0].Value = AreaId;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00009494 File Offset: 0x00007694
		public bool Add(sys_area model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into sys_area(");
			strSql.Append("AreaId,ParentId,AreaPath,AreaDepth,Code,ParentCode,Name,MergerName,ShortName,MergerShortName,LevelType,CityCode,ZipCode,Pinyin,Jianpin,FirstChar,Lng,Lat,Remarks,SortId");
			strSql.Append(") values (");
			strSql.Append("@AreaId,@ParentId,@AreaPath,@AreaDepth,@Code,@ParentCode,@Name,@MergerName,@ShortName,@MergerShortName,@LevelType,@CityCode,@ZipCode,@Pinyin,@Jianpin,@FirstChar,@Lng,@Lat,@Remarks,@SortId");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AreaDepth", SqlDbType.Int, 4),
				new SqlParameter("@Code", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@MergerName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MergerShortName", SqlDbType.NVarChar, 100),
				new SqlParameter("@LevelType", SqlDbType.Int, 4),
				new SqlParameter("@CityCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ZipCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@Pinyin", SqlDbType.NVarChar, 255),
				new SqlParameter("@Jianpin", SqlDbType.NVarChar, 100),
				new SqlParameter("@FirstChar", SqlDbType.NVarChar, 50),
				new SqlParameter("@Lng", SqlDbType.NVarChar, 50),
				new SqlParameter("@Lat", SqlDbType.NVarChar, 50),
				new SqlParameter("@Remarks", SqlDbType.NVarChar, -1),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.AreaId;
			parameters[1].Value = model.ParentId;
			parameters[2].Value = model.AreaPath;
			parameters[3].Value = model.AreaDepth;
			parameters[4].Value = model.Code;
			parameters[5].Value = model.ParentCode;
			parameters[6].Value = model.Name;
			parameters[7].Value = model.MergerName;
			parameters[8].Value = model.ShortName;
			parameters[9].Value = model.MergerShortName;
			parameters[10].Value = model.LevelType;
			parameters[11].Value = model.CityCode;
			parameters[12].Value = model.ZipCode;
			parameters[13].Value = model.Pinyin;
			parameters[14].Value = model.Jianpin;
			parameters[15].Value = model.FirstChar;
			parameters[16].Value = model.Lng;
			parameters[17].Value = model.Lat;
			parameters[18].Value = model.Remarks;
			parameters[19].Value = model.SortId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00009794 File Offset: 0x00007994
		public bool Update(sys_area model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update sys_area set ");
			strSql.Append(" AreaId = @AreaId , ");
			strSql.Append(" ParentId = @ParentId , ");
			strSql.Append(" AreaPath = @AreaPath , ");
			strSql.Append(" AreaDepth = @AreaDepth , ");
			strSql.Append(" Code = @Code , ");
			strSql.Append(" ParentCode = @ParentCode , ");
			strSql.Append(" Name = @Name , ");
			strSql.Append(" MergerName = @MergerName , ");
			strSql.Append(" ShortName = @ShortName , ");
			strSql.Append(" MergerShortName = @MergerShortName , ");
			strSql.Append(" LevelType = @LevelType , ");
			strSql.Append(" CityCode = @CityCode , ");
			strSql.Append(" ZipCode = @ZipCode , ");
			strSql.Append(" Pinyin = @Pinyin , ");
			strSql.Append(" Jianpin = @Jianpin , ");
			strSql.Append(" FirstChar = @FirstChar , ");
			strSql.Append(" Lng = @Lng , ");
			strSql.Append(" Lat = @Lat , ");
			strSql.Append(" Remarks = @Remarks , ");
			strSql.Append(" SortId = @SortId  ");
			strSql.Append(" where AreaId=@AreaId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@ParentId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@AreaDepth", SqlDbType.Int, 4),
				new SqlParameter("@Code", SqlDbType.NVarChar, 50),
				new SqlParameter("@ParentCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@MergerName", SqlDbType.NVarChar, 100),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MergerShortName", SqlDbType.NVarChar, 100),
				new SqlParameter("@LevelType", SqlDbType.Int, 4),
				new SqlParameter("@CityCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@ZipCode", SqlDbType.NVarChar, 50),
				new SqlParameter("@Pinyin", SqlDbType.NVarChar, 255),
				new SqlParameter("@Jianpin", SqlDbType.NVarChar, 100),
				new SqlParameter("@FirstChar", SqlDbType.NVarChar, 50),
				new SqlParameter("@Lng", SqlDbType.NVarChar, 50),
				new SqlParameter("@Lat", SqlDbType.NVarChar, 50),
				new SqlParameter("@Remarks", SqlDbType.NVarChar, -1),
				new SqlParameter("@SortId", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.AreaId;
			parameters[1].Value = model.ParentId;
			parameters[2].Value = model.AreaPath;
			parameters[3].Value = model.AreaDepth;
			parameters[4].Value = model.Code;
			parameters[5].Value = model.ParentCode;
			parameters[6].Value = model.Name;
			parameters[7].Value = model.MergerName;
			parameters[8].Value = model.ShortName;
			parameters[9].Value = model.MergerShortName;
			parameters[10].Value = model.LevelType;
			parameters[11].Value = model.CityCode;
			parameters[12].Value = model.ZipCode;
			parameters[13].Value = model.Pinyin;
			parameters[14].Value = model.Jianpin;
			parameters[15].Value = model.FirstChar;
			parameters[16].Value = model.Lng;
			parameters[17].Value = model.Lat;
			parameters[18].Value = model.Remarks;
			parameters[19].Value = model.SortId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00009B60 File Offset: 0x00007D60
		public bool Delete(int AreaId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from sys_area ");
			strSql.Append(" where AreaId=@AreaId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4)
			};
			parameters[0].Value = AreaId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00009BC2 File Offset: 0x00007DC2
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sys_area ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00009C00 File Offset: 0x00007E00
		public sys_area GetModel(int AreaId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select AreaId, ParentId, AreaPath, AreaDepth, Code, ParentCode, Name, MergerName, ShortName, MergerShortName, LevelType, CityCode, ZipCode, Pinyin, Jianpin, FirstChar, Lng, Lat, Remarks, SortId  ");
			strSql.Append("  from sys_area ");
			strSql.Append(" where AreaId=@AreaId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4)
			};
			parameters[0].Value = AreaId;
			sys_area model = new sys_area();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["AreaId"].ToString() != "")
				{
					model.AreaId = int.Parse(ds.Tables[0].Rows[0]["AreaId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["ParentId"].ToString() != "")
				{
					model.ParentId = int.Parse(ds.Tables[0].Rows[0]["ParentId"].ToString());
				}
				model.AreaPath = ds.Tables[0].Rows[0]["AreaPath"].ToString();
				if (ds.Tables[0].Rows[0]["AreaDepth"].ToString() != "")
				{
					model.AreaDepth = int.Parse(ds.Tables[0].Rows[0]["AreaDepth"].ToString());
				}
				model.Code = ds.Tables[0].Rows[0]["Code"].ToString();
				model.ParentCode = ds.Tables[0].Rows[0]["ParentCode"].ToString();
				model.Name = ds.Tables[0].Rows[0]["Name"].ToString();
				model.MergerName = ds.Tables[0].Rows[0]["MergerName"].ToString();
				model.ShortName = ds.Tables[0].Rows[0]["ShortName"].ToString();
				model.MergerShortName = ds.Tables[0].Rows[0]["MergerShortName"].ToString();
				if (ds.Tables[0].Rows[0]["LevelType"].ToString() != "")
				{
					model.LevelType = int.Parse(ds.Tables[0].Rows[0]["LevelType"].ToString());
				}
				model.CityCode = ds.Tables[0].Rows[0]["CityCode"].ToString();
				model.ZipCode = ds.Tables[0].Rows[0]["ZipCode"].ToString();
				model.Pinyin = ds.Tables[0].Rows[0]["Pinyin"].ToString();
				model.Jianpin = ds.Tables[0].Rows[0]["Jianpin"].ToString();
				model.FirstChar = ds.Tables[0].Rows[0]["FirstChar"].ToString();
				model.Lng = ds.Tables[0].Rows[0]["Lng"].ToString();
				model.Lat = ds.Tables[0].Rows[0]["Lat"].ToString();
				model.Remarks = ds.Tables[0].Rows[0]["Remarks"].ToString();
				if (ds.Tables[0].Rows[0]["SortId"].ToString() != "")
				{
					model.SortId = int.Parse(ds.Tables[0].Rows[0]["SortId"].ToString());
				}
				return model;
			}
			return null;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000A114 File Offset: 0x00008314
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from sys_area ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000A174 File Offset: 0x00008374
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from sys_area ");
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

		// Token: 0x06000090 RID: 144 RVA: 0x0000A220 File Offset: 0x00008420
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000A230 File Offset: 0x00008430
		public sys_area GetModelByCache(int AreaId)
		{
			string CacheKey = "sys_area-Model-" + AreaId.ToString();
			object objModel = DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = this.GetModel(AreaId);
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
			return (sys_area)objModel;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000A2A8 File Offset: 0x000084A8
		public List<sys_area> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000A2D0 File Offset: 0x000084D0
		public List<sys_area> DataTableToList(DataTable dt)
		{
			List<sys_area> modelList = new List<sys_area>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					sys_area model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000A31C File Offset: 0x0000851C
		public sys_area DataRowToModel(DataRow row)
		{
			sys_area model = new sys_area();
			if (row != null)
			{
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					model.AreaId = int.Parse(row["AreaId"].ToString());
				}
				if (row["ParentId"] != null && row["ParentId"].ToString() != "")
				{
					model.ParentId = int.Parse(row["ParentId"].ToString());
				}
				model.AreaPath = row["AreaPath"].ToString();
				if (row["AreaDepth"] != null && row["AreaDepth"].ToString() != "")
				{
					model.AreaDepth = int.Parse(row["AreaDepth"].ToString());
				}
				model.Code = row["Code"].ToString();
				model.ParentCode = row["ParentCode"].ToString();
				model.Name = row["Name"].ToString();
				model.MergerName = row["MergerName"].ToString();
				model.ShortName = row["ShortName"].ToString();
				model.MergerShortName = row["MergerShortName"].ToString();
				if (row["LevelType"] != null && row["LevelType"].ToString() != "")
				{
					model.LevelType = int.Parse(row["LevelType"].ToString());
				}
				model.CityCode = row["CityCode"].ToString();
				model.ZipCode = row["ZipCode"].ToString();
				model.Pinyin = row["Pinyin"].ToString();
				model.Jianpin = row["Jianpin"].ToString();
				model.FirstChar = row["FirstChar"].ToString();
				model.Lng = row["Lng"].ToString();
				model.Lat = row["Lat"].ToString();
				model.Remarks = row["Remarks"].ToString();
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					model.SortId = int.Parse(row["SortId"].ToString());
				}
			}
			return model;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000A5D4 File Offset: 0x000087D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from sys_area ");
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

		// Token: 0x06000096 RID: 150 RVA: 0x0000A634 File Offset: 0x00008834
		public sys_area GetModelByCode(string Code)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select AreaId, ParentId, AreaPath, AreaDepth, Code, ParentCode, Name, MergerName, ShortName, MergerShortName, LevelType, CityCode, ZipCode, Pinyin, Jianpin, FirstChar, Lng, Lat, Remarks, SortId  from sys_area ");
			strSql.Append(" where Code=@Code ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Code", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = Code;
			new sys_area();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000A6CC File Offset: 0x000088CC
		public bool DeleteProcedure(int Id)
		{
			int rowsAffected = 0;
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@AreaId", SqlDbType.Int, 4)
			};
			parameters[0].Value = Id;
			string storedProcName = "UP_sys_area_delete";
			IDataParameter[] parameters2 = parameters;
			DbHelperSQL.RunProcedure(storedProcName, parameters2, out rowsAffected, null);
			return rowsAffected > 0;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000A718 File Offset: 0x00008918
		public int GetMaxAreaId()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select isnull(max(AreaId),0) from sys_area ");
			object obj = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj.ToString());
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000A754 File Offset: 0x00008954
		public int GetMaxSortId()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select isnull(max(SortId),0) from sys_area ");
			object obj = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj.ToString());
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000A790 File Offset: 0x00008990
		public DataSet GetListChild(int ParentId, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  AreaId as id, parentId, name,MergerName,AreaPath,AreaDepth,SortId,case when AreaDepth=3 then 0 else 1 end as isParent  from sys_area ");
			strSql.Append(" where ParentId=@ParentId ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" and " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" order by SortId,AreaId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ParentId", SqlDbType.Int, 4)
			};
			parameters[0].Value = ParentId;
			return DbHelperSQL.Query(strSql.ToString(), parameters, null);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000A824 File Offset: 0x00008A24
		public List<sys_area_tree> GetAreaTree(string ParentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  AreaId as id, parentId, name  from sys_area  ");
			stringBuilder.Append(" where  ParentId=" + ParentId + " ");
			stringBuilder.Append(" order by  SortId,AreaId  ");
			List<sys_area_tree> modelList = JsonHelper.DeserializeObject<List<sys_area_tree>>(JsonHelper.SerializeObject(DbHelperSQL.Query(stringBuilder.ToString(), null).Tables[0]));
			for (int i = 0; i < modelList.Count; i++)
			{
				sys_area_tree model = modelList[i];
				model.children = this.GetAreaTree(model.parentId);
			}
			return modelList;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000A8B4 File Offset: 0x00008AB4
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from sys_area T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000A964 File Offset: 0x00008B64
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "sys_area")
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

		// Token: 0x0600009E RID: 158 RVA: 0x0000AA08 File Offset: 0x00008C08
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "sys_area")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "sys_area", 360, null);
		}
	}
}
