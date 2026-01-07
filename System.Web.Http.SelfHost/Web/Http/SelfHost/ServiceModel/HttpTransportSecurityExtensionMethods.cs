using System;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.Properties;

namespace System.Web.Http.SelfHost.ServiceModel
{
	// Token: 0x02000034 RID: 52
	internal static class HttpTransportSecurityExtensionMethods
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00007D86 File Offset: 0x00005F86
		internal static void ConfigureTransportProtectionAndAuthentication(this HttpTransportSecurity httpTransportSecurity, HttpsTransportBindingElement httpsTransportBindingElement)
		{
			httpTransportSecurity.ConfigureAuthentication(httpsTransportBindingElement);
			httpsTransportBindingElement.RequireClientCertificate = (httpTransportSecurity.ClientCredentialType == HttpClientCredentialType.Certificate);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00007D9E File Offset: 0x00005F9E
		internal static void ConfigureTransportAuthentication(this HttpTransportSecurity httpTransportSecurity, HttpTransportBindingElement httpTransportBindingElement)
		{
			if (httpTransportSecurity.ClientCredentialType == HttpClientCredentialType.Certificate)
			{
				throw Error.InvalidOperation(SRResources.CertificateUnsupportedForHttpTransportCredentialOnly, new object[0]);
			}
			httpTransportSecurity.ConfigureAuthentication(httpTransportBindingElement);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00007DC1 File Offset: 0x00005FC1
		internal static void DisableTransportAuthentication(this HttpTransportSecurity httpTransportSecurity, HttpTransportBindingElement httpTransportBindingElement)
		{
			httpTransportBindingElement.AuthenticationScheme = AuthenticationSchemes.Anonymous;
			httpTransportBindingElement.ProxyAuthenticationScheme = AuthenticationSchemes.Anonymous;
			httpTransportBindingElement.Realm = string.Empty;
			httpTransportBindingElement.ExtendedProtectionPolicy = httpTransportSecurity.ExtendedProtectionPolicy;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00007DF0 File Offset: 0x00005FF0
		private static void ConfigureAuthentication(this HttpTransportSecurity httpTransportSecurity, HttpTransportBindingElement httpTransportBindingElement)
		{
			httpTransportBindingElement.AuthenticationScheme = HttpClientCredentialTypeHelper.MapToAuthenticationScheme(httpTransportSecurity.ClientCredentialType);
			httpTransportBindingElement.ProxyAuthenticationScheme = HttpProxyCredentialTypeHelper.MapToAuthenticationScheme(httpTransportSecurity.ProxyCredentialType);
			httpTransportBindingElement.Realm = httpTransportSecurity.Realm;
			httpTransportBindingElement.ExtendedProtectionPolicy = httpTransportSecurity.ExtendedProtectionPolicy;
		}
	}
}
