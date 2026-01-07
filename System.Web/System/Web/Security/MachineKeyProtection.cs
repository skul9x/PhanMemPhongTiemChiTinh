using System;

namespace System.Web.Security
{
	/// <summary>Specifies values that indicates whether data should be encrypted, hashed, or encrypted and hashed.</summary>
	// Token: 0x020005E5 RID: 1509
	public enum MachineKeyProtection
	{
		/// <summary>Specifies that data should be encrypted and hashed.</summary>
		// Token: 0x040028F4 RID: 10484
		All,
		/// <summary>Specifies that data should be encrypted.</summary>
		// Token: 0x040028F5 RID: 10485
		Encryption,
		/// <summary>Specifies that data should be hashed by using a keyed hash algorithm.</summary>
		// Token: 0x040028F6 RID: 10486
		Validation
	}
}
