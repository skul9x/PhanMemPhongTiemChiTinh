using System;
using NLog.Config;

namespace NLog.Filters
{
	/// <summary>
	/// An abstract filter class. Provides a way to eliminate log messages
	/// based on properties other than logger name and log level.
	/// </summary>
	// Token: 0x0200003D RID: 61
	[NLogConfigurationItem]
	public abstract class Filter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Filters.Filter" /> class.
		/// </summary>
		// Token: 0x060001B2 RID: 434 RVA: 0x000075CC File Offset: 0x000057CC
		protected Filter()
		{
			this.Action = FilterResult.Neutral;
		}

		/// <summary>
		/// Gets or sets the action to be taken when filter matches.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000075DB File Offset: 0x000057DB
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x000075E3 File Offset: 0x000057E3
		[RequiredParameter]
		public FilterResult Action { get; set; }

		/// <summary>
		/// Gets the result of evaluating filter against given log event.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>Filter result.</returns>
		// Token: 0x060001B5 RID: 437 RVA: 0x000075EC File Offset: 0x000057EC
		internal FilterResult GetFilterResult(LogEventInfo logEvent)
		{
			return this.Check(logEvent);
		}

		/// <summary>
		/// Checks whether log event should be logged or not.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>
		/// <see cref="F:NLog.Filters.FilterResult.Ignore" /> - if the log event should be ignored<br />
		/// <see cref="F:NLog.Filters.FilterResult.Neutral" /> - if the filter doesn't want to decide<br />
		/// <see cref="F:NLog.Filters.FilterResult.Log" /> - if the log event should be logged<br />
		/// .</returns>
		// Token: 0x060001B6 RID: 438
		protected abstract FilterResult Check(LogEventInfo logEvent);
	}
}
