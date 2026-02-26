using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace YuYue.Web
{
	// Token: 0x0200000E RID: 14
	public class HttpModule : IHttpModule
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000379A File Offset: 0x0000199A
		public void Init(HttpApplication context)
		{
			context.BeginRequest += this.ReUrl_BeginRequest;
			context.PreSendRequestHeaders += this.OnPreSendRequestHeaders;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000037C0 File Offset: 0x000019C0
		public void Dispose()
		{
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000037C4 File Offset: 0x000019C4
		private void ReUrl_BeginRequest(object sender, EventArgs e)
		{
			HttpContext context = ((HttpApplication)sender).Context;
			string _path = context.Request.Path;
			if (!_path.Contains("."))
			{
				foreach (string _dir in new List<string>
				{
					"/api/",
					"/view/yuyue/ajax/"
				})
				{
					Match i = Regex.Match(_path, _dir);
					if (i.Success)
					{
						string _action = _path.Split(new char[]
						{
							'/'
						}, StringSplitOptions.RemoveEmptyEntries).Last<string>();
						string _query = context.Request.Url.Query.TrimStart(new char[]
						{
							'?'
						});
						if (_query.IndexOf("action=", StringComparison.OrdinalIgnoreCase) > -1)
						{
							_action = "";
						}
						if (_action.StartsWith("I"))
						{
							_action = "";
						}
						if (string.IsNullOrEmpty(_action))
						{
							_path = _path.TrimEnd(new char[]
							{
								'/'
							}) + ".ashx";
						}
						else
						{
							_path = _path.Replace(_action, "").TrimEnd(new char[]
							{
								'/'
							}) + ".ashx";
							if (string.IsNullOrEmpty(_query))
							{
								_query = "action=" + _action;
							}
							else
							{
								_query = "action=" + _action + "&" + _query;
							}
						}
						context.RewritePath(_path, "", _query);
						break;
					}
				}
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000396C File Offset: 0x00001B6C
		private void OnPreSendRequestHeaders(object sender, EventArgs e)
		{
			HttpContext.Current.Response.Headers.Remove("Server");
			HttpContext.Current.Response.Headers.Remove("X-AspNet-Version");
			HttpContext.Current.Response.Headers.Remove("X-AspNetMvc-Version");
			HttpContext.Current.Response.Headers.Remove("X-Powered-By");
			HttpContext.Current.Response.Headers.Remove("X-Frame-Options");
		}
	}
}
