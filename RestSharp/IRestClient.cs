using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using RestSharp.Authenticators;
using RestSharp.Deserializers;

namespace RestSharp
{
	// Token: 0x0200003D RID: 61
	public interface IRestClient
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002D9 RID: 729
		// (set) Token: 0x060002DA RID: 730
		CookieContainer CookieContainer { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002DB RID: 731
		// (set) Token: 0x060002DC RID: 732
		int? MaxRedirects { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002DD RID: 733
		// (set) Token: 0x060002DE RID: 734
		string UserAgent { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002DF RID: 735
		// (set) Token: 0x060002E0 RID: 736
		int Timeout { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002E1 RID: 737
		// (set) Token: 0x060002E2 RID: 738
		int ReadWriteTimeout { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002E3 RID: 739
		// (set) Token: 0x060002E4 RID: 740
		bool UseSynchronizationContext { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002E5 RID: 741
		// (set) Token: 0x060002E6 RID: 742
		IAuthenticator Authenticator { get; set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002E7 RID: 743
		// (set) Token: 0x060002E8 RID: 744
		Uri BaseUrl { get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002E9 RID: 745
		// (set) Token: 0x060002EA RID: 746
		Encoding Encoding { get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002EB RID: 747
		// (set) Token: 0x060002EC RID: 748
		bool PreAuthenticate { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002ED RID: 749
		IList<Parameter> DefaultParameters { get; }

		// Token: 0x060002EE RID: 750
		RestRequestAsyncHandle ExecuteAsync(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback);

		// Token: 0x060002EF RID: 751
		RestRequestAsyncHandle ExecuteAsync<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback);

		// Token: 0x060002F0 RID: 752
		IRestResponse Execute(IRestRequest request);

		// Token: 0x060002F1 RID: 753
		IRestResponse<T> Execute<T>(IRestRequest request) where T : new();

		// Token: 0x060002F2 RID: 754
		byte[] DownloadData(IRestRequest request);

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002F3 RID: 755
		// (set) Token: 0x060002F4 RID: 756
		X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002F5 RID: 757
		// (set) Token: 0x060002F6 RID: 758
		IWebProxy Proxy { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002F7 RID: 759
		// (set) Token: 0x060002F8 RID: 760
		RequestCachePolicy CachePolicy { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002F9 RID: 761
		// (set) Token: 0x060002FA RID: 762
		bool FollowRedirects { get; set; }

		// Token: 0x060002FB RID: 763
		Uri BuildUri(IRestRequest request);

		// Token: 0x060002FC RID: 764
		RestRequestAsyncHandle ExecuteAsyncGet(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod);

		// Token: 0x060002FD RID: 765
		RestRequestAsyncHandle ExecuteAsyncPost(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod);

		// Token: 0x060002FE RID: 766
		RestRequestAsyncHandle ExecuteAsyncGet<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod);

		// Token: 0x060002FF RID: 767
		RestRequestAsyncHandle ExecuteAsyncPost<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod);

		// Token: 0x06000300 RID: 768
		void AddHandler(string contentType, IDeserializer deserializer);

		// Token: 0x06000301 RID: 769
		void RemoveHandler(string contentType);

		// Token: 0x06000302 RID: 770
		void ClearHandlers();

		// Token: 0x06000303 RID: 771
		IRestResponse ExecuteAsGet(IRestRequest request, string httpMethod);

		// Token: 0x06000304 RID: 772
		IRestResponse ExecuteAsPost(IRestRequest request, string httpMethod);

		// Token: 0x06000305 RID: 773
		IRestResponse<T> ExecuteAsGet<T>(IRestRequest request, string httpMethod) where T : new();

		// Token: 0x06000306 RID: 774
		IRestResponse<T> ExecuteAsPost<T>(IRestRequest request, string httpMethod) where T : new();

		// Token: 0x06000307 RID: 775
		Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request, CancellationToken token);

		// Token: 0x06000308 RID: 776
		Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request);

		// Token: 0x06000309 RID: 777
		Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request);

		// Token: 0x0600030A RID: 778
		Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request, CancellationToken token);

		// Token: 0x0600030B RID: 779
		Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request);

		// Token: 0x0600030C RID: 780
		Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request, CancellationToken token);

		// Token: 0x0600030D RID: 781
		Task<IRestResponse> ExecuteTaskAsync(IRestRequest request, CancellationToken token);

		// Token: 0x0600030E RID: 782
		Task<IRestResponse> ExecuteTaskAsync(IRestRequest request);

		// Token: 0x0600030F RID: 783
		Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request);

		// Token: 0x06000310 RID: 784
		Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request, CancellationToken token);

		// Token: 0x06000311 RID: 785
		Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request);

		// Token: 0x06000312 RID: 786
		Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request, CancellationToken token);
	}
}
