using System;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Impersonation level.
	/// </summary>
	// Token: 0x02000139 RID: 313
	public enum SecurityImpersonationLevel
	{
		/// <summary>
		/// Anonymous Level.
		/// </summary>
		// Token: 0x04000358 RID: 856
		Anonymous,
		/// <summary>
		/// Identification Level.
		/// </summary>
		// Token: 0x04000359 RID: 857
		Identification,
		/// <summary>
		/// Impersonation Level.
		/// </summary>
		// Token: 0x0400035A RID: 858
		Impersonation,
		/// <summary>
		/// Delegation Level.
		/// </summary>
		// Token: 0x0400035B RID: 859
		Delegation
	}
}
