using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YuYue.Common;
using YuYue.DBUtility;
using YuYue.Model;

namespace YuYue.BLL
{
	// Token: 0x0200000D RID: 13
	public class xy_classbrands
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x0000E488 File Offset: 0x0000C688
		public DataSet GetList(int top, string fileName, string tabName, string getWhere, string order)
		{
			StringBuilder strSql = new StringBuilder();
			if (top != 0)
			{
				strSql.Append("SELECT top  " + top.ToString() + " " + fileName);
			}
			else
			{
				strSql.Append("SELECT " + fileName);
			}
			strSql.Append("  FROM " + tabName);
			if (!string.IsNullOrEmpty(getWhere))
			{
				strSql.Append("  WHERE " + getWhere);
			}
			if (!string.IsNullOrEmpty(order))
			{
				strSql.Append("  ORDER BY " + order);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000E528 File Offset: 0x0000C728
		public bool Exists(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from xy_classbrands");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.Exists(strSql.ToString(), parameters, null);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000E588 File Offset: 0x0000C788
		public bool Add(xy_classbrands model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into xy_classbrands(");
			strSql.Append("Id,ColumnId,ColumnPath,SeriaNo,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest,FaceModelVersion)");
			strSql.Append(" values (");
			strSql.Append("@Id,@ColumnId,@ColumnPath,@SeriaNo,@Name,@LastEditTime,@Version,@BrandsType,@LastOpenTime,@IsOnline,@OnlineTime,@PlaceId,@IsTest,@FaceModelVersion)");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Version", SqlDbType.NVarChar, 200),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@LastOpenTime", SqlDbType.DateTime),
				new SqlParameter("@IsOnline", SqlDbType.Int, 4),
				new SqlParameter("@OnlineTime", SqlDbType.Decimal, 9),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsTest", SqlDbType.Int, 4),
				new SqlParameter("@FaceModelVersion", SqlDbType.NVarChar, 50)
			};
			parameters[0].Value = Guid.NewGuid();
			parameters[1].Value = model.ColumnId;
			parameters[2].Value = model.ColumnPath;
			parameters[3].Value = model.SeriaNo;
			parameters[4].Value = model.Name;
			parameters[5].Value = model.LastEditTime;
			parameters[6].Value = model.Version;
			parameters[7].Value = model.BrandsType;
			parameters[8].Value = model.LastOpenTime;
			parameters[9].Value = model.IsOnline;
			parameters[10].Value = model.OnlineTime;
			parameters[11].Value = Guid.NewGuid();
			parameters[12].Value = model.IsTest;
			parameters[13].Value = model.FaceModelVersion;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000E7CC File Offset: 0x0000C9CC
		public bool Update(xy_classbrands model)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update xy_classbrands set ");
			strSql.Append("ColumnId=@ColumnId,");
			strSql.Append("ColumnPath=@ColumnPath,");
			strSql.Append("SeriaNo=@SeriaNo,");
			strSql.Append("Name=@Name,");
			strSql.Append("LastEditTime=@LastEditTime,");
			strSql.Append("Version=@Version,");
			strSql.Append("BrandsType=@BrandsType,");
			strSql.Append("LastOpenTime=@LastOpenTime,");
			strSql.Append("IsOnline=@IsOnline,");
			strSql.Append("OnlineTime=@OnlineTime,");
			strSql.Append("PlaceId=@PlaceId,");
			strSql.Append("IsTest=@IsTest,");
			strSql.Append("FaceModelVersion=@FaceModelVersion");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@Name", SqlDbType.NVarChar, 200),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Version", SqlDbType.NVarChar, 200),
				new SqlParameter("@BrandsType", SqlDbType.Int, 4),
				new SqlParameter("@LastOpenTime", SqlDbType.DateTime),
				new SqlParameter("@IsOnline", SqlDbType.Int, 4),
				new SqlParameter("@OnlineTime", SqlDbType.Decimal, 9),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsTest", SqlDbType.Int, 4),
				new SqlParameter("@FaceModelVersion", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = model.ColumnId;
			parameters[1].Value = model.ColumnPath;
			parameters[2].Value = model.SeriaNo;
			parameters[3].Value = model.Name;
			parameters[4].Value = model.LastEditTime;
			parameters[5].Value = model.Version;
			parameters[6].Value = model.BrandsType;
			parameters[7].Value = model.LastOpenTime;
			parameters[8].Value = model.IsOnline;
			parameters[9].Value = model.OnlineTime;
			parameters[10].Value = model.PlaceId;
			parameters[11].Value = model.IsTest;
			parameters[12].Value = model.FaceModelVersion;
			parameters[13].Value = model.Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000EA94 File Offset: 0x0000CC94
		public bool Delete(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_classbrands ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000EAF8 File Offset: 0x0000CCF8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_classbrands ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			return DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null) > 0;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000EB34 File Offset: 0x0000CD34
		public xy_classbrands GetModel(Guid Id)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Id,ColumnId,ColumnPath,SeriaNo,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest,FaceModelVersion from xy_classbrands ");
			strSql.Append(" where Id=@Id ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			parameters[0].Value = Id;
			new xy_classbrands();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		public xy_classbrands DataRowToModel(DataRow row)
		{
			xy_classbrands model = new xy_classbrands();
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
				if (row["SeriaNo"] != null)
				{
					model.SeriaNo = row["SeriaNo"].ToString();
				}
				if (row["Name"] != null)
				{
					model.Name = row["Name"].ToString();
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					model.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
				if (row["Version"] != null)
				{
					model.Version = row["Version"].ToString();
				}
				if (row["BrandsType"] != null && row["BrandsType"].ToString() != "")
				{
					model.BrandsType = new int?(int.Parse(row["BrandsType"].ToString()));
				}
				if (row["LastOpenTime"] != null && row["LastOpenTime"].ToString() != "")
				{
					model.LastOpenTime = new DateTime?(DateTime.Parse(row["LastOpenTime"].ToString()));
				}
				if (row["IsOnline"] != null && row["IsOnline"].ToString() != "")
				{
					model.IsOnline = new int?(int.Parse(row["IsOnline"].ToString()));
				}
				if (row["OnlineTime"] != null && row["OnlineTime"].ToString() != "")
				{
					model.OnlineTime = new decimal?(decimal.Parse(row["OnlineTime"].ToString()));
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					model.PlaceId = new Guid(row["PlaceId"].ToString());
				}
				if (row["IsTest"] != null && row["IsTest"].ToString() != "")
				{
					model.IsTest = new int?(int.Parse(row["IsTest"].ToString()));
				}
				if (row["FaceModelVersion"] != null)
				{
					model.FaceModelVersion = row["FaceModelVersion"].ToString();
				}
			}
			return model;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000EF24 File Offset: 0x0000D124
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Id,ColumnId,ColumnPath,SeriaNo,Name,LastEditTime,Version,BrandsType,LastOpenTime,IsOnline,OnlineTime,PlaceId,IsTest,FaceModelVersion ");
			strSql.Append(" FROM xy_classbrands ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000EF80 File Offset: 0x0000D180
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select ");
			if (Top > 0)
			{
				strSql.Append(" top " + Top.ToString());
			}
			strSql.Append(" Id,ColumnId,ColumnPath,SeriaNo,Name,LastEditTime,Version,BrandsType,LastOpenTime,ISNULL(IsOnline,0) IsOnline,OnlineTime,PlaceId,IsTest,FaceModelVersion ");
			strSql.Append(" FROM xy_classbrands ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000F018 File Offset: 0x0000D218
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM xy_classbrands ");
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

		// Token: 0x060000E1 RID: 225 RVA: 0x0000F074 File Offset: 0x0000D274
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("SELECT * FROM ( ");
			strSql.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				strSql.Append("order by T." + orderby);
			}
			else
			{
				strSql.Append("order by T.Id desc");
			}
			strSql.Append(")AS Row, T.*  from xy_classbrands T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000F128 File Offset: 0x0000D328
		public bool ResetBySeriaNo(string SeriaNo)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from xy_classbrands ");
			strSql.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			parameters[0].Value = SeriaNo;
			LogerHelper.Error("设备初始化" + SeriaNo);
			return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null) > 0;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000F19C File Offset: 0x0000D39C
		public xy_classbrands GetModelBySeriaNo(string SeriaNo)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 *  from xy_ClassBrands ");
			strSql.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200)
			};
			parameters[0].Value = SeriaNo;
			new xy_classbrands();
			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters, null);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(ds.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000F237 File Offset: 0x0000D437
		public DataSet getUpFindWebUrl(string ColumnPath, string url)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("select ID,AreaId,AreaPath,DomainName,ApiUrl from JC_Config where '{0}|' like AreaPath+'%' and ApiUrl='{1}' order by len(AreaPath) desc", ColumnPath, url);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000F258 File Offset: 0x0000D458
		public DataSet GetBrandList(string tableName, string strWhere)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select *  FROM  " + tableName);
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			strSql.Append(" order by SeriaNo");
			return DbHelperSQL.Query(strSql.ToString(), null);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000F2BC File Offset: 0x0000D4BC
		public int AutoSetMode(string SerialNo)
		{
			int result;
			try
			{
				SqlParameter[] parameters = new SqlParameter[]
				{
					new SqlParameter("@SeriaNo", SqlDbType.VarChar, 200),
					new SqlParameter("@Mode", SqlDbType.Int, 4)
				};
				parameters[0].Value = SerialNo;
				parameters[1].Direction = ParameterDirection.Output;
				string storedProcName = "UP_AutoSetMode";
				IDataParameter[] parameters2 = parameters;
				int rowsAffected;
				result = DbHelperSQL.RunProcedure(storedProcName, parameters2, out rowsAffected, null);
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000F32C File Offset: 0x0000D52C
		public void SetOnline(string SeriaNo, bool IsOnline)
		{
			StringBuilder strSql = new StringBuilder();
			strSql.Append("UPDATE xy_classbrands SET IsOnline = @IsOnline ");
			if (IsOnline)
			{
				strSql.Append(",LastOpenTime=@LastOpenTime ");
			}
			strSql.Append(" where SeriaNo=@SeriaNo ");
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
				new SqlParameter("@IsOnline", SqlDbType.Int),
				new SqlParameter("@LastOpenTime", SqlDbType.DateTime)
			};
			parameters[0].Value = SeriaNo;
			if (IsOnline)
			{
				parameters[1].Value = 1;
			}
			else
			{
				parameters[1].Value = 0;
			}
			parameters[2].Value = DateTime.Now;
			DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000F3E8 File Offset: 0x0000D5E8
		public void SetOnlineTime(string SeriaNo, decimal Times)
		{
			if (Times > 0m)
			{
				StringBuilder strSql = new StringBuilder();
				strSql.Append("UPDATE xy_classbrands SET OnlineTime = @OnlineTime ,IsOnline=1");
				strSql.Append(" where SeriaNo=@SeriaNo ");
				SqlParameter[] parameters = new SqlParameter[]
				{
					new SqlParameter("@SeriaNo", SqlDbType.NVarChar, 200),
					new SqlParameter("@OnlineTime", SqlDbType.Decimal, 12)
				};
				parameters[0].Value = SeriaNo;
				parameters[1].Value = Times;
				DbHelperSQL.ExecuteSql(strSql.ToString(), parameters, null);
			}
		}
	}
}
