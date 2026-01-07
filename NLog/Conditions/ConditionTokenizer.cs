using System;
using System.Text;
using NLog.Internal;

namespace NLog.Conditions
{
	/// <summary>
	/// Hand-written tokenizer for conditions.
	/// </summary>
	// Token: 0x02000020 RID: 32
	internal sealed class ConditionTokenizer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionTokenizer" /> class.
		/// </summary>
		/// <param name="stringReader">The string reader.</param>
		// Token: 0x060000DA RID: 218 RVA: 0x00003F4B File Offset: 0x0000214B
		public ConditionTokenizer(SimpleStringReader stringReader)
		{
			this.stringReader = stringReader;
			this.TokenType = ConditionTokenType.BeginningOfInput;
			this.GetNextToken();
		}

		/// <summary>
		/// Gets the token position.
		/// </summary>
		/// <value>The token position.</value>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003F67 File Offset: 0x00002167
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00003F6F File Offset: 0x0000216F
		public int TokenPosition { get; private set; }

		/// <summary>
		/// Gets the type of the token.
		/// </summary>
		/// <value>The type of the token.</value>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00003F78 File Offset: 0x00002178
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00003F80 File Offset: 0x00002180
		public ConditionTokenType TokenType { get; private set; }

		/// <summary>
		/// Gets the token value.
		/// </summary>
		/// <value>The token value.</value>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00003F89 File Offset: 0x00002189
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00003F91 File Offset: 0x00002191
		public string TokenValue { get; private set; }

		/// <summary>
		/// Gets the value of a string token.
		/// </summary>
		/// <value>The string token value.</value>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00003F9C File Offset: 0x0000219C
		public string StringTokenValue
		{
			get
			{
				string tokenValue = this.TokenValue;
				return tokenValue.Substring(1, tokenValue.Length - 2).Replace("''", "'");
			}
		}

		/// <summary>
		/// Asserts current token type and advances to the next token.
		/// </summary>
		/// <param name="tokenType">Expected token type.</param>
		/// <remarks>If token type doesn't match, an exception is thrown.</remarks>
		// Token: 0x060000E2 RID: 226 RVA: 0x00003FD0 File Offset: 0x000021D0
		public void Expect(ConditionTokenType tokenType)
		{
			if (this.TokenType != tokenType)
			{
				throw new ConditionParseException(string.Concat(new object[]
				{
					"Expected token of type: ",
					tokenType,
					", got ",
					this.TokenType,
					" (",
					this.TokenValue,
					")."
				}));
			}
			this.GetNextToken();
		}

		/// <summary>
		/// Asserts that current token is a keyword and returns its value and advances to the next token.
		/// </summary>
		/// <returns>Keyword value.</returns>
		// Token: 0x060000E3 RID: 227 RVA: 0x00004040 File Offset: 0x00002240
		public string EatKeyword()
		{
			if (this.TokenType != ConditionTokenType.Keyword)
			{
				throw new ConditionParseException("Identifier expected");
			}
			string tokenValue = this.TokenValue;
			this.GetNextToken();
			return tokenValue;
		}

		/// <summary>
		/// Gets or sets a value indicating whether current keyword is equal to the specified value.
		/// </summary>
		/// <param name="keyword">The keyword.</param>
		/// <returns>
		/// A value of <c>true</c> if current keyword is equal to the specified value; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E4 RID: 228 RVA: 0x0000406F File Offset: 0x0000226F
		public bool IsKeyword(string keyword)
		{
			return this.TokenType == ConditionTokenType.Keyword && this.TokenValue.Equals(keyword, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Gets or sets a value indicating whether the tokenizer has reached the end of the token stream.
		/// </summary>
		/// <returns>
		/// A value of <c>true</c> if the tokenizer has reached the end of the token stream; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E5 RID: 229 RVA: 0x0000408E File Offset: 0x0000228E
		public bool IsEOF()
		{
			return this.TokenType == ConditionTokenType.EndOfInput;
		}

		/// <summary>
		/// Gets or sets a value indicating whether current token is a number.
		/// </summary>
		/// <returns>
		/// A value of <c>true</c> if current token is a number; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E6 RID: 230 RVA: 0x0000409B File Offset: 0x0000229B
		public bool IsNumber()
		{
			return this.TokenType == ConditionTokenType.Number;
		}

		/// <summary>
		/// Gets or sets a value indicating whether the specified token is of specified type.
		/// </summary>
		/// <param name="tokenType">The token type.</param>
		/// <returns>
		/// A value of <c>true</c> if current token is of specified type; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060000E7 RID: 231 RVA: 0x000040A6 File Offset: 0x000022A6
		public bool IsToken(ConditionTokenType tokenType)
		{
			return this.TokenType == tokenType;
		}

		/// <summary>
		/// Gets the next token and sets <see cref="P:NLog.Conditions.ConditionTokenizer.TokenType" /> and <see cref="P:NLog.Conditions.ConditionTokenizer.TokenValue" /> properties.
		/// </summary>
		// Token: 0x060000E8 RID: 232 RVA: 0x000040B4 File Offset: 0x000022B4
		public void GetNextToken()
		{
			if (this.TokenType == ConditionTokenType.EndOfInput)
			{
				throw new ConditionParseException("Cannot read past end of stream.");
			}
			this.SkipWhitespace();
			this.TokenPosition = this.TokenPosition;
			int num = this.PeekChar();
			if (num == -1)
			{
				this.TokenType = ConditionTokenType.EndOfInput;
				return;
			}
			char c = (char)num;
			if (char.IsDigit(c))
			{
				this.ParseNumber(c);
				return;
			}
			if (c == '\'')
			{
				this.ParseSingleQuotedString(c);
				return;
			}
			if (c == '_' || char.IsLetter(c))
			{
				this.ParseKeyword(c);
				return;
			}
			if (c == '}' || c == ':')
			{
				this.TokenType = ConditionTokenType.EndOfInput;
				return;
			}
			this.TokenValue = c.ToString();
			if (c == '<')
			{
				this.ReadChar();
				int num2 = this.PeekChar();
				if (num2 == 62)
				{
					this.TokenType = ConditionTokenType.NotEqual;
					this.TokenValue = "<>";
					this.ReadChar();
					return;
				}
				if (num2 == 61)
				{
					this.TokenType = ConditionTokenType.LessThanOrEqualTo;
					this.TokenValue = "<=";
					this.ReadChar();
					return;
				}
				this.TokenType = ConditionTokenType.LessThan;
				this.TokenValue = "<";
				return;
			}
			else if (c == '>')
			{
				this.ReadChar();
				int num3 = this.PeekChar();
				if (num3 == 61)
				{
					this.TokenType = ConditionTokenType.GreaterThanOrEqualTo;
					this.TokenValue = ">=";
					this.ReadChar();
					return;
				}
				this.TokenType = ConditionTokenType.GreaterThan;
				this.TokenValue = ">";
				return;
			}
			else if (c == '!')
			{
				this.ReadChar();
				int num4 = this.PeekChar();
				if (num4 == 61)
				{
					this.TokenType = ConditionTokenType.NotEqual;
					this.TokenValue = "!=";
					this.ReadChar();
					return;
				}
				this.TokenType = ConditionTokenType.Not;
				this.TokenValue = "!";
				return;
			}
			else if (c == '&')
			{
				this.ReadChar();
				int num5 = this.PeekChar();
				if (num5 == 38)
				{
					this.TokenType = ConditionTokenType.And;
					this.TokenValue = "&&";
					this.ReadChar();
					return;
				}
				throw new ConditionParseException("Expected '&&' but got '&'");
			}
			else if (c == '|')
			{
				this.ReadChar();
				int num6 = this.PeekChar();
				if (num6 == 124)
				{
					this.TokenType = ConditionTokenType.Or;
					this.TokenValue = "||";
					this.ReadChar();
					return;
				}
				throw new ConditionParseException("Expected '||' but got '|'");
			}
			else if (c == '=')
			{
				this.ReadChar();
				int num7 = this.PeekChar();
				if (num7 == 61)
				{
					this.TokenType = ConditionTokenType.EqualTo;
					this.TokenValue = "==";
					this.ReadChar();
					return;
				}
				this.TokenType = ConditionTokenType.EqualTo;
				this.TokenValue = "=";
				return;
			}
			else
			{
				if (c < ' ' || c >= '\u0080')
				{
					throw new ConditionParseException("Invalid token: " + c);
				}
				ConditionTokenType conditionTokenType = ConditionTokenizer.charIndexToTokenType[(int)c];
				if (conditionTokenType != ConditionTokenType.Invalid)
				{
					this.TokenType = conditionTokenType;
					this.TokenValue = new string(c, 1);
					this.ReadChar();
					return;
				}
				throw new ConditionParseException("Invalid punctuation: " + c);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004370 File Offset: 0x00002570
		private static ConditionTokenType[] BuildCharIndexToTokenType()
		{
			ConditionTokenizer.CharToTokenType[] array = new ConditionTokenizer.CharToTokenType[]
			{
				new ConditionTokenizer.CharToTokenType('(', ConditionTokenType.LeftParen),
				new ConditionTokenizer.CharToTokenType(')', ConditionTokenType.RightParen),
				new ConditionTokenizer.CharToTokenType('.', ConditionTokenType.Dot),
				new ConditionTokenizer.CharToTokenType(',', ConditionTokenType.Comma),
				new ConditionTokenizer.CharToTokenType('!', ConditionTokenType.Not),
				new ConditionTokenizer.CharToTokenType('-', ConditionTokenType.Minus)
			};
			ConditionTokenType[] array2 = new ConditionTokenType[128];
			for (int i = 0; i < 128; i++)
			{
				array2[i] = ConditionTokenType.Invalid;
			}
			foreach (ConditionTokenizer.CharToTokenType charToTokenType in array)
			{
				array2[(int)charToTokenType.Character] = charToTokenType.TokenType;
			}
			return array2;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00004464 File Offset: 0x00002664
		private void ParseSingleQuotedString(char ch)
		{
			this.TokenType = ConditionTokenType.String;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ch);
			this.ReadChar();
			int num;
			while ((num = this.PeekChar()) != -1)
			{
				ch = (char)num;
				stringBuilder.Append((char)this.ReadChar());
				if (ch == '\'')
				{
					if (this.PeekChar() != 39)
					{
						break;
					}
					stringBuilder.Append('\'');
					this.ReadChar();
				}
			}
			if (num == -1)
			{
				throw new ConditionParseException("String literal is missing a closing quote character.");
			}
			this.TokenValue = stringBuilder.ToString();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000044E8 File Offset: 0x000026E8
		private void ParseKeyword(char ch)
		{
			this.TokenType = ConditionTokenType.Keyword;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ch);
			this.ReadChar();
			int num;
			while ((num = this.PeekChar()) != -1 && ((ushort)num == 95 || (ushort)num == 45 || char.IsLetterOrDigit((char)num)))
			{
				stringBuilder.Append((char)this.ReadChar());
			}
			this.TokenValue = stringBuilder.ToString();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004550 File Offset: 0x00002750
		private void ParseNumber(char ch)
		{
			this.TokenType = ConditionTokenType.Number;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ch);
			this.ReadChar();
			int num;
			while ((num = this.PeekChar()) != -1)
			{
				ch = (char)num;
				if (!char.IsDigit(ch) && ch != '.')
				{
					break;
				}
				stringBuilder.Append((char)this.ReadChar());
			}
			this.TokenValue = stringBuilder.ToString();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000045B4 File Offset: 0x000027B4
		private void SkipWhitespace()
		{
			int num;
			while ((num = this.PeekChar()) != -1)
			{
				if (!char.IsWhiteSpace((char)num))
				{
					return;
				}
				this.ReadChar();
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000045DF File Offset: 0x000027DF
		private int PeekChar()
		{
			return this.stringReader.Peek();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000045EC File Offset: 0x000027EC
		private int ReadChar()
		{
			return this.stringReader.Read();
		}

		// Token: 0x0400002F RID: 47
		private static readonly ConditionTokenType[] charIndexToTokenType = ConditionTokenizer.BuildCharIndexToTokenType();

		// Token: 0x04000030 RID: 48
		private readonly SimpleStringReader stringReader;

		/// <summary>
		/// Mapping between characters and token types for punctuations.
		/// </summary>
		// Token: 0x02000021 RID: 33
		private struct CharToTokenType
		{
			/// <summary>
			/// Initializes a new instance of the CharToTokenType struct.
			/// </summary>
			/// <param name="character">The character.</param>
			/// <param name="tokenType">Type of the token.</param>
			// Token: 0x060000F1 RID: 241 RVA: 0x00004605 File Offset: 0x00002805
			public CharToTokenType(char character, ConditionTokenType tokenType)
			{
				this.Character = character;
				this.TokenType = tokenType;
			}

			// Token: 0x04000034 RID: 52
			public readonly char Character;

			// Token: 0x04000035 RID: 53
			public readonly ConditionTokenType TokenType;
		}
	}
}
