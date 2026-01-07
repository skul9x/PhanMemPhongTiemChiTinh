using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using HttpWebAdapters;
using HttpWebAdapters.Adapters;
using SolrNet.Exceptions;
using SolrNet.Utils;

namespace SolrNet.Impl
{
	// Token: 0x02000146 RID: 326
	public class SolrConnection : ISolrConnection
	{
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0001EB1C File Offset: 0x0001CD1C
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x0001EB33 File Offset: 0x0001CD33
		public ISolrCache Cache { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0001EB3C File Offset: 0x0001CD3C
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x0001EB53 File Offset: 0x0001CD53
		public IHttpWebRequestFactory HttpWebRequestFactory { get; set; }

		// Token: 0x06000737 RID: 1847 RVA: 0x0001EB5C File Offset: 0x0001CD5C
		public SolrConnection(string serverURL)
		{
			this.ServerURL = serverURL;
			this.Timeout = -1;
			this.Cache = new NullCache();
			this.HttpWebRequestFactory = new HttpWebRequestFactory();
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x0001EBB4 File Offset: 0x0001CDB4
		public string ServerURL
		{
			get
			{
				return this.serverURL;
			}
			set
			{
				this.serverURL = UriValidator.ValidateHTTP(value);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0001EBC4 File Offset: 0x0001CDC4
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x0001EBDC File Offset: 0x0001CDDC
		public string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0001EBE8 File Offset: 0x0001CDE8
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x0001EBFF File Offset: 0x0001CDFF
		public int Timeout { get; set; }

		// Token: 0x0600073E RID: 1854 RVA: 0x0001EC08 File Offset: 0x0001CE08
		public string Post(string relativeUrl, string s)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			string result;
			using (MemoryStream memoryStream = new MemoryStream(bytes))
			{
				result = this.PostStream(relativeUrl, "text/xml; charset=utf-8", memoryStream, null);
			}
			return result;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0001EC5C File Offset: 0x0001CE5C
		public string PostStream(string relativeUrl, string contentType, Stream content, IEnumerable<KeyValuePair<string, string>> parameters)
		{
			UriBuilder uriBuilder = new UriBuilder(this.serverURL);
			UriBuilder uriBuilder2 = uriBuilder;
			uriBuilder2.Path += relativeUrl;
			uriBuilder.Query = this.GetQuery(parameters);
			IHttpWebRequest httpWebRequest = this.HttpWebRequestFactory.Create(uriBuilder.Uri);
			httpWebRequest.Method = HttpWebRequestMethod.POST;
			httpWebRequest.KeepAlive = true;
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			if (this.Timeout > 0)
			{
				httpWebRequest.ReadWriteTimeout = this.Timeout;
				httpWebRequest.Timeout = this.Timeout;
			}
			if (contentType != null)
			{
				httpWebRequest.ContentType = contentType;
			}
			httpWebRequest.ContentLength = content.Length;
			httpWebRequest.ProtocolVersion = HttpVersion.Version11;
			string data;
			try
			{
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					SolrConnection.CopyTo(content, requestStream);
				}
				data = this.GetResponse(httpWebRequest).Data;
			}
			catch (WebException ex)
			{
				string message = ex.Message;
				if (ex.Response != null)
				{
					using (Stream responseStream = ex.Response.GetResponseStream())
					{
						using (StreamReader streamReader = new StreamReader(responseStream))
						{
							message = streamReader.ReadToEnd();
						}
					}
				}
				throw new SolrConnectionException(message, ex, httpWebRequest.RequestUri.ToString());
			}
			return data;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0001EE10 File Offset: 0x0001D010
		private static void CopyTo(Stream input, Stream output)
		{
			byte[] array = new byte[4096];
			int count;
			while ((count = input.Read(array, 0, array.Length)) > 0)
			{
				output.Write(array, 0, count);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001EE4C File Offset: 0x0001D04C
		public string Get(string relativeUrl, IEnumerable<KeyValuePair<string, string>> parameters)
		{
			UriBuilder uriBuilder = new UriBuilder(this.serverURL);
			UriBuilder uriBuilder2 = uriBuilder;
			uriBuilder2.Path += relativeUrl;
			uriBuilder.Query = this.GetQuery(parameters);
			IHttpWebRequest httpWebRequest = this.HttpWebRequestFactory.Create(uriBuilder.Uri);
			httpWebRequest.Method = HttpWebRequestMethod.GET;
			httpWebRequest.KeepAlive = true;
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			SolrCacheEntity solrCacheEntity = this.Cache[uriBuilder.Uri.ToString()];
			if (solrCacheEntity != null)
			{
				httpWebRequest.Headers.Add(HttpRequestHeader.IfNoneMatch, solrCacheEntity.ETag);
			}
			if (this.Timeout > 0)
			{
				httpWebRequest.ReadWriteTimeout = this.Timeout;
				httpWebRequest.Timeout = this.Timeout;
			}
			string data;
			try
			{
				SolrConnection.SolrResponse response = this.GetResponse(httpWebRequest);
				if (response.ETag != null)
				{
					this.Cache.Add(new SolrCacheEntity(uriBuilder.Uri.ToString(), response.ETag, response.Data));
				}
				data = response.Data;
			}
			catch (WebException ex)
			{
				if (ex.Response != null)
				{
					using (ex.Response)
					{
						HttpWebResponseAdapter httpWebResponseAdapter = new HttpWebResponseAdapter(ex.Response);
						if (httpWebResponseAdapter.StatusCode == HttpStatusCode.NotModified)
						{
							return solrCacheEntity.Data;
						}
						using (Stream responseStream = ex.Response.GetResponseStream())
						{
							using (StreamReader streamReader = new StreamReader(responseStream))
							{
								throw new SolrConnectionException(streamReader.ReadToEnd(), ex, uriBuilder.Uri.ToString());
							}
						}
					}
				}
				throw new SolrConnectionException(ex, uriBuilder.Uri.ToString());
			}
			return data;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0001F078 File Offset: 0x0001D278
		public string GetString(string query)
		{
			Uri url = new Uri(query);
			IHttpWebRequest httpWebRequest = this.HttpWebRequestFactory.Create(url);
			httpWebRequest.Method = HttpWebRequestMethod.GET;
			httpWebRequest.KeepAlive = true;
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			SolrCacheEntity solrCacheEntity = this.Cache[query.ToString()];
			if (solrCacheEntity != null)
			{
				httpWebRequest.Headers.Add(HttpRequestHeader.IfNoneMatch, solrCacheEntity.ETag);
			}
			if (this.Timeout > 0)
			{
				httpWebRequest.ReadWriteTimeout = this.Timeout;
				httpWebRequest.Timeout = this.Timeout;
			}
			string data;
			try
			{
				SolrConnection.SolrResponse response = this.GetResponse(httpWebRequest);
				if (response.ETag != null)
				{
					this.Cache.Add(new SolrCacheEntity(query.ToString(), response.ETag, response.Data));
				}
				data = response.Data;
			}
			catch (WebException ex)
			{
				if (ex.Response != null)
				{
					using (ex.Response)
					{
						HttpWebResponseAdapter httpWebResponseAdapter = new HttpWebResponseAdapter(ex.Response);
						if (httpWebResponseAdapter.StatusCode == HttpStatusCode.NotModified)
						{
							return solrCacheEntity.Data;
						}
						using (Stream responseStream = ex.Response.GetResponseStream())
						{
							using (StreamReader streamReader = new StreamReader(responseStream))
							{
								throw new SolrConnectionException(streamReader.ReadToEnd(), ex, query.ToString());
							}
						}
					}
				}
				throw new SolrConnectionException(ex, query.ToString());
			}
			return data;
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		private string GetQuery(IEnumerable<KeyValuePair<string, string>> parameters)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			if (parameters != null)
			{
				list.AddRange(parameters);
			}
			list.Add(KV.Create<string, string>("version", this.version));
			return string.Join("&", (from kv in list
			select KV.Create<string, string>(HttpUtility.UrlEncode(kv.Key), HttpUtility.UrlEncode(kv.Value)) into kv
			select string.Format("{0}={1}", kv.Key, kv.Value)).ToArray<string>());
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0001F358 File Offset: 0x0001D558
		private SolrConnection.SolrResponse GetResponse(IHttpWebRequest request)
		{
			SolrConnection.SolrResponse result;
			using (IHttpWebResponse response = request.GetResponse())
			{
				string eTag = response.Headers[HttpResponseHeader.ETag];
				string text = response.Headers[HttpResponseHeader.CacheControl];
				if (text != null && text.Contains("no-cache"))
				{
					eTag = null;
				}
				result = new SolrConnection.SolrResponse(eTag, this.ReadResponseToString(response));
			}
			return result;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001F3DC File Offset: 0x0001D5DC
		private string ReadResponseToString(IHttpWebResponse response)
		{
			string result;
			using (Stream responseStream = response.GetResponseStream())
			{
				using (StreamReader streamReader = new StreamReader(responseStream, this.TryGetEncoding(response)))
				{
					result = streamReader.ReadToEnd();
				}
			}
			return result;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001F448 File Offset: 0x0001D648
		private Encoding TryGetEncoding(IHttpWebResponse response)
		{
			Encoding result;
			try
			{
				result = Encoding.GetEncoding(response.CharacterSet);
			}
			catch
			{
				result = Encoding.UTF8;
			}
			return result;
		}

		// Token: 0x0400029F RID: 671
		private string serverURL;

		// Token: 0x040002A0 RID: 672
		private string version = "2.2";

		// Token: 0x02000147 RID: 327
		private struct SolrResponse
		{
			// Token: 0x1700019A RID: 410
			// (get) Token: 0x06000749 RID: 1865 RVA: 0x0001F484 File Offset: 0x0001D684
			// (set) Token: 0x0600074A RID: 1866 RVA: 0x0001F49B File Offset: 0x0001D69B
			public string ETag { get; private set; }

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x0600074B RID: 1867 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
			// (set) Token: 0x0600074C RID: 1868 RVA: 0x0001F4BB File Offset: 0x0001D6BB
			public string Data { get; private set; }

			// Token: 0x0600074D RID: 1869 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
			public SolrResponse(string eTag, string data)
			{
				this = default(SolrConnection.SolrResponse);
				this.ETag = eTag;
				this.Data = data;
			}
		}
	}
}
