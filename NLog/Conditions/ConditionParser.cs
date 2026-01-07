using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using NLog.Config;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition parser. Turns a string representation of condition expression
	/// into an expression tree.
	/// </summary>
	// Token: 0x0200001D RID: 29
	public class ConditionParser
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionParser" /> class.
		/// </summary>
		/// <param name="stringReader">The string reader.</param>
		/// <param name="configurationItemFactory">Instance of <see cref="T:NLog.Config.ConfigurationItemFactory" /> used to resolve references to condition methods and layout renderers.</param>
		// Token: 0x060000C2 RID: 194 RVA: 0x00003535 File Offset: 0x00001735
		private ConditionParser(SimpleStringReader stringReader, ConfigurationItemFactory configurationItemFactory)
		{
			this.configurationItemFactory = configurationItemFactory;
			this.tokenizer = new ConditionTokenizer(stringReader);
		}

		/// <summary>
		/// Parses the specified condition string and turns it into
		/// <see cref="T:NLog.Conditions.ConditionExpression" /> tree.
		/// </summary>
		/// <param name="expressionText">The expression to be parsed.</param>
		/// <returns>The root of the expression syntax tree which can be used to get the value of the condition in a specified context.</returns>
		// Token: 0x060000C3 RID: 195 RVA: 0x00003550 File Offset: 0x00001750
		public static ConditionExpression ParseExpression(string expressionText)
		{
			return ConditionParser.ParseExpression(expressionText, ConfigurationItemFactory.Default);
		}

		/// <summary>
		/// Parses the specified condition string and turns it into
		/// <see cref="T:NLog.Conditions.ConditionExpression" /> tree.
		/// </summary>
		/// <param name="expressionText">The expression to be parsed.</param>
		/// <param name="configurationItemFactories">Instance of <see cref="T:NLog.Config.ConfigurationItemFactory" /> used to resolve references to condition methods and layout renderers.</param>
		/// <returns>The root of the expression syntax tree which can be used to get the value of the condition in a specified context.</returns>
		// Token: 0x060000C4 RID: 196 RVA: 0x00003560 File Offset: 0x00001760
		public static ConditionExpression ParseExpression(string expressionText, ConfigurationItemFactory configurationItemFactories)
		{
			if (expressionText == null)
			{
				return null;
			}
			ConditionParser conditionParser = new ConditionParser(new SimpleStringReader(expressionText), configurationItemFactories);
			ConditionExpression result = conditionParser.ParseExpression();
			if (!conditionParser.tokenizer.IsEOF())
			{
				throw new ConditionParseException("Unexpected token: " + conditionParser.tokenizer.TokenValue);
			}
			return result;
		}

		/// <summary>
		/// Parses the specified condition string and turns it into
		/// <see cref="T:NLog.Conditions.ConditionExpression" /> tree.
		/// </summary>
		/// <param name="stringReader">The string reader.</param>
		/// <param name="configurationItemFactories">Instance of <see cref="T:NLog.Config.ConfigurationItemFactory" /> used to resolve references to condition methods and layout renderers.</param>
		/// <returns>
		/// The root of the expression syntax tree which can be used to get the value of the condition in a specified context.
		/// </returns>
		// Token: 0x060000C5 RID: 197 RVA: 0x000035B0 File Offset: 0x000017B0
		internal static ConditionExpression ParseExpression(SimpleStringReader stringReader, ConfigurationItemFactory configurationItemFactories)
		{
			ConditionParser conditionParser = new ConditionParser(stringReader, configurationItemFactories);
			return conditionParser.ParseExpression();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000035D0 File Offset: 0x000017D0
		private ConditionMethodExpression ParsePredicate(string functionName)
		{
			List<ConditionExpression> list = new List<ConditionExpression>();
			while (!this.tokenizer.IsEOF() && this.tokenizer.TokenType != ConditionTokenType.RightParen)
			{
				list.Add(this.ParseExpression());
				if (this.tokenizer.TokenType != ConditionTokenType.Comma)
				{
					break;
				}
				this.tokenizer.GetNextToken();
			}
			this.tokenizer.Expect(ConditionTokenType.RightParen);
			ConditionMethodExpression result;
			try
			{
				MethodInfo methodInfo = this.configurationItemFactory.ConditionMethods.CreateInstance(functionName);
				result = new ConditionMethodExpression(functionName, methodInfo, list);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				throw new ConditionParseException("Cannot resolve function '" + functionName + "'", ex);
			}
			return result;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003684 File Offset: 0x00001884
		private ConditionExpression ParseLiteralExpression()
		{
			if (this.tokenizer.IsToken(ConditionTokenType.LeftParen))
			{
				this.tokenizer.GetNextToken();
				ConditionExpression result = this.ParseExpression();
				this.tokenizer.Expect(ConditionTokenType.RightParen);
				return result;
			}
			if (this.tokenizer.IsToken(ConditionTokenType.Minus))
			{
				this.tokenizer.GetNextToken();
				if (!this.tokenizer.IsNumber())
				{
					throw new ConditionParseException("Number expected, got " + this.tokenizer.TokenType);
				}
				string tokenValue = this.tokenizer.TokenValue;
				this.tokenizer.GetNextToken();
				if (tokenValue.IndexOf('.') >= 0)
				{
					return new ConditionLiteralExpression(-double.Parse(tokenValue, CultureInfo.InvariantCulture));
				}
				return new ConditionLiteralExpression(-int.Parse(tokenValue, CultureInfo.InvariantCulture));
			}
			else if (this.tokenizer.IsNumber())
			{
				string tokenValue2 = this.tokenizer.TokenValue;
				this.tokenizer.GetNextToken();
				if (tokenValue2.IndexOf('.') >= 0)
				{
					return new ConditionLiteralExpression(double.Parse(tokenValue2, CultureInfo.InvariantCulture));
				}
				return new ConditionLiteralExpression(int.Parse(tokenValue2, CultureInfo.InvariantCulture));
			}
			else
			{
				if (this.tokenizer.TokenType == ConditionTokenType.String)
				{
					ConditionExpression result2 = new ConditionLayoutExpression(Layout.FromString(this.tokenizer.StringTokenValue, this.configurationItemFactory));
					this.tokenizer.GetNextToken();
					return result2;
				}
				if (this.tokenizer.TokenType == ConditionTokenType.Keyword)
				{
					string text = this.tokenizer.EatKeyword();
					if (string.Compare(text, "level", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new ConditionLevelExpression();
					}
					if (string.Compare(text, "logger", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new ConditionLoggerNameExpression();
					}
					if (string.Compare(text, "message", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new ConditionMessageExpression();
					}
					if (string.Compare(text, "loglevel", StringComparison.OrdinalIgnoreCase) == 0)
					{
						this.tokenizer.Expect(ConditionTokenType.Dot);
						return new ConditionLiteralExpression(LogLevel.FromString(this.tokenizer.EatKeyword()));
					}
					if (string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new ConditionLiteralExpression(true);
					}
					if (string.Compare(text, "false", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new ConditionLiteralExpression(false);
					}
					if (string.Compare(text, "null", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new ConditionLiteralExpression(null);
					}
					if (this.tokenizer.TokenType == ConditionTokenType.LeftParen)
					{
						this.tokenizer.GetNextToken();
						return this.ParsePredicate(text);
					}
				}
				throw new ConditionParseException("Unexpected token: " + this.tokenizer.TokenValue);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000390C File Offset: 0x00001B0C
		private ConditionExpression ParseBooleanRelation()
		{
			ConditionExpression conditionExpression = this.ParseLiteralExpression();
			if (this.tokenizer.IsToken(ConditionTokenType.EqualTo))
			{
				this.tokenizer.GetNextToken();
				return new ConditionRelationalExpression(conditionExpression, this.ParseLiteralExpression(), ConditionRelationalOperator.Equal);
			}
			if (this.tokenizer.IsToken(ConditionTokenType.NotEqual))
			{
				this.tokenizer.GetNextToken();
				return new ConditionRelationalExpression(conditionExpression, this.ParseLiteralExpression(), ConditionRelationalOperator.NotEqual);
			}
			if (this.tokenizer.IsToken(ConditionTokenType.LessThan))
			{
				this.tokenizer.GetNextToken();
				return new ConditionRelationalExpression(conditionExpression, this.ParseLiteralExpression(), ConditionRelationalOperator.Less);
			}
			if (this.tokenizer.IsToken(ConditionTokenType.GreaterThan))
			{
				this.tokenizer.GetNextToken();
				return new ConditionRelationalExpression(conditionExpression, this.ParseLiteralExpression(), ConditionRelationalOperator.Greater);
			}
			if (this.tokenizer.IsToken(ConditionTokenType.LessThanOrEqualTo))
			{
				this.tokenizer.GetNextToken();
				return new ConditionRelationalExpression(conditionExpression, this.ParseLiteralExpression(), ConditionRelationalOperator.LessOrEqual);
			}
			if (this.tokenizer.IsToken(ConditionTokenType.GreaterThanOrEqualTo))
			{
				this.tokenizer.GetNextToken();
				return new ConditionRelationalExpression(conditionExpression, this.ParseLiteralExpression(), ConditionRelationalOperator.GreaterOrEqual);
			}
			return conditionExpression;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003A0F File Offset: 0x00001C0F
		private ConditionExpression ParseBooleanPredicate()
		{
			if (this.tokenizer.IsKeyword("not") || this.tokenizer.IsToken(ConditionTokenType.Not))
			{
				this.tokenizer.GetNextToken();
				return new ConditionNotExpression(this.ParseBooleanPredicate());
			}
			return this.ParseBooleanRelation();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003A50 File Offset: 0x00001C50
		private ConditionExpression ParseBooleanAnd()
		{
			ConditionExpression conditionExpression = this.ParseBooleanPredicate();
			while (this.tokenizer.IsKeyword("and") || this.tokenizer.IsToken(ConditionTokenType.And))
			{
				this.tokenizer.GetNextToken();
				conditionExpression = new ConditionAndExpression(conditionExpression, this.ParseBooleanPredicate());
			}
			return conditionExpression;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003AA0 File Offset: 0x00001CA0
		private ConditionExpression ParseBooleanOr()
		{
			ConditionExpression conditionExpression = this.ParseBooleanAnd();
			while (this.tokenizer.IsKeyword("or") || this.tokenizer.IsToken(ConditionTokenType.Or))
			{
				this.tokenizer.GetNextToken();
				conditionExpression = new ConditionOrExpression(conditionExpression, this.ParseBooleanAnd());
			}
			return conditionExpression;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003AF0 File Offset: 0x00001CF0
		private ConditionExpression ParseBooleanExpression()
		{
			return this.ParseBooleanOr();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00003AF8 File Offset: 0x00001CF8
		private ConditionExpression ParseExpression()
		{
			return this.ParseBooleanExpression();
		}

		// Token: 0x04000023 RID: 35
		private readonly ConditionTokenizer tokenizer;

		// Token: 0x04000024 RID: 36
		private readonly ConfigurationItemFactory configurationItemFactory;
	}
}
