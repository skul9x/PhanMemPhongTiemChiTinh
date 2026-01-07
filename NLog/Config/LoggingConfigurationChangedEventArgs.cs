using System;

namespace NLog.Config
{
	/// <summary>
	/// Arguments for <see cref="E:NLog.LogFactory.ConfigurationChanged" /> events.
	/// </summary>
	// Token: 0x02000031 RID: 49
	public class LoggingConfigurationChangedEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.LoggingConfigurationChangedEventArgs" /> class.
		/// </summary>
		/// <param name="oldConfiguration">The old configuration.</param>
		/// <param name="newConfiguration">The new configuration.</param>
		// Token: 0x0600014F RID: 335 RVA: 0x00005614 File Offset: 0x00003814
		internal LoggingConfigurationChangedEventArgs(LoggingConfiguration oldConfiguration, LoggingConfiguration newConfiguration)
		{
			this.OldConfiguration = oldConfiguration;
			this.NewConfiguration = newConfiguration;
		}

		/// <summary>
		/// Gets the old configuration.
		/// </summary>
		/// <value>The old configuration.</value>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000562A File Offset: 0x0000382A
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00005632 File Offset: 0x00003832
		public LoggingConfiguration OldConfiguration { get; private set; }

		/// <summary>
		/// Gets the new configuration.
		/// </summary>
		/// <value>The new configuration.</value>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000563B File Offset: 0x0000383B
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00005643 File Offset: 0x00003843
		public LoggingConfiguration NewConfiguration { get; private set; }
	}
}
