using System;
using System.Collections;
using System.IO;
using log4net.Core;
using log4net.Layout.Pattern;
using log4net.Util;
using log4net.Util.PatternStringConverters;

namespace log4net.Layout
{
	// Token: 0x020000A7 RID: 167
	public class PatternLayout : LayoutSkeleton
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x00013604 File Offset: 0x00011804
		static PatternLayout()
		{
			PatternLayout.s_globalRulesRegistry.Add("literal", typeof(LiteralPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("newline", typeof(NewLinePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("n", typeof(NewLinePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("aspnet-cache", typeof(AspNetCachePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("aspnet-context", typeof(AspNetContextPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("aspnet-request", typeof(AspNetRequestPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("aspnet-session", typeof(AspNetSessionPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("c", typeof(LoggerPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("logger", typeof(LoggerPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("C", typeof(TypeNamePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("class", typeof(TypeNamePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("type", typeof(TypeNamePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("d", typeof(log4net.Layout.Pattern.DatePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("date", typeof(log4net.Layout.Pattern.DatePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("exception", typeof(ExceptionPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("F", typeof(FileLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("file", typeof(FileLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("l", typeof(FullLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("location", typeof(FullLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("L", typeof(LineLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("line", typeof(LineLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("m", typeof(MessagePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("message", typeof(MessagePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("M", typeof(MethodLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("method", typeof(MethodLocationPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("p", typeof(LevelPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("level", typeof(LevelPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("P", typeof(log4net.Layout.Pattern.PropertyPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("property", typeof(log4net.Layout.Pattern.PropertyPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("properties", typeof(log4net.Layout.Pattern.PropertyPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("r", typeof(RelativeTimePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("timestamp", typeof(RelativeTimePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("stacktrace", typeof(StackTracePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("stacktracedetail", typeof(StackTraceDetailPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("t", typeof(ThreadPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("thread", typeof(ThreadPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("x", typeof(NdcPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("ndc", typeof(NdcPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("X", typeof(log4net.Layout.Pattern.PropertyPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("mdc", typeof(log4net.Layout.Pattern.PropertyPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("a", typeof(log4net.Layout.Pattern.AppDomainPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("appdomain", typeof(log4net.Layout.Pattern.AppDomainPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("u", typeof(log4net.Layout.Pattern.IdentityPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("identity", typeof(log4net.Layout.Pattern.IdentityPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("utcdate", typeof(log4net.Layout.Pattern.UtcDatePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("utcDate", typeof(log4net.Layout.Pattern.UtcDatePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("UtcDate", typeof(log4net.Layout.Pattern.UtcDatePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("w", typeof(log4net.Layout.Pattern.UserNamePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("username", typeof(log4net.Layout.Pattern.UserNamePatternConverter));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00013B18 File Offset: 0x00011D18
		public PatternLayout() : this("%message%newline")
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00013B28 File Offset: 0x00011D28
		public PatternLayout(string pattern)
		{
			this.IgnoresException = true;
			this.m_pattern = pattern;
			if (this.m_pattern == null)
			{
				this.m_pattern = "%message%newline";
			}
			this.ActivateOptions();
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00013B7C File Offset: 0x00011D7C
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00013B94 File Offset: 0x00011D94
		public string ConversionPattern
		{
			get
			{
				return this.m_pattern;
			}
			set
			{
				this.m_pattern = value;
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00013BA0 File Offset: 0x00011DA0
		protected virtual PatternParser CreatePatternParser(string pattern)
		{
			PatternParser patternParser = new PatternParser(pattern);
			foreach (object obj in PatternLayout.s_globalRulesRegistry)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				ConverterInfo converterInfo = new ConverterInfo();
				converterInfo.Name = (string)dictionaryEntry.Key;
				converterInfo.Type = (Type)dictionaryEntry.Value;
				patternParser.PatternConverters[dictionaryEntry.Key] = converterInfo;
			}
			foreach (object obj2 in this.m_instanceRulesRegistry)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				patternParser.PatternConverters[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
			return patternParser;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00013CC8 File Offset: 0x00011EC8
		public override void ActivateOptions()
		{
			this.m_head = this.CreatePatternParser(this.m_pattern).Parse();
			for (PatternConverter patternConverter = this.m_head; patternConverter != null; patternConverter = patternConverter.Next)
			{
				PatternLayoutConverter patternLayoutConverter = patternConverter as PatternLayoutConverter;
				if (patternLayoutConverter != null)
				{
					if (!patternLayoutConverter.IgnoresException)
					{
						this.IgnoresException = false;
						break;
					}
				}
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00013D30 File Offset: 0x00011F30
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			for (PatternConverter patternConverter = this.m_head; patternConverter != null; patternConverter = patternConverter.Next)
			{
				patternConverter.Format(writer, loggingEvent);
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00013D94 File Offset: 0x00011F94
		public void AddConverter(ConverterInfo converterInfo)
		{
			if (converterInfo == null)
			{
				throw new ArgumentNullException("converterInfo");
			}
			if (!typeof(PatternConverter).IsAssignableFrom(converterInfo.Type))
			{
				throw new ArgumentException("The converter type specified [" + converterInfo.Type + "] must be a subclass of log4net.Util.PatternConverter", "converterInfo");
			}
			this.m_instanceRulesRegistry[converterInfo.Name] = converterInfo;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00013E08 File Offset: 0x00012008
		public void AddConverter(string name, Type type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.AddConverter(new ConverterInfo
			{
				Name = name,
				Type = type
			});
		}

		// Token: 0x04000207 RID: 519
		public const string DefaultConversionPattern = "%message%newline";

		// Token: 0x04000208 RID: 520
		public const string DetailConversionPattern = "%timestamp [%thread] %level %logger %ndc - %message%newline";

		// Token: 0x04000209 RID: 521
		private static Hashtable s_globalRulesRegistry = new Hashtable(45);

		// Token: 0x0400020A RID: 522
		private string m_pattern;

		// Token: 0x0400020B RID: 523
		private PatternConverter m_head;

		// Token: 0x0400020C RID: 524
		private Hashtable m_instanceRulesRegistry = new Hashtable();
	}
}
