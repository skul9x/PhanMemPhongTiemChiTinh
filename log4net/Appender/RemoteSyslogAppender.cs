using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000064 RID: 100
	public class RemoteSyslogAppender : UdpAppender
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x00007DE4 File Offset: 0x00006DE4
		public RemoteSyslogAppender()
		{
			base.RemotePort = 514;
			base.RemoteAddress = IPAddress.Parse("127.0.0.1");
			base.Encoding = Encoding.ASCII;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00007E24 File Offset: 0x00006E24
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00007E2C File Offset: 0x00006E2C
		public PatternLayout Identity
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00007E35 File Offset: 0x00006E35
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00007E3D File Offset: 0x00006E3D
		public RemoteSyslogAppender.SyslogFacility Facility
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

		// Token: 0x060002A9 RID: 681 RVA: 0x00007E46 File Offset: 0x00006E46
		public void AddMapping(RemoteSyslogAppender.LevelSeverity mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00007E54 File Offset: 0x00006E54
		protected override void Append(LoggingEvent loggingEvent)
		{
			try
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				int value = RemoteSyslogAppender.GeneratePriority(this.m_facility, this.GetSeverity(loggingEvent.Level));
				stringWriter.Write('<');
				stringWriter.Write(value);
				stringWriter.Write('>');
				if (this.m_identity != null)
				{
					this.m_identity.Format(stringWriter, loggingEvent);
				}
				else
				{
					stringWriter.Write(loggingEvent.Domain);
				}
				stringWriter.Write(": ");
				base.RenderLoggingEvent(stringWriter, loggingEvent);
				string text = stringWriter.ToString();
				byte[] bytes = base.Encoding.GetBytes(text.ToCharArray());
				base.Client.Send(bytes, bytes.Length, base.RemoteEndPoint);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"Unable to send logging event to remote syslog ",
					base.RemoteAddress.ToString(),
					" on port ",
					base.RemotePort,
					"."
				}), e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00007F6C File Offset: 0x00006F6C
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00007F80 File Offset: 0x00006F80
		protected virtual RemoteSyslogAppender.SyslogSeverity GetSeverity(Level level)
		{
			RemoteSyslogAppender.LevelSeverity levelSeverity = this.m_levelMapping.Lookup(level) as RemoteSyslogAppender.LevelSeverity;
			if (levelSeverity != null)
			{
				return levelSeverity.Severity;
			}
			if (level >= Level.Alert)
			{
				return RemoteSyslogAppender.SyslogSeverity.Alert;
			}
			if (level >= Level.Critical)
			{
				return RemoteSyslogAppender.SyslogSeverity.Critical;
			}
			if (level >= Level.Error)
			{
				return RemoteSyslogAppender.SyslogSeverity.Error;
			}
			if (level >= Level.Warn)
			{
				return RemoteSyslogAppender.SyslogSeverity.Warning;
			}
			if (level >= Level.Notice)
			{
				return RemoteSyslogAppender.SyslogSeverity.Notice;
			}
			if (level >= Level.Info)
			{
				return RemoteSyslogAppender.SyslogSeverity.Informational;
			}
			return RemoteSyslogAppender.SyslogSeverity.Debug;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00008004 File Offset: 0x00007004
		public static int GeneratePriority(RemoteSyslogAppender.SyslogFacility facility, RemoteSyslogAppender.SyslogSeverity severity)
		{
			if (facility < RemoteSyslogAppender.SyslogFacility.Kernel || facility > RemoteSyslogAppender.SyslogFacility.Local7)
			{
				throw new ArgumentException("SyslogFacility out of range", "facility");
			}
			if (severity < RemoteSyslogAppender.SyslogSeverity.Emergency || severity > RemoteSyslogAppender.SyslogSeverity.Debug)
			{
				throw new ArgumentException("SyslogSeverity out of range", "severity");
			}
			return (int)(facility * RemoteSyslogAppender.SyslogFacility.Uucp + (int)severity);
		}

		// Token: 0x040000B6 RID: 182
		private const int DefaultSyslogPort = 514;

		// Token: 0x040000B7 RID: 183
		private RemoteSyslogAppender.SyslogFacility m_facility = RemoteSyslogAppender.SyslogFacility.User;

		// Token: 0x040000B8 RID: 184
		private PatternLayout m_identity;

		// Token: 0x040000B9 RID: 185
		private LevelMapping m_levelMapping = new LevelMapping();

		// Token: 0x02000065 RID: 101
		public enum SyslogSeverity
		{
			// Token: 0x040000BB RID: 187
			Emergency,
			// Token: 0x040000BC RID: 188
			Alert,
			// Token: 0x040000BD RID: 189
			Critical,
			// Token: 0x040000BE RID: 190
			Error,
			// Token: 0x040000BF RID: 191
			Warning,
			// Token: 0x040000C0 RID: 192
			Notice,
			// Token: 0x040000C1 RID: 193
			Informational,
			// Token: 0x040000C2 RID: 194
			Debug
		}

		// Token: 0x02000066 RID: 102
		public enum SyslogFacility
		{
			// Token: 0x040000C4 RID: 196
			Kernel,
			// Token: 0x040000C5 RID: 197
			User,
			// Token: 0x040000C6 RID: 198
			Mail,
			// Token: 0x040000C7 RID: 199
			Daemons,
			// Token: 0x040000C8 RID: 200
			Authorization,
			// Token: 0x040000C9 RID: 201
			Syslog,
			// Token: 0x040000CA RID: 202
			Printer,
			// Token: 0x040000CB RID: 203
			News,
			// Token: 0x040000CC RID: 204
			Uucp,
			// Token: 0x040000CD RID: 205
			Clock,
			// Token: 0x040000CE RID: 206
			Authorization2,
			// Token: 0x040000CF RID: 207
			Ftp,
			// Token: 0x040000D0 RID: 208
			Ntp,
			// Token: 0x040000D1 RID: 209
			Audit,
			// Token: 0x040000D2 RID: 210
			Alert,
			// Token: 0x040000D3 RID: 211
			Clock2,
			// Token: 0x040000D4 RID: 212
			Local0,
			// Token: 0x040000D5 RID: 213
			Local1,
			// Token: 0x040000D6 RID: 214
			Local2,
			// Token: 0x040000D7 RID: 215
			Local3,
			// Token: 0x040000D8 RID: 216
			Local4,
			// Token: 0x040000D9 RID: 217
			Local5,
			// Token: 0x040000DA RID: 218
			Local6,
			// Token: 0x040000DB RID: 219
			Local7
		}

		// Token: 0x02000067 RID: 103
		public class LevelSeverity : LevelMappingEntry
		{
			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060002AE RID: 686 RVA: 0x0000803C File Offset: 0x0000703C
			// (set) Token: 0x060002AF RID: 687 RVA: 0x00008044 File Offset: 0x00007044
			public RemoteSyslogAppender.SyslogSeverity Severity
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

			// Token: 0x040000DC RID: 220
			private RemoteSyslogAppender.SyslogSeverity m_severity;
		}
	}
}
