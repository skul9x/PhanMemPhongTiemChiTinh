using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000087 RID: 135
	public class NhapkhoProperties
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0001F160 File Offset: 0x0001D360
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001F177 File Offset: 0x0001D377
		[Browsable(true)]
		[DisplayName("Cho phép nhập thặng dư")]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Cấu hình cho phép nhập thặng dư hay không?")]
		public bool CoThangDu { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001F180 File Offset: 0x0001D380
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x0001F197 File Offset: 0x0001D397
		[Browsable(true)]
		[DisplayName("Cho phép thêm mới liên tục")]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Thêm mới phiếu ngay sau khi lưu xong?")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0001F1A0 File Offset: 0x0001D3A0
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0001F1B7 File Offset: 0x0001D3B7
		[Category("Cấu Hình nhập kho ")]
		[DisplayName("Cho phép nhập giá bán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Cho phép nhập giá bán?")]
		public bool Nhapgiaban { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001F1C0 File Offset: 0x0001D3C0
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001F1D7 File Offset: 0x0001D3D7
		[Browsable(true)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Kiểm tra tổng tiền")]
		[DisplayName("Kiểm tra tổng tiền")]
		[ReadOnly(false)]
		public bool kiemtratongtien { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001F1E0 File Offset: 0x0001D3E0
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x0001F1F7 File Offset: 0x0001D3F7
		[Category("Cấu Hình nhập kho ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001F200 File Offset: 0x0001D400
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001F217 File Offset: 0x0001D417
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001F220 File Offset: 0x0001D420
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0001F237 File Offset: 0x0001D437
		[Category("Cấu Hình nhập kho ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0001F240 File Offset: 0x0001D440
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x0001F257 File Offset: 0x0001D457
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0001F260 File Offset: 0x0001D460
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x0001F277 File Offset: 0x0001D477
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001F280 File Offset: 0x0001D480
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0001F297 File Offset: 0x0001D497
		[Browsable(true)]
		[DisplayName("Quyền in phiếu")]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenInphieu { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0001F2A0 File Offset: 0x0001D4A0
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0001F2B7 File Offset: 0x0001D4B7
		[Category("Cấu Hình nhập kho ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Cho phép nhập giá BHYT")]
		[DisplayName("Cho phép nhập giá BHYT")]
		public bool NhapgiaBHYT { get; set; }

		// Token: 0x06000530 RID: 1328 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		public NhapkhoProperties()
		{
			this.Themmoilientuc = true;
			this.CoThangDu = false;
			this.Nhapgiaban = true;
			this.NhapgiaBHYT = false;
			this.kiemtratongtien = true;
			this.QuyenHuyXacNhanPhieu = true;
			this.QuyenSuaPhieu = true;
			this.QuyenThemPhieu = true;
			this.QuyenXacNhanPhieu = true;
			this.QuyenXoaPhieu = true;
			this.QuyenInphieu = true;
			this.Chonngayxacnhan = false;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001F338 File Offset: 0x0001D538
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x0001F34F File Offset: 0x0001D54F
		[Category("Cấu Hình nhập kho ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("true=Hiển thị chọn ngày xác nhận, false= Ngày xác nhận mặc định ngày hiện tại")]
		[DisplayName("Hiển thị chọn ngày xác nhận")]
		public bool Chonngayxacnhan { get; set; }
	}
}
