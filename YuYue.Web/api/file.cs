using System;
using System.Web;
using YuYue.Common;

namespace YuYue.Web.api
{
	// Token: 0x02000020 RID: 32
	public class file : AuthBaseHandler
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00016B28 File Offset: 0x00014D28
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "文件上传";
			string _ModuleName = "文件上传-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "Base64File") && !(_action == "BlobFile") && !(_action == "WebFile") && !(_action == "EditorFile") && !(_action == "ManagerFile") && _action == "UpLoadFile")
			{
				result = this.UpLoadFile(context);
				result.name = "普通上传";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00016C08 File Offset: 0x00014E08
		private DataResult UpLoadFile(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				string _delfile = Utils.GetString("DelFilePath");
				HttpPostedFile _upfile = context.Request.Files["file"];
				if (_upfile == null)
				{
					result.code = 400;
					result.msg = "请选择要上传文件";
				}
				else
				{
					UpLoad upFiles = new UpLoad();
					string _filePath = CodeTable.GetDirectory(base.ColumnId, base.UserInfo.UserName);
					object res = upFiles.UpLoadFile(_upfile, _filePath);
					result.data = res;
					if (!string.IsNullOrEmpty(_delfile) && _delfile.IndexOf("../") == -1 && _delfile.ToLower().StartsWith("/"))
					{
						upFiles.DeleteFile(_delfile);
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
	}
}
