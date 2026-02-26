using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;

namespace log4net.Util
{
	// Token: 0x02000100 RID: 256
	public sealed class NativeError
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x0001D6C8 File Offset: 0x0001B8C8
		private NativeError(int number, string message)
		{
			this.m_number = number;
			this.m_message = message;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
		public int Number
		{
			get
			{
				return this.m_number;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x0001D6FC File Offset: 0x0001B8FC
		public string Message
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0001D714 File Offset: 0x0001B914
		[SecuritySafeCritical]
		public static NativeError GetLastError()
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			return new NativeError(lastWin32Error, NativeError.GetErrorMessage(lastWin32Error));
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0001D738 File Offset: 0x0001B938
		public static NativeError GetError(int number)
		{
			return new NativeError(number, NativeError.GetErrorMessage(number));
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0001D758 File Offset: 0x0001B958
		[SecuritySafeCritical]
		public static string GetErrorMessage(int messageId)
		{
			int num = 256;
			int num2 = 512;
			int num3 = 4096;
			string text = "";
			IntPtr intPtr = 0;
			IntPtr arguments = 0;
			if (messageId != 0)
			{
				int num4 = NativeError.FormatMessage(num | num3 | num2, ref intPtr, messageId, 0, ref text, 255, arguments);
				if (num4 > 0)
				{
					text = text.TrimEnd(new char[]
					{
						'\r',
						'\n'
					});
				}
				else
				{
					text = null;
				}
			}
			else
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "0x{0:x8}", new object[]
			{
				this.Number
			}) + ((this.Message != null) ? (": " + this.Message) : "");
		}

		// Token: 0x0600075E RID: 1886
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int FormatMessage(int dwFlags, ref IntPtr lpSource, int dwMessageId, int dwLanguageId, ref string lpBuffer, int nSize, IntPtr Arguments);

		// Token: 0x040002C3 RID: 707
		private int m_number;

		// Token: 0x040002C4 RID: 708
		private string m_message;
	}
}
