using System;

namespace RestSharp.Serializers
{
	// Token: 0x0200004A RID: 74
	public interface ISerializer
	{
		// Token: 0x0600048A RID: 1162
		string Serialize(object obj);

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600048B RID: 1163
		// (set) Token: 0x0600048C RID: 1164
		string RootElement { get; set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600048D RID: 1165
		// (set) Token: 0x0600048E RID: 1166
		string Namespace { get; set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600048F RID: 1167
		// (set) Token: 0x06000490 RID: 1168
		string DateFormat { get; set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000491 RID: 1169
		// (set) Token: 0x06000492 RID: 1170
		string ContentType { get; set; }
	}
}
