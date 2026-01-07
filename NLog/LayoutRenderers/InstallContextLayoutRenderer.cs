using System;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Installation parameter (passed to InstallNLogConfig).
	/// </summary>
	// Token: 0x020000A4 RID: 164
	[LayoutRenderer("install-context")]
	public class InstallContextLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the parameter.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000B6AE File Offset: 0x000098AE
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000B6B6 File Offset: 0x000098B6
		[DefaultParameter]
		[RequiredParameter]
		public string Parameter { get; set; }

		/// <summary>
		/// Renders the specified installation parameter and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003D0 RID: 976 RVA: 0x0000B6C0 File Offset: 0x000098C0
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			object value;
			if (logEvent.Properties.TryGetValue(this.Parameter, out value))
			{
				builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}
	}
}
