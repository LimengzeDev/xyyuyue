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
	// Token: 0x02000013 RID: 19
	public class xy_msg_cate
	{
		// Token: 0x0600012F RID: 303 RVA: 0x00013260 File Offset: 0x00011460
		public bool Exists(string id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_msg_cate");
			strSql.Append(" where ");
			strSql.Append(" id = @id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000132C8 File Offset: 0x000114C8
		public bool Add(xy_msg_cate model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_msg_cate(");
			strSql.Append("id,name,template,pId,path,depth,orderId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl");
			strSql.Append(") values (");
			strSql.Append("@id,@name,@template,@pId,@path,@depth,@orderId,@icon,@color,@isShow,@setting,@pageUrl,@msgPcUrl,@msgAppUrl");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50),
				new SqlParameter("@name", SqlDbType.NVarChar, 50),
				new SqlParameter("@template", SqlDbType.NVarChar, -1),
				new SqlParameter("@pId", SqlDbType.NVarChar, 50),
				new SqlParameter("@path", SqlDbType.NVarChar, 50),
				new SqlParameter("@depth", SqlDbType.Int, 4),
				new SqlParameter("@orderId", SqlDbType.Int, 4),
				new SqlParameter("@icon", SqlDbType.NVarChar, 50),
				new SqlParameter("@color", SqlDbType.NVarChar, 50),
				new SqlParameter("@isShow", SqlDbType.Int, 4),
				new SqlParameter("@setting", SqlDbType.NVarChar, -1),
				new SqlParameter("@pageUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgPcUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgAppUrl", SqlDbType.NVarChar, 255)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.name;
			parameters[2].Value = model.template;
			parameters[3].Value = model.pId;
			parameters[4].Value = model.path;
			parameters[5].Value = model.depth;
			parameters[6].Value = model.orderId;
			parameters[7].Value = model.icon;
			parameters[8].Value = model.color;
			parameters[9].Value = model.isShow;
			parameters[10].Value = model.setting;
			parameters[11].Value = model.pageUrl;
			parameters[12].Value = model.msgPcUrl;
			parameters[13].Value = model.msgAppUrl;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00013500 File Offset: 0x00011700
		public bool Update(xy_msg_cate model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_msg_cate set ");
			strSql.Append(" id = @id , ");
			strSql.Append(" name = @name , ");
			strSql.Append(" template = @template , ");
			strSql.Append(" pId = @pId , ");
			strSql.Append(" path = @path , ");
			strSql.Append(" depth = @depth , ");
			strSql.Append(" orderId = @orderId , ");
			strSql.Append(" icon = @icon , ");
			strSql.Append(" color = @color , ");
			strSql.Append(" isShow = @isShow , ");
			strSql.Append(" setting = @setting , ");
			strSql.Append(" pageUrl = @pageUrl , ");
			strSql.Append(" msgPcUrl = @msgPcUrl , ");
			strSql.Append(" msgAppUrl = @msgAppUrl  ");
			strSql.Append(" where id=@id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50),
				new SqlParameter("@name", SqlDbType.NVarChar, 50),
				new SqlParameter("@template", SqlDbType.NVarChar, -1),
				new SqlParameter("@pId", SqlDbType.NVarChar, 50),
				new SqlParameter("@path", SqlDbType.NVarChar, 50),
				new SqlParameter("@depth", SqlDbType.Int, 4),
				new SqlParameter("@orderId", SqlDbType.Int, 4),
				new SqlParameter("@icon", SqlDbType.NVarChar, 50),
				new SqlParameter("@color", SqlDbType.NVarChar, 50),
				new SqlParameter("@isShow", SqlDbType.Int, 4),
				new SqlParameter("@setting", SqlDbType.NVarChar, -1),
				new SqlParameter("@pageUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgPcUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgAppUrl", SqlDbType.NVarChar, 255)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.name;
			parameters[2].Value = model.template;
			parameters[3].Value = model.pId;
			parameters[4].Value = model.path;
			parameters[5].Value = model.depth;
			parameters[6].Value = model.orderId;
			parameters[7].Value = model.icon;
			parameters[8].Value = model.color;
			parameters[9].Value = model.isShow;
			parameters[10].Value = model.setting;
			parameters[11].Value = model.pageUrl;
			parameters[12].Value = model.msgPcUrl;
			parameters[13].Value = model.msgAppUrl;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000137BC File Offset: 0x000119BC
		public bool Delete(string id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_msg_cate ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001381B File Offset: 0x00011A1B
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_msg_cate ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00013858 File Offset: 0x00011A58
		public xy_msg_cate GetModel(string id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id, name, template, pId, path, depth, orderId, icon, color, isShow, setting, pageUrl, msgPcUrl, msgAppUrl  ");
			strSql.Append("  from xy_msg_cate ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = id;
			xy_msg_cate model = new xy_msg_cate();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				model.id = ds.Tables[0].Rows[0]["id"].ToString();
				model.name = ds.Tables[0].Rows[0]["name"].ToString();
				model.template = ds.Tables[0].Rows[0]["template"].ToString();
				model.pId = ds.Tables[0].Rows[0]["pId"].ToString();
				model.path = ds.Tables[0].Rows[0]["path"].ToString();
				if (ds.Tables[0].Rows[0]["depth"].ToString() != "")
				{
					model.depth = int.Parse(ds.Tables[0].Rows[0]["depth"].ToString());
				}
				if (ds.Tables[0].Rows[0]["orderId"].ToString() != "")
				{
					model.orderId = int.Parse(ds.Tables[0].Rows[0]["orderId"].ToString());
				}
				model.icon = ds.Tables[0].Rows[0]["icon"].ToString();
				model.color = ds.Tables[0].Rows[0]["color"].ToString();
				if (ds.Tables[0].Rows[0]["isShow"].ToString() != "")
				{
					model.isShow = int.Parse(ds.Tables[0].Rows[0]["isShow"].ToString());
				}
				model.setting = ds.Tables[0].Rows[0]["setting"].ToString();
				model.pageUrl = ds.Tables[0].Rows[0]["pageUrl"].ToString();
				model.msgPcUrl = ds.Tables[0].Rows[0]["msgPcUrl"].ToString();
				model.msgAppUrl = ds.Tables[0].Rows[0]["msgAppUrl"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00013BF0 File Offset: 0x00011DF0
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from xy_msg_cate ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00013C50 File Offset: 0x00011E50
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from xy_msg_cate ");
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

		// Token: 0x06000137 RID: 311 RVA: 0x00013CFC File Offset: 0x00011EFC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00013D0C File Offset: 0x00011F0C
		public xy_msg_cate GetModelByCache(string id)
		{
			string CacheKey = "xy_msg_cate-Model-" + id;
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
			return (xy_msg_cate)objModel;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00013D7C File Offset: 0x00011F7C
		public List<xy_msg_cate> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00013DA4 File Offset: 0x00011FA4
		public List<xy_msg_cate> DataTableToList(DataTable dt)
		{
			List<xy_msg_cate> modelList = new List<xy_msg_cate>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					xy_msg_cate model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00013DF0 File Offset: 0x00011FF0
		public xy_msg_cate DataRowToModel(DataRow row)
		{
			xy_msg_cate model = new xy_msg_cate();
			if (row != null)
			{
				model.id = row["id"].ToString();
				model.name = row["name"].ToString();
				model.template = row["template"].ToString();
				model.pId = row["pId"].ToString();
				model.path = row["path"].ToString();
				if (row["depth"] != null && row["depth"].ToString() != "")
				{
					model.depth = int.Parse(row["depth"].ToString());
				}
				if (row["orderId"] != null && row["orderId"].ToString() != "")
				{
					model.orderId = int.Parse(row["orderId"].ToString());
				}
				model.icon = row["icon"].ToString();
				model.color = row["color"].ToString();
				if (row["isShow"] != null && row["isShow"].ToString() != "")
				{
					model.isShow = int.Parse(row["isShow"].ToString());
				}
				model.setting = row["setting"].ToString();
				model.pageUrl = row["pageUrl"].ToString();
				model.msgPcUrl = row["msgPcUrl"].ToString();
				model.msgAppUrl = row["msgAppUrl"].ToString();
			}
			return model;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00013FC8 File Offset: 0x000121C8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_msg_cate ");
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

		// Token: 0x0600013D RID: 317 RVA: 0x00014028 File Offset: 0x00012228
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from xy_msg_cate T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000140D8 File Offset: 0x000122D8
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "xy_msg_cate")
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

		// Token: 0x0600013F RID: 319 RVA: 0x0001417C File Offset: 0x0001237C
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "xy_msg_cate")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "xy_msg_cate", 360, null);
		}
	}
}
