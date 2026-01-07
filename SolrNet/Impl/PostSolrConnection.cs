using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using SolrNet.Exceptions;
using SolrNet.Utils;

namespace SolrNet.Impl
{
	// Token: 0x02000080 RID: 128
	public class PostSolrConnection : ISolrConnection
	{
		// Token: 0x060002DE RID: 734 RVA: 0x00008529 File Offset: 0x00006729
		public PostSolrConnection(ISolrConnection conn, string serverUrl)
		{
			this.conn = conn;
			this.serverUrl = serverUrl;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00008544 File Offset: 0x00006744
		public string Post(string relativeUrl, string s)
		{
			return this.conn.Post(relativeUrl, s);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00008598 File Offset: 0x00006798
		public string Get(string relativeUrl, IEnumerable<KeyValuePair<string, string>> parameters)
		{
			UriBuilder uriBuilder = new UriBuilder(this.serverUrl);
			UriBuilder uriBuilder2 = uriBuilder;
			uriBuilder2.Path += relativeUrl;
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uriBuilder.Uri);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			string text = string.Join("&", (from kv in parameters
			select string.Format("{0}={1}", HttpUtility.UrlEncode(kv.Key), HttpUtility.UrlEncode(kv.Value))).ToArray<string>());
			httpWebRequest.ContentLength = (long)Encoding.UTF8.GetByteCount(text);
			httpWebRequest.ProtocolVersion = HttpVersion.Version11;
			httpWebRequest.KeepAlive = true;
			string result;
			try
			{
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					using (StreamWriter streamWriter = new StreamWriter(requestStream))
					{
						streamWriter.Write(text);
					}
				}
				using (WebResponse response = httpWebRequest.GetResponse())
				{
					using (Stream responseStream = response.GetResponseStream())
					{
						using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8, true))
						{
							result = streamReader.ReadToEnd();
						}
					}
				}
			}
			catch (WebException innerException)
			{
				throw new SolrConnectionException(innerException);
			}
			return result;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00008750 File Offset: 0x00006950
		public string GetString(string query)
		{
			return "";
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00008768 File Offset: 0x00006968
		public string PostStream(string relativeUrl, string contentType, Stream content, IEnumerable<KeyValuePair<string, string>> getParameters)
		{
			return this.conn.PostStream(relativeUrl, contentType, content, getParameters);
		}

		// Token: 0x0400012B RID: 299
		private readonly ISolrConnection conn;

		// Token: 0x0400012C RID: 300
		private readonly string serverUrl;
	}
}
