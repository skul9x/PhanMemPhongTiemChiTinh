using System;

namespace RestSharp.Authenticators
{
	// Token: 0x02000002 RID: 2
	public interface IAuthenticator
	{
		// Token: 0x06000001 RID: 1
		void Authenticate(IRestClient client, IRestRequest request);
	}
}
