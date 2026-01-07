using System;
using System.Net;
using System.Net.Mail;

namespace NLog.Internal
{
	/// <summary>
	/// Supports mocking of SMTP Client code.
	/// </summary>
	// Token: 0x02000068 RID: 104
	internal interface ISmtpClient : IDisposable
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600028F RID: 655
		// (set) Token: 0x06000290 RID: 656
		string Host { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000291 RID: 657
		// (set) Token: 0x06000292 RID: 658
		int Port { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000293 RID: 659
		// (set) Token: 0x06000294 RID: 660
		ICredentialsByHost Credentials { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000295 RID: 661
		// (set) Token: 0x06000296 RID: 662
		bool EnableSsl { get; set; }

		// Token: 0x06000297 RID: 663
		void Send(MailMessage msg);
	}
}
