using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x0200000E RID: 14
	[DataContract]
	public class ApiTheBHYT
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000039DC File Offset: 0x00001BDC
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000039F3 File Offset: 0x00001BF3
		[DataMember]
		public string maThe { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000039FC File Offset: 0x00001BFC
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003A13 File Offset: 0x00001C13
		[DataMember]
		public string hoTen { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003A1C File Offset: 0x00001C1C
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003A33 File Offset: 0x00001C33
		[DataMember]
		public string ngaySinh { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003A3C File Offset: 0x00001C3C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003A53 File Offset: 0x00001C53
		[DataMember]
		public short gioiTinh { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003A5C File Offset: 0x00001C5C
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003A73 File Offset: 0x00001C73
		[DataMember]
		public string maCSKCB { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003A7C File Offset: 0x00001C7C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003A93 File Offset: 0x00001C93
		[DataMember]
		public string ngayBD { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003A9C File Offset: 0x00001C9C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003AB3 File Offset: 0x00001CB3
		[DataMember]
		public string ngayKT { get; set; }
	}
}
