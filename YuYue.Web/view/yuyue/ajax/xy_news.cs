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
	// Token: 0x02000014 RID: 20
	public class xy_news : AuthBaseHandler
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000AC9C File Offset: 0x00008E9C
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "新闻接口";
			string _ModuleName = "新闻-";
			string _action = context.Request.QueryString["action"];
			if (!(_action == "getNews"))
			{
				if (!(_action == "addNews"))
				{
					if (!(_action == "getModel"))
					{
						if (!(_action == "editNews"))
						{
							if (_action == "deleteNews")
							{
								result = this.deleteNews(context);
								result.name = "删除新闻信息";
							}
						}
						else
						{
							result = this.editNews(context);
							result.name = "编辑新闻信息";
						}
					}
					else
					{
						result = this.getModel(context);
						result.name = "获取新闻信息对象";
					}
				}
				else
				{
					result = this.addNews(context);
					result.name = "新增新闻信息";
				}
			}
			else
			{
				result = this.getNews(context);
				result.name = "获取新闻信息列表";
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000ADC8 File Offset: 0x00008FC8
		private DataResult getNews(HttpContext context)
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
				_strWhere.Append(" and  ColumnId = '" + base.ColumnId.ToString() + "'");
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and (Title like '%" + _name + "%') ");
				}
				int count;
				DataTable dt = new YuYue.BLL.face_lib().GetListPage(_limit, _page, "AddTime desc", out count, _strWhere.ToString(), "*", "xy_news").Tables[0];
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

		// Token: 0x060000A4 RID: 164 RVA: 0x0000AEE0 File Offset: 0x000090E0
		private DataResult addNews(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				this.modelNews = new YuYue.Model.xy_news();
				this.modelNews.Id = Guid.NewGuid();
				this.modelNews.Title = Utils.GetFormString("Title");
				this.modelNews.ImgUrl = Utils.GetFormString("ImgUrl");
				this.modelNews.CategoryId = 0;
				this.modelNews.Content = Utils.GetFormString("hidContent");
				if (!string.IsNullOrEmpty(Utils.GetFormString("ZhaiYao")))
				{
					this.modelNews.ZhaiYao = StringHelper.FilterIllegalWords(Utils.GetFormString("ZhaiYao"));
				}
				else if (StringHelper.FilterIllegalWords(Utils.GetFormString("hidContent")).Length > 125)
				{
					this.modelNews.ZhaiYao = StringHelper.DropHTML(Utils.GetFormString("hidContent")).Substring(0, 125);
				}
				else
				{
					this.modelNews.ZhaiYao = StringHelper.DropHTML(Utils.GetFormString("hidContent"));
				}
				this.modelNews.ColumnId = base.ColumnId;
				this.modelNews.ColumnPath = base.ColumnPath;
				this.modelNews.AddTime = DateTime.Now;
				this.modelNews.Author = base.UserId;
				this.modelNews.Sort = Utils.GetFormInt("Sort");
				if (this.bllNews.GetRecordCount(string.Concat(new string[]
				{
					"ColumnId='",
					base.ColumnId.ToString(),
					"' and Title='",
					this.modelNews.Title,
					"'"
				})) > 0)
				{
					result.code = 400;
					result.msg = "操作失败,新闻标题已存在！";
				}
				else if (!this.bllNews.Add(this.modelNews))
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

		// Token: 0x060000A5 RID: 165 RVA: 0x0000B120 File Offset: 0x00009320
		private DataResult getModel(HttpContext context)
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				Guid _id = new Guid(Utils.GetQueryString("Id"));
				result.data = this.bllNews.GetModel(_id);
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000B1A4 File Offset: 0x000093A4
		private DataResult editNews(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				Guid _id = new Guid(Utils.GetFormString("Id"));
				this.modelNews = this.bllNews.GetModel(_id);
				this.modelNews.Title = Utils.GetFormString("Title");
				this.modelNews.ImgUrl = Utils.GetFormString("ImgUrl");
				this.modelNews.CategoryId = 0;
				this.modelNews.Content = Utils.GetFormString("hidContent");
				if (!string.IsNullOrEmpty(Utils.GetFormString("ZhaiYao")))
				{
					this.modelNews.ZhaiYao = StringHelper.FilterIllegalWords(Utils.GetFormString("ZhaiYao"));
				}
				else if (StringHelper.FilterIllegalWords(Utils.GetFormString("hidContent")).Length > 125)
				{
					this.modelNews.ZhaiYao = StringHelper.DropHTML(Utils.GetFormString("hidContent")).Substring(0, 125);
				}
				else
				{
					this.modelNews.ZhaiYao = StringHelper.DropHTML(Utils.GetFormString("hidContent"));
				}
				this.modelNews.ColumnId = base.ColumnId;
				this.modelNews.ColumnPath = base.ColumnPath;
				this.modelNews.UpdateTime = new DateTime?(DateTime.Now);
				this.modelNews.UpdateUser = base.UserId;
				this.modelNews.Sort = Utils.GetFormInt("Sort");
				YuYue.BLL.xy_news xy_news = this.bllNews;
				string[] array = new string[7];
				array[0] = "Id!='";
				int num = 1;
				Guid guid = _id;
				array[num] = guid.ToString();
				array[2] = "' AND ColumnId='";
				array[3] = base.ColumnId.ToString();
				array[4] = "' and Title='";
				array[5] = this.modelNews.Title;
				array[6] = "'";
				if (xy_news.GetRecordCount(string.Concat(array)) > 0)
				{
					result.code = 400;
					result.msg = "操作失败,新闻名称已存在！";
				}
				else if (!this.bllNews.Update(this.modelNews))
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

		// Token: 0x060000A7 RID: 167 RVA: 0x0000B40C File Offset: 0x0000960C
		private DataResult deleteNews(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				string _id = Utils.GetFormString("id");
				if (!this.bllNews.Delete(new Guid(_id)))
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004873 File Offset: 0x00002A73
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000047 RID: 71
		private YuYue.Model.xy_news modelNews = new YuYue.Model.xy_news();

		// Token: 0x04000048 RID: 72
		private YuYue.BLL.xy_news bllNews = new YuYue.BLL.xy_news();
	}
}
