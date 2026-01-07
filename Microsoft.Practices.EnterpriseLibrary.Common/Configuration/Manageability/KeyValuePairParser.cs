using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200005C RID: 92
	public static class KeyValuePairParser
	{
		// Token: 0x06000227 RID: 551 RVA: 0x00006D20 File Offset: 0x00005D20
		public static void ExtractKeyValueEntries(string attributes, IDictionary<string, string> attributesDictionary)
		{
			foreach (object obj in KeyValuePairParser.KeyValueEntryRegex.Matches(attributes))
			{
				Match match = (Match)obj;
				attributesDictionary.Add(match.Groups["name"].Value.Trim(), match.Groups["value"].Value.Replace(";;", ";"));
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00006DBC File Offset: 0x00005DBC
		public static void DecodeKeyValuePair(string keyValue, out string key, out string value)
		{
			key = string.Empty;
			value = string.Empty;
			if (keyValue != null)
			{
				Match match = KeyValuePairParser.KeyValueEntryRegex.Match(keyValue);
				if (match.Success)
				{
					key = match.Groups["name"].Value.Trim();
					value = match.Groups["value"].Value.Replace(";;", ";");
					return;
				}
				key = keyValue;
			}
		}

		// Token: 0x040000AC RID: 172
		private static Regex KeyValueEntryRegex = new Regex("\r\n\t\t\t\t\t\t(?<name>[^;=]+)= \t\t# match the value name - anything but ; or =, followed by =\r\n\t\t\t\t\t\t(?<value>.*?)\t\t\t# followed by anything as the value, but non greedy\r\n\t\t\t\t\t\t(\t\t\t\t\t\t# until either\r\n\t\t\t\t\t\t\t$\t\t\t\t\t# the string ends\r\n\t\t\t\t\t\t\t\t|\t\t\t\t# or\r\n\t\t\t\t\t\t\t(?<!;);$\t\t\t# the string ends after a non escaped ;\r\n\t\t\t\t\t\t\t\t|\t\t\t\t# or\r\n\t\t\t\t\t\t\t(?<!;);(?!;)) \t\t# a ; that is not before or after another ; (;;) is the escaped ;", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
	}
}
