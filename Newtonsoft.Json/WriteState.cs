using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000038 RID: 56
	public enum WriteState
	{
		// Token: 0x0400013E RID: 318
		Error,
		// Token: 0x0400013F RID: 319
		Closed,
		// Token: 0x04000140 RID: 320
		Object,
		// Token: 0x04000141 RID: 321
		Array,
		// Token: 0x04000142 RID: 322
		Constructor,
		// Token: 0x04000143 RID: 323
		Property,
		// Token: 0x04000144 RID: 324
		Start
	}
}
