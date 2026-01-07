using System;

namespace NLog.Targets
{
	/// <summary>
	/// SMTP authentication modes.
	/// </summary>
	// Token: 0x02000121 RID: 289
	public enum SmtpAuthenticationMode
	{
		/// <summary>
		/// No authentication.
		/// </summary>
		// Token: 0x04000304 RID: 772
		None,
		/// <summary>
		/// Basic - username and password.
		/// </summary>
		// Token: 0x04000305 RID: 773
		Basic,
		/// <summary>
		/// NTLM Authentication.
		/// </summary>
		// Token: 0x04000306 RID: 774
		Ntlm
	}
}
