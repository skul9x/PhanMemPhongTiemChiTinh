using System;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Filtering rule for <see cref="T:NLog.Targets.Wrappers.PostFilteringTargetWrapper" />.
	/// </summary>
	// Token: 0x0200012F RID: 303
	[NLogConfigurationItem]
	public class FilteringRule
	{
		/// <summary>
		/// Initializes a new instance of the FilteringRule class.
		/// </summary>
		// Token: 0x060009EC RID: 2540 RVA: 0x0001B318 File Offset: 0x00019518
		public FilteringRule() : this(null, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the FilteringRule class.
		/// </summary>
		/// <param name="whenExistsExpression">Condition to be tested against all events.</param>
		/// <param name="filterToApply">Filter to apply to all log events when the first condition matches any of them.</param>
		// Token: 0x060009ED RID: 2541 RVA: 0x0001B322 File Offset: 0x00019522
		public FilteringRule(ConditionExpression whenExistsExpression, ConditionExpression filterToApply)
		{
			this.Exists = whenExistsExpression;
			this.Filter = filterToApply;
		}

		/// <summary>
		/// Gets or sets the condition to be tested.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0001B338 File Offset: 0x00019538
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x0001B340 File Offset: 0x00019540
		[RequiredParameter]
		public ConditionExpression Exists { get; set; }

		/// <summary>
		/// Gets or sets the resulting filter to be applied when the condition matches.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0001B349 File Offset: 0x00019549
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x0001B351 File Offset: 0x00019551
		[RequiredParameter]
		public ConditionExpression Filter { get; set; }
	}
}
