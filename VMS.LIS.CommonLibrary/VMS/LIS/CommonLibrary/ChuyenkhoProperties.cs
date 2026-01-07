using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000084 RID: 132
	public class ChuyenkhoProperties
	{
		// Token: 0x0600066E RID: 1646 RVA: 0x00023B84 File Offset: 0x00021D84
		public ChuyenkhoProperties()
		{
			this.Themmoilientuc = true;
			this.QuyenHuyXacNhanPhieu = true;
			this.QuyenSuaPhieu = true;
			this.QuyenThemPhieu = true;
			this.QuyenXacNhanPhieu = true;
			this.QuyenXoaPhieu = true;
			this.QuyenInphieu = true;
			this.Chonngayxacnhan = false;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00023BDC File Offset: 0x00021DDC
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00023BF3 File Offset: 0x00021DF3
		[Browsable(true)]
		[DisplayName("Hiển thị chọn ngày xác nhận")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("true=Hiển thị chọn ngày xác nhận, false= Ngày xác nhận mặc định ngày hiện tại")]
		public bool Chonngayxacnhan { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00023BFC File Offset: 0x00021DFC
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x00023C13 File Offset: 0x00021E13
		[Description("Thêm mới phiếu ngay sau khi lưu xong?")]
		[DisplayName("Cho phép thêm mới liên tục")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00023C1C File Offset: 0x00021E1C
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x00023C33 File Offset: 0x00021E33
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00023C3C File Offset: 0x00021E3C
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00023C53 File Offset: 0x00021E53
		[Browsable(true)]
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00023C5C File Offset: 0x00021E5C
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00023C73 File Offset: 0x00021E73
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00023C7C File Offset: 0x00021E7C
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x00023C93 File Offset: 0x00021E93
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00023C9C File Offset: 0x00021E9C
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x00023CB3 File Offset: 0x00021EB3
		[Category("Cấu Hình chuyển nội bộ ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00023CBC File Offset: 0x00021EBC
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x00023CD3 File Offset: 0x00021ED3
		[DisplayName("Quyền in phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenInphieu { get; set; }
	}
}
