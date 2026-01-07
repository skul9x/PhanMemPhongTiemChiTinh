using System;

namespace NLog.Config
{
	/// <summary>
	/// Arguments for <see cref="E:NLog.LogFactory.ConfigurationReloaded" />.
	/// </summary>
	// Token: 0x02000032 RID: 50
	public class LoggingConfigurationReloadedEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.LoggingConfigurationReloadedEventArgs" /> class.
		/// </summary>
		/// <param name="succeeded">Whether configuration reload has succeeded.</param>
		/// <param name="exception">The exception during configuration reload.</param>
		// Token: 0x06000154 RID: 340 RVA: 0x0000564C File Offset: 0x0000384C
		internal LoggingConfigurationReloadedEventArgs(bool succeeded, Exception exception)
		{
			this.Succeeded = succeeded;
			this.Exception = exception;
		}

		/// <summary>
		/// Gets a value indicating whether configuration reload has succeeded.
		/// </summary>
		/// <value>A value of <c>true</c> if succeeded; otherwise, <c>false</c>.</value>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00005662 File Offset: 0x00003862
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000566A File Offset: 0x0000386A
		public bool Succeeded { get; private set; }

		/// <summary>
		/// Gets the exception which occurred during configuration reload.
		/// </summary>
		/// <value>The exception.</value>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00005673 File Offset: 0x00003873
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000567B File Offset: 0x0000387B
		public Exception Exception { get; private set; }
	}
}
