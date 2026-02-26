using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003D RID: 61
	internal interface IWrappedCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600043C RID: 1084
		object UnderlyingCollection { get; }
	}
}
