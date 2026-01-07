using System;
using System.Net;
using System.Net.Mail;

namespace NLog.Internal
{
	/// <summary>
	/// Supports mocking of SMTP Client code.
	/// </summary>
	// Token: 0x0200006E RID: 110
	internal class MySmtpClient : SmtpClient, ISmtpClient, IDisposable
	{
		/// <summary>
		/// Sends a QUIT message to the SMTP server, gracefully ends the TCP connection, and releases all resources used by the current instance of the <see cref="T:System.Net.Mail.SmtpClient" /> class.
		/// </summary>
		// Token: 0x060002A8 RID: 680 RVA: 0x00008C67 File Offset: 0x00006E67
		public new void Dispose()
		{
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002AA RID: 682 RVA: 0x00008C71 File Offset: 0x00006E71
		string ISmtpClient.get_Host()
		{
			return base.Host;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002AB RID: 683 RVA: 0x00008C79 File Offset: 0x00006E79
		void ISmtpClient.set_Host(string A_1)
		{
			base.Host = A_1;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002AC RID: 684 RVA: 0x00008C82 File Offset: 0x00006E82
		int ISmtpClient.get_Port()
		{
			return base.Port;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002AD RID: 685 RVA: 0x00008C8A File Offset: 0x00006E8A
		void ISmtpClient.set_Port(int A_1)
		{
			base.Port = A_1;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002AE RID: 686 RVA: 0x00008C93 File Offset: 0x00006E93
		ICredentialsByHost ISmtpClient.get_Credentials()
		{
			return base.Credentials;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002AF RID: 687 RVA: 0x00008C9B File Offset: 0x00006E9B
		void ISmtpClient.set_Credentials(ICredentialsByHost A_1)
		{
			base.Credentials = A_1;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002B0 RID: 688 RVA: 0x00008CA4 File Offset: 0x00006EA4
		bool ISmtpClient.get_EnableSsl()
		{
			return base.EnableSsl;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002B1 RID: 689 RVA: 0x00008CAC File Offset: 0x00006EAC
		void ISmtpClient.set_EnableSsl(bool A_1)
		{
			base.EnableSsl = A_1;
		}

		/// <summary>
		/// Supports mocking of SMTP Client code.
		/// </summary>
		// Token: 0x060002B2 RID: 690 RVA: 0x00008CB5 File Offset: 0x00006EB5
		void ISmtpClient.Send(MailMessage A_1)
		{
			base.Send(A_1);
		}
	}
}
