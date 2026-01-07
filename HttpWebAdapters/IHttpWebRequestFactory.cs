using System;

namespace HttpWebAdapters
{
	// Token: 0x02000002 RID: 2
	public interface IHttpWebRequestFactory
	{
		// Token: 0x06000001 RID: 1
		IHttpWebRequest Create(Uri url);
	}
}
