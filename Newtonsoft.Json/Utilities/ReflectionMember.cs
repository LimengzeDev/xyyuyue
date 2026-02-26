using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005F RID: 95
	internal class ReflectionMember
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00017DEA File Offset: 0x00015FEA
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00017DF2 File Offset: 0x00015FF2
		public Type MemberType { get; set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00017DFB File Offset: 0x00015FFB
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00017E03 File Offset: 0x00016003
		public Func<object, object> Getter { get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00017E0C File Offset: 0x0001600C
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00017E14 File Offset: 0x00016014
		public Action<object, object> Setter { get; set; }
	}
}
