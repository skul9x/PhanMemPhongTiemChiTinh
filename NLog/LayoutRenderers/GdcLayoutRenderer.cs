using System;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Global Diagnostics Context item. Provided for compatibility with log4net.
	/// </summary>
	// Token: 0x020000A1 RID: 161
	[LayoutRenderer("gdc")]
	public class GdcLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the item.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000B511 File Offset: 0x00009711
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000B519 File Offset: 0x00009719
		[RequiredParameter]
		[DefaultParameter]
		public string Item { get; set; }

		/// <summary>
		/// Renders the specified Global Diagnostics Context item and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003BE RID: 958 RVA: 0x0000B524 File Offset: 0x00009724
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string value = GlobalDiagnosticsContext.Get(this.Item);
			builder.Append(value);
		}
	}
}
