using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B0 RID: 176
	public interface IJEnumerable<out T> : IEnumerable<!0>, IEnumerable where T : JToken
	{
		// Token: 0x170001B3 RID: 435
		IJEnumerable<JToken> this[object key]
		{
			get;
		}
	}
}
