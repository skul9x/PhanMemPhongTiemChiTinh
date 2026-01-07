using System;
using NLog.Config;

namespace NLog.Layouts
{
	/// <summary>
	/// A specialized layout that supports header and footer.
	/// </summary>
	// Token: 0x020000D5 RID: 213
	[ThreadAgnostic]
	[Layout("LayoutWithHeaderAndFooter")]
	public class LayoutWithHeaderAndFooter : Layout
	{
		/// <summary>
		/// Gets or sets the body layout (can be repeated multiple times).
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000D78B File Offset: 0x0000B98B
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000D793 File Offset: 0x0000B993
		public Layout Layout { get; set; }

		/// <summary>
		/// Gets or sets the header layout.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000D79C File Offset: 0x0000B99C
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000D7A4 File Offset: 0x0000B9A4
		public Layout Header { get; set; }

		/// <summary>
		/// Gets or sets the footer layout.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000D7AD File Offset: 0x0000B9AD
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0000D7B5 File Offset: 0x0000B9B5
		public Layout Footer { get; set; }

		/// <summary>
		/// Renders the layout for the specified logging event by invoking layout renderers.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		/// <returns>The rendered layout.</returns>
		// Token: 0x060004EF RID: 1263 RVA: 0x0000D7BE File Offset: 0x0000B9BE
		protected override string GetFormattedMessage(LogEventInfo logEvent)
		{
			return this.Layout.Render(logEvent);
		}
	}
}
