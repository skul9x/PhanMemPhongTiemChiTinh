using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000078 RID: 120
	public class HISCauHinhPhanBuongGiuongProperties1
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x0001D644 File Offset: 0x0001B844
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0001D6B4 File Offset: 0x0001B8B4
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0001D6CB File Offset: 0x0001B8CB
		[Category("Cấu Hình phần buồng giường ")]
		[Description("Cho phép hiển thị theo khoa đấy")]
		[DisplayName("Chỉ hiển thị theo khoa người đăng nhập")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool IsHienthiKhoaNguoiDung { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0001D6EB File Offset: 0x0001B8EB
		[Browsable(true)]
		[Description("Bắt buộc phải chọn phòng khi chuyển khoa")]
		[DisplayName("Bắt buộc phải chọn phòng khi chuyển khoa")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển khoa ")]
		public bool ChonPhongBenh { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0001D6F4 File Offset: 0x0001B8F4
		// (set) Token: 0x060003CC RID: 972 RVA: 0x0001D70B File Offset: 0x0001B90B
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("bắt buộc phải chọn giường luôn lúc chuyển khoa")]
		[DisplayName("Bắt buộc chọn giường lúc chuyển khoa")]
		[Category("Cấu Hình chuyển khoa ")]
		public bool ChonGiuongBenh { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0001D714 File Offset: 0x0001B914
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0001D72B File Offset: 0x0001B92B
		[Category("Cấu Hình phiếu điều trị ")]
		[Browsable(true)]
		[Description("Lọc thông tin theo khoa")]
		[DisplayName("Lọc thông tin theo khoa")]
		[ReadOnly(false)]
		public bool IsLocTheoKhoa { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0001D734 File Offset: 0x0001B934
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x0001D74B File Offset: 0x0001B94B
		[Browsable(true)]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Tổng hợp phiếu điều trị")]
		[DisplayName("Tổng hợp phiếu điều trị")]
		[ReadOnly(false)]
		public bool IsTongHopPhieuDieuTri { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0001D754 File Offset: 0x0001B954
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x0001D76B File Offset: 0x0001B96B
		[ReadOnly(false)]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Lọc thông tin phiếu điều trị đã in ")]
		[DisplayName("Lọc thông tin phiếu điều trị  đã in ")]
		[Browsable(true)]
		public bool IsLocPhieuDaIn { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0001D774 File Offset: 0x0001B974
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x0001D78B File Offset: 0x0001B98B
		[Category("Cấu Hình phiếu điều trị ")]
		[Browsable(true)]
		[DisplayName("Lọc thông tin lịch sử bệnh án theo khoa ")]
		[Description("Lọc thông tin lịch sử bệnh án theo khoa ")]
		[ReadOnly(false)]
		public bool IsLocLichSuTheoKhoa { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0001D794 File Offset: 0x0001B994
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0001D7AB File Offset: 0x0001B9AB
		[DisplayName("Trong gói phụ thu sẽ nhận giá trị =0")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình phiếu điều trị ")]
		[Description("Trong gói phụ thu =0 ")]
		public bool IsPhuThuTrongGoi { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0001D7B4 File Offset: 0x0001B9B4
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x0001D7CB File Offset: 0x0001B9CB
		[Category("Cấu Hình phiếu điều trị ")]
		[Browsable(true)]
		[Description("Xem phiếu điều trị trong tất cả các ngày=true. Xem của ngày hiện tại=False")]
		[DisplayName("Xem tất cả")]
		[ReadOnly(false)]
		public bool XemTatca { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0001D7D4 File Offset: 0x0001B9D4
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0001D7EB File Offset: 0x0001B9EB
		[Description("Chuyển giường trong thời gian nào thì tính 1 ngày, mặc định 5 tiếng")]
		[Category("Cấu Hình chuyển giường ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Thời gian vào giường tính 1 ngày")]
		public int GioiGianTinhTrongNgay { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
		// (set) Token: 0x060003DC RID: 988 RVA: 0x0001D80B File Offset: 0x0001BA0B
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển giường ")]
		[Description("Tự động sắp xếp giường trống lên đầu")]
		[DisplayName("Tự động sắp xếp trống giường lên đầu")]
		public bool IsTrongGiuongLenDau { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0001D814 File Offset: 0x0001BA14
		// (set) Token: 0x060003DE RID: 990 RVA: 0x0001D82B File Offset: 0x0001BA2B
		[Description("Tự động sắp xếp phòng trống lên đầu")]
		[Browsable(true)]
		[DisplayName("Tự động sắp xếp trống phòng lên đầu")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển phòng ")]
		public bool IsTrongPhongLenDau { get; set; }
	}
}
