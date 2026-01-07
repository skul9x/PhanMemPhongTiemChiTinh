using System;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The Ticks value of current date and time.
	/// </summary>
	// Token: 0x020000C0 RID: 192
	[ThreadAgnostic]
	[LayoutRenderer("ticks")]
	public class TicksLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Renders the ticks value of current time and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600046C RID: 1132 RVA: 0x0000CC54 File Offset: 0x0000AE54
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(logEvent.TimeStamp.Ticks.ToString(CultureInfo.InvariantCulture));
		}
	}
}
