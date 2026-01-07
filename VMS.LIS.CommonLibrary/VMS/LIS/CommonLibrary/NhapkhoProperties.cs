using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000083 RID: 131
	public class NhapkhoProperties
	{
		// Token: 0x06000659 RID: 1625 RVA: 0x000239DC File Offset: 0x00021BDC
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00023A44 File Offset: 0x00021C44
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00023A5B File Offset: 0x00021C5B
		[DisplayName("Cho phép thêm mới liên tục")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Thêm mới phiếu ngay sau khi lưu xong?")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00023A64 File Offset: 0x00021C64
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00023A7B File Offset: 0x00021C7B
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00023A84 File Offset: 0x00021C84
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00023A9B File Offset: 0x00021C9B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00023AA4 File Offset: 0x00021CA4
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00023ABB File Offset: 0x00021CBB
		[Browsable(true)]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00023AC4 File Offset: 0x00021CC4
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00023ADB File Offset: 0x00021CDB
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00023AE4 File Offset: 0x00021CE4
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00023AFB File Offset: 0x00021CFB
		[Category("Cấu Hình nhập kho ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00023B04 File Offset: 0x00021D04
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00023B1B File Offset: 0x00021D1B
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền in phiếu")]
		public bool QuyenInphieu { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00023B24 File Offset: 0x00021D24
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00023B3B File Offset: 0x00021D3B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Cho phép nhập giá BHYT")]
		[DisplayName("Cho phép nhập giá BHYT")]
		public bool NhapgiaBHYT { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00023B44 File Offset: 0x00021D44
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x00023B5B File Offset: 0x00021D5B
		[DisplayName("Tự động lưu phiếu nhập kho sau:")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình nhập kho ")]
		[Description("Thời gian tự động lưu phiếu nhập kho(tính=giây)")]
		public int autosaveAfter { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00023B64 File Offset: 0x00021D64
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x00023B7B File Offset: 0x00021D7B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Hiển thị nhập chiết khấu chi tiết")]
		[Category("Cấu Hình nhập kho ")]
		[Description("Cho phép nhập chiết khấu khi nhập chi tiết phiếu nhập hay không?")]
		public bool HienthiChietkhauChitiet { get; set; }
	}
}
