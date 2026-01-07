using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// Matches when the calculated layout does NOT contain the specified substring.
	/// This filter is deprecated in favour of <c>&lt;when /&gt;</c> which is based on <a href="conditions.html">contitions</a>.
	/// </summary>
	// Token: 0x02000044 RID: 68
	[Filter("whenNotContains")]
	public class WhenNotContainsFilter : LayoutBasedFilter
	{
		/// <summary>
		/// Gets or sets the substring to be matched.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000773C File Offset: 0x0000593C
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00007744 File Offset: 0x00005944
		[RequiredParameter]
		public string Substring { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing strings.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000774D File Offset: 0x0000594D
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00007755 File Offset: 0x00005955
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x060001D0 RID: 464 RVA: 0x00007760 File Offset: 0x00005960
		protected override FilterResult Check(LogEventInfo logEvent)
		{
			StringComparison comparisonType = this.IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			string text = base.Layout.Render(logEvent);
			if (text.IndexOf(this.Substring, comparisonType) < 0)
			{
				return base.Action;
			}
			return FilterResult.Neutral;
		}
	}
}
