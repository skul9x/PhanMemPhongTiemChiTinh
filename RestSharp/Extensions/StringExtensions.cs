using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using RestSharp.Extensions.MonoHttp;

namespace RestSharp.Extensions
{
	// Token: 0x0200002F RID: 47
	public static class StringExtensions
	{
		// Token: 0x0600018F RID: 399 RVA: 0x000082B5 File Offset: 0x000064B5
		public static string UrlDecode(this string input)
		{
			return HttpUtility.UrlDecode(input);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000082C0 File Offset: 0x000064C0
		public static string UrlEncode(this string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input.Length <= 32766)
			{
				return Uri.EscapeDataString(input);
			}
			StringBuilder stringBuilder = new StringBuilder(input.Length * 2);
			string text;
			for (int i = 0; i < input.Length; i += text.Length)
			{
				int length = Math.Min(input.Length - i, 32766);
				text = input.Substring(i, length);
				stringBuilder.Append(Uri.EscapeDataString(text));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00008342 File Offset: 0x00006542
		public static string HtmlDecode(this string input)
		{
			return HttpUtility.HtmlDecode(input);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000834A File Offset: 0x0000654A
		public static string HtmlEncode(this string input)
		{
			return HttpUtility.HtmlEncode(input);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008352 File Offset: 0x00006552
		public static string HtmlAttributeEncode(this string input)
		{
			return HttpUtility.HtmlAttributeEncode(input);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000835A File Offset: 0x0000655A
		public static bool HasValue(this string input)
		{
			return !string.IsNullOrEmpty(input);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00008365 File Offset: 0x00006565
		public static string RemoveUnderscoresAndDashes(this string input)
		{
			return input.Replace("_", "").Replace("-", "");
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00008388 File Offset: 0x00006588
		public static DateTime ParseJsonDate(this string input, CultureInfo culture)
		{
			input = input.Replace("\n", "");
			input = input.Replace("\r", "");
			input = input.RemoveSurroundingQuotes();
			long num;
			if (long.TryParse(input, out num))
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				return dateTime.AddSeconds((double)num);
			}
			if (input.Contains("/Date("))
			{
				return StringExtensions.ExtractDate(input, "\\\\?/Date\\((-?\\d+)(-|\\+)?([0-9]{4})?\\)\\\\?/", culture);
			}
			if (input.Contains("new Date("))
			{
				input = input.Replace(" ", "");
				return StringExtensions.ExtractDate(input, "newDate\\((-?\\d+)*\\)", culture);
			}
			return StringExtensions.ParseFormattedDate(input, culture);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00008434 File Offset: 0x00006634
		public static string RemoveSurroundingQuotes(this string input)
		{
			if (input.StartsWith("\"") && input.EndsWith("\""))
			{
				input = input.Substring(1, input.Length - 2);
			}
			return input;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00008464 File Offset: 0x00006664
		private static DateTime ParseFormattedDate(string input, CultureInfo culture)
		{
			string[] formats = new string[]
			{
				"u",
				"s",
				"yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'",
				"yyyy-MM-ddTHH:mm:ssZ",
				"yyyy-MM-dd HH:mm:ssZ",
				"yyyy-MM-ddTHH:mm:ss",
				"yyyy-MM-ddTHH:mm:sszzzzzz",
				"M/d/yyyy h:mm:ss tt"
			};
			DateTime result;
			if (DateTime.TryParseExact(input, formats, culture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out result))
			{
				return result;
			}
			if (DateTime.TryParse(input, culture, DateTimeStyles.None, out result))
			{
				return result;
			}
			return default(DateTime);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000084E4 File Offset: 0x000066E4
		private static DateTime ExtractDate(string input, string pattern, CultureInfo culture)
		{
			DateTime result = DateTime.MinValue;
			Regex regex = new Regex(pattern);
			if (regex.IsMatch(input))
			{
				MatchCollection matchCollection = regex.Matches(input);
				Match match = matchCollection[0];
				long num = Convert.ToInt64(match.Groups[1].Value);
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				result = dateTime.AddMilliseconds((double)num);
				if (match.Groups.Count > 2 && !string.IsNullOrEmpty(match.Groups[3].Value))
				{
					DateTime dateTime2 = DateTime.ParseExact(match.Groups[3].Value, "HHmm", culture);
					result = ((match.Groups[2].Value == "+") ? result.Add(dateTime2.TimeOfDay) : result.Subtract(dateTime2.TimeOfDay));
				}
			}
			return result;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000085D0 File Offset: 0x000067D0
		public static bool Matches(this string input, string pattern)
		{
			return Regex.IsMatch(input, pattern);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000085D9 File Offset: 0x000067D9
		public static string ToPascalCase(this string lowercaseAndUnderscoredWord, CultureInfo culture)
		{
			return lowercaseAndUnderscoredWord.ToPascalCase(true, culture);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000085E4 File Offset: 0x000067E4
		public static string ToPascalCase(this string text, bool removeUnderscores, CultureInfo culture)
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
			if (array.Length > 1 || array[0].IsUpperCase())
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Length > 0)
					{
						string text2 = array[i];
						string text3 = text2.Substring(1);
						if (text3.IsUpperCase())
						{
							text3 = text3.ToLower(culture);
						}
						char c = char.ToUpper(text2[0], culture);
						array[i] = c + text3;
					}
				}
				return string.Join(separator, array);
			}
			return array[0].Substring(0, 1).ToUpper(culture) + array[0].Substring(1);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000086C3 File Offset: 0x000068C3
		public static string ToCamelCase(this string lowercaseAndUnderscoredWord, CultureInfo culture)
		{
			return lowercaseAndUnderscoredWord.ToPascalCase(culture).MakeInitialLowerCase();
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000086D1 File Offset: 0x000068D1
		public static string MakeInitialLowerCase(this string word)
		{
			return word.Substring(0, 1).ToLower() + word.Substring(1);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000086EC File Offset: 0x000068EC
		public static bool IsUpperCase(this string inputString)
		{
			return Regex.IsMatch(inputString, "^[A-Z]+$");
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000086F9 File Offset: 0x000068F9
		public static string AddUnderscores(this string pascalCasedWord)
		{
			return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1_$2"), "([a-z\\d])([A-Z])", "$1_$2"), "[-\\s]", "_");
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00008729 File Offset: 0x00006929
		public static string AddDashes(this string pascalCasedWord)
		{
			return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1-$2"), "([a-z\\d])([A-Z])", "$1-$2"), "[\\s]", "-");
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00008759 File Offset: 0x00006959
		public static string AddUnderscorePrefix(this string pascalCasedWord)
		{
			return string.Format("_{0}", pascalCasedWord);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00008766 File Offset: 0x00006966
		public static string AddSpaces(this string pascalCasedWord)
		{
			return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1 $2"), "([a-z\\d])([A-Z])", "$1 $2"), "[-\\s]", " ");
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00008A2C File Offset: 0x00006C2C
		public static IEnumerable<string> GetNameVariants(this string name, CultureInfo culture)
		{
			if (!string.IsNullOrEmpty(name))
			{
				yield return name;
				yield return name.ToCamelCase(culture);
				yield return name.ToLower(culture);
				yield return name.AddUnderscores();
				yield return name.AddUnderscores().ToLower(culture);
				yield return name.AddDashes();
				yield return name.AddDashes().ToLower(culture);
				yield return name.AddUnderscorePrefix();
				yield return name.ToCamelCase(culture).AddUnderscorePrefix();
				yield return name.AddSpaces();
				yield return name.AddSpaces().ToLower(culture);
			}
			yield break;
		}
	}
}
