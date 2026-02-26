using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000AB RID: 171
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x0600094A RID: 2378 RVA: 0x00027C5B File Offset: 0x00025E5B
		internal ValidationEventArgs(JsonSchemaException ex)
		{
			ValidationUtils.ArgumentNotNull(ex, "ex");
			this._ex = ex;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00027C75 File Offset: 0x00025E75
		public JsonSchemaException Exception
		{
			get
			{
				return this._ex;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00027C7D File Offset: 0x00025E7D
		public string Path
		{
			get
			{
				return this._ex.Path;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00027C8A File Offset: 0x00025E8A
		public string Message
		{
			get
			{
				return this._ex.Message;
			}
		}

		// Token: 0x0400034F RID: 847
		private readonly JsonSchemaException _ex;
	}
}
