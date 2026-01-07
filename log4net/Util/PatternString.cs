using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Util.PatternStringConverters;

namespace log4net.Util
{
	// Token: 0x020000E8 RID: 232
	public class PatternString : IOptionHandler
	{
		// Token: 0x060006B2 RID: 1714 RVA: 0x000146A0 File Offset: 0x000136A0
		static PatternString()
		{
			PatternString.s_globalRulesRegistry.Add("appdomain", typeof(AppDomainPatternConverter));
			PatternString.s_globalRulesRegistry.Add("date", typeof(DatePatternConverter));
			PatternString.s_globalRulesRegistry.Add("env", typeof(EnvironmentPatternConverter));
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

		// Token: 0x060006B3 RID: 1715 RVA: 0x000147FE File Offset: 0x000137FE
		public PatternString()
		{
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00014811 File Offset: 0x00013811
		public PatternString(string pattern)
		{
			this.m_pattern = pattern;
			this.ActivateOptions();
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00014831 File Offset: 0x00013831
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00014839 File Offset: 0x00013839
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

		// Token: 0x060006B7 RID: 1719 RVA: 0x00014842 File Offset: 0x00013842
		public virtual void ActivateOptions()
		{
			this.m_head = this.CreatePatternParser(this.m_pattern).Parse();
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001485C File Offset: 0x0001385C
		private PatternParser CreatePatternParser(string pattern)
		{
			PatternParser patternParser = new PatternParser(pattern);
			foreach (object obj in PatternString.s_globalRulesRegistry)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				patternParser.PatternConverters.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
			foreach (object obj2 in this.m_instanceRulesRegistry)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				patternParser.PatternConverters[dictionaryEntry2.Key] = dictionaryEntry2.Value;
			}
			return patternParser;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00014934 File Offset: 0x00013934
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

		// Token: 0x060006BA RID: 1722 RVA: 0x0001496C File Offset: 0x0001396C
		public string Format()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.Format(stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00014991 File Offset: 0x00013991
		public void AddConverter(PatternString.ConverterInfo converterInfo)
		{
			this.AddConverter(converterInfo.Name, converterInfo.Type);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000149A8 File Offset: 0x000139A8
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
			if (!typeof(PatternConverter).IsAssignableFrom(type))
			{
				throw new ArgumentException("The converter type specified [" + type + "] must be a subclass of log4net.Util.PatternConverter", "type");
			}
			this.m_instanceRulesRegistry[name] = type;
		}

		// Token: 0x04000269 RID: 617
		private static Hashtable s_globalRulesRegistry = new Hashtable(15);

		// Token: 0x0400026A RID: 618
		private string m_pattern;

		// Token: 0x0400026B RID: 619
		private PatternConverter m_head;

		// Token: 0x0400026C RID: 620
		private Hashtable m_instanceRulesRegistry = new Hashtable();

		// Token: 0x020000E9 RID: 233
		public sealed class ConverterInfo
		{
			// Token: 0x1700016C RID: 364
			// (get) Token: 0x060006BE RID: 1726 RVA: 0x00014A13 File Offset: 0x00013A13
			// (set) Token: 0x060006BF RID: 1727 RVA: 0x00014A1B File Offset: 0x00013A1B
			public string Name
			{
				get
				{
					return this.m_name;
				}
				set
				{
					this.m_name = value;
				}
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00014A24 File Offset: 0x00013A24
			// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00014A2C File Offset: 0x00013A2C
			public Type Type
			{
				get
				{
					return this.m_type;
				}
				set
				{
					this.m_type = value;
				}
			}

			// Token: 0x0400026D RID: 621
			private string m_name;

			// Token: 0x0400026E RID: 622
			private Type m_type;
		}
	}
}
