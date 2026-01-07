using System;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The log level.
	/// </summary>
	// Token: 0x020000A6 RID: 166
	[LayoutRenderer("level")]
	[ThreadAgnostic]
	public class LevelLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Renders the current log level and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003D3 RID: 979 RVA: 0x0000B705 File Offset: 0x00009905
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(logEvent.Level.ToString());
		}
	}
}
