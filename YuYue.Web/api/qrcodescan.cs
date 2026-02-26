using System;
using System.Web;
using YuYue.BLL;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x02000025 RID: 37
	public class qrcodescan : IHttpHandler
	{
		// Token: 0x06000146 RID: 326 RVA: 0x00017500 File Offset: 0x00015700
		public void ProcessRequest(HttpContext context)
		{
			string _action = context.Request.QueryString["action"];
			if (_action == "ScanSuccess")
			{
				this.ScanSuccess(context);
				return;
			}
			if (_action == "GetScan")
			{
				this.GetScan(context);
				return;
			}
			if (_action == "ScanCheck")
			{
				this.ScanCheck(context);
				return;
			}
			if (!(_action == "ClearScan"))
			{
				return;
			}
			this.ClearScan(context);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00017578 File Offset: 0x00015778
		private void ScanSuccess(HttpContext context)
		{
			string code = "200";
			string msg = "扫码成功！";
			try
			{
				string _type = context.Request.Form["type"];
				Guid _user_id = new Guid(context.Request.Form["userid"]);
				Guid _sid = new Guid(context.Request.Form["sid"]);
				long _s_timeStamp = long.Parse(context.Request.Form["s_time"]);
				DateTime _s_time = DateTime.Parse(TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddMilliseconds((double)_s_timeStamp).ToString("yyyy-MM-dd HH:mm:ss.ffff"));
				if (this.bll_scan.ExistsCheck(_sid))
				{
					this.model_scan = this.bll_scan.GetModel(_sid);
					this.model_scan.s_time = new DateTime?(_s_time);
					if (!this.bll_scan.Update(this.model_scan))
					{
						code = "401";
						msg = "扫码失败，请重新扫码！";
					}
				}
				else if (!this.bll_scan.Exists(_sid))
				{
					this.model_scan.sid = _sid;
					this.model_scan.user_id = _user_id;
					this.model_scan.stype = _type;
					this.model_scan.isok = new int?(0);
					this.model_scan.s_time = new DateTime?(_s_time);
					this.model_scan.memo = "扫码登录 ";
					if (!this.bll_scan.Add(this.model_scan))
					{
						code = "402";
						msg = "扫码失败，请重新扫码！";
					}
				}
				else
				{
					code = "403";
					msg = "扫码失效，请重新扫码！";
				}
			}
			catch (Exception ex)
			{
				code = "403";
				msg = ex.Message + " 扫码失败，请重新扫码！";
			}
			finally
			{
				string str_return = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", code, msg);
				context.Response.Write(str_return);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00017794 File Offset: 0x00015994
		private void ScanCheck(HttpContext context)
		{
			string code = "200";
			string msg = "登录成功！";
			try
			{
				Guid _sid = new Guid(context.Request.Form["sid"]);
				DateTime _c_time = DateTime.Now;
				this.model_scan = this.bll_scan.GetModel(_sid);
				if (this.model_scan != null)
				{
					this.model_scan.c_time = new DateTime?(_c_time);
					this.model_scan.isok = new int?(1);
					this.model_scan.memo = context.Request.Form["memo"].Trim();
					if (!this.bll_scan.Update(this.model_scan))
					{
						code = "401";
						msg = "登录失败，请重新扫码！";
					}
				}
				else
				{
					code = "402";
					msg = "登录失败，请重新扫码！";
				}
			}
			catch (Exception ex)
			{
				code = "403";
				msg = ex.Message + " 登录失败，请重新扫码！";
			}
			finally
			{
				string str_return = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", code, msg);
				context.Response.Write(str_return);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000178BC File Offset: 0x00015ABC
		private void GetScan(HttpContext context)
		{
			string code = "200";
			string msg = "成功！";
			string memo = "";
			try
			{
				Guid _sid = new Guid(context.Request.QueryString["sid"]);
				this.model_scan = this.bll_scan.GetModel(_sid);
				if (this.model_scan != null)
				{
					int? isok = this.model_scan.isok;
					int num = 0;
					if (isok.GetValueOrDefault() == num & isok != null)
					{
						code = "201";
						msg = "扫码成功！";
						memo = this.model_scan.memo;
					}
					else
					{
						isok = this.model_scan.isok;
						num = 1;
						if (isok.GetValueOrDefault() == num & isok != null)
						{
							code = "202";
							msg = this.model_scan.user_id.ToString();
							memo = this.model_scan.memo;
						}
						else
						{
							code = "401";
							msg = "请扫码！";
						}
					}
				}
				else
				{
					code = "402";
					msg = "请扫码！";
				}
			}
			catch (Exception ex)
			{
				code = "403";
				msg = "请扫码！";
			}
			finally
			{
				string str_return = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"memo\":\"{2}\"}}", code, msg, memo);
				context.Response.Write(str_return);
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00017A14 File Offset: 0x00015C14
		private void ClearScan(HttpContext context)
		{
			string code = "200";
			string msg = "成功！";
			try
			{
				Guid _sid = new Guid(context.Request.Form["sid"]);
				if (this.bll_scan.Delete(_sid, 0))
				{
					code = "201";
					msg = "成功！";
				}
				else
				{
					code = "202";
					msg = "失败！";
				}
			}
			catch (Exception ex)
			{
				code = "403";
				msg = "失败！";
			}
			finally
			{
				string str_return = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", code, msg);
				context.Response.Write(str_return);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00004873 File Offset: 0x00002A73
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000060 RID: 96
		private YuYue.BLL.xy_scan bll_scan = new YuYue.BLL.xy_scan();

		// Token: 0x04000061 RID: 97
		private YuYue.Model.xy_scan model_scan = new YuYue.Model.xy_scan();
	}
}
