using System;
using System.Runtime.InteropServices;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x020000A7 RID: 167
	public class LocalSyslogAppender : AppenderSkeleton
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0000EFEF File Offset: 0x0000DFEF
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x0000EFF7 File Offset: 0x0000DFF7
		public string Identity
		{
			get
			{
				return this.m_identity;
			}
			set
			{
				this.m_identity = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000F000 File Offset: 0x0000E000
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0000F008 File Offset: 0x0000E008
		public LocalSyslogAppender.SyslogFacility Facility
		{
			get
			{
				return this.m_facility;
			}
			set
			{
				this.m_facility = value;
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000F011 File Offset: 0x0000E011
		public void AddMapping(LocalSyslogAppender.LevelSeverity mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000F020 File Offset: 0x0000E020
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
			string text = this.m_identity;
			if (text == null)
			{
				text = SystemInfo.ApplicationFriendlyName;
			}
			this.m_handleToIdentity = Marshal.StringToHGlobalAnsi(text);
			LocalSyslogAppender.openlog(this.m_handleToIdentity, 1, this.m_facility);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000F06C File Offset: 0x0000E06C
		protected override void Append(LoggingEvent loggingEvent)
		{
			int priority = LocalSyslogAppender.GeneratePriority(this.m_facility, this.GetSeverity(loggingEvent.Level));
			string message = base.RenderLoggingEvent(loggingEvent);
			LocalSyslogAppender.syslog(priority, "%s", message);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000F0A8 File Offset: 0x0000E0A8
		protected override void OnClose()
		{
			base.OnClose();
			try
			{
				LocalSyslogAppender.closelog();
			}
			catch (DllNotFoundException)
			{
			}
			if (this.m_handleToIdentity != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_handleToIdentity);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000F0F4 File Offset: 0x0000E0F4
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0000F0F8 File Offset: 0x0000E0F8
		protected virtual LocalSyslogAppender.SyslogSeverity GetSeverity(Level level)
		{
			LocalSyslogAppender.LevelSeverity levelSeverity = this.m_levelMapping.Lookup(level) as LocalSyslogAppender.LevelSeverity;
			if (levelSeverity != null)
			{
				return levelSeverity.Severity;
			}
			if (level >= Level.Alert)
			{
				return LocalSyslogAppender.SyslogSeverity.Alert;
			}
			if (level >= Level.Critical)
			{
				return LocalSyslogAppender.SyslogSeverity.Critical;
			}
			if (level >= Level.Error)
			{
				return LocalSyslogAppender.SyslogSeverity.Error;
			}
			if (level >= Level.Warn)
			{
				return LocalSyslogAppender.SyslogSeverity.Warning;
			}
			if (level >= Level.Notice)
			{
				return LocalSyslogAppender.SyslogSeverity.Notice;
			}
			if (level >= Level.Info)
			{
				return LocalSyslogAppender.SyslogSeverity.Informational;
			}
			return LocalSyslogAppender.SyslogSeverity.Debug;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000F17C File Offset: 0x0000E17C
		private static int GeneratePriority(LocalSyslogAppender.SyslogFacility facility, LocalSyslogAppender.SyslogSeverity severity)
		{
			return (int)(facility * LocalSyslogAppender.SyslogFacility.Uucp + (int)severity);
		}

		// Token: 0x0600049A RID: 1178
		[DllImport("libc")]
		private static extern void openlog(IntPtr ident, int option, LocalSyslogAppender.SyslogFacility facility);

		// Token: 0x0600049B RID: 1179
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern void syslog(int priority, string format, string message);

		// Token: 0x0600049C RID: 1180
		[DllImport("libc")]
		private static extern void closelog();

		// Token: 0x040001A8 RID: 424
		private LocalSyslogAppender.SyslogFacility m_facility = LocalSyslogAppender.SyslogFacility.User;

		// Token: 0x040001A9 RID: 425
		private string m_identity;

		// Token: 0x040001AA RID: 426
		private IntPtr m_handleToIdentity = IntPtr.Zero;

		// Token: 0x040001AB RID: 427
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x020000A8 RID: 168
		public enum SyslogSeverity
		{
			// Token: 0x040001AD RID: 429
			Emergency,
			// Token: 0x040001AE RID: 430
			Alert,
			// Token: 0x040001AF RID: 431
			Critical,
			// Token: 0x040001B0 RID: 432
			Error,
			// Token: 0x040001B1 RID: 433
			Warning,
			// Token: 0x040001B2 RID: 434
			Notice,
			// Token: 0x040001B3 RID: 435
			Informational,
			// Token: 0x040001B4 RID: 436
			Debug
		}

		// Token: 0x020000A9 RID: 169
		public enum SyslogFacility
		{
			// Token: 0x040001B6 RID: 438
			Kernel,
			// Token: 0x040001B7 RID: 439
			User,
			// Token: 0x040001B8 RID: 440
			Mail,
			// Token: 0x040001B9 RID: 441
			Daemons,
			// Token: 0x040001BA RID: 442
			Authorization,
			// Token: 0x040001BB RID: 443
			Syslog,
			// Token: 0x040001BC RID: 444
			Printer,
			// Token: 0x040001BD RID: 445
			News,
			// Token: 0x040001BE RID: 446
			Uucp,
			// Token: 0x040001BF RID: 447
			Clock,
			// Token: 0x040001C0 RID: 448
			Authorization2,
			// Token: 0x040001C1 RID: 449
			Ftp,
			// Token: 0x040001C2 RID: 450
			Ntp,
			// Token: 0x040001C3 RID: 451
			Audit,
			// Token: 0x040001C4 RID: 452
			Alert,
			// Token: 0x040001C5 RID: 453
			Clock2,
			// Token: 0x040001C6 RID: 454
			Local0,
			// Token: 0x040001C7 RID: 455
			Local1,
			// Token: 0x040001C8 RID: 456
			Local2,
			// Token: 0x040001C9 RID: 457
			Local3,
			// Token: 0x040001CA RID: 458
			Local4,
			// Token: 0x040001CB RID: 459
			Local5,
			// Token: 0x040001CC RID: 460
			Local6,
			// Token: 0x040001CD RID: 461
			Local7
		}

		// Token: 0x020000AA RID: 170
		public class LevelSeverity : LevelMappingEntry
		{
			// Token: 0x17000108 RID: 264
			// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000F183 File Offset: 0x0000E183
			// (set) Token: 0x0600049E RID: 1182 RVA: 0x0000F18B File Offset: 0x0000E18B
			public LocalSyslogAppender.SyslogSeverity Severity
			{
				get
				{
					return this.m_severity;
				}
				set
				{
					this.m_severity = value;
				}
			}

			// Token: 0x040001CE RID: 462
			private LocalSyslogAppender.SyslogSeverity m_severity;
		}
	}
}
