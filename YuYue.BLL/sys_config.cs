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
	// Token: 0x0200000A RID: 10
	public class sys_config
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x0000AAE4 File Offset: 0x00008CE4
		public bool Exists(int ColumnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from sys_config");
			strSql.Append(" where ");
			strSql.Append(" ColumnId = @ColumnId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			parameters[0].Value = ColumnId;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000AB4C File Offset: 0x00008D4C
		public bool Add(sys_config model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into sys_config(");
			strSql.Append("ColumnId,ContactPerson,ContactMobile,ContactPhone,ContactEmail,IsEnabled,RegisterCode,Indate,AuthResult,IsEnabledModifyPwd,IsEnableWelcome,ColumnPath,HomePage,UploadFileSizeLimit,UploadFileTypeLimit,AddTime,AddUserId,LastUpdateTime,LastUpdateUserId,AreaId,AreaPath,DomainName,SystemName,Company,Address,logo");
			strSql.Append(") values (");
			strSql.Append("@ColumnId,@ContactPerson,@ContactMobile,@ContactPhone,@ContactEmail,@IsEnabled,@RegisterCode,@Indate,@AuthResult,@IsEnabledModifyPwd,@IsEnableWelcome,@ColumnPath,@HomePage,@UploadFileSizeLimit,@UploadFileTypeLimit,@AddTime,@AddUserId,@LastUpdateTime,@LastUpdateUserId,@AreaId,@AreaPath,@DomainName,@SystemName,@Company,@Address,@logo");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ContactPerson", SqlDbType.NVarChar, 50),
				new SqlParameter("@ContactMobile", SqlDbType.NVarChar, 50),
				new SqlParameter("@ContactPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@ContactEmail", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsEnabled", SqlDbType.Int, 4),
				new SqlParameter("@RegisterCode", SqlDbType.NVarChar, 500),
				new SqlParameter("@Indate", SqlDbType.NVarChar, 256),
				new SqlParameter("@AuthResult", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnabledModifyPwd", SqlDbType.Int, 4),
				new SqlParameter("@IsEnableWelcome", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@HomePage", SqlDbType.NVarChar, 256),
				new SqlParameter("@UploadFileSizeLimit", SqlDbType.Int, 4),
				new SqlParameter("@UploadFileTypeLimit", SqlDbType.NVarChar, 100),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@AddUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
				new SqlParameter("@LastUpdateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256),
				new SqlParameter("@SystemName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Company", SqlDbType.NVarChar, 50),
				new SqlParameter("@Address", SqlDbType.NVarChar, 256),
				new SqlParameter("@logo", SqlDbType.NVarChar, 256)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ContactPerson;
			parameters[2].Value = model.ContactMobile;
			parameters[3].Value = model.ContactPhone;
			parameters[4].Value = model.ContactEmail;
			parameters[5].Value = model.IsEnabled;
			parameters[6].Value = model.RegisterCode;
			parameters[7].Value = model.Indate;
			parameters[8].Value = model.AuthResult;
			parameters[9].Value = model.IsEnabledModifyPwd;
			parameters[10].Value = model.IsEnableWelcome;
			parameters[11].Value = model.ColumnPath;
			parameters[12].Value = model.HomePage;
			parameters[13].Value = model.UploadFileSizeLimit;
			parameters[14].Value = model.UploadFileTypeLimit;
			parameters[15].Value = model.AddTime;
			parameters[16].Value = model.AddUserId;
			parameters[17].Value = model.LastUpdateTime;
			parameters[18].Value = model.LastUpdateUserId;
			parameters[19].Value = model.AreaId;
			parameters[20].Value = model.AreaPath;
			parameters[21].Value = model.DomainName;
			parameters[22].Value = model.SystemName;
			parameters[23].Value = model.Company;
			parameters[24].Value = model.Address;
			parameters[25].Value = model.logo;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000AF34 File Offset: 0x00009134
		public bool Update(sys_config model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update sys_config set ");
			strSql.Append(" ColumnId = @ColumnId , ");
			strSql.Append(" ContactPerson = @ContactPerson , ");
			strSql.Append(" ContactMobile = @ContactMobile , ");
			strSql.Append(" ContactPhone = @ContactPhone , ");
			strSql.Append(" ContactEmail = @ContactEmail , ");
			strSql.Append(" IsEnabled = @IsEnabled , ");
			strSql.Append(" RegisterCode = @RegisterCode , ");
			strSql.Append(" Indate = @Indate , ");
			strSql.Append(" AuthResult = @AuthResult , ");
			strSql.Append(" IsEnabledModifyPwd = @IsEnabledModifyPwd , ");
			strSql.Append(" IsEnableWelcome = @IsEnableWelcome , ");
			strSql.Append(" ColumnPath = @ColumnPath , ");
			strSql.Append(" HomePage = @HomePage , ");
			strSql.Append(" UploadFileSizeLimit = @UploadFileSizeLimit , ");
			strSql.Append(" UploadFileTypeLimit = @UploadFileTypeLimit , ");
			strSql.Append(" AddTime = @AddTime , ");
			strSql.Append(" AddUserId = @AddUserId , ");
			strSql.Append(" LastUpdateTime = @LastUpdateTime , ");
			strSql.Append(" LastUpdateUserId = @LastUpdateUserId , ");
			strSql.Append(" AreaId = @AreaId , ");
			strSql.Append(" AreaPath = @AreaPath , ");
			strSql.Append(" DomainName = @DomainName , ");
			strSql.Append(" SystemName = @SystemName , ");
			strSql.Append(" Company = @Company , ");
			strSql.Append(" Address = @Address , ");
			strSql.Append(" logo = @logo  ");
			strSql.Append(" where ColumnId=@ColumnId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ContactPerson", SqlDbType.NVarChar, 50),
				new SqlParameter("@ContactMobile", SqlDbType.NVarChar, 50),
				new SqlParameter("@ContactPhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@ContactEmail", SqlDbType.NVarChar, 50),
				new SqlParameter("@IsEnabled", SqlDbType.Int, 4),
				new SqlParameter("@RegisterCode", SqlDbType.NVarChar, 500),
				new SqlParameter("@Indate", SqlDbType.NVarChar, 256),
				new SqlParameter("@AuthResult", SqlDbType.NVarChar, -1),
				new SqlParameter("@IsEnabledModifyPwd", SqlDbType.Int, 4),
				new SqlParameter("@IsEnableWelcome", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@HomePage", SqlDbType.NVarChar, 256),
				new SqlParameter("@UploadFileSizeLimit", SqlDbType.Int, 4),
				new SqlParameter("@UploadFileTypeLimit", SqlDbType.NVarChar, 100),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@AddUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
				new SqlParameter("@LastUpdateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 256),
				new SqlParameter("@SystemName", SqlDbType.NVarChar, 256),
				new SqlParameter("@Company", SqlDbType.NVarChar, 50),
				new SqlParameter("@Address", SqlDbType.NVarChar, 256),
				new SqlParameter("@logo", SqlDbType.NVarChar, 256)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ContactPerson;
			parameters[2].Value = model.ContactMobile;
			parameters[3].Value = model.ContactPhone;
			parameters[4].Value = model.ContactEmail;
			parameters[5].Value = model.IsEnabled;
			parameters[6].Value = model.RegisterCode;
			parameters[7].Value = model.Indate;
			parameters[8].Value = model.AuthResult;
			parameters[9].Value = model.IsEnabledModifyPwd;
			parameters[10].Value = model.IsEnableWelcome;
			parameters[11].Value = model.ColumnPath;
			parameters[12].Value = model.HomePage;
			parameters[13].Value = model.UploadFileSizeLimit;
			parameters[14].Value = model.UploadFileTypeLimit;
			parameters[15].Value = model.AddTime;
			parameters[16].Value = model.AddUserId;
			parameters[17].Value = model.LastUpdateTime;
			parameters[18].Value = model.LastUpdateUserId;
			parameters[19].Value = model.AreaId;
			parameters[20].Value = model.AreaPath;
			parameters[21].Value = model.DomainName;
			parameters[22].Value = model.SystemName;
			parameters[23].Value = model.Company;
			parameters[24].Value = model.Address;
			parameters[25].Value = model.logo;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000B430 File Offset: 0x00009630
		public bool Update(string filedSet, int ColumnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update sys_config  set " + filedSet + " ");
			strSql.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			parameters[0].Value = ColumnId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000B4A0 File Offset: 0x000096A0
		public bool UpdateList(string filedSet, string idlist)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append(string.Concat(new string[]
			{
				"update sys_config  set ",
				filedSet,
				" where ColumnId in (",
				idlist,
				") "
			}));
			return DbHelperSQL.ExecuteSql(strSql.ToString(), null) > 0;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000B4F8 File Offset: 0x000096F8
		public bool Delete(int ColumnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from sys_config ");
			strSql.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			parameters[0].Value = ColumnId;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000B55A File Offset: 0x0000975A
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sys_config  where ColumnId in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000B58C File Offset: 0x0000978C
		public sys_config GetModel(int ColumnId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ColumnId, ContactPerson, ContactMobile, ContactPhone, ContactEmail, IsEnabled, RegisterCode, Indate, AuthResult, IsEnabledModifyPwd, IsEnableWelcome, ColumnPath, HomePage, UploadFileSizeLimit, UploadFileTypeLimit, AddTime, AddUserId, LastUpdateTime, LastUpdateUserId, AreaId, AreaPath, DomainName, SystemName, Company, Address, logo  ");
			strSql.Append("  from sys_config ");
			strSql.Append(" where ColumnId=@ColumnId ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			parameters[0].Value = ColumnId;
			sys_config model = new sys_config();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(ds.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				model.ContactPerson = ds.Tables[0].Rows[0]["ContactPerson"].ToString();
				model.ContactMobile = ds.Tables[0].Rows[0]["ContactMobile"].ToString();
				model.ContactPhone = ds.Tables[0].Rows[0]["ContactPhone"].ToString();
				model.ContactEmail = ds.Tables[0].Rows[0]["ContactEmail"].ToString();
				if (ds.Tables[0].Rows[0]["IsEnabled"].ToString() != "")
				{
					model.IsEnabled = int.Parse(ds.Tables[0].Rows[0]["IsEnabled"].ToString());
				}
				model.RegisterCode = ds.Tables[0].Rows[0]["RegisterCode"].ToString();
				model.Indate = ds.Tables[0].Rows[0]["Indate"].ToString();
				model.AuthResult = ds.Tables[0].Rows[0]["AuthResult"].ToString();
				if (ds.Tables[0].Rows[0]["IsEnabledModifyPwd"].ToString() != "")
				{
					model.IsEnabledModifyPwd = int.Parse(ds.Tables[0].Rows[0]["IsEnabledModifyPwd"].ToString());
				}
				if (ds.Tables[0].Rows[0]["IsEnableWelcome"].ToString() != "")
				{
					model.IsEnableWelcome = int.Parse(ds.Tables[0].Rows[0]["IsEnableWelcome"].ToString());
				}
				model.ColumnPath = ds.Tables[0].Rows[0]["ColumnPath"].ToString();
				model.HomePage = ds.Tables[0].Rows[0]["HomePage"].ToString();
				if (ds.Tables[0].Rows[0]["UploadFileSizeLimit"].ToString() != "")
				{
					model.UploadFileSizeLimit = int.Parse(ds.Tables[0].Rows[0]["UploadFileSizeLimit"].ToString());
				}
				model.UploadFileTypeLimit = ds.Tables[0].Rows[0]["UploadFileTypeLimit"].ToString();
				if (ds.Tables[0].Rows[0]["AddTime"].ToString() != "")
				{
					model.AddTime = DateTime.Parse(ds.Tables[0].Rows[0]["AddTime"].ToString());
				}
				if (ds.Tables[0].Rows[0]["AddUserId"].ToString() != "")
				{
					model.AddUserId = new Guid(ds.Tables[0].Rows[0]["AddUserId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["LastUpdateTime"].ToString() != "")
				{
					model.LastUpdateTime = DateTime.Parse(ds.Tables[0].Rows[0]["LastUpdateTime"].ToString());
				}
				if (ds.Tables[0].Rows[0]["LastUpdateUserId"].ToString() != "")
				{
					model.LastUpdateUserId = new Guid(ds.Tables[0].Rows[0]["LastUpdateUserId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["AreaId"].ToString() != "")
				{
					model.AreaId = int.Parse(ds.Tables[0].Rows[0]["AreaId"].ToString());
				}
				model.AreaPath = ds.Tables[0].Rows[0]["AreaPath"].ToString();
				model.DomainName = ds.Tables[0].Rows[0]["DomainName"].ToString();
				model.SystemName = ds.Tables[0].Rows[0]["SystemName"].ToString();
				model.Company = ds.Tables[0].Rows[0]["Company"].ToString();
				model.Address = ds.Tables[0].Rows[0]["Address"].ToString();
				model.logo = ds.Tables[0].Rows[0]["logo"].ToString();
				return model;
			}
			return null;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000BCB8 File Offset: 0x00009EB8
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from sys_config ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000BD18 File Offset: 0x00009F18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" a.*,b.MergerName as AreaName ");
			strSql.Append(" from sys_config a left join sys_area b on a.AreaId=b.AreaId ");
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

		// Token: 0x060000AA RID: 170 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000BDD4 File Offset: 0x00009FD4
		public sys_config GetModelByCache(int ColumnId)
		{
			string CacheKey = "sys_config-Model-" + ColumnId.ToString();
			object objModel = DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = this.GetModel(ColumnId);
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
			return (sys_config)objModel;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000BE4C File Offset: 0x0000A04C
		public List<sys_config> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000BE74 File Offset: 0x0000A074
		public List<sys_config> DataTableToList(DataTable dt)
		{
			List<sys_config> modelList = new List<sys_config>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					sys_config model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		public sys_config DataRowToModel(DataRow row)
		{
			sys_config model = new sys_config();
			if (row != null)
			{
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				model.ContactPerson = row["ContactPerson"].ToString();
				model.ContactMobile = row["ContactMobile"].ToString();
				model.ContactPhone = row["ContactPhone"].ToString();
				model.ContactEmail = row["ContactEmail"].ToString();
				if (row["IsEnabled"] != null && row["IsEnabled"].ToString() != "")
				{
					model.IsEnabled = int.Parse(row["IsEnabled"].ToString());
				}
				model.RegisterCode = row["RegisterCode"].ToString();
				model.Indate = row["Indate"].ToString();
				model.AuthResult = row["AuthResult"].ToString();
				if (row["IsEnabledModifyPwd"] != null && row["IsEnabledModifyPwd"].ToString() != "")
				{
					model.IsEnabledModifyPwd = int.Parse(row["IsEnabledModifyPwd"].ToString());
				}
				if (row["IsEnableWelcome"] != null && row["IsEnableWelcome"].ToString() != "")
				{
					model.IsEnableWelcome = int.Parse(row["IsEnableWelcome"].ToString());
				}
				model.ColumnPath = row["ColumnPath"].ToString();
				model.HomePage = row["HomePage"].ToString();
				if (row["UploadFileSizeLimit"] != null && row["UploadFileSizeLimit"].ToString() != "")
				{
					model.UploadFileSizeLimit = int.Parse(row["UploadFileSizeLimit"].ToString());
				}
				model.UploadFileTypeLimit = row["UploadFileTypeLimit"].ToString();
				if (row["AddTime"] != null && row["AddTime"].ToString() != "")
				{
					model.AddTime = DateTime.Parse(row["AddTime"].ToString());
				}
				if (row["AddUserId"] != null && row["AddUserId"].ToString() != "")
				{
					model.AddUserId = new Guid(row["AddUserId"].ToString());
				}
				if (row["LastUpdateTime"] != null && row["LastUpdateTime"].ToString() != "")
				{
					model.LastUpdateTime = DateTime.Parse(row["LastUpdateTime"].ToString());
				}
				if (row["LastUpdateUserId"] != null && row["LastUpdateUserId"].ToString() != "")
				{
					model.LastUpdateUserId = new Guid(row["LastUpdateUserId"].ToString());
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					model.AreaId = int.Parse(row["AreaId"].ToString());
				}
				model.AreaPath = row["AreaPath"].ToString();
				model.DomainName = row["DomainName"].ToString();
				model.SystemName = row["SystemName"].ToString();
				model.Company = row["Company"].ToString();
				model.Address = row["Address"].ToString();
				model.logo = row["logo"].ToString();
			}
			return model;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from sys_config ");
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

		// Token: 0x060000B0 RID: 176 RVA: 0x0000C344 File Offset: 0x0000A544
		public int GetColumnId()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select isnull(max(ColumnId),1000)+1 from sys_config ");
			object obj = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (obj == null)
			{
				return 1001;
			}
			return (int)obj;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C380 File Offset: 0x0000A580
		public sys_config GetModelByDomain(string domain)
		{
			if (string.IsNullOrWhiteSpace(domain))
			{
				return null;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select top 1 *  from  sys_config");
			strSql.Append(" where charindex(@DomainName,DomainName)>0 ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@DomainName", SqlDbType.NVarChar, 255)
			};
			parameters[0].Value = domain.ToLower();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000C424 File Offset: 0x0000A624
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from sys_config T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "sys_config")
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

		// Token: 0x060000B4 RID: 180 RVA: 0x0000C578 File Offset: 0x0000A778
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "sys_config")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "sys_config", 360, null);
		}
	}
}
