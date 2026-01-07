using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the calculated layout is equal to the specified substring.
	/// This filter is deprecated in favour of <c>&lt;when /&gt;</c> which is based on <a href="conditions.html">contitions</a>.
	/// </summary>
	// Token: 0x02000043 RID: 67
	[Filter("whenEqual")]
	public class WhenEqualFilter : LayoutBasedFilter
	{
		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing strings.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000076D5 File Offset: 0x000058D5
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x000076DD File Offset: 0x000058DD
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets or sets a string to compare the layout to.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000076E6 File Offset: 0x000058E6
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000076EE File Offset: 0x000058EE
		[RequiredParameter]
		public string CompareTo { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x060001CA RID: 458 RVA: 0x000076F8 File Offset: 0x000058F8
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			StringComparison comparisonType = this.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			if (base.Layout.Render(logEvent).Equals(this.CompareTo, comparisonType))
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}
	}
}
