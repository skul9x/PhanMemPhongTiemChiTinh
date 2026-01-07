using System;
using System.Collections.Generic;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// The base class for all targets which call methods (local or remote). 
	/// Manages parameters and type coercion.
	/// </summary>
	// Token: 0x02000115 RID: 277
	public abstract class MethodCallTargetBase : Target
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MethodCallTargetBase" /> class.
		/// </summary>
		// Token: 0x06000916 RID: 2326 RVA: 0x000191B0 File Offset: 0x000173B0
		protected MethodCallTargetBase()
		{
			this.Parameters = new List<MethodCallParameter>();
		}

		/// <summary>
		/// Gets the array of parameters to be passed.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x000191C3 File Offset: 0x000173C3
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x000191CB File Offset: 0x000173CB
		[ArrayParameter(typeof(MethodCallParameter), "parameter")]
		public IList<MethodCallParameter> Parameters { get; private set; }

		/// <summary>
		/// Prepares an array of parameters to be passed based on the logging event and calls DoInvoke().
		/// </summary>
		/// <param name="logEvent">
		/// The logging event.
		/// </param>
		// Token: 0x06000919 RID: 2329 RVA: 0x000191D4 File Offset: 0x000173D4
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			object[] array = new object[this.Parameters.Count];
			int num = 0;
			foreach (MethodCallParameter methodCallParameter in this.Parameters)
			{
				array[num++] = methodCallParameter.GetValue(logEvent.LogEvent);
			}
			this.DoInvoke(array, logEvent.Continuation);
		}

		/// <summary>
		/// Calls the target method. Must be implemented in concrete classes.
		/// </summary>
		/// <param name="parameters">Method call parameters.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x0600091A RID: 2330 RVA: 0x00019250 File Offset: 0x00017450
		protected virtual void DoInvoke(object[] parameters, AsyncContinuation continuation)
		{
			try
			{
				this.DoInvoke(parameters);
				continuation(null);
			}
			catch (Exception exception)
			{
				if (exception.MustBeRethrown())
				{
					throw;
				}
				continuation(exception);
			}
		}

		/// <summary>
		/// Calls the target method. Must be implemented in concrete classes.
		/// </summary>
		/// <param name="parameters">Method call parameters.</param>
		// Token: 0x0600091B RID: 2331
		protected abstract void DoInvoke(object[] parameters);
	}
}
