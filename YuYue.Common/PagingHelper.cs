using System;
using System.Text;

namespace YuYue.Common
{
	// Token: 0x02000019 RID: 25
	public static class PagingHelper
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00006BAC File Offset: 0x00004DAC
		public static string CreatePagingSql(int _recordCount, int _pageSize, int _pageIndex, string _safeSql, string _orderField)
		{
			_pageSize = ((_pageSize == 0) ? _recordCount : _pageSize);
			int pageCount = (_recordCount + _pageSize - 1) / _pageSize;
			if (_pageIndex < 1)
			{
				_pageIndex = 1;
			}
			else if (_pageIndex > pageCount)
			{
				_pageIndex = pageCount;
			}
			StringBuilder newSafeSql = new StringBuilder();
			newSafeSql.AppendFormat("select row_number() over(order by {0}) as row_number,", _orderField);
			newSafeSql.Append(_safeSql.Substring(_safeSql.ToLower().IndexOf("select") + 6));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from (");
			stringBuilder.Append(newSafeSql.ToString());
			stringBuilder.Append(") as T");
			stringBuilder.AppendFormat(" where row_number between {0} and {1}", (_pageIndex - 1) * _pageSize + 1, _pageIndex * _pageSize);
			return stringBuilder.ToString();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006C5C File Offset: 0x00004E5C
		public static string CreateCountingSql(string _safeSql)
		{
			return string.Format(" select count(1) as RecordCount from ({0}) as T ", _safeSql);
		}
	}
}
