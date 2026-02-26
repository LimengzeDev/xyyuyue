using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000109 RID: 265
	[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
	public class BsonWriter : JsonWriter
	{
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000369AD File Offset: 0x00034BAD
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x000369BA File Offset: 0x00034BBA
		public DateTimeKind DateTimeKindHandling
		{
			get
			{
				return this._writer.DateTimeKindHandling;
			}
			set
			{
				this._writer.DateTimeKindHandling = value;
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x000369C8 File Offset: 0x00034BC8
		public BsonWriter(Stream stream)
		{
			ValidationUtils.ArgumentNotNull(stream, "stream");
			this._writer = new BsonBinaryWriter(new BinaryWriter(stream));
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x000369EC File Offset: 0x00034BEC
		public BsonWriter(BinaryWriter writer)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			this._writer = new BsonBinaryWriter(writer);
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00036A0B File Offset: 0x00034C0B
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00036A18 File Offset: 0x00034C18
		protected override void WriteEnd(JsonToken token)
		{
			base.WriteEnd(token);
			this.RemoveParent();
			if (base.Top == 0)
			{
				this._writer.WriteToken(this._root);
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00036A40 File Offset: 0x00034C40
		public override void WriteComment(string text)
		{
			throw JsonWriterException.Create(this, "Cannot write JSON comment as BSON.", null);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00036A4E File Offset: 0x00034C4E
		public override void WriteStartConstructor(string name)
		{
			throw JsonWriterException.Create(this, "Cannot write JSON constructor as BSON.", null);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00036A5C File Offset: 0x00034C5C
		public override void WriteRaw(string json)
		{
			throw JsonWriterException.Create(this, "Cannot write raw JSON as BSON.", null);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00036A6A File Offset: 0x00034C6A
		public override void WriteRawValue(string json)
		{
			throw JsonWriterException.Create(this, "Cannot write raw JSON as BSON.", null);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00036A78 File Offset: 0x00034C78
		public override void WriteStartArray()
		{
			base.WriteStartArray();
			this.AddParent(new BsonArray());
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00036A8B File Offset: 0x00034C8B
		public override void WriteStartObject()
		{
			base.WriteStartObject();
			this.AddParent(new BsonObject());
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00036A9E File Offset: 0x00034C9E
		public override void WritePropertyName(string name)
		{
			base.WritePropertyName(name);
			this._propertyName = name;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00036AAE File Offset: 0x00034CAE
		public override void Close()
		{
			base.Close();
			if (base.CloseOutput)
			{
				BsonBinaryWriter writer = this._writer;
				if (writer == null)
				{
					return;
				}
				writer.Close();
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00036ACE File Offset: 0x00034CCE
		private void AddParent(BsonToken container)
		{
			this.AddToken(container);
			this._parent = container;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00036ADE File Offset: 0x00034CDE
		private void RemoveParent()
		{
			this._parent = this._parent.Parent;
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00036AF1 File Offset: 0x00034CF1
		private void AddValue(object value, BsonType type)
		{
			this.AddToken(new BsonValue(value, type));
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00036B00 File Offset: 0x00034D00
		internal void AddToken(BsonToken token)
		{
			if (this._parent != null)
			{
				BsonObject bsonObject;
				if ((bsonObject = (this._parent as BsonObject)) != null)
				{
					bsonObject.Add(this._propertyName, token);
					this._propertyName = null;
					return;
				}
				((BsonArray)this._parent).Add(token);
				return;
			}
			else
			{
				if (token.Type != BsonType.Object && token.Type != BsonType.Array)
				{
					throw JsonWriterException.Create(this, "Error writing {0} value. BSON must start with an Object or Array.".FormatWith(CultureInfo.InvariantCulture, token.Type), null);
				}
				this._parent = token;
				this._root = token;
				return;
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00036B90 File Offset: 0x00034D90
		public override void WriteValue(object value)
		{
			if (value is BigInteger)
			{
				BigInteger bigInteger = (BigInteger)value;
				base.SetWriteState(JsonToken.Integer, null);
				this.AddToken(new BsonBinary(bigInteger.ToByteArray(), BsonBinaryType.Binary));
				return;
			}
			base.WriteValue(value);
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00036BD1 File Offset: 0x00034DD1
		public override void WriteNull()
		{
			base.WriteNull();
			this.AddToken(BsonEmpty.Null);
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00036BE4 File Offset: 0x00034DE4
		public override void WriteUndefined()
		{
			base.WriteUndefined();
			this.AddToken(BsonEmpty.Undefined);
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00036BF7 File Offset: 0x00034DF7
		public override void WriteValue(string value)
		{
			base.WriteValue(value);
			this.AddToken((value == null) ? BsonEmpty.Null : new BsonString(value, true));
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x00036C17 File Offset: 0x00034E17
		public override void WriteValue(int value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00036C2E File Offset: 0x00034E2E
		[CLSCompliant(false)]
		public override void WriteValue(uint value)
		{
			if (value > 2147483647U)
			{
				throw JsonWriterException.Create(this, "Value is too large to fit in a signed 32 bit integer. BSON does not support unsigned values.", null);
			}
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00036C5A File Offset: 0x00034E5A
		public override void WriteValue(long value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Long);
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x00036C71 File Offset: 0x00034E71
		[CLSCompliant(false)]
		public override void WriteValue(ulong value)
		{
			if (value > 9223372036854775807UL)
			{
				throw JsonWriterException.Create(this, "Value is too large to fit in a signed 64 bit integer. BSON does not support unsigned values.", null);
			}
			base.WriteValue(value);
			this.AddValue(value, BsonType.Long);
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00036CA1 File Offset: 0x00034EA1
		public override void WriteValue(float value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Number);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00036CB7 File Offset: 0x00034EB7
		public override void WriteValue(double value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Number);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00036CCD File Offset: 0x00034ECD
		public override void WriteValue(bool value)
		{
			base.WriteValue(value);
			this.AddToken(value ? BsonBoolean.True : BsonBoolean.False);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00036CEB File Offset: 0x00034EEB
		public override void WriteValue(short value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00036D02 File Offset: 0x00034F02
		[CLSCompliant(false)]
		public override void WriteValue(ushort value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00036D1C File Offset: 0x00034F1C
		public override void WriteValue(char value)
		{
			base.WriteValue(value);
			string value2 = value.ToString(CultureInfo.InvariantCulture);
			this.AddToken(new BsonString(value2, true));
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00036D4C File Offset: 0x00034F4C
		public override void WriteValue(byte value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00036D63 File Offset: 0x00034F63
		[CLSCompliant(false)]
		public override void WriteValue(sbyte value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Integer);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00036D7A File Offset: 0x00034F7A
		public override void WriteValue(decimal value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Number);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00036D90 File Offset: 0x00034F90
		public override void WriteValue(DateTime value)
		{
			base.WriteValue(value);
			value = DateTimeUtils.EnsureDateTime(value, base.DateTimeZoneHandling);
			this.AddValue(value, BsonType.Date);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00036DB5 File Offset: 0x00034FB5
		public override void WriteValue(DateTimeOffset value)
		{
			base.WriteValue(value);
			this.AddValue(value, BsonType.Date);
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00036DCC File Offset: 0x00034FCC
		public override void WriteValue(byte[] value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			base.WriteValue(value);
			this.AddToken(new BsonBinary(value, BsonBinaryType.Binary));
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00036DEC File Offset: 0x00034FEC
		public override void WriteValue(Guid value)
		{
			base.WriteValue(value);
			this.AddToken(new BsonBinary(value.ToByteArray(), BsonBinaryType.Uuid));
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00036E08 File Offset: 0x00035008
		public override void WriteValue(TimeSpan value)
		{
			base.WriteValue(value);
			this.AddToken(new BsonString(value.ToString(), true));
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00036E2A File Offset: 0x0003502A
		public override void WriteValue(Uri value)
		{
			if (value == null)
			{
				this.WriteNull();
				return;
			}
			base.WriteValue(value);
			this.AddToken(new BsonString(value.ToString(), true));
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00036E55 File Offset: 0x00035055
		public void WriteObjectId(byte[] value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			if (value.Length != 12)
			{
				throw JsonWriterException.Create(this, "An object id must be 12 bytes", null);
			}
			base.SetWriteState(JsonToken.Undefined, null);
			this.AddValue(value, BsonType.Oid);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00036E87 File Offset: 0x00035087
		public void WriteRegex(string pattern, string options)
		{
			ValidationUtils.ArgumentNotNull(pattern, "pattern");
			base.SetWriteState(JsonToken.Undefined, null);
			this.AddToken(new BsonRegex(pattern, options));
		}

		// Token: 0x0400043A RID: 1082
		private readonly BsonBinaryWriter _writer;

		// Token: 0x0400043B RID: 1083
		private BsonToken _root;

		// Token: 0x0400043C RID: 1084
		private BsonToken _parent;

		// Token: 0x0400043D RID: 1085
		private string _propertyName;
	}
}
