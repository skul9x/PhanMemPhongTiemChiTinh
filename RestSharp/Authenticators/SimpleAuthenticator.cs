using System;

namespace RestSharp.Authenticators
{
	// Token: 0x0200001B RID: 27
	public class SimpleAuthenticator : IAuthenticator
	{
		// Token: 0x0600010A RID: 266 RVA: 0x000047BC File Offset: 0x000029BC
		public SimpleAuthenticator(string usernameKey, string username, string passwordKey, string password)
		{
			this.usernameKey = usernameKey;
			this.username = username;
			this.passwordKey = passwordKey;
			this.password = password;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000047E1 File Offset: 0x000029E1
		public void Authenticate(IRestClient client, IRestRequest request)
		{
			request.AddParameter(this.usernameKey, this.username);
			request.AddParameter(this.passwordKey, this.password);
		}

		// Token: 0x04000074 RID: 116
		private readonly string usernameKey;

		// Token: 0x04000075 RID: 117
		private readonly string username;

		// Token: 0x04000076 RID: 118
		private readonly string passwordKey;

		// Token: 0x04000077 RID: 119
		private readonly string password;
	}
}
