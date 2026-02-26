using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000046 RID: 70
	internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600049B RID: 1179
		object UnderlyingDictionary { get; }
	}
}
