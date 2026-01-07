using System;

namespace RestSharp.Serializers
{
	// Token: 0x0200004D RID: 77
	public class JsonSerializer : ISerializer
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x0000D03F File Offset: 0x0000B23F
		public JsonSerializer()
		{
			this.ContentType = "application/json";
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0000D052 File Offset: 0x0000B252
		public string Serialize(object obj)
		{
			return SimpleJson.SerializeObject(obj);
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000D05A File Offset: 0x0000B25A
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0000D062 File Offset: 0x0000B262
		public string DateFormat { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000D06B File Offset: 0x0000B26B
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0000D073 File Offset: 0x0000B273
		public string RootElement { get; set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0000D07C File Offset: 0x0000B27C
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0000D084 File Offset: 0x0000B284
		public string Namespace { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0000D08D File Offset: 0x0000B28D
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0000D095 File Offset: 0x0000B295
		public string ContentType { get; set; }
	}
}
