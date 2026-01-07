using System;

namespace RestSharp.Deserializers
{
	// Token: 0x0200001D RID: 29
	public interface IDeserializer
	{
		// Token: 0x06000111 RID: 273
		T Deserialize<T>(IRestResponse response);

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000112 RID: 274
		// (set) Token: 0x06000113 RID: 275
		string RootElement { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000114 RID: 276
		// (set) Token: 0x06000115 RID: 277
		string Namespace { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000116 RID: 278
		// (set) Token: 0x06000117 RID: 279
		string DateFormat { get; set; }
	}
}
