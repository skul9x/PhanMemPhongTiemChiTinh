using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000026 RID: 38
	public class ChuyenkhoProperties
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x00006A64 File Offset: 0x00004C64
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00006ABC File Offset: 0x00004CBC
		// (set) Token: 0x060002EA RID: 746 RVA: 0x00006AD3 File Offset: 0x00004CD3
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("true=Hiển thị chọn ngày xác nhận, false= Ngày xác nhận mặc định ngày hiện tại")]
		[DisplayName("Hiển thị chọn ngày xác nhận")]
		[Browsable(true)]
		public bool Chonngayxacnhan { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00006ADC File Offset: 0x00004CDC
		// (set) Token: 0x060002EC RID: 748 RVA: 0x00006AF3 File Offset: 0x00004CF3
		[ReadOnly(false)]
		[DisplayName("Cho phép thêm mới liên tục")]
		[Description("Thêm mới phiếu ngay sau khi lưu xong?")]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Browsable(true)]
		public bool Themmoilientuc { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00006AFC File Offset: 0x00004CFC
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00006B13 File Offset: 0x00004D13
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00006B1C File Offset: 0x00004D1C
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00006B33 File Offset: 0x00004D33
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00006B3C File Offset: 0x00004D3C
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00006B53 File Offset: 0x00004D53
		[Browsable(true)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[ReadOnly(false)]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00006B5C File Offset: 0x00004D5C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00006B73 File Offset: 0x00004D73
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00006B7C File Offset: 0x00004D7C
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x00006B93 File Offset: 0x00004D93
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00006B9C File Offset: 0x00004D9C
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00006BB3 File Offset: 0x00004DB3
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[ReadOnly(false)]
		[DisplayName("Quyền in phiếu")]
		[Browsable(true)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenInphieu { get; set; }
	}
}
