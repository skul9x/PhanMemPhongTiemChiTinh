using System;
using System.Collections.Generic;
using System.IO;

namespace SolrNet
{
	// Token: 0x0200007F RID: 127
	public interface ISolrConnection
	{
		// Token: 0x060002DA RID: 730
		string Post(string relativeUrl, string s);

		// Token: 0x060002DB RID: 731
		string PostStream(string relativeUrl, string contentType, Stream content, IEnumerable<KeyValuePair<string, string>> getParameters);

		// Token: 0x060002DC RID: 732
		string Get(string relativeUrl, IEnumerable<KeyValuePair<string, string>> parameters);

		// Token: 0x060002DD RID: 733
		string GetString(string query);
	}
}
