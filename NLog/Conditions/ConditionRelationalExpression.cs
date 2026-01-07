using System;
using System.Globalization;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition relational (<b>==</b>, <b>!=</b>, <b>&lt;</b>, <b>&lt;=</b>,
	/// <b>&gt;</b> or <b>&gt;=</b>) expression.
	/// </summary>
	// Token: 0x0200001E RID: 30
	internal sealed class ConditionRelationalExpression : ConditionExpression
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionRelationalExpression" /> class.
		/// </summary>
		/// <param name="leftExpression">The left expression.</param>
		/// <param name="rightExpression">The right expression.</param>
		/// <param name="relationalOperator">The relational operator.</param>
		// Token: 0x060000CE RID: 206 RVA: 0x00003B00 File Offset: 0x00001D00
		public ConditionRelationalExpression(ConditionExpression leftExpression, ConditionExpression rightExpression, ConditionRelationalOperator relationalOperator)
		{
			this.LeftExpression = leftExpression;
			this.RightExpression = rightExpression;
			this.RelationalOperator = relationalOperator;
		}

		/// <summary>
		/// Gets the left expression.
		/// </summary>
		/// <value>The left expression.</value>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00003B1D File Offset: 0x00001D1D
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00003B25 File Offset: 0x00001D25
		public ConditionExpression LeftExpression { get; private set; }

		/// <summary>
		/// Gets the right expression.
		/// </summary>
		/// <value>The right expression.</value>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003B2E File Offset: 0x00001D2E
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00003B36 File Offset: 0x00001D36
		public ConditionExpression RightExpression { get; private set; }

		/// <summary>
		/// Gets the relational operator.
		/// </summary>
		/// <value>The operator.</value>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003B3F File Offset: 0x00001D3F
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00003B47 File Offset: 0x00001D47
		public ConditionRelationalOperator RelationalOperator { get; private set; }

		/// <summary>
		/// Returns a string representation of the expression.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the condition expression.
		/// </returns>
		// Token: 0x060000D5 RID: 213 RVA: 0x00003B50 File Offset: 0x00001D50
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"(",
				this.LeftExpression,
				" ",
				this.GetOperatorString(),
				" ",
				this.RightExpression,
				")"
			});
		}

		/// <summary>
		/// Evaluates the expression.
		/// </summary>
		/// <param name="context">Evaluation context.</param>
		/// <returns>Expression result.</returns>
		// Token: 0x060000D6 RID: 214 RVA: 0x00003BA8 File Offset: 0x00001DA8
		protected override object EvaluateNode(LogEventInfo context)
		{
			object leftValue = this.LeftExpression.Evaluate(context);
			object rightValue = this.RightExpression.Evaluate(context);
			return ConditionRelationalExpression.Compare(leftValue, rightValue, this.RelationalOperator);
		}

		/// <summary>
		/// Compares the specified values using specified relational operator.
		/// </summary>
		/// <param name="leftValue">The first value.</param>
		/// <param name="rightValue">The second value.</param>
		/// <param name="relationalOperator">The relational operator.</param>
		/// <returns>Result of the given relational operator.</returns>
		// Token: 0x060000D7 RID: 215 RVA: 0x00003BDC File Offset: 0x00001DDC
		private static object Compare(object leftValue, object rightValue, ConditionRelationalOperator relationalOperator)
		{
			StringComparer invariantCulture = StringComparer.InvariantCulture;
			ConditionRelationalExpression.PromoteTypes(ref leftValue, ref rightValue);
			switch (relationalOperator)
			{
			case ConditionRelationalOperator.Equal:
				return invariantCulture.Compare(leftValue, rightValue) == 0;
			case ConditionRelationalOperator.NotEqual:
				return invariantCulture.Compare(leftValue, rightValue) != 0;
			case ConditionRelationalOperator.Less:
				return invariantCulture.Compare(leftValue, rightValue) < 0;
			case ConditionRelationalOperator.Greater:
				return invariantCulture.Compare(leftValue, rightValue) > 0;
			case ConditionRelationalOperator.LessOrEqual:
				return invariantCulture.Compare(leftValue, rightValue) <= 0;
			case ConditionRelationalOperator.GreaterOrEqual:
				return invariantCulture.Compare(leftValue, rightValue) >= 0;
			default:
				throw new NotSupportedException("Relational operator " + relationalOperator + " is not supported.");
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003CA4 File Offset: 0x00001EA4
		private static void PromoteTypes(ref object val1, ref object val2)
		{
			if (val1 == null || val2 == null)
			{
				return;
			}
			if (val1.GetType() == val2.GetType())
			{
				return;
			}
			if (val1 is DateTime || val2 is DateTime)
			{
				val1 = Convert.ToDateTime(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToDateTime(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is string || val2 is string)
			{
				val1 = Convert.ToString(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToString(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is double || val2 is double)
			{
				val1 = Convert.ToDouble(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToDouble(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is float || val2 is float)
			{
				val1 = Convert.ToSingle(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToSingle(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is decimal || val2 is decimal)
			{
				val1 = Convert.ToDecimal(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToDecimal(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is long || val2 is long)
			{
				val1 = Convert.ToInt64(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToInt64(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is int || val2 is int)
			{
				val1 = Convert.ToInt32(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToInt32(val2, CultureInfo.InvariantCulture);
				return;
			}
			if (val1 is bool || val2 is bool)
			{
				val1 = Convert.ToBoolean(val1, CultureInfo.InvariantCulture);
				val2 = Convert.ToBoolean(val2, CultureInfo.InvariantCulture);
				return;
			}
			throw new ConditionEvaluationException(string.Concat(new string[]
			{
				"Cannot find common type for '",
				val1.GetType().Name,
				"' and '",
				val2.GetType().Name,
				"'."
			}));
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003ED4 File Offset: 0x000020D4
		private string GetOperatorString()
		{
			switch (this.RelationalOperator)
			{
			case ConditionRelationalOperator.Equal:
				return "==";
			case ConditionRelationalOperator.NotEqual:
				return "!=";
			case ConditionRelationalOperator.Less:
				return "<";
			case ConditionRelationalOperator.Greater:
				return ">";
			case ConditionRelationalOperator.LessOrEqual:
				return "<=";
			case ConditionRelationalOperator.GreaterOrEqual:
				return ">=";
			default:
				throw new NotSupportedException("Relational operator " + this.RelationalOperator + " is not supported.");
			}
		}
	}
}
