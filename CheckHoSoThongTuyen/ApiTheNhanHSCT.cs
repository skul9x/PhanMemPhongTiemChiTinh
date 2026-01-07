using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000012 RID: 18
	[DataContract]
	public class ApiTheNhanHSCT
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00003CDC File Offset: 0x00001EDC
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00003CF3 File Offset: 0x00001EF3
		[DataMember]
		public string ma_the { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003CFC File Offset: 0x00001EFC
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00003D13 File Offset: 0x00001F13
		[DataMember]
		public string ho_ten { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003D1C File Offset: 0x00001F1C
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00003D33 File Offset: 0x00001F33
		[DataMember]
		public string ngay_sinh { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003D3C File Offset: 0x00001F3C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00003D53 File Offset: 0x00001F53
		[DataMember]
		public short gioi_tinh { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003D5C File Offset: 0x00001F5C
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00003D73 File Offset: 0x00001F73
		[DataMember]
		public string cskcb_di { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003D7C File Offset: 0x00001F7C
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00003D93 File Offset: 0x00001F93
		[DataMember]
		public string cskcb_den { get; set; }
	}
}
