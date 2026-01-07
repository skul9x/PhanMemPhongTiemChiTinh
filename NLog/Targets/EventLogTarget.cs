using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log message to the Event Log.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/EventLog_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/EventLog/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/EventLog/Simple/Example.cs" />
	/// </example>
	// Token: 0x0200010A RID: 266
	[Target("EventLog")]
	public class EventLogTarget : TargetWithLayout, IInstallable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.EventLogTarget" /> class.
		/// </summary>
		// Token: 0x06000861 RID: 2145 RVA: 0x00016D79 File Offset: 0x00014F79
		public EventLogTarget()
		{
			this.Source = AppDomain.CurrentDomain.FriendlyName;
			this.Log = "Application";
			this.MachineName = ".";
		}

		/// <summary>
		/// Gets or sets the name of the machine on which Event Log service is running.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00016DA7 File Offset: 0x00014FA7
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x00016DAF File Offset: 0x00014FAF
		[DefaultValue(".")]
		public string MachineName { get; set; }

		/// <summary>
		/// Gets or sets the layout that renders event ID.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00016DB8 File Offset: 0x00014FB8
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x00016DC0 File Offset: 0x00014FC0
		public Layout EventId { get; set; }

		/// <summary>
		/// Gets or sets the layout that renders event Category.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00016DC9 File Offset: 0x00014FC9
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00016DD1 File Offset: 0x00014FD1
		public Layout Category { get; set; }

		/// <summary>
		/// Gets or sets the value to be used as the event Source.
		/// </summary>
		/// <remarks>
		/// By default this is the friendly name of the current AppDomain.
		/// </remarks>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00016DDA File Offset: 0x00014FDA
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x00016DE2 File Offset: 0x00014FE2
		public string Source { get; set; }

		/// <summary>
		/// Gets or sets the name of the Event Log to write to. This can be System, Application or 
		/// any user-defined name.
		/// </summary>
		/// <docgen category="Event Log Options" order="10" />
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00016DEB File Offset: 0x00014FEB
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x00016DF3 File Offset: 0x00014FF3
		[DefaultValue("Application")]
		public string Log { get; set; }

		/// <summary>
		/// Performs installation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x0600086C RID: 2156 RVA: 0x00016DFC File Offset: 0x00014FFC
		public void Install(InstallationContext installationContext)
		{
			if (EventLog.SourceExists(this.Source, this.MachineName))
			{
				string a = EventLog.LogNameFromSourceName(this.Source, this.MachineName);
				if (a != this.Log)
				{
					EventLog.DeleteEventSource(this.Source, this.MachineName);
					EventSourceCreationData sourceData = new EventSourceCreationData(this.Source, this.Log)
					{
						MachineName = this.MachineName
					};
					EventLog.CreateEventSource(sourceData);
					return;
				}
			}
			else
			{
				EventSourceCreationData sourceData2 = new EventSourceCreationData(this.Source, this.Log)
				{
					MachineName = this.MachineName
				};
				EventLog.CreateEventSource(sourceData2);
			}
		}

		/// <summary>
		/// Performs uninstallation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x0600086D RID: 2157 RVA: 0x00016E9D File Offset: 0x0001509D
		public void Uninstall(InstallationContext installationContext)
		{
			EventLog.DeleteEventSource(this.Source, this.MachineName);
		}

		/// <summary>
		/// Determines whether the item is installed.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		/// <returns>
		/// Value indicating whether the item is installed or null if it is not possible to determine.
		/// </returns>
		// Token: 0x0600086E RID: 2158 RVA: 0x00016EB0 File Offset: 0x000150B0
		public bool? IsInstalled(InstallationContext installationContext)
		{
			return new bool?(EventLog.SourceExists(this.Source, this.MachineName));
		}

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x0600086F RID: 2159 RVA: 0x00016EC8 File Offset: 0x000150C8
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			string a = EventLog.LogNameFromSourceName(this.Source, this.MachineName);
			if (a != this.Log)
			{
				this.CreateEventSourceIfNeeded();
			}
		}

		/// <summary>
		/// Writes the specified logging event to the event log. 
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000870 RID: 2160 RVA: 0x00016F04 File Offset: 0x00015104
		protected override void Write(LogEventInfo logEvent)
		{
			string text = this.Layout.Render(logEvent);
			if (text.Length > 16384)
			{
				text = text.Substring(0, 16384);
			}
			EventLogEntryType type;
			if (logEvent.Level >= LogLevel.Error)
			{
				type = EventLogEntryType.Error;
			}
			else if (logEvent.Level >= LogLevel.Warn)
			{
				type = EventLogEntryType.Warning;
			}
			else
			{
				type = EventLogEntryType.Information;
			}
			int eventID = 0;
			if (this.EventId != null)
			{
				eventID = Convert.ToInt32(this.EventId.Render(logEvent), CultureInfo.InvariantCulture);
			}
			short category = 0;
			if (this.Category != null)
			{
				category = Convert.ToInt16(this.Category.Render(logEvent), CultureInfo.InvariantCulture);
			}
			EventLog.WriteEntry(this.Source, text, type, eventID, category);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00016FB8 File Offset: 0x000151B8
		private void CreateEventSourceIfNeeded()
		{
			try
			{
				if (EventLog.SourceExists(this.Source, this.MachineName))
				{
					string a = EventLog.LogNameFromSourceName(this.Source, this.MachineName);
					if (a != this.Log)
					{
						EventLog.DeleteEventSource(this.Source, this.MachineName);
						EventSourceCreationData sourceData = new EventSourceCreationData(this.Source, this.Log)
						{
							MachineName = this.MachineName
						};
						EventLog.CreateEventSource(sourceData);
					}
				}
				else
				{
					EventSourceCreationData sourceData2 = new EventSourceCreationData(this.Source, this.Log)
					{
						MachineName = this.MachineName
					};
					EventLog.CreateEventSource(sourceData2);
				}
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Error when connecting to EventLog: {0}", new object[]
				{
					ex
				});
				throw;
			}
		}
	}
}
