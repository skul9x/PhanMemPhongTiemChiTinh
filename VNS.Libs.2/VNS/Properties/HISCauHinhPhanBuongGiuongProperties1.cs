using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000012 RID: 18
	public class HISCauHinhPhanBuongGiuongProperties1
	{
		// Token: 0x0600013F RID: 319 RVA: 0x0000480C File Offset: 0x00002A0C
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000487C File Offset: 0x00002A7C
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00004893 File Offset: 0x00002A93
		[DisplayName("Chỉ hiển thị theo khoa người đăng nhập")]
		[ReadOnly(false)]
		[Description("Cho phép hiển thị theo khoa đấy")]
		[Browsable(true)]
		[Category("Cấu Hình phần buồng giường ")]
		public bool IsHienthiKhoaNguoiDung { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000489C File Offset: 0x00002A9C
		// (set) Token: 0x06000143 RID: 323 RVA: 0x000048B3 File Offset: 0x00002AB3
		[DisplayName("Bắt buộc phải chọn phòng khi chuyển khoa")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Bắt buộc phải chọn phòng khi chuyển khoa")]
		[Category("Cấu Hình chuyển khoa ")]
		public bool ChonPhongBenh { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000048BC File Offset: 0x00002ABC
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000048D3 File Offset: 0x00002AD3
		[ReadOnly(false)]
		[DisplayName("Bắt buộc chọn giường lúc chuyển khoa")]
		[Description("bắt buộc phải chọn giường luôn lúc chuyển khoa")]
		[Browsable(true)]
		[Category("Cấu Hình chuyển khoa ")]
		public bool ChonGiuongBenh { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000048DC File Offset: 0x00002ADC
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000048F3 File Offset: 0x00002AF3
		[Description("Lọc thông tin theo khoa")]
		[Category("Cấu Hình phiếu điều trị ")]
		[DisplayName("Lọc thông tin theo khoa")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool IsLocTheoKhoa { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000048FC File Offset: 0x00002AFC
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00004913 File Offset: 0x00002B13
		[Category("Cấu Hình phiếu điều trị ")]
		[DisplayName("Tổng hợp phiếu điều trị")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tổng hợp phiếu điều trị")]
		public bool IsTongHopPhieuDieuTri { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000491C File Offset: 0x00002B1C
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00004933 File Offset: 0x00002B33
		[Browsable(true)]
		[Description("Lọc thông tin phiếu điều trị đã in ")]
		[DisplayName("Lọc thông tin phiếu điều trị  đã in ")]
		[Category("Cấu Hình phiếu điều trị ")]
		[ReadOnly(false)]
		public bool IsLocPhieuDaIn { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000493C File Offset: 0x00002B3C
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00004953 File Offset: 0x00002B53
		[Browsable(true)]
		[DisplayName("Lọc thông tin lịch sử bệnh án theo khoa ")]
		[ReadOnly(false)]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Lọc thông tin lịch sử bệnh án theo khoa ")]
		public bool IsLocLichSuTheoKhoa { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000495C File Offset: 0x00002B5C
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00004973 File Offset: 0x00002B73
		[Description("Trong gói phụ thu =0 ")]
		[DisplayName("Trong gói phụ thu sẽ nhận giá trị =0")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình phiếu điều trị ")]
		public bool IsPhuThuTrongGoi { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000497C File Offset: 0x00002B7C
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00004993 File Offset: 0x00002B93
		[ReadOnly(false)]
		[Description("Xem phiếu điều trị trong tất cả các ngày=true. Xem của ngày hiện tại=False")]
		[DisplayName("Xem tất cả")]
		[Category("Cấu Hình phiếu điều trị ")]
		[Browsable(true)]
		public bool XemTatca { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000152 RID: 338 RVA: 0x0000499C File Offset: 0x00002B9C
		// (set) Token: 0x06000153 RID: 339 RVA: 0x000049B3 File Offset: 0x00002BB3
		[Browsable(true)]
		[DisplayName("Thời gian vào giường tính 1 ngày")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển giường ")]
		[Description("Chuyển giường trong thời gian nào thì tính 1 ngày, mặc định 5 tiếng")]
		public int GioiGianTinhTrongNgay { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000049BC File Offset: 0x00002BBC
		// (set) Token: 0x06000155 RID: 341 RVA: 0x000049D3 File Offset: 0x00002BD3
		[ReadOnly(false)]
		[DisplayName("Tự động sắp xếp trống giường lên đầu")]
		[Description("Tự động sắp xếp giường trống lên đầu")]
		[Browsable(true)]
		[Category("Cấu Hình chuyển giường ")]
		public bool IsTrongGiuongLenDau { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000156 RID: 342 RVA: 0x000049DC File Offset: 0x00002BDC
		// (set) Token: 0x06000157 RID: 343 RVA: 0x000049F3 File Offset: 0x00002BF3
		[Category("Cấu Hình chuyển phòng ")]
		[DisplayName("Tự động sắp xếp trống phòng lên đầu")]
		[ReadOnly(false)]
		[Description("Tự động sắp xếp phòng trống lên đầu")]
		[Browsable(true)]
		public bool IsTrongPhongLenDau { get; set; }
	}
}
