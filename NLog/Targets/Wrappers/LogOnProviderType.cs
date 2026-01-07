using System;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Logon provider.
	/// </summary>
	// Token: 0x02000133 RID: 307
	public enum LogOnProviderType
	{
		/// <summary>
		/// Use the standard logon provider for the system.
		/// </summary>
		/// <remarks>
		/// The default security provider is negotiate, unless you pass NULL for the domain name and the user name
		/// is not in UPN format. In this case, the default provider is NTLM.
		/// NOTE: Windows 2000/NT:   The default security provider is NTLM.
		/// </remarks>
		// Token: 0x0400034D RID: 845
		Default
	}
}
