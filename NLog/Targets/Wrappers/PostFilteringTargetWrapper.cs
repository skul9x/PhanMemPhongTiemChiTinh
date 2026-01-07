using System;
using System.Collections.Generic;
using NLog.Common;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Filters buffered log entries based on a set of conditions that are evaluated on a group of events.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/PostFilteringWrapper_target">Documentation on NLog Wiki</seealso>
	/// <remarks>
	/// PostFilteringWrapper must be used with some type of buffering target or wrapper, such as
	/// AsyncTargetWrapper, BufferingWrapper or ASPNetBufferingWrapper.
	/// </remarks>
	/// <example>
	/// <p>
	/// This example works like this. If there are no Warn,Error or Fatal messages in the buffer
	/// only Info messages are written to the file, but if there are any warnings or errors, 
	/// the output includes detailed trace (levels &gt;= Debug). You can plug in a different type
	/// of buffering wrapper (such as ASPNetBufferingWrapper) to achieve different
	/// functionality.
	/// </p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/PostFilteringWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/PostFilteringWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000134 RID: 308
	[Target("PostFilteringWrapper", IsWrapper = true)]
	public class PostFilteringTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.PostFilteringTargetWrapper" /> class.
		/// </summary>
		// Token: 0x06000A11 RID: 2577 RVA: 0x0001B6D6 File Offset: 0x000198D6
		public PostFilteringTargetWrapper()
		{
			this.Rules = new List<FilteringRule>();
		}

		/// <summary>
		/// Gets or sets the default filter to be applied when no specific rule matches.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x0001B6E9 File Offset: 0x000198E9
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0001B6F1 File Offset: 0x000198F1
		public ConditionExpression DefaultFilter { get; set; }

		/// <summary>
		/// Gets the collection of filtering rules. The rules are processed top-down
		/// and the first rule that matches determines the filtering condition to
		/// be applied to log events.
		/// </summary>
		/// <docgen category="Filtering Rules" order="10" />
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0001B6FA File Offset: 0x000198FA
		// (set) Token: 0x06000A15 RID: 2581 RVA: 0x0001B702 File Offset: 0x00019902
		[ArrayParameter(typeof(FilteringRule), "when")]
		public IList<FilteringRule> Rules { get; private set; }

		/// <summary>
		/// Evaluates all filtering rules to find the first one that matches.
		/// The matching rule determines the filtering condition to be applied
		/// to all items in a buffer. If no condition matches, default filter
		/// is applied to the array of log events.
		/// </summary>
		/// <param name="logEvents">Array of log events to be post-filtered.</param>
		// Token: 0x06000A16 RID: 2582 RVA: 0x0001B70C File Offset: 0x0001990C
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			ConditionExpression conditionExpression = null;
			InternalLogger.Trace("Running {0} on {1} events", new object[]
			{
				this,
				logEvents.Length
			});
			for (int i = 0; i < logEvents.Length; i++)
			{
				foreach (FilteringRule filteringRule in this.Rules)
				{
					object obj = filteringRule.Exists.Evaluate(logEvents[i].LogEvent);
					if (PostFilteringTargetWrapper.boxedTrue.Equals(obj))
					{
						InternalLogger.Trace("Rule matched: {0}", new object[]
						{
							filteringRule.Exists
						});
						conditionExpression = filteringRule.Filter;
						break;
					}
				}
				if (conditionExpression != null)
				{
					break;
				}
			}
			if (conditionExpression == null)
			{
				conditionExpression = this.DefaultFilter;
			}
			if (conditionExpression == null)
			{
				base.WrappedTarget.WriteAsyncLogEvents(logEvents);
				return;
			}
			InternalLogger.Trace("Filter to apply: {0}", new object[]
			{
				conditionExpression
			});
			List<AsyncLogEventInfo> list = new List<AsyncLogEventInfo>();
			for (int j = 0; j < logEvents.Length; j++)
			{
				object obj2 = conditionExpression.Evaluate(logEvents[j].LogEvent);
				if (PostFilteringTargetWrapper.boxedTrue.Equals(obj2))
				{
					list.Add(logEvents[j]);
				}
				else
				{
					logEvents[j].Continuation(null);
				}
			}
			InternalLogger.Trace("After filtering: {0} events.", new object[]
			{
				list.Count
			});
			if (list.Count > 0)
			{
				InternalLogger.Trace("Sending to {0}", new object[]
				{
					base.WrappedTarget
				});
				base.WrappedTarget.WriteAsyncLogEvents(list.ToArray());
			}
		}

		// Token: 0x0400034E RID: 846
		private static object boxedTrue = true;
	}
}
