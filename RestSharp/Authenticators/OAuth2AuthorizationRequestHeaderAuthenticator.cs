using System;
using System.Linq;

namespace RestSharp.Authenticators
{
	// Token: 0x02000009 RID: 9
	public class OAuth2AuthorizationRequestHeaderAuthenticator : OAuth2Authenticator
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002B09 File Offset: 0x00000D09
		public OAuth2AuthorizationRequestHeaderAuthenticator(string accessToken) : this(accessToken, "OAuth")
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002B17 File Offset: 0x00000D17
		public OAuth2AuthorizationRequestHeaderAuthenticator(string accessToken, string tokenType) : base(accessToken)
		{
			this.authorizationValue = tokenType + " " + accessToken;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002B45 File Offset: 0x00000D45
		public override void Authenticate(IRestClient client, IRestRequest request)
		{
			if (!request.Parameters.Any((Parameter p) => p.Name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)))
			{
				request.AddParameter("Authorization", this.authorizationValue, ParameterType.HttpHeader);
			}
		}

		// Token: 0x04000022 RID: 34
		private readonly string authorizationValue;
	}
}
