using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the Inflector class
	/// </summary>
	// Token: 0x0200005B RID: 91
	public static class Inflector
	{
		/// <summary>
		/// Initializes the <see cref="T:SubSonic.Inflector" /> class.
		/// </summary>
		// Token: 0x060004BB RID: 1211 RVA: 0x00015434 File Offset: 0x00013634
		static Inflector()
		{
			Inflector.AddPluralRule("$", "s");
			Inflector.AddPluralRule("s$", "s");
			Inflector.AddPluralRule("(ax|test)is$", "$1es");
			Inflector.AddPluralRule("(octop|vir)us$", "$1i");
			Inflector.AddPluralRule("(alias|status)$", "$1es");
			Inflector.AddPluralRule("(bu)s$", "$1ses");
			Inflector.AddPluralRule("(buffal|tomat)o$", "$1oes");
			Inflector.AddPluralRule("([ti])um$", "$1a");
			Inflector.AddPluralRule("sis$", "ses");
			Inflector.AddPluralRule("(?:([^f])fe|([lr])f)$", "$1$2ves");
			Inflector.AddPluralRule("(hive)$", "$1s");
			Inflector.AddPluralRule("([^aeiouy]|qu)y$", "$1ies");
			Inflector.AddPluralRule("(x|ch|ss|sh)$", "$1es");
			Inflector.AddPluralRule("(matr|vert|ind)ix|ex$", "$1ices");
			Inflector.AddPluralRule("([m|l])ouse$", "$1ice");
			Inflector.AddPluralRule("^(ox)$", "$1en");
			Inflector.AddPluralRule("(quiz)$", "$1zes");
			Inflector.AddSingularRule("s$", string.Empty);
			Inflector.AddSingularRule("ss$", "ss");
			Inflector.AddSingularRule("(n)ews$", "$1ews");
			Inflector.AddSingularRule("([ti])a$", "$1um");
			Inflector.AddSingularRule("((a)naly|(b)a|(d)iagno|(p)arenthe|(p)rogno|(s)ynop|(t)he)ses$", "$1$2sis");
			Inflector.AddSingularRule("(^analy)ses$", "$1sis");
			Inflector.AddSingularRule("([^f])ves$", "$1fe");
			Inflector.AddSingularRule("(hive)s$", "$1");
			Inflector.AddSingularRule("(tive)s$", "$1");
			Inflector.AddSingularRule("([lr])ves$", "$1f");
			Inflector.AddSingularRule("([^aeiouy]|qu)ies$", "$1y");
			Inflector.AddSingularRule("(s)eries$", "$1eries");
			Inflector.AddSingularRule("(m)ovies$", "$1ovie");
			Inflector.AddSingularRule("(x|ch|ss|sh)es$", "$1");
			Inflector.AddSingularRule("([m|l])ice$", "$1ouse");
			Inflector.AddSingularRule("(bus)es$", "$1");
			Inflector.AddSingularRule("(o)es$", "$1");
			Inflector.AddSingularRule("(shoe)s$", "$1");
			Inflector.AddSingularRule("(cris|ax|test)es$", "$1is");
			Inflector.AddSingularRule("(octop|vir)i$", "$1us");
			Inflector.AddSingularRule("(alias|status)$", "$1");
			Inflector.AddSingularRule("(alias|status)es$", "$1");
			Inflector.AddSingularRule("^(ox)en", "$1");
			Inflector.AddSingularRule("(vert|ind)ices$", "$1ex");
			Inflector.AddSingularRule("(matr)ices$", "$1ix");
			Inflector.AddSingularRule("(quiz)zes$", "$1");
			Inflector.AddIrregularRule("person", "people");
			Inflector.AddIrregularRule("man", "men");
			Inflector.AddIrregularRule("child", "children");
			Inflector.AddIrregularRule("sex", "sexes");
			Inflector.AddIrregularRule("tax", "taxes");
			Inflector.AddIrregularRule("move", "moves");
			Inflector.AddUnknownCountRule("equipment");
			Inflector.AddUnknownCountRule("information");
			Inflector.AddUnknownCountRule("rice");
			Inflector.AddUnknownCountRule("money");
			Inflector.AddUnknownCountRule("species");
			Inflector.AddUnknownCountRule("series");
			Inflector.AddUnknownCountRule("fish");
			Inflector.AddUnknownCountRule("sheep");
		}

		/// <summary>
		/// Adds the irregular rule.
		/// </summary>
		/// <param name="singular">The singular.</param>
		/// <param name="plural">The plural.</param>
		// Token: 0x060004BC RID: 1212 RVA: 0x00015790 File Offset: 0x00013990
		private static void AddIrregularRule(string singular, string plural)
		{
			Inflector.AddPluralRule(string.Concat(new object[]
			{
				"(",
				singular[0],
				")",
				singular.Substring(1),
				"$"
			}), "$1" + plural.Substring(1));
			Inflector.AddSingularRule(string.Concat(new object[]
			{
				"(",
				plural[0],
				")",
				plural.Substring(1),
				"$"
			}), "$1" + singular.Substring(1));
		}

		/// <summary>
		/// Adds the unknown count rule.
		/// </summary>
		/// <param name="word">The word.</param>
		// Token: 0x060004BD RID: 1213 RVA: 0x00015845 File Offset: 0x00013A45
		private static void AddUnknownCountRule(string word)
		{
			Inflector._uncountables.Add(word.ToLower());
		}

		/// <summary>
		/// Adds the plural rule.
		/// </summary>
		/// <param name="rule">The rule.</param>
		/// <param name="replacement">The replacement.</param>
		// Token: 0x060004BE RID: 1214 RVA: 0x00015857 File Offset: 0x00013A57
		private static void AddPluralRule(string rule, string replacement)
		{
			Inflector._plurals.Add(new Inflector.InflectorRule(rule, replacement));
		}

		/// <summary>
		/// Adds the singular rule.
		/// </summary>
		/// <param name="rule">The rule.</param>
		/// <param name="replacement">The replacement.</param>
		// Token: 0x060004BF RID: 1215 RVA: 0x0001586A File Offset: 0x00013A6A
		private static void AddSingularRule(string rule, string replacement)
		{
			Inflector._singulars.Add(new Inflector.InflectorRule(rule, replacement));
		}

		/// <summary>
		/// Makes the plural.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns></returns>
		// Token: 0x060004C0 RID: 1216 RVA: 0x0001587D File Offset: 0x00013A7D
		public static string MakePlural(string word)
		{
			return Inflector.ApplyRules(Inflector._plurals, word);
		}

		/// <summary>
		/// Makes the singular.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns></returns>
		// Token: 0x060004C1 RID: 1217 RVA: 0x0001588A File Offset: 0x00013A8A
		public static string MakeSingular(string word)
		{
			return Inflector.ApplyRules(Inflector._singulars, word);
		}

		/// <summary>
		/// Applies the rules.
		/// </summary>
		/// <param name="rules">The rules.</param>
		/// <param name="word">The word.</param>
		/// <returns></returns>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00015898 File Offset: 0x00013A98
		private static string ApplyRules(IList<Inflector.InflectorRule> rules, string word)
		{
			string result = word;
			if (!Inflector._uncountables.Contains(word.ToLower()))
			{
				for (int i = rules.Count - 1; i >= 0; i--)
				{
					string text = rules[i].Apply(word);
					if (text != null)
					{
						result = text;
						break;
					}
				}
			}
			return result;
		}

		/// <summary>
		/// Converts the string to title case.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns></returns>
		// Token: 0x060004C3 RID: 1219 RVA: 0x000158FA File Offset: 0x00013AFA
		public static string ToTitleCase(string word)
		{
			return Regex.Replace(Inflector.ToHumanCase(Inflector.AddUnderscores(word)), "\\b([a-z])", (Match match) => match.Captures[0].Value.ToUpper());
		}

		/// <summary>
		/// Converts the string to human case.
		/// </summary>
		/// <param name="lowercaseAndUnderscoredWord">The lowercase and underscored word.</param>
		/// <returns></returns>
		// Token: 0x060004C4 RID: 1220 RVA: 0x0001592E File Offset: 0x00013B2E
		public static string ToHumanCase(string lowercaseAndUnderscoredWord)
		{
			return Inflector.MakeInitialCaps(Regex.Replace(lowercaseAndUnderscoredWord, "_", " "));
		}

		/// <summary>
		/// Converts the string to pascal case.
		/// </summary>
		/// <param name="lowercaseAndUnderscoredWord">The lowercase and underscored word.</param>
		/// <returns></returns>
		// Token: 0x060004C5 RID: 1221 RVA: 0x00015945 File Offset: 0x00013B45
		public static string ToPascalCase(string lowercaseAndUnderscoredWord)
		{
			return Inflector.ToPascalCase(lowercaseAndUnderscoredWord, true);
		}

		/// <summary>
		/// Converts text to pascal case...
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="removeUnderscores">if set to <c>true</c> [remove underscores].</param>
		/// <returns></returns>
		// Token: 0x060004C6 RID: 1222 RVA: 0x00015950 File Offset: 0x00013B50
		public static string ToPascalCase(string text, bool removeUnderscores)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			text = text.Replace("_", " ");
			string separator = removeUnderscores ? string.Empty : "_";
			string[] array = text.Split(new char[]
			{
				' '
			});
			if (array.Length > 1 || Validation.IsUpperCase(array[0]))
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Length > 0)
					{
						string text2 = array[i];
						string text3 = text2.Substring(1);
						if (Validation.IsUpperCase(text3))
						{
							text3 = text3.ToLower(CultureInfo.CurrentUICulture);
						}
						char c = char.ToUpper(text2[0], CultureInfo.CurrentUICulture);
						array[i] = c + text3;
					}
				}
				return string.Join(separator, array);
			}
			return array[0].Substring(0, 1).ToUpper(CultureInfo.CurrentUICulture) + array[0].Substring(1);
		}

		/// <summary>
		/// Converts the string to camel case.
		/// </summary>
		/// <param name="lowercaseAndUnderscoredWord">The lowercase and underscored word.</param>
		/// <returns></returns>
		// Token: 0x060004C7 RID: 1223 RVA: 0x00015A3B File Offset: 0x00013C3B
		public static string ToCamelCase(string lowercaseAndUnderscoredWord)
		{
			return Inflector.MakeInitialLowerCase(Inflector.ToPascalCase(lowercaseAndUnderscoredWord));
		}

		/// <summary>
		/// Adds the underscores.
		/// </summary>
		/// <param name="pascalCasedWord">The pascal cased word.</param>
		/// <returns></returns>
		// Token: 0x060004C8 RID: 1224 RVA: 0x00015A48 File Offset: 0x00013C48
		public static string AddUnderscores(string pascalCasedWord)
		{
			return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1_$2"), "([a-z\\d])([A-Z])", "$1_$2"), "[-\\s]", "_").ToLower();
		}

		/// <summary>
		/// Makes the initial caps.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns></returns>
		// Token: 0x060004C9 RID: 1225 RVA: 0x00015A7D File Offset: 0x00013C7D
		public static string MakeInitialCaps(string word)
		{
			return word.Substring(0, 1).ToUpper() + word.Substring(1).ToLower();
		}

		/// <summary>
		/// Makes the initial lower case.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns></returns>
		// Token: 0x060004CA RID: 1226 RVA: 0x00015A9D File Offset: 0x00013C9D
		public static string MakeInitialLowerCase(string word)
		{
			return word.Substring(0, 1).ToLower() + word.Substring(1);
		}

		/// <summary>
		/// Adds the ordinal suffix.
		/// </summary>
		/// <param name="number">The number.</param>
		/// <returns></returns>
		// Token: 0x060004CB RID: 1227 RVA: 0x00015AB8 File Offset: 0x00013CB8
		public static string AddOrdinalSuffix(string number)
		{
			if (!Utility.IsStringNumeric(number))
			{
				return number;
			}
			int num = int.Parse(number);
			int num2 = num % 100;
			if (num2 >= 11 && num2 <= 13)
			{
				return number + "th";
			}
			switch (num % 10)
			{
			case 1:
				return number + "st";
			case 2:
				return number + "nd";
			case 3:
				return number + "rd";
			default:
				return number + "th";
			}
		}

		/// <summary>
		/// Converts the underscores to dashes.
		/// </summary>
		/// <param name="underscoredWord">The underscored word.</param>
		/// <returns></returns>
		// Token: 0x060004CC RID: 1228 RVA: 0x00015B3B File Offset: 0x00013D3B
		public static string ConvertUnderscoresToDashes(string underscoredWord)
		{
			return underscoredWord.Replace('_', '-');
		}

		// Token: 0x04000294 RID: 660
		private static readonly List<Inflector.InflectorRule> _plurals = new List<Inflector.InflectorRule>();

		// Token: 0x04000295 RID: 661
		private static readonly List<Inflector.InflectorRule> _singulars = new List<Inflector.InflectorRule>();

		// Token: 0x04000296 RID: 662
		private static readonly List<string> _uncountables = new List<string>();

		/// <summary>
		/// Summary for the InflectorRule class
		/// </summary>
		// Token: 0x0200005C RID: 92
		private class InflectorRule
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.Inflector.InflectorRule" /> class.
			/// </summary>
			/// <param name="regexPattern">The regex pattern.</param>
			/// <param name="replacementText">The replacement text.</param>
			// Token: 0x060004CE RID: 1230 RVA: 0x00015B47 File Offset: 0x00013D47
			public InflectorRule(string regexPattern, string replacementText)
			{
				this.regex = new Regex(regexPattern, RegexOptions.IgnoreCase);
				this.replacement = replacementText;
			}

			/// <summary>
			/// Applies the specified word.
			/// </summary>
			/// <param name="word">The word.</param>
			/// <returns></returns>
			// Token: 0x060004CF RID: 1231 RVA: 0x00015B64 File Offset: 0x00013D64
			public string Apply(string word)
			{
				if (!this.regex.IsMatch(word))
				{
					return null;
				}
				string text = this.regex.Replace(word, this.replacement);
				if (word == word.ToUpper())
				{
					text = text.ToUpper();
				}
				return text;
			}

			/// <summary>
			///
			/// </summary>
			// Token: 0x04000298 RID: 664
			public readonly Regex regex;

			/// <summary>
			///
			/// </summary>
			// Token: 0x04000299 RID: 665
			public readonly string replacement;
		}
	}
}
