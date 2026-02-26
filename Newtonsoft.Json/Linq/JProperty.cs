using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B6 RID: 182
	public class JProperty : JContainer
	{
		// Token: 0x06000A4F RID: 2639 RVA: 0x0002A37C File Offset: 0x0002857C
		public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			Task task = writer.WritePropertyNameAsync(this._name, cancellationToken);
			if (task.IsCompletedSucessfully())
			{
				return this.WriteValueAsync(writer, cancellationToken, converters);
			}
			return this.WriteToAsync(task, writer, cancellationToken, converters);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0002A3B4 File Offset: 0x000285B4
		private async Task WriteToAsync(Task task, JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			await task.ConfigureAwait(false);
			await this.WriteValueAsync(writer, cancellationToken, converters).ConfigureAwait(false);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002A41C File Offset: 0x0002861C
		private Task WriteValueAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters)
		{
			JToken value = this.Value;
			if (value == null)
			{
				return writer.WriteNullAsync(cancellationToken);
			}
			return value.WriteToAsync(writer, cancellationToken, converters);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002A444 File Offset: 0x00028644
		public new static Task<JProperty> LoadAsync(JsonReader reader, CancellationToken cancellationToken = default(CancellationToken))
		{
			return JProperty.LoadAsync(reader, null, cancellationToken);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002A450 File Offset: 0x00028650
		public new static async Task<JProperty> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = default(CancellationToken))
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
					throw JsonReaderException.Create(reader, "Error reading JProperty from JsonReader.");
				}
			}
			await reader.MoveToContentAsync(cancellationToken).ConfigureAwait(false);
			if (reader.TokenType != JsonToken.PropertyName)
			{
				throw JsonReaderException.Create(reader, "Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JProperty p = new JProperty((string)reader.Value);
			p.SetLineInfo(reader as IJsonLineInfo, settings);
			await p.ReadTokenFromAsync(reader, settings, cancellationToken).ConfigureAwait(false);
			return p;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0002A4A5 File Offset: 0x000286A5
		protected override IList<JToken> ChildrenTokens
		{
			get
			{
				return this._content;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0002A4AD File Offset: 0x000286AD
		public string Name
		{
			[DebuggerStepThrough]
			get
			{
				return this._name;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0002A4B5 File Offset: 0x000286B5
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x0002A4C4 File Offset: 0x000286C4
		public new JToken Value
		{
			[DebuggerStepThrough]
			get
			{
				return this._content._token;
			}
			set
			{
				base.CheckReentrancy();
				JToken item = value ?? JValue.CreateNull();
				if (this._content._token == null)
				{
					this.InsertItem(0, item, false);
					return;
				}
				this.SetItem(0, item);
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002A501 File Offset: 0x00028701
		public JProperty(JProperty other) : base(other)
		{
			this._name = other.Name;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0002A521 File Offset: 0x00028721
		internal override JToken GetItem(int index)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.Value;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0002A534 File Offset: 0x00028734
		internal override void SetItem(int index, JToken item)
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (JContainer.IsTokenUnchanged(this.Value, item))
			{
				return;
			}
			JObject jobject = (JObject)base.Parent;
			if (jobject != null)
			{
				jobject.InternalPropertyChanging(this);
			}
			base.SetItem(0, item);
			JObject jobject2 = (JObject)base.Parent;
			if (jobject2 == null)
			{
				return;
			}
			jobject2.InternalPropertyChanged(this);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0002A58E File Offset: 0x0002878E
		internal override bool RemoveItem(JToken item)
		{
			throw new JsonException("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0002A5AE File Offset: 0x000287AE
		internal override void RemoveItemAt(int index)
		{
			throw new JsonException("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0002A5CE File Offset: 0x000287CE
		internal override int IndexOfItem(JToken item)
		{
			return this._content.IndexOf(item);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0002A5DC File Offset: 0x000287DC
		internal override void InsertItem(int index, JToken item, bool skipParentCheck)
		{
			if (item != null && item.Type == JTokenType.Comment)
			{
				return;
			}
			if (this.Value != null)
			{
				throw new JsonException("{0} cannot have multiple values.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
			}
			base.InsertItem(0, item, false);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0002A61B File Offset: 0x0002881B
		internal override bool ContainsItem(JToken item)
		{
			return this.Value == item;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0002A628 File Offset: 0x00028828
		internal override void MergeItem(object content, JsonMergeSettings settings)
		{
			JProperty jproperty = content as JProperty;
			JToken jtoken = (jproperty != null) ? jproperty.Value : null;
			if (jtoken != null && jtoken.Type != JTokenType.Null)
			{
				this.Value = jtoken;
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0002A65C File Offset: 0x0002885C
		internal override void ClearItems()
		{
			throw new JsonException("Cannot add or remove items from {0}.".FormatWith(CultureInfo.InvariantCulture, typeof(JProperty)));
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0002A67C File Offset: 0x0002887C
		internal override bool DeepEquals(JToken node)
		{
			JProperty jproperty;
			return (jproperty = (node as JProperty)) != null && this._name == jproperty.Name && base.ContentsEqual(jproperty);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0002A6AF File Offset: 0x000288AF
		internal override JToken CloneToken()
		{
			return new JProperty(this);
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0002A6B7 File Offset: 0x000288B7
		public override JTokenType Type
		{
			[DebuggerStepThrough]
			get
			{
				return JTokenType.Property;
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0002A6BA File Offset: 0x000288BA
		internal JProperty(string name)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			this._name = name;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0002A6DF File Offset: 0x000288DF
		public JProperty(string name, params object[] content) : this(name, content)
		{
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0002A6EC File Offset: 0x000288EC
		public JProperty(string name, object content)
		{
			ValidationUtils.ArgumentNotNull(name, "name");
			this._name = name;
			this.Value = (base.IsMultiContent(content) ? new JArray(content) : JContainer.CreateFromContent(content));
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0002A73C File Offset: 0x0002893C
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			writer.WritePropertyName(this._name);
			JToken value = this.Value;
			if (value != null)
			{
				value.WriteTo(writer, converters);
				return;
			}
			writer.WriteNull();
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0002A76E File Offset: 0x0002896E
		internal override int GetDeepHashCode()
		{
			int hashCode = this._name.GetHashCode();
			JToken value = this.Value;
			return hashCode ^ ((value != null) ? value.GetDeepHashCode() : 0);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0002A78E File Offset: 0x0002898E
		public new static JProperty Load(JsonReader reader)
		{
			return JProperty.Load(reader, null);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0002A798 File Offset: 0x00028998
		public new static JProperty Load(JsonReader reader, JsonLoadSettings settings)
		{
			if (reader.TokenType == JsonToken.None && !reader.Read())
			{
				throw JsonReaderException.Create(reader, "Error reading JProperty from JsonReader.");
			}
			reader.MoveToContent();
			if (reader.TokenType != JsonToken.PropertyName)
			{
				throw JsonReaderException.Create(reader, "Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".FormatWith(CultureInfo.InvariantCulture, reader.TokenType));
			}
			JProperty jproperty = new JProperty((string)reader.Value);
			jproperty.SetLineInfo(reader as IJsonLineInfo, settings);
			jproperty.ReadTokenFrom(reader, settings);
			return jproperty;
		}

		// Token: 0x04000364 RID: 868
		private readonly JProperty.JPropertyList _content = new JProperty.JPropertyList();

		// Token: 0x04000365 RID: 869
		private readonly string _name;

		// Token: 0x020001BE RID: 446
		private class JPropertyList : IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
		{
			// Token: 0x06000F89 RID: 3977 RVA: 0x00044BBA File Offset: 0x00042DBA
			public IEnumerator<JToken> GetEnumerator()
			{
				if (this._token != null)
				{
					yield return this._token;
				}
				yield break;
			}

			// Token: 0x06000F8A RID: 3978 RVA: 0x00044BC9 File Offset: 0x00042DC9
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000F8B RID: 3979 RVA: 0x00044BD1 File Offset: 0x00042DD1
			public void Add(JToken item)
			{
				this._token = item;
			}

			// Token: 0x06000F8C RID: 3980 RVA: 0x00044BDA File Offset: 0x00042DDA
			public void Clear()
			{
				this._token = null;
			}

			// Token: 0x06000F8D RID: 3981 RVA: 0x00044BE3 File Offset: 0x00042DE3
			public bool Contains(JToken item)
			{
				return this._token == item;
			}

			// Token: 0x06000F8E RID: 3982 RVA: 0x00044BEE File Offset: 0x00042DEE
			public void CopyTo(JToken[] array, int arrayIndex)
			{
				if (this._token != null)
				{
					array[arrayIndex] = this._token;
				}
			}

			// Token: 0x06000F8F RID: 3983 RVA: 0x00044C01 File Offset: 0x00042E01
			public bool Remove(JToken item)
			{
				if (this._token == item)
				{
					this._token = null;
					return true;
				}
				return false;
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00044C16 File Offset: 0x00042E16
			public int Count
			{
				get
				{
					if (this._token == null)
					{
						return 0;
					}
					return 1;
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00044C23 File Offset: 0x00042E23
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06000F92 RID: 3986 RVA: 0x00044C26 File Offset: 0x00042E26
			public int IndexOf(JToken item)
			{
				if (this._token != item)
				{
					return -1;
				}
				return 0;
			}

			// Token: 0x06000F93 RID: 3987 RVA: 0x00044C34 File Offset: 0x00042E34
			public void Insert(int index, JToken item)
			{
				if (index == 0)
				{
					this._token = item;
				}
			}

			// Token: 0x06000F94 RID: 3988 RVA: 0x00044C40 File Offset: 0x00042E40
			public void RemoveAt(int index)
			{
				if (index == 0)
				{
					this._token = null;
				}
			}

			// Token: 0x170002A2 RID: 674
			public JToken this[int index]
			{
				get
				{
					if (index != 0)
					{
						return null;
					}
					return this._token;
				}
				set
				{
					if (index == 0)
					{
						this._token = value;
					}
				}
			}

			// Token: 0x0400079D RID: 1949
			internal JToken _token;
		}
	}
}
