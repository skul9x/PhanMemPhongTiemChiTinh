using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000025 RID: 37
	public class NhapkhoProperties
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x000068BC File Offset: 0x00004ABC
		public NhapkhoProperties()
		{
			this.autosaveAfter = 30;
			this.Themmoilientuc = true;
			this.NhapgiaBHYT = false;
			this.QuyenHuyXacNhanPhieu = true;
			this.QuyenSuaPhieu = true;
			this.QuyenThemPhieu = true;
			this.QuyenXacNhanPhieu = true;
			this.QuyenXoaPhieu = true;
			this.QuyenInphieu = true;
			this.HienthiChietkhauChitiet = false;
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00006924 File Offset: 0x00004B24
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000693B File Offset: 0x00004B3B
		[Browsable(true)]
		[DisplayName("Cho phép thêm mới liên tục")]
		[ReadOnly(false)]
		[Description("Thêm mới phiếu ngay sau khi lưu xong?")]
		[Category("Cấu Hình nhập kho ")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00006944 File Offset: 0x00004B44
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x0000695B File Offset: 0x00004B5B
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		[Category("Cấu Hình nhập kho ")]
		[Browsable(true)]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00006964 File Offset: 0x00004B64
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000697B File Offset: 0x00004B7B
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[Browsable(true)]
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Category("Cấu Hình nhập kho ")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00006984 File Offset: 0x00004B84
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000699B File Offset: 0x00004B9B
		[Category("Cấu Hình nhập kho ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060002DC RID: 732 RVA: 0x000069A4 File Offset: 0x00004BA4
		// (set) Token: 0x060002DD RID: 733 RVA: 0x000069BB File Offset: 0x00004BBB
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình nhập kho ")]
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060002DE RID: 734 RVA: 0x000069C4 File Offset: 0x00004BC4
		// (set) Token: 0x060002DF RID: 735 RVA: 0x000069DB File Offset: 0x00004BDB
		[Category("Cấu Hình nhập kho ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x000069E4 File Offset: 0x00004BE4
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x000069FB File Offset: 0x00004BFB
		[Browsable(true)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền in phiếu")]
		[ReadOnly(false)]
		public bool QuyenInphieu { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00006A04 File Offset: 0x00004C04
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00006A1B File Offset: 0x00004C1B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Cho phép nhập giá BHYT")]
		[DisplayName("Cho phép nhập giá BHYT")]
		public bool NhapgiaBHYT { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00006A24 File Offset: 0x00004C24
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00006A3B File Offset: 0x00004C3B
		[DisplayName("Tự động lưu phiếu nhập kho sau:")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Thời gian tự động lưu phiếu nhập kho(tính=giây)")]
		[Category("Cấu Hình nhập kho ")]
		public int autosaveAfter { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00006A44 File Offset: 0x00004C44
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x00006A5B File Offset: 0x00004C5B
		[Category("Cấu Hình nhập kho ")]
		[DisplayName("Hiển thị nhập chiết khấu chi tiết")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép nhập chiết khấu khi nhập chi tiết phiếu nhập hay không?")]
		public bool HienthiChietkhauChitiet { get; set; }
	}
}
