using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000092 RID: 146
	internal sealed class ExceptionPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x00012D01 File Offset: 0x00010F01
		public ExceptionPatternConverter()
		{
			this.IgnoresException = false;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00012D14 File Offset: 0x00010F14
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent.ExceptionObject != null && this.Option != null && this.Option.Length > 0)
			{
				string text = this.Option.ToLower();
				if (text != null)
				{
					if (!(text == "message"))
					{
						if (!(text == "source"))
						{
							if (!(text == "stacktrace"))
							{
								if (!(text == "targetsite"))
								{
									if (text == "helplink")
									{
										PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.HelpLink);
									}
								}
								else
								{
									PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.TargetSite);
								}
							}
							else
							{
								PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.StackTrace);
							}
						}
						else
						{
							PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.Source);
						}
					}
					else
					{
						PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.Message);
					}
				}
			}
			else
			{
				string exceptionString = loggingEvent.GetExceptionString();
				if (exceptionString != null && exceptionString.Length > 0)
				{
					writer.WriteLine(exceptionString);
				}
			}
		}
	}
}
