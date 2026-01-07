using System;
using System.Globalization;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The identifier of the current process.
	/// </summary>
	// Token: 0x020000B2 RID: 178
	[ThreadAgnostic]
	[LayoutRenderer("processid")]
	[AppDomainFixedOutput]
	public class ProcessIdLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Renders the current process ID.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000429 RID: 1065 RVA: 0x0000C330 File Offset: 0x0000A530
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(ThreadIDHelper.Instance.CurrentProcessID.ToString(CultureInfo.InvariantCulture));
		}
	}
}
