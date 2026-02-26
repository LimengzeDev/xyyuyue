using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200009E RID: 158
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public class JsonSchema
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x00024B4C File Offset: 0x00022D4C
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x00024B54 File Offset: 0x00022D54
		public string Id { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x00024B5D File Offset: 0x00022D5D
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x00024B65 File Offset: 0x00022D65
		public string Title { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x00024B6E File Offset: 0x00022D6E
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x00024B76 File Offset: 0x00022D76
		public bool? Required { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x00024B7F File Offset: 0x00022D7F
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x00024B87 File Offset: 0x00022D87
		public bool? ReadOnly { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x00024B90 File Offset: 0x00022D90
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x00024B98 File Offset: 0x00022D98
		public bool? Hidden { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x00024BA1 File Offset: 0x00022DA1
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x00024BA9 File Offset: 0x00022DA9
		public bool? Transient { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00024BB2 File Offset: 0x00022DB2
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x00024BBA File Offset: 0x00022DBA
		public string Description { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00024BC3 File Offset: 0x00022DC3
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x00024BCB File Offset: 0x00022DCB
		public JsonSchemaType? Type { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x00024BD4 File Offset: 0x00022DD4
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x00024BDC File Offset: 0x00022DDC
		public string Pattern { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x00024BE5 File Offset: 0x00022DE5
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x00024BED File Offset: 0x00022DED
		public int? MinimumLength { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00024BF6 File Offset: 0x00022DF6
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00024BFE File Offset: 0x00022DFE
		public int? MaximumLength { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00024C07 File Offset: 0x00022E07
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x00024C0F File Offset: 0x00022E0F
		public double? DivisibleBy { get; set; }

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00024C18 File Offset: 0x00022E18
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00024C20 File Offset: 0x00022E20
		public double? Minimum { get; set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x00024C29 File Offset: 0x00022E29
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x00024C31 File Offset: 0x00022E31
		public double? Maximum { get; set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00024C3A File Offset: 0x00022E3A
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x00024C42 File Offset: 0x00022E42
		public bool? ExclusiveMinimum { get; set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x00024C4B File Offset: 0x00022E4B
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x00024C53 File Offset: 0x00022E53
		public bool? ExclusiveMaximum { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00024C5C File Offset: 0x00022E5C
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00024C64 File Offset: 0x00022E64
		public int? MinimumItems { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00024C6D File Offset: 0x00022E6D
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x00024C75 File Offset: 0x00022E75
		public int? MaximumItems { get; set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00024C7E File Offset: 0x00022E7E
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00024C86 File Offset: 0x00022E86
		public IList<JsonSchema> Items { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00024C8F File Offset: 0x00022E8F
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x00024C97 File Offset: 0x00022E97
		public bool PositionalItemsValidation { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00024CA0 File Offset: 0x00022EA0
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00024CA8 File Offset: 0x00022EA8
		public JsonSchema AdditionalItems { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00024CB1 File Offset: 0x00022EB1
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00024CB9 File Offset: 0x00022EB9
		public bool AllowAdditionalItems { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00024CC2 File Offset: 0x00022EC2
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00024CCA File Offset: 0x00022ECA
		public bool UniqueItems { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00024CD3 File Offset: 0x00022ED3
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x00024CDB File Offset: 0x00022EDB
		public IDictionary<string, JsonSchema> Properties { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00024CE4 File Offset: 0x00022EE4
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00024CEC File Offset: 0x00022EEC
		public JsonSchema AdditionalProperties { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00024CF5 File Offset: 0x00022EF5
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x00024CFD File Offset: 0x00022EFD
		public IDictionary<string, JsonSchema> PatternProperties { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x00024D06 File Offset: 0x00022F06
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x00024D0E File Offset: 0x00022F0E
		public bool AllowAdditionalProperties { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x00024D17 File Offset: 0x00022F17
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x00024D1F File Offset: 0x00022F1F
		public string Requires { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00024D28 File Offset: 0x00022F28
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x00024D30 File Offset: 0x00022F30
		public IList<JToken> Enum { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00024D39 File Offset: 0x00022F39
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x00024D41 File Offset: 0x00022F41
		public JsonSchemaType? Disallow { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00024D4A File Offset: 0x00022F4A
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00024D52 File Offset: 0x00022F52
		public JToken Default { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00024D5B File Offset: 0x00022F5B
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00024D63 File Offset: 0x00022F63
		public IList<JsonSchema> Extends { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00024D6C File Offset: 0x00022F6C
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00024D74 File Offset: 0x00022F74
		public string Format { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00024D7D File Offset: 0x00022F7D
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00024D85 File Offset: 0x00022F85
		internal string Location { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00024D8E File Offset: 0x00022F8E
		internal string InternalId
		{
			get
			{
				return this._internalId;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00024D96 File Offset: 0x00022F96
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x00024D9E File Offset: 0x00022F9E
		internal string DeferredReference { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00024DA7 File Offset: 0x00022FA7
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00024DAF File Offset: 0x00022FAF
		internal bool ReferencesResolved { get; set; }

		// Token: 0x060008BD RID: 2237 RVA: 0x00024DB8 File Offset: 0x00022FB8
		public JsonSchema()
		{
			this.AllowAdditionalProperties = true;
			this.AllowAdditionalItems = true;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00024DF1 File Offset: 0x00022FF1
		public static JsonSchema Read(JsonReader reader)
		{
			return JsonSchema.Read(reader, new JsonSchemaResolver());
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00024DFE File Offset: 0x00022FFE
		public static JsonSchema Read(JsonReader reader, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			return new JsonSchemaBuilder(resolver).Read(reader);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00024E22 File Offset: 0x00023022
		public static JsonSchema Parse(string json)
		{
			return JsonSchema.Parse(json, new JsonSchemaResolver());
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00024E30 File Offset: 0x00023030
		public static JsonSchema Parse(string json, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(json, "json");
			JsonSchema result;
			using (JsonReader jsonReader = new JsonTextReader(new StringReader(json)))
			{
				result = JsonSchema.Read(jsonReader, resolver);
			}
			return result;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00024E7C File Offset: 0x0002307C
		public void WriteTo(JsonWriter writer)
		{
			this.WriteTo(writer, new JsonSchemaResolver());
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00024E8A File Offset: 0x0002308A
		public void WriteTo(JsonWriter writer, JsonSchemaResolver resolver)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			ValidationUtils.ArgumentNotNull(resolver, "resolver");
			new JsonSchemaWriter(writer, resolver).WriteSchema(this);
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00024EB0 File Offset: 0x000230B0
		public override string ToString()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.WriteTo(new JsonTextWriter(stringWriter)
			{
				Formatting = Formatting.Indented
			});
			return stringWriter.ToString();
		}

		// Token: 0x040002EC RID: 748
		private readonly string _internalId = Guid.NewGuid().ToString("N");
	}
}
