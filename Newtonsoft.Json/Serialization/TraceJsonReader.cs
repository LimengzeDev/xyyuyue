using System;
using System.Globalization;
using System.IO;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200009B RID: 155
	internal class TraceJsonReader : JsonReader, IJsonLineInfo
	{
		// Token: 0x06000821 RID: 2081 RVA: 0x00023EF4 File Offset: 0x000220F4
		public TraceJsonReader(JsonReader innerReader)
		{
			this._innerReader = innerReader;
			this._sw = new StringWriter(CultureInfo.InvariantCulture);
			this._sw.Write("Deserialized JSON: " + Environment.NewLine);
			this._textWriter = new JsonTextWriter(this._sw);
			this._textWriter.Formatting = Formatting.Indented;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00023F55 File Offset: 0x00022155
		public string GetDeserializedJsonMessage()
		{
			return this._sw.ToString();
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00023F62 File Offset: 0x00022162
		public override bool Read()
		{
			bool result = this._innerReader.Read();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00023F75 File Offset: 0x00022175
		public override int? ReadAsInt32()
		{
			int? result = this._innerReader.ReadAsInt32();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00023F88 File Offset: 0x00022188
		public override string ReadAsString()
		{
			string result = this._innerReader.ReadAsString();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00023F9B File Offset: 0x0002219B
		public override byte[] ReadAsBytes()
		{
			byte[] result = this._innerReader.ReadAsBytes();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00023FAE File Offset: 0x000221AE
		public override decimal? ReadAsDecimal()
		{
			decimal? result = this._innerReader.ReadAsDecimal();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00023FC1 File Offset: 0x000221C1
		public override double? ReadAsDouble()
		{
			double? result = this._innerReader.ReadAsDouble();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00023FD4 File Offset: 0x000221D4
		public override bool? ReadAsBoolean()
		{
			bool? result = this._innerReader.ReadAsBoolean();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00023FE7 File Offset: 0x000221E7
		public override DateTime? ReadAsDateTime()
		{
			DateTime? result = this._innerReader.ReadAsDateTime();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00023FFA File Offset: 0x000221FA
		public override DateTimeOffset? ReadAsDateTimeOffset()
		{
			DateTimeOffset? result = this._innerReader.ReadAsDateTimeOffset();
			this.WriteCurrentToken();
			return result;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002400D File Offset: 0x0002220D
		public void WriteCurrentToken()
		{
			this._textWriter.WriteToken(this._innerReader, false, false, true);
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00024023 File Offset: 0x00022223
		public override int Depth
		{
			get
			{
				return this._innerReader.Depth;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00024030 File Offset: 0x00022230
		public override string Path
		{
			get
			{
				return this._innerReader.Path;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x0002403D File Offset: 0x0002223D
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x0002404A File Offset: 0x0002224A
		public override char QuoteChar
		{
			get
			{
				return this._innerReader.QuoteChar;
			}
			protected internal set
			{
				this._innerReader.QuoteChar = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00024058 File Offset: 0x00022258
		public override JsonToken TokenType
		{
			get
			{
				return this._innerReader.TokenType;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00024065 File Offset: 0x00022265
		public override object Value
		{
			get
			{
				return this._innerReader.Value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00024072 File Offset: 0x00022272
		public override Type ValueType
		{
			get
			{
				return this._innerReader.ValueType;
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0002407F File Offset: 0x0002227F
		public override void Close()
		{
			this._innerReader.Close();
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0002408C File Offset: 0x0002228C
		bool IJsonLineInfo.HasLineInfo()
		{
			IJsonLineInfo jsonLineInfo;
			return (jsonLineInfo = (this._innerReader as IJsonLineInfo)) != null && jsonLineInfo.HasLineInfo();
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x000240B0 File Offset: 0x000222B0
		int IJsonLineInfo.LineNumber
		{
			get
			{
				IJsonLineInfo jsonLineInfo;
				if ((jsonLineInfo = (this._innerReader as IJsonLineInfo)) == null)
				{
					return 0;
				}
				return jsonLineInfo.LineNumber;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000240D4 File Offset: 0x000222D4
		int IJsonLineInfo.LinePosition
		{
			get
			{
				IJsonLineInfo jsonLineInfo;
				if ((jsonLineInfo = (this._innerReader as IJsonLineInfo)) == null)
				{
					return 0;
				}
				return jsonLineInfo.LinePosition;
			}
		}

		// Token: 0x040002C4 RID: 708
		private readonly JsonReader _innerReader;

		// Token: 0x040002C5 RID: 709
		private readonly JsonTextWriter _textWriter;

		// Token: 0x040002C6 RID: 710
		private readonly StringWriter _sw;
	}
}
