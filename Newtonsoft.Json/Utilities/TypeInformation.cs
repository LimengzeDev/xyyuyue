using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000040 RID: 64
	internal class TypeInformation
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00011286 File Offset: 0x0000F486
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0001128E File Offset: 0x0000F48E
		public Type Type { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00011297 File Offset: 0x0000F497
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0001129F File Offset: 0x0000F49F
		public PrimitiveTypeCode TypeCode { get; set; }
	}
}
