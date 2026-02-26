using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x020000A3 RID: 163
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	internal class JsonSchemaModel
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00026A44 File Offset: 0x00024C44
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x00026A4C File Offset: 0x00024C4C
		public bool Required { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x00026A55 File Offset: 0x00024C55
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x00026A5D File Offset: 0x00024C5D
		public JsonSchemaType Type { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x00026A66 File Offset: 0x00024C66
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x00026A6E File Offset: 0x00024C6E
		public int? MinimumLength { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00026A77 File Offset: 0x00024C77
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x00026A7F File Offset: 0x00024C7F
		public int? MaximumLength { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00026A88 File Offset: 0x00024C88
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x00026A90 File Offset: 0x00024C90
		public double? DivisibleBy { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00026A99 File Offset: 0x00024C99
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x00026AA1 File Offset: 0x00024CA1
		public double? Minimum { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x00026AAA File Offset: 0x00024CAA
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x00026AB2 File Offset: 0x00024CB2
		public double? Maximum { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00026ABB File Offset: 0x00024CBB
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x00026AC3 File Offset: 0x00024CC3
		public bool ExclusiveMinimum { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00026ACC File Offset: 0x00024CCC
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x00026AD4 File Offset: 0x00024CD4
		public bool ExclusiveMaximum { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x00026ADD File Offset: 0x00024CDD
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x00026AE5 File Offset: 0x00024CE5
		public int? MinimumItems { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00026AEE File Offset: 0x00024CEE
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x00026AF6 File Offset: 0x00024CF6
		public int? MaximumItems { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00026AFF File Offset: 0x00024CFF
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x00026B07 File Offset: 0x00024D07
		public IList<string> Patterns { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00026B10 File Offset: 0x00024D10
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x00026B18 File Offset: 0x00024D18
		public IList<JsonSchemaModel> Items { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00026B21 File Offset: 0x00024D21
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x00026B29 File Offset: 0x00024D29
		public IDictionary<string, JsonSchemaModel> Properties { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00026B32 File Offset: 0x00024D32
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x00026B3A File Offset: 0x00024D3A
		public IDictionary<string, JsonSchemaModel> PatternProperties { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00026B43 File Offset: 0x00024D43
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x00026B4B File Offset: 0x00024D4B
		public JsonSchemaModel AdditionalProperties { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00026B54 File Offset: 0x00024D54
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x00026B5C File Offset: 0x00024D5C
		public JsonSchemaModel AdditionalItems { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x00026B65 File Offset: 0x00024D65
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x00026B6D File Offset: 0x00024D6D
		public bool PositionalItemsValidation { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x00026B76 File Offset: 0x00024D76
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x00026B7E File Offset: 0x00024D7E
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x00026B87 File Offset: 0x00024D87
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x00026B8F File Offset: 0x00024D8F
		public bool AllowAdditionalItems { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x00026B98 File Offset: 0x00024D98
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x00026BA0 File Offset: 0x00024DA0
		public bool UniqueItems { get; set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x00026BA9 File Offset: 0x00024DA9
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x00026BB1 File Offset: 0x00024DB1
		public IList<JToken> Enum { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00026BBA File Offset: 0x00024DBA
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x00026BC2 File Offset: 0x00024DC2
		public JsonSchemaType Disallow { get; set; }

		// Token: 0x06000924 RID: 2340 RVA: 0x00026BCB File Offset: 0x00024DCB
		public JsonSchemaModel()
		{
			this.Type = JsonSchemaType.Any;
			this.AllowAdditionalProperties = true;
			this.AllowAdditionalItems = true;
			this.Required = false;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00026BF0 File Offset: 0x00024DF0
		public static JsonSchemaModel Create(IList<JsonSchema> schemata)
		{
			JsonSchemaModel jsonSchemaModel = new JsonSchemaModel();
			foreach (JsonSchema schema in schemata)
			{
				JsonSchemaModel.Combine(jsonSchemaModel, schema);
			}
			return jsonSchemaModel;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00026C40 File Offset: 0x00024E40
		private static void Combine(JsonSchemaModel model, JsonSchema schema)
		{
			model.Required = (model.Required || (schema.Required ?? false));
			model.Type &= (schema.Type ?? JsonSchemaType.Any);
			model.MinimumLength = MathUtils.Max(model.MinimumLength, schema.MinimumLength);
			model.MaximumLength = MathUtils.Min(model.MaximumLength, schema.MaximumLength);
			model.DivisibleBy = MathUtils.Max(model.DivisibleBy, schema.DivisibleBy);
			model.Minimum = MathUtils.Max(model.Minimum, schema.Minimum);
			model.Maximum = MathUtils.Max(model.Maximum, schema.Maximum);
			model.ExclusiveMinimum = (model.ExclusiveMinimum || (schema.ExclusiveMinimum ?? false));
			model.ExclusiveMaximum = (model.ExclusiveMaximum || (schema.ExclusiveMaximum ?? false));
			model.MinimumItems = MathUtils.Max(model.MinimumItems, schema.MinimumItems);
			model.MaximumItems = MathUtils.Min(model.MaximumItems, schema.MaximumItems);
			model.PositionalItemsValidation = (model.PositionalItemsValidation || schema.PositionalItemsValidation);
			model.AllowAdditionalProperties = (model.AllowAdditionalProperties && schema.AllowAdditionalProperties);
			model.AllowAdditionalItems = (model.AllowAdditionalItems && schema.AllowAdditionalItems);
			model.UniqueItems = (model.UniqueItems || schema.UniqueItems);
			if (schema.Enum != null)
			{
				if (model.Enum == null)
				{
					model.Enum = new List<JToken>();
				}
				model.Enum.AddRangeDistinct(schema.Enum, JToken.EqualityComparer);
			}
			model.Disallow |= (schema.Disallow ?? JsonSchemaType.None);
			if (schema.Pattern != null)
			{
				if (model.Patterns == null)
				{
					model.Patterns = new List<string>();
				}
				model.Patterns.AddDistinct(schema.Pattern);
			}
		}
	}
}
