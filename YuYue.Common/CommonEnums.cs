using System;

namespace YuYue.Common
{
	// Token: 0x02000004 RID: 4
	public class CommonEnums
	{
		// Token: 0x0600000E RID: 14 RVA: 0x0000225D File Offset: 0x0000045D
		public static string GetecbStatusCode(string Value)
		{
			return EnumDescription.GetDescription((CommonEnums.ecbStatusCode)Enum.Parse(typeof(CommonEnums.ecbStatusCode), Value));
		}

		// Token: 0x02000033 RID: 51
		public enum Status
		{
			// Token: 0x0400009A RID: 154
			[EnumDescription("正常")]
			Normal = 1,
			// Token: 0x0400009B RID: 155
			[EnumDescription("离职")]
			Dimission,
			// Token: 0x0400009C RID: 156
			[EnumDescription("休假")]
			Vacation
		}

		// Token: 0x02000034 RID: 52
		public enum ecbStatusCode
		{
			// Token: 0x0400009E RID: 158
			[EnumDescription("紧急通知")]
			Warning = 1,
			// Token: 0x0400009F RID: 159
			[EnumDescription("访客模式")]
			Welcome,
			// Token: 0x040000A0 RID: 160
			[EnumDescription("会议模式")]
			OffClass = 6,
			// Token: 0x040000A1 RID: 161
			[EnumDescription("宣传模式")]
			SchoolSpread,
			// Token: 0x040000A2 RID: 162
			[EnumDescription("离线")]
			OffLine = -1
		}
	}
}
