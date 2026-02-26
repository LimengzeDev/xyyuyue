using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Util.PatternStringConverters;

namespace log4net.Util
{
	// Token: 0x02000108 RID: 264
	public class PatternString : IOptionHandler
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x0001E738 File Offset: 0x0001C938
		static PatternString()
		{
			PatternString.s_globalRulesRegistry.Add("appdomain", typeof(AppDomainPatternConverter));
			PatternString.s_globalRulesRegistry.Add("date", typeof(DatePatternConverter));
			PatternString.s_globalRulesRegistry.Add("env", typeof(EnvironmentPatternConverter));
			PatternString.s_globalRulesRegistry.Add("envFolderPath", typeof(EnvironmentFolderPathPatternConverter));
			PatternString.s_globalRulesRegistry.Add("identity", typeof(IdentityPatternConverter));
			PatternString.s_globalRulesRegistry.Add("literal", typeof(LiteralPatternConverter));
			PatternString.s_globalRulesRegistry.Add("newline", typeof(NewLinePatternConverter));
			PatternString.s_globalRulesRegistry.Add("processid", typeof(ProcessIdPatternConverter));
			PatternString.s_globalRulesRegistry.Add("property", typeof(PropertyPatternConverter));
			PatternString.s_globalRulesRegistry.Add("random", typeof(RandomStringPatternConverter));
			PatternString.s_globalRulesRegistry.Add("username", typeof(UserNamePatternConverter));
			PatternString.s_globalRulesRegistry.Add("utcdate", typeof(UtcDatePatternConverter));
			PatternString.s_globalRulesRegistry.Add("utcDate", typeof(UtcDatePatternConverter));
			PatternString.s_globalRulesRegistry.Add("UtcDate", typeof(UtcDatePatternConverter));
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0001E8BE File Offset: 0x0001CABE
		public PatternString()
		{
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001E8D4 File Offset: 0x0001CAD4
		public PatternString(string pattern)
		{
			this.m_pattern = pattern;
			this.ActivateOptions();
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0001E8F8 File Offset: 0x0001CAF8
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x0001E910 File Offset: 0x0001CB10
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

		// Token: 0x06000799 RID: 1945 RVA: 0x0001E91A File Offset: 0x0001CB1A
		public virtual void ActivateOptions()
		{
			this.m_head = this.CreatePatternParser(this.m_pattern).Parse();
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0001E934 File Offset: 0x0001CB34
		private PatternParser CreatePatternParser(string pattern)
		{
			PatternParser patternParser = new PatternParser(pattern);
			foreach (object obj in PatternString.s_globalRulesRegistry)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				ConverterInfo converterInfo = new ConverterInfo();
				converterInfo.Name = (string)dictionaryEntry.Key;
				converterInfo.Type = (Type)dictionaryEntry.Value;
				patternParser.PatternConverters.Add(dictionaryEntry.Key, converterInfo);
			}
			foreach (object obj2 in this.m_instanceRulesRegistry)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				patternParser.PatternConverters[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
			return patternParser;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0001EA5C File Offset: 0x0001CC5C
		public void Format(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			for (PatternConverter patternConverter = this.m_head; patternConverter != null; patternConverter = patternConverter.Next)
			{
				patternConverter.Format(writer, null);
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001EAA8 File Offset: 0x0001CCA8
		public string Format()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.Format(stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001EAD4 File Offset: 0x0001CCD4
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

		// Token: 0x0600079E RID: 1950 RVA: 0x0001EB48 File Offset: 0x0001CD48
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

		// Token: 0x040002DB RID: 731
		private static Hashtable s_globalRulesRegistry = new Hashtable(15);

		// Token: 0x040002DC RID: 732
		private string m_pattern;

		// Token: 0x040002DD RID: 733
		private PatternConverter m_head;

		// Token: 0x040002DE RID: 734
		private Hashtable m_instanceRulesRegistry = new Hashtable();
	}
}
