using System;
using System.Linq;

namespace RestSharp.Authenticators
{
	// Token: 0x02000004 RID: 4
	public class JwtAuthenticator : IAuthenticator
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000020E2 File Offset: 0x000002E2
		public JwtAuthenticator(string accessToken)
		{
			if (accessToken == null)
			{
				throw new ArgumentNullException("accessToken");
			}
			this.authHeader = string.Format("Bearer {0}", accessToken);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002136 File Offset: 0x00000336
		public void Authenticate(IRestClient client, IRestRequest request)
		{
			if (!request.Parameters.Any((Parameter p) => p.Type.Equals(ParameterType.HttpHeader) && p.Name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)))
			{
				request.AddParameter("Authorization", this.authHeader, ParameterType.HttpHeader);
			}
		}

		// Token: 0x04000003 RID: 3
		private readonly string authHeader;
	}
}
