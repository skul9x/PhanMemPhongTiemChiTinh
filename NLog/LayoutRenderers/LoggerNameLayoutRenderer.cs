using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The logger name.
	/// </summary>
	// Token: 0x020000A9 RID: 169
	[ThreadAgnostic]
	[LayoutRenderer("logger")]
	public class LoggerNameLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets a value indicating whether to render short logger name (the part after the trailing dot character).
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0000BD50 File Offset: 0x00009F50
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x0000BD58 File Offset: 0x00009F58
		[DefaultValue(false)]
		public bool ShortName { get; set; }

		/// <summary>
		/// Renders the logger name and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003F3 RID: 1011 RVA: 0x0000BD64 File Offset: 0x00009F64
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			if (!this.ShortName)
			{
				builder.Append(logEvent.LoggerName);
				return;
			}
			int num = logEvent.LoggerName.LastIndexOf('.');
			if (num < 0)
			{
				builder.Append(logEvent.LoggerName);
				return;
			}
			builder.Append(logEvent.LoggerName.Substring(num + 1));
		}
	}
}
