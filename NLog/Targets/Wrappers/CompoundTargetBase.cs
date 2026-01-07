using System;
using System.Collections.Generic;
using System.Text;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// A base class for targets which wrap other (multiple) targets
	/// and provide various forms of target routing.
	/// </summary>
	// Token: 0x0200012D RID: 301
	public abstract class CompoundTargetBase : Target
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.CompoundTargetBase" /> class.
		/// </summary>
		/// <param name="targets">The targets.</param>
		// Token: 0x060009E0 RID: 2528 RVA: 0x0001AF88 File Offset: 0x00019188
		protected CompoundTargetBase(params Target[] targets)
		{
			this.Targets = new List<Target>(targets);
		}

		/// <summary>
		/// Gets the collection of targets managed by this compound target.
		/// </summary>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0001AF9C File Offset: 0x0001919C
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x0001AFA4 File Offset: 0x000191A4
		public IList<Target> Targets { get; private set; }

		/// <summary>
		/// Returns the text representation of the object. Used for diagnostics.
		/// </summary>
		/// <returns>A string that describes the target.</returns>
		// Token: 0x060009E3 RID: 2531 RVA: 0x0001AFB0 File Offset: 0x000191B0
		public override string ToString()
		{
			string value = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.ToString());
			stringBuilder.Append("(");
			foreach (Target target in this.Targets)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(target.ToString());
				value = ", ";
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Writes logging event to the log target.
		/// </summary>
		/// <param name="logEvent">Logging event to be written out.</param>
		// Token: 0x060009E4 RID: 2532 RVA: 0x0001B048 File Offset: 0x00019248
		protected override void Write(LogEventInfo logEvent)
		{
			throw new NotSupportedException("This target must not be invoked in a synchronous way.");
		}

		/// <summary>
		/// Flush any pending log messages for all wrapped targets.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060009E5 RID: 2533 RVA: 0x0001B05D File Offset: 0x0001925D
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			AsyncHelpers.ForEachItemInParallel<Target>(this.Targets, asyncContinuation, delegate(Target t, AsyncContinuation c)
			{
				t.Flush(c);
			});
		}
	}
}
