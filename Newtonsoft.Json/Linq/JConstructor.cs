using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B2 RID: 178
	public class JConstructor : JContainer
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x00028398 File Offset: 0x00026598
		public override async Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			await writer.WriteStartConstructorAsync(this._name, cancellationToken).ConfigureAwait(false);
			for (int i = 0; i < this._values.Count; i++)
			{
				await this._values[i].WriteToAsync(writer, cancellationToken, converters).ConfigureAwait(false);
			}
			await writer.WriteEndConstructorAsync(cancellationToken).ConfigureAwait(false);
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000283F5 File Offset: 0x000265F5
		public new static Task<JConstructor> LoadAsync(JsonReader reader, CancellationToken cancellationToken = default(CancellationToken))
		{
			return JConstructor.LoadAsync(reader, null, cancellationToken);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00028400 File Offset: 0x00026600
		public new static async Task<JConstructor> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = default(CancellationToken))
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
					throw JsonReaderException.Create(reader, "Error reading JConstructor from JsonReader.");
				}
			}
			await reader.MoveToContentAsync(cancellationToken).ConfigureAwait(false);
			if (reader.TokenType != JsonToken.StartConstructor)
			{
				throw JsonReaderException.Create(reader, "Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JConstructor c = new JConstructor((string)reader.Value);
			c.SetLineInfo(reader as IJsonLineInfo, settings);
			await c.ReadTokenFromAsync(reader, settings, cancellationToken).ConfigureAwait(false);
			return c;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00028455 File Offset: 0x00026655
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002845D File Offset: 0x0002665D
		internal override int IndexOfItem(JToken item)
		{
			return this._values.IndexOfReference(item);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0002846C File Offset: 0x0002666C
		internal override void MergeItem(object content, JsonMergeSettings settings)
		{
			JConstructor jconstructor;
			if ((jconstructor = (content as JConstructor)) == null)
			{
				return;
			}
			if (jconstructor.Name != null)
			{
				this.Name = jconstructor.Name;
			}
			JContainer.MergeEnumerableContent(this, jconstructor, settings);
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x000284A0 File Offset: 0x000266A0
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x000284A8 File Offset: 0x000266A8
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x000284B1 File Offset: 0x000266B1
		public override JTokenType Type
		{
			get
			{
				return JTokenType.Constructor;
			}
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000284B4 File Offset: 0x000266B4
		public JConstructor()
		{
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000284C7 File Offset: 0x000266C7
		public JConstructor(JConstructor other) : base(other)
		{
			this._name = other.Name;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000284E7 File Offset: 0x000266E7
		public JConstructor(string name, params object[] content) : this(name, content)
		{
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000284F1 File Offset: 0x000266F1
		public JConstructor(string name, object content) : this(name)
		{
			this.Add(content);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00028501 File Offset: 0x00026701
		public JConstructor(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("Constructor name cannot be empty.", "name");
			}
			this._name = name;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00028544 File Offset: 0x00026744
		internal override bool DeepEquals(JToken node)
		{
			JConstructor jconstructor;
			return (jconstructor = (node as JConstructor)) != null && this._name == jconstructor.Name && base.ContentsEqual(jconstructor);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00028577 File Offset: 0x00026777
		internal override JToken CloneToken()
		{
			return new JConstructor(this);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00028580 File Offset: 0x00026780
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WriteStartConstructor(this._name);
			int count = this._values.Count;
			for (int i = 0; i < count; i++)
			{
				this._values[i].WriteTo(writer, converters);
			}
			writer.WriteEndConstructor();
		}

		// Token: 0x170001BC RID: 444
		public override JToken this[object key]
		{
			get
			{
				ValidationUtils.ArgumentNotNull(key, "key");
				if (key is int)
				{
					int index = (int)key;
					return this.GetItem(index);
				}
				throw new ArgumentException("Accessed JConstructor values with invalid key value: {0}. Argument position index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
			}
			set
			{
				ValidationUtils.ArgumentNotNull(key, "key");
				if (key is int)
				{
					int index = (int)key;
					this.SetItem(index, value);
					return;
				}
				throw new ArgumentException("Set JConstructor values with invalid key value: {0}. Argument position index expected.".FormatWith(CultureInfo.InvariantCulture, MiscellaneousUtils.ToString(key)));
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0002866A File Offset: 0x0002686A
		internal override int GetDeepHashCode()
		{
			return this._name.GetHashCode() ^ base.ContentsHashCode();
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002867E File Offset: 0x0002687E
		public new static JConstructor Load(JsonReader reader)
		{
			return JConstructor.Load(reader, null);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00028688 File Offset: 0x00026888
		public new static JConstructor Load(JsonReader reader, JsonLoadSettings settings)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JConstructor from JsonReader.");
			}
			reader.MoveToContent();
			if (reader.TokenType != JsonToken.StartConstructor)
			{
				throw JsonReaderException.Create(reader, "Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JConstructor jconstructor = new JConstructor((string)reader.Value);
			jconstructor.SetLineInfo(reader as IJsonLineInfo, settings);
			jconstructor.ReadTokenFrom(reader, settings);
			return jconstructor;
		}

		// Token: 0x04000358 RID: 856
		private string _name;

		// Token: 0x04000359 RID: 857
		private readonly List<JToken> _values = new List<JToken>();
	}
}
