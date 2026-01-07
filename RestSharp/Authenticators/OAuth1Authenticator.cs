using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RestSharp.Authenticators.OAuth;
using RestSharp.Authenticators.OAuth.Extensions;
using RestSharp.Extensions.MonoHttp;

namespace RestSharp.Authenticators
{
	// Token: 0x02000006 RID: 6
	public class OAuth1Authenticator : IAuthenticator
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000021C4 File Offset: 0x000003C4
		public virtual string Realm { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000021CD File Offset: 0x000003CD
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000021D5 File Offset: 0x000003D5
		public virtual OAuthParameterHandling ParameterHandling { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000021DE File Offset: 0x000003DE
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000021E6 File Offset: 0x000003E6
		public virtual OAuthSignatureMethod SignatureMethod { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000021EF File Offset: 0x000003EF
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000021F7 File Offset: 0x000003F7
		public virtual OAuthSignatureTreatment SignatureTreatment { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002208 File Offset: 0x00000408
		internal virtual OAuthType Type { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002211 File Offset: 0x00000411
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002219 File Offset: 0x00000419
		internal virtual string ConsumerKey { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002222 File Offset: 0x00000422
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000222A File Offset: 0x0000042A
		internal virtual string ConsumerSecret { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002233 File Offset: 0x00000433
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000223B File Offset: 0x0000043B
		internal virtual string Token { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002244 File Offset: 0x00000444
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000224C File Offset: 0x0000044C
		internal virtual string TokenSecret { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002255 File Offset: 0x00000455
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000225D File Offset: 0x0000045D
		internal virtual string Verifier { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002266 File Offset: 0x00000466
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000226E File Offset: 0x0000046E
		internal virtual string Version { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002277 File Offset: 0x00000477
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000227F File Offset: 0x0000047F
		internal virtual string CallbackUrl { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002288 File Offset: 0x00000488
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002290 File Offset: 0x00000490
		internal virtual string SessionHandle { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002299 File Offset: 0x00000499
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022A1 File Offset: 0x000004A1
		internal virtual string ClientUsername { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022AA File Offset: 0x000004AA
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000022B2 File Offset: 0x000004B2
		internal virtual string ClientPassword { get; set; }

		// Token: 0x0600002A RID: 42 RVA: 0x000022BC File Offset: 0x000004BC
		public static OAuth1Authenticator ForRequestToken(string consumerKey, string consumerSecret)
		{
			return new OAuth1Authenticator
			{
				ParameterHandling = OAuthParameterHandling.HttpAuthorizationHeader,
				SignatureMethod = OAuthSignatureMethod.HmacSha1,
				SignatureTreatment = OAuthSignatureTreatment.Escaped,
				ConsumerKey = consumerKey,
				ConsumerSecret = consumerSecret,
				Type = OAuthType.RequestToken
			};
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000022FC File Offset: 0x000004FC
		public static OAuth1Authenticator ForRequestToken(string consumerKey, string consumerSecret, string callbackUrl)
		{
			OAuth1Authenticator oauth1Authenticator = OAuth1Authenticator.ForRequestToken(consumerKey, consumerSecret);
			oauth1Authenticator.CallbackUrl = callbackUrl;
			return oauth1Authenticator;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000231C File Offset: 0x0000051C
		public static OAuth1Authenticator ForAccessToken(string consumerKey, string consumerSecret, string token, string tokenSecret)
		{
			return new OAuth1Authenticator
			{
				ParameterHandling = OAuthParameterHandling.HttpAuthorizationHeader,
				SignatureMethod = OAuthSignatureMethod.HmacSha1,
				SignatureTreatment = OAuthSignatureTreatment.Escaped,
				ConsumerKey = consumerKey,
				ConsumerSecret = consumerSecret,
				Token = token,
				TokenSecret = tokenSecret,
				Type = OAuthType.AccessToken
			};
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000236C File Offset: 0x0000056C
		public static OAuth1Authenticator ForAccessToken(string consumerKey, string consumerSecret, string token, string tokenSecret, string verifier)
		{
			OAuth1Authenticator oauth1Authenticator = OAuth1Authenticator.ForAccessToken(consumerKey, consumerSecret, token, tokenSecret);
			oauth1Authenticator.Verifier = verifier;
			return oauth1Authenticator;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000238C File Offset: 0x0000058C
		public static OAuth1Authenticator ForAccessTokenRefresh(string consumerKey, string consumerSecret, string token, string tokenSecret, string sessionHandle)
		{
			OAuth1Authenticator oauth1Authenticator = OAuth1Authenticator.ForAccessToken(consumerKey, consumerSecret, token, tokenSecret);
			oauth1Authenticator.SessionHandle = sessionHandle;
			return oauth1Authenticator;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000023AC File Offset: 0x000005AC
		public static OAuth1Authenticator ForAccessTokenRefresh(string consumerKey, string consumerSecret, string token, string tokenSecret, string verifier, string sessionHandle)
		{
			OAuth1Authenticator oauth1Authenticator = OAuth1Authenticator.ForAccessToken(consumerKey, consumerSecret, token, tokenSecret);
			oauth1Authenticator.SessionHandle = sessionHandle;
			oauth1Authenticator.Verifier = verifier;
			return oauth1Authenticator;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000023D4 File Offset: 0x000005D4
		public static OAuth1Authenticator ForClientAuthentication(string consumerKey, string consumerSecret, string username, string password)
		{
			return new OAuth1Authenticator
			{
				ParameterHandling = OAuthParameterHandling.HttpAuthorizationHeader,
				SignatureMethod = OAuthSignatureMethod.HmacSha1,
				SignatureTreatment = OAuthSignatureTreatment.Escaped,
				ConsumerKey = consumerKey,
				ConsumerSecret = consumerSecret,
				ClientUsername = username,
				ClientPassword = password,
				Type = OAuthType.ClientAuthentication
			};
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002424 File Offset: 0x00000624
		public static OAuth1Authenticator ForProtectedResource(string consumerKey, string consumerSecret, string accessToken, string accessTokenSecret)
		{
			return new OAuth1Authenticator
			{
				Type = OAuthType.ProtectedResource,
				ParameterHandling = OAuthParameterHandling.HttpAuthorizationHeader,
				SignatureMethod = OAuthSignatureMethod.HmacSha1,
				SignatureTreatment = OAuthSignatureTreatment.Escaped,
				ConsumerKey = consumerKey,
				ConsumerSecret = consumerSecret,
				Token = accessToken,
				TokenSecret = accessTokenSecret
			};
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002474 File Offset: 0x00000674
		public void Authenticate(IRestClient client, IRestRequest request)
		{
			OAuthWorkflow workflow = new OAuthWorkflow
			{
				ConsumerKey = this.ConsumerKey,
				ConsumerSecret = this.ConsumerSecret,
				ParameterHandling = this.ParameterHandling,
				SignatureMethod = this.SignatureMethod,
				SignatureTreatment = this.SignatureTreatment,
				Verifier = this.Verifier,
				Version = this.Version,
				CallbackUrl = this.CallbackUrl,
				SessionHandle = this.SessionHandle,
				Token = this.Token,
				TokenSecret = this.TokenSecret,
				ClientUsername = this.ClientUsername,
				ClientPassword = this.ClientPassword
			};
			this.AddOAuthData(client, request, workflow);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002670 File Offset: 0x00000870
		private void AddOAuthData(IRestClient client, IRestRequest request, OAuthWorkflow workflow)
		{
			string text = client.BuildUri(request).ToString();
			int num = text.IndexOf('?');
			if (num != -1)
			{
				text = text.Substring(0, num);
			}
			string method = request.Method.ToString().ToUpperInvariant();
			WebParameterCollection webParameterCollection = new WebParameterCollection();
			if (!request.AlwaysMultipartFormData && !request.Files.Any<FileParameter>())
			{
				webParameterCollection.AddRange(from p in client.DefaultParameters
				where p.Type == ParameterType.GetOrPost || p.Type == ParameterType.QueryString
				select new WebPair(p.Name, p.Value.ToString()));
				webParameterCollection.AddRange(from p in request.Parameters
				where p.Type == ParameterType.GetOrPost || p.Type == ParameterType.QueryString
				select new WebPair(p.Name, p.Value.ToString()));
			}
			else
			{
				webParameterCollection.AddRange(from p in client.DefaultParameters
				where (p.Type == ParameterType.GetOrPost || p.Type == ParameterType.QueryString) && p.Name.StartsWith("oauth_")
				select new WebPair(p.Name, p.Value.ToString()));
				webParameterCollection.AddRange(from p in request.Parameters
				where (p.Type == ParameterType.GetOrPost || p.Type == ParameterType.QueryString) && p.Name.StartsWith("oauth_")
				select new WebPair(p.Name, p.Value.ToString()));
			}
			OAuthWebQueryInfo oauthWebQueryInfo;
			switch (this.Type)
			{
			case OAuthType.RequestToken:
				workflow.RequestTokenUrl = text;
				oauthWebQueryInfo = workflow.BuildRequestTokenInfo(method, webParameterCollection);
				break;
			case OAuthType.AccessToken:
				workflow.AccessTokenUrl = text;
				oauthWebQueryInfo = workflow.BuildAccessTokenInfo(method, webParameterCollection);
				break;
			case OAuthType.ProtectedResource:
				oauthWebQueryInfo = workflow.BuildProtectedResourceInfo(method, webParameterCollection, text);
				break;
			case OAuthType.ClientAuthentication:
				workflow.AccessTokenUrl = text;
				oauthWebQueryInfo = workflow.BuildClientAuthAccessTokenInfo(method, webParameterCollection);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			switch (this.ParameterHandling)
			{
			case OAuthParameterHandling.HttpAuthorizationHeader:
				webParameterCollection.Add("oauth_signature", oauthWebQueryInfo.Signature);
				request.AddHeader("Authorization", this.GetAuthorizationHeader(webParameterCollection));
				return;
			case OAuthParameterHandling.UrlOrPostParameters:
				webParameterCollection.Add("oauth_signature", oauthWebQueryInfo.Signature);
				request.Parameters.AddRange(from p in webParameterCollection
				where !p.Name.IsNullOrBlank() && (p.Name.StartsWith("oauth_") || p.Name.StartsWith("x_auth_"))
				select new Parameter
				{
					Name = p.Name,
					Value = HttpUtility.UrlDecode(p.Value)
				});
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000029A0 File Offset: 0x00000BA0
		private string GetAuthorizationHeader(WebPairCollection parameters)
		{
			StringBuilder stringBuilder = new StringBuilder("OAuth ");
			if (!this.Realm.IsNullOrBlank())
			{
				stringBuilder.Append("realm=\"{0}\",".FormatWith(new object[]
				{
					OAuthTools.UrlEncodeRelaxed(this.Realm)
				}));
			}
			parameters.Sort((WebPair l, WebPair r) => l.Name.CompareTo(r.Name));
			int num = 0;
			List<WebPair> list = (from p in parameters
			where !p.Name.IsNullOrBlank() && !p.Value.IsNullOrBlank() && (p.Name.StartsWith("oauth_") || p.Name.StartsWith("x_auth_"))
			select p).ToList<WebPair>();
			foreach (WebPair webPair in list)
			{
				num++;
				string format = (num < list.Count) ? "{0}=\"{1}\"," : "{0}=\"{1}\"";
				stringBuilder.Append(format.FormatWith(new object[]
				{
					webPair.Name,
					webPair.Value
				}));
			}
			return stringBuilder.ToString();
		}
	}
}
