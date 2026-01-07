using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using NLog.Common;

namespace NLog.Conditions
{
	/// <summary>
	/// Condition method invocation expression (represented by <b>method(p1,p2,p3)</b> syntax).
	/// </summary>
	// Token: 0x02000017 RID: 23
	internal sealed class ConditionMethodExpression : ConditionExpression
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionMethodExpression" /> class.
		/// </summary>
		/// <param name="conditionMethodName">Name of the condition method.</param>
		/// <param name="methodInfo"><see cref="P:NLog.Conditions.ConditionMethodExpression.MethodInfo" /> of the condition method.</param>
		/// <param name="methodParameters">The method parameters.</param>
		// Token: 0x060000A4 RID: 164 RVA: 0x0000319C File Offset: 0x0000139C
		public ConditionMethodExpression(string conditionMethodName, MethodInfo methodInfo, IEnumerable<ConditionExpression> methodParameters)
		{
			this.MethodInfo = methodInfo;
			this.conditionMethodName = conditionMethodName;
			this.MethodParameters = new List<ConditionExpression>(methodParameters).AsReadOnly();
			ParameterInfo[] parameters = this.MethodInfo.GetParameters();
			if (parameters.Length > 0 && parameters[0].ParameterType == typeof(LogEventInfo))
			{
				this.acceptsLogEvent = true;
			}
			int num = this.MethodParameters.Count;
			if (this.acceptsLogEvent)
			{
				num++;
			}
			if (parameters.Length != num)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Condition method '{0}' expects {1} parameters, but passed {2}.", new object[]
				{
					conditionMethodName,
					parameters.Length,
					num
				});
				InternalLogger.Error(message);
				throw new ConditionParseException(message);
			}
		}

		/// <summary>
		/// Gets the method info.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003256 File Offset: 0x00001456
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000325E File Offset: 0x0000145E
		public MethodInfo MethodInfo { get; private set; }

		/// <summary>
		/// Gets the method parameters.
		/// </summary>
		/// <value>The method parameters.</value>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003267 File Offset: 0x00001467
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x0000326F File Offset: 0x0000146F
		public IList<ConditionExpression> MethodParameters { get; private set; }

		/// <summary>
		/// Returns a string representation of the expression.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the condition expression.
		/// </returns>
		// Token: 0x060000A9 RID: 169 RVA: 0x00003278 File Offset: 0x00001478
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.conditionMethodName);
			stringBuilder.Append("(");
			string value = string.Empty;
			foreach (ConditionExpression value2 in this.MethodParameters)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(value2);
				value = ", ";
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Evaluates the expression.
		/// </summary>
		/// <param name="context">Evaluation context.</param>
		/// <returns>Expression result.</returns>
		// Token: 0x060000AA RID: 170 RVA: 0x0000330C File Offset: 0x0000150C
		protected override object EvaluateNode(LogEventInfo context)
		{
			int num = this.acceptsLogEvent ? 1 : 0;
			object[] array = new object[this.MethodParameters.Count + num];
			int num2 = 0;
			foreach (ConditionExpression conditionExpression in this.MethodParameters)
			{
				array[num2++ + num] = conditionExpression.Evaluate(context);
			}
			if (this.acceptsLogEvent)
			{
				array[0] = context;
			}
			return this.MethodInfo.Invoke(null, array);
		}

		// Token: 0x0400001A RID: 26
		private readonly bool acceptsLogEvent;

		// Token: 0x0400001B RID: 27
		private readonly string conditionMethodName;
	}
}
