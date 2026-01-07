using System;
using NLog.Common;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Filters log entries based on a condition.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/FilteringWrapper_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes the messages not contains the string '1' to be ignored.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/FilteringWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/FilteringWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000130 RID: 304
	[Target("FilteringWrapper", IsWrapper = true)]
	public class FilteringTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FilteringTargetWrapper" /> class.
		/// </summary>
		// Token: 0x060009F2 RID: 2546 RVA: 0x0001B35A File Offset: 0x0001955A
		public FilteringTargetWrapper()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FilteringTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="condition">The condition.</param>
		// Token: 0x060009F3 RID: 2547 RVA: 0x0001B362 File Offset: 0x00019562
		public FilteringTargetWrapper(Target wrappedTarget, ConditionExpression condition)
		{
			base.WrappedTarget = wrappedTarget;
			this.Condition = condition;
		}

		/// <summary>
		/// Gets or sets the condition expression. Log events who meet this condition will be forwarded 
		/// to the wrapped target.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0001B378 File Offset: 0x00019578
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0001B380 File Offset: 0x00019580
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Checks the condition against the passed log event.
		/// If the condition is met, the log event is forwarded to
		/// the wrapped target.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x060009F6 RID: 2550 RVA: 0x0001B38C File Offset: 0x0001958C
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			object obj = this.Condition.Evaluate(logEvent.LogEvent);
			if (FilteringTargetWrapper.boxedBooleanTrue.Equals(obj))
			{
				base.WrappedTarget.WriteAsyncLogEvent(logEvent);
				return;
			}
			logEvent.Continuation(null);
		}

		// Token: 0x04000340 RID: 832
		private static readonly object boxedBooleanTrue = true;
	}
}
