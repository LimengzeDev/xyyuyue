using System;
using System.Collections.Generic;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000A7 RID: 167
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public class JsonSchemaResolver
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00027495 File Offset: 0x00025695
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0002749D File Offset: 0x0002569D
		public IList<JsonSchema> LoadedSchemas { get; protected set; }

		// Token: 0x06000941 RID: 2369 RVA: 0x000274A6 File Offset: 0x000256A6
		public JsonSchemaResolver()
		{
			this.LoadedSchemas = new List<JsonSchema>();
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000274BC File Offset: 0x000256BC
		public virtual JsonSchema GetSchema(string reference)
		{
			JsonSchema jsonSchema = this.LoadedSchemas.SingleOrDefault((JsonSchema s) => string.Equals(s.Id, reference, StringComparison.Ordinal));
			if (jsonSchema == null)
			{
				jsonSchema = this.LoadedSchemas.SingleOrDefault((JsonSchema s) => string.Equals(s.Location, reference, StringComparison.Ordinal));
			}
			return jsonSchema;
		}
	}
}
