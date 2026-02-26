using System;
using System.Globalization;
using System.Runtime.Serialization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000086 RID: 134
	internal class JsonFormatterConverter : IFormatterConverter
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x0001D175 File Offset: 0x0001B375
		public JsonFormatterConverter(JsonSerializerInternalReader reader, JsonISerializableContract contract, JsonProperty member)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(contract, "contract");
			this._reader = reader;
			this._contract = contract;
			this._member = member;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001D1A8 File Offset: 0x0001B3A8
		private T GetTokenValue<T>(object value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			return (T)((object)System.Convert.ChangeType(((JValue)value).Value, typeof(T), CultureInfo.InvariantCulture));
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001D1DC File Offset: 0x0001B3DC
		public object Convert(object value, Type type)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			JToken token;
			if ((token = (value as JToken)) == null)
			{
				throw new ArgumentException("Value is not a JToken.", "value");
			}
			return this._reader.CreateISerializableItem(token, type, this._contract, this._member);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001D228 File Offset: 0x0001B428
		public object Convert(object value, TypeCode typeCode)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			JValue jvalue;
			if ((jvalue = (value as JValue)) != null)
			{
				value = jvalue.Value;
			}
			return System.Convert.ChangeType(value, typeCode, CultureInfo.InvariantCulture);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001D25E File Offset: 0x0001B45E
		public bool ToBoolean(object value)
		{
			return this.GetTokenValue<bool>(value);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001D267 File Offset: 0x0001B467
		public byte ToByte(object value)
		{
			return this.GetTokenValue<byte>(value);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001D270 File Offset: 0x0001B470
		public char ToChar(object value)
		{
			return this.GetTokenValue<char>(value);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0001D279 File Offset: 0x0001B479
		public DateTime ToDateTime(object value)
		{
			return this.GetTokenValue<DateTime>(value);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001D282 File Offset: 0x0001B482
		public decimal ToDecimal(object value)
		{
			return this.GetTokenValue<decimal>(value);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001D28B File Offset: 0x0001B48B
		public double ToDouble(object value)
		{
			return this.GetTokenValue<double>(value);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001D294 File Offset: 0x0001B494
		public short ToInt16(object value)
		{
			return this.GetTokenValue<short>(value);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001D29D File Offset: 0x0001B49D
		public int ToInt32(object value)
		{
			return this.GetTokenValue<int>(value);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001D2A6 File Offset: 0x0001B4A6
		public long ToInt64(object value)
		{
			return this.GetTokenValue<long>(value);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001D2AF File Offset: 0x0001B4AF
		public sbyte ToSByte(object value)
		{
			return this.GetTokenValue<sbyte>(value);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
		public float ToSingle(object value)
		{
			return this.GetTokenValue<float>(value);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001D2C1 File Offset: 0x0001B4C1
		public string ToString(object value)
		{
			return this.GetTokenValue<string>(value);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001D2CA File Offset: 0x0001B4CA
		public ushort ToUInt16(object value)
		{
			return this.GetTokenValue<ushort>(value);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001D2D3 File Offset: 0x0001B4D3
		public uint ToUInt32(object value)
		{
			return this.GetTokenValue<uint>(value);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001D2DC File Offset: 0x0001B4DC
		public ulong ToUInt64(object value)
		{
			return this.GetTokenValue<ulong>(value);
		}

		// Token: 0x0400026E RID: 622
		private readonly JsonSerializerInternalReader _reader;

		// Token: 0x0400026F RID: 623
		private readonly JsonISerializableContract _contract;

		// Token: 0x04000270 RID: 624
		private readonly JsonProperty _member;
	}
}
