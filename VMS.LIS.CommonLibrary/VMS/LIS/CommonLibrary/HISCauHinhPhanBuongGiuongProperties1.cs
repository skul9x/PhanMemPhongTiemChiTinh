using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000070 RID: 112
	public class HISCauHinhPhanBuongGiuongProperties1
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x000219B0 File Offset: 0x0001FBB0
		public HISCauHinhPhanBuongGiuongProperties1()
		{
			this.ChonPhongBenh = false;
			this.ChonGiuongBenh = false;
			this.IsLocTheoKhoa = true;
			this.IsHienthiKhoaNguoiDung = false;
			this.XemTatca = false;
			this.GioiGianTinhTrongNgay = 5;
			this.IsTrongGiuongLenDau = true;
			this.IsTrongPhongLenDau = true;
			this.IsLocPhieuDaIn = false;
			this.IsLocLichSuTheoKhoa = false;
			this.IsTongHopPhieuDieuTri = false;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00021A20 File Offset: 0x0001FC20
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x00021A37 File Offset: 0x0001FC37
		[DisplayName("Chỉ hiển thị theo khoa người đăng nhập")]
		[ReadOnly(false)]
		[Description("Cho phép hiển thị theo khoa đấy")]
		[Browsable(true)]
		[Category("Cấu Hình phần buồng giường ")]
		public bool IsHienthiKhoaNguoiDung { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00021A40 File Offset: 0x0001FC40
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x00021A57 File Offset: 0x0001FC57
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển khoa ")]
		[Description("Bắt buộc phải chọn phòng khi chuyển khoa")]
		[DisplayName("Bắt buộc phải chọn phòng khi chuyển khoa")]
		public bool ChonPhongBenh { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00021A60 File Offset: 0x0001FC60
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00021A77 File Offset: 0x0001FC77
		[Description("bắt buộc phải chọn giường luôn lúc chuyển khoa")]
		[Category("Cấu Hình chuyển khoa ")]
		[DisplayName("Bắt buộc chọn giường lúc chuyển khoa")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool ChonGiuongBenh { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00021A80 File Offset: 0x0001FC80
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00021A97 File Offset: 0x0001FC97
		[Description("Lọc thông tin theo khoa")]
		[Browsable(true)]
		[Category("Cấu Hình phiếu điều trị ")]
		[ReadOnly(false)]
		[DisplayName("Lọc thông tin theo khoa")]
		public bool IsLocTheoKhoa { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00021AA0 File Offset: 0x0001FCA0
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00021AB7 File Offset: 0x0001FCB7
		[DisplayName("Tổng hợp phiếu điều trị")]
		[ReadOnly(false)]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Tổng hợp phiếu điều trị")]
		[Browsable(true)]
		public bool IsTongHopPhieuDieuTri { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00021AC0 File Offset: 0x0001FCC0
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00021AD7 File Offset: 0x0001FCD7
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Lọc thông tin phiếu điều trị đã in ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Lọc thông tin phiếu điều trị  đã in ")]
		public bool IsLocPhieuDaIn { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00021AE0 File Offset: 0x0001FCE0
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00021AF7 File Offset: 0x0001FCF7
		[Browsable(true)]
		[DisplayName("Lọc thông tin lịch sử bệnh án theo khoa ")]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Lọc thông tin lịch sử bệnh án theo khoa ")]
		[ReadOnly(false)]
		public bool IsLocLichSuTheoKhoa { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00021B00 File Offset: 0x0001FD00
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00021B17 File Offset: 0x0001FD17
		[DisplayName("Trong gói phụ thu sẽ nhận giá trị =0")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Trong gói phụ thu =0 ")]
		public bool IsPhuThuTrongGoi { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00021B20 File Offset: 0x0001FD20
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00021B37 File Offset: 0x0001FD37
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Xem phiếu điều trị trong tất cả các ngày=true. Xem của ngày hiện tại=False")]
		[DisplayName("Xem tất cả")]
		[Category("Cấu Hình phiếu điều trị ")]
		public bool XemTatca { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00021B40 File Offset: 0x0001FD40
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00021B57 File Offset: 0x0001FD57
		[Description("Chuyển giường trong thời gian nào thì tính 1 ngày, mặc định 5 tiếng")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển giường ")]
		[DisplayName("Thời gian vào giường tính 1 ngày")]
		[Browsable(true)]
		public int GioiGianTinhTrongNgay { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00021B60 File Offset: 0x0001FD60
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00021B77 File Offset: 0x0001FD77
		[Category("Cấu Hình chuyển giường ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tự động sắp xếp giường trống lên đầu")]
		[DisplayName("Tự động sắp xếp trống giường lên đầu")]
		public bool IsTrongGiuongLenDau { get; set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00021B80 File Offset: 0x0001FD80
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00021B97 File Offset: 0x0001FD97
		[Description("Tự động sắp xếp phòng trống lên đầu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển phòng ")]
		[DisplayName("Tự động sắp xếp trống phòng lên đầu")]
		public bool IsTrongPhongLenDau { get; set; }
	}
}
