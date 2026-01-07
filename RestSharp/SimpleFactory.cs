using System;

namespace RestSharp
{
	// Token: 0x0200003C RID: 60
	public class SimpleFactory<T> : IHttpFactory where T : IHttp, new()
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0000A650 File Offset: 0x00008850
		public IHttp Create()
		{
			return (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
		}
	}
}
