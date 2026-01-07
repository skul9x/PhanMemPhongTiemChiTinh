using System;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x02000018 RID: 24
	public sealed class AffixUtility
	{
		// Token: 0x0600012A RID: 298 RVA: 0x00006E20 File Offset: 0x00005E20
		public static string AddPrefix(string word, AffixRule rule)
		{
			foreach (AffixEntry affixEntry in rule.AffixEntries)
			{
				if (word.Length >= affixEntry.ConditionCount)
				{
					int num = 0;
					for (int i = 0; i < affixEntry.ConditionCount; i++)
					{
						int num2 = (int)word[i];
						if ((affixEntry.Condition[num2] & 1 << i) != 1 << i)
						{
							break;
						}
						num++;
					}
					if (num == affixEntry.ConditionCount)
					{
						string str = word.Substring(affixEntry.StripCharacters.Length);
						return affixEntry.AddCharacters + str;
					}
				}
			}
			return word;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00006EFC File Offset: 0x00005EFC
		public static string AddSuffix(string word, AffixRule rule)
		{
			foreach (AffixEntry affixEntry in rule.AffixEntries)
			{
				if (word.Length >= affixEntry.ConditionCount)
				{
					int num = 0;
					for (int i = 0; i < affixEntry.ConditionCount; i++)
					{
						int num2 = (int)word[word.Length - (affixEntry.ConditionCount - i)];
						if ((affixEntry.Condition[num2] & 1 << i) != 1 << i)
						{
							break;
						}
						num++;
					}
					if (num == affixEntry.ConditionCount)
					{
						int length = word.Length - affixEntry.StripCharacters.Length;
						string str = word.Substring(0, length);
						return str + affixEntry.AddCharacters;
					}
				}
			}
			return word;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00006FF8 File Offset: 0x00005FF8
		public static void EncodeConditions(string conditionText, AffixEntry entry)
		{
			for (int i = 0; i < entry.Condition.Length; i++)
			{
				entry.Condition[i] = 0;
			}
			if (conditionText == ".")
			{
				entry.ConditionCount = 0;
				return;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int num = 0;
			char[] array = new char[200];
			int num2 = 0;
			foreach (char c in conditionText)
			{
				if (c == '[')
				{
					flag2 = true;
				}
				else if (c == '^' && flag2)
				{
					flag = true;
				}
				else if (c == ']')
				{
					flag3 = true;
				}
				else if (flag2)
				{
					array[num2] = c;
					num2++;
				}
				else
				{
					flag3 = true;
				}
				if (flag3)
				{
					if (flag2)
					{
						if (flag)
						{
							for (int k = 0; k < entry.Condition.Length; k++)
							{
								entry.Condition[k] = (entry.Condition[k] | 1 << num);
							}
							for (int l = 0; l < num2; l++)
							{
								int num3 = (int)array[l];
								entry.Condition[num3] = (entry.Condition[num3] & ~(1 << num));
							}
						}
						else
						{
							for (int m = 0; m < num2; m++)
							{
								int num4 = (int)array[m];
								entry.Condition[num4] = (entry.Condition[num4] | 1 << num);
							}
						}
						flag2 = false;
						flag = false;
						num2 = 0;
					}
					else if (c == '.')
					{
						for (int n = 0; n < entry.Condition.Length; n++)
						{
							entry.Condition[n] = (entry.Condition[n] | 1 << num);
						}
					}
					else
					{
						int num5 = (int)c;
						entry.Condition[num5] = (entry.Condition[num5] | 1 << num);
					}
					flag3 = false;
					num++;
				}
			}
			entry.ConditionCount = num;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000071C4 File Offset: 0x000061C4
		public static string RemovePrefix(string word, AffixEntry entry)
		{
			int num = word.Length - entry.AddCharacters.Length;
			if (num > 0 && num + entry.StripCharacters.Length >= entry.ConditionCount && word.StartsWith(entry.AddCharacters))
			{
				string text = word.Substring(entry.AddCharacters.Length);
				text = entry.StripCharacters + text;
				int num2 = 0;
				for (int i = 0; i < entry.ConditionCount; i++)
				{
					int num3 = (int)text[i];
					if ((entry.Condition[num3] & 1 << i) == 1 << i)
					{
						num2++;
					}
				}
				if (num2 == entry.ConditionCount)
				{
					return text;
				}
			}
			return word;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00007274 File Offset: 0x00006274
		public static string RemoveSuffix(string word, AffixEntry entry)
		{
			int num = word.Length - entry.AddCharacters.Length;
			if (num > 0 && num + entry.StripCharacters.Length >= entry.ConditionCount && word.EndsWith(entry.AddCharacters))
			{
				string text = word.Substring(0, num);
				text += entry.StripCharacters;
				int num2 = 0;
				for (int i = 0; i < entry.ConditionCount; i++)
				{
					int num3 = (int)text[text.Length - (entry.ConditionCount - i)];
					if ((entry.Condition[num3] & 1 << i) == 1 << i)
					{
						num2++;
					}
				}
				if (num2 == entry.ConditionCount)
				{
					return text;
				}
			}
			return word;
		}
	}
}
