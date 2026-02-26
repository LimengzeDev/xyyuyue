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
	// Token: 0x02000005 RID: 5
	public class auth_userInfo
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00005028 File Offset: 0x00003228
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_userInfo");
			strSql.Append(" where ");
			strSql.Append(" Id = @Id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005094 File Offset: 0x00003294
		public bool Add(auth_userInfo model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into auth_userInfo(");
			strSql.Append("Id,UserName,Pwd,Cname,Sex,DeptId,PostId,PostDesc,RoleIds,Authority,MobilePhone,Email,QQ,LoginTime,AddTime,IsEnable,Status,EntryDate,DimissionDate,Avatar,IdNo,Birthday,WXopenId,ColumnId,ColumnPath,MinRoleType");
			strSql.Append(") values (");
			strSql.Append("@Id,@UserName,@Pwd,@Cname,@Sex,@DeptId,@PostId,@PostDesc,@RoleIds,@Authority,@MobilePhone,@Email,@QQ,@LoginTime,@AddTime,@IsEnable,@Status,@EntryDate,@DimissionDate,@Avatar,@IdNo,@Birthday,@WXopenId,@ColumnId,@ColumnPath,@MinRoleType");
			strSql.Append(") ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Pwd", SqlDbType.NVarChar, 500),
				new SqlParameter("@Cname", SqlDbType.NVarChar, 50),
				new SqlParameter("@Sex", SqlDbType.Int, 4),
				new SqlParameter("@DeptId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PostId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PostDesc", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleIds", SqlDbType.NVarChar, -1),
				new SqlParameter("@Authority", SqlDbType.NVarChar, -1),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Email", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 50),
				new SqlParameter("@LoginTime", SqlDbType.DateTime),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@EntryDate", SqlDbType.DateTime),
				new SqlParameter("@DimissionDate", SqlDbType.DateTime),
				new SqlParameter("@Avatar", SqlDbType.NVarChar, -1),
				new SqlParameter("@IdNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Birthday", SqlDbType.DateTime),
				new SqlParameter("@WXopenId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@MinRoleType", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.UserName;
			parameters[2].Value = model.Pwd;
			parameters[3].Value = model.Cname;
			parameters[4].Value = model.Sex;
			parameters[5].Value = model.DeptId;
			parameters[6].Value = model.PostId;
			parameters[7].Value = model.PostDesc;
			parameters[8].Value = model.RoleIds;
			parameters[9].Value = model.Authority;
			parameters[10].Value = model.MobilePhone;
			parameters[11].Value = model.Email;
			parameters[12].Value = model.QQ;
			parameters[13].Value = model.LoginTime;
			parameters[14].Value = model.AddTime;
			parameters[15].Value = model.IsEnable;
			parameters[16].Value = model.Status;
			parameters[17].Value = model.EntryDate;
			parameters[18].Value = model.DimissionDate;
			parameters[19].Value = model.Avatar;
			parameters[20].Value = model.IdNo;
			parameters[21].Value = model.Birthday;
			parameters[22].Value = model.WXopenId;
			parameters[23].Value = model.ColumnId;
			parameters[24].Value = model.ColumnPath;
			parameters[25].Value = model.MinRoleType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005470 File Offset: 0x00003670
		public bool Update(string filedSet, Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update auth_userInfo set " + filedSet);
			strSql.Append(" where  Id = @Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000054DC File Offset: 0x000036DC
		public bool UpdateList(string filedSet, string idlist)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append(string.Concat(new string[]
			{
				"update auth_userInfo set ",
				filedSet,
				"  where Id in (",
				idlist,
				") "
			}));
			return DbHelperSQL.ExecuteSql(strSql.ToString(), null) > 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00005534 File Offset: 0x00003734
		public bool Update(auth_userInfo model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update auth_userInfo set ");
			strSql.Append(" Id = @Id , ");
			strSql.Append(" UserName = @UserName , ");
			strSql.Append(" Pwd = @Pwd , ");
			strSql.Append(" Cname = @Cname , ");
			strSql.Append(" Sex = @Sex , ");
			strSql.Append(" DeptId = @DeptId , ");
			strSql.Append(" PostId = @PostId , ");
			strSql.Append(" PostDesc = @PostDesc , ");
			strSql.Append(" RoleIds = @RoleIds , ");
			strSql.Append(" Authority = @Authority , ");
			strSql.Append(" MobilePhone = @MobilePhone , ");
			strSql.Append(" Email = @Email , ");
			strSql.Append(" QQ = @QQ , ");
			strSql.Append(" LoginTime = @LoginTime , ");
			strSql.Append(" AddTime = @AddTime , ");
			strSql.Append(" IsEnable = @IsEnable , ");
			strSql.Append(" Status = @Status , ");
			strSql.Append(" EntryDate = @EntryDate , ");
			strSql.Append(" DimissionDate = @DimissionDate , ");
			strSql.Append(" Avatar = @Avatar , ");
			strSql.Append(" IdNo = @IdNo , ");
			strSql.Append(" Birthday = @Birthday , ");
			strSql.Append(" WXopenId = @WXopenId , ");
			strSql.Append(" ColumnId = @ColumnId , ");
			strSql.Append(" ColumnPath = @ColumnPath,  ");
			strSql.Append(" MinRoleType = @MinRoleType  ");
			strSql.Append(" where Id=@Id  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Pwd", SqlDbType.NVarChar, 500),
				new SqlParameter("@Cname", SqlDbType.NVarChar, 50),
				new SqlParameter("@Sex", SqlDbType.Int, 4),
				new SqlParameter("@DeptId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PostId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@PostDesc", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoleIds", SqlDbType.NVarChar, -1),
				new SqlParameter("@Authority", SqlDbType.NVarChar, -1),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Email", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 50),
				new SqlParameter("@LoginTime", SqlDbType.DateTime),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@IsEnable", SqlDbType.Int, 4),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@EntryDate", SqlDbType.DateTime),
				new SqlParameter("@DimissionDate", SqlDbType.DateTime),
				new SqlParameter("@Avatar", SqlDbType.NVarChar, -1),
				new SqlParameter("@IdNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@Birthday", SqlDbType.DateTime),
				new SqlParameter("@WXopenId", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@MinRoleType", SqlDbType.Int, 4)
			};
			parameters[0].Value = model.Id;
			parameters[1].Value = model.UserName;
			parameters[2].Value = model.Pwd;
			parameters[3].Value = model.Cname;
			parameters[4].Value = model.Sex;
			parameters[5].Value = model.DeptId;
			parameters[6].Value = model.PostId;
			parameters[7].Value = model.PostDesc;
			parameters[8].Value = model.RoleIds;
			parameters[9].Value = model.Authority;
			parameters[10].Value = model.MobilePhone;
			parameters[11].Value = model.Email;
			parameters[12].Value = model.QQ;
			parameters[13].Value = model.LoginTime;
			parameters[14].Value = model.AddTime;
			parameters[15].Value = model.IsEnable;
			parameters[16].Value = model.Status;
			parameters[17].Value = model.EntryDate;
			parameters[18].Value = model.DimissionDate;
			parameters[19].Value = model.Avatar;
			parameters[20].Value = model.IdNo;
			parameters[21].Value = model.Birthday;
			parameters[22].Value = model.WXopenId;
			parameters[23].Value = model.ColumnId;
			parameters[24].Value = model.ColumnPath;
			parameters[25].Value = model.MinRoleType;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005A24 File Offset: 0x00003C24
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from auth_userInfo ");
			strSql.Append(" where  Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005A88 File Offset: 0x00003C88
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from auth_userInfo ");
			stringBuilder.Append(" where  ID in (" + idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00005AC4 File Offset: 0x00003CC4
		public auth_userInfo GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id, UserName, Pwd, Cname, Sex, DeptId, PostId, PostDesc, RoleIds, Authority, MobilePhone, Email, QQ, LoginTime, AddTime, IsEnable, Status, EntryDate, DimissionDate, Avatar, IdNo, Birthday, WXopenId, ColumnId, ColumnPath,MinRoleType  ");
			strSql.Append("  from auth_userInfo ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			auth_userInfo model = new auth_userInfo();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["Id"].ToString() != "")
				{
					model.Id = new Guid(ds.Tables[0].Rows[0]["Id"].ToString());
				}
				model.UserName = ds.Tables[0].Rows[0]["UserName"].ToString();
				model.Pwd = ds.Tables[0].Rows[0]["Pwd"].ToString();
				model.Cname = ds.Tables[0].Rows[0]["Cname"].ToString();
				if (ds.Tables[0].Rows[0]["Sex"].ToString() != "")
				{
					model.Sex = int.Parse(ds.Tables[0].Rows[0]["Sex"].ToString());
				}
				if (ds.Tables[0].Rows[0]["DeptId"].ToString() != "")
				{
					model.DeptId = new Guid(ds.Tables[0].Rows[0]["DeptId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["PostId"].ToString() != "")
				{
					model.PostId = new Guid(ds.Tables[0].Rows[0]["PostId"].ToString());
				}
				model.PostDesc = ds.Tables[0].Rows[0]["PostDesc"].ToString();
				model.RoleIds = ds.Tables[0].Rows[0]["RoleIds"].ToString();
				model.Authority = ds.Tables[0].Rows[0]["Authority"].ToString();
				model.MobilePhone = ds.Tables[0].Rows[0]["MobilePhone"].ToString();
				model.Email = ds.Tables[0].Rows[0]["Email"].ToString();
				model.QQ = ds.Tables[0].Rows[0]["QQ"].ToString();
				if (ds.Tables[0].Rows[0]["LoginTime"].ToString() != "")
				{
					model.LoginTime = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["LoginTime"].ToString()));
				}
				if (ds.Tables[0].Rows[0]["AddTime"].ToString() != "")
				{
					model.AddTime = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["AddTime"].ToString()));
				}
				if (ds.Tables[0].Rows[0]["IsEnable"].ToString() != "")
				{
					model.IsEnable = int.Parse(ds.Tables[0].Rows[0]["IsEnable"].ToString());
				}
				if (ds.Tables[0].Rows[0]["Status"].ToString() != "")
				{
					model.Status = int.Parse(ds.Tables[0].Rows[0]["Status"].ToString());
				}
				if (ds.Tables[0].Rows[0]["EntryDate"].ToString() != "")
				{
					model.EntryDate = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["EntryDate"].ToString()));
				}
				if (ds.Tables[0].Rows[0]["DimissionDate"].ToString() != "")
				{
					model.DimissionDate = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["DimissionDate"].ToString()));
				}
				model.Avatar = ds.Tables[0].Rows[0]["Avatar"].ToString();
				model.IdNo = ds.Tables[0].Rows[0]["IdNo"].ToString();
				if (ds.Tables[0].Rows[0]["Birthday"].ToString() != "")
				{
					model.Birthday = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["Birthday"].ToString()));
				}
				model.WXopenId = ds.Tables[0].Rows[0]["WXopenId"].ToString();
				if (ds.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(ds.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				model.ColumnPath = ds.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (ds.Tables[0].Rows[0]["MinRoleType"].ToString() != "")
				{
					model.MinRoleType = int.Parse(ds.Tables[0].Rows[0]["MinRoleType"].ToString());
				}
				return model;
			}
			return null;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000062B0 File Offset: 0x000044B0
		public auth_userInfo GetModel(string userNameOrPhone)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id, UserName, Pwd, Cname, Sex, DeptId, PostId, PostDesc, RoleIds, Authority, MobilePhone, Email, QQ, LoginTime, AddTime, IsEnable, Status, EntryDate, DimissionDate, Avatar, IdNo, Birthday, WXopenId, ColumnId, ColumnPath,MinRoleType  ");
			strSql.Append("  from auth_userInfo ");
			strSql.Append(" where UserName=@userNameOrPhone or MobilePhone=@userNameOrPhone ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@userNameOrPhone", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = userNameOrPhone;
			auth_userInfo model = new auth_userInfo();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				if (ds.Tables[0].Rows[0]["Id"].ToString() != "")
				{
					model.Id = new Guid(ds.Tables[0].Rows[0]["Id"].ToString());
				}
				model.UserName = ds.Tables[0].Rows[0]["UserName"].ToString();
				model.Pwd = ds.Tables[0].Rows[0]["Pwd"].ToString();
				model.Cname = ds.Tables[0].Rows[0]["Cname"].ToString();
				if (ds.Tables[0].Rows[0]["Sex"].ToString() != "")
				{
					model.Sex = int.Parse(ds.Tables[0].Rows[0]["Sex"].ToString());
				}
				if (ds.Tables[0].Rows[0]["DeptId"].ToString() != "")
				{
					model.DeptId = new Guid(ds.Tables[0].Rows[0]["DeptId"].ToString());
				}
				if (ds.Tables[0].Rows[0]["PostId"].ToString() != "")
				{
					model.PostId = new Guid(ds.Tables[0].Rows[0]["PostId"].ToString());
				}
				model.PostDesc = ds.Tables[0].Rows[0]["PostDesc"].ToString();
				model.RoleIds = ds.Tables[0].Rows[0]["RoleIds"].ToString();
				model.Authority = ds.Tables[0].Rows[0]["Authority"].ToString();
				model.MobilePhone = ds.Tables[0].Rows[0]["MobilePhone"].ToString();
				model.Email = ds.Tables[0].Rows[0]["Email"].ToString();
				model.QQ = ds.Tables[0].Rows[0]["QQ"].ToString();
				if (ds.Tables[0].Rows[0]["LoginTime"].ToString() != "")
				{
					model.LoginTime = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["LoginTime"].ToString()));
				}
				if (ds.Tables[0].Rows[0]["AddTime"].ToString() != "")
				{
					model.AddTime = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["AddTime"].ToString()));
				}
				if (ds.Tables[0].Rows[0]["IsEnable"].ToString() != "")
				{
					model.IsEnable = int.Parse(ds.Tables[0].Rows[0]["IsEnable"].ToString());
				}
				if (ds.Tables[0].Rows[0]["Status"].ToString() != "")
				{
					model.Status = int.Parse(ds.Tables[0].Rows[0]["Status"].ToString());
				}
				if (ds.Tables[0].Rows[0]["EntryDate"].ToString() != "")
				{
					model.EntryDate = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["EntryDate"].ToString()));
				}
				if (ds.Tables[0].Rows[0]["DimissionDate"].ToString() != "")
				{
					model.DimissionDate = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["DimissionDate"].ToString()));
				}
				model.Avatar = ds.Tables[0].Rows[0]["Avatar"].ToString();
				model.IdNo = ds.Tables[0].Rows[0]["IdNo"].ToString();
				if (ds.Tables[0].Rows[0]["Birthday"].ToString() != "")
				{
					model.Birthday = new DateTime?(DateTime.Parse(ds.Tables[0].Rows[0]["Birthday"].ToString()));
				}
				model.WXopenId = ds.Tables[0].Rows[0]["WXopenId"].ToString();
				if (ds.Tables[0].Rows[0]["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(ds.Tables[0].Rows[0]["ColumnId"].ToString());
				}
				model.ColumnPath = ds.Tables[0].Rows[0]["ColumnPath"].ToString();
				if (ds.Tables[0].Rows[0]["MinRoleType"].ToString() != "")
				{
					model.MinRoleType = int.Parse(ds.Tables[0].Rows[0]["MinRoleType"].ToString());
				}
				return model;
			}
			return null;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006A98 File Offset: 0x00004C98
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select * ");
			strSql.Append(" from auth_userInfo ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006AF8 File Offset: 0x00004CF8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" * ");
			strSql.Append(" from auth_userInfo ");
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

		// Token: 0x06000050 RID: 80 RVA: 0x00006BA4 File Offset: 0x00004DA4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00006BB4 File Offset: 0x00004DB4
		public auth_userInfo GetModelByCache(Guid Id)
		{
			string str = "auth_userInfo-Model-";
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
			return (auth_userInfo)objModel;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00006C34 File Offset: 0x00004E34
		public List<auth_userInfo> GetModelList(string strWhere)
		{
			DataSet ds = this.GetList(strWhere);
			return this.DataTableToList(ds.Tables[0]);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006C5C File Offset: 0x00004E5C
		public List<auth_userInfo> DataTableToList(DataTable dt)
		{
			List<auth_userInfo> modelList = new List<auth_userInfo>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				for (int i = 0; i < rowsCount; i++)
				{
					auth_userInfo model = this.DataRowToModel(dt.Rows[i]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00006CA8 File Offset: 0x00004EA8
		public auth_userInfo DataRowToModel(DataRow row)
		{
			auth_userInfo model = new auth_userInfo();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					model.Id = new Guid(row["Id"].ToString());
				}
				model.UserName = row["UserName"].ToString();
				model.Pwd = row["Pwd"].ToString();
				model.Cname = row["Cname"].ToString();
				if (row["Sex"] != null && row["Sex"].ToString() != "")
				{
					model.Sex = int.Parse(row["Sex"].ToString());
				}
				if (row["DeptId"] != null && row["DeptId"].ToString() != "")
				{
					model.DeptId = new Guid(row["DeptId"].ToString());
				}
				if (row["PostId"] != null && row["PostId"].ToString() != "")
				{
					model.PostId = new Guid(row["PostId"].ToString());
				}
				model.PostDesc = row["PostDesc"].ToString();
				model.RoleIds = row["RoleIds"].ToString();
				model.Authority = row["Authority"].ToString();
				model.MobilePhone = row["MobilePhone"].ToString();
				model.Email = row["Email"].ToString();
				model.QQ = row["QQ"].ToString();
				if (row["LoginTime"] != null && row["LoginTime"].ToString() != "")
				{
					model.LoginTime = new DateTime?(DateTime.Parse(row["LoginTime"].ToString()));
				}
				if (row["AddTime"] != null && row["AddTime"].ToString() != "")
				{
					model.AddTime = new DateTime?(DateTime.Parse(row["AddTime"].ToString()));
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					model.IsEnable = int.Parse(row["IsEnable"].ToString());
				}
				if (row["Status"] != null && row["Status"].ToString() != "")
				{
					model.Status = int.Parse(row["Status"].ToString());
				}
				if (row["EntryDate"] != null && row["EntryDate"].ToString() != "")
				{
					model.EntryDate = new DateTime?(DateTime.Parse(row["EntryDate"].ToString()));
				}
				if (row["DimissionDate"] != null && row["DimissionDate"].ToString() != "")
				{
					model.DimissionDate = new DateTime?(DateTime.Parse(row["DimissionDate"].ToString()));
				}
				model.Avatar = row["Avatar"].ToString();
				model.IdNo = row["IdNo"].ToString();
				if (row["Birthday"] != null && row["Birthday"].ToString() != "")
				{
					model.Birthday = new DateTime?(DateTime.Parse(row["Birthday"].ToString()));
				}
				model.WXopenId = row["WXopenId"].ToString();
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					model.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				model.ColumnPath = row["ColumnPath"].ToString();
				if (row["MinRoleType"] != null && row["MinRoleType"].ToString() != "")
				{
					model.MinRoleType = int.Parse(row["MinRoleType"].ToString());
				}
			}
			return model;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00007170 File Offset: 0x00005370
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from auth_userInfo ");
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

		// Token: 0x06000056 RID: 86 RVA: 0x000071D0 File Offset: 0x000053D0
		public auth_userInfo GetUser(string UserName)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 * from auth_userInfo ");
			strSql.Append(" where UserName=@UserName or  MobilePhone=@UserName ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = UserName.Trim().ToLower();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000726C File Offset: 0x0000546C
		public DataTable GetUserInfo(Guid UserId)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  b.DeptName, a.*,case Sex when 1 then '男' when 2 then '女' end SexChar  ");
			strSql.Append(",(select c.RoleName+',' from auth_Role c where  charindex(convert(nvarchar(50),c.Id),a.RoleIds)>0 FOR XML PATH('')) RoleName ");
			strSql.Append(" from  auth_userinfo a  left join auth_dept b on a.deptId=b.Id ");
			strSql.Append(" where a.Id= @UserId  ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = UserId;
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds != null && ds.Tables[0].Rows.Count > 0)
			{
				return ds.Tables[0];
			}
			return null;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007310 File Offset: 0x00005510
		public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select " + filedShow + " from ( ");
			strSql.Append(" select row_number() over (");
			strSql.Append("order by T." + filedOrder.Trim());
			strSql.Append(")as RowId, T.*  from auth_userInfo T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000073C0 File Offset: 0x000055C0
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "auth_userInfo")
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

		// Token: 0x0600005A RID: 90 RVA: 0x00007464 File Offset: 0x00005664
		public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "auth_userInfo")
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
			return DbHelperSQL.RunProcedure(storedProcName, parameters2, "auth_userInfo", 360, null);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00007538 File Offset: 0x00005738
		public string GetRoleLevels(Guid userId)
		{
			DataTable dataTable = DbHelperSQL.Query(string.Format("select b.* from auth_userInfo a left join auth_Role b on charindex(convert(nvarchar(36),b.Id ),a.RoleIds)>0 \r\n               where a.Id = '{0}' and b.Id is not null", userId), null).Tables[0];
			string RoleLevels = "";
			foreach (object obj in dataTable.Rows)
			{
				DataRow dr = (DataRow)obj;
				RoleLevels = RoleLevels + dr["RoleType"].ToString() + ",";
			}
			return RoleLevels;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000075D0 File Offset: 0x000057D0
		public string GetRoleNames(Guid userId)
		{
			DataTable dataTable = DbHelperSQL.Query(string.Format("select b.* from auth_userInfo a left join auth_Role b on charindex(convert(nvarchar(36),b.Id ),a.RoleIds)>0 \r\n               where a.Id = '{0}' and b.Id is not null", userId), null).Tables[0];
			string RoleLevels = "";
			foreach (object obj in dataTable.Rows)
			{
				DataRow dr = (DataRow)obj;
				RoleLevels = RoleLevels + dr["RoleKey"].ToString() + ",";
			}
			return RoleLevels;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007668 File Offset: 0x00005868
		public string GetRoleDesc(Guid userId)
		{
			DataTable dataTable = DbHelperSQL.Query(string.Format("select b.* from auth_userInfo a left join auth_Role b on charindex(convert(nvarchar(36),b.Id ),a.RoleIds)>0 \r\n               where a.Id = '{0}' and b.Id is not null", userId), null).Tables[0];
			string RoleLevels = "";
			foreach (object obj in dataTable.Rows)
			{
				DataRow dr = (DataRow)obj;
				RoleLevels = RoleLevels + dr["RoleName"].ToString() + ",";
			}
			return RoleLevels;
		}
	}
}
