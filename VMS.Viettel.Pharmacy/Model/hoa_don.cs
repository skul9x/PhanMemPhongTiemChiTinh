using System;
using System.Collections.Generic;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x0200000D RID: 13
	public class hoa_don
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000278C File Offset: 0x0000098C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000027A3 File Offset: 0x000009A3
		public string ma_hoa_don { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000027AC File Offset: 0x000009AC
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000027C3 File Offset: 0x000009C3
		public string ma_co_so { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000027CC File Offset: 0x000009CC
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000027E3 File Offset: 0x000009E3
		public string ma_don_thuoc_quoc_gia { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000027EC File Offset: 0x000009EC
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002803 File Offset: 0x00000A03
		public string ngay_ban { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000280C File Offset: 0x00000A0C
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002823 File Offset: 0x00000A23
		public string ho_ten_nguoi_ban { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000282C File Offset: 0x00000A2C
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002843 File Offset: 0x00000A43
		public string ho_ten_khach_hang { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000284C File Offset: 0x00000A4C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002863 File Offset: 0x00000A63
		public List<hoa_don_chi_tiet> ObjhHoaDonChiTiet { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000286C File Offset: 0x00000A6C
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002883 File Offset: 0x00000A83
		public string mess { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000288C File Offset: 0x00000A8C
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000028A3 File Offset: 0x00000AA3
		public string ma_hoa_don_quocgia { get; set; }
	}
}
