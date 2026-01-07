using System;

namespace RestSharp.Authenticators
{
	// Token: 0x02000007 RID: 7
	public abstract class OAuth2Authenticator : IAuthenticator
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00002AD4 File Offset: 0x00000CD4
		protected OAuth2Authenticator(string accessToken)
		{
			this.accessToken = accessToken;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002AE3 File Offset: 0x00000CE3
		public string AccessToken
		{
			get
			{
				return this.accessToken;
			}
		}

		// Token: 0x06000044 RID: 68
		public abstract void Authenticate(IRestClient client, IRestRequest request);

		// Token: 0x04000021 RID: 33
		private readonly string accessToken;
	}
}
