using System;
using System.Diagnostics;
using System.Threading;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000069 RID: 105
	public class EventLogAppender : AppenderSkeleton
	{
		// Token: 0x060002BE RID: 702 RVA: 0x000081B7 File Offset: 0x000071B7
		public EventLogAppender()
		{
			this.m_applicationName = Thread.GetDomain().FriendlyName;
			this.m_logName = "Application";
			this.m_machineName = ".";
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000081F0 File Offset: 0x000071F0
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public EventLogAppender(ILayout layout) : this()
		{
			this.Layout = layout;
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x000081FF File Offset: 0x000071FF
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x00008207 File Offset: 0x00007207
		public string LogName
		{
			get
			{
				return this.m_logName;
			}
			set
			{
				this.m_logName = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00008210 File Offset: 0x00007210
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x00008218 File Offset: 0x00007218
		public string ApplicationName
		{
			get
			{
				return this.m_applicationName;
			}
			set
			{
				this.m_applicationName = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00008221 File Offset: 0x00007221
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x00008229 File Offset: 0x00007229
		public string MachineName
		{
			get
			{
				return this.m_machineName;
			}
			set
			{
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000822B File Offset: 0x0000722B
		public void AddMapping(EventLogAppender.Level2EventLogEntryType mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00008239 File Offset: 0x00007239
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x00008241 File Offset: 0x00007241
		public SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000824C File Offset: 0x0000724C
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			bool flag = false;
			string text = null;
			using (this.SecurityContext.Impersonate(this))
			{
				flag = EventLog.SourceExists(this.m_applicationName);
				if (flag)
				{
					text = EventLog.LogNameFromSourceName(this.m_applicationName, this.m_machineName);
				}
			}
			if (flag && text != this.m_logName)
			{
				LogLog.Debug(string.Concat(new string[]
				{
					"EventLogAppender: Changing event source [",
					this.m_applicationName,
					"] from log [",
					text,
					"] to log [",
					this.m_logName,
					"]"
				}));
			}
			else if (!flag)
			{
				LogLog.Debug(string.Concat(new string[]
				{
					"EventLogAppender: Creating event source Source [",
					this.m_applicationName,
					"] in log ",
					this.m_logName,
					"]"
				}));
			}
			string text2 = null;
			using (this.SecurityContext.Impersonate(this))
			{
				if (flag && text != this.m_logName)
				{
					EventLog.DeleteEventSource(this.m_applicationName, this.m_machineName);
					EventLogAppender.CreateEventSource(this.m_applicationName, this.m_logName, this.m_machineName);
					text2 = EventLog.LogNameFromSourceName(this.m_applicationName, this.m_machineName);
				}
				else if (!flag)
				{
					EventLogAppender.CreateEventSource(this.m_applicationName, this.m_logName, this.m_machineName);
					text2 = EventLog.LogNameFromSourceName(this.m_applicationName, this.m_machineName);
				}
			}
			this.m_levelMapping.ActivateOptions();
			LogLog.Debug(string.Concat(new string[]
			{
				"EventLogAppender: Source [",
				this.m_applicationName,
				"] is registered to log [",
				text2,
				"]"
			}));
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000845C File Offset: 0x0000745C
		private static void CreateEventSource(string source, string logName, string machineName)
		{
			EventLog.CreateEventSource(source, logName, machineName);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00008468 File Offset: 0x00007468
		protected override void Append(LoggingEvent loggingEvent)
		{
			int eventID = 0;
			object obj = loggingEvent.LookupProperty("EventID");
			if (obj != null)
			{
				if (obj is int)
				{
					eventID = (int)obj;
				}
				else
				{
					string text = obj as string;
					if (text != null && text.Length > 0)
					{
						int num;
						if (SystemInfo.TryParse(text, out num))
						{
							eventID = num;
						}
						else
						{
							this.ErrorHandler.Error("Unable to parse event ID property [" + text + "].");
						}
					}
				}
			}
			try
			{
				string text2 = base.RenderLoggingEvent(loggingEvent);
				if (text2.Length > 32000)
				{
					text2 = text2.Substring(0, 32000);
				}
				EventLogEntryType entryType = this.GetEntryType(loggingEvent.Level);
				using (this.SecurityContext.Impersonate(this))
				{
					EventLog.WriteEntry(this.m_applicationName, text2, entryType, eventID);
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new string[]
				{
					"Unable to write to event log [",
					this.m_logName,
					"] using source [",
					this.m_applicationName,
					"]"
				}), e);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002CC RID: 716 RVA: 0x000085A0 File Offset: 0x000075A0
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000085A4 File Offset: 0x000075A4
		protected virtual EventLogEntryType GetEntryType(Level level)
		{
			EventLogAppender.Level2EventLogEntryType level2EventLogEntryType = this.m_levelMapping.Lookup(level) as EventLogAppender.Level2EventLogEntryType;
			if (level2EventLogEntryType != null)
			{
				return level2EventLogEntryType.EventLogEntryType;
			}
			if (level >= Level.Error)
			{
				return EventLogEntryType.Error;
			}
			if (level == Level.Warn)
			{
				return EventLogEntryType.Warning;
			}
			return EventLogEntryType.Information;
		}

		// Token: 0x040000E1 RID: 225
		private string m_logName;

		// Token: 0x040000E2 RID: 226
		private string m_applicationName;

		// Token: 0x040000E3 RID: 227
		private string m_machineName;

		// Token: 0x040000E4 RID: 228
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x040000E5 RID: 229
		private SecurityContext m_securityContext;

		// Token: 0x0200006A RID: 106
		public class Level2EventLogEntryType : LevelMappingEntry
		{
			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060002CE RID: 718 RVA: 0x000085EC File Offset: 0x000075EC
			// (set) Token: 0x060002CF RID: 719 RVA: 0x000085F4 File Offset: 0x000075F4
			public EventLogEntryType EventLogEntryType
			{
				get
				{
					return this.m_entryType;
				}
				set
				{
					this.m_entryType = value;
				}
			}

			// Token: 0x040000E6 RID: 230
			private EventLogEntryType m_entryType;
		}
	}
}
