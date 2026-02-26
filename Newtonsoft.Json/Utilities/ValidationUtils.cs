using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000069 RID: 105
	internal static class ValidationUtils
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x00019AE4 File Offset: 0x00017CE4
		public static void ArgumentNotNull(object value, string parameterName)
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
		}
	}
}
