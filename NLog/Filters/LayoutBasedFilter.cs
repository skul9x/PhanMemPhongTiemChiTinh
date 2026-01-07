using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Filters
{
	/// <summary>
	/// A base class for filters that are based on comparing a value to a layout.
	/// </summary>
	// Token: 0x02000041 RID: 65
	public abstract class LayoutBasedFilter : Filter
	{
		/// <summary>
		/// Gets or sets the layout to be used to filter log messages.
		/// </summary>
		/// <value>The layout.</value>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000765D File Offset: 0x0000585D
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00007665 File Offset: 0x00005865
		[RequiredParameter]
		public Layout Layout { get; set; }
	}
}
