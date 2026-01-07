using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The name of the current process.
	/// </summary>
	// Token: 0x020000B5 RID: 181
	[LayoutRenderer("processname")]
	[AppDomainFixedOutput]
	[ThreadAgnostic]
	public class ProcessNameLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets a value indicating whether to write the full path to the process executable.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000C439 File Offset: 0x0000A639
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0000C441 File Offset: 0x0000A641
		[DefaultValue(false)]
		public bool FullName { get; set; }

		/// <summary>
		/// Renders the current process name (optionally with a full path).
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000433 RID: 1075 RVA: 0x0000C44A File Offset: 0x0000A64A
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			if (this.FullName)
			{
				builder.Append(ThreadIDHelper.Instance.CurrentProcessName);
				return;
			}
			builder.Append(ThreadIDHelper.Instance.CurrentProcessBaseName);
		}
	}
}
