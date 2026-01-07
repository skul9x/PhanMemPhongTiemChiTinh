using System;
using System.Net;
using System.ServiceModel;

namespace System.Web.Http.SelfHost.ServiceModel
{
	// Token: 0x02000033 RID: 51
	internal class HttpProxyCredentialTypeHelper
	{
		// Token: 0x060001FC RID: 508 RVA: 0x00007D40 File Offset: 0x00005F40
		internal static AuthenticationSchemes MapToAuthenticationScheme(HttpProxyCredentialType proxyCredentialType)
		{
			switch (proxyCredentialType)
			{
			case HttpProxyCredentialType.None:
				return AuthenticationSchemes.Anonymous;
			case HttpProxyCredentialType.Basic:
				return AuthenticationSchemes.Basic;
			case HttpProxyCredentialType.Digest:
				return AuthenticationSchemes.Digest;
			case HttpProxyCredentialType.Ntlm:
				return AuthenticationSchemes.Ntlm;
			case HttpProxyCredentialType.Windows:
				return AuthenticationSchemes.Negotiate;
			default:
				return AuthenticationSchemes.Anonymous;
			}
		}
	}
}
