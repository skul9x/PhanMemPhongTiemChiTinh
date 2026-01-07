using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the calculated layout contains the specified substring. 
	/// This filter is deprecated in favour of <c>&lt;when /&gt;</c> which is based on <a href="conditions.html">contitions</a>.
	/// </summary>
	// Token: 0x02000042 RID: 66
	[Filter("whenContains")]
	public class WhenContainsFilter : LayoutBasedFilter
	{
		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing strings.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000766E File Offset: 0x0000586E
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00007676 File Offset: 0x00005876
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets or sets the substring to be matched.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000767F File Offset: 0x0000587F
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00007687 File Offset: 0x00005887
		[RequiredParameter]
		public string Substring { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x060001C4 RID: 452 RVA: 0x00007690 File Offset: 0x00005890
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			StringComparison comparisonType = this.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			if (base.Layout.Render(logEvent).IndexOf(this.Substring, comparisonType) >= 0)
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}
	}
}
