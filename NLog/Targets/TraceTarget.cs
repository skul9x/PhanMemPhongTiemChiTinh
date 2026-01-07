using System;
using System.Diagnostics;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages through System.Diagnostics.Trace.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Trace_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Trace/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Trace/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000123 RID: 291
	[Target("Trace")]
	public sealed class TraceTarget : TargetWithLayout
	{
		/// <summary>
		/// Writes the specified logging event to the <see cref="T:System.Diagnostics.Trace" /> facility.
		/// If the log level is greater than or equal to <see cref="F:NLog.LogLevel.Error" /> it uses the
		/// <see cref="M:System.Diagnostics.Trace.Fail(System.String)" /> method, otherwise it uses
		/// <see cref="M:System.Diagnostics.Trace.Write(System.String)" /> method.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000999 RID: 2457 RVA: 0x0001A192 File Offset: 0x00018392
		protected override void Write(LogEventInfo logEvent)
		{
			if (logEvent.Level >= LogLevel.Error)
			{
				Trace.Fail(this.Layout.Render(logEvent));
				return;
			}
			Trace.WriteLine(this.Layout.Render(logEvent));
		}
	}
}
