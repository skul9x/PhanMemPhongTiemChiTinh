using System;
using NLog.Common;
using NLog.Config;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Base class for targets wrap other (single) targets.
	/// </summary>
	// Token: 0x02000128 RID: 296
	public abstract class WrapperTargetBase : Target
	{
		/// <summary>
		/// Gets or sets the target that is wrapped by this target.
		/// </summary>
		/// <docgen category="General Options" order="11" />
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0001A9AC File Offset: 0x00018BAC
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0001A9B4 File Offset: 0x00018BB4
		[RequiredParameter]
		public Target WrappedTarget { get; set; }

		/// <summary>
		/// Returns the text representation of the object. Used for diagnostics.
		/// </summary>
		/// <returns>A string that describes the target.</returns>
		// Token: 0x060009B6 RID: 2486 RVA: 0x0001A9C0 File Offset: 0x00018BC0
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				base.ToString(),
				"(",
				this.WrappedTarget,
				")"
			});
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060009B7 RID: 2487 RVA: 0x0001A9FC File Offset: 0x00018BFC
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			this.WrappedTarget.Flush(asyncContinuation);
		}

		/// <summary>
		/// Writes logging event to the log target. Must be overridden in inheriting
		/// classes.
		/// </summary>
		/// <param name="logEvent">Logging event to be written out.</param>
		// Token: 0x060009B8 RID: 2488 RVA: 0x0001AA0A File Offset: 0x00018C0A
		protected sealed override void Write(LogEventInfo logEvent)
		{
			throw new NotSupportedException("This target must not be invoked in a synchronous way.");
		}
	}
}
