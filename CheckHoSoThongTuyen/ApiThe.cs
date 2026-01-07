using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x0200000C RID: 12
	[DataContract]
	public class ApiThe
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000037AC File Offset: 0x000019AC
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000037C3 File Offset: 0x000019C3
		[DataMember]
		public string ma_the { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000037CC File Offset: 0x000019CC
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000037E3 File Offset: 0x000019E3
		[DataMember]
		public string ho_ten { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000037EC File Offset: 0x000019EC
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00003803 File Offset: 0x00001A03
		[DataMember]
		public string ngay_sinh { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000380C File Offset: 0x00001A0C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003823 File Offset: 0x00001A23
		[DataMember]
		public short gioi_tinh { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000382C File Offset: 0x00001A2C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003843 File Offset: 0x00001A43
		[DataMember]
		public string maCSKCB { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000384C File Offset: 0x00001A4C
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00003863 File Offset: 0x00001A63
		[DataMember]
		public string ngay_bd { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003883 File Offset: 0x00001A83
		[DataMember]
		public string ngay_kt { get; set; }
	}
}
