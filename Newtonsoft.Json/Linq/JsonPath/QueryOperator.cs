using System;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CC RID: 204
	internal enum QueryOperator
	{
		// Token: 0x040003B1 RID: 945
		None,
		// Token: 0x040003B2 RID: 946
		Equals,
		// Token: 0x040003B3 RID: 947
		NotEquals,
		// Token: 0x040003B4 RID: 948
		Exists,
		// Token: 0x040003B5 RID: 949
		LessThan,
		// Token: 0x040003B6 RID: 950
		LessThanOrEquals,
		// Token: 0x040003B7 RID: 951
		GreaterThan,
		// Token: 0x040003B8 RID: 952
		GreaterThanOrEquals,
		// Token: 0x040003B9 RID: 953
		And,
		// Token: 0x040003BA RID: 954
		Or,
		// Token: 0x040003BB RID: 955
		RegexEquals,
		// Token: 0x040003BC RID: 956
		StrictEquals,
		// Token: 0x040003BD RID: 957
		StrictNotEquals
	}
}
