using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000016 RID: 22
	public class TrathuocthuaProperties
	{
		// Token: 0x060001CB RID: 459 RVA: 0x000053E0 File Offset: 0x000035E0
		public TrathuocthuaProperties()
		{
			this.TimkiemkhiChontrangthai = true;
			this.QuyenHuyXacNhanPhieu = true;
			this.QuyenSuaPhieu = true;
			this.QuyenThemPhieu = true;
			this.QuyenXacNhanPhieu = true;
			this.QuyenXoaPhieu = true;
			this.QuyenInphieu = true;
			this.TimkiemkhiChontrangthai = false;
			this.Timtheongaytra = false;
			this.Kieuin = LoaiphieuIn.Chitiet;
			this.Insaukhiluu = false;
			this.Locphieusaukhiduyet = false;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00005458 File Offset: 0x00003658
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000546F File Offset: 0x0000366F
		[Description("Tự động tìm kiếm khi chuyển trạng thái")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[DisplayName("Tự động tìm kiếm khi chuyển trạng thái")]
		public bool TimkiemkhiChontrangthai { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00005478 File Offset: 0x00003678
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0000548F File Offset: 0x0000368F
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[Description("Lọc thông tin trạng thái duyệt thuốc sau khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		public bool Locphieusaukhiduyet { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00005498 File Offset: 0x00003698
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x000054AF File Offset: 0x000036AF
		[Category("Cấu hình trả thuốc thừa")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được thêm phiếu")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000054B8 File Offset: 0x000036B8
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x000054CF File Offset: 0x000036CF
		[ReadOnly(false)]
		[DisplayName("Quyền được sửa thêm phiếu")]
		[Category("Cấu hình trả thuốc thừa")]
		[Browsable(true)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000054D8 File Offset: 0x000036D8
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x000054EF File Offset: 0x000036EF
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[Category("Cấu hình trả thuốc thừa")]
		[DisplayName("Quyền được xóa phiếu")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x000054F8 File Offset: 0x000036F8
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000550F File Offset: 0x0000370F
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[Browsable(true)]
		[DisplayName("Quyền được xác nhận phiếu")]
		[ReadOnly(false)]
		[Category("Cấu hình trả thuốc thừa")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00005518 File Offset: 0x00003718
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000552F File Offset: 0x0000372F
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được hủy xác nhận phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00005538 File Offset: 0x00003738
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000554F File Offset: 0x0000374F
		[ReadOnly(false)]
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền in phiếu")]
		[Browsable(true)]
		public bool QuyenInphieu { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00005558 File Offset: 0x00003758
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000556F File Offset: 0x0000376F
		[DisplayName("Số ngày lùi khi tìm kiếm phiếu trả thuốc thừa")]
		[ReadOnly(false)]
		[Description("Đến ngày=ngày hiện tại. Từ ngày được tính bằng đến ngày trừ số ngày lùi. Nếu Số ngày lùi=0 thì Từ ngày=Đến ngày")]
		[Browsable(true)]
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		public int Songayluitimphieu { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00005578 File Offset: 0x00003778
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000558F File Offset: 0x0000378F
		[ReadOnly(false)]
		[DisplayName("In ngay sau khi lưu")]
		[Category("Cấu ập nhật phiếu trả thuốc thừa")]
		[Description("In ngay sau khi lưu")]
		[Browsable(true)]
		public bool Insaukhiluu { get; set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00005598 File Offset: 0x00003798
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x000055AF File Offset: 0x000037AF
		[DisplayName("Loại phiếu in")]
		[Description("Loại phiếu in")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in phiếu trả thuốc thừa")]
		public LoaiphieuIn Kieuin { get; set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000055B8 File Offset: 0x000037B8
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x000055CF File Offset: 0x000037CF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[Description("True=Tìm theo ngày trả thuốc.False=Tìm theo ngày lập phiếu")]
		[DisplayName("Tìm theo ngày trả thuốc")]
		public bool Timtheongaytra { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000055D8 File Offset: 0x000037D8
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x000055EF File Offset: 0x000037EF
		[Category("Cấu hình in phiếu trả thuốc thừa")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Hiển thị chọn in phiếu")]
		[DisplayName("Hiển thị chọn in phiếu")]
		public bool Hienthichonin { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000055F8 File Offset: 0x000037F8
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000560F File Offset: 0x0000380F
		[ReadOnly(false)]
		[DisplayName("Thoát sau khi lưu")]
		[Description("0=Chuyển về trạng thái cập nhật;1=thoát sau khi Lưu;2= Chuyển về trạng thái thêm mới phiếu khác")]
		[Browsable(true)]
		[Category("Cấu ập nhật phiếu trả thuốc thừa")]
		public int ThoatsaukhiLuu { get; set; }
	}
}
