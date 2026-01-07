using System;

namespace RestSharp.Authenticators
{
	// Token: 0x02000008 RID: 8
	public class OAuth2UriQueryParameterAuthenticator : OAuth2Authenticator
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002AEB File Offset: 0x00000CEB
		public OAuth2UriQueryParameterAuthenticator(string accessToken) : base(accessToken)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public override void Authenticate(IRestClient client, IRestRequest request)
		{
			request.AddParameter("oauth_token", base.AccessToken, ParameterType.GetOrPost);
		}
	}
}
