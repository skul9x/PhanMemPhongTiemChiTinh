using System;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Mapped Diagnostic Context item. Provided for compatibility with log4net.
	/// </summary>
	// Token: 0x020000AC RID: 172
	[LayoutRenderer("mdc")]
	public class MdcLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the item.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000BFA3 File Offset: 0x0000A1A3
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000BFAB File Offset: 0x0000A1AB
		[DefaultParameter]
		[RequiredParameter]
		public string Item { get; set; }

		/// <summary>
		/// Renders the specified MDC item and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000402 RID: 1026 RVA: 0x0000BFB4 File Offset: 0x0000A1B4
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string value = MappedDiagnosticsContext.Get(this.Item);
			builder.Append(value);
		}
	}
}
