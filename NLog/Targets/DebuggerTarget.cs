using System;
using System.Diagnostics;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to the attached managed debugger.
	/// </summary>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Debugger/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Debugger/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000108 RID: 264
	[Target("Debugger")]
	public sealed class DebuggerTarget : TargetWithLayoutHeaderAndFooter
	{
		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x06000857 RID: 2135 RVA: 0x00016C62 File Offset: 0x00014E62
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (base.Header != null)
			{
				Debugger.Log(LogLevel.Off.Ordinal, string.Empty, base.Header.Render(LogEventInfo.CreateNullEvent()) + "\n");
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x06000858 RID: 2136 RVA: 0x00016CA0 File Offset: 0x00014EA0
		protected override void CloseTarget()
		{
			if (base.Footer != null)
			{
				Debugger.Log(LogLevel.Off.Ordinal, string.Empty, base.Footer.Render(LogEventInfo.CreateNullEvent()) + "\n");
			}
			base.CloseTarget();
		}

		/// <summary>
		/// Writes the specified logging event to the attached debugger.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000859 RID: 2137 RVA: 0x00016CDE File Offset: 0x00014EDE
		protected override void Write(LogEventInfo logEvent)
		{
			if (Debugger.IsLogging())
			{
				Debugger.Log(logEvent.Level.Ordinal, logEvent.LoggerName, this.Layout.Render(logEvent) + "\n");
			}
		}
	}
}
