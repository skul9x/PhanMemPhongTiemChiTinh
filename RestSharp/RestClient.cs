using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Cache;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using RestSharp.Authenticators;
using RestSharp.Deserializers;
using RestSharp.Extensions;

namespace RestSharp
{
	// Token: 0x02000042 RID: 66
	public class RestClient : IRestClient
	{
		// Token: 0x06000370 RID: 880 RVA: 0x0000A6F0 File Offset: 0x000088F0
		public virtual RestRequestAsyncHandle ExecuteAsync(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			string name = Enum.GetName(typeof(Method), request.Method);
			switch (request.Method)
			{
			case Method.POST:
			case Method.PUT:
			case Method.PATCH:
			case Method.MERGE:
				return this.ExecuteAsync(request, callback, name, new Func<IHttp, Action<HttpResponse>, string, HttpWebRequest>(RestClient.DoAsPostAsync));
			}
			return this.ExecuteAsync(request, callback, name, new Func<IHttp, Action<HttpResponse>, string, HttpWebRequest>(RestClient.DoAsGetAsync));
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000A770 File Offset: 0x00008970
		public virtual RestRequestAsyncHandle ExecuteAsyncGet(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod)
		{
			return this.ExecuteAsync(request, callback, httpMethod, new Func<IHttp, Action<HttpResponse>, string, HttpWebRequest>(RestClient.DoAsGetAsync));
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000A787 File Offset: 0x00008987
		public virtual RestRequestAsyncHandle ExecuteAsyncPost(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod)
		{
			request.Method = Method.POST;
			return this.ExecuteAsync(request, callback, httpMethod, new Func<IHttp, Action<HttpResponse>, string, HttpWebRequest>(RestClient.DoAsPostAsync));
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000A838 File Offset: 0x00008A38
		private RestRequestAsyncHandle ExecuteAsync(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod, Func<IHttp, Action<HttpResponse>, string, HttpWebRequest> getWebRequest)
		{
			IHttp http = this.HttpFactory.Create();
			this.AuthenticateIfNeeded(this, request);
			this.ConfigureHttp(request, http);
			RestRequestAsyncHandle asyncHandle = new RestRequestAsyncHandle();
			Action<HttpResponse> action = delegate(HttpResponse r)
			{
				RestClient.ProcessResponse(request, r, asyncHandle, callback);
			};
			if (this.UseSynchronizationContext && SynchronizationContext.Current != null)
			{
				SynchronizationContext ctx = SynchronizationContext.Current;
				Action<HttpResponse> cb = action;
				action = delegate(HttpResponse resp)
				{
					ctx.Post(delegate(object s)
					{
						cb(resp);
					}, null);
				};
			}
			asyncHandle.WebRequest = getWebRequest(http, action, httpMethod);
			return asyncHandle;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000A8ED File Offset: 0x00008AED
		private static HttpWebRequest DoAsGetAsync(IHttp http, Action<HttpResponse> responseCb, string method)
		{
			return http.AsGetAsync(responseCb, method);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000A8F7 File Offset: 0x00008AF7
		private static HttpWebRequest DoAsPostAsync(IHttp http, Action<HttpResponse> responseCb, string method)
		{
			return http.AsPostAsync(responseCb, method);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000A904 File Offset: 0x00008B04
		private static void ProcessResponse(IRestRequest request, HttpResponse httpResponse, RestRequestAsyncHandle asyncHandle, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			RestResponse arg = RestClient.ConvertToRestResponse(request, httpResponse);
			callback(arg, asyncHandle);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000A944 File Offset: 0x00008B44
		public virtual RestRequestAsyncHandle ExecuteAsync<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback)
		{
			return this.ExecuteAsync(request, delegate(IRestResponse response, RestRequestAsyncHandle asyncHandle)
			{
				this.DeserializeResponse<T>(request, callback, response, asyncHandle);
			});
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000A9A8 File Offset: 0x00008BA8
		public virtual RestRequestAsyncHandle ExecuteAsyncGet<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod)
		{
			return this.ExecuteAsyncGet(request, delegate(IRestResponse response, RestRequestAsyncHandle asyncHandle)
			{
				this.DeserializeResponse<T>(request, callback, response, asyncHandle);
			}, httpMethod);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000AA0C File Offset: 0x00008C0C
		public virtual RestRequestAsyncHandle ExecuteAsyncPost<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod)
		{
			return this.ExecuteAsyncPost(request, delegate(IRestResponse response, RestRequestAsyncHandle asyncHandle)
			{
				this.DeserializeResponse<T>(request, callback, response, asyncHandle);
			}, httpMethod);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000AA50 File Offset: 0x00008C50
		private void DeserializeResponse<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, IRestResponse response, RestRequestAsyncHandle asyncHandle)
		{
			IRestResponse<T> arg;
			try
			{
				arg = this.Deserialize<T>(request, response);
			}
			catch (Exception ex)
			{
				arg = new RestResponse<T>
				{
					Request = request,
					ResponseStatus = ResponseStatus.Error,
					ErrorMessage = ex.Message,
					ErrorException = ex
				};
			}
			callback(arg, asyncHandle);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000AAB0 File Offset: 0x00008CB0
		public virtual Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request)
		{
			return this.ExecuteGetTaskAsync<T>(request, CancellationToken.None);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000AABE File Offset: 0x00008CBE
		public virtual Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request, CancellationToken token)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			request.Method = Method.GET;
			return this.ExecuteTaskAsync<T>(request, token);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000AADD File Offset: 0x00008CDD
		public virtual Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request)
		{
			return this.ExecutePostTaskAsync<T>(request, CancellationToken.None);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000AAEB File Offset: 0x00008CEB
		public virtual Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request, CancellationToken token)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			request.Method = Method.POST;
			return this.ExecuteTaskAsync<T>(request, token);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000AB0A File Offset: 0x00008D0A
		public virtual Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request)
		{
			return this.ExecuteTaskAsync<T>(request, CancellationToken.None);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000AB7C File Offset: 0x00008D7C
		public virtual Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request, CancellationToken token)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			TaskCompletionSource<IRestResponse<T>> taskCompletionSource = new TaskCompletionSource<IRestResponse<T>>();
			try
			{
				RestRequestAsyncHandle async = this.ExecuteAsync<T>(request, delegate(IRestResponse<T> response, RestRequestAsyncHandle _)
				{
					if (token.IsCancellationRequested)
					{
						taskCompletionSource.TrySetCanceled();
						return;
					}
					taskCompletionSource.TrySetResult(response);
				});
				CancellationTokenRegistration registration = token.Register(delegate()
				{
					async.Abort();
					taskCompletionSource.TrySetCanceled();
				});
				taskCompletionSource.Task.ContinueWith(delegate(Task<IRestResponse<T>> t)
				{
					registration.Dispose();
				}, token);
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000AC4C File Offset: 0x00008E4C
		public virtual Task<IRestResponse> ExecuteTaskAsync(IRestRequest request)
		{
			return this.ExecuteTaskAsync(request, CancellationToken.None);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000AC5A File Offset: 0x00008E5A
		public virtual Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request)
		{
			return this.ExecuteGetTaskAsync(request, CancellationToken.None);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000AC68 File Offset: 0x00008E68
		public virtual Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request, CancellationToken token)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			request.Method = Method.GET;
			return this.ExecuteTaskAsync(request, token);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000AC87 File Offset: 0x00008E87
		public virtual Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request)
		{
			return this.ExecutePostTaskAsync(request, CancellationToken.None);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000AC95 File Offset: 0x00008E95
		public virtual Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request, CancellationToken token)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			request.Method = Method.POST;
			return this.ExecuteTaskAsync(request, token);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000AD18 File Offset: 0x00008F18
		public virtual Task<IRestResponse> ExecuteTaskAsync(IRestRequest request, CancellationToken token)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			TaskCompletionSource<IRestResponse> taskCompletionSource = new TaskCompletionSource<IRestResponse>();
			try
			{
				RestRequestAsyncHandle async = this.ExecuteAsync(request, delegate(IRestResponse response, RestRequestAsyncHandle _)
				{
					if (token.IsCancellationRequested)
					{
						taskCompletionSource.TrySetCanceled();
						return;
					}
					taskCompletionSource.TrySetResult(response);
				});
				CancellationTokenRegistration registration = token.Register(delegate()
				{
					async.Abort();
					taskCompletionSource.TrySetCanceled();
				});
				taskCompletionSource.Task.ContinueWith(delegate(Task<IRestResponse> t)
				{
					registration.Dispose();
				}, token);
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		// (set) Token: 0x06000388 RID: 904 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		public int? MaxRedirects { get; set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0000ADF9 File Offset: 0x00008FF9
		// (set) Token: 0x0600038A RID: 906 RVA: 0x0000AE01 File Offset: 0x00009001
		public X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0000AE0A File Offset: 0x0000900A
		// (set) Token: 0x0600038C RID: 908 RVA: 0x0000AE12 File Offset: 0x00009012
		public IWebProxy Proxy { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0000AE1B File Offset: 0x0000901B
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0000AE23 File Offset: 0x00009023
		public RequestCachePolicy CachePolicy { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000AE2C File Offset: 0x0000902C
		// (set) Token: 0x06000390 RID: 912 RVA: 0x0000AE34 File Offset: 0x00009034
		public bool FollowRedirects { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0000AE3D File Offset: 0x0000903D
		// (set) Token: 0x06000392 RID: 914 RVA: 0x0000AE45 File Offset: 0x00009045
		public CookieContainer CookieContainer { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000393 RID: 915 RVA: 0x0000AE4E File Offset: 0x0000904E
		// (set) Token: 0x06000394 RID: 916 RVA: 0x0000AE56 File Offset: 0x00009056
		public string UserAgent { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0000AE5F File Offset: 0x0000905F
		// (set) Token: 0x06000396 RID: 918 RVA: 0x0000AE67 File Offset: 0x00009067
		public int Timeout { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0000AE70 File Offset: 0x00009070
		// (set) Token: 0x06000398 RID: 920 RVA: 0x0000AE78 File Offset: 0x00009078
		public int ReadWriteTimeout { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0000AE81 File Offset: 0x00009081
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0000AE89 File Offset: 0x00009089
		public bool UseSynchronizationContext { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0000AE92 File Offset: 0x00009092
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0000AE9A File Offset: 0x0000909A
		public IAuthenticator Authenticator { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000AEA3 File Offset: 0x000090A3
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0000AEAB File Offset: 0x000090AB
		public virtual Uri BaseUrl { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000AEB4 File Offset: 0x000090B4
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x0000AEBC File Offset: 0x000090BC
		public Encoding Encoding { get; set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000AEC5 File Offset: 0x000090C5
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x0000AECD File Offset: 0x000090CD
		public bool PreAuthenticate { get; set; }

		// Token: 0x060003A3 RID: 931 RVA: 0x0000AED8 File Offset: 0x000090D8
		public RestClient()
		{
			this.Encoding = Encoding.UTF8;
			this.ContentHandlers = new Dictionary<string, IDeserializer>();
			this.AcceptTypes = new List<string>();
			this.DefaultParameters = new List<Parameter>();
			this.AddHandler("application/json", new JsonDeserializer());
			this.AddHandler("application/xml", new XmlDeserializer());
			this.AddHandler("text/json", new JsonDeserializer());
			this.AddHandler("text/x-json", new JsonDeserializer());
			this.AddHandler("text/javascript", new JsonDeserializer());
			this.AddHandler("text/xml", new XmlDeserializer());
			this.AddHandler("*+json", new JsonDeserializer());
			this.AddHandler("*+xml", new XmlDeserializer());
			this.AddHandler("*", new XmlDeserializer());
			this.FollowRedirects = true;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000AFDB File Offset: 0x000091DB
		public RestClient(Uri baseUrl) : this()
		{
			this.BaseUrl = baseUrl;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000AFEA File Offset: 0x000091EA
		public RestClient(string baseUrl) : this()
		{
			if (string.IsNullOrEmpty(baseUrl))
			{
				throw new ArgumentNullException("baseUrl");
			}
			this.BaseUrl = new Uri(baseUrl);
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000B011 File Offset: 0x00009211
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000B019 File Offset: 0x00009219
		private IDictionary<string, IDeserializer> ContentHandlers { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000B022 File Offset: 0x00009222
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0000B02A File Offset: 0x0000922A
		private IList<string> AcceptTypes { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000B033 File Offset: 0x00009233
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000B03B File Offset: 0x0000923B
		public IList<Parameter> DefaultParameters { get; private set; }

		// Token: 0x060003AC RID: 940 RVA: 0x0000B044 File Offset: 0x00009244
		public void AddHandler(string contentType, IDeserializer deserializer)
		{
			this.ContentHandlers[contentType] = deserializer;
			if (contentType != "*" && !this.structuredSyntaxSuffixWildcardRegex.IsMatch(contentType))
			{
				this.AcceptTypes.Add(contentType);
				string value = string.Join(", ", this.AcceptTypes.ToArray<string>());
				this.RemoveDefaultParameter("Accept");
				this.AddDefaultParameter("Accept", value, ParameterType.HttpHeader);
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000B0B3 File Offset: 0x000092B3
		public void RemoveHandler(string contentType)
		{
			this.ContentHandlers.Remove(contentType);
			this.AcceptTypes.Remove(contentType);
			this.RemoveDefaultParameter("Accept");
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000B0DA File Offset: 0x000092DA
		public void ClearHandlers()
		{
			this.ContentHandlers.Clear();
			this.AcceptTypes.Clear();
			this.RemoveDefaultParameter("Accept");
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000B100 File Offset: 0x00009300
		private IDeserializer GetHandler(string contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (string.IsNullOrEmpty(contentType) && this.ContentHandlers.ContainsKey("*"))
			{
				return this.ContentHandlers["*"];
			}
			int num = contentType.IndexOf(';');
			if (num > -1)
			{
				contentType = contentType.Substring(0, num);
			}
			if (this.ContentHandlers.ContainsKey(contentType))
			{
				return this.ContentHandlers[contentType];
			}
			Match match = this.structuredSyntaxSuffixRegex.Match(contentType);
			if (match.Success)
			{
				string key = "*" + match.Value;
				if (this.ContentHandlers.ContainsKey(key))
				{
					return this.ContentHandlers[key];
				}
			}
			if (this.ContentHandlers.ContainsKey("*"))
			{
				return this.ContentHandlers["*"];
			}
			return null;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000B1DD File Offset: 0x000093DD
		private void AuthenticateIfNeeded(RestClient client, IRestRequest request)
		{
			if (this.Authenticator != null)
			{
				this.Authenticator.Authenticate(client, request);
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000B220 File Offset: 0x00009420
		public Uri BuildUri(IRestRequest request)
		{
			if (this.BaseUrl == null)
			{
				throw new NullReferenceException("RestClient must contain a value for BaseUrl");
			}
			string text = request.Resource;
			IEnumerable<Parameter> enumerable = from p in request.Parameters
			where p.Type == ParameterType.UrlSegment
			select p;
			UriBuilder uriBuilder = new UriBuilder(this.BaseUrl);
			foreach (Parameter parameter in enumerable)
			{
				if (parameter.Value == null)
				{
					throw new ArgumentException(string.Format("Cannot build uri when url segment parameter '{0}' value is null.", parameter.Name), "request");
				}
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace("{" + parameter.Name + "}", parameter.Value.ToString().UrlEncode());
				}
				uriBuilder.Path = uriBuilder.Path.UrlDecode().Replace("{" + parameter.Name + "}", parameter.Value.ToString().UrlEncode());
			}
			this.BaseUrl = new Uri(uriBuilder.ToString());
			if (!string.IsNullOrEmpty(text) && text.StartsWith("/"))
			{
				text = text.Substring(1);
			}
			if (this.BaseUrl != null && !string.IsNullOrEmpty(this.BaseUrl.AbsoluteUri))
			{
				if (!this.BaseUrl.AbsoluteUri.EndsWith("/") && !string.IsNullOrEmpty(text))
				{
					text = "/" + text;
				}
				text = (string.IsNullOrEmpty(text) ? this.BaseUrl.AbsoluteUri : string.Format("{0}{1}", this.BaseUrl, text));
			}
			IEnumerable<Parameter> enumerable2;
			if (request.Method != Method.POST && request.Method != Method.PUT && request.Method != Method.PATCH)
			{
				enumerable2 = (from p in request.Parameters
				where p.Type == ParameterType.GetOrPost || p.Type == ParameterType.QueryString
				select p).ToList<Parameter>();
			}
			else
			{
				enumerable2 = (from p in request.Parameters
				where p.Type == ParameterType.QueryString
				select p).ToList<Parameter>();
			}
			if (!enumerable2.Any<Parameter>())
			{
				return new Uri(text);
			}
			string str = RestClient.EncodeParameters(enumerable2);
			string str2 = (text != null && text.Contains("?")) ? "&" : "?";
			text = text + str2 + str;
			return new Uri(text);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000B4B8 File Offset: 0x000096B8
		private static string EncodeParameters(IEnumerable<Parameter> parameters)
		{
			return string.Join("&", parameters.Select(new Func<Parameter, string>(RestClient.EncodeParameter)).ToArray<string>());
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000B4DC File Offset: 0x000096DC
		private static string EncodeParameter(Parameter parameter)
		{
			if (parameter.Value != null)
			{
				return parameter.Name.UrlEncode() + "=" + parameter.Value.ToString().UrlEncode();
			}
			return parameter.Name.UrlEncode() + "=";
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000B64C File Offset: 0x0000984C
		private void ConfigureHttp(IRestRequest request, IHttp http)
		{
			http.Encoding = this.Encoding;
			http.AlwaysMultipartFormData = request.AlwaysMultipartFormData;
			http.UseDefaultCredentials = request.UseDefaultCredentials;
			http.ResponseWriter = request.ResponseWriter;
			http.CookieContainer = this.CookieContainer;
			using (IEnumerator<Parameter> enumerator = this.DefaultParameters.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Parameter p = enumerator.Current;
					if (!request.Parameters.Any((Parameter p2) => p2.Name == p.Name && p2.Type == p.Type))
					{
						request.AddParameter(p);
					}
				}
			}
			if (request.Parameters.All((Parameter p2) => p2.Name.ToLowerInvariant() != "accept"))
			{
				string value = string.Join(", ", this.AcceptTypes.ToArray<string>());
				request.AddParameter("Accept", value, ParameterType.HttpHeader);
			}
			http.Url = this.BuildUri(request);
			http.PreAuthenticate = this.PreAuthenticate;
			string text = this.UserAgent ?? http.UserAgent;
			http.UserAgent = (text.HasValue() ? text : ("RestSharp/" + RestClient.version));
			int num = (request.Timeout > 0) ? request.Timeout : this.Timeout;
			if (num > 0)
			{
				http.Timeout = num;
			}
			int num2 = (request.ReadWriteTimeout > 0) ? request.ReadWriteTimeout : this.ReadWriteTimeout;
			if (num2 > 0)
			{
				http.ReadWriteTimeout = num2;
			}
			http.FollowRedirects = this.FollowRedirects;
			if (this.ClientCertificates != null)
			{
				http.ClientCertificates = this.ClientCertificates;
			}
			http.MaxRedirects = this.MaxRedirects;
			http.CachePolicy = this.CachePolicy;
			if (request.Credentials != null)
			{
				http.Credentials = request.Credentials;
			}
			IEnumerable<HttpHeader> enumerable = from p in request.Parameters
			where p.Type == ParameterType.HttpHeader
			select new HttpHeader
			{
				Name = p.Name,
				Value = Convert.ToString(p.Value)
			};
			foreach (HttpHeader item in enumerable)
			{
				http.Headers.Add(item);
			}
			IEnumerable<HttpCookie> enumerable2 = from p in request.Parameters
			where p.Type == ParameterType.Cookie
			select new HttpCookie
			{
				Name = p.Name,
				Value = Convert.ToString(p.Value)
			};
			foreach (HttpCookie item2 in enumerable2)
			{
				http.Cookies.Add(item2);
			}
			IEnumerable<HttpParameter> enumerable3 = from p in request.Parameters
			where p.Type == ParameterType.GetOrPost && p.Value != null
			select new HttpParameter
			{
				Name = p.Name,
				Value = Convert.ToString(p.Value)
			};
			foreach (HttpParameter item3 in enumerable3)
			{
				http.Parameters.Add(item3);
			}
			foreach (FileParameter fileParameter in request.Files)
			{
				http.Files.Add(new HttpFile
				{
					Name = fileParameter.Name,
					ContentType = fileParameter.ContentType,
					Writer = fileParameter.Writer,
					FileName = fileParameter.FileName,
					ContentLength = fileParameter.ContentLength
				});
			}
			Parameter parameter = request.Parameters.FirstOrDefault((Parameter p) => p.Type == ParameterType.RequestBody);
			if (parameter != null)
			{
				http.RequestContentType = parameter.Name;
				if (!http.Files.Any<HttpFile>())
				{
					object value2 = parameter.Value;
					if (value2 is byte[])
					{
						http.RequestBodyBytes = (byte[])value2;
					}
					else
					{
						http.RequestBody = Convert.ToString(parameter.Value);
					}
				}
				else
				{
					http.Parameters.Add(new HttpParameter
					{
						Name = parameter.Name,
						Value = Convert.ToString(parameter.Value),
						ContentType = parameter.ContentType
					});
				}
			}
			this.ConfigureProxy(http);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000BB4C File Offset: 0x00009D4C
		private void ConfigureProxy(IHttp http)
		{
			if (this.Proxy != null)
			{
				http.Proxy = this.Proxy;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000BB64 File Offset: 0x00009D64
		private static RestResponse ConvertToRestResponse(IRestRequest request, HttpResponse httpResponse)
		{
			RestResponse restResponse = new RestResponse
			{
				Content = httpResponse.Content,
				ContentEncoding = httpResponse.ContentEncoding,
				ContentLength = httpResponse.ContentLength,
				ContentType = httpResponse.ContentType,
				ErrorException = httpResponse.ErrorException,
				ErrorMessage = httpResponse.ErrorMessage,
				RawBytes = httpResponse.RawBytes,
				ResponseStatus = httpResponse.ResponseStatus,
				ResponseUri = httpResponse.ResponseUri,
				Server = httpResponse.Server,
				StatusCode = httpResponse.StatusCode,
				StatusDescription = httpResponse.StatusDescription,
				Request = request
			};
			foreach (HttpHeader httpHeader in httpResponse.Headers)
			{
				restResponse.Headers.Add(new Parameter
				{
					Name = httpHeader.Name,
					Value = httpHeader.Value,
					Type = ParameterType.HttpHeader
				});
			}
			foreach (HttpCookie httpCookie in httpResponse.Cookies)
			{
				restResponse.Cookies.Add(new RestResponseCookie
				{
					Comment = httpCookie.Comment,
					CommentUri = httpCookie.CommentUri,
					Discard = httpCookie.Discard,
					Domain = httpCookie.Domain,
					Expired = httpCookie.Expired,
					Expires = httpCookie.Expires,
					HttpOnly = httpCookie.HttpOnly,
					Name = httpCookie.Name,
					Path = httpCookie.Path,
					Port = httpCookie.Port,
					Secure = httpCookie.Secure,
					TimeStamp = httpCookie.TimeStamp,
					Value = httpCookie.Value,
					Version = httpCookie.Version
				});
			}
			return restResponse;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000BD9C File Offset: 0x00009F9C
		private IRestResponse<T> Deserialize<T>(IRestRequest request, IRestResponse raw)
		{
			request.OnBeforeDeserialization(raw);
			IRestResponse<T> restResponse = new RestResponse<T>();
			try
			{
				restResponse = raw.ToAsyncResponse<T>();
				restResponse.Request = request;
				if (restResponse.ErrorException == null)
				{
					IDeserializer handler = this.GetHandler(raw.ContentType);
					if (handler != null)
					{
						handler.RootElement = request.RootElement;
						handler.DateFormat = request.DateFormat;
						handler.Namespace = request.XmlNamespace;
						restResponse.Data = handler.Deserialize<T>(raw);
					}
				}
			}
			catch (Exception ex)
			{
				restResponse.ResponseStatus = ResponseStatus.Error;
				restResponse.ErrorMessage = ex.Message;
				restResponse.ErrorException = ex;
			}
			return restResponse;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000BE44 File Offset: 0x0000A044
		public byte[] DownloadData(IRestRequest request)
		{
			IRestResponse restResponse = this.Execute(request);
			return restResponse.RawBytes;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000BE60 File Offset: 0x0000A060
		public virtual IRestResponse Execute(IRestRequest request)
		{
			string name = Enum.GetName(typeof(Method), request.Method);
			switch (request.Method)
			{
			case Method.POST:
			case Method.PUT:
			case Method.PATCH:
			case Method.MERGE:
				return this.Execute(request, name, new Func<IHttp, string, HttpResponse>(RestClient.DoExecuteAsPost));
			}
			return this.Execute(request, name, new Func<IHttp, string, HttpResponse>(RestClient.DoExecuteAsGet));
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000BEDE File Offset: 0x0000A0DE
		public IRestResponse ExecuteAsGet(IRestRequest request, string httpMethod)
		{
			return this.Execute(request, httpMethod, new Func<IHttp, string, HttpResponse>(RestClient.DoExecuteAsGet));
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000BEF4 File Offset: 0x0000A0F4
		public IRestResponse ExecuteAsPost(IRestRequest request, string httpMethod)
		{
			request.Method = Method.POST;
			return this.Execute(request, httpMethod, new Func<IHttp, string, HttpResponse>(RestClient.DoExecuteAsPost));
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000BF14 File Offset: 0x0000A114
		private IRestResponse Execute(IRestRequest request, string httpMethod, Func<IHttp, string, HttpResponse> getResponse)
		{
			this.AuthenticateIfNeeded(this, request);
			IRestResponse restResponse = new RestResponse();
			try
			{
				IHttp http = this.HttpFactory.Create();
				this.ConfigureHttp(request, http);
				restResponse = RestClient.ConvertToRestResponse(request, getResponse(http, httpMethod));
				restResponse.Request = request;
				restResponse.Request.IncreaseNumAttempts();
			}
			catch (Exception ex)
			{
				restResponse.ResponseStatus = ResponseStatus.Error;
				restResponse.ErrorMessage = ex.Message;
				restResponse.ErrorException = ex;
			}
			return restResponse;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000BF94 File Offset: 0x0000A194
		private static HttpResponse DoExecuteAsGet(IHttp http, string method)
		{
			return http.AsGet(method);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000BF9D File Offset: 0x0000A19D
		private static HttpResponse DoExecuteAsPost(IHttp http, string method)
		{
			return http.AsPost(method);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000BFA6 File Offset: 0x0000A1A6
		public virtual IRestResponse<T> Execute<T>(IRestRequest request) where T : new()
		{
			return this.Deserialize<T>(request, this.Execute(request));
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000BFB6 File Offset: 0x0000A1B6
		public IRestResponse<T> ExecuteAsGet<T>(IRestRequest request, string httpMethod) where T : new()
		{
			return this.Deserialize<T>(request, this.ExecuteAsGet(request, httpMethod));
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000BFC7 File Offset: 0x0000A1C7
		public IRestResponse<T> ExecuteAsPost<T>(IRestRequest request, string httpMethod) where T : new()
		{
			return this.Deserialize<T>(request, this.ExecuteAsPost(request, httpMethod));
		}

		// Token: 0x04000104 RID: 260
		private static readonly Version version = new AssemblyName(Assembly.GetExecutingAssembly().FullName).Version;

		// Token: 0x04000105 RID: 261
		public IHttpFactory HttpFactory = new SimpleFactory<Http>();

		// Token: 0x04000106 RID: 262
		private readonly Regex structuredSyntaxSuffixRegex = new Regex("\\+\\w+$", RegexOptions.Compiled);

		// Token: 0x04000107 RID: 263
		private readonly Regex structuredSyntaxSuffixWildcardRegex = new Regex("^\\*\\+\\w+$", RegexOptions.Compiled);
	}
}
