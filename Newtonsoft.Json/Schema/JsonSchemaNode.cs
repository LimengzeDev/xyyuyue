using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000A5 RID: 165
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	internal class JsonSchemaNode
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x000272DA File Offset: 0x000254DA
		public string Id { get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000272E2 File Offset: 0x000254E2
		public ReadOnlyCollection<JsonSchema> Schemas { get; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x000272EA File Offset: 0x000254EA
		public Dictionary<string, JsonSchemaNode> Properties { get; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x000272F2 File Offset: 0x000254F2
		public Dictionary<string, JsonSchemaNode> PatternProperties { get; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x000272FA File Offset: 0x000254FA
		public List<JsonSchemaNode> Items { get; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00027302 File Offset: 0x00025502
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x0002730A File Offset: 0x0002550A
		public JsonSchemaNode AdditionalProperties { get; set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00027313 File Offset: 0x00025513
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0002731B File Offset: 0x0002551B
		public JsonSchemaNode AdditionalItems { get; set; }

		// Token: 0x06000939 RID: 2361 RVA: 0x00027324 File Offset: 0x00025524
		public JsonSchemaNode(JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(new JsonSchema[]
			{
				schema
			});
			this.Properties = new Dictionary<string, JsonSchemaNode>();
			this.PatternProperties = new Dictionary<string, JsonSchemaNode>();
			this.Items = new List<JsonSchemaNode>();
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00027380 File Offset: 0x00025580
		private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema)
		{
			this.Schemas = new ReadOnlyCollection<JsonSchema>(source.Schemas.Union(new JsonSchema[]
			{
				schema
			}).ToList<JsonSchema>());
			this.Properties = new Dictionary<string, JsonSchemaNode>(source.Properties);
			this.PatternProperties = new Dictionary<string, JsonSchemaNode>(source.PatternProperties);
			this.Items = new List<JsonSchemaNode>(source.Items);
			this.AdditionalProperties = source.AdditionalProperties;
			this.AdditionalItems = source.AdditionalItems;
			this.Id = JsonSchemaNode.GetId(this.Schemas);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00027414 File Offset: 0x00025614
		public JsonSchemaNode Combine(JsonSchema schema)
		{
			return new JsonSchemaNode(this, schema);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00027420 File Offset: 0x00025620
		public static string GetId(IEnumerable<JsonSchema> schemata)
		{
			return string.Join("-", (from s in schemata
			select s.InternalId).OrderBy((string id) => id, StringComparer.Ordinal));
		}
	}
}
