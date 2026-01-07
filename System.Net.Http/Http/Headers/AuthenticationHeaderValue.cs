using System;

namespace System.Net.Http.Headers
{
	/// <summary>Represents authentication information in Authorization, ProxyAuthorization, WWW-Authenticate, and Proxy-Authenticate header values.</summary>
	// Token: 0x0200000D RID: 13
	public class AuthenticationHeaderValue : ICloneable
	{
		/// <summary>Gets the scheme to use for authorization.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The scheme to use for authorization.</returns>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000037BD File Offset: 0x000019BD
		public string Scheme
		{
			get
			{
				return this.scheme;
			}
		}

		/// <summary>Gets the credentials containing the authentication information of the user agent for the resource being requested.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The credentials containing the authentication information.</returns>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000037C5 File Offset: 0x000019C5
		public string Parameter
		{
			get
			{
				return this.parameter;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> class.</summary>
		/// <param name="scheme">The scheme to use for authorization.</param>
		// Token: 0x0600008D RID: 141 RVA: 0x000037CD File Offset: 0x000019CD
		public AuthenticationHeaderValue(string scheme) : this(scheme, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> class.</summary>
		/// <param name="scheme">The scheme to use for authorization.</param>
		/// <param name="parameter">The credentials containing the authentication information of the user agent for the resource being requested.</param>
		// Token: 0x0600008E RID: 142 RVA: 0x000037D7 File Offset: 0x000019D7
		public AuthenticationHeaderValue(string scheme, string parameter)
		{
			HeaderUtilities.CheckValidToken(scheme, "scheme");
			this.scheme = scheme;
			this.parameter = parameter;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000037F8 File Offset: 0x000019F8
		private AuthenticationHeaderValue(AuthenticationHeaderValue source)
		{
			this.scheme = source.scheme;
			this.parameter = source.parameter;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003818 File Offset: 0x00001A18
		private AuthenticationHeaderValue()
		{
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x06000091 RID: 145 RVA: 0x00003820 File Offset: 0x00001A20
		public override string ToString()
		{
			if (string.IsNullOrEmpty(this.parameter))
			{
				return this.scheme;
			}
			return this.scheme + " " + this.parameter;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object. </param>
		// Token: 0x06000092 RID: 146 RVA: 0x0000384C File Offset: 0x00001A4C
		public override bool Equals(object obj)
		{
			AuthenticationHeaderValue authenticationHeaderValue = obj as AuthenticationHeaderValue;
			if (authenticationHeaderValue == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(this.parameter) && string.IsNullOrEmpty(authenticationHeaderValue.parameter))
			{
				return string.Compare(this.scheme, authenticationHeaderValue.scheme, StringComparison.OrdinalIgnoreCase) == 0;
			}
			return string.Compare(this.scheme, authenticationHeaderValue.scheme, StringComparison.OrdinalIgnoreCase) == 0 && string.CompareOrdinal(this.parameter, authenticationHeaderValue.parameter) == 0;
		}

		/// <summary>Serves as a hash function for an  <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x06000093 RID: 147 RVA: 0x000038C0 File Offset: 0x00001AC0
		public override int GetHashCode()
		{
			int num = this.scheme.ToLowerInvariant().GetHashCode();
			if (!string.IsNullOrEmpty(this.parameter))
			{
				num ^= this.parameter.GetHashCode();
			}
			return num;
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" />.An <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents authentication header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid authentication header value information.</exception>
		// Token: 0x06000094 RID: 148 RVA: 0x000038FC File Offset: 0x00001AFC
		public static AuthenticationHeaderValue Parse(string input)
		{
			int num = 0;
			return (AuthenticationHeaderValue)GenericHeaderParser.SingleValueAuthenticationParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> version of the string.</param>
		// Token: 0x06000095 RID: 149 RVA: 0x00003920 File Offset: 0x00001B20
		public static bool TryParse(string input, out AuthenticationHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueAuthenticationParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (AuthenticationHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003950 File Offset: 0x00001B50
		internal static int GetAuthenticationLength(string input, int startIndex, out object parsedValue)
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
			AuthenticationHeaderValue authenticationHeaderValue = new AuthenticationHeaderValue();
			authenticationHeaderValue.scheme = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, num);
			num += whitespaceLength;
			if (num == input.Length || input[num] == ',')
			{
				parsedValue = authenticationHeaderValue;
				return num - startIndex;
			}
			if (whitespaceLength == 0)
			{
				return 0;
			}
			int num2 = num;
			int num3 = num;
			if (!AuthenticationHeaderValue.TrySkipFirstBlob(input, ref num, ref num3))
			{
				return 0;
			}
			if (num < input.Length && !AuthenticationHeaderValue.TryGetParametersEndIndex(input, ref num, ref num3))
			{
				return 0;
			}
			authenticationHeaderValue.parameter = input.Substring(num2, num3 - num2 + 1);
			parsedValue = authenticationHeaderValue;
			return num - startIndex;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003A0C File Offset: 0x00001C0C
		private static bool TrySkipFirstBlob(string input, ref int current, ref int parameterEndIndex)
		{
			while (current < input.Length && input[current] != ',')
			{
				if (input[current] == '"')
				{
					int num = 0;
					if (HttpRuleParser.GetQuotedStringLength(input, current, out num) != HttpParseResult.Parsed)
					{
						return false;
					}
					current += num;
					parameterEndIndex = current - 1;
				}
				else
				{
					int whitespaceLength = HttpRuleParser.GetWhitespaceLength(input, current);
					if (whitespaceLength == 0)
					{
						parameterEndIndex = current;
						current++;
					}
					else
					{
						current += whitespaceLength;
					}
				}
			}
			return true;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003A7C File Offset: 0x00001C7C
		private static bool TryGetParametersEndIndex(string input, ref int parseEndIndex, ref int parameterEndIndex)
		{
			int num = parseEndIndex;
			for (;;)
			{
				num++;
				bool flag = false;
				num = HeaderUtilities.GetNextNonEmptyOrWhitespaceIndex(input, num, true, out flag);
				if (num == input.Length)
				{
					break;
				}
				int tokenLength = HttpRuleParser.GetTokenLength(input, num);
				if (tokenLength == 0)
				{
					return false;
				}
				num += tokenLength;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
				if (num == input.Length || input[num] != '=')
				{
					return true;
				}
				num++;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
				int valueLength = NameValueHeaderValue.GetValueLength(input, num);
				if (valueLength == 0)
				{
					return false;
				}
				num += valueLength;
				parameterEndIndex = num - 1;
				num += HttpRuleParser.GetWhitespaceLength(input, num);
				parseEndIndex = num;
				if (num >= input.Length || input[num] != ',')
				{
					return true;
				}
			}
			return true;
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x06000099 RID: 153 RVA: 0x00003B22 File Offset: 0x00001D22
		object ICloneable.Clone()
		{
			return new AuthenticationHeaderValue(this);
		}

		// Token: 0x04000019 RID: 25
		private string scheme;

		// Token: 0x0400001A RID: 26
		private string parameter;
	}
}
