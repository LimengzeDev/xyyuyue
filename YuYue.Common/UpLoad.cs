using System;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace YuYue.Common
{
	// Token: 0x02000020 RID: 32
	public class UpLoad
	{
		// Token: 0x06000128 RID: 296 RVA: 0x0000BDEC File Offset: 0x00009FEC
		public UpLoad.UploadFileInfo UpLoadFile(HttpPostedFile postedFile, string filePath)
		{
			UpLoad.UploadFileInfo result;
			try
			{
				string OldFilePath = postedFile.FileName.Trim();
				if (OldFilePath == "")
				{
					throw new Exception("请选择要上传的文件！");
				}
				int FileSize = Utils.StrToInt(ConfigHelper.GetConfigString("FileSize"), 20) * 1024 * 1024;
				string configString = ConfigHelper.GetConfigString("FileType");
				string _serverFilePath = Utils.GetMapPath(filePath);
				Exception ex = this.InitUploadSaveDirectory(_serverFilePath);
				if (ex != null)
				{
					throw ex;
				}
				string fileName = Path.GetFileName(OldFilePath);
				string _fileType = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
				int _fileSize = postedFile.ContentLength;
				if (configString.IndexOf("|" + _fileType + "|") <= -1)
				{
					throw new Exception("上传文件格式错误");
				}
				if (_fileSize <= 0 || _fileSize > FileSize)
				{
					throw new Exception(string.Format("文件大小必须大于0且大于{0}Mb!", FileSize));
				}
				string _newfileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + _fileType;
				string _saveFile = Path.Combine(_serverFilePath, _newfileName);
				postedFile.SaveAs(_saveFile);
				string _dataFilePath = filePath + _newfileName;
				result = new UpLoad.UploadFileInfo
				{
					FileName = _newfileName,
					FileType = _fileType,
					FilePath = _dataFilePath
				};
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000BF4C File Offset: 0x0000A14C
		public UpLoad.UploadFileInfo UpLoadFileTemp(FileUpload file, string filePath)
		{
			UpLoad.UploadFileInfo result;
			try
			{
				string configString = ConfigHelper.GetConfigString("FileType");
				int FileSize = Utils.StrToInt(ConfigHelper.GetConfigString("FileSize"), 20) * 1024 * 1024;
				string fileName = Path.GetFileName(file.PostedFile.FileName.Trim());
				string _fileType = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
				int _fileSize = file.PostedFile.ContentLength;
				string _newfileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + _fileType;
				if (configString.IndexOf("|" + _fileType + "|") <= -1)
				{
					throw new Exception("上传文件格式错误");
				}
				if (_fileSize <= 0 || _fileSize > FileSize)
				{
					throw new Exception(string.Format("文件大小必须大于0且大于{0}Mb!", FileSize));
				}
				string _absolutePath = Utils.GetMapPath(filePath);
				Exception _exception = this.InitUploadSaveDirectory(_absolutePath);
				if (_exception != null)
				{
					throw _exception;
				}
				string _uploadFilePath = filePath + _newfileName;
				_absolutePath += _newfileName;
				file.PostedFile.SaveAs(_absolutePath);
				result = new UpLoad.UploadFileInfo
				{
					FileName = _newfileName,
					FileType = _fileType,
					FilePath = _uploadFilePath
				};
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000C090 File Offset: 0x0000A290
		public UpLoad.UploadFileInfo UpLoadFileTemp(HttpPostedFile file, string filePath)
		{
			UpLoad.UploadFileInfo result;
			try
			{
				string configString = ConfigHelper.GetConfigString("FileType");
				int FileSize = Utils.StrToInt(ConfigHelper.GetConfigString("FileSize"), 20) * 1024 * 1024;
				string fileName = Path.GetFileName(file.FileName.Trim());
				string _fileType = fileName.Substring(fileName.LastIndexOf(".")).ToLower();
				int _fileSize = file.ContentLength;
				string _newfileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + _fileType;
				if (configString.IndexOf("|" + _fileType + "|") <= -1)
				{
					throw new Exception("上传文件格式错误");
				}
				if (_fileSize <= 0 || _fileSize > FileSize)
				{
					throw new Exception(string.Format("文件大小必须大于0且大于{0}Mb!", FileSize));
				}
				string _absolutePath = Utils.GetMapPath(filePath);
				Exception _exception = this.InitUploadSaveDirectory(_absolutePath);
				if (_exception != null)
				{
					throw _exception;
				}
				string _uploadFilePath = filePath + _newfileName;
				_absolutePath += _newfileName;
				file.SaveAs(_absolutePath);
				result = new UpLoad.UploadFileInfo
				{
					FileName = _newfileName,
					FileType = _fileType,
					FilePath = _uploadFilePath
				};
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
		public static bool IsAllowedExtension(string filePath, string type)
		{
			FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
			BinaryReader reader = new BinaryReader(fs);
			string fileclass = "";
			try
			{
				for (int i = 0; i < 2; i++)
				{
					fileclass += reader.ReadByte().ToString();
				}
			}
			catch (Exception)
			{
				throw;
			}
			reader.Close();
			fs.Close();
			return fileclass == type;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000C238 File Offset: 0x0000A438
		public void DeleteFile(string filePath)
		{
			if (filePath != "")
			{
				filePath = Utils.GetMapPath(filePath);
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000C25D File Offset: 0x0000A45D
		private Exception InitUploadSaveDirectory(string NewPath)
		{
			if (NewPath == null)
			{
				throw new ArgumentNullException("NewPath不存在！");
			}
			if (!Directory.Exists(NewPath))
			{
				Directory.CreateDirectory(NewPath);
			}
			return null;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000C27D File Offset: 0x0000A47D
		private bool ThumbnailCallback()
		{
			return false;
		}

		// Token: 0x02000038 RID: 56
		public class UploadFileInfo
		{
			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600022F RID: 559 RVA: 0x00013B46 File Offset: 0x00011D46
			// (set) Token: 0x06000230 RID: 560 RVA: 0x00013B4E File Offset: 0x00011D4E
			public string FileName { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000231 RID: 561 RVA: 0x00013B57 File Offset: 0x00011D57
			// (set) Token: 0x06000232 RID: 562 RVA: 0x00013B5F File Offset: 0x00011D5F
			public string FileType { get; set; }

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000233 RID: 563 RVA: 0x00013B68 File Offset: 0x00011D68
			// (set) Token: 0x06000234 RID: 564 RVA: 0x00013B70 File Offset: 0x00011D70
			public string FilePath { get; set; }
		}
	}
}
