using System;
using System.Net;

namespace RestSharp.Authenticators
{
	// Token: 0x02000005 RID: 5
	public class NtlmAuthenticator : IAuthenticator
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002175 File Offset: 0x00000375
		public NtlmAuthenticator() : this(CredentialCache.DefaultCredentials)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002182 File Offset: 0x00000382
		public NtlmAuthenticator(string username, string password) : this(new NetworkCredential(username, password))
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002191 File Offset: 0x00000391
		public NtlmAuthenticator(ICredentials credentials)
		{
			if (credentials == null)
			{
				throw new ArgumentNullException("credentials");
			}
			this.credentials = credentials;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021AE File Offset: 0x000003AE
		public void Authenticate(IRestClient client, IRestRequest request)
		{
			request.Credentials = this.credentials;
		}

		// Token: 0x04000005 RID: 5
		private readonly ICredentials credentials;
	}
}
