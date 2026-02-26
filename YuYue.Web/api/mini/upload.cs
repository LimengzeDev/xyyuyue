using System;
using System.Drawing;
using System.IO;
using System.Web;
using YuYue.Common;

namespace YuYue.Web.api.mini
{
	// Token: 0x02000033 RID: 51
	public class upload : IHttpHandler
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x00024A9C File Offset: 0x00022C9C
		public void ProcessRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "feedback"))
			{
				if (!(_action == "UploadCommon"))
				{
					if (_action == "face")
					{
						result = this.face(context);
					}
				}
				else
				{
					result = this.UploadCommon(context);
				}
			}
			else
			{
				result = this.feedback(context);
			}
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00024B31 File Offset: 0x00022D31
		private DataResult face(HttpContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00024B38 File Offset: 0x00022D38
		private DataResult UploadCommon(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "获取成功";
			try
			{
				HttpPostedFile file = context.Request.Files["file"];
				int _ColumnId = Utils.GetQueryInt("columnId");
				int _width = Utils.GetQueryInt("width");
				Guid _userId = Utils.GetQueryGuid("userId");
				string _fileExt = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
				CodeTable.FileType _fileType = CodeTable.FileType.files;
				string text = _fileExt.ToLower();
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 1714084033U)
				{
					if (num <= 476447045U)
					{
						if (num != 334318229U)
						{
							if (num != 476447045U)
							{
								goto IL_1B2;
							}
							if (!(text == "avi"))
							{
								goto IL_1B2;
							}
						}
						else if (!(text == "wmv"))
						{
							goto IL_1B2;
						}
					}
					else if (num != 1571464456U)
					{
						if (num != 1714084033U)
						{
							goto IL_1B2;
						}
						if (!(text == "gif"))
						{
							goto IL_1B2;
						}
						goto IL_1AF;
					}
					else if (!(text == "rmvb"))
					{
						goto IL_1B2;
					}
				}
				else if (num <= 2641967556U)
				{
					if (num != 1748353692U)
					{
						if (num != 2641967556U)
						{
							goto IL_1B2;
						}
						if (!(text == "mp4"))
						{
							goto IL_1B2;
						}
					}
					else
					{
						if (!(text == "png"))
						{
							goto IL_1B2;
						}
						goto IL_1AF;
					}
				}
				else if (num != 3202323235U)
				{
					if (num != 3270600603U)
					{
						if (num != 3670499120U)
						{
							goto IL_1B2;
						}
						if (!(text == "jpg"))
						{
							goto IL_1B2;
						}
						goto IL_1AF;
					}
					else if (!(text == "flv"))
					{
						goto IL_1B2;
					}
				}
				else
				{
					if (!(text == "jpeg"))
					{
						goto IL_1B2;
					}
					goto IL_1AF;
				}
				_fileType = CodeTable.FileType.videos;
				goto IL_1B2;
				IL_1AF:
				_fileType = CodeTable.FileType.images;
				IL_1B2:
				string filePath = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					_fileType,
					_ColumnId,
					_userId,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				if (_fileType == CodeTable.FileType.images)
				{
					result = this.UploadPic(file, filePath, true, _width);
				}
				else
				{
					result = this.UploadPic(file, filePath, false, 0);
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00024B31 File Offset: 0x00022D31
		private DataResult feedback(HttpContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00024DB8 File Offset: 0x00022FB8
		private DataResult UploadPic(HttpPostedFile uploadfile, string filePath, bool createThumbnail, int width)
		{
			DataResultMore result = new DataResultMore();
			DataResult result2;
			try
			{
				string uploadPath = HttpContext.Current.Server.MapPath(filePath);
				if (!Directory.Exists(uploadPath))
				{
					Directory.CreateDirectory(uploadPath);
				}
				string _fileName = string.Concat(new string[]
				{
					DateTime.Now.Year.ToString(),
					DateTime.Now.Month.ToString(),
					DateTime.Now.Day.ToString(),
					DateTime.Now.Hour.ToString(),
					DateTime.Now.Minute.ToString(),
					DateTime.Now.Second.ToString(),
					DateTime.Now.Millisecond.ToString()
				});
				string _fileExt = uploadfile.FileName.Substring(uploadfile.FileName.LastIndexOf(".") + 1);
				string _outPath = filePath + _fileName + "." + _fileExt;
				string pathToCheck = uploadPath + _fileName + "." + _fileExt;
				string tempfileName = _fileName + "." + _fileExt;
				if (File.Exists(pathToCheck))
				{
					int counter = 2;
					while (File.Exists(pathToCheck))
					{
						tempfileName = string.Concat(new string[]
						{
							counter.ToString(),
							"_",
							_fileName,
							".",
							_fileExt
						});
						pathToCheck = uploadPath + tempfileName;
						counter++;
					}
					pathToCheck = uploadPath + tempfileName;
				}
				uploadfile.SaveAs(pathToCheck);
				if (createThumbnail)
				{
					string thumbName = uploadPath + "thumb_" + tempfileName;
					Image iSource = Image.FromFile(pathToCheck);
					int sW = iSource.Width;
					int sH = iSource.Height;
					int dWidth = 400;
					int dHeight = 225;
					if (width != 0)
					{
						dWidth = width;
						dHeight = width;
					}
					if (iSource.Width > dWidth || iSource.Height > dHeight)
					{
						double x = 0.0;
						if (Convert.ToDouble((double)dWidth / (double)iSource.Width) > x)
						{
							x = Convert.ToDouble((double)dWidth / (double)iSource.Width);
						}
						if (Convert.ToDouble((double)dHeight / (double)iSource.Height) > x)
						{
							x = Convert.ToDouble((double)dHeight / (double)iSource.Height);
						}
						dWidth = Convert.ToInt32((double)iSource.Width * x);
						dHeight = Convert.ToInt32((double)iSource.Height * x);
					}
					else
					{
						dWidth = iSource.Width;
						dHeight = iSource.Height;
					}
					Thumbnail.MakeThumbnailImage(pathToCheck, thumbName, dWidth, dHeight, "Cut");
					result.data1 = filePath + "thumb_" + tempfileName;
				}
				result.data = filePath + tempfileName;
				result.code = 200;
				result2 = result;
			}
			catch (Exception ex)
			{
				result.msg = ex.Message;
				result2 = result;
			}
			return result2;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
