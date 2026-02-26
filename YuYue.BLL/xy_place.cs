using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x02000016 RID: 22
	public class xy_place
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00015F68 File Offset: 0x00014168
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_place");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00015FC8 File Offset: 0x000141C8
		public int Add(xy_place model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_place(");
			strSql.Append("Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,ManageUserId,PlaceDesc,ImgUrls)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@Code,@Name,@ShortName,@Location,@CategoryCode,@MaxNum,@ManageUserId,@PlaceDesc,@ImgUrls)");
			strSql.Append(";select @@IDENTITY");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@ManageUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgUrls", SqlDbType.NVarChar, -1)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.Code;
			parameters[4].Value = model.Name;
			parameters[5].Value = model.ShortName;
			parameters[6].Value = model.Location;
			parameters[7].Value = model.CategoryCode;
			parameters[8].Value = model.MaxNum;
			parameters[9].Value = model.ManageUserId;
			parameters[10].Value = model.PlaceDesc;
			parameters[11].Value = model.ImgUrls;
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters, null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000161C4 File Offset: 0x000143C4
		public bool Update(xy_place model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_place set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("Code=@Code,");
			strSql.Append("Name=@Name,");
			strSql.Append("ShortName=@ShortName,");
			strSql.Append("Location=@Location,");
			strSql.Append("CategoryCode=@CategoryCode,");
			strSql.Append("MaxNum=@MaxNum,");
			strSql.Append("ManageUserId=@ManageUserId,");
			strSql.Append("PlaceDesc=@PlaceDesc,");
			strSql.Append("ImgUrls=@ImgUrls");
			strSql.Append(" where Id=@Id");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 200),
				new SqlParameter("@Code", SqlDbType.NVarChar, 20),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@ShortName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Location", SqlDbType.NVarChar, 50),
				new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@MaxNum", SqlDbType.Int, 4),
				new SqlParameter("@ManageUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PlaceDesc", SqlDbType.NVarChar, -1),
				new SqlParameter("@ImgUrls", SqlDbType.NVarChar, -1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.Code;
			parameters[3].Value = model.Name;
			parameters[4].Value = model.ShortName;
			parameters[5].Value = model.Location;
			parameters[6].Value = model.CategoryCode;
			parameters[7].Value = model.MaxNum;
			parameters[8].Value = model.ManageUserId;
			parameters[9].Value = model.PlaceDesc;
			parameters[10].Value = model.ImgUrls;
			parameters[11].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00016418 File Offset: 0x00014618
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_place ");
			strSql.Append(" where Id=@Id");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001647C File Offset: 0x0001467C
		public bool DeleteList(string SortIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_place ");
			stringBuilder.Append(" where Id in (" + SortIDlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000164B8 File Offset: 0x000146B8
		public xy_place GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls from xy_place ");
			strSql.Append(" where Id=@Id");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_place();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00016558 File Offset: 0x00014758
		public xy_place DataRowToModel(DataRow row)
		{
			xy_place model = new xy_place();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					model.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Code"] != null)
				{
					model.Code = row["Code"].ToString();
				}
				if (row["Name"] != null)
				{
					model.Name = row["Name"].ToString();
				}
				if (row["ShortName"] != null)
				{
					model.ShortName = row["ShortName"].ToString();
				}
				if (row["Location"] != null)
				{
					model.Location = row["Location"].ToString();
				}
				if (row["CategoryCode"] != null)
				{
					model.CategoryCode = row["CategoryCode"].ToString();
				}
				if (row["MaxNum"] != null && row["MaxNum"].ToString() != "")
				{
					model.MaxNum = new int?(int.Parse(row["MaxNum"].ToString()));
				}
				if (row["SortID"] != null && row["SortID"].ToString() != "")
				{
					model.SortID = int.Parse(row["SortID"].ToString());
				}
				if (row["ManageUserId"] != null && row["ManageUserId"].ToString() != "")
				{
					model.ManageUserId = new Guid(row["ManageUserId"].ToString());
				}
				if (row["PlaceDesc"] != null)
				{
					model.PlaceDesc = row["PlaceDesc"].ToString();
				}
				if (row["ImgUrls"] != null)
				{
					model.ImgUrls = row["ImgUrls"].ToString();
				}
			}
			return model;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000167E8 File Offset: 0x000149E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls ");
			strSql.Append(" FROM xy_place ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00016844 File Offset: 0x00014A44
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum,SortID,ManageUserId,PlaceDesc,ImgUrls ");
			strSql.Append(" FROM xy_place ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000168DC File Offset: 0x00014ADC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_place ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			object obj = DbHelperSQL.GetSingle(strSql.ToString(), null);
			if (obj == null)
			{
				return 0;
			}
			return Convert.ToInt32(obj);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00016938 File Offset: 0x00014B38
		public DataSet GetAllList(string fileName, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  " + fileName);
			strSql.Append(" FROM xy_place a");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}
	}
}
