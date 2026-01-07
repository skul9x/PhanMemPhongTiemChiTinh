using System;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Log event context data.
	/// </summary>
	// Token: 0x0200009B RID: 155
	[LayoutRenderer("event-context")]
	public class EventContextLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the item.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000AF3F File Offset: 0x0000913F
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0000AF47 File Offset: 0x00009147
		[DefaultParameter]
		[RequiredParameter]
		public string Item { get; set; }

		/// <summary>
		/// Renders the specified log event context item and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000398 RID: 920 RVA: 0x0000AF50 File Offset: 0x00009150
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			object value;
			if (logEvent.Properties.TryGetValue(this.Item, out value))
			{
				builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}
	}
}
