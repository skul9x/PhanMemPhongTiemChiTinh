using System;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the specified condition is met.
	/// </summary>
	/// <remarks>
	/// Conditions are expressed using a simple language 
	/// described <a href="conditions.html">here</a>.
	/// </remarks>
	// Token: 0x0200003E RID: 62
	[Filter("when")]
	public class ConditionBasedFilter : Filter
	{
		/// <summary>
		/// Gets or sets the condition expression.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x000075F5 File Offset: 0x000057F5
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x000075FD File Offset: 0x000057FD
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x060001B9 RID: 441 RVA: 0x00007608 File Offset: 0x00005808
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			object obj = this.Condition.Evaluate(logEvent);
			if (ConditionBasedFilter.boxedTrue.Equals(obj))
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}

		// Token: 0x0400008C RID: 140
		private static readonly object boxedTrue = true;
	}
}
