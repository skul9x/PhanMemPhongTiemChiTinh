using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000062 RID: 98
	public class SmtpPickupDirAppender : BufferingAppenderSkeleton
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00007799 File Offset: 0x00006799
		// (set) Token: 0x06000285 RID: 645 RVA: 0x000077A1 File Offset: 0x000067A1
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000286 RID: 646 RVA: 0x000077AA File Offset: 0x000067AA
		// (set) Token: 0x06000287 RID: 647 RVA: 0x000077B2 File Offset: 0x000067B2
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000288 RID: 648 RVA: 0x000077BB File Offset: 0x000067BB
		// (set) Token: 0x06000289 RID: 649 RVA: 0x000077C3 File Offset: 0x000067C3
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

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000077CC File Offset: 0x000067CC
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000077D4 File Offset: 0x000067D4
		public string PickupDir
		{
			get
			{
				return this.m_pickupDir;
			}
			set
			{
				this.m_pickupDir = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000077DD File Offset: 0x000067DD
		// (set) Token: 0x0600028D RID: 653 RVA: 0x000077E5 File Offset: 0x000067E5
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

		// Token: 0x0600028E RID: 654 RVA: 0x000077F0 File Offset: 0x000067F0
		protected override void SendBuffer(LoggingEvent[] events)
		{
			try
			{
				string text = null;
				StreamWriter streamWriter = null;
				using (this.SecurityContext.Impersonate(this))
				{
					text = Path.Combine(this.m_pickupDir, SystemInfo.NewGuid().ToString("N"));
					streamWriter = File.CreateText(text);
				}
				if (streamWriter == null)
				{
					this.ErrorHandler.Error("Failed to create output file for writing [" + text + "]", null, ErrorCode.FileOpenFailure);
				}
				else
				{
					using (streamWriter)
					{
						streamWriter.WriteLine("To: " + this.m_to);
						streamWriter.WriteLine("From: " + this.m_from);
						streamWriter.WriteLine("Subject: " + this.m_subject);
						streamWriter.WriteLine("");
						string text2 = this.Layout.Header;
						if (text2 != null)
						{
							streamWriter.Write(text2);
						}
						for (int i = 0; i < events.Length; i++)
						{
							base.RenderLoggingEvent(streamWriter, events[i]);
						}
						text2 = this.Layout.Footer;
						if (text2 != null)
						{
							streamWriter.Write(text2);
						}
						streamWriter.WriteLine("");
						streamWriter.WriteLine(".");
					}
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Error occurred while sending e-mail notification.", e);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00007984 File Offset: 0x00006984
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			using (this.SecurityContext.Impersonate(this))
			{
				this.m_pickupDir = SmtpPickupDirAppender.ConvertToFullPath(this.m_pickupDir.Trim());
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000290 RID: 656 RVA: 0x000079F0 File Offset: 0x000069F0
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000079F3 File Offset: 0x000069F3
		protected static string ConvertToFullPath(string path)
		{
			return SystemInfo.ConvertToFullPath(path);
		}

		// Token: 0x040000AB RID: 171
		private string m_to;

		// Token: 0x040000AC RID: 172
		private string m_from;

		// Token: 0x040000AD RID: 173
		private string m_subject;

		// Token: 0x040000AE RID: 174
		private string m_pickupDir;

		// Token: 0x040000AF RID: 175
		private SecurityContext m_securityContext;
	}
}
