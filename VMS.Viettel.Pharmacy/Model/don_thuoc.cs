using System;
using System.Collections.Generic;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x0200000B RID: 11
	public class don_thuoc
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000251C File Offset: 0x0000071C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002533 File Offset: 0x00000733
		public string ma_don_thuoc_co_so_kcb { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000253C File Offset: 0x0000073C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002553 File Offset: 0x00000753
		public thong_tin_don_vi ObjthongTinDonVi { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000255C File Offset: 0x0000075C
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002573 File Offset: 0x00000773
		public thong_tin_benh_nhan ObjThongTinBenhNhan { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000257C File Offset: 0x0000077C
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002593 File Offset: 0x00000793
		public thong_tin_benh ObjThongTinBenh { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000259C File Offset: 0x0000079C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000025B3 File Offset: 0x000007B3
		public List<thong_tin_don_thuoc> ObjThongTinDonThuoc { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000025D3 File Offset: 0x000007D3
		public string ngay_ke_don { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000025DC File Offset: 0x000007DC
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000025F3 File Offset: 0x000007F3
		public string mess { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002613 File Offset: 0x00000813
		public string ma_don_thuoc_quoc_gia { get; set; }
	}
}
