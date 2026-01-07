using System;
using System.Linq;
using System.Text;

namespace RestSharp.Authenticators
{
	// Token: 0x02000003 RID: 3
	public class HttpBasicAuthenticator : IAuthenticator
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		public HttpBasicAuthenticator(string username, string password)
		{
			string arg = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}:{1}", username, password)));
			this.authHeader = string.Format("Basic {0}", arg);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020A3 File Offset: 0x000002A3
		public void Authenticate(IRestClient client, IRestRequest request)
		{
			if (!request.Parameters.Any((Parameter p) => p.Name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)))
			{
				request.AddParameter("Authorization", this.authHeader, ParameterType.HttpHeader);
			}
		}

		// Token: 0x04000001 RID: 1
		private readonly string authHeader;
	}
}
