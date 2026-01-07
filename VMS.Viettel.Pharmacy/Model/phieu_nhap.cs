using System;
using System.Collections.Generic;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x0200000F RID: 15
	public class phieu_nhap
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000029DC File Offset: 0x00000BDC
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000029F3 File Offset: 0x00000BF3
		public string ma_phieu { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000029FC File Offset: 0x00000BFC
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002A13 File Offset: 0x00000C13
		public string ma_co_so { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002A1C File Offset: 0x00000C1C
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A33 File Offset: 0x00000C33
		public string ngay_nhap { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002A3C File Offset: 0x00000C3C
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A53 File Offset: 0x00000C53
		public int loai_phieu_nhap { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A5C File Offset: 0x00000C5C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002A73 File Offset: 0x00000C73
		public string ghi_chu { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002A7C File Offset: 0x00000C7C
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002A93 File Offset: 0x00000C93
		public string ten_co_so_cung_cap { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002A9C File Offset: 0x00000C9C
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002AB3 File Offset: 0x00000CB3
		public List<chi_tiet> ObjChiTiet { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002ABC File Offset: 0x00000CBC
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002AD3 File Offset: 0x00000CD3
		public string mess { get; set; }
	}
}
