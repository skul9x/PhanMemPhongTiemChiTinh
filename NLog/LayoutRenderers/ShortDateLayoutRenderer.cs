using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The short date in a sortable format yyyy-MM-dd.
	/// </summary>
	// Token: 0x020000B9 RID: 185
	[ThreadAgnostic]
	[LayoutRenderer("shortdate")]
	public class ShortDateLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets a value indicating whether to output UTC time instead of local time.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000C8D3 File Offset: 0x0000AAD3
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0000C8DB File Offset: 0x0000AADB
		[DefaultValue(false)]
		public bool UniversalTime { get; set; }

		/// <summary>
		/// Renders the current short date string (yyyy-MM-dd) and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600044E RID: 1102 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			DateTime dateTime = logEvent.TimeStamp;
			if (this.UniversalTime)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			builder.Append(dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
		}
	}
}
