using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using RestSharp.Extensions;

namespace RestSharp
{
	// Token: 0x02000034 RID: 52
	public class Http : IHttp, IHttpFactory
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00008B57 File Offset: 0x00006D57
		public HttpWebRequest DeleteAsync(Action<HttpResponse> action)
		{
			return this.GetStyleMethodInternalAsync("DELETE", action);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00008B65 File Offset: 0x00006D65
		public HttpWebRequest GetAsync(Action<HttpResponse> action)
		{
			return this.GetStyleMethodInternalAsync("GET", action);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00008B73 File Offset: 0x00006D73
		public HttpWebRequest HeadAsync(Action<HttpResponse> action)
		{
			return this.GetStyleMethodInternalAsync("HEAD", action);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00008B81 File Offset: 0x00006D81
		public HttpWebRequest OptionsAsync(Action<HttpResponse> action)
		{
			return this.GetStyleMethodInternalAsync("OPTIONS", action);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00008B8F File Offset: 0x00006D8F
		public HttpWebRequest PostAsync(Action<HttpResponse> action)
		{
			return this.PutPostInternalAsync("POST", action);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00008B9D File Offset: 0x00006D9D
		public HttpWebRequest PutAsync(Action<HttpResponse> action)
		{
			return this.PutPostInternalAsync("PUT", action);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00008BAB File Offset: 0x00006DAB
		public HttpWebRequest PatchAsync(Action<HttpResponse> action)
		{
			return this.PutPostInternalAsync("PATCH", action);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00008BB9 File Offset: 0x00006DB9
		public HttpWebRequest MergeAsync(Action<HttpResponse> action)
		{
			return this.PutPostInternalAsync("MERGE", action);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00008BC7 File Offset: 0x00006DC7
		public HttpWebRequest AsPostAsync(Action<HttpResponse> action, string httpMethod)
		{
			return this.PutPostInternalAsync(httpMethod.ToUpperInvariant(), action);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00008BD6 File Offset: 0x00006DD6
		public HttpWebRequest AsGetAsync(Action<HttpResponse> action, string httpMethod)
		{
			return this.GetStyleMethodInternalAsync(httpMethod.ToUpperInvariant(), action);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00008C04 File Offset: 0x00006E04
		private HttpWebRequest GetStyleMethodInternalAsync(string method, Action<HttpResponse> callback)
		{
			HttpWebRequest httpWebRequest = null;
			try
			{
				Uri url = this.Url;
				httpWebRequest = this.ConfigureAsyncWebRequest(method, url);
				if (this.HasBody && (method == "DELETE" || method == "OPTIONS"))
				{
					httpWebRequest.ContentType = this.RequestContentType;
					this.WriteRequestBodyAsync(httpWebRequest, callback);
				}
				else
				{
					this.timeoutState = new Http.TimeOutState
					{
						Request = httpWebRequest
					};
					IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(delegate(IAsyncResult result)
					{
						this.ResponseCallback(result, callback);
					}, httpWebRequest);
					this.SetTimeout(asyncResult, this.timeoutState);
				}
			}
			catch (Exception ex)
			{
				Http.ExecuteCallback(this.CreateErrorResponse(ex), callback);
			}
			return httpWebRequest;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00008CE4 File Offset: 0x00006EE4
		private HttpResponse CreateErrorResponse(Exception ex)
		{
			HttpResponse httpResponse = new HttpResponse();
			WebException ex2 = ex as WebException;
			if (ex2 != null && ex2.Status == WebExceptionStatus.RequestCanceled)
			{
				httpResponse.ResponseStatus = (this.timeoutState.TimedOut ? ResponseStatus.TimedOut : ResponseStatus.Aborted);
				return httpResponse;
			}
			httpResponse.ErrorMessage = ex.Message;
			httpResponse.ErrorException = ex;
			httpResponse.ResponseStatus = ResponseStatus.Error;
			return httpResponse;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00008D40 File Offset: 0x00006F40
		private HttpWebRequest PutPostInternalAsync(string method, Action<HttpResponse> callback)
		{
			HttpWebRequest httpWebRequest = null;
			try
			{
				httpWebRequest = this.ConfigureAsyncWebRequest(method, this.Url);
				this.PreparePostBody(httpWebRequest);
				this.WriteRequestBodyAsync(httpWebRequest, callback);
			}
			catch (Exception ex)
			{
				Http.ExecuteCallback(this.CreateErrorResponse(ex), callback);
			}
			return httpWebRequest;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00008DC0 File Offset: 0x00006FC0
		private void WriteRequestBodyAsync(HttpWebRequest webRequest, Action<HttpResponse> callback)
		{
			this.timeoutState = new Http.TimeOutState
			{
				Request = webRequest
			};
			IAsyncResult asyncResult;
			if (this.HasBody || this.HasFiles || this.AlwaysMultipartFormData)
			{
				webRequest.ContentLength = this.CalculateContentLength();
				asyncResult = webRequest.BeginGetRequestStream(delegate(IAsyncResult result)
				{
					this.RequestStreamCallback(result, callback);
				}, webRequest);
			}
			else
			{
				asyncResult = webRequest.BeginGetResponse(delegate(IAsyncResult r)
				{
					this.ResponseCallback(r, callback);
				}, webRequest);
			}
			this.SetTimeout(asyncResult, this.timeoutState);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00008E7C File Offset: 0x0000707C
		private long CalculateContentLength()
		{
			if (this.RequestBodyBytes != null)
			{
				return (long)this.RequestBodyBytes.Length;
			}
			if (!this.HasFiles && !this.AlwaysMultipartFormData)
			{
				return (long)this.encoding.GetByteCount(this.RequestBody);
			}
			long num = 0L;
			foreach (HttpFile httpFile in this.Files)
			{
				num += (long)this.Encoding.GetByteCount(Http.GetMultipartFileHeader(httpFile));
				num += httpFile.ContentLength;
				num += (long)this.Encoding.GetByteCount("\r\n");
			}
			num = this.Parameters.Aggregate(num, (long current, HttpParameter param) => current + (long)this.Encoding.GetByteCount(this.GetMultipartFormData(param)));
			num += (long)this.Encoding.GetByteCount(Http.GetMultipartFooter());
			return num;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00008F78 File Offset: 0x00007178
		private void RequestStreamCallback(IAsyncResult result, Action<HttpResponse> callback)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)result.AsyncState;
			if (this.timeoutState.TimedOut)
			{
				HttpResponse response = new HttpResponse
				{
					ResponseStatus = ResponseStatus.TimedOut
				};
				Http.ExecuteCallback(response, callback);
				return;
			}
			try
			{
				using (Stream stream = httpWebRequest.EndGetRequestStream(result))
				{
					if (this.HasFiles || this.AlwaysMultipartFormData)
					{
						this.WriteMultipartFormData(stream);
					}
					else if (this.RequestBodyBytes != null)
					{
						stream.Write(this.RequestBodyBytes, 0, this.RequestBodyBytes.Length);
					}
					else if (this.RequestBody != null)
					{
						this.WriteStringTo(stream, this.RequestBody);
					}
				}
			}
			catch (Exception ex)
			{
				Http.ExecuteCallback(this.CreateErrorResponse(ex), callback);
				return;
			}
			IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(delegate(IAsyncResult r)
			{
				this.ResponseCallback(r, callback);
			}, httpWebRequest);
			this.SetTimeout(asyncResult, this.timeoutState);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00009090 File Offset: 0x00007290
		private void SetTimeout(IAsyncResult asyncResult, Http.TimeOutState timeOutState)
		{
			if (this.Timeout != 0)
			{
				ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, new WaitOrTimerCallback(Http.TimeoutCallback), timeOutState, this.Timeout, true);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000090BC File Offset: 0x000072BC
		private static void TimeoutCallback(object state, bool timedOut)
		{
			if (!timedOut)
			{
				return;
			}
			Http.TimeOutState timeOutState = state as Http.TimeOutState;
			if (timeOutState == null)
			{
				return;
			}
			lock (timeOutState)
			{
				timeOutState.TimedOut = true;
			}
			if (timeOutState.Request != null)
			{
				timeOutState.Request.Abort();
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000911C File Offset: 0x0000731C
		private static void GetRawResponseAsync(IAsyncResult result, Action<HttpWebResponse> callback)
		{
			HttpWebResponse httpWebResponse;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)result.AsyncState;
				httpWebResponse = (httpWebRequest.EndGetResponse(result) as HttpWebResponse);
			}
			catch (WebException ex)
			{
				if (ex.Status == WebExceptionStatus.RequestCanceled)
				{
					throw;
				}
				if (!(ex.Response is HttpWebResponse))
				{
					throw;
				}
				httpWebResponse = (ex.Response as HttpWebResponse);
			}
			callback(httpWebResponse);
			if (httpWebResponse != null)
			{
				httpWebResponse.Close();
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000091C0 File Offset: 0x000073C0
		private void ResponseCallback(IAsyncResult result, Action<HttpResponse> callback)
		{
			HttpResponse response = new HttpResponse
			{
				ResponseStatus = ResponseStatus.None
			};
			try
			{
				if (this.timeoutState.TimedOut)
				{
					response.ResponseStatus = ResponseStatus.TimedOut;
					Http.ExecuteCallback(response, callback);
				}
				else
				{
					Http.GetRawResponseAsync(result, delegate(HttpWebResponse webResponse)
					{
						this.ExtractResponseData(response, webResponse);
						Http.ExecuteCallback(response, callback);
					});
				}
			}
			catch (Exception ex)
			{
				Http.ExecuteCallback(this.CreateErrorResponse(ex), callback);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00009264 File Offset: 0x00007464
		private static void ExecuteCallback(HttpResponse response, Action<HttpResponse> callback)
		{
			Http.PopulateErrorForIncompleteResponse(response);
			callback(response);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00009273 File Offset: 0x00007473
		private static void PopulateErrorForIncompleteResponse(HttpResponse response)
		{
			if (response.ResponseStatus != ResponseStatus.Completed && response.ErrorException == null)
			{
				response.ErrorException = response.ResponseStatus.ToWebException();
				response.ErrorMessage = response.ErrorException.Message;
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000092A8 File Offset: 0x000074A8
		private HttpWebRequest ConfigureAsyncWebRequest(string method, Uri url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.UseDefaultCredentials = this.UseDefaultCredentials;
			httpWebRequest.PreAuthenticate = this.PreAuthenticate;
			this.AppendHeaders(httpWebRequest);
			this.AppendCookies(httpWebRequest);
			httpWebRequest.Method = method;
			if (!this.HasFiles && !this.AlwaysMultipartFormData)
			{
				httpWebRequest.ContentLength = 0L;
			}
			if (this.Credentials != null)
			{
				httpWebRequest.Credentials = this.Credentials;
			}
			if (this.UserAgent.HasValue())
			{
				httpWebRequest.UserAgent = this.UserAgent;
			}
			if (this.ClientCertificates != null)
			{
				httpWebRequest.ClientCertificates.AddRange(this.ClientCertificates);
			}
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			httpWebRequest.ServicePoint.Expect100Continue = false;
			if (this.Timeout != 0)
			{
				httpWebRequest.Timeout = this.Timeout;
			}
			if (this.ReadWriteTimeout != 0)
			{
				httpWebRequest.ReadWriteTimeout = this.ReadWriteTimeout;
			}
			if (this.Proxy != null)
			{
				httpWebRequest.Proxy = this.Proxy;
			}
			if (this.CachePolicy != null)
			{
				httpWebRequest.CachePolicy = this.CachePolicy;
			}
			if (this.FollowRedirects && this.MaxRedirects != null)
			{
				httpWebRequest.MaximumAutomaticRedirections = this.MaxRedirects.Value;
			}
			httpWebRequest.AllowAutoRedirect = this.FollowRedirects;
			return httpWebRequest;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000093E8 File Offset: 0x000075E8
		public IHttp Create()
		{
			return new Http();
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000093EF File Offset: 0x000075EF
		protected bool HasParameters
		{
			get
			{
				return this.Parameters.Any<HttpParameter>();
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000093FC File Offset: 0x000075FC
		protected bool HasCookies
		{
			get
			{
				return this.Cookies.Any<HttpCookie>();
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00009409 File Offset: 0x00007609
		protected bool HasBody
		{
			get
			{
				return this.RequestBodyBytes != null || !string.IsNullOrEmpty(this.RequestBody);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00009423 File Offset: 0x00007623
		protected bool HasFiles
		{
			get
			{
				return this.Files.Any<HttpFile>();
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00009430 File Offset: 0x00007630
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00009438 File Offset: 0x00007638
		public bool AlwaysMultipartFormData { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00009441 File Offset: 0x00007641
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00009449 File Offset: 0x00007649
		public string UserAgent { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00009452 File Offset: 0x00007652
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000945A File Offset: 0x0000765A
		public int Timeout { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00009463 File Offset: 0x00007663
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000946B File Offset: 0x0000766B
		public int ReadWriteTimeout { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00009474 File Offset: 0x00007674
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000947C File Offset: 0x0000767C
		public ICredentials Credentials { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00009485 File Offset: 0x00007685
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000948D File Offset: 0x0000768D
		public CookieContainer CookieContainer { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00009496 File Offset: 0x00007696
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000949E File Offset: 0x0000769E
		public Action<Stream> ResponseWriter { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600021C RID: 540 RVA: 0x000094A7 File Offset: 0x000076A7
		// (set) Token: 0x0600021D RID: 541 RVA: 0x000094AF File Offset: 0x000076AF
		public IList<HttpFile> Files { get; private set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600021E RID: 542 RVA: 0x000094B8 File Offset: 0x000076B8
		// (set) Token: 0x0600021F RID: 543 RVA: 0x000094C0 File Offset: 0x000076C0
		public bool FollowRedirects { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000220 RID: 544 RVA: 0x000094C9 File Offset: 0x000076C9
		// (set) Token: 0x06000221 RID: 545 RVA: 0x000094D1 File Offset: 0x000076D1
		public X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000094DA File Offset: 0x000076DA
		// (set) Token: 0x06000223 RID: 547 RVA: 0x000094E2 File Offset: 0x000076E2
		public int? MaxRedirects { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000224 RID: 548 RVA: 0x000094EB File Offset: 0x000076EB
		// (set) Token: 0x06000225 RID: 549 RVA: 0x000094F3 File Offset: 0x000076F3
		public bool UseDefaultCredentials { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000094FC File Offset: 0x000076FC
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00009504 File Offset: 0x00007704
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000950D File Offset: 0x0000770D
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00009515 File Offset: 0x00007715
		public IList<HttpHeader> Headers { get; private set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000951E File Offset: 0x0000771E
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00009526 File Offset: 0x00007726
		public IList<HttpParameter> Parameters { get; private set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000952F File Offset: 0x0000772F
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00009537 File Offset: 0x00007737
		public IList<HttpCookie> Cookies { get; private set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00009540 File Offset: 0x00007740
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00009548 File Offset: 0x00007748
		public string RequestBody { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00009551 File Offset: 0x00007751
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00009559 File Offset: 0x00007759
		public string RequestContentType { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009562 File Offset: 0x00007762
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000956A File Offset: 0x0000776A
		public byte[] RequestBodyBytes { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00009573 File Offset: 0x00007773
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000957B File Offset: 0x0000777B
		public Uri Url { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00009584 File Offset: 0x00007784
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000958C File Offset: 0x0000778C
		public bool PreAuthenticate { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00009595 File Offset: 0x00007795
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000959D File Offset: 0x0000779D
		public IWebProxy Proxy { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600023A RID: 570 RVA: 0x000095A6 File Offset: 0x000077A6
		// (set) Token: 0x0600023B RID: 571 RVA: 0x000095AE File Offset: 0x000077AE
		public RequestCachePolicy CachePolicy { get; set; }

		// Token: 0x0600023C RID: 572 RVA: 0x000095B8 File Offset: 0x000077B8
		public Http()
		{
			this.Headers = new List<HttpHeader>();
			this.Files = new List<HttpFile>();
			this.Parameters = new List<HttpParameter>();
			this.Cookies = new List<HttpCookie>();
			this.restrictedHeaderActions = new Dictionary<string, Action<HttpWebRequest, string>>(StringComparer.OrdinalIgnoreCase);
			this.AddSharedHeaderActions();
			this.AddSyncHeaderActions();
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00009658 File Offset: 0x00007858
		private void AddSharedHeaderActions()
		{
			this.restrictedHeaderActions.Add("Accept", delegate(HttpWebRequest r, string v)
			{
				r.Accept = v;
			});
			this.restrictedHeaderActions.Add("Content-Type", delegate(HttpWebRequest r, string v)
			{
				r.ContentType = v;
			});
			this.restrictedHeaderActions.Add("Date", delegate(HttpWebRequest r, string v)
			{
				DateTime date;
				if (DateTime.TryParse(v, out date))
				{
					r.Date = date;
				}
			});
			this.restrictedHeaderActions.Add("Host", delegate(HttpWebRequest r, string v)
			{
				r.Host = v;
			});
			this.restrictedHeaderActions.Add("Range", new Action<HttpWebRequest, string>(Http.AddRange));
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00009735 File Offset: 0x00007935
		private static string GetMultipartFormContentType()
		{
			return string.Format("multipart/form-data; boundary={0}", "-----------------------------28947758029299");
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00009748 File Offset: 0x00007948
		private static string GetMultipartFileHeader(HttpFile file)
		{
			return string.Format("--{0}{4}Content-Disposition: form-data; name=\"{1}\"; filename=\"{2}\"{4}Content-Type: {3}{4}{4}", new object[]
			{
				"-----------------------------28947758029299",
				file.Name,
				file.FileName,
				file.ContentType ?? "application/octet-stream",
				"\r\n"
			});
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000979C File Offset: 0x0000799C
		private string GetMultipartFormData(HttpParameter param)
		{
			string format = (param.Name == this.RequestContentType) ? "--{0}{3}Content-Type: {4}{3}Content-Disposition: form-data; name=\"{1}\"{3}{3}{2}{3}" : "--{0}{3}Content-Disposition: form-data; name=\"{1}\"{3}{3}{2}{3}";
			return string.Format(format, new object[]
			{
				"-----------------------------28947758029299",
				param.Name,
				param.Value,
				"\r\n",
				param.ContentType
			});
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00009802 File Offset: 0x00007A02
		private static string GetMultipartFooter()
		{
			return string.Format("--{0}--{1}", "-----------------------------28947758029299", "\r\n");
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00009818 File Offset: 0x00007A18
		private void AppendHeaders(HttpWebRequest webRequest)
		{
			foreach (HttpHeader httpHeader in this.Headers)
			{
				if (this.restrictedHeaderActions.ContainsKey(httpHeader.Name))
				{
					this.restrictedHeaderActions[httpHeader.Name](webRequest, httpHeader.Value);
				}
				else
				{
					webRequest.Headers.Add(httpHeader.Name, httpHeader.Value);
				}
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000098A8 File Offset: 0x00007AA8
		private void AppendCookies(HttpWebRequest webRequest)
		{
			webRequest.CookieContainer = (this.CookieContainer ?? new CookieContainer());
			foreach (HttpCookie httpCookie in this.Cookies)
			{
				Cookie cookie = new Cookie
				{
					Name = httpCookie.Name,
					Value = httpCookie.Value,
					Domain = webRequest.RequestUri.Host
				};
				webRequest.CookieContainer.Add(cookie);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00009940 File Offset: 0x00007B40
		private string EncodeParameters()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (HttpParameter httpParameter in this.Parameters)
			{
				if (stringBuilder.Length > 1)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.AppendFormat("{0}={1}", httpParameter.Name.UrlEncode(), httpParameter.Value.UrlEncode());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000099CC File Offset: 0x00007BCC
		private void PreparePostBody(HttpWebRequest webRequest)
		{
			if (this.HasFiles || this.AlwaysMultipartFormData)
			{
				webRequest.ContentType = Http.GetMultipartFormContentType();
				return;
			}
			if (this.HasParameters)
			{
				webRequest.ContentType = "application/x-www-form-urlencoded";
				this.RequestBody = this.EncodeParameters();
				return;
			}
			if (this.HasBody)
			{
				webRequest.ContentType = this.RequestContentType;
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00009A2C File Offset: 0x00007C2C
		private void WriteStringTo(Stream stream, string toWrite)
		{
			byte[] bytes = this.Encoding.GetBytes(toWrite);
			stream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00009A54 File Offset: 0x00007C54
		private void WriteMultipartFormData(Stream requestStream)
		{
			foreach (HttpParameter param in this.Parameters)
			{
				this.WriteStringTo(requestStream, this.GetMultipartFormData(param));
			}
			foreach (HttpFile httpFile in this.Files)
			{
				this.WriteStringTo(requestStream, Http.GetMultipartFileHeader(httpFile));
				httpFile.Writer(requestStream);
				this.WriteStringTo(requestStream, "\r\n");
			}
			this.WriteStringTo(requestStream, Http.GetMultipartFooter());
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00009B10 File Offset: 0x00007D10
		private void ExtractResponseData(HttpResponse response, HttpWebResponse webResponse)
		{
			try
			{
				response.ContentEncoding = webResponse.ContentEncoding;
				response.Server = webResponse.Server;
				response.ContentType = webResponse.ContentType;
				response.ContentLength = webResponse.ContentLength;
				Stream responseStream = webResponse.GetResponseStream();
				this.ProcessResponseStream(responseStream, response);
				response.StatusCode = webResponse.StatusCode;
				response.StatusDescription = webResponse.StatusDescription;
				response.ResponseUri = webResponse.ResponseUri;
				response.ResponseStatus = ResponseStatus.Completed;
				if (webResponse.Cookies != null)
				{
					foreach (object obj in webResponse.Cookies)
					{
						Cookie cookie = (Cookie)obj;
						response.Cookies.Add(new HttpCookie
						{
							Comment = cookie.Comment,
							CommentUri = cookie.CommentUri,
							Discard = cookie.Discard,
							Domain = cookie.Domain,
							Expired = cookie.Expired,
							Expires = cookie.Expires,
							HttpOnly = cookie.HttpOnly,
							Name = cookie.Name,
							Path = cookie.Path,
							Port = cookie.Port,
							Secure = cookie.Secure,
							TimeStamp = cookie.TimeStamp,
							Value = cookie.Value,
							Version = cookie.Version
						});
					}
				}
				foreach (string name in webResponse.Headers.AllKeys)
				{
					string value = webResponse.Headers[name];
					response.Headers.Add(new HttpHeader
					{
						Name = name,
						Value = value
					});
				}
				webResponse.Close();
			}
			finally
			{
				if (webResponse != null)
				{
					((IDisposable)webResponse).Dispose();
				}
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00009D34 File Offset: 0x00007F34
		private void ProcessResponseStream(Stream webResponseStream, HttpResponse response)
		{
			if (this.ResponseWriter == null)
			{
				response.RawBytes = webResponseStream.ReadAsBytes();
				return;
			}
			this.ResponseWriter(webResponseStream);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00009D58 File Offset: 0x00007F58
		private static void AddRange(HttpWebRequest r, string range)
		{
			Match match = Regex.Match(range, "(\\w+)=(\\d+)-(\\d+)$");
			if (!match.Success)
			{
				return;
			}
			string value = match.Groups[1].Value;
			int from = Convert.ToInt32(match.Groups[2].Value);
			int to = Convert.ToInt32(match.Groups[3].Value);
			r.AddRange(value, from, to);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00009DC3 File Offset: 0x00007FC3
		public HttpResponse Post()
		{
			return this.PostPutInternal("POST");
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00009DD0 File Offset: 0x00007FD0
		public HttpResponse Put()
		{
			return this.PostPutInternal("PUT");
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00009DDD File Offset: 0x00007FDD
		public HttpResponse Get()
		{
			return this.GetStyleMethodInternal("GET");
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00009DEA File Offset: 0x00007FEA
		public HttpResponse Head()
		{
			return this.GetStyleMethodInternal("HEAD");
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00009DF7 File Offset: 0x00007FF7
		public HttpResponse Options()
		{
			return this.GetStyleMethodInternal("OPTIONS");
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00009E04 File Offset: 0x00008004
		public HttpResponse Delete()
		{
			return this.GetStyleMethodInternal("DELETE");
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00009E11 File Offset: 0x00008011
		public HttpResponse Patch()
		{
			return this.PostPutInternal("PATCH");
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00009E1E File Offset: 0x0000801E
		public HttpResponse Merge()
		{
			return this.PostPutInternal("MERGE");
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00009E2B File Offset: 0x0000802B
		public HttpResponse AsGet(string httpMethod)
		{
			return this.GetStyleMethodInternal(httpMethod.ToUpperInvariant());
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00009E39 File Offset: 0x00008039
		public HttpResponse AsPost(string httpMethod)
		{
			return this.PostPutInternal(httpMethod.ToUpperInvariant());
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00009E48 File Offset: 0x00008048
		private HttpResponse GetStyleMethodInternal(string method)
		{
			HttpWebRequest httpWebRequest = this.ConfigureWebRequest(method, this.Url);
			if (this.HasBody && (method == "DELETE" || method == "OPTIONS"))
			{
				httpWebRequest.ContentType = this.RequestContentType;
				this.WriteRequestBody(httpWebRequest);
			}
			return this.GetResponse(httpWebRequest);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00009EA0 File Offset: 0x000080A0
		private HttpResponse PostPutInternal(string method)
		{
			HttpWebRequest httpWebRequest = this.ConfigureWebRequest(method, this.Url);
			this.PreparePostBody(httpWebRequest);
			this.WriteRequestBody(httpWebRequest);
			return this.GetResponse(httpWebRequest);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00009F20 File Offset: 0x00008120
		private void AddSyncHeaderActions()
		{
			this.restrictedHeaderActions.Add("Connection", delegate(HttpWebRequest r, string v)
			{
				r.Connection = v;
			});
			this.restrictedHeaderActions.Add("Content-Length", delegate(HttpWebRequest r, string v)
			{
				r.ContentLength = Convert.ToInt64(v);
			});
			this.restrictedHeaderActions.Add("Expect", delegate(HttpWebRequest r, string v)
			{
				r.Expect = v;
			});
			this.restrictedHeaderActions.Add("If-Modified-Since", delegate(HttpWebRequest r, string v)
			{
				r.IfModifiedSince = Convert.ToDateTime(v);
			});
			this.restrictedHeaderActions.Add("Referer", delegate(HttpWebRequest r, string v)
			{
				r.Referer = v;
			});
			this.restrictedHeaderActions.Add("Transfer-Encoding", delegate(HttpWebRequest r, string v)
			{
				r.TransferEncoding = v;
				r.SendChunked = true;
			});
			this.restrictedHeaderActions.Add("User-Agent", delegate(HttpWebRequest r, string v)
			{
				r.UserAgent = v;
			});
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A068 File Offset: 0x00008268
		private void ExtractErrorResponse(HttpResponse httpResponse, Exception ex)
		{
			WebException ex2 = ex as WebException;
			if (ex2 != null && ex2.Status == WebExceptionStatus.Timeout)
			{
				httpResponse.ResponseStatus = ResponseStatus.TimedOut;
				httpResponse.ErrorMessage = ex.Message;
				httpResponse.ErrorException = ex2;
				return;
			}
			httpResponse.ErrorMessage = ex.Message;
			httpResponse.ErrorException = ex;
			httpResponse.ResponseStatus = ResponseStatus.Error;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000A0C0 File Offset: 0x000082C0
		private HttpResponse GetResponse(HttpWebRequest request)
		{
			HttpResponse httpResponse = new HttpResponse
			{
				ResponseStatus = ResponseStatus.None
			};
			try
			{
				HttpWebResponse rawResponse = Http.GetRawResponse(request);
				this.ExtractResponseData(httpResponse, rawResponse);
			}
			catch (Exception ex)
			{
				this.ExtractErrorResponse(httpResponse, ex);
			}
			return httpResponse;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A10C File Offset: 0x0000830C
		private static HttpWebResponse GetRawResponse(HttpWebRequest request)
		{
			HttpWebResponse result;
			try
			{
				result = (HttpWebResponse)request.GetResponse();
			}
			catch (WebException ex)
			{
				if (!(ex.Response is HttpWebResponse))
				{
					throw;
				}
				result = (ex.Response as HttpWebResponse);
			}
			return result;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000A158 File Offset: 0x00008358
		private void WriteRequestBody(HttpWebRequest webRequest)
		{
			if (this.HasBody || this.HasFiles || this.AlwaysMultipartFormData)
			{
				webRequest.ContentLength = this.CalculateContentLength();
			}
			using (Stream requestStream = webRequest.GetRequestStream())
			{
				if (this.HasFiles || this.AlwaysMultipartFormData)
				{
					this.WriteMultipartFormData(requestStream);
				}
				else if (this.RequestBodyBytes != null)
				{
					requestStream.Write(this.RequestBodyBytes, 0, this.RequestBodyBytes.Length);
				}
				else if (this.RequestBody != null)
				{
					this.WriteStringTo(requestStream, this.RequestBody);
				}
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A1FC File Offset: 0x000083FC
		private HttpWebRequest ConfigureWebRequest(string method, Uri url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.UseDefaultCredentials = this.UseDefaultCredentials;
			httpWebRequest.PreAuthenticate = this.PreAuthenticate;
			httpWebRequest.ServicePoint.Expect100Continue = false;
			this.AppendHeaders(httpWebRequest);
			this.AppendCookies(httpWebRequest);
			httpWebRequest.Method = method;
			if (!this.HasFiles && !this.AlwaysMultipartFormData)
			{
				httpWebRequest.ContentLength = 0L;
			}
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			if (this.ClientCertificates != null)
			{
				httpWebRequest.ClientCertificates.AddRange(this.ClientCertificates);
			}
			if (this.UserAgent.HasValue())
			{
				httpWebRequest.UserAgent = this.UserAgent;
			}
			if (this.Timeout != 0)
			{
				httpWebRequest.Timeout = this.Timeout;
			}
			if (this.ReadWriteTimeout != 0)
			{
				httpWebRequest.ReadWriteTimeout = this.ReadWriteTimeout;
			}
			if (this.Credentials != null)
			{
				httpWebRequest.Credentials = this.Credentials;
			}
			if (this.Proxy != null)
			{
				httpWebRequest.Proxy = this.Proxy;
			}
			if (this.CachePolicy != null)
			{
				httpWebRequest.CachePolicy = this.CachePolicy;
			}
			httpWebRequest.AllowAutoRedirect = this.FollowRedirects;
			if (this.FollowRedirects && this.MaxRedirects != null)
			{
				httpWebRequest.MaximumAutomaticRedirections = this.MaxRedirects.Value;
			}
			return httpWebRequest;
		}

		// Token: 0x040000B2 RID: 178
		private const string LINE_BREAK = "\r\n";

		// Token: 0x040000B3 RID: 179
		private const string FORM_BOUNDARY = "-----------------------------28947758029299";

		// Token: 0x040000B4 RID: 180
		private Http.TimeOutState timeoutState;

		// Token: 0x040000B5 RID: 181
		private Encoding encoding = Encoding.UTF8;

		// Token: 0x040000B6 RID: 182
		private readonly IDictionary<string, Action<HttpWebRequest, string>> restrictedHeaderActions;

		// Token: 0x02000035 RID: 53
		private class TimeOutState
		{
			// Token: 0x1700008A RID: 138
			// (get) Token: 0x06000269 RID: 617 RVA: 0x0000A33C File Offset: 0x0000853C
			// (set) Token: 0x0600026A RID: 618 RVA: 0x0000A344 File Offset: 0x00008544
			public bool TimedOut { get; set; }

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x0600026B RID: 619 RVA: 0x0000A34D File Offset: 0x0000854D
			// (set) Token: 0x0600026C RID: 620 RVA: 0x0000A355 File Offset: 0x00008555
			public HttpWebRequest Request { get; set; }
		}
	}
}
