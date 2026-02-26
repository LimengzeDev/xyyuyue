using System;
using System.Globalization;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000C0 RID: 192
	public class JTokenWriter : JsonWriter
	{
		// Token: 0x06000B4D RID: 2893 RVA: 0x0002D885 File Offset: 0x0002BA85
		internal override Task WriteTokenAsync(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments, CancellationToken cancellationToken)
		{
			if (reader is JTokenReader)
			{
				this.WriteToken(reader, writeChildren, writeDateConstructorAsDate, writeComments);
				return AsyncUtils.CompletedTask;
			}
			return base.WriteTokenSyncReadingAsync(reader, cancellationToken);
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0002D8A9 File Offset: 0x0002BAA9
		public JToken CurrentToken
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0002D8B1 File Offset: 0x0002BAB1
		public JToken Token
		{
			get
			{
				if (this._token != null)
				{
					return this._token;
				}
				return this._value;
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
		public JTokenWriter(JContainer container)
		{
			ValidationUtils.ArgumentNotNull(container, "container");
			this._token = container;
			this._parent = container;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0002D8E9 File Offset: 0x0002BAE9
		public JTokenWriter()
		{
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0002D8F1 File Offset: 0x0002BAF1
		public override void Flush()
		{
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0002D8F3 File Offset: 0x0002BAF3
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0002D8FB File Offset: 0x0002BAFB
		public override void WriteStartObject()
		{
			base.WriteStartObject();
			this.AddParent(new JObject());
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0002D90E File Offset: 0x0002BB0E
		private void AddParent(JContainer container)
		{
			if (this._parent == null)
			{
				this._token = container;
			}
			else
			{
				this._parent.AddAndSkipParentCheck(container);
			}
			this._parent = container;
			this._current = container;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0002D93C File Offset: 0x0002BB3C
		private void RemoveParent()
		{
			this._current = this._parent;
			this._parent = this._parent.Parent;
			if (this._parent != null && this._parent.Type == JTokenType.Property)
			{
				this._parent = this._parent.Parent;
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0002D98D File Offset: 0x0002BB8D
		public override void WriteStartArray()
		{
			base.WriteStartArray();
			this.AddParent(new JArray());
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0002D9A0 File Offset: 0x0002BBA0
		public override void WriteStartConstructor(string name)
		{
			base.WriteStartConstructor(name);
			this.AddParent(new JConstructor(name));
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0002D9B5 File Offset: 0x0002BBB5
		protected override void WriteEnd(JsonToken token)
		{
			this.RemoveParent();
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0002D9BD File Offset: 0x0002BBBD
		public override void WritePropertyName(string name)
		{
			JObject jobject = this._parent as JObject;
			if (jobject != null)
			{
				jobject.Remove(name);
			}
			this.AddParent(new JProperty(name));
			base.WritePropertyName(name);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0002D9EA File Offset: 0x0002BBEA
		private void AddValue(object value, JsonToken token)
		{
			this.AddValue(new JValue(value), token);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0002D9FC File Offset: 0x0002BBFC
		internal void AddValue(JValue value, JsonToken token)
		{
			if (this._parent != null)
			{
				this._parent.Add(value);
				this._current = this._parent.Last;
				if (this._parent.Type == JTokenType.Property)
				{
					this._parent = this._parent.Parent;
					return;
				}
			}
			else
			{
				this._value = (value ?? JValue.CreateNull());
				this._current = this._value;
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0002DA6A File Offset: 0x0002BC6A
		public override void WriteValue(object value)
		{
			if (value is BigInteger)
			{
				base.InternalWriteValue(JsonToken.Integer);
				this.AddValue(value, JsonToken.Integer);
				return;
			}
			base.WriteValue(value);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0002DA8B File Offset: 0x0002BC8B
		public override void WriteNull()
		{
			base.WriteNull();
			this.AddValue(null, JsonToken.Null);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0002DA9C File Offset: 0x0002BC9C
		public override void WriteUndefined()
		{
			base.WriteUndefined();
			this.AddValue(null, JsonToken.Undefined);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0002DAAD File Offset: 0x0002BCAD
		public override void WriteRaw(string json)
		{
			base.WriteRaw(json);
			this.AddValue(new JRaw(json), JsonToken.Raw);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0002DAC3 File Offset: 0x0002BCC3
		public override void WriteComment(string text)
		{
			base.WriteComment(text);
			this.AddValue(JValue.CreateComment(text), JsonToken.Comment);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0002DAD9 File Offset: 0x0002BCD9
		public override void WriteValue(string value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0002DAEB File Offset: 0x0002BCEB
		public override void WriteValue(int value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0002DB01 File Offset: 0x0002BD01
		[CLSCompliant(false)]
		public override void WriteValue(uint value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0002DB17 File Offset: 0x0002BD17
		public override void WriteValue(long value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0002DB2D File Offset: 0x0002BD2D
		[CLSCompliant(false)]
		public override void WriteValue(ulong value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0002DB43 File Offset: 0x0002BD43
		public override void WriteValue(float value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0002DB59 File Offset: 0x0002BD59
		public override void WriteValue(double value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0002DB6F File Offset: 0x0002BD6F
		public override void WriteValue(bool value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Boolean);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0002DB86 File Offset: 0x0002BD86
		public override void WriteValue(short value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0002DB9C File Offset: 0x0002BD9C
		[CLSCompliant(false)]
		public override void WriteValue(ushort value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0002DBB4 File Offset: 0x0002BDB4
		public override void WriteValue(char value)
		{
			base.WriteValue(value);
			string value2 = value.ToString(CultureInfo.InvariantCulture);
			this.AddValue(value2, JsonToken.String);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0002DBDE File Offset: 0x0002BDDE
		public override void WriteValue(byte value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0002DBF4 File Offset: 0x0002BDF4
		[CLSCompliant(false)]
		public override void WriteValue(sbyte value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Integer);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0002DC0A File Offset: 0x0002BE0A
		public override void WriteValue(decimal value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Float);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0002DC20 File Offset: 0x0002BE20
		public override void WriteValue(DateTime value)
		{
			base.WriteValue(value);
			value = DateTimeUtils.EnsureDateTime(value, base.DateTimeZoneHandling);
			this.AddValue(value, JsonToken.Date);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0002DC45 File Offset: 0x0002BE45
		public override void WriteValue(DateTimeOffset value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Date);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0002DC5C File Offset: 0x0002BE5C
		public override void WriteValue(byte[] value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.Bytes);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0002DC6E File Offset: 0x0002BE6E
		public override void WriteValue(TimeSpan value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0002DC85 File Offset: 0x0002BE85
		public override void WriteValue(Guid value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		public override void WriteValue(Uri value)
		{
			base.WriteValue(value);
			this.AddValue(value, JsonToken.String);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0002DCB0 File Offset: 0x0002BEB0
		internal override void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments)
		{
			JTokenReader jtokenReader;
			if ((jtokenReader = (reader as JTokenReader)) == null || !writeChildren || !writeDateConstructorAsDate || !writeComments)
			{
				base.WriteToken(reader, writeChildren, writeDateConstructorAsDate, writeComments);
				return;
			}
			if (jtokenReader.TokenType == JsonToken.None && !jtokenReader.Read())
			{
				return;
			}
			JToken jtoken = jtokenReader.CurrentToken.CloneToken();
			if (this._parent != null)
			{
				this._parent.Add(jtoken);
				this._current = this._parent.Last;
				if (this._parent.Type == JTokenType.Property)
				{
					this._parent = this._parent.Parent;
					base.InternalWriteValue(JsonToken.Null);
				}
			}
			else
			{
				this._current = jtoken;
				if (this._token == null && this._value == null)
				{
					this._token = (jtoken as JContainer);
					this._value = (jtoken as JValue);
				}
			}
			jtokenReader.Skip();
		}

		// Token: 0x04000394 RID: 916
		private JContainer _token;

		// Token: 0x04000395 RID: 917
		private JContainer _parent;

		// Token: 0x04000396 RID: 918
		private JValue _value;

		// Token: 0x04000397 RID: 919
		private JToken _current;
	}
}
