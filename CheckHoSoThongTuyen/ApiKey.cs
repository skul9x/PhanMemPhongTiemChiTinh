using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000007 RID: 7
	public class ApiKey
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000035E4 File Offset: 0x000017E4
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000035FB File Offset: 0x000017FB
		[DataMember]
		public string access_token { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00003604 File Offset: 0x00001804
		// (set) Token: 0x0600001C RID: 28 RVA: 0x0000361B File Offset: 0x0000181B
		[DataMember]
		public string id_token { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00003624 File Offset: 0x00001824
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000363B File Offset: 0x0000183B
		[DataMember]
		public string token_type { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00003644 File Offset: 0x00001844
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000365B File Offset: 0x0000185B
		[DataMember]
		public string username { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00003664 File Offset: 0x00001864
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000367B File Offset: 0x0000187B
		[DataMember]
		public DateTime expires_in { get; set; }
	}
}
