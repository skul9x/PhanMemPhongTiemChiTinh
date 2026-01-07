using System;

namespace System.Security.Authentication
{
	/// <summary>Defines the possible versions of <see cref="T:System.Security.Authentication.SslProtocols" />.</summary>
	// Token: 0x0200043B RID: 1083
	[Flags]
	[__DynamicallyInvokable]
	public enum SslProtocols
	{
		/// <summary>No SSL protocol is specified.</summary>
		// Token: 0x04002222 RID: 8738
		[__DynamicallyInvokable]
		None = 0,
		/// <summary>Specifies the SSL 2.0 protocol. SSL 2.0 has been superseded by the TLS protocol and is provided for backward compatibility only.</summary>
		// Token: 0x04002223 RID: 8739
		[__DynamicallyInvokable]
		Ssl2 = 12,
		/// <summary>Specifies the SSL 3.0 protocol. SSL 3.0 has been superseded by the TLS protocol and is provided for backward compatibility only.</summary>
		// Token: 0x04002224 RID: 8740
		[__DynamicallyInvokable]
		Ssl3 = 48,
		/// <summary>Specifies the TLS 1.0 security protocol. The TLS protocol is defined in IETF RFC 2246.</summary>
		// Token: 0x04002225 RID: 8741
		[__DynamicallyInvokable]
		Tls = 192,
		// Token: 0x04002226 RID: 8742
		[__DynamicallyInvokable]
		Tls11 = 768,
		// Token: 0x04002227 RID: 8743
		[__DynamicallyInvokable]
		Tls12 = 3072,
		// Token: 0x04002228 RID: 8744
		Tls13 = 12288,
		/// <summary>Specifies that either Secure Sockets Layer (SSL) 3.0 or Transport Layer Security (TLS) 1.0 are acceptable for secure communications</summary>
		// Token: 0x04002229 RID: 8745
		Default = 240
	}
}
