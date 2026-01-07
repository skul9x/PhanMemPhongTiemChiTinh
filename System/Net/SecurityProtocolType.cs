using System;

namespace System.Net
{
	/// <summary>Specifies the security protocols that are supported by the Schannel security package.</summary>
	// Token: 0x0200015D RID: 349
	[Flags]
	public enum SecurityProtocolType
	{
		// Token: 0x0400113A RID: 4410
		SystemDefault = 0,
		/// <summary>Specifies the Secure Socket Layer (SSL) 3.0 security protocol.</summary>
		// Token: 0x0400113B RID: 4411
		Ssl3 = 48,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.0 security protocol.</summary>
		// Token: 0x0400113C RID: 4412
		Tls = 192,
		// Token: 0x0400113D RID: 4413
		Tls11 = 768,
		// Token: 0x0400113E RID: 4414
		Tls12 = 3072,
		// Token: 0x0400113F RID: 4415
		Tls13 = 12288
	}
}
