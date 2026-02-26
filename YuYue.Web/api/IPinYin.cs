using System;
using System.Web;
using YuYue.Common;

namespace YuYue.Web.api
{
	// Token: 0x02000021 RID: 33
	public class IPinYin : AuthBaseHandler
	{
		// Token: 0x06000139 RID: 313 RVA: 0x00016D08 File Offset: 0x00014F08
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			try
			{
				result.code = 200;
				result.msg = "成功";
				result.name = "文字转拼音接口";
				string _chars = Utils.GetQueryString("chars");
				int _first = Utils.GetQueryInt("first", 0);
				int _upper = Utils.GetQueryInt("upper", 0);
				if (_chars == "")
				{
					_chars = Utils.GetQueryString("c");
				}
				if (_first == 0)
				{
					_first = Utils.GetQueryInt("f", 0);
				}
				if (_upper == 0)
				{
					_upper = Utils.GetQueryInt("u", 0);
				}
				if (string.IsNullOrWhiteSpace(_chars))
				{
					result.data = "";
				}
				else
				{
					string _pinYin = PinYin.GetPinYin(_chars).ToLower();
					if (_first > 0)
					{
						_pinYin = PinYin.GetPinYinFirst(_chars).ToLower();
					}
					if (_upper > 0)
					{
						_pinYin = _pinYin.ToUpper();
					}
					result.data = _pinYin;
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "错误：" + ex.Message;
			}
			finally
			{
				base.WriteSysLog(result.name, result.msg, result.code);
				context.Response.Write(JsonHelper.SerializeObject(result));
			}
		}
	}
}
