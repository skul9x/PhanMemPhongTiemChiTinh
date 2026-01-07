using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200006E RID: 110
	public class HISBaoCaoProperties1
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x00021778 File Offset: 0x0001F978
		public HISBaoCaoProperties1()
		{
			this.BaoCao79A = true;
			this.BaoCao80A = true;
			this.BaoCao25A = true;
			this.BaoCao80A_TH = true;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x000217A4 File Offset: 0x0001F9A4
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x000217BB File Offset: 0x0001F9BB
		[DisplayName("Xuất Excel báo cáo 79A")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Báo Cáo 79A ")]
		[Description("Lấy xuất File Excel của báo cáo 79A")]
		public bool BaoCao79A { get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x000217C4 File Offset: 0x0001F9C4
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x000217DB File Offset: 0x0001F9DB
		[DisplayName("Xuất Excel báo cáo 80A")]
		[ReadOnly(false)]
		[Category("Cấu Hình Báo Cáo 80A ")]
		[Browsable(true)]
		[Description("Lấy xuất File Excel của báo cáo 80A")]
		public bool BaoCao80A { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x000217E4 File Offset: 0x0001F9E4
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x000217FB File Offset: 0x0001F9FB
		[Browsable(true)]
		[Category("Cấu Hình Báo Cáo 80A ")]
		[Description("Lấy xuất File Excel của báo cáo 80A tổng hợp")]
		[DisplayName("Xuất Excel báo cáo 80A tổng hợp")]
		[ReadOnly(false)]
		public bool BaoCao80A_TH { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00021804 File Offset: 0x0001FA04
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x0002181B File Offset: 0x0001FA1B
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Lấy xuất File Excel của báo cáo 25A")]
		[DisplayName("Xuất Excel báo cáo 25A")]
		[Category("Cấu Hình Báo Cáo 25A ")]
		public bool BaoCao25A { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00021824 File Offset: 0x0001FA24
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0002183B File Offset: 0x0001FA3B
		[ReadOnly(false)]
		[Category("Cấu Hình Báo thống kê ký quĩ ")]
		[Description("đường dẫn báo cáo ký quĩ")]
		[DisplayName("Đường dẫn báo cáo chi tiết ")]
		[Browsable(true)]
		public string PathKyQuiChiTiet { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00021844 File Offset: 0x0001FA44
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0002185B File Offset: 0x0001FA5B
		[Category("Cấu Hình Báo thống kê ký quĩ ")]
		[DisplayName("Đường dẫn báo cáo tổng hợp ")]
		[ReadOnly(false)]
		[Description("đường dẫn báo cáo ký quĩ")]
		[Browsable(true)]
		public string PathKyQuiTongHop { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00021864 File Offset: 0x0001FA64
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0002187B File Offset: 0x0001FA7B
		[Category("Cấu Hình Báo thống kê hoàn ký quĩ ")]
		[Description("đường dẫn báo cáo hoàn ký quĩ")]
		[DisplayName("Đường dẫn báo cáo hoàn ký quĩ chi tiết ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string PathHoanKyQuiChiTiet { get; set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00021884 File Offset: 0x0001FA84
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0002189B File Offset: 0x0001FA9B
		[Browsable(true)]
		[DisplayName("Đường dẫn báo cáo tổng hợp hoàn ký quĩ ")]
		[ReadOnly(false)]
		[Category("Cấu Hình Báo thống kê hoàn ký quĩ ")]
		[Description("đường dẫn báo cáo hoàn  ký quĩ")]
		public string PathHoanKyQuiTongHop { get; set; }
	}
}
