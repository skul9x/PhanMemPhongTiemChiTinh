using System;

namespace RestSharp
{
	// Token: 0x02000040 RID: 64
	public interface IRestResponse<T> : IRestResponse
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000364 RID: 868
		// (set) Token: 0x06000365 RID: 869
		T Data { get; set; }
	}
}
