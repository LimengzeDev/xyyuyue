using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000011 RID: 17
	public class xy_face_lib : AuthBaseHandler
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00004CD8 File Offset: 0x00002ED8
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "人脸接口";
			string _ModuleName = "人脸-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getFaceLib"))
			{
				if (!(_action == "addFace"))
				{
					if (!(_action == "getModel"))
					{
						if (!(_action == "editFaceLib"))
						{
							if (_action == "deleteFaceLib")
							{
								result = this.deleteFaceLib();
								result.name = "删除人脸信息";
							}
						}
						else
						{
							result = this.editFaceLib(context);
							result.name = "编辑人脸信息";
						}
					}
					else
					{
						result = this.getModel();
						result.name = "获取人脸对象信息";
					}
				}
				else
				{
					result = this.addFace(context);
					result.name = "新增人脸信息";
				}
			}
			else
			{
				result = this.getFaceLib();
				result.name = "获取人脸信息";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004E00 File Offset: 0x00003000
		private DataResult getFaceLib()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name");
				StringBuilder _strWhere = new StringBuilder("1=1");
				_strWhere.Append(" and  T.ColumnId = '" + base.ColumnId.ToString() + "'");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(string.Concat(new string[]
					{
						" and (Cname like '%",
						_name,
						"%' OR IdNo like '%",
						_name,
						"%') "
					}));
				}
				int count;
				DataTable dt = this.bllFaceLib.GetListPage(_limit, _page, "b.LastEditDate desc,T.CName", out count, _strWhere.ToString(), "T.*,case ISNULL(b.status,99) when 99 then '未上传' when 0 then '已上传' when 1 then '下发失败' end faceStatus,c.DeptName ", "auth_userInfo T left join face_lib b on T.Id=b.UserId left join auth_dept c on t.DeptId=c.Id").Tables[0];
				result.data = dt;
				result.count = count;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004F34 File Offset: 0x00003134
		private DataResult addFace(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string userIds = Utils.GetFormString("hidUserIds");
				if (userIds != "")
				{
					userIds = userIds.Substring(0, userIds.Length - 1);
					long timeStamp = this.GetTimeStamp();
					string[] _userList = userIds.Split(new char[]
					{
						','
					});
					foreach (string userId in _userList)
					{
						int count = this.bllFaceLib.GetRecordCount("userId='" + userId + "'");
						if (count <= 0)
						{
							string status = "user";
							string srcFolder = string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, base.ColumnId);
							string destFolder = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, base.ColumnId, status);
							if (!Directory.Exists(HttpContext.Current.Server.MapPath(srcFolder)))
							{
								Directory.CreateDirectory(HttpContext.Current.Server.MapPath(srcFolder));
							}
							if (!Directory.Exists(HttpContext.Current.Server.MapPath(destFolder)))
							{
								Directory.CreateDirectory(HttpContext.Current.Server.MapPath(destFolder));
							}
							string OrignFile = HttpContext.Current.Server.MapPath(srcFolder) + "\\" + userId.ToLower() + ".png";
							string NewFile = HttpContext.Current.Server.MapPath(destFolder) + "\\" + userId.ToLower() + ".png";
							if (File.Exists(OrignFile))
							{
								if (File.Exists(NewFile))
								{
									File.Delete(NewFile);
								}
								File.Move(OrignFile, NewFile);
							}
							OrignFile = HttpContext.Current.Server.MapPath(srcFolder) + "\\thumb_" + userId.ToLower() + ".png";
							NewFile = HttpContext.Current.Server.MapPath(destFolder) + "\\thumb_" + userId.ToLower() + ".png";
							if (File.Exists(OrignFile))
							{
								if (File.Exists(NewFile))
								{
									File.Delete(NewFile);
								}
								File.Move(OrignFile, NewFile);
							}
							string PicPath = destFolder + userId.ToLower() + ".png";
							string Photo = destFolder + "thumb_" + userId.ToLower() + ".png";
							this.model_face_lib = new YuYue.Model.face_lib();
							this.model_face_lib.UserId = new Guid(userId);
							this.model_face_lib.ColumnId = new int?(base.ColumnId);
							this.model_face_lib.ColumnPath = base.ColumnPath;
							this.model_face_lib.PicPath = string.Concat(new string[]
							{
								context.Request.Url.Scheme,
								"://",
								context.Request.Url.Authority,
								"/",
								PicPath
							});
							this.model_face_lib.CreateDate = new DateTime?(DateTime.Now);
							this.model_face_lib.LastEditDate = new DateTime?(DateTime.Now);
							this.model_face_lib.timestamp = new long?(timeStamp);
							this.model_face_lib.status = new int?(0);
							this.bllFaceLib.Add(this.model_face_lib);
						}
					}
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000052E8 File Offset: 0x000034E8
		private DataResult getModel()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				YuYue.Model.auth_userInfo modelUserInfo = this.bllUserInfo.GetModel(_id);
				if (modelUserInfo != null)
				{
					this.model_face_lib = this.bllFaceLib.GetModel(_id);
					if (this.model_face_lib != null)
					{
						modelUserInfo.Avatar = this.model_face_lib.PicPath;
					}
				}
				result.data = modelUserInfo;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000539C File Offset: 0x0000359C
		private DataResult editFaceLib(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				long timeStamp = this.GetTimeStamp();
				string status = "user";
				string userId = _id.ToString();
				string srcFolder = string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, base.ColumnId);
				string destFolder = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, base.ColumnId, status);
				if (!Directory.Exists(HttpContext.Current.Server.MapPath(srcFolder)))
				{
					Directory.CreateDirectory(HttpContext.Current.Server.MapPath(srcFolder));
				}
				if (!Directory.Exists(HttpContext.Current.Server.MapPath(destFolder)))
				{
					Directory.CreateDirectory(HttpContext.Current.Server.MapPath(destFolder));
				}
				string OrignFile = HttpContext.Current.Server.MapPath(srcFolder) + "\\" + userId.ToLower() + ".png";
				string NewFile = HttpContext.Current.Server.MapPath(destFolder) + "\\" + userId.ToLower() + ".png";
				if (File.Exists(OrignFile))
				{
					if (File.Exists(NewFile))
					{
						File.Delete(NewFile);
					}
					File.Move(OrignFile, NewFile);
				}
				OrignFile = HttpContext.Current.Server.MapPath(srcFolder) + "\\thumb_" + userId.ToLower() + ".png";
				NewFile = HttpContext.Current.Server.MapPath(destFolder) + "\\thumb_" + userId.ToLower() + ".png";
				if (File.Exists(OrignFile))
				{
					if (File.Exists(NewFile))
					{
						File.Delete(NewFile);
					}
					File.Move(OrignFile, NewFile);
				}
				string PicPath = destFolder + userId.ToLower() + ".png";
				string Photo = destFolder + "thumb_" + userId.ToLower() + ".png";
				int count = this.bllFaceLib.GetRecordCount("userId='" + userId + "'");
				if (count <= 0)
				{
					this.model_face_lib = new YuYue.Model.face_lib();
					this.model_face_lib.UserId = new Guid(userId);
					this.model_face_lib.ColumnId = new int?(base.ColumnId);
					this.model_face_lib.ColumnPath = base.ColumnPath;
					this.model_face_lib.PicPath = string.Concat(new string[]
					{
						context.Request.Url.Scheme,
						"://",
						context.Request.Url.Authority,
						"/",
						PicPath
					});
					this.model_face_lib.CreateDate = new DateTime?(DateTime.Now);
					this.model_face_lib.LastEditDate = new DateTime?(DateTime.Now);
					this.model_face_lib.timestamp = new long?(timeStamp);
					this.model_face_lib.status = new int?(0);
					if (!this.bllFaceLib.Add(this.model_face_lib))
					{
						result.code = 500;
						result.msg = "操作失败";
					}
				}
				else
				{
					this.model_face_lib = this.bllFaceLib.GetModel(new Guid(userId));
					this.model_face_lib.PicPath = string.Concat(new string[]
					{
						context.Request.Url.Scheme,
						"://",
						context.Request.Url.Authority,
						"/",
						PicPath
					});
					this.model_face_lib.LastEditDate = new DateTime?(DateTime.Now);
					this.model_face_lib.timestamp = new long?(timeStamp);
					this.model_face_lib.status = new int?(0);
					if (this.bllFaceLib.Update(this.model_face_lib))
					{
						YuYue.Model.auth_userInfo modelUserInfo = this.bllUserInfo.GetModel(new Guid(userId));
						if (modelUserInfo != null)
						{
							modelUserInfo.Avatar = Photo;
							this.bllUserInfo.Update(modelUserInfo);
						}
					}
					else
					{
						result.code = 500;
						result.msg = "操作失败";
					}
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005828 File Offset: 0x00003A28
		private DataResult deleteFaceLib()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				string _msg = "";
				DataTable dtFace = this.bllFaceLib.GetList("UserId in (" + _ids + ") ").Tables[0];
				foreach (object obj in dtFace.Rows)
				{
					DataRow item = (DataRow)obj;
					string PicPath = "/userfiles" + item["PicPath"].ToString().Split(new string[]
					{
						"/userfiles"
					}, StringSplitOptions.None)[1];
					PicPath = HttpContext.Current.Server.MapPath(PicPath);
					if (File.Exists(PicPath))
					{
						File.Delete(PicPath);
					}
					if (this.bllFaceLib.Delete(new Guid(item["UserId"].ToString())))
					{
						YuYue.Model.auth_userInfo modelUserInfo = this.bllUserInfo.GetModel(new Guid(item["UserId"].ToString()));
						if (modelUserInfo != null)
						{
							new YuYue.BLL.face_delete_log().Add(base.ColumnId, new Guid(item["UserId"].ToString()), modelUserInfo.Cname, 3);
							_msg = _msg + "【" + modelUserInfo.Cname + "】人脸数据删除成功！！<br/>";
						}
					}
				}
				result.msg = _msg;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00005A18 File Offset: 0x00003C18
		public long GetTimeStamp()
		{
			DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
			return (long)(DateTime.Now - startTime).TotalSeconds;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400003A RID: 58
		private YuYue.BLL.auth_userInfo bllUserInfo = new YuYue.BLL.auth_userInfo();

		// Token: 0x0400003B RID: 59
		private YuYue.BLL.face_lib bllFaceLib = new YuYue.BLL.face_lib();

		// Token: 0x0400003C RID: 60
		private YuYue.Model.face_lib model_face_lib = new YuYue.Model.face_lib();
	}
}
