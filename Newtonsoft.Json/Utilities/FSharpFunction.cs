using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000052 RID: 82
	internal class FSharpFunction
	{
		// Token: 0x06000515 RID: 1301 RVA: 0x000165B9 File Offset: 0x000147B9
		public FSharpFunction(object instance, MethodCall<object, object> invoker)
		{
			this._instance = instance;
			this._invoker = invoker;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x000165CF File Offset: 0x000147CF
		public object Invoke(params object[] args)
		{
			return this._invoker(this._instance, args);
		}

		// Token: 0x040001C5 RID: 453
		private readonly object _instance;

		// Token: 0x040001C6 RID: 454
		private readonly MethodCall<object, object> _invoker;
	}
}
