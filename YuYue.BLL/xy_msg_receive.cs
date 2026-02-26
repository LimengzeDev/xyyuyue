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
	// Token: 0x02000014 RID: 20
	public class xy_msg_receive
	{
		// Token: 0x06000141 RID: 321 RVA: 0x00014258 File Offset: 0x00012458
		public bool Exists(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_msg_receive");
			strSql.Append(" where ");
			strSql.Append(" id = @id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000142C4 File Offset: 0x000124C4
		public bool Add(xy_msg_receive model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_msg_receive(");
			strSql.Append("id,msgId,cateId,catePath,userId,isRead,read_time,msg_title,msg_content,send_time,push_time,gt_result,gt_taskId,gt_status");
			strSql.Append(") values (");
			strSql.Append("@id,@msgId,@cateId,@catePath,@userId,@isRead,@read_time,@msg_title,@msg_content,@send_time,@push_time,@gt_result,@gt_taskId,@gt_status");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isRead", SqlDbType.Int, 4),
				new SqlParameter("@read_time", SqlDbType.DateTime),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@push_time", SqlDbType.DateTime),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.msgId;
			parameters[2].Value = model.cateId;
			parameters[3].Value = model.catePath;
			parameters[4].Value = model.userId;
			parameters[5].Value = model.isRead;
			parameters[6].Value = model.read_time;
			parameters[7].Value = model.msg_title;
			parameters[8].Value = model.msg_content;
			parameters[9].Value = model.send_time;
			parameters[10].Value = model.push_time;
			parameters[11].Value = model.gt_result;
			parameters[12].Value = model.gt_taskId;
			parameters[13].Value = model.gt_status;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00014504 File Offset: 0x00012704
		public bool Update(xy_msg_receive model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_msg_receive set ");
			strSql.Append(" id = @id , ");
			strSql.Append(" msgId = @msgId , ");
			strSql.Append(" cateId = @cateId , ");
			strSql.Append(" catePath = @catePath , ");
			strSql.Append(" userId = @userId , ");
			strSql.Append(" isRead = @isRead , ");
			strSql.Append(" read_time = @read_time , ");
			strSql.Append(" msg_title = @msg_title , ");
			strSql.Append(" msg_content = @msg_content , ");
			strSql.Append(" send_time = @send_time , ");
			strSql.Append(" push_time = @push_time , ");
			strSql.Append(" gt_result = @gt_result , ");
			strSql.Append(" gt_taskId = @gt_taskId , ");
			strSql.Append(" gt_status = @gt_status  ");
			strSql.Append(" where id=@id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@msgId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@cateId", SqlDbType.NVarChar, 50),
				new SqlParameter("@catePath", SqlDbType.NVarChar, 50),
				new SqlParameter("@userId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@isRead", SqlDbType.Int, 4),
				new SqlParameter("@read_time", SqlDbType.DateTime),
				new SqlParameter("@msg_title", SqlDbType.NVarChar, 50),
				new SqlParameter("@msg_content", SqlDbType.NVarChar, -1),
				new SqlParameter("@send_time", SqlDbType.DateTime),
				new SqlParameter("@push_time", SqlDbType.DateTime),
				new SqlParameter("@gt_result", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_taskId", SqlDbType.NVarChar, 50),
				new SqlParameter("@gt_status", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = model.id;
			parameters[1].Value = model.msgId;
			parameters[2].Value = model.cateId;
			parameters[3].Value = model.catePath;
			parameters[4].Value = model.userId;
			parameters[5].Value = model.isRead;
			parameters[6].Value = model.read_time;
			parameters[7].Value = model.msg_title;
			parameters[8].Value = model.msg_content;
			parameters[9].Value = model.send_time;
			parameters[10].Value = model.push_time;
			parameters[11].Value = model.gt_result;
			parameters[12].Value = model.gt_taskId;
			parameters[13].Value = model.gt_status;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000147C8 File Offset: 0x000129C8
		public bool Delete(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_msg_receive ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0001482C File Offset: 0x00012A2C
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_msg_receive ");
			stringBuilder.Append(" where ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00014868 File Offset: 0x00012A68
		public xy_msg_receive GetModel(Guid id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select id, msgId, cateId, catePath, userId, isRead, read_time, msg_title, msg_content, send_time, push_time, gt_result, gt_taskId, gt_status  ");
			strSql.Append("  from xy_msg_receive ");
			strSql.Append(" where id=@id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = id;
			xy_msg_receive model = new xy_msg_receive();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["id"].ToString() != "")
				{
					model.id = new Guid(ds.Tables[0].Rows[0]["id"].ToString());
				}
				if (ds.Tables[0].Rows[0]["msgId"].ToString() != "")
				{
					model.msgId = new Guid(ds.Tables[0].Rows[0]["msgId"].ToString());
				}
				model.cateId = ds.Tables[0].Rows[0]["cateId"].ToString();
				model.catePath = ds.Tables[0].Rows[0]["catePath"].ToString();
				if (ds.Tables[0].Rows[0]["userId"].ToString() != "")
				{
					model.userId = new Guid(ds.Tables[0].Rows[0]["userId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["isRead"].ToString() != "")
				{
					model.isRead = int.Parse(ds.Tables[0].Rows[0]["isRead"].ToString());
				}
				if (ds.Tables[0].Rows[0]["read_time"].ToString() != "")
				{
					model.read_time = DateTime.Parse(ds.Tables[0].Rows[0]["read_time"].ToString());
				}
				model.msg_title = ds.Tables[0].Rows[0]["msg_title"].ToString();
				model.msg_content = ds.Tables[0].Rows[0]["msg_content"].ToString();
				if (ds.Tables[0].Rows[0]["send_time"].ToString() != "")
				{
					model.send_time = DateTime.Parse(ds.Tables[0].Rows[0]["send_time"].ToString());
				}
				if (ds.Tables[0].Rows[0]["push_time"].ToString() != "")
				{
					model.push_time = DateTime.Parse(ds.Tables[0].Rows[0]["push_time"].ToString());
				}
				model.gt_result = ds.Tables[0].Rows[0]["gt_result"].ToString();
				model.gt_taskId = ds.Tables[0].Rows[0]["gt_taskId"].ToString();
				model.gt_status = ds.Tables[0].Rows[0]["gt_status"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00014CE4 File Offset: 0x00012EE4
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from xy_msg_receive ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00014D44 File Offset: 0x00012F44
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from xy_msg_receive ");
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

		// Token: 0x06000149 RID: 329 RVA: 0x00014DF0 File Offset: 0x00012FF0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00014E00 File Offset: 0x00013000
		public xy_msg_receive GetModelByCache(Guid id)
		{
			string str = "xy_msg_receive-Model-";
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
			return (xy_msg_receive)objModel;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00014E80 File Offset: 0x00013080
		public List<xy_msg_receive> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00014EA8 File Offset: 0x000130A8
		public List<xy_msg_receive> DataTableToList(DataTable dt)
		{
			List<xy_msg_receive> modelList = new List<xy_msg_receive>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					xy_msg_receive model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00014EF4 File Offset: 0x000130F4
		public xy_msg_receive DataRowToModel(DataRow row)
		{
			xy_msg_receive model = new xy_msg_receive();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = new Guid(row["id"].ToString());
				}
				if (row["msgId"] != null && row["msgId"].ToString() != "")
				{
					model.msgId = new Guid(row["msgId"].ToString());
				}
				model.cateId = row["cateId"].ToString();
				model.catePath = row["catePath"].ToString();
				if (row["userId"] != null && row["userId"].ToString() != "")
				{
					model.userId = new Guid(row["userId"].ToString());
				}
				if (row["isRead"] != null && row["isRead"].ToString() != "")
				{
					model.isRead = int.Parse(row["isRead"].ToString());
				}
				if (row["read_time"] != null && row["read_time"].ToString() != "")
				{
					model.read_time = DateTime.Parse(row["read_time"].ToString());
				}
				model.msg_title = row["msg_title"].ToString();
				model.msg_content = row["msg_content"].ToString();
				if (row["send_time"] != null && row["send_time"].ToString() != "")
				{
					model.send_time = DateTime.Parse(row["send_time"].ToString());
				}
				if (row["push_time"] != null && row["push_time"].ToString() != "")
				{
					model.push_time = DateTime.Parse(row["push_time"].ToString());
				}
				model.gt_result = row["gt_result"].ToString();
				model.gt_taskId = row["gt_taskId"].ToString();
				model.gt_status = row["gt_status"].ToString();
			}
			return model;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00015184 File Offset: 0x00013384
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_msg_receive ");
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

		// Token: 0x0600014F RID: 335 RVA: 0x000151E4 File Offset: 0x000133E4
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from xy_msg_receive T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00015294 File Offset: 0x00013494
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "xy_msg_receive")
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

		// Token: 0x06000151 RID: 337 RVA: 0x00015338 File Offset: 0x00013538
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "xy_msg_receive")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "xy_msg_receive", 360, null);
		}
	}
}
