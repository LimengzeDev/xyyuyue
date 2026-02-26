using System;
using System.IO;
using System.Web;
using YuYue.Common;

namespace YuYue.Web.api
{
	// Token: 0x0200002A RID: 42
	public class UploadFile : AuthBaseHandler
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0001A4E4 File Offset: 0x000186E4
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "文件上传接口";
			string _ModuleName = "文件上传-";
			string _action = context.Request.QueryString["action"];
			if (_action == "TempFile")
			{
				result = this.TempFile();
				result.name = "上传临时文件";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0001A584 File Offset: 0x00018784
		private DataResult TempFile()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "文件上传成功";
			try
			{
				HttpPostedFile _file = HttpContext.Current.Request.Files["file"];
				if (_file != null)
				{
					string _fileExt = _file.FileName.Substring(_file.FileName.LastIndexOf(".") + 1);
					string _fileName = string.Format("{0}-{1}-{2}.{3}", new object[]
					{
						Utils.GetRamCode(),
						base.UserId,
						Utils.Number(3),
						_fileExt
					});
					string _fileType = CodeTable.FileType.files.ToString();
					if (_fileExt == "png" || _fileExt == "jpg" || _fileExt == "jpeg" || _fileExt == "gif")
					{
						_fileType = CodeTable.FileType.images.ToString();
					}
					else if (_fileExt == "mp4" || _fileExt == "flv")
					{
						_fileType = CodeTable.FileType.videos.ToString();
					}
					string _folder = string.Format("/tempfiles/{0}/{1}/{2}/", _fileType, base.ColumnId, DateTime.Now.ToString("yyyyMM"));
					string fullUpLoadPath = Utils.GetMapPath(_folder);
					string newFilePath = _folder + _fileName;
					if (!Directory.Exists(fullUpLoadPath))
					{
						Directory.CreateDirectory(fullUpLoadPath);
					}
					_file.SaveAs(fullUpLoadPath + _fileName);
					result.data = newFilePath;
				}
				else
				{
					result.code = 500;
					result.msg = "文件上传失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}
	}
}
