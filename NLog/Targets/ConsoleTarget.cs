using System;
using System.ComponentModel;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to the console.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Console_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Console/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Console/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000103 RID: 259
	[Target("Console")]
	public sealed class ConsoleTarget : TargetWithLayoutHeaderAndFooter
	{
		/// <summary>
		/// Gets or sets a value indicating whether to send the log messages to the standard error instead of the standard output.
		/// </summary>
		/// <docgen category="Console Options" order="10" />
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00015F60 File Offset: 0x00014160
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x00015F68 File Offset: 0x00014168
		[DefaultValue(false)]
		public bool Error { get; set; }

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x060007F8 RID: 2040 RVA: 0x00015F71 File Offset: 0x00014171
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (base.Header != null)
			{
				this.Output(base.Header.Render(LogEventInfo.CreateNullEvent()));
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x060007F9 RID: 2041 RVA: 0x00015F97 File Offset: 0x00014197
		protected override void CloseTarget()
		{
			if (base.Footer != null)
			{
				this.Output(base.Footer.Render(LogEventInfo.CreateNullEvent()));
			}
			base.CloseTarget();
		}

		/// <summary>
		/// Writes the specified logging event to the Console.Out or
		/// Console.Error depending on the value of the Error flag.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		/// <remarks>
		/// Note that the Error option is not supported on .NET Compact Framework.
		/// </remarks>
		// Token: 0x060007FA RID: 2042 RVA: 0x00015FBD File Offset: 0x000141BD
		protected override void Write(LogEventInfo logEvent)
		{
			this.Output(this.Layout.Render(logEvent));
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00015FD1 File Offset: 0x000141D1
		private void Output(string s)
		{
			if (this.Error)
			{
				Console.Error.WriteLine(s);
				return;
			}
			Console.Out.WriteLine(s);
		}
	}
}
