using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000088 RID: 136
	public class ChuyenkhoProperties
	{
		// Token: 0x06000533 RID: 1331 RVA: 0x0001F358 File Offset: 0x0001D558
		public ChuyenkhoProperties()
		{
			this.Themmoilientuc = true;
			this.In2lien = false;
			this.QuyenHuyXacNhanPhieu = true;
			this.QuyenSuaPhieu = true;
			this.QuyenThemPhieu = true;
			this.QuyenXacNhanPhieu = true;
			this.QuyenXoaPhieu = true;
			this.QuyenInphieu = true;
			this.Chonngayxacnhan = false;
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0001F3B8 File Offset: 0x0001D5B8
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0001F3CF File Offset: 0x0001D5CF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("true=Hiển thị chọn ngày xác nhận, false= Ngày xác nhận mặc định ngày hiện tại")]
		[DisplayName("Hiển thị chọn ngày xác nhận")]
		public bool Chonngayxacnhan { get; set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001F3D8 File Offset: 0x0001D5D8
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0001F3EF File Offset: 0x0001D5EF
		[DisplayName("In 2 liên")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("true=In 2 liên, false= in 1 liên")]
		public bool In2lien { get; set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0001F3F8 File Offset: 0x0001D5F8
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0001F40F File Offset: 0x0001D60F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Thêm mới phiếu ngay sau khi lưu xong?")]
		[DisplayName("Cho phép thêm mới liên tục")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001F418 File Offset: 0x0001D618
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0001F42F File Offset: 0x0001D62F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0001F438 File Offset: 0x0001D638
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x0001F44F File Offset: 0x0001D64F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001F458 File Offset: 0x0001D658
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0001F46F File Offset: 0x0001D66F
		[Browsable(true)]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001F478 File Offset: 0x0001D678
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0001F48F File Offset: 0x0001D68F
		[Browsable(true)]
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0001F498 File Offset: 0x0001D698
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0001F4AF File Offset: 0x0001D6AF
		[Category("Cấu Hình chuyển nội bộ ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001F4B8 File Offset: 0x0001D6B8
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0001F4CF File Offset: 0x0001D6CF
		[DisplayName("Quyền in phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình chuyển nội bộ ")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenInphieu { get; set; }
	}
}
