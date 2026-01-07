using System;
using System.Runtime.InteropServices;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000068 RID: 104
	public class NetSendAppender : AppenderSkeleton
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000805D File Offset: 0x0000705D
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x00008065 File Offset: 0x00007065
		public string Sender
		{
			get
			{
				return this.m_sender;
			}
			set
			{
				this.m_sender = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000806E File Offset: 0x0000706E
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00008076 File Offset: 0x00007076
		public string Recipient
		{
			get
			{
				return this.m_recipient;
			}
			set
			{
				this.m_recipient = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000807F File Offset: 0x0000707F
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x00008087 File Offset: 0x00007087
		public string Server
		{
			get
			{
				return this.m_server;
			}
			set
			{
				this.m_server = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00008090 File Offset: 0x00007090
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x00008098 File Offset: 0x00007098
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

		// Token: 0x060002BA RID: 698 RVA: 0x000080A1 File Offset: 0x000070A1
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.Recipient == null)
			{
				throw new ArgumentNullException("Recipient", "The required property 'Recipient' was not specified.");
			}
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000080DC File Offset: 0x000070DC
		protected override void Append(LoggingEvent loggingEvent)
		{
			NativeError nativeError = null;
			string text = base.RenderLoggingEvent(loggingEvent);
			using (this.m_securityContext.Impersonate(this))
			{
				int num = NetSendAppender.NetMessageBufferSend(this.Server, this.Recipient, this.Sender, text, text.Length * Marshal.SystemDefaultCharSize);
				if (num != 0)
				{
					nativeError = NativeError.GetError(num);
				}
			}
			if (nativeError != null)
			{
				this.ErrorHandler.Error(string.Concat(new string[]
				{
					nativeError.ToString(),
					" (Params: Server=",
					this.Server,
					", Recipient=",
					this.Recipient,
					", Sender=",
					this.Sender,
					")"
				}));
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002BC RID: 700 RVA: 0x000081B4 File Offset: 0x000071B4
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002BD RID: 701
		[DllImport("netapi32.dll", SetLastError = true)]
		protected static extern int NetMessageBufferSend([MarshalAs(UnmanagedType.LPWStr)] string serverName, [MarshalAs(UnmanagedType.LPWStr)] string msgName, [MarshalAs(UnmanagedType.LPWStr)] string fromName, [MarshalAs(UnmanagedType.LPWStr)] string buffer, int bufferSize);

		// Token: 0x040000DD RID: 221
		private string m_server;

		// Token: 0x040000DE RID: 222
		private string m_sender;

		// Token: 0x040000DF RID: 223
		private string m_recipient;

		// Token: 0x040000E0 RID: 224
		private SecurityContext m_securityContext;
	}
}
