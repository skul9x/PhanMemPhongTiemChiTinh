using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a string header value with an optional quality.</summary>
	// Token: 0x02000031 RID: 49
	public class StringWithQualityHeaderValue : ICloneable
	{
		/// <returns>Returns <see cref="T:System.String" />.</returns>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000B4C1 File Offset: 0x000096C1
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		/// <returns>Returns <see cref="T:System.Double" />.</returns>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000B4C9 File Offset: 0x000096C9
		public double? Quality
		{
			get
			{
				return this.quality;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> class.</summary>
		// Token: 0x060002C6 RID: 710 RVA: 0x0000B4D1 File Offset: 0x000096D1
		public StringWithQualityHeaderValue(string value)
		{
			HeaderUtilities.CheckValidToken(value, "value");
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> class.</summary>
		// Token: 0x060002C7 RID: 711 RVA: 0x0000B4EC File Offset: 0x000096EC
		public StringWithQualityHeaderValue(string value, double quality)
		{
			HeaderUtilities.CheckValidToken(value, "value");
			if (quality < 0.0 || quality > 1.0)
			{
				throw new ArgumentOutOfRangeException("quality");
			}
			this.value = value;
			this.quality = new double?(quality);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000B540 File Offset: 0x00009740
		private StringWithQualityHeaderValue(StringWithQualityHeaderValue source)
		{
			this.value = source.value;
			this.quality = source.quality;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000B560 File Offset: 0x00009760
		private StringWithQualityHeaderValue()
		{
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x060002CA RID: 714 RVA: 0x0000B568 File Offset: 0x00009768
		public override string ToString()
		{
			if (this.quality != null)
			{
				return this.value + "; q=" + this.quality.Value.ToString("0.0##", NumberFormatInfo.InvariantInfo);
			}
			return this.value;
		}

		/// <summary>Determines whether the specified Object is equal to the current <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x060002CB RID: 715 RVA: 0x0000B5B8 File Offset: 0x000097B8
		public override bool Equals(object obj)
		{
			StringWithQualityHeaderValue stringWithQualityHeaderValue = obj as StringWithQualityHeaderValue;
			if (stringWithQualityHeaderValue == null)
			{
				return false;
			}
			if (string.Compare(this.value, stringWithQualityHeaderValue.value, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			if (this.quality != null)
			{
				return stringWithQualityHeaderValue.quality != null && this.quality.Value == stringWithQualityHeaderValue.quality.Value;
			}
			return stringWithQualityHeaderValue.quality == null;
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x060002CC RID: 716 RVA: 0x0000B62C File Offset: 0x0000982C
		public override int GetHashCode()
		{
			int num = this.value.ToLowerInvariant().GetHashCode();
			if (this.quality != null)
			{
				num ^= this.quality.Value.GetHashCode();
			}
			return num;
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" />.An <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents quality header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid string with quality header value information.</exception>
		// Token: 0x060002CD RID: 717 RVA: 0x0000B670 File Offset: 0x00009870
		public static StringWithQualityHeaderValue Parse(string input)
		{
			int num = 0;
			return (StringWithQualityHeaderValue)GenericHeaderParser.SingleValueStringWithQualityParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> version of the string.</param>
		// Token: 0x060002CE RID: 718 RVA: 0x0000B694 File Offset: 0x00009894
		public static bool TryParse(string input, out StringWithQualityHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueStringWithQualityParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (StringWithQualityHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000B6C4 File Offset: 0x000098C4
		internal static int GetStringWithQualityLength(string input, int startIndex, out object parsedValue)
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
			StringWithQualityHeaderValue stringWithQualityHeaderValue = new StringWithQualityHeaderValue();
			stringWithQualityHeaderValue.value = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length || input[num] != ';')
			{
				parsedValue = stringWithQualityHeaderValue;
				return num - startIndex;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (!StringWithQualityHeaderValue.TryReadQuality(input, stringWithQualityHeaderValue, ref num))
			{
				return 0;
			}
			parsedValue = stringWithQualityHeaderValue;
			return num - startIndex;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000B754 File Offset: 0x00009954
		private static bool TryReadQuality(string input, StringWithQualityHeaderValue result, ref int index)
		{
			int num = index;
			if (num == input.Length || (input[num] != 'q' && input[num] != 'Q'))
			{
				return false;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length || input[num] != '=')
			{
				return false;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length)
			{
				return false;
			}
			int numberLength = HttpRuleParser.GetNumberLength(input, num, true);
			if (numberLength == 0)
			{
				return false;
			}
			double num2 = 0.0;
			if (!double.TryParse(input.Substring(num, numberLength), NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out num2))
			{
				return false;
			}
			if (num2 < 0.0 || num2 > 1.0)
			{
				return false;
			}
			result.quality = new double?(num2);
			num += numberLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			index = num;
			return true;
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.StringWithQualityHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x060002D1 RID: 721 RVA: 0x0000B82C File Offset: 0x00009A2C
		object ICloneable.Clone()
		{
			return new StringWithQualityHeaderValue(this);
		}

		// Token: 0x040000C4 RID: 196
		private string value;

		// Token: 0x040000C5 RID: 197
		private double? quality;
	}
}
