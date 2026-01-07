using System;
using System.Collections;
using System.IO;
using log4net.Core;
using log4net.Layout.Pattern;
using log4net.Util;
using log4net.Util.PatternStringConverters;

namespace log4net.Layout
{
	// Token: 0x020000AE RID: 174
	public class PatternLayout : LayoutSkeleton
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x0000F4A8 File Offset: 0x0000E4A8
		static PatternLayout()
		{
			PatternLayout.s_globalRulesRegistry.Add("literal", typeof(LiteralPatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("newline", typeof(NewLinePatternConverter));
			PatternLayout.s_globalRulesRegistry.Add("n", typeof(NewLinePatternConverter));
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

		// Token: 0x060004AF RID: 1199 RVA: 0x0000F8F4 File Offset: 0x0000E8F4
		public PatternLayout() : this("%message%newline")
		{
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0000F901 File Offset: 0x0000E901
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

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000F93B File Offset: 0x0000E93B
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0000F943 File Offset: 0x0000E943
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

		// Token: 0x060004B3 RID: 1203 RVA: 0x0000F94C File Offset: 0x0000E94C
		protected virtual PatternParser CreatePatternParser(string pattern)
		{
			PatternParser patternParser = new PatternParser(pattern);
			foreach (object obj in PatternLayout.s_globalRulesRegistry)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				patternParser.PatternConverters[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
			foreach (object obj2 in this.m_instanceRulesRegistry)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				patternParser.PatternConverters[dictionaryEntry2.Key] = dictionaryEntry2.Value;
			}
			return patternParser;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000FA24 File Offset: 0x0000EA24
		public override void ActivateOptions()
		{
			this.m_head = this.CreatePatternParser(this.m_pattern).Parse();
			for (PatternConverter patternConverter = this.m_head; patternConverter != null; patternConverter = patternConverter.Next)
			{
				PatternLayoutConverter patternLayoutConverter = patternConverter as PatternLayoutConverter;
				if (patternLayoutConverter != null && !patternLayoutConverter.IgnoresException)
				{
					this.IgnoresException = false;
					return;
				}
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0000FA78 File Offset: 0x0000EA78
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

		// Token: 0x060004B6 RID: 1206 RVA: 0x0000FABC File Offset: 0x0000EABC
		public void AddConverter(PatternLayout.ConverterInfo converterInfo)
		{
			this.AddConverter(converterInfo.Name, converterInfo.Type);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0000FAD0 File Offset: 0x0000EAD0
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

		// Token: 0x040001D2 RID: 466
		public const string DefaultConversionPattern = "%message%newline";

		// Token: 0x040001D3 RID: 467
		public const string DetailConversionPattern = "%timestamp [%thread] %level %logger %ndc - %message%newline";

		// Token: 0x040001D4 RID: 468
		private static Hashtable s_globalRulesRegistry = new Hashtable(45);

		// Token: 0x040001D5 RID: 469
		private string m_pattern;

		// Token: 0x040001D6 RID: 470
		private PatternConverter m_head;

		// Token: 0x040001D7 RID: 471
		private Hashtable m_instanceRulesRegistry = new Hashtable();

		// Token: 0x020000AF RID: 175
		public sealed class ConverterInfo
		{
			// Token: 0x1700010B RID: 267
			// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000FB3B File Offset: 0x0000EB3B
			// (set) Token: 0x060004BA RID: 1210 RVA: 0x0000FB43 File Offset: 0x0000EB43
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

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x060004BB RID: 1211 RVA: 0x0000FB4C File Offset: 0x0000EB4C
			// (set) Token: 0x060004BC RID: 1212 RVA: 0x0000FB54 File Offset: 0x0000EB54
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

			// Token: 0x040001D8 RID: 472
			private string m_name;

			// Token: 0x040001D9 RID: 473
			private Type m_type;
		}
	}
}
