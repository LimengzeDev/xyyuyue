using System;
using System.Data;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;
using YuYue.Web.api;

namespace YuYue.Web.view.yuyue.ajax
{
	// Token: 0x02000017 RID: 23
	public class xy_version : AuthBaseHandler
	{
		// Token: 0x060000BB RID: 187 RVA: 0x0000CFA4 File Offset: 0x0000B1A4
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "";
			result.name = "";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "GetList"))
			{
				if (!(_action == "GetModel"))
				{
					if (!(_action == "Add"))
					{
						if (!(_action == "Edit"))
						{
							if (_action == "Delete")
							{
								result = this.Delete(context);
								result.name = "版本更新-删除";
							}
						}
						else
						{
							result = this.Edit(context);
							result.name = "版本更新-编辑";
						}
					}
					else
					{
						result = this.Add(context);
						result.name = "版本更新-新增";
					}
				}
				else
				{
					result = this.GetModel(context);
					result.name = "版本更新-获取详细信息";
				}
			}
			else
			{
				result = this.GetList(context);
				result.name = "版本更新-获取列表";
			}
			base.WriteSysLog(result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
		private DataResult GetList(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _search = Utils.GetQueryString("search");
				StringBuilder _strWhere = new StringBuilder(" 1=1 ");
				_strWhere = new StringBuilder(" ColumnPath=" + base.ColumnPath);
				if (!string.IsNullOrEmpty(_search))
				{
					_strWhere.Append(" and note like '%" + _search + "%'");
				}
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "version desc", out count, _strWhere.ToString(), "*", "xy_app_version").Tables[0];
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

		// Token: 0x060000BD RID: 189 RVA: 0x0000D1CC File Offset: 0x0000B3CC
		private DataResult Add(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _note = Utils.GetFormString("note");
				_note = _note.Replace(" ", "&nbsp;");
				_note = _note.Replace("\r\n", "<br/>");
				_note = _note.Replace("\n", "<br/>");
				string _client = Utils.GetFormString("client");
				string _appid = Utils.GetFormString("appid");
				DataTable dtUpdate = this.bll_Version.GetList(string.Format("ColumnPath='{0}' and client='{1}' and appid='{2}'", base.ColumnPath, _client, _appid)).Tables[0];
				if (dtUpdate.Rows.Count > 0)
				{
					this.model_Version = this.bll_Version.DataRowToModel(dtUpdate.Rows[0]);
				}
				else
				{
					this.model_Version = new YuYue.Model.xy_app_version();
				}
				this.model_Version.note = _note;
				this.model_Version.url = Utils.GetFormString("url");
				this.model_Version.version = Utils.GetFormString("version");
				this.model_Version.title = Utils.GetFormString("title");
				this.model_Version.client = _client;
				this.model_Version.appid = _appid;
				this.model_Version.releaseTime = new DateTime?(DateTime.Now);
				this.model_Version.ColumnPath = base.ColumnPath;
				if (dtUpdate.Rows.Count > 0)
				{
					if (!this.bll_Version.Update(this.model_Version))
					{
						result.code = 400;
						result.msg = "操作失败";
					}
				}
				else if (!this.bll_Version.Add(this.model_Version))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		private DataResult GetModel(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("id"));
				result.data = this.bll_Version.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000D464 File Offset: 0x0000B664
		private DataResult Edit(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("id"));
				string _note = Utils.GetFormString("note");
				_note = _note.Replace(" ", "&nbsp;");
				_note = _note.Replace("\r\n", "<br/>");
				_note = _note.Replace("\n", "<br/>");
				string _client = Utils.GetFormString("client");
				string _appid = Utils.GetFormString("appid");
				this.model_Version = this.bll_Version.GetModel(_id);
				if (this.model_Version != null)
				{
					this.model_Version.note = _note;
					this.model_Version.url = Utils.GetFormString("url");
					this.model_Version.version = Utils.GetFormString("version");
					this.model_Version.title = Utils.GetFormString("title");
					this.model_Version.client = _client;
					this.model_Version.appid = _appid;
					this.model_Version.releaseTime = new DateTime?(DateTime.Now);
					this.model_Version.ColumnPath = base.ColumnPath;
					if (!this.bll_Version.Update(this.model_Version))
					{
						result.code = 400;
						result.msg = "操作失败";
					}
				}
				else
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000D620 File Offset: 0x0000B820
		private DataResult Delete(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _ids = Utils.GetFormString("ids");
				if (!this.bll_Version.DeleteList(_ids))
				{
					result.code = 400;
					result.msg = "操作失败";
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000055 RID: 85
		private YuYue.Model.xy_app_version model_Version = new YuYue.Model.xy_app_version();

		// Token: 0x04000056 RID: 86
		private YuYue.BLL.xy_app_version bll_Version = new YuYue.BLL.xy_app_version();
	}
}
