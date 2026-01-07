using System;

namespace NLog.Targets
{
	/// <summary>
	/// Mock target - useful for testing.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Debug_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Debug/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Debug/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000109 RID: 265
	[Target("Debug")]
	public sealed class DebugTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DebugTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x0600085B RID: 2139 RVA: 0x00016D1B File Offset: 0x00014F1B
		public DebugTarget()
		{
			this.LastMessage = string.Empty;
			this.Counter = 0;
		}

		/// <summary>
		/// Gets the number of times this target has been called.
		/// </summary>
		/// <docgen category="Debugging Options" order="10" />
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00016D35 File Offset: 0x00014F35
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x00016D3D File Offset: 0x00014F3D
		public int Counter { get; private set; }

		/// <summary>
		/// Gets the last message rendered by this target.
		/// </summary>
		/// <docgen category="Debugging Options" order="10" />
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00016D46 File Offset: 0x00014F46
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x00016D4E File Offset: 0x00014F4E
		public string LastMessage { get; private set; }

		/// <summary>
		/// Increases the number of messages.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000860 RID: 2144 RVA: 0x00016D57 File Offset: 0x00014F57
		protected override void Write(LogEventInfo logEvent)
		{
			this.Counter++;
			this.LastMessage = this.Layout.Render(logEvent);
		}
	}
}
