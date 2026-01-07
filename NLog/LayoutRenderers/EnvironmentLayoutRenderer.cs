using System;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The environment variable.
	/// </summary>
	// Token: 0x0200009A RID: 154
	[LayoutRenderer("environment")]
	public class EnvironmentLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the environment variable.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0000AF0A File Offset: 0x0000910A
		// (set) Token: 0x06000393 RID: 915 RVA: 0x0000AF12 File Offset: 0x00009112
		[DefaultParameter]
		[RequiredParameter]
		public string Variable { get; set; }

		/// <summary>
		/// Renders the specified environment variable and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000394 RID: 916 RVA: 0x0000AF1B File Offset: 0x0000911B
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			if (this.Variable != null)
			{
				builder.Append(EnvironmentHelper.GetSafeEnvironmentVariable(this.Variable));
			}
		}
	}
}
