using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using log4net.Core;
using log4net.Util.TypeConverters;

namespace log4net.Util
{
	// Token: 0x02000105 RID: 261
	public sealed class OptionConverter
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x0001DB21 File Offset: 0x0001BD21
		private OptionConverter()
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0001DB2C File Offset: 0x0001BD2C
		public static bool ToBoolean(string argValue, bool defaultValue)
		{
			if (argValue != null && argValue.Length > 0)
			{
				try
				{
					return bool.Parse(argValue);
				}
				catch (Exception exception)
				{
					LogLog.Error(OptionConverter.declaringType, "[" + argValue + "] is not in proper bool form.", exception);
				}
			}
			return defaultValue;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0001DB94 File Offset: 0x0001BD94
		public static long ToFileSize(string argValue, long defaultValue)
		{
			long result;
			if (argValue == null)
			{
				result = defaultValue;
			}
			else
			{
				string text = argValue.Trim().ToUpper(CultureInfo.InvariantCulture);
				long num = 1L;
				int length;
				if ((length = text.IndexOf("KB")) != -1)
				{
					num = 1024L;
					text = text.Substring(0, length);
				}
				else if ((length = text.IndexOf("MB")) != -1)
				{
					num = 1048576L;
					text = text.Substring(0, length);
				}
				else if ((length = text.IndexOf("GB")) != -1)
				{
					num = 1073741824L;
					text = text.Substring(0, length);
				}
				if (text != null)
				{
					text = text.Trim();
					long num2;
					if (SystemInfo.TryParse(text, out num2))
					{
						return num2 * num;
					}
					LogLog.Error(OptionConverter.declaringType, "OptionConverter: [" + text + "] is not in the correct file size syntax.");
				}
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0001DC98 File Offset: 0x0001BE98
		public static object ConvertStringTo(Type target, string txt)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			object result;
			if (typeof(string) == target || typeof(object) == target)
			{
				result = txt;
			}
			else
			{
				IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(target);
				if (convertFrom != null && convertFrom.CanConvertFrom(typeof(string)))
				{
					result = convertFrom.ConvertFrom(txt);
				}
				else if (target.IsEnum)
				{
					result = OptionConverter.ParseEnum(target, txt, true);
				}
				else
				{
					MethodInfo method = target.GetMethod("Parse", new Type[]
					{
						typeof(string)
					});
					if (method != null)
					{
						result = method.Invoke(null, BindingFlags.InvokeMethod, null, new object[]
						{
							txt
						}, CultureInfo.InvariantCulture);
					}
					else
					{
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0001DDA0 File Offset: 0x0001BFA0
		public static bool CanConvertTypeTo(Type sourceType, Type targetType)
		{
			bool result;
			if (sourceType == null || targetType == null)
			{
				result = false;
			}
			else if (targetType.IsAssignableFrom(sourceType))
			{
				result = true;
			}
			else
			{
				IConvertTo convertTo = ConverterRegistry.GetConvertTo(sourceType, targetType);
				if (convertTo != null)
				{
					if (convertTo.CanConvertTo(targetType))
					{
						return true;
					}
				}
				IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(targetType);
				if (convertFrom != null)
				{
					if (convertFrom.CanConvertFrom(sourceType))
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0001DE30 File Offset: 0x0001C030
		public static object ConvertTypeTo(object sourceInstance, Type targetType)
		{
			Type type = sourceInstance.GetType();
			if (!targetType.IsAssignableFrom(type))
			{
				IConvertTo convertTo = ConverterRegistry.GetConvertTo(type, targetType);
				if (convertTo != null)
				{
					if (convertTo.CanConvertTo(targetType))
					{
						return convertTo.ConvertTo(sourceInstance, targetType);
					}
				}
				IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(targetType);
				if (convertFrom != null)
				{
					if (convertFrom.CanConvertFrom(type))
					{
						return convertFrom.ConvertFrom(sourceInstance);
					}
				}
				throw new ArgumentException(string.Concat(new string[]
				{
					"Cannot convert source object [",
					sourceInstance.ToString(),
					"] to target type [",
					targetType.Name,
					"]"
				}), "sourceInstance");
			}
			return sourceInstance;
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0001DF08 File Offset: 0x0001C108
		public static object InstantiateByClassName(string className, Type superClass, object defaultValue)
		{
			if (className != null)
			{
				try
				{
					Type typeFromString = SystemInfo.GetTypeFromString(className, true, true);
					if (!superClass.IsAssignableFrom(typeFromString))
					{
						LogLog.Error(OptionConverter.declaringType, string.Concat(new string[]
						{
							"OptionConverter: A [",
							className,
							"] object is not assignable to a [",
							superClass.FullName,
							"] variable."
						}));
						return defaultValue;
					}
					return Activator.CreateInstance(typeFromString);
				}
				catch (Exception exception)
				{
					LogLog.Error(OptionConverter.declaringType, "Could not instantiate class [" + className + "].", exception);
				}
			}
			return defaultValue;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0001DFC4 File Offset: 0x0001C1C4
		public static string SubstituteVariables(string value, IDictionary props)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2;
			for (;;)
			{
				num2 = value.IndexOf("${", num);
				if (num2 == -1)
				{
					break;
				}
				stringBuilder.Append(value.Substring(num, num2 - num));
				int num3 = value.IndexOf('}', num2);
				if (num3 == -1)
				{
					goto Block_3;
				}
				num2 += 2;
				string key = value.Substring(num2, num3 - num2);
				string text = props[key] as string;
				if (text != null)
				{
					stringBuilder.Append(text);
				}
				num = num3 + 1;
			}
			string result;
			if (num == 0)
			{
				result = value;
			}
			else
			{
				stringBuilder.Append(value.Substring(num, value.Length - num));
				result = stringBuilder.ToString();
			}
			return result;
			Block_3:
			throw new LogException(string.Concat(new object[]
			{
				"[",
				value,
				"] has no closing brace. Opening brace at position [",
				num2,
				"]"
			}));
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001E0E8 File Offset: 0x0001C2E8
		private static object ParseEnum(Type enumType, string value, bool ignoreCase)
		{
			return Enum.Parse(enumType, value, ignoreCase);
		}

		// Token: 0x040002CF RID: 719
		private const string DELIM_START = "${";

		// Token: 0x040002D0 RID: 720
		private const char DELIM_STOP = '}';

		// Token: 0x040002D1 RID: 721
		private const int DELIM_START_LEN = 2;

		// Token: 0x040002D2 RID: 722
		private const int DELIM_STOP_LEN = 1;

		// Token: 0x040002D3 RID: 723
		private static readonly Type declaringType = typeof(OptionConverter);
	}
}
