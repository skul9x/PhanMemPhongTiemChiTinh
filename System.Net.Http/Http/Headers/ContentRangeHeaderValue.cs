using System;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	/// <summary>Represents the value of the Content-Range header.</summary>
	// Token: 0x02000014 RID: 20
	public class ContentRangeHeaderValue : ICloneable
	{
		/// <summary>The range units used.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A <see cref="T:System.String" /> that contains range units. </returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000055B8 File Offset: 0x000037B8
		// (set) Token: 0x06000104 RID: 260 RVA: 0x000055C0 File Offset: 0x000037C0
		public string Unit
		{
			get
			{
				return this.unit;
			}
			set
			{
				HeaderUtilities.CheckValidToken(value, "value");
				this.unit = value;
			}
		}

		/// <summary>Gets the position at which to start sending data.</summary>
		/// <returns>Returns <see cref="T:System.Int64" />.The position, in bytes, at which to start sending data.</returns>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000055D4 File Offset: 0x000037D4
		public long? From
		{
			get
			{
				return this.from;
			}
		}

		/// <summary>Gets the position at which to stop sending data.</summary>
		/// <returns>Returns <see cref="T:System.Int64" />.The position at which to stop sending data.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000055DC File Offset: 0x000037DC
		public long? To
		{
			get
			{
				return this.to;
			}
		}

		/// <summary>Gets the length of the full entity-body.</summary>
		/// <returns>Returns <see cref="T:System.Int64" />.The length of the full entity-body.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000055E4 File Offset: 0x000037E4
		public long? Length
		{
			get
			{
				return this.length;
			}
		}

		/// <summary>Gets whether the Content-Range header has a length specified.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the Content-Range has a length specified; otherwise, false.</returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000055EC File Offset: 0x000037EC
		public bool HasLength
		{
			get
			{
				return this.length != null;
			}
		}

		/// <summary>Gets whether the Content-Range has a range specified. </summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the Content-Range has a range specified; otherwise, false.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000055F9 File Offset: 0x000037F9
		public bool HasRange
		{
			get
			{
				return this.from != null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> class.</summary>
		/// <param name="from">The position, in bytes, at which to start sending data.</param>
		/// <param name="to">The position, in bytes, at which to stop sending data.</param>
		/// <param name="length">The starting or ending point of the range, in bytes.</param>
		// Token: 0x0600010A RID: 266 RVA: 0x00005608 File Offset: 0x00003808
		public ContentRangeHeaderValue(long from, long to, long length)
		{
			if (length < 0L)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			if (to < 0L || to > length)
			{
				throw new ArgumentOutOfRangeException("to");
			}
			if (from < 0L || from > to)
			{
				throw new ArgumentOutOfRangeException("from");
			}
			this.from = new long?(from);
			this.to = new long?(to);
			this.length = new long?(length);
			this.unit = "bytes";
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> class.</summary>
		/// <param name="length">The starting or ending point of the range, in bytes.</param>
		// Token: 0x0600010B RID: 267 RVA: 0x00005682 File Offset: 0x00003882
		public ContentRangeHeaderValue(long length)
		{
			if (length < 0L)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this.length = new long?(length);
			this.unit = "bytes";
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> class.</summary>
		/// <param name="from">The position, in bytes, at which to start sending data.</param>
		/// <param name="to">The position, in bytes, at which to stop sending data.</param>
		// Token: 0x0600010C RID: 268 RVA: 0x000056B4 File Offset: 0x000038B4
		public ContentRangeHeaderValue(long from, long to)
		{
			if (to < 0L)
			{
				throw new ArgumentOutOfRangeException("to");
			}
			if (from < 0L || from > to)
			{
				throw new ArgumentOutOfRangeException("from");
			}
			this.from = new long?(from);
			this.to = new long?(to);
			this.unit = "bytes";
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000570E File Offset: 0x0000390E
		private ContentRangeHeaderValue()
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005716 File Offset: 0x00003916
		private ContentRangeHeaderValue(ContentRangeHeaderValue source)
		{
			this.from = source.from;
			this.to = source.to;
			this.length = source.length;
			this.unit = source.unit;
		}

		/// <summary>Determines whether the specified Object is equal to the current <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x0600010F RID: 271 RVA: 0x00005750 File Offset: 0x00003950
		public override bool Equals(object obj)
		{
			ContentRangeHeaderValue contentRangeHeaderValue = obj as ContentRangeHeaderValue;
			return contentRangeHeaderValue != null && (this.from == contentRangeHeaderValue.from && this.to == contentRangeHeaderValue.to && this.length == contentRangeHeaderValue.length) && string.Compare(this.unit, contentRangeHeaderValue.unit, StringComparison.OrdinalIgnoreCase) == 0;
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x06000110 RID: 272 RVA: 0x0000581C File Offset: 0x00003A1C
		public override int GetHashCode()
		{
			int num = this.unit.ToLowerInvariant().GetHashCode();
			if (this.HasRange)
			{
				num = (num ^ this.from.GetHashCode() ^ this.to.GetHashCode());
			}
			if (this.HasLength)
			{
				num ^= this.length.GetHashCode();
			}
			return num;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x06000111 RID: 273 RVA: 0x00005888 File Offset: 0x00003A88
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(this.unit);
			stringBuilder.Append(' ');
			if (this.HasRange)
			{
				stringBuilder.Append(this.from.Value.ToString(NumberFormatInfo.InvariantInfo));
				stringBuilder.Append('-');
				stringBuilder.Append(this.to.Value.ToString(NumberFormatInfo.InvariantInfo));
			}
			else
			{
				stringBuilder.Append('*');
			}
			stringBuilder.Append('/');
			if (this.HasLength)
			{
				stringBuilder.Append(this.length.Value.ToString(NumberFormatInfo.InvariantInfo));
			}
			else
			{
				stringBuilder.Append('*');
			}
			return stringBuilder.ToString();
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" />.An <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents content range header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid content range header value information.</exception>
		// Token: 0x06000112 RID: 274 RVA: 0x00005948 File Offset: 0x00003B48
		public static ContentRangeHeaderValue Parse(string input)
		{
			int num = 0;
			return (ContentRangeHeaderValue)GenericHeaderParser.ContentRangeParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> version of the string.</param>
		// Token: 0x06000113 RID: 275 RVA: 0x0000596C File Offset: 0x00003B6C
		public static bool TryParse(string input, out ContentRangeHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.ContentRangeParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (ContentRangeHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000599C File Offset: 0x00003B9C
		internal static int GetContentRangeLength(string input, int startIndex, out object parsedValue)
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
			int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, num);
			if (whitespaceLength == 0)
			{
				return 0;
			}
			num += whitespaceLength;
			if (num == input.Length)
			{
				return 0;
			}
			int fromStartIndex = num;
			int fromLength = 0;
			int toStartIndex = 0;
			int toLength = 0;
			if (!ContentRangeHeaderValue.TryGetRangeLength(input, ref num, out fromLength, out toStartIndex, out toLength))
			{
				return 0;
			}
			if (num == input.Length || input[num] != '/')
			{
				return 0;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length)
			{
				return 0;
			}
			int lengthStartIndex = num;
			int lengthLength = 0;
			if (!ContentRangeHeaderValue.TryGetLengthLength(input, ref num, out lengthLength))
			{
				return 0;
			}
			if (!ContentRangeHeaderValue.TryCreateContentRange(input, text, fromStartIndex, fromLength, toStartIndex, toLength, lengthStartIndex, lengthLength, out parsedValue))
			{
				return 0;
			}
			return num - startIndex;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005A74 File Offset: 0x00003C74
		private static bool TryGetLengthLength(string input, ref int current, out int lengthLength)
		{
			lengthLength = 0;
			if (input[current] == '*')
			{
				current++;
			}
			else
			{
				lengthLength = HttpRuleParser.GetNumberLength(input, current, false);
				if (lengthLength == 0 || lengthLength > 19)
				{
					return false;
				}
				current += lengthLength;
			}
			current += HttpRuleParser.GetWhitespaceLength(input, current);
			return true;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005AC4 File Offset: 0x00003CC4
		private static bool TryGetRangeLength(string input, ref int current, out int fromLength, out int toStartIndex, out int toLength)
		{
			fromLength = 0;
			toStartIndex = 0;
			toLength = 0;
			if (input[current] == '*')
			{
				current++;
			}
			else
			{
				fromLength = HttpRuleParser.GetNumberLength(input, current, false);
				if (fromLength == 0 || fromLength > 19)
				{
					return false;
				}
				current += fromLength;
				current += HttpRuleParser.GetWhitespaceLength(input, current);
				if (current == input.Length || input[current] != '-')
				{
					return false;
				}
				current++;
				current += HttpRuleParser.GetWhitespaceLength(input, current);
				if (current == input.Length)
				{
					return false;
				}
				toStartIndex = current;
				toLength = HttpRuleParser.GetNumberLength(input, current, false);
				if (toLength == 0 || toLength > 19)
				{
					return false;
				}
				current += toLength;
			}
			current += HttpRuleParser.GetWhitespaceLength(input, current);
			return true;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005B88 File Offset: 0x00003D88
		private static bool TryCreateContentRange(string input, string unit, int fromStartIndex, int fromLength, int toStartIndex, int toLength, int lengthStartIndex, int lengthLength, out object parsedValue)
		{
			parsedValue = null;
			long num = 0L;
			if (fromLength > 0 && !HeaderUtilities.TryParseInt64(input.Substring(fromStartIndex, fromLength), out num))
			{
				return false;
			}
			long num2 = 0L;
			if (toLength > 0 && !HeaderUtilities.TryParseInt64(input.Substring(toStartIndex, toLength), out num2))
			{
				return false;
			}
			if (fromLength > 0 && toLength > 0 && num > num2)
			{
				return false;
			}
			long num3 = 0L;
			if (lengthLength > 0 && !HeaderUtilities.TryParseInt64(input.Substring(lengthStartIndex, lengthLength), out num3))
			{
				return false;
			}
			if (toLength > 0 && lengthLength > 0 && num2 >= num3)
			{
				return false;
			}
			ContentRangeHeaderValue contentRangeHeaderValue = new ContentRangeHeaderValue();
			contentRangeHeaderValue.unit = unit;
			if (fromLength > 0)
			{
				contentRangeHeaderValue.from = new long?(num);
				contentRangeHeaderValue.to = new long?(num2);
			}
			if (lengthLength > 0)
			{
				contentRangeHeaderValue.length = new long?(num3);
			}
			parsedValue = contentRangeHeaderValue;
			return true;
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.ContentRangeHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x06000118 RID: 280 RVA: 0x00005C4B File Offset: 0x00003E4B
		object ICloneable.Clone()
		{
			return new ContentRangeHeaderValue(this);
		}

		// Token: 0x04000047 RID: 71
		private string unit;

		// Token: 0x04000048 RID: 72
		private long? from;

		// Token: 0x04000049 RID: 73
		private long? to;

		// Token: 0x0400004A RID: 74
		private long? length;
	}
}
