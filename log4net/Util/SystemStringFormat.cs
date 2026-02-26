using System;
using System.Text;

namespace log4net.Util
{
	// Token: 0x02000110 RID: 272
	public sealed class SystemStringFormat
	{
		// Token: 0x060007FB RID: 2043 RVA: 0x0001FC48 File Offset: 0x0001DE48
		public SystemStringFormat(IFormatProvider provider, string format, params object[] args)
		{
			this.m_provider = provider;
			this.m_format = format;
			this.m_args = args;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0001FC68 File Offset: 0x0001DE68
		public override string ToString()
		{
			return SystemStringFormat.StringFormat(this.m_provider, this.m_format, this.m_args);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0001FC94 File Offset: 0x0001DE94
		private static string StringFormat(IFormatProvider provider, string format, params object[] args)
		{
			string result;
			try
			{
				if (format == null)
				{
					result = null;
				}
				else if (args == null)
				{
					result = format;
				}
				else
				{
					result = string.Format(provider, format, args);
				}
			}
			catch (Exception ex)
			{
				LogLog.Warn(SystemStringFormat.declaringType, "Exception while rendering format [" + format + "]", ex);
				result = SystemStringFormat.StringFormatError(ex, format, args);
			}
			return result;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		private static string StringFormatError(Exception formatException, string format, object[] args)
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder("<log4net.Error>");
				if (formatException != null)
				{
					stringBuilder.Append("Exception during StringFormat: ").Append(formatException.Message);
				}
				else
				{
					stringBuilder.Append("Exception during StringFormat");
				}
				stringBuilder.Append(" <format>").Append(format).Append("</format>");
				stringBuilder.Append("<args>");
				SystemStringFormat.RenderArray(args, stringBuilder);
				stringBuilder.Append("</args>");
				stringBuilder.Append("</log4net.Error>");
				result = stringBuilder.ToString();
			}
			catch (Exception exception)
			{
				LogLog.Error(SystemStringFormat.declaringType, "INTERNAL ERROR during StringFormat error handling", exception);
				result = "<log4net.Error>Exception during StringFormat. See Internal Log.</log4net.Error>";
			}
			return result;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0001FDD8 File Offset: 0x0001DFD8
		private static void RenderArray(Array array, StringBuilder buffer)
		{
			if (array == null)
			{
				buffer.Append(SystemInfo.NullText);
			}
			else if (array.Rank != 1)
			{
				buffer.Append(array.ToString());
			}
			else
			{
				buffer.Append("{");
				int length = array.Length;
				if (length > 0)
				{
					SystemStringFormat.RenderObject(array.GetValue(0), buffer);
					for (int i = 1; i < length; i++)
					{
						buffer.Append(", ");
						SystemStringFormat.RenderObject(array.GetValue(i), buffer);
					}
				}
				buffer.Append("}");
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0001FE8C File Offset: 0x0001E08C
		private static void RenderObject(object obj, StringBuilder buffer)
		{
			if (obj == null)
			{
				buffer.Append(SystemInfo.NullText);
			}
			else
			{
				try
				{
					buffer.Append(obj);
				}
				catch (Exception ex)
				{
					buffer.Append("<Exception: ").Append(ex.Message).Append(">");
				}
			}
		}

		// Token: 0x040002EC RID: 748
		private readonly IFormatProvider m_provider;

		// Token: 0x040002ED RID: 749
		private readonly string m_format;

		// Token: 0x040002EE RID: 750
		private readonly object[] m_args;

		// Token: 0x040002EF RID: 751
		private static readonly Type declaringType = typeof(SystemStringFormat);
	}
}
