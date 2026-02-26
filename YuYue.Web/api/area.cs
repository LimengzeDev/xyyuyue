using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using YuYue.BLL;
using YuYue.Common;
using YuYue.Model;

namespace YuYue.Web.api
{
	// Token: 0x02000019 RID: 25
	public class area : AuthBaseHandler
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x0000EE18 File Offset: 0x0000D018
		public override void AjaxRequest(HttpContext context)
		{
			DataResult result = new DataResult();
			result.code = 500;
			result.msg = "接口调用错误！";
			result.name = "区域管理接口";
			string _ModuleName = "区域管理-";
			if (base.UserInfo.MinRoleType > 1)
			{
				result.code = 403;
				result.msg = "没有超级管理员权限！";
			}
			else
			{
				string _action = context.Request.QueryString["action"];
				if (!(_action == "GetItem"))
				{
					if (!(_action == "GetList"))
					{
						if (!(_action == "GetListChild"))
						{
							if (!(_action == "generate"))
							{
								if (!(_action == "GetAreaTree"))
								{
									if (_action == "GetAreaSelect")
									{
										result = this.GetAreaSelect();
										result.name = "获取区域下拉联动数据";
									}
								}
								else
								{
									result = this.GetAreaTree();
									result.name = "获取区域树";
								}
							}
							else
							{
								result = this.generate();
								result.name = "生成JS文件";
							}
						}
						else
						{
							result = this.GetListChild();
							result.name = "获取子列表";
						}
					}
					else
					{
						result = this.GetList();
						result.name = "获取列表";
					}
				}
				else
				{
					result = this.GetItem();
					result.name = "获取详细信息";
				}
			}
			base.WriteSysLog(_ModuleName + result.name, result.msg, result.code);
			context.Response.Write(JsonHelper.SerializeObject(result));
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000EF88 File Offset: 0x0000D188
		private DataResult GetItem()
		{
			DataResultMore result = new DataResultMore();
			result.code = 200;
			result.msg = "";
			try
			{
				int _id = Utils.GetQueryInt("id");
				int _pid = Utils.GetQueryInt("pid", 0);
				string _pname = "顶级节点";
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				if (_pid != 0)
				{
					_pname = bll.GetModel(_pid).MergerName;
				}
				result.data = bll.GetModel(_id);
				result.data1 = _pname;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000F034 File Offset: 0x0000D234
		private DataResult GetList()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _page = Utils.GetQueryInt("page");
				int _limit = Utils.GetQueryInt("limit");
				string _name = Utils.GetQueryString("name").Trim();
				int _ParentId = Utils.GetQueryInt("ParentId", 0);
				int _IsSearch = Utils.GetQueryInt("IsSearch", 0);
				StringBuilder _strWhere = new StringBuilder(" 1=1 ");
				if (_IsSearch == 0)
				{
					_strWhere.Append(string.Format(" and ParentId={0} ", _ParentId));
				}
				if (!string.IsNullOrEmpty(_name))
				{
					_strWhere.Append(" and (name like N'%" + _name + "%') ");
				}
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				DataSet ds = bll.GetListPage(_limit, _page, "SortId,AreaId", _strWhere.ToString(), "  AreaId as id, parentId, name,MergerName,AreaPath,AreaDepth,SortId,case when AreaDepth=3  then 0 else 1 end as isParent ", "sys_area");
				result.data = ds.Tables[0];
				result.count = (int)ds.Tables[1].Rows[0][0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000F184 File Offset: 0x0000D384
		private DataResult GetListChild()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				int _ParentId = Utils.GetQueryInt("ParentId", 0);
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				DataSet ds = bll.GetListChild(_ParentId, "");
				result.data = ds.Tables[0];
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000F218 File Offset: 0x0000D418
		private DataResult Add()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				YuYue.Model.sys_area model = new YuYue.Model.sys_area();
				YuYue.Model.sys_area modelParent = new YuYue.Model.sys_area();
				int _ParentId = Utils.GetFormInt("ParentId", 0);
				int _maxId = bll.GetMaxAreaId();
				model.AreaId = _maxId + 1;
				model.ParentId = _ParentId;
				model.AreaPath = model.AreaId.ToString();
				model.AreaDepth = 1;
				model.ParentCode = "100000";
				model.Name = Utils.GetFormString("Name");
				model.MergerName = model.Name;
				model.ShortName = ((model.Name.Length > 2) ? model.Name.Substring(0, model.Name.Length - 1) : model.Name);
				model.MergerShortName = model.ShortName;
				if (_ParentId > 0)
				{
					modelParent = bll.GetModel(_ParentId);
					model.AreaPath = string.Format("{0}|{1}", modelParent.AreaPath, model.AreaId);
					model.AreaDepth = modelParent.AreaDepth + 1;
					model.ParentCode = modelParent.Code;
					model.MergerName = modelParent.MergerName + "," + model.Name;
					model.MergerShortName = modelParent.MergerShortName + "," + model.ShortName;
				}
				model.LevelType = model.AreaDepth;
				string _pinyinFirst = PinYin.GetPinYinFirst(model.Name);
				model.FirstChar = _pinyinFirst.Substring(0, 1);
				model.Jianpin = _pinyinFirst;
				model.Pinyin = PinYin.GetPinYin(model.Name);
				model.Code = Utils.GetFormString("Code");
				model.Remarks = Utils.GetFormString("Remarks");
				model.ZipCode = Utils.GetFormString("ZipCode");
				model.SortId = bll.GetMaxSortId() + 1;
				if (!bll.Add(model))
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

		// Token: 0x060000D8 RID: 216 RVA: 0x0000F464 File Offset: 0x0000D664
		private DataResult Edit()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("AreaId");
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				YuYue.Model.sys_area model = bll.GetModel(_id);
				YuYue.Model.sys_area modelParent = bll.GetModel(model.ParentId);
				model.Name = Utils.GetFormString("Name");
				model.MergerName = model.Name;
				model.ShortName = ((model.Name.Length > 2) ? model.Name.Substring(0, model.Name.Length - 1) : model.Name);
				model.MergerShortName = model.ShortName;
				if (model.ParentId > 0)
				{
					modelParent = bll.GetModel(model.ParentId);
					model.MergerName = modelParent.MergerName + "," + model.Name;
					model.MergerShortName = modelParent.MergerShortName + "," + model.ShortName;
				}
				model.LevelType = model.AreaDepth;
				string _pinyinFirst = PinYin.GetPinYinFirst(model.Name);
				model.FirstChar = _pinyinFirst.Substring(0, 1);
				model.Jianpin = _pinyinFirst;
				model.Pinyin = PinYin.GetPinYin(model.Name);
				model.Code = Utils.GetFormString("Code");
				model.Remarks = Utils.GetFormString("Remarks");
				model.ZipCode = Utils.GetFormString("ZipCode");
				model.SortId = Utils.GetFormInt("SortId");
				if (!bll.Update(model))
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

		// Token: 0x060000D9 RID: 217 RVA: 0x0000F648 File Offset: 0x0000D848
		private DataResult Remove()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				int _id = Utils.GetFormInt("id");
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				int _count = bll.GetRecordCount(string.Format("ParentId={0}", _id));
				if (_count > 0)
				{
					result.code = 400;
					result.msg = "存在子节点，请先清空子节点！！";
				}
				else if (!bll.DeleteProcedure(_id))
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

		// Token: 0x060000DA RID: 218 RVA: 0x0000F710 File Offset: 0x0000D910
		private DataResult generate()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				result = this.GetAreaSelect();
				StringBuilder _str = new StringBuilder();
				_str.AppendLine("layui.define(function (exports) {");
				_str.AppendLine("    var ChineseDistricts = " + JsonHelper.SerializeObject(result.data));
				_str.AppendLine("    exports(\"AreaData\", ChineseDistricts);");
				_str.Append("});");
				result.data = _str;
				string _filePath = Utils.GetMapPath("/component/pear/module/AreaData.js");
				using (FileStream fs = new FileStream(_filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
				{
					byte[] info = Encoding.UTF8.GetBytes(result.data.ToString());
					fs.Write(info, 0, info.Length);
					fs.Close();
				}
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000F820 File Offset: 0x0000DA20
		private DataResult GetAreaTree()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "";
			try
			{
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				object obj = bll.GetAreaTree("0");
				result.data = obj;
			}
			catch (Exception ex)
			{
				result.code = 500;
				result.msg = "发生错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000F89C File Offset: 0x0000DA9C
		private DataResult GetAreaSelect()
		{
			DataResult result = new DataResult();
			result.code = 200;
			result.msg = "操作成功";
			try
			{
				YuYue.BLL.sys_area bll = new YuYue.BLL.sys_area();
				DataSet ds = bll.GetList("");
				var list = from p in bll.DataTableToList(ds.Tables[0])
				select new
				{
					code = p.AreaId,
					address = p.Name,
					ParentId = p.ParentId,
					LevelType = p.LevelType,
					Jianpin = p.Jianpin,
					FirstChar = p.FirstChar
				};
				Dictionary<string, object> dicts = new Dictionary<string, object>();
				var objProvinces = from t in list
				where t.LevelType.Equals(1)
				select t;
				Dictionary<string, object> provinces = new Dictionary<string, object>();
				provinces.Add("A-G", (from t in objProvinces
				where "ABCDEFG".Contains(t.FirstChar)
				select t).ToList());
				provinces.Add("H-K", (from t in objProvinces
				where "HIJK".Contains(t.FirstChar)
				select t).ToList());
				provinces.Add("L-S", (from t in objProvinces
				where "LMNOPQRS".Contains(t.FirstChar)
				select t).ToList());
				provinces.Add("T-Z", (from t in objProvinces
				where "TUVWXYZ".Contains(t.FirstChar)
				select t).ToList());
				dicts.Add("86", provinces);
				using (var enumerator = objProvinces.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						<>f__AnonymousType0<int, string, int, int, string, string> province = enumerator.Current;
						var objCitys = from t in list
						where t.LevelType.Equals(2) && t.ParentId.Equals(province.code)
						select t;
						Dictionary<string, string> citys = new Dictionary<string, string>();
						using (var enumerator2 = objCitys.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								<>f__AnonymousType0<int, string, int, int, string, string> city = enumerator2.Current;
								citys.Add(city.code.ToString(), city.address);
								var objDistricts = from t in list
								where t.LevelType.Equals(3) && t.ParentId.Equals(city.code)
								select t;
								Dictionary<string, string> districts = new Dictionary<string, string>();
								foreach (var district in objDistricts)
								{
									districts.Add(district.code.ToString(), district.address);
								}
								dicts.Add(city.code.ToString(), districts);
							}
						}
						dicts.Add(province.code.ToString(), citys);
					}
				}
				result.data = dicts;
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
