using System;
using System.Runtime.Serialization;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E4 RID: 228
	[Serializable]
	public class ConversionNotSupportedException : ApplicationException
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x0001A34E File Offset: 0x0001854E
		public ConversionNotSupportedException()
		{
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001A359 File Offset: 0x00018559
		public ConversionNotSupportedException(string message) : base(message)
		{
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001A365 File Offset: 0x00018565
		public ConversionNotSupportedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001A372 File Offset: 0x00018572
		protected ConversionNotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001A380 File Offset: 0x00018580
		public static ConversionNotSupportedException Create(Type destinationType, object sourceValue)
		{
			return ConversionNotSupportedException.Create(destinationType, sourceValue, null);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001A39C File Offset: 0x0001859C
		public static ConversionNotSupportedException Create(Type destinationType, object sourceValue, Exception innerException)
		{
			ConversionNotSupportedException result;
			if (sourceValue == null)
			{
				result = new ConversionNotSupportedException("Cannot convert value [null] to type [" + destinationType + "]", innerException);
			}
			else
			{
				result = new ConversionNotSupportedException(string.Concat(new object[]
				{
					"Cannot convert from type [",
					sourceValue.GetType(),
					"] value [",
					sourceValue,
					"] to type [",
					destinationType,
					"]"
				}), innerException);
			}
			return result;
		}
	}
}
