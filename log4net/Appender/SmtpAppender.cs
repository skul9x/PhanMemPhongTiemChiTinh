using System;
using System.Globalization;
using System.IO;
using System.Web.Mail;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x02000078 RID: 120
	public class SmtpAppender : BufferingAppenderSkeleton
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000A8A1 File Offset: 0x000098A1
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000A8A9 File Offset: 0x000098A9
		public string To
		{
			get
			{
				return this.m_to;
			}
			set
			{
				this.m_to = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000A8B2 File Offset: 0x000098B2
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000A8BA File Offset: 0x000098BA
		public string From
		{
			get
			{
				return this.m_from;
			}
			set
			{
				this.m_from = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000A8C3 File Offset: 0x000098C3
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000A8CB File Offset: 0x000098CB
		public string Subject
		{
			get
			{
				return this.m_subject;
			}
			set
			{
				this.m_subject = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000A8D4 File Offset: 0x000098D4
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0000A8DC File Offset: 0x000098DC
		public string SmtpHost
		{
			get
			{
				return this.m_smtpHost;
			}
			set
			{
				this.m_smtpHost = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000A8E5 File Offset: 0x000098E5
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000A8E8 File Offset: 0x000098E8
		[Obsolete("Use the BufferingAppenderSkeleton Fix methods")]
		public bool LocationInfo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000A8EA File Offset: 0x000098EA
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000A8F2 File Offset: 0x000098F2
		public SmtpAppender.SmtpAuthentication Authentication
		{
			get
			{
				return this.m_authentication;
			}
			set
			{
				this.m_authentication = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000A8FB File Offset: 0x000098FB
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0000A903 File Offset: 0x00009903
		public string Username
		{
			get
			{
				return this.m_username;
			}
			set
			{
				this.m_username = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000A90C File Offset: 0x0000990C
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000A914 File Offset: 0x00009914
		public string Password
		{
			get
			{
				return this.m_password;
			}
			set
			{
				this.m_password = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000A91D File Offset: 0x0000991D
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000A925 File Offset: 0x00009925
		public int Port
		{
			get
			{
				return this.m_port;
			}
			set
			{
				this.m_port = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000A92E File Offset: 0x0000992E
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000A936 File Offset: 0x00009936
		public MailPriority Priority
		{
			get
			{
				return this.m_mailPriority;
			}
			set
			{
				this.m_mailPriority = value;
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000A940 File Offset: 0x00009940
		protected override void SendBuffer(LoggingEvent[] events)
		{
			try
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				string text = this.Layout.Header;
				if (text != null)
				{
					stringWriter.Write(text);
				}
				for (int i = 0; i < events.Length; i++)
				{
					base.RenderLoggingEvent(stringWriter, events[i]);
				}
				text = this.Layout.Footer;
				if (text != null)
				{
					stringWriter.Write(text);
				}
				this.SendEmail(stringWriter.ToString());
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Error occurred while sending e-mail notification.", e);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000A9D0 File Offset: 0x000099D0
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000A9D4 File Offset: 0x000099D4
		protected virtual void SendEmail(string messageBody)
		{
			MailMessage mailMessage = new MailMessage();
			mailMessage.Body = messageBody;
			mailMessage.From = this.m_from;
			mailMessage.To = this.m_to;
			mailMessage.Subject = this.m_subject;
			mailMessage.Priority = this.m_mailPriority;
			if (this.m_authentication != SmtpAppender.SmtpAuthentication.None)
			{
				this.ErrorHandler.Error("SmtpAppender: Authentication is only supported on the MS .NET 1.1 or MS .NET 2.0 builds of log4net");
			}
			if (this.m_port != 25)
			{
				this.ErrorHandler.Error("SmtpAppender: Server Port is only supported on the MS .NET 1.1 or MS .NET 2.0 builds of log4net");
			}
			if (this.m_smtpHost != null && this.m_smtpHost.Length > 0)
			{
				SmtpMail.SmtpServer = this.m_smtpHost;
			}
			SmtpMail.Send(mailMessage);
		}

		// Token: 0x0400010F RID: 271
		private string m_to;

		// Token: 0x04000110 RID: 272
		private string m_from;

		// Token: 0x04000111 RID: 273
		private string m_subject;

		// Token: 0x04000112 RID: 274
		private string m_smtpHost;

		// Token: 0x04000113 RID: 275
		private SmtpAppender.SmtpAuthentication m_authentication;

		// Token: 0x04000114 RID: 276
		private string m_username;

		// Token: 0x04000115 RID: 277
		private string m_password;

		// Token: 0x04000116 RID: 278
		private int m_port = 25;

		// Token: 0x04000117 RID: 279
		private MailPriority m_mailPriority;

		// Token: 0x02000079 RID: 121
		public enum SmtpAuthentication
		{
			// Token: 0x04000119 RID: 281
			None,
			// Token: 0x0400011A RID: 282
			Basic,
			// Token: 0x0400011B RID: 283
			Ntlm
		}
	}
}
