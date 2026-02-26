using System;

namespace YuYue.Common
{
	// Token: 0x02000007 RID: 7
	public class DataConverter
	{
		// Token: 0x0600001D RID: 29 RVA: 0x000024A3 File Offset: 0x000006A3
		protected DataConverter()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000024AC File Offset: 0x000006AC
		public static bool CBoolean(string input)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(input))
			{
				return flag;
			}
			input = input.Trim();
			return string.Compare(input, "true", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(input, "yes", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(input, "1", StringComparison.OrdinalIgnoreCase) == 0 || flag;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000024FA File Offset: 0x000006FA
		public static DateTime CDate(object input)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CDate(input.ToString());
			}
			return DateTime.Now;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002520 File Offset: 0x00000720
		public static DateTime CDate(string input)
		{
			DateTime now;
			if (!DateTime.TryParse(input, out now))
			{
				now = DateTime.Now;
			}
			return now;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002540 File Offset: 0x00000740
		public static DateTime? CDate(string input, DateTime? outTime)
		{
			DateTime time;
			if (!DateTime.TryParse(input, out time))
			{
				return outTime;
			}
			return new DateTime?(time);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002560 File Offset: 0x00000760
		public static string CDateString(string input)
		{
			DateTime time;
			if (!DateTime.TryParse(input, out time))
			{
				return string.Empty;
			}
			return time.ToString("yyyy-MM-dd");
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002589 File Offset: 0x00000789
		public static decimal CDecimal(object input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002596 File Offset: 0x00000796
		public static decimal CDecimal(string input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000025A3 File Offset: 0x000007A3
		public static decimal CDecimal(object input, decimal defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CDecimal(input.ToString(), defaultValue);
			}
			return 0m;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000025C8 File Offset: 0x000007C8
		public static decimal CDecimal(string input, decimal defaultValue)
		{
			decimal num;
			if (!decimal.TryParse(input, out num))
			{
				num = defaultValue;
			}
			return num;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000025E2 File Offset: 0x000007E2
		public static double CDouble(object input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000025F3 File Offset: 0x000007F3
		public static double CDouble(string input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002604 File Offset: 0x00000804
		public static double CDouble(object input, double defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CDouble(input.ToString(), defaultValue);
			}
			return 0.0;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002630 File Offset: 0x00000830
		public static double CDouble(string input, double defaultValue)
		{
			double num;
			if (!double.TryParse(input, out num))
			{
				return defaultValue;
			}
			return num;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000264A File Offset: 0x0000084A
		public static int CLng(object input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002653 File Offset: 0x00000853
		public static int CLng(string input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000265C File Offset: 0x0000085C
		public static int CLng(object input, int defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CLng(input.ToString(), defaultValue);
			}
			return defaultValue;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002680 File Offset: 0x00000880
		public static int CLng(string input, int defaultValue)
		{
			int num;
			if (!int.TryParse(input, out num))
			{
				num = defaultValue;
			}
			return num;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000269A File Offset: 0x0000089A
		public static float CSingle(object input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000026A7 File Offset: 0x000008A7
		public static float CSingle(string input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000026B4 File Offset: 0x000008B4
		public static float CSingle(object input, float defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CSingle(input.ToString(), defaultValue);
			}
			return 0f;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000026DC File Offset: 0x000008DC
		public static float CSingle(string input, float defaultValue)
		{
			float num;
			if (!float.TryParse(input, out num))
			{
				num = defaultValue;
			}
			return num;
		}
	}
}
