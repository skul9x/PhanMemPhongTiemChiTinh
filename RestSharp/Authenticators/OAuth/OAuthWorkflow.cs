using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using RestSharp.Authenticators.OAuth.Extensions;
using RestSharp.Extensions.MonoHttp;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x02000018 RID: 24
	internal class OAuthWorkflow
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00003A38 File Offset: 0x00001C38
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00003A40 File Offset: 0x00001C40
		public virtual string Version { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003A49 File Offset: 0x00001C49
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00003A51 File Offset: 0x00001C51
		public virtual string ConsumerKey { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003A5A File Offset: 0x00001C5A
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00003A62 File Offset: 0x00001C62
		public virtual string ConsumerSecret { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00003A6B File Offset: 0x00001C6B
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00003A73 File Offset: 0x00001C73
		public virtual string Token { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00003A7C File Offset: 0x00001C7C
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00003A84 File Offset: 0x00001C84
		public virtual string TokenSecret { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00003A8D File Offset: 0x00001C8D
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00003A95 File Offset: 0x00001C95
		public virtual string CallbackUrl { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003A9E File Offset: 0x00001C9E
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00003AA6 File Offset: 0x00001CA6
		public virtual string Verifier { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00003AAF File Offset: 0x00001CAF
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00003AB7 File Offset: 0x00001CB7
		public virtual string SessionHandle { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003AC0 File Offset: 0x00001CC0
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00003AC8 File Offset: 0x00001CC8
		public virtual OAuthSignatureMethod SignatureMethod { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00003AD1 File Offset: 0x00001CD1
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00003AD9 File Offset: 0x00001CD9
		public virtual OAuthSignatureTreatment SignatureTreatment { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00003AE2 File Offset: 0x00001CE2
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00003AEA File Offset: 0x00001CEA
		public virtual OAuthParameterHandling ParameterHandling { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00003AF3 File Offset: 0x00001CF3
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00003AFB File Offset: 0x00001CFB
		public virtual string ClientUsername { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003B04 File Offset: 0x00001D04
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00003B0C File Offset: 0x00001D0C
		public virtual string ClientPassword { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00003B15 File Offset: 0x00001D15
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00003B1D File Offset: 0x00001D1D
		public virtual string RequestTokenUrl { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003B26 File Offset: 0x00001D26
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00003B2E File Offset: 0x00001D2E
		public virtual string AccessTokenUrl { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003B37 File Offset: 0x00001D37
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00003B3F File Offset: 0x00001D3F
		public virtual string AuthorizationUrl { get; set; }

		// Token: 0x060000D4 RID: 212 RVA: 0x00003B48 File Offset: 0x00001D48
		public OAuthWebQueryInfo BuildRequestTokenInfo(string method)
		{
			return this.BuildRequestTokenInfo(method, null);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003B54 File Offset: 0x00001D54
		public virtual OAuthWebQueryInfo BuildRequestTokenInfo(string method, WebParameterCollection parameters)
		{
			this.ValidateTokenRequestState();
			if (parameters == null)
			{
				parameters = new WebParameterCollection();
			}
			string timestamp = OAuthTools.GetTimestamp();
			string nonce = OAuthTools.GetNonce();
			this.AddAuthParameters(parameters, timestamp, nonce);
			string signatureBase = OAuthTools.ConcatenateRequestElements(method, this.RequestTokenUrl, parameters);
			string signature = OAuthTools.GetSignature(this.SignatureMethod, this.SignatureTreatment, signatureBase, this.ConsumerSecret);
			return new OAuthWebQueryInfo
			{
				WebMethod = method,
				ParameterHandling = this.ParameterHandling,
				ConsumerKey = this.ConsumerKey,
				SignatureMethod = this.SignatureMethod.ToRequestValue(),
				SignatureTreatment = this.SignatureTreatment,
				Signature = signature,
				Timestamp = timestamp,
				Nonce = nonce,
				Version = (this.Version ?? "1.0"),
				Callback = OAuthTools.UrlEncodeRelaxed(this.CallbackUrl ?? ""),
				TokenSecret = this.TokenSecret,
				ConsumerSecret = this.ConsumerSecret
			};
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003C5E File Offset: 0x00001E5E
		public virtual OAuthWebQueryInfo BuildAccessTokenInfo(string method)
		{
			return this.BuildAccessTokenInfo(method, null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003C68 File Offset: 0x00001E68
		public virtual OAuthWebQueryInfo BuildAccessTokenInfo(string method, WebParameterCollection parameters)
		{
			this.ValidateAccessRequestState();
			if (parameters == null)
			{
				parameters = new WebParameterCollection();
			}
			Uri uri = new Uri(this.AccessTokenUrl);
			string timestamp = OAuthTools.GetTimestamp();
			string nonce = OAuthTools.GetNonce();
			this.AddAuthParameters(parameters, timestamp, nonce);
			string signatureBase = OAuthTools.ConcatenateRequestElements(method, uri.ToString(), parameters);
			string signature = OAuthTools.GetSignature(this.SignatureMethod, this.SignatureTreatment, signatureBase, this.ConsumerSecret, this.TokenSecret);
			return new OAuthWebQueryInfo
			{
				WebMethod = method,
				ParameterHandling = this.ParameterHandling,
				ConsumerKey = this.ConsumerKey,
				Token = this.Token,
				SignatureMethod = this.SignatureMethod.ToRequestValue(),
				SignatureTreatment = this.SignatureTreatment,
				Signature = signature,
				Timestamp = timestamp,
				Nonce = nonce,
				Version = (this.Version ?? "1.0"),
				Verifier = this.Verifier,
				Callback = this.CallbackUrl,
				TokenSecret = this.TokenSecret,
				ConsumerSecret = this.ConsumerSecret
			};
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003D94 File Offset: 0x00001F94
		public virtual OAuthWebQueryInfo BuildClientAuthAccessTokenInfo(string method, WebParameterCollection parameters)
		{
			this.ValidateClientAuthAccessRequestState();
			if (parameters == null)
			{
				parameters = new WebParameterCollection();
			}
			Uri uri = new Uri(this.AccessTokenUrl);
			string timestamp = OAuthTools.GetTimestamp();
			string nonce = OAuthTools.GetNonce();
			this.AddXAuthParameters(parameters, timestamp, nonce);
			string signatureBase = OAuthTools.ConcatenateRequestElements(method, uri.ToString(), parameters);
			string signature = OAuthTools.GetSignature(this.SignatureMethod, this.SignatureTreatment, signatureBase, this.ConsumerSecret);
			return new OAuthWebQueryInfo
			{
				WebMethod = method,
				ParameterHandling = this.ParameterHandling,
				ClientMode = "client_auth",
				ClientUsername = this.ClientUsername,
				ClientPassword = this.ClientPassword,
				ConsumerKey = this.ConsumerKey,
				SignatureMethod = this.SignatureMethod.ToRequestValue(),
				SignatureTreatment = this.SignatureTreatment,
				Signature = signature,
				Timestamp = timestamp,
				Nonce = nonce,
				Version = (this.Version ?? "1.0"),
				TokenSecret = this.TokenSecret,
				ConsumerSecret = this.ConsumerSecret
			};
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003EB8 File Offset: 0x000020B8
		public virtual OAuthWebQueryInfo BuildProtectedResourceInfo(string method, WebParameterCollection parameters, string url)
		{
			this.ValidateProtectedResourceState();
			if (parameters == null)
			{
				parameters = new WebParameterCollection();
			}
			Uri uri = new Uri(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			foreach (string name in nameValueCollection.AllKeys)
			{
				string a;
				if ((a = method.ToUpperInvariant()) != null && a == "POST")
				{
					parameters.Add(new HttpPostParameter(name, nameValueCollection[name]));
				}
				else
				{
					parameters.Add(name, nameValueCollection[name]);
				}
			}
			string timestamp = OAuthTools.GetTimestamp();
			string nonce = OAuthTools.GetNonce();
			this.AddAuthParameters(parameters, timestamp, nonce);
			string signatureBase = OAuthTools.ConcatenateRequestElements(method, url, parameters);
			string signature = OAuthTools.GetSignature(this.SignatureMethod, this.SignatureTreatment, signatureBase, this.ConsumerSecret, this.TokenSecret);
			return new OAuthWebQueryInfo
			{
				WebMethod = method,
				ParameterHandling = this.ParameterHandling,
				ConsumerKey = this.ConsumerKey,
				Token = this.Token,
				SignatureMethod = this.SignatureMethod.ToRequestValue(),
				SignatureTreatment = this.SignatureTreatment,
				Signature = signature,
				Timestamp = timestamp,
				Nonce = nonce,
				Version = (this.Version ?? "1.0"),
				Callback = this.CallbackUrl,
				ConsumerSecret = this.ConsumerSecret,
				TokenSecret = this.TokenSecret
			};
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000403C File Offset: 0x0000223C
		private void ValidateTokenRequestState()
		{
			if (this.RequestTokenUrl.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a request token URL");
			}
			if (this.ConsumerKey.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer key");
			}
			if (this.ConsumerSecret.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer secret");
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004094 File Offset: 0x00002294
		private void ValidateAccessRequestState()
		{
			if (this.AccessTokenUrl.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify an access token URL");
			}
			if (this.ConsumerKey.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer key");
			}
			if (this.ConsumerSecret.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer secret");
			}
			if (this.Token.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a token");
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004104 File Offset: 0x00002304
		private void ValidateClientAuthAccessRequestState()
		{
			if (this.AccessTokenUrl.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify an access token URL");
			}
			if (this.ConsumerKey.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer key");
			}
			if (this.ConsumerSecret.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer secret");
			}
			if (this.ClientUsername.IsNullOrBlank() || this.ClientPassword.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify user credentials");
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000417E File Offset: 0x0000237E
		private void ValidateProtectedResourceState()
		{
			if (this.ConsumerKey.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer key");
			}
			if (this.ConsumerSecret.IsNullOrBlank())
			{
				throw new ArgumentException("You must specify a consumer secret");
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000041B0 File Offset: 0x000023B0
		private void AddAuthParameters(ICollection<WebPair> parameters, string timestamp, string nonce)
		{
			WebParameterCollection webParameterCollection = new WebParameterCollection
			{
				new WebPair("oauth_consumer_key", this.ConsumerKey),
				new WebPair("oauth_nonce", nonce),
				new WebPair("oauth_signature_method", this.SignatureMethod.ToRequestValue()),
				new WebPair("oauth_timestamp", timestamp),
				new WebPair("oauth_version", this.Version ?? "1.0")
			};
			if (!this.Token.IsNullOrBlank())
			{
				webParameterCollection.Add(new WebPair("oauth_token", this.Token));
			}
			if (!this.CallbackUrl.IsNullOrBlank())
			{
				webParameterCollection.Add(new WebPair("oauth_callback", this.CallbackUrl));
			}
			if (!this.Verifier.IsNullOrBlank())
			{
				webParameterCollection.Add(new WebPair("oauth_verifier", this.Verifier));
			}
			if (!this.SessionHandle.IsNullOrBlank())
			{
				webParameterCollection.Add(new WebPair("oauth_session_handle", this.SessionHandle));
			}
			foreach (WebPair item in webParameterCollection)
			{
				parameters.Add(item);
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004300 File Offset: 0x00002500
		private void AddXAuthParameters(ICollection<WebPair> parameters, string timestamp, string nonce)
		{
			WebParameterCollection webParameterCollection = new WebParameterCollection
			{
				new WebPair("x_auth_username", this.ClientUsername),
				new WebPair("x_auth_password", this.ClientPassword),
				new WebPair("x_auth_mode", "client_auth"),
				new WebPair("oauth_consumer_key", this.ConsumerKey),
				new WebPair("oauth_signature_method", this.SignatureMethod.ToRequestValue()),
				new WebPair("oauth_timestamp", timestamp),
				new WebPair("oauth_nonce", nonce),
				new WebPair("oauth_version", this.Version ?? "1.0")
			};
			foreach (WebPair item in webParameterCollection)
			{
				parameters.Add(item);
			}
		}
	}
}
