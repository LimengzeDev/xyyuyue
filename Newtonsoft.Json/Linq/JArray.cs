using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B1 RID: 177
	public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
	{
		// Token: 0x06000965 RID: 2405 RVA: 0x00027FB0 File Offset: 0x000261B0
		public override async Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			await writer.WriteStartArrayAsync(cancellationToken).ConfigureAwait(false);
			for (int i = 0; i < this._values.Count; i++)
			{
				await this._values[i].WriteToAsync(writer, cancellationToken, converters).ConfigureAwait(false);
			}
			await writer.WriteEndArrayAsync(cancellationToken).ConfigureAwait(false);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002800D File Offset: 0x0002620D
		public new static Task<JArray> LoadAsync(JsonReader reader, CancellationToken cancellationToken = default(CancellationToken))
		{
			return JArray.LoadAsync(reader, null, cancellationToken);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00028018 File Offset: 0x00026218
		public new static async Task<JArray> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = default(CancellationToken))
		{
			if (reader.TokenType == JsonToken.None)
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = reader.ReadAsync(cancellationToken).ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
				}
				if (!configuredTaskAwaiter.GetResult())
				{
					throw JsonReaderException.Create(reader, "Error reading JArray from JsonReader.");
				}
			}
			await reader.MoveToContentAsync(cancellationToken).ConfigureAwait(false);
			if (reader.TokenType != JsonToken.StartArray)
			{
				throw JsonReaderException.Create(reader, "Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JArray a = new JArray();
			a.SetLineInfo(reader as IJsonLineInfo, settings);
			await a.ReadTokenFromAsync(reader, settings, cancellationToken).ConfigureAwait(false);
			return a;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0002806D File Offset: 0x0002626D
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00028075 File Offset: 0x00026275
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Array;
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00028078 File Offset: 0x00026278
		public JArray()
		{
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002808B File Offset: 0x0002628B
		public JArray(JArray other) : base(other)
		{
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002809F File Offset: 0x0002629F
		public JArray(params object[] content) : this(content)
		{
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000280A8 File Offset: 0x000262A8
		public JArray(object content)
		{
			this.Add(content);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x000280C4 File Offset: 0x000262C4
		internal override bool DeepEquals(JToken node)
		{
			JArray container;
			return (container = (node as JArray)) != null && base.ContentsEqual(container);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000280E4 File Offset: 0x000262E4
		internal override JToken CloneToken()
		{
			return new JArray(this);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000280EC File Offset: 0x000262EC
		public new static JArray Load(JsonReader reader)
		{
			return JArray.Load(reader, null);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x000280F8 File Offset: 0x000262F8
		public new static JArray Load(JsonReader reader, JsonLoadSettings settings)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JArray from JsonReader.");
			}
			reader.MoveToContent();
			if (reader.TokenType != JsonToken.StartArray)
			{
				throw JsonReaderException.Create(reader, "Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JArray jarray = new JArray();
			jarray.SetLineInfo(reader as IJsonLineInfo, settings);
			jarray.ReadTokenFrom(reader, settings);
			return jarray;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002816C File Offset: 0x0002636C
		public new static JArray Parse(string json)
		{
			return JArray.Parse(json, null);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00028178 File Offset: 0x00026378
		public new static JArray Parse(string json, JsonLoadSettings settings)
		{
			JArray result;
			using (JsonReader jsonReader = new JsonTextReader(new StringReader(json)))
			{
				JArray jarray = JArray.Load(jsonReader, settings);
				while (jsonReader.Read())
				{
				}
				result = jarray;
			}
			return result;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000281C0 File Offset: 0x000263C0
		public new static JArray FromObject(object o)
		{
			return JArray.FromObject(o, JsonSerializer.CreateDefault());
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000281D0 File Offset: 0x000263D0
		public new static JArray FromObject(object o, JsonSerializer jsonSerializer)
		{
			JToken jtoken = JToken.FromObjectInternal(o, jsonSerializer);
			if (jtoken.Type != JTokenType.Array)
			{
				throw new ArgumentException("Object serialized to {0}. JArray instance expected.".FormatWith(CultureInfo.InvariantCulture, jtoken.Type));
			}
			return (JArray)jtoken;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00028214 File Offset: 0x00026414
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartArray();
			for (int i = 0; i < this._values.Count; i++)
			{
				this._values[i].WriteTo(writer, converters);
			}
			writer.WriteEndArray();
		}

		// Token: 0x170001B6 RID: 438
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "key");
				if (!(key is int))
				{
					throw new ArgumentException("Accessed JArray values with invalid key value: {0}. Int32 array index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				return this.GetItem((int)key);
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "key");
				if (!(key is int))
				{
					throw new ArgumentException("Set JArray values with invalid key value: {0}. Int32 array index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
				}
				this.SetItem((int)key, value);
			}
		}

		// Token: 0x170001B7 RID: 439
		public JToken this[int index]
		{
			get
			{
				return this.GetItem(index);
			}
			set
			{
				this.SetItem(index, value);
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x000282E2 File Offset: 0x000264E2
		internal override int IndexOfItem(JToken item)
		{
			return this._values.IndexOfReference(item);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x000282F0 File Offset: 0x000264F0
		internal override void MergeItem(object content, JsonMergeSettings settings)
		{
			IEnumerable enumerable = (base.IsMultiContent(content) || content is JArray) ? ((IEnumerable)content) : null;
			if (enumerable == null)
			{
				return;
			}
			JContainer.MergeEnumerableContent(this, enumerable, settings);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00028324 File Offset: 0x00026524
		public int IndexOf(JToken item)
		{
			return this.IndexOfItem(item);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0002832D File Offset: 0x0002652D
		public void Insert(int index, JToken item)
		{
			this.InsertItem(index, item, false);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00028338 File Offset: 0x00026538
		public void RemoveAt(int index)
		{
			this.RemoveItemAt(index);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00028344 File Offset: 0x00026544
		public IEnumerator<JToken> GetEnumerator()
		{
			return this.Children().GetEnumerator();
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0002835F File Offset: 0x0002655F
		public void Add(JToken item)
		{
			this.Add(item);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00028368 File Offset: 0x00026568
		public void Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00028370 File Offset: 0x00026570
		public bool Contains(JToken item)
		{
			return this.ContainsItem(item);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00028379 File Offset: 0x00026579
		public void CopyTo(JToken[] array, int arrayIndex)
		{
			this.CopyItemsTo(array, arrayIndex);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00028383 File Offset: 0x00026583
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00028386 File Offset: 0x00026586
		public bool Remove(JToken item)
		{
			return this.RemoveItem(item);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0002838F File Offset: 0x0002658F
		internal override int GetDeepHashCode()
		{
			return base.ContentsHashCode();
		}

		// Token: 0x04000357 RID: 855
		private readonly List<JToken> _values = new List<JToken>();
	}
}
