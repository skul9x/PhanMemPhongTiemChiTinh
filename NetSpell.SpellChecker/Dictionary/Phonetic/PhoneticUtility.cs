using System;
using System.Globalization;

namespace NetSpell.SpellChecker.Dictionary.Phonetic
{
	// Token: 0x0200000D RID: 13
	public sealed class PhoneticUtility
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00004DF0 File Offset: 0x00003DF0
		private PhoneticUtility()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004E04 File Offset: 0x00003E04
		public static void EncodeRule(string ruleText, ref PhoneticRule rule)
		{
			for (int i = 0; i < rule.Condition.Length; i++)
			{
				rule.Condition[i] = 0;
			}
			bool flag = false;
			bool flag2 = false;
			char[] array = new char[200];
			int num = 0;
			int j = 0;
			while (j < ruleText.Length)
			{
				char c = ruleText[j];
				char c2 = c;
				switch (c2)
				{
				case '$':
					rule.EndOnly = true;
					break;
				case '%':
				case '&':
				case '\'':
				case '*':
				case '+':
				case ',':
				case '.':
				case '/':
				case ':':
				case ';':
					goto IL_111;
				case '(':
					flag = true;
					break;
				case ')':
					flag2 = true;
					break;
				case '-':
					rule.ConsumeCount++;
					break;
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
					rule.Priority = int.Parse(c.ToString(CultureInfo.CurrentUICulture));
					break;
				case '<':
					rule.ReplaceMode = true;
					break;
				default:
					if (c2 != '^')
					{
						goto IL_111;
					}
					rule.BeginningOnly = true;
					break;
				}
				IL_124:
				if (flag2)
				{
					if (flag)
					{
						for (int k = 0; k < num; k++)
						{
							int num2 = (int)array[k];
							rule.Condition[num2] = (rule.Condition[num2] | 1 << rule.ConditionCount);
						}
						flag = false;
						num = 0;
					}
					else
					{
						int num3 = (int)c;
						rule.Condition[num3] = (rule.Condition[num3] | 1 << rule.ConditionCount);
					}
					flag2 = false;
					rule.ConditionCount++;
				}
				j++;
				continue;
				IL_111:
				if (flag)
				{
					array[num] = c;
					num++;
					goto IL_124;
				}
				flag2 = true;
				goto IL_124;
			}
		}
	}
}
