using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x0200000F RID: 15
	[DataContract]
	public class ApiContent
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003AC4 File Offset: 0x00001CC4
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003ADB File Offset: 0x00001CDB
		public string token { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003AE4 File Offset: 0x00001CE4
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003AFB File Offset: 0x00001CFB
		public string username { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003B04 File Offset: 0x00001D04
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003B1B File Offset: 0x00001D1B
		public string password { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003B24 File Offset: 0x00001D24
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003B3B File Offset: 0x00001D3B
		public short loaiHoSo { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003B44 File Offset: 0x00001D44
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003B5B File Offset: 0x00001D5B
		public string maTinh { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003B64 File Offset: 0x00001D64
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003B7B File Offset: 0x00001D7B
		public string maCSKCB { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003B84 File Offset: 0x00001D84
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003B9B File Offset: 0x00001D9B
		public byte[] fileHS { get; set; }
	}
}
