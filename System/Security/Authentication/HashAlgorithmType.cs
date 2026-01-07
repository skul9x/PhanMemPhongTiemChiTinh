using System;

namespace System.Security.Authentication
{
	/// <summary>Specifies the algorithm used for generating message authentication codes (MACs).</summary>
	// Token: 0x0200043E RID: 1086
	[__DynamicallyInvokable]
	public enum HashAlgorithmType
	{
		/// <summary>No hashing algorithm is used.</summary>
		// Token: 0x0400223B RID: 8763
		[__DynamicallyInvokable]
		None,
		/// <summary>The Message Digest 5 (MD5) hashing algorithm.</summary>
		// Token: 0x0400223C RID: 8764
		[__DynamicallyInvokable]
		Md5 = 32771,
		/// <summary>The Secure Hashing Algorithm (SHA1).</summary>
		// Token: 0x0400223D RID: 8765
		[__DynamicallyInvokable]
		Sha1,
		// Token: 0x0400223E RID: 8766
		Sha256 = 32780,
		// Token: 0x0400223F RID: 8767
		Sha384,
		// Token: 0x04002240 RID: 8768
		Sha512
	}
}
