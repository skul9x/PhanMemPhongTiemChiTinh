using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl
{
	// Token: 0x020000CB RID: 203
	public interface ISolrDocumentResponseParser<T>
	{
		// Token: 0x0600042C RID: 1068
		IList<T> ParseResults(XElement parentNode);
	}
}
