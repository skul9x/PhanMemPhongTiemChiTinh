using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a name/value pair.</summary>
	// Token: 0x02000027 RID: 39
	public class NameValueHeaderValue : ICloneable
	{
		/// <summary>Gets the header name.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The header name.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00009BB3 File Offset: 0x00007DB3
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the header value.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The header value.</returns>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00009BBB File Offset: 0x00007DBB
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00009BC3 File Offset: 0x00007DC3
		public string Value
		{
			get
			{
				return this.value;
			}
			set
			{
				NameValueHeaderValue.CheckValueFormat(value);
				this.value = value;
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00009BD2 File Offset: 0x00007DD2
		internal NameValueHeaderValue()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> class.</summary>
		/// <param name="name">The header name.</param>
		// Token: 0x0600024B RID: 587 RVA: 0x00009BDA File Offset: 0x00007DDA
		public NameValueHeaderValue(string name) : this(name, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> class.</summary>
		/// <param name="name">The header name.</param>
		/// <param name="value">The header value.</param>
		// Token: 0x0600024C RID: 588 RVA: 0x00009BE4 File Offset: 0x00007DE4
		public NameValueHeaderValue(string name, string value)
		{
			NameValueHeaderValue.CheckNameValueFormat(name, value);
			this.name = name;
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> class.</summary>
		// Token: 0x0600024D RID: 589 RVA: 0x00009C01 File Offset: 0x00007E01
		protected NameValueHeaderValue(NameValueHeaderValue source)
		{
			this.name = source.name;
			this.value = source.value;
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x0600024E RID: 590 RVA: 0x00009C24 File Offset: 0x00007E24
		public override int GetHashCode()
		{
			int hashCode = this.name.ToLowerInvariant().GetHashCode();
			if (string.IsNullOrEmpty(this.value))
			{
				return hashCode;
			}
			if (this.value[0] == '"')
			{
				return hashCode ^ this.value.GetHashCode();
			}
			return hashCode ^ this.value.ToLowerInvariant().GetHashCode();
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x0600024F RID: 591 RVA: 0x00009C84 File Offset: 0x00007E84
		public override bool Equals(object obj)
		{
			NameValueHeaderValue nameValueHeaderValue = obj as NameValueHeaderValue;
			if (nameValueHeaderValue == null)
			{
				return false;
			}
			if (string.Compare(this.name, nameValueHeaderValue.name, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(this.value))
			{
				return string.IsNullOrEmpty(nameValueHeaderValue.value);
			}
			if (this.value[0] == '"')
			{
				return string.CompareOrdinal(this.value, nameValueHeaderValue.value) == 0;
			}
			return string.Compare(this.value, nameValueHeaderValue.value, StringComparison.OrdinalIgnoreCase) == 0;
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" />.An <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents name value header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid name value header value information.</exception>
		// Token: 0x06000250 RID: 592 RVA: 0x00009D08 File Offset: 0x00007F08
		public static NameValueHeaderValue Parse(string input)
		{
			int num = 0;
			return (NameValueHeaderValue)GenericHeaderParser.SingleValueNameValueParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> version of the string.</param>
		// Token: 0x06000251 RID: 593 RVA: 0x00009D2C File Offset: 0x00007F2C
		public static bool TryParse(string input, out NameValueHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueNameValueParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (NameValueHeaderValue)obj;
				return true;
			}
			return false;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x06000252 RID: 594 RVA: 0x00009D5B File Offset: 0x00007F5B
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.value))
			{
				return this.name + "=" + this.value;
			}
			return this.name;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00009D88 File Offset: 0x00007F88
		internal static void ToString(ICollection<NameValueHeaderValue> values, char separator, bool leadingSeparator, StringBuilder destination)
		{
			if (values == null || values.Count == 0)
			{
				return;
			}
			foreach (NameValueHeaderValue nameValueHeaderValue in values)
			{
				if (leadingSeparator || destination.Length > 0)
				{
					destination.Append(separator);
					destination.Append(' ');
				}
				destination.Append(nameValueHeaderValue.ToString());
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00009E00 File Offset: 0x00008000
		internal static string ToString(ICollection<NameValueHeaderValue> values, char separator, bool leadingSeparator)
		{
			if (values == null || values.Count == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			NameValueHeaderValue.ToString(values, separator, leadingSeparator, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00009E30 File Offset: 0x00008030
		internal static int GetHashCode(ICollection<NameValueHeaderValue> values)
		{
			if (values == null || values.Count == 0)
			{
				return 0;
			}
			int num = 0;
			foreach (NameValueHeaderValue nameValueHeaderValue in values)
			{
				num ^= nameValueHeaderValue.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00009E8C File Offset: 0x0000808C
		internal static int GetNameValueLength(string input, int startIndex, out NameValueHeaderValue parsedValue)
		{
			return NameValueHeaderValue.GetNameValueLength(input, startIndex, NameValueHeaderValue.defaultNameValueCreator, out parsedValue);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00009E9C File Offset: 0x0000809C
		internal static int GetNameValueLength(string input, int startIndex, Func<NameValueHeaderValue> nameValueCreator, out NameValueHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0)
			{
				return 0;
			}
			string text = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length || input[num] != '=')
			{
				parsedValue = nameValueCreator();
				parsedValue.name = text;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
				return num - startIndex;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			int valueLength = NameValueHeaderValue.GetValueLength(input, num);
			if (valueLength == 0)
			{
				return 0;
			}
			parsedValue = nameValueCreator();
			parsedValue.name = text;
			parsedValue.value = input.Substring(num, valueLength);
			num += valueLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			return num - startIndex;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00009F60 File Offset: 0x00008160
		internal static int GetNameValueListLength(string input, int startIndex, char delimiter, ICollection<NameValueHeaderValue> nameValueCollection)
		{
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int num = startIndex + HttpRuleParser.GetWhitespaceLength(input, startIndex);
			for (;;)
			{
				NameValueHeaderValue item = null;
				int nameValueLength = NameValueHeaderValue.GetNameValueLength(input, num, NameValueHeaderValue.defaultNameValueCreator, out item);
				if (nameValueLength == 0)
				{
					break;
				}
				nameValueCollection.Add(item);
				num += nameValueLength;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
				if (num == input.Length || input[num] != delimiter)
				{
					goto IL_5B;
				}
				num++;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
			}
			return 0;
			IL_5B:
			return num - startIndex;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00009FDC File Offset: 0x000081DC
		internal static NameValueHeaderValue Find(ICollection<NameValueHeaderValue> values, string name)
		{
			if (values == null || values.Count == 0)
			{
				return null;
			}
			foreach (NameValueHeaderValue nameValueHeaderValue in values)
			{
				if (string.Compare(nameValueHeaderValue.Name, name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return nameValueHeaderValue;
				}
			}
			return null;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A040 File Offset: 0x00008240
		internal static int GetValueLength(string input, int startIndex)
		{
			if (startIndex >= input.Length)
			{
				return 0;
			}
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0 && HttpRuleParser.GetQuotedStringLength(input, startIndex, out tokenLength) != HttpParseResult.Parsed)
			{
				return 0;
			}
			return tokenLength;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000A071 File Offset: 0x00008271
		private static void CheckNameValueFormat(string name, string value)
		{
			HeaderUtilities.CheckValidToken(name, "name");
			NameValueHeaderValue.CheckValueFormat(value);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A084 File Offset: 0x00008284
		private static void CheckValueFormat(string value)
		{
			if (!string.IsNullOrEmpty(value) && NameValueHeaderValue.GetValueLength(value, 0) != value.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					value
				}));
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000A0C9 File Offset: 0x000082C9
		private static NameValueHeaderValue CreateNameValue()
		{
			return new NameValueHeaderValue();
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.NameValueHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x0600025E RID: 606 RVA: 0x0000A0D0 File Offset: 0x000082D0
		object ICloneable.Clone()
		{
			return new NameValueHeaderValue(this);
		}

		// Token: 0x040000AE RID: 174
		private static readonly Func<NameValueHeaderValue> defaultNameValueCreator = new Func<NameValueHeaderValue>(NameValueHeaderValue.CreateNameValue);

		// Token: 0x040000AF RID: 175
		private string name;

		// Token: 0x040000B0 RID: 176
		private string value;
	}
}
