using System;
using System.Net;
using System.ServiceModel;

namespace System.Web.Http.SelfHost.ServiceModel
{
	// Token: 0x02000032 RID: 50
	internal static class HttpClientCredentialTypeHelper
	{
		// Token: 0x060001FB RID: 507 RVA: 0x00007CFC File Offset: 0x00005EFC
		internal static AuthenticationSchemes MapToAuthenticationScheme(HttpClientCredentialType clientCredentialType)
		{
			switch (clientCredentialType)
			{
			case HttpClientCredentialType.None:
			case HttpClientCredentialType.Certificate:
				return AuthenticationSchemes.Anonymous;
			case HttpClientCredentialType.Basic:
				return AuthenticationSchemes.Basic;
			case HttpClientCredentialType.Digest:
				return AuthenticationSchemes.Digest;
			case HttpClientCredentialType.Ntlm:
				return AuthenticationSchemes.Ntlm;
			case HttpClientCredentialType.Windows:
				return AuthenticationSchemes.Negotiate;
			default:
				return AuthenticationSchemes.Anonymous;
			}
		}
	}
}
