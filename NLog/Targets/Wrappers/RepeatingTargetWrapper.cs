using System;
using System.ComponentModel;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Repeats each log event the specified number of times.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/RepeatingWrapper_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes each log message to be repeated 3 times.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/RepeatingWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/RepeatingWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000136 RID: 310
	[Target("RepeatingWrapper", IsWrapper = true)]
	public class RepeatingTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RepeatingTargetWrapper" /> class.
		/// </summary>
		// Token: 0x06000A1B RID: 2587 RVA: 0x0001B980 File Offset: 0x00019B80
		public RepeatingTargetWrapper() : this(null, 3)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RepeatingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="repeatCount">The repeat count.</param>
		// Token: 0x06000A1C RID: 2588 RVA: 0x0001B98A File Offset: 0x00019B8A
		public RepeatingTargetWrapper(Target wrappedTarget, int repeatCount)
		{
			base.WrappedTarget = wrappedTarget;
			this.RepeatCount = repeatCount;
		}

		/// <summary>
		/// Gets or sets the number of times to repeat each log message.
		/// </summary>
		/// <docgen category="Repeating Options" order="10" />
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0001B9A8 File Offset: 0x00019BA8
		[DefaultValue(3)]
		public int RepeatCount { get; set; }

		/// <summary>
		/// Forwards the log message to the <see cref="P:NLog.Targets.Wrappers.WrapperTargetBase.WrappedTarget" /> by calling the <see cref="M:NLog.Targets.Target.Write(NLog.LogEventInfo)" /> method <see cref="P:NLog.Targets.Wrappers.RepeatingTargetWrapper.RepeatCount" /> times.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x06000A1F RID: 2591 RVA: 0x0001B9DC File Offset: 0x00019BDC
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			AsyncHelpers.Repeat(this.RepeatCount, logEvent.Continuation, delegate(AsyncContinuation cont)
			{
				this.WrappedTarget.WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(cont));
			});
		}
	}
}
