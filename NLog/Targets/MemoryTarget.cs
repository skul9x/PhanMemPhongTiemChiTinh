using System;
using System.Collections.Generic;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to an ArrayList in memory for programmatic retrieval.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Memory_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Memory/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Memory/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000112 RID: 274
	[Target("Memory")]
	public sealed class MemoryTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MemoryTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000902 RID: 2306 RVA: 0x00018F9E File Offset: 0x0001719E
		public MemoryTarget()
		{
			this.Logs = new List<string>();
		}

		/// <summary>
		/// Gets the list of logs gathered in the <see cref="T:NLog.Targets.MemoryTarget" />.
		/// </summary>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00018FB1 File Offset: 0x000171B1
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x00018FB9 File Offset: 0x000171B9
		public IList<string> Logs { get; private set; }

		/// <summary>
		/// Renders the logging event message and adds it to the internal ArrayList of log messages.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000905 RID: 2309 RVA: 0x00018FC4 File Offset: 0x000171C4
		protected override void Write(LogEventInfo logEvent)
		{
			string item = this.Layout.Render(logEvent);
			this.Logs.Add(item);
		}
	}
}
