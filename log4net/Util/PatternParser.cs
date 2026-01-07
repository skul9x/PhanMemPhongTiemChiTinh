using System;
using System.Collections;
using System.Globalization;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F5 RID: 245
	public sealed class PatternParser
	{
		// Token: 0x06000706 RID: 1798 RVA: 0x000152FB File Offset: 0x000142FB
		public PatternParser(string pattern)
		{
			this.m_pattern = pattern;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00015318 File Offset: 0x00014318
		public PatternConverter Parse()
		{
			string[] matches = this.BuildCache();
			this.ParseInternal(this.m_pattern, matches);
			return this.m_head;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0001533F File Offset: 0x0001433F
		public Hashtable PatternConverters
		{
			get
			{
				return this.m_patternConverters;
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00015348 File Offset: 0x00014348
		private string[] BuildCache()
		{
			string[] array = new string[this.m_patternConverters.Keys.Count];
			this.m_patternConverters.Keys.CopyTo(array, 0);
			Array.Sort(array, 0, array.Length, PatternParser.StringLengthComparer.Instance);
			return array;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00015390 File Offset: 0x00014390
		private void ParseInternal(string pattern, string[] matches)
		{
			int i = 0;
			while (i < pattern.Length)
			{
				int num = pattern.IndexOf('%', i);
				if (num < 0 || num == pattern.Length - 1)
				{
					this.ProcessLiteral(pattern.Substring(i));
					i = pattern.Length;
				}
				else if (pattern[num + 1] == '%')
				{
					this.ProcessLiteral(pattern.Substring(i, num - i + 1));
					i = num + 2;
				}
				else
				{
					this.ProcessLiteral(pattern.Substring(i, num - i));
					i = num + 1;
					FormattingInfo formattingInfo = new FormattingInfo();
					if (i < pattern.Length && pattern[i] == '-')
					{
						formattingInfo.LeftAlign = true;
						i++;
					}
					while (i < pattern.Length && char.IsDigit(pattern[i]))
					{
						if (formattingInfo.Min < 0)
						{
							formattingInfo.Min = 0;
						}
						formattingInfo.Min = formattingInfo.Min * 10 + int.Parse(pattern[i].ToString(CultureInfo.InvariantCulture), NumberFormatInfo.InvariantInfo);
						i++;
					}
					if (i < pattern.Length && pattern[i] == '.')
					{
						i++;
					}
					while (i < pattern.Length && char.IsDigit(pattern[i]))
					{
						if (formattingInfo.Max == 2147483647)
						{
							formattingInfo.Max = 0;
						}
						formattingInfo.Max = formattingInfo.Max * 10 + int.Parse(pattern[i].ToString(CultureInfo.InvariantCulture), NumberFormatInfo.InvariantInfo);
						i++;
					}
					int num2 = pattern.Length - i;
					for (int j = 0; j < matches.Length; j++)
					{
						if (matches[j].Length <= num2 && string.Compare(pattern, i, matches[j], 0, matches[j].Length, false, CultureInfo.InvariantCulture) == 0)
						{
							i += matches[j].Length;
							string option = null;
							if (i < pattern.Length && pattern[i] == '{')
							{
								i++;
								int num3 = pattern.IndexOf('}', i);
								if (num3 >= 0)
								{
									option = pattern.Substring(i, num3 - i);
									i = num3 + 1;
								}
							}
							this.ProcessConverter(matches[j], option, formattingInfo);
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000155B9 File Offset: 0x000145B9
		private void ProcessLiteral(string text)
		{
			if (text.Length > 0)
			{
				this.ProcessConverter("literal", text, new FormattingInfo());
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000155D8 File Offset: 0x000145D8
		private void ProcessConverter(string converterName, string option, FormattingInfo formattingInfo)
		{
			LogLog.Debug(string.Concat(new object[]
			{
				"PatternParser: Converter [",
				converterName,
				"] Option [",
				option,
				"] Format [min=",
				formattingInfo.Min,
				",max=",
				formattingInfo.Max,
				",leftAlign=",
				formattingInfo.LeftAlign,
				"]"
			}));
			Type type = (Type)this.m_patternConverters[converterName];
			if (type == null)
			{
				LogLog.Error("PatternParser: Unknown converter name [" + converterName + "] in conversion pattern.");
				return;
			}
			PatternConverter patternConverter = null;
			try
			{
				patternConverter = (PatternConverter)Activator.CreateInstance(type);
			}
			catch (Exception ex)
			{
				LogLog.Error("PatternParser: Failed to create instance of Type [" + type.FullName + "] using default constructor. Exception: " + ex.ToString());
			}
			patternConverter.FormattingInfo = formattingInfo;
			patternConverter.Option = option;
			IOptionHandler optionHandler = patternConverter as IOptionHandler;
			if (optionHandler != null)
			{
				optionHandler.ActivateOptions();
			}
			this.AddConverter(patternConverter);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000156FC File Offset: 0x000146FC
		private void AddConverter(PatternConverter pc)
		{
			if (this.m_head == null)
			{
				this.m_tail = pc;
				this.m_head = pc;
				return;
			}
			this.m_tail = this.m_tail.SetNext(pc);
		}

		// Token: 0x0400027E RID: 638
		private const char ESCAPE_CHAR = '%';

		// Token: 0x0400027F RID: 639
		private PatternConverter m_head;

		// Token: 0x04000280 RID: 640
		private PatternConverter m_tail;

		// Token: 0x04000281 RID: 641
		private string m_pattern;

		// Token: 0x04000282 RID: 642
		private Hashtable m_patternConverters = new Hashtable();

		// Token: 0x020000F6 RID: 246
		private sealed class StringLengthComparer : IComparer
		{
			// Token: 0x0600070E RID: 1806 RVA: 0x00015734 File Offset: 0x00014734
			private StringLengthComparer()
			{
			}

			// Token: 0x0600070F RID: 1807 RVA: 0x0001573C File Offset: 0x0001473C
			public int Compare(object x, object y)
			{
				string text = x as string;
				string text2 = y as string;
				if (text == null && text2 == null)
				{
					return 0;
				}
				if (text == null)
				{
					return 1;
				}
				if (text2 == null)
				{
					return -1;
				}
				return text2.Length.CompareTo(text.Length);
			}

			// Token: 0x04000283 RID: 643
			public static readonly PatternParser.StringLengthComparer Instance = new PatternParser.StringLengthComparer();
		}
	}
}
