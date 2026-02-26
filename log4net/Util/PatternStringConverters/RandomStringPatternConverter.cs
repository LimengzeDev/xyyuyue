using System;
using System.IO;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000E0 RID: 224
	internal sealed class RandomStringPatternConverter : PatternConverter, IOptionHandler
	{
		// Token: 0x0600065D RID: 1629 RVA: 0x0001A078 File Offset: 0x00018278
		public void ActivateOptions()
		{
			string option = this.Option;
			if (option != null && option.Length > 0)
			{
				int length;
				if (SystemInfo.TryParse(option, out length))
				{
					this.m_length = length;
				}
				else
				{
					LogLog.Error(RandomStringPatternConverter.declaringType, "RandomStringPatternConverter: Could not convert Option [" + option + "] to Length Int32");
				}
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001A0DC File Offset: 0x000182DC
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				lock (RandomStringPatternConverter.s_random)
				{
					for (int i = 0; i < this.m_length; i++)
					{
						int num = RandomStringPatternConverter.s_random.Next(36);
						if (num < 26)
						{
							char value = (char)(65 + num);
							writer.Write(value);
						}
						else if (num < 36)
						{
							char value = (char)(48 + (num - 26));
							writer.Write(value);
						}
						else
						{
							writer.Write('X');
						}
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(RandomStringPatternConverter.declaringType, "Error occurred while converting.", exception);
			}
		}

		// Token: 0x0400028D RID: 653
		private static readonly Random s_random = new Random();

		// Token: 0x0400028E RID: 654
		private int m_length = 4;

		// Token: 0x0400028F RID: 655
		private static readonly Type declaringType = typeof(RandomStringPatternConverter);
	}
}
