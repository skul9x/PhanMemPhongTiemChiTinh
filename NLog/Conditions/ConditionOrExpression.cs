using System;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition <b>or</b> expression.
	/// </summary>
	// Token: 0x0200001B RID: 27
	internal sealed class ConditionOrExpression : ConditionExpression
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionOrExpression" /> class.
		/// </summary>
		/// <param name="left">Left hand side of the OR expression.</param>
		/// <param name="right">Right hand side of the OR expression.</param>
		// Token: 0x060000B6 RID: 182 RVA: 0x00003433 File Offset: 0x00001633
		public ConditionOrExpression(ConditionExpression left, ConditionExpression right)
		{
			this.LeftExpression = left;
			this.RightExpression = right;
		}

		/// <summary>
		/// Gets the left expression.
		/// </summary>
		/// <value>The left expression.</value>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003449 File Offset: 0x00001649
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00003451 File Offset: 0x00001651
		public ConditionExpression LeftExpression { get; private set; }

		/// <summary>
		/// Gets the right expression.
		/// </summary>
		/// <value>The right expression.</value>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000345A File Offset: 0x0000165A
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00003462 File Offset: 0x00001662
		public ConditionExpression RightExpression { get; private set; }

		/// <summary>
		/// Returns a string representation of the expression.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the condition expression.
		/// </returns>
		// Token: 0x060000BB RID: 187 RVA: 0x0000346C File Offset: 0x0000166C
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"(",
				this.LeftExpression,
				" or ",
				this.RightExpression,
				")"
			});
		}

		/// <summary>
		/// Evaluates the expression by evaluating <see cref="P:NLog.Conditions.ConditionOrExpression.LeftExpression" /> and <see cref="P:NLog.Conditions.ConditionOrExpression.RightExpression" /> recursively.
		/// </summary>
		/// <param name="context">Evaluation context.</param>
		/// <returns>The value of the alternative operator.</returns>
		// Token: 0x060000BC RID: 188 RVA: 0x000034B0 File Offset: 0x000016B0
		protected override object EvaluateNode(LogEventInfo context)
		{
			bool flag = (bool)this.LeftExpression.Evaluate(context);
			if (flag)
			{
				return ConditionOrExpression.boxedTrue;
			}
			bool flag2 = (bool)this.RightExpression.Evaluate(context);
			if (flag2)
			{
				return ConditionOrExpression.boxedTrue;
			}
			return ConditionOrExpression.boxedFalse;
		}

		// Token: 0x0400001F RID: 31
		private static readonly object boxedFalse = false;

		// Token: 0x04000020 RID: 32
		private static readonly object boxedTrue = true;
	}
}
