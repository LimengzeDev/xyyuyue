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
	// Token: 0x02000012 RID: 18
	public class xy_msg
	{
		// Token: 0x0600011D RID: 285 RVA: 0x00012110 File Offset: 0x00010310
		public bool Exists(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_msg");
			strSql.Append(" where ");
			strSql.Append(" id = @id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0001217C File Offset: 0x0001037C
		public bool Add(xy_msg model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_msg(");
			strSql.Append("id,cateId,catePath,businessId,send_time,send_userId,msg_type,receive_type,receive_num,msg_title,msg_content,gt_result,gt_taskId,gt_status");
			strSql.Append(") values (");
			strSql.Append("@id,@cateId,@catePath,@businessId,@send_time,@send_userId,@msg_type,@receive_type,@receive_num,@msg_title,@msg_content,@gt_result,@gt_taskId,@gt_status");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@send_userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msg_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_num", SqlDbType.Int, 4),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.cateId;
			parameters[2].Value = model.catePath;
			parameters[3].Value = model.businessId;
			parameters[4].Value = model.send_time;
			parameters[5].Value = model.send_userId;
			parameters[6].Value = model.msg_type;
			parameters[7].Value = model.receive_type;
			parameters[8].Value = model.receive_num;
			parameters[9].Value = model.msg_title;
			parameters[10].Value = model.msg_content;
			parameters[11].Value = model.gt_result;
			parameters[12].Value = model.gt_taskId;
			parameters[13].Value = model.gt_status;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000123B8 File Offset: 0x000105B8
		public bool Update(xy_msg model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_msg set ");
			strSql.Append(" id = @id , ");
			strSql.Append(" cateId = @cateId , ");
			strSql.Append(" catePath = @catePath , ");
			strSql.Append(" businessId = @businessId , ");
			strSql.Append(" send_time = @send_time , ");
			strSql.Append(" send_userId = @send_userId , ");
			strSql.Append(" msg_type = @msg_type , ");
			strSql.Append(" receive_type = @receive_type , ");
			strSql.Append(" receive_num = @receive_num , ");
			strSql.Append(" msg_title = @msg_title , ");
			strSql.Append(" msg_content = @msg_content , ");
			strSql.Append(" gt_result = @gt_result , ");
			strSql.Append(" gt_taskId = @gt_taskId , ");
			strSql.Append(" gt_status = @gt_status  ");
			strSql.Append(" where id=@id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@businessId", SqlDbType.NVarChar, 50),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@send_userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msg_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_type", SqlDbType.Int, 4),
				new SqlParameter("@receive_num", SqlDbType.Int, 4),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.cateId;
			parameters[2].Value = model.catePath;
			parameters[3].Value = model.businessId;
			parameters[4].Value = model.send_time;
			parameters[5].Value = model.send_userId;
			parameters[6].Value = model.msg_type;
			parameters[7].Value = model.receive_type;
			parameters[8].Value = model.receive_num;
			parameters[9].Value = model.msg_title;
			parameters[10].Value = model.msg_content;
			parameters[11].Value = model.gt_result;
			parameters[12].Value = model.gt_taskId;
			parameters[13].Value = model.gt_status;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00012678 File Offset: 0x00010878
		public bool Delete(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_msg ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000126DC File Offset: 0x000108DC
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_msg ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00012718 File Offset: 0x00010918
		public xy_msg GetModel(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id, cateId, catePath, businessId, send_time, send_userId, msg_type, receive_type, receive_num, msg_title, msg_content, gt_result, gt_taskId, gt_status  ");
			strSql.Append("  from xy_msg ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			xy_msg model = new xy_msg();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["id"].ToString() != "")
				{
					model.id = new Guid(ds.Tables[0].Rows[0]["id"].ToString());
				}
				model.cateId = ds.Tables[0].Rows[0]["cateId"].ToString();
				model.catePath = ds.Tables[0].Rows[0]["catePath"].ToString();
				model.businessId = ds.Tables[0].Rows[0]["businessId"].ToString();
				if (ds.Tables[0].Rows[0]["send_time"].ToString() != "")
				{
					model.send_time = DateTime.Parse(ds.Tables[0].Rows[0]["send_time"].ToString());
				}
				if (ds.Tables[0].Rows[0]["send_userId"].ToString() != "")
				{
					model.send_userId = new Guid(ds.Tables[0].Rows[0]["send_userId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["msg_type"].ToString() != "")
				{
					model.msg_type = int.Parse(ds.Tables[0].Rows[0]["msg_type"].ToString());
				}
				if (ds.Tables[0].Rows[0]["receive_type"].ToString() != "")
				{
					model.receive_type = int.Parse(ds.Tables[0].Rows[0]["receive_type"].ToString());
				}
				if (ds.Tables[0].Rows[0]["receive_num"].ToString() != "")
				{
					model.receive_num = int.Parse(ds.Tables[0].Rows[0]["receive_num"].ToString());
				}
				model.msg_title = ds.Tables[0].Rows[0]["msg_title"].ToString();
				model.msg_content = ds.Tables[0].Rows[0]["msg_content"].ToString();
				model.gt_result = ds.Tables[0].Rows[0]["gt_result"].ToString();
				model.gt_taskId = ds.Tables[0].Rows[0]["gt_taskId"].ToString();
				model.gt_status = ds.Tables[0].Rows[0]["gt_status"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00012B5C File Offset: 0x00010D5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from xy_msg ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00012BBC File Offset: 0x00010DBC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from xy_msg ");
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

		// Token: 0x06000125 RID: 293 RVA: 0x00012C68 File Offset: 0x00010E68
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00012C78 File Offset: 0x00010E78
		public xy_msg GetModelByCache(Guid id)
		{
			string str = "xy_msg-Model-";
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
			return (xy_msg)objModel;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00012CF8 File Offset: 0x00010EF8
		public List<xy_msg> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00012D20 File Offset: 0x00010F20
		public List<xy_msg> DataTableToList(DataTable dt)
		{
			List<xy_msg> modelList = new List<xy_msg>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					xy_msg model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00012D6C File Offset: 0x00010F6C
		public xy_msg DataRowToModel(DataRow row)
		{
			xy_msg model = new xy_msg();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = new Guid(row["id"].ToString());
				}
				model.cateId = row["cateId"].ToString();
				model.catePath = row["catePath"].ToString();
				model.businessId = row["businessId"].ToString();
				if (row["send_time"] != null && row["send_time"].ToString() != "")
				{
					model.send_time = DateTime.Parse(row["send_time"].ToString());
				}
				if (row["send_userId"] != null && row["send_userId"].ToString() != "")
				{
					model.send_userId = new Guid(row["send_userId"].ToString());
				}
				if (row["msg_type"] != null && row["msg_type"].ToString() != "")
				{
					model.msg_type = int.Parse(row["msg_type"].ToString());
				}
				if (row["receive_type"] != null && row["receive_type"].ToString() != "")
				{
					model.receive_type = int.Parse(row["receive_type"].ToString());
				}
				if (row["receive_num"] != null && row["receive_num"].ToString() != "")
				{
					model.receive_num = int.Parse(row["receive_num"].ToString());
				}
				model.msg_title = row["msg_title"].ToString();
				model.msg_content = row["msg_content"].ToString();
				model.gt_result = row["gt_result"].ToString();
				model.gt_taskId = row["gt_taskId"].ToString();
				model.gt_status = row["gt_status"].ToString();
			}
			return model;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00012FD0 File Offset: 0x000111D0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_msg ");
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

		// Token: 0x0600012B RID: 299 RVA: 0x00013030 File Offset: 0x00011230
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from xy_msg T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000130E0 File Offset: 0x000112E0
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "xy_msg")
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

		// Token: 0x0600012D RID: 301 RVA: 0x00013184 File Offset: 0x00011384
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "xy_msg")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "xy_msg", 360, null);
		}
	}
}
