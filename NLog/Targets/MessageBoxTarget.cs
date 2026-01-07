using System;
using System.Text;
using NLog.Common;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Pops up log messages as message boxes.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/MessageBox_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/MessageBox/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// The result is a message box:
	/// </p>
	/// <img src="examples/targets/Screenshots/MessageBox/MessageBoxTarget.gif" />
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/MessageBox/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000113 RID: 275
	[Target("MessageBox")]
	public sealed class MessageBoxTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MessageBoxTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000906 RID: 2310 RVA: 0x00018FEA File Offset: 0x000171EA
		public MessageBoxTarget()
		{
			this.Caption = "NLog";
		}

		/// <summary>
		/// Gets or sets the message box title.
		/// </summary>
		/// <docgen category="UI Options" order="10" />
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00019002 File Offset: 0x00017202
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x0001900A File Offset: 0x0001720A
		public Layout Caption { get; set; }

		/// <summary>
		/// Displays the message box with the log message and caption specified in the Caption
		/// parameter.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000909 RID: 2313 RVA: 0x00019013 File Offset: 0x00017213
		protected override void Write(LogEventInfo logEvent)
		{
			MessageBoxHelper.Show(this.Layout.Render(logEvent), this.Caption.Render(logEvent));
		}

		/// <summary>
		/// Displays the message box with the array of rendered logs messages and caption specified in the Caption
		/// parameter.
		/// </summary>
		/// <param name="logEvents">The array of logging events.</param>
		// Token: 0x0600090A RID: 2314 RVA: 0x00019034 File Offset: 0x00017234
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			if (logEvents.Length == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			AsyncLogEventInfo asyncLogEventInfo = logEvents[logEvents.Length - 1];
			foreach (AsyncLogEventInfo asyncLogEventInfo2 in logEvents)
			{
				stringBuilder.Append(this.Layout.Render(asyncLogEventInfo2.LogEvent));
				stringBuilder.Append("\n");
			}
			MessageBoxHelper.Show(stringBuilder.ToString(), this.Caption.Render(asyncLogEventInfo.LogEvent));
			for (int j = 0; j < logEvents.Length; j++)
			{
				logEvents[j].Continuation(null);
			}
		}
	}
}
