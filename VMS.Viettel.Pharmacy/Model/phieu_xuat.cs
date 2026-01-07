using System;
using System.Collections.Generic;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x02000010 RID: 16
	public class phieu_xuat
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002AE4 File Offset: 0x00000CE4
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002AFB File Offset: 0x00000CFB
		public string ma_phieu { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00002B04 File Offset: 0x00000D04
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00002B1B File Offset: 0x00000D1B
		public string ma_co_50 { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002B24 File Offset: 0x00000D24
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002B3B File Offset: 0x00000D3B
		public string ngay_xuat { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002B44 File Offset: 0x00000D44
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002B5B File Offset: 0x00000D5B
		public int loai_phieu_xuat { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002B64 File Offset: 0x00000D64
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002B7B File Offset: 0x00000D7B
		public string ghi_chu { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002B84 File Offset: 0x00000D84
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002B9B File Offset: 0x00000D9B
		public string ten_co_so_nhan { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002BA4 File Offset: 0x00000DA4
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002BBB File Offset: 0x00000DBB
		public List<chi_tiet> ObjChiTiet { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002BC4 File Offset: 0x00000DC4
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002BDB File Offset: 0x00000DDB
		public string mess { get; set; }
	}
}
