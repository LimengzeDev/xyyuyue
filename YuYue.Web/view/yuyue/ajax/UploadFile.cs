using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using Newtonsoft.Json;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x0200000F RID: 15
	public class UploadFile : AuthBaseHandler
	{
		// Token: 0x06000072 RID: 114 RVA: 0x000039F8 File Offset: 0x00001BF8
		public override void AjaxRequest(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			context.Response.ContentType = "text/plain";
			context.Response.Charset = "utf-8";
			try
			{
				string type = context.Request["type"];
				string IsThumbnail = "0";
				if (type == "del")
				{
					string picurl = context.Request["picurl"];
					try
					{
						File.Delete(context.Server.MapPath(picurl));
						result.data = picurl;
						context.Response.Write(JsonConvert.SerializeObject(result));
						goto IL_DF6;
					}
					catch
					{
						result.code = 500;
						result.msg = "error";
						context.Response.Write(JsonConvert.SerializeObject(result));
						goto IL_DF6;
					}
				}
				HttpPostedFile file = context.Request.Files["file"];
				string _photoName = context.Request["photoName"];
				if (file != null)
				{
					DataTable dtUserInfos = null;
					if (type == "facelib")
					{
						dtUserInfos = new auth_userInfo().GetList(string.Concat(new string[]
						{
							"Cname='",
							file.FileName.Split(new char[]
							{
								'.'
							})[0].Trim(),
							"' OR IdNo='",
							file.FileName.Split(new char[]
							{
								'.'
							})[0].Trim(),
							"' "
						})).Tables[0];
					}
					string _fileExt = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
					string _folder;
					if (_fileExt == "png" || _fileExt == "jpg" || _fileExt == "jpeg" || _fileExt == "gif")
					{
						_folder = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.images,
							base.ColumnId,
							base.UserId,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
					}
					else if (_fileExt == "mp4" || _fileExt == "flv")
					{
						_folder = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.videos,
							base.ColumnId,
							base.UserId,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
					}
					else
					{
						_folder = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.files,
							base.ColumnId,
							base.UserId,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
					}
					if (type == "facelib")
					{
						_fileExt = "png";
						if (context.Request["action"].ToString() == "add")
						{
							if (dtUserInfos.Rows.Count == 0)
							{
								this._msg = this._msg + "<li>不存在用户：【" + file.FileName.Split(new char[]
								{
									'.'
								})[0].Trim() + "】</li>";
							}
							else if (dtUserInfos.Rows.Count > 1)
							{
								this._msg = string.Concat(new string[]
								{
									this._msg,
									"<li>用户【",
									file.FileName.Split(new char[]
									{
										'.'
									})[0].Trim(),
									"】存在 ",
									dtUserInfos.Rows.Count.ToString(),
									" 个,无法识别</li>"
								});
							}
							else
							{
								face_lib face_lib = this.bll_face_lib;
								string str = "UserId='";
								object obj = dtUserInfos.Rows[0]["Id"];
								if (face_lib.GetRecordCount(str + ((obj != null) ? obj.ToString() : null) + "'") > 0)
								{
									this._msg = this._msg + "<li>用户【" + file.FileName.Split(new char[]
									{
										'.'
									})[0].Trim() + "】存在人脸信息</li>";
								}
								else
								{
									_folder = string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, base.ColumnId);
								}
							}
						}
						else if (!string.IsNullOrEmpty(context.Request["userId"]))
						{
							_folder = string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, base.ColumnId);
						}
						if (!string.IsNullOrEmpty(this._msg))
						{
							result.code = 500;
							result.msg = this._msg;
							context.Response.Write(JsonConvert.SerializeObject(result));
							return;
						}
					}
					else if (type == "Program")
					{
						_folder = string.Format("/Program/{0}/{1}/", context.Request["Id"].ToString(), CodeTable.FileType.images);
					}
					string uploadPath = HttpContext.Current.Server.MapPath(_folder) + "\\";
					if (!Directory.Exists(uploadPath))
					{
						Directory.CreateDirectory(uploadPath);
					}
					string _fileName;
					if (string.IsNullOrEmpty(_photoName))
					{
						if (type == "facelib")
						{
							string _action = context.Request["action"];
							if (_action == "add")
							{
								_fileName = dtUserInfos.Rows[0]["Id"].ToString().ToLower();
							}
							else
							{
								string userid = context.Request["userId"];
								_fileName = userid.ToString().ToLower();
							}
						}
						else
						{
							_fileName = string.Concat(new string[]
							{
								DateTime.Now.Year.ToString(),
								DateTime.Now.Month.ToString(),
								DateTime.Now.Day.ToString(),
								DateTime.Now.Hour.ToString(),
								DateTime.Now.Minute.ToString(),
								DateTime.Now.Second.ToString(),
								DateTime.Now.Millisecond.ToString()
							});
						}
					}
					else
					{
						_fileName = _photoName;
					}
					string pathToCheck = uploadPath + _fileName + "." + _fileExt;
					string tempfileName = "";
					if (File.Exists(pathToCheck))
					{
						if (type == "facelib")
						{
							if (File.Exists(pathToCheck))
							{
								File.Delete(pathToCheck);
							}
						}
						else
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
					}
					if (type == "facelib")
					{
						string thumbFilePath = pathToCheck.Replace(Path.GetExtension(pathToCheck), "copy" + Path.GetExtension(pathToCheck));
						string thumbName = pathToCheck.Replace(Path.GetFileName(pathToCheck), "thumb_" + Path.GetFileName(pathToCheck));
						file.SaveAs(thumbFilePath);
						this.GetPicThumbnail(thumbFilePath, pathToCheck, 300, 300, 100);
						Thumbnail.MakeThumbnailImage(pathToCheck, thumbName, 150, 150, "Cut");
						if (File.Exists(thumbFilePath))
						{
							File.Delete(thumbFilePath);
						}
					}
					else
					{
						if (IsThumbnail == "1" && (_fileExt == "png" || _fileExt == "jpg" || _fileExt == "jpeg" || _fileExt == "gif"))
						{
							string thumbFilePath2 = pathToCheck.Replace(Path.GetExtension(pathToCheck), "copy" + Path.GetExtension(pathToCheck));
							string thumbName2 = pathToCheck.Replace(Path.GetFileName(pathToCheck), "thumb_" + Path.GetFileName(pathToCheck));
							file.SaveAs(thumbFilePath2);
							this.GetPicThumbnail(thumbFilePath2, pathToCheck, 740, 416, 100);
							Thumbnail.MakeThumbnailImage(pathToCheck, thumbName2, 400, 225, "Cut");
							if (File.Exists(thumbFilePath2))
							{
								File.Delete(thumbFilePath2);
							}
						}
						else if (file.ContentLength > 524288 && (_fileExt == "png" || _fileExt == "jpg" || _fileExt == "jpeg" || _fileExt == "gif") && type != "Program")
						{
							string thumbFilePath3 = pathToCheck.Replace(Path.GetExtension(pathToCheck), "copy" + Path.GetExtension(pathToCheck));
							file.SaveAs(thumbFilePath3);
							this.GetPicThumbnail(thumbFilePath3, pathToCheck, 1920, 1080, 40);
							if (File.Exists(thumbFilePath3))
							{
								File.Delete(thumbFilePath3);
							}
						}
						else
						{
							file.SaveAs(pathToCheck);
						}
						if (type == "Publicity" && (_fileExt == "png" || _fileExt == "jpg" || _fileExt == "jpeg" || _fileExt == "gif"))
						{
							Image iSource = Image.FromFile(pathToCheck);
							int imgWidth = iSource.Width;
							int imgHeight = iSource.Height;
							bool isdelete = false;
							iSource.Dispose();
							int i = this.getN(imgWidth, imgHeight);
							if (imgWidth > imgHeight)
							{
								double size = Math.Round(Convert.ToDouble(imgWidth / i) / Convert.ToDouble(imgHeight / i), 2);
								if (1.7 < size && size < 1.8)
								{
									this._msg = "H";
								}
								else
								{
									isdelete = true;
								}
							}
							else
							{
								double size2 = Math.Round(Convert.ToDouble(imgHeight / i) / Convert.ToDouble(imgWidth / i), 2);
								if (1.7 < size2 && size2 < 1.8)
								{
									this._msg = "V";
								}
								else
								{
									isdelete = true;
								}
							}
							if (isdelete)
							{
								result.code = 500;
								result.msg = file.FileName + "图片尺寸不符合要求,请重新上传！";
								context.Response.Write(JsonConvert.SerializeObject(result));
								if (File.Exists(pathToCheck))
								{
									File.Delete(pathToCheck);
									return;
								}
							}
						}
					}
					if (tempfileName.Equals(""))
					{
						string _outPath = uploadPath + _fileName + "." + _fileExt;
						string _fileUrl = "";
						if (_outPath.ToLower().LastIndexOf("\\userfiles") >= 0)
						{
							_fileUrl = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\userfiles"));
						}
						else if (_outPath.ToLower().LastIndexOf("\\temp") >= 0)
						{
							_fileUrl = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\temp"));
						}
						else if (_outPath.ToLower().LastIndexOf("\\upload") >= 0)
						{
							_fileUrl = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\upload"));
						}
						else if (_outPath.ToLower().LastIndexOf("\\program") >= 0)
						{
							_fileUrl = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\program"));
						}
						string _outUrl = _fileUrl.Replace("\\", "/");
						if (type == "Publicity")
						{
							result.data3 = this._msg;
						}
						result.data = _outUrl;
						result.msg = file.FileName.Split(new char[]
						{
							'.'
						})[0].Trim();
						result.data2 = _fileName;
						context.Response.Write(JsonConvert.SerializeObject(result));
					}
					else
					{
						string _outPath = uploadPath + tempfileName;
						string _fileUrl2 = "";
						if (_outPath.ToLower().LastIndexOf("\\userfiles") >= 0)
						{
							_fileUrl2 = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\userfiles"));
						}
						else if (_outPath.ToLower().LastIndexOf("\\temp") >= 0)
						{
							_fileUrl2 = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\temp"));
						}
						else if (_outPath.ToLower().LastIndexOf("\\upload") >= 0)
						{
							_fileUrl2 = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\upload"));
						}
						else if (_outPath.ToLower().LastIndexOf("\\program") >= 0)
						{
							_fileUrl2 = _outPath.Substring(_outPath.ToLower().LastIndexOf("\\program"));
						}
						string _outUrl = _fileUrl2.Replace("\\", "/");
						if (type == "Publicity")
						{
							result.data3 = this._msg;
						}
						result.data = _outUrl;
						result.msg = file.FileName.Split(new char[]
						{
							'.'
						})[0].Trim();
						result.data2 = _fileName;
						context.Response.Write(JsonConvert.SerializeObject(result));
					}
				}
				else
				{
					result.code = 500;
					context.Response.Write(JsonConvert.SerializeObject(result));
				}
				IL_DF6:;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = ex.Message;
				context.Response.Write(JsonConvert.SerializeObject(result));
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004860 File Offset: 0x00002A60
		public int getN(int w, int h)
		{
			if (w % h != 0)
			{
				return this.getN(h, w % h);
			}
			return h;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004878 File Offset: 0x00002A78
		public bool GetPicThumbnail(string sFile, string dFile, int dWidth, int dHeight, int flag)
		{
			Image iSource = Image.FromFile(sFile);
			ImageFormat tFormat = iSource.RawFormat;
			int sW = iSource.Width;
			int sH = iSource.Height;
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
			Size tem_size = new Size(iSource.Width, iSource.Height);
			if (tem_size.Height > dHeight || tem_size.Width > dWidth)
			{
				if (tem_size.Width * dHeight > tem_size.Height * dWidth)
				{
					sW = dWidth;
					sH = dWidth * tem_size.Height / tem_size.Width;
				}
				else
				{
					sH = dHeight;
					sW = tem_size.Width * dHeight / tem_size.Height;
				}
			}
			else
			{
				sW = tem_size.Width;
				sH = tem_size.Height;
			}
			Bitmap ob = new Bitmap(dWidth, dHeight);
			Graphics g = Graphics.FromImage(ob);
			g.Clear(Color.White);
			g.CompositingQuality = CompositingQuality.HighQuality;
			g.SmoothingMode = SmoothingMode.HighQuality;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.DrawImage(iSource, new Rectangle((dWidth - sW) / 2, (dHeight - sH) / 2, sW, sH), 0, 0, iSource.Width, iSource.Height, GraphicsUnit.Pixel);
			g.Dispose();
			EncoderParameters ep = new EncoderParameters();
			long[] qy = new long[]
			{
				(long)flag
			};
			EncoderParameter eParam = new EncoderParameter(Encoder.Quality, qy);
			ep.Param[0] = eParam;
			bool result;
			try
			{
				ImageCodecInfo[] arrayICI = ImageCodecInfo.GetImageEncoders();
				ImageCodecInfo jpegICIinfo = null;
				for (int x2 = 0; x2 < arrayICI.Length; x2++)
				{
					if (arrayICI[x2].FormatDescription.Equals("JPEG"))
					{
						jpegICIinfo = arrayICI[x2];
						break;
					}
				}
				if (jpegICIinfo != null)
				{
					ob.Save(dFile, jpegICIinfo, ep);
				}
				else
				{
					ob.Save(dFile, tFormat);
				}
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			finally
			{
				iSource.Dispose();
				ob.Dispose();
			}
			return result;
		}

		// Token: 0x04000038 RID: 56
		private face_lib bll_face_lib = new face_lib();

		// Token: 0x04000039 RID: 57
		private string _msg = "";
	}
}
