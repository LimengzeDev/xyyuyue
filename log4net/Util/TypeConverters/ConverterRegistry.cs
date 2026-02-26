using System;
using System.Collections;
using System.Net;
using System.Text;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E5 RID: 229
	public sealed class ConverterRegistry
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x0001A418 File Offset: 0x00018618
		private ConverterRegistry()
		{
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001A424 File Offset: 0x00018624
		static ConverterRegistry()
		{
			ConverterRegistry.AddConverter(typeof(bool), typeof(BooleanConverter));
			ConverterRegistry.AddConverter(typeof(Encoding), typeof(EncodingConverter));
			ConverterRegistry.AddConverter(typeof(Type), typeof(TypeConverter));
			ConverterRegistry.AddConverter(typeof(PatternLayout), typeof(PatternLayoutConverter));
			ConverterRegistry.AddConverter(typeof(PatternString), typeof(PatternStringConverter));
			ConverterRegistry.AddConverter(typeof(IPAddress), typeof(IPAddressConverter));
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001A4E8 File Offset: 0x000186E8
		public static void AddConverter(Type destinationType, object converter)
		{
			if (destinationType != null && converter != null)
			{
				lock (ConverterRegistry.s_type2converter)
				{
					ConverterRegistry.s_type2converter[destinationType] = converter;
				}
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001A550 File Offset: 0x00018750
		public static void AddConverter(Type destinationType, Type converterType)
		{
			ConverterRegistry.AddConverter(destinationType, ConverterRegistry.CreateConverterInstance(converterType));
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001A560 File Offset: 0x00018760
		public static IConvertTo GetConvertTo(Type sourceType, Type destinationType)
		{
			IConvertTo result;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertTo convertTo = ConverterRegistry.s_type2converter[sourceType] as IConvertTo;
				if (convertTo == null)
				{
					convertTo = (ConverterRegistry.GetConverterFromAttribute(sourceType) as IConvertTo);
					if (convertTo != null)
					{
						ConverterRegistry.s_type2converter[sourceType] = convertTo;
					}
				}
				result = convertTo;
			}
			return result;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001A5F0 File Offset: 0x000187F0
		public static IConvertFrom GetConvertFrom(Type destinationType)
		{
			IConvertFrom result;
			lock (ConverterRegistry.s_type2converter)
			{
				IConvertFrom convertFrom = ConverterRegistry.s_type2converter[destinationType] as IConvertFrom;
				if (convertFrom == null)
				{
					convertFrom = (ConverterRegistry.GetConverterFromAttribute(destinationType) as IConvertFrom);
					if (convertFrom != null)
					{
						ConverterRegistry.s_type2converter[destinationType] = convertFrom;
					}
				}
				result = convertFrom;
			}
			return result;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001A680 File Offset: 0x00018880
		private static object GetConverterFromAttribute(Type destinationType)
		{
			object[] customAttributes = destinationType.GetCustomAttributes(typeof(TypeConverterAttribute), true);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				TypeConverterAttribute typeConverterAttribute = customAttributes[0] as TypeConverterAttribute;
				if (typeConverterAttribute != null)
				{
					Type typeFromString = SystemInfo.GetTypeFromString(destinationType, typeConverterAttribute.ConverterTypeName, false, true);
					return ConverterRegistry.CreateConverterInstance(typeFromString);
				}
			}
			return null;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001A6E8 File Offset: 0x000188E8
		private static object CreateConverterInstance(Type converterType)
		{
			if (converterType == null)
			{
				throw new ArgumentNullException("converterType", "CreateConverterInstance cannot create instance, converterType is null");
			}
			if (typeof(IConvertFrom).IsAssignableFrom(converterType) || typeof(IConvertTo).IsAssignableFrom(converterType))
			{
				try
				{
					return Activator.CreateInstance(converterType);
				}
				catch (Exception exception)
				{
					LogLog.Error(ConverterRegistry.declaringType, "Cannot CreateConverterInstance of type [" + converterType.FullName + "], Exception in call to Activator.CreateInstance", exception);
				}
			}
			else
			{
				LogLog.Error(ConverterRegistry.declaringType, "Cannot CreateConverterInstance of type [" + converterType.FullName + "], type does not implement IConvertFrom or IConvertTo");
			}
			return null;
		}

		// Token: 0x04000292 RID: 658
		private static readonly Type declaringType = typeof(ConverterRegistry);

		// Token: 0x04000293 RID: 659
		private static Hashtable s_type2converter = new Hashtable();
	}
}
