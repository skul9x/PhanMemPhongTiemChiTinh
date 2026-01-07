using System;

namespace System.Web.Http.SelfHost.Channels
{
	/// <summary> Defines the modes of security that can be used to configure a service endpoint that uses the <see cref="T:System.Web.Http.SelfHost.Channels.HttpBinding" />. </summary>
	// Token: 0x02000021 RID: 33
	public enum HttpBindingSecurityMode
	{
		/// <summary> Indicates no security is used with HTTP requests. </summary>
		// Token: 0x04000048 RID: 72
		None,
		/// <summary> Indicates that transport-level security is used with HTTP requests. </summary>
		// Token: 0x04000049 RID: 73
		Transport,
		/// <summary> Indicates that only HTTP-based client authentication is provided. </summary>
		// Token: 0x0400004A RID: 74
		TransportCredentialOnly
	}
}
