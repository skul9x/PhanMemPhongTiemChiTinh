using System;
using System.Collections.Generic;
using NLog.Config;
using NLog.Filters;
using NLog.Targets;

namespace NLog.Internal
{
	/// <summary>
	/// Represents target with a chain of filters which determine
	/// whether logging should happen.
	/// </summary>
	// Token: 0x02000087 RID: 135
	[NLogConfigurationItem]
	internal class TargetWithFilterChain
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.TargetWithFilterChain" /> class.
		/// </summary>
		/// <param name="target">The target.</param>
		/// <param name="filterChain">The filter chain.</param>
		// Token: 0x0600032C RID: 812 RVA: 0x0000A309 File Offset: 0x00008509
		public TargetWithFilterChain(Target target, IList<Filter> filterChain)
		{
			this.Target = target;
			this.FilterChain = filterChain;
			this.stackTraceUsage = StackTraceUsage.None;
		}

		/// <summary>
		/// Gets the target.
		/// </summary>
		/// <value>The target.</value>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000A326 File Offset: 0x00008526
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0000A32E File Offset: 0x0000852E
		public Target Target { get; private set; }

		/// <summary>
		/// Gets the filter chain.
		/// </summary>
		/// <value>The filter chain.</value>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000A337 File Offset: 0x00008537
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000A33F File Offset: 0x0000853F
		public IList<Filter> FilterChain { get; private set; }

		/// <summary>
		/// Gets or sets the next <see cref="T:NLog.Internal.TargetWithFilterChain" /> item in the chain.
		/// </summary>
		/// <value>The next item in the chain.</value>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000A348 File Offset: 0x00008548
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0000A350 File Offset: 0x00008550
		public TargetWithFilterChain NextInChain { get; set; }

		/// <summary>
		/// Gets the stack trace usage.
		/// </summary>
		/// <returns>A <see cref="T:NLog.Config.StackTraceUsage" /> value that determines stack trace handling.</returns>
		// Token: 0x06000333 RID: 819 RVA: 0x0000A359 File Offset: 0x00008559
		public StackTraceUsage GetStackTraceUsage()
		{
			return this.stackTraceUsage;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000A364 File Offset: 0x00008564
		internal void PrecalculateStackTraceUsage()
		{
			this.stackTraceUsage = StackTraceUsage.None;
			foreach (IUsesStackTrace usesStackTrace in ObjectGraphScanner.FindReachableObjects<IUsesStackTrace>(new object[]
			{
				this
			}))
			{
				StackTraceUsage stackTraceUsage = usesStackTrace.StackTraceUsage;
				if (stackTraceUsage > this.stackTraceUsage)
				{
					this.stackTraceUsage = stackTraceUsage;
					if (this.stackTraceUsage >= StackTraceUsage.WithSource)
					{
						return;
					}
				}
			}
		}

		// Token: 0x040000D8 RID: 216
		private StackTraceUsage stackTraceUsage;
	}
}
