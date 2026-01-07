using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200007A RID: 122
	public class HisDuocCapphatnoitruProperties
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0001D8C0 File Offset: 0x0001BAC0
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0001D8D7 File Offset: 0x0001BAD7
		[Description("Chọn thông tin đối tượng sử dụng")]
		[DisplayName("Đối tượng dùng")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Browsable(true)]
		public Doituongdung Doituong { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0001D8E0 File Offset: 0x0001BAE0
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0001D8F7 File Offset: 0x0001BAF7
		[DisplayName("Hủy xác nhận")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Description("Quyền hủy xác nhận")]
		public bool ChophepHuyxacnhan { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0001D900 File Offset: 0x0001BB00
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0001D917 File Offset: 0x0001BB17
		[Browsable(true)]
		[Description("Tiêu đề chung khi in")]
		[DisplayName("Tiêu đề")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		public string Tieude { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0001D920 File Offset: 0x0001BB20
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0001D937 File Offset: 0x0001BB37
		[Description("Tiêu đề khi in phiếu chỉnh sửa đơn thuốc")]
		[DisplayName("Tiêu đề phiếu chỉnh sửa đơn thuốc")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Browsable(true)]
		public string Tieudedonthuocbosung { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001D940 File Offset: 0x0001BB40
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0001D957 File Offset: 0x0001BB57
		[DisplayName("Tiêu đề")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng cấp phát dược nội trú ")]
		[Description("Tiêu đề cấp phát thuốc khoa")]
		[Browsable(true)]
		public string Tieude_capphatthuoc_khoa { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0001D960 File Offset: 0x0001BB60
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0001D977 File Offset: 0x0001BB77
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Quyền hủy phát thuốc cho bệnh nhân đã lĩnh thuốc")]
		[DisplayName("Hủy phát thuốc")]
		public bool ChophepHuyphatthuoc { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0001D980 File Offset: 0x0001BB80
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0001D997 File Offset: 0x0001BB97
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Description("Loại khoa nội trú")]
		[DisplayName("Khoa nội trú theo máy")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool Khoanoitrutheomay { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0001D9A0 File Offset: 0x0001BBA0
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0001D9B7 File Offset: 0x0001BBB7
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		[ReadOnly(false)]
		[Category("Cấu hình chức năng phát thuốc cho Bệnh nhân ")]
		[Browsable(true)]
		public bool LocDonThuocKhiDuyet { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0001D9C0 File Offset: 0x0001BBC0
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x0001D9D7 File Offset: 0x0001BBD7
		[Description("Quyền tạo phiếu")]
		[ReadOnly(false)]
		[DisplayName("Tạo phiếu")]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Browsable(true)]
		public bool Taophieu { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0001D9E0 File Offset: 0x0001BBE0
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0001D9F7 File Offset: 0x0001BBF7
		[Description("Quyền sửa phiếu")]
		[DisplayName("Sửa phiếu")]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool Suaphieu { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001DA00 File Offset: 0x0001BC00
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x0001DA17 File Offset: 0x0001BC17
		[Browsable(true)]
		[DisplayName("Xóa phiếu")]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Description("Quyền xóa phiếu")]
		[ReadOnly(false)]
		public bool Xoaphieu { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0001DA20 File Offset: 0x0001BC20
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0001DA37 File Offset: 0x0001BC37
		[Description("Quyền in phiếu")]
		[DisplayName("In phiếu")]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Inphieu { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0001DA40 File Offset: 0x0001BC40
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x0001DA57 File Offset: 0x0001BC57
		[DisplayName("Xác nhận")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[Description("Quyền xác nhận")]
		[Browsable(true)]
		public bool Xacnhan { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0001DA60 File Offset: 0x0001BC60
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x0001DA77 File Offset: 0x0001BC77
		[Category("Cấu hình tính năng thêm-sửa-xóa-in")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Quyền hủy xác nhận")]
		[DisplayName("Hủy xác nhận")]
		public bool Huyxacnhan { get; set; }

		// Token: 0x06000402 RID: 1026 RVA: 0x0001DA80 File Offset: 0x0001BC80
		public HisDuocCapphatnoitruProperties()
		{
			this.Doituong = Doituongdung.Yta;
			this.ChophepHuyxacnhan = false;
			this.Khoanoitrutheomay = true;
			this.ChophepHuyphatthuoc = true;
			this.LocDonThuocKhiDuyet = true;
			this.Tieude = "PHIẾU LĨNH CẤP PHÁT HÀNG NGÀY";
			this.Tieudedonthuocbosung = "PHIẾU HIỆU CHỈNH ĐƠN THUỐC";
			this.Tieude_capphatthuoc_khoa = "PHIẾU BỔ SUNG THUỐC DỰ TRÙ";
			this.Xacnhan = true;
			this.Huyxacnhan = true;
			this.Taophieu = true;
			this.Suaphieu = true;
			this.Xoaphieu = true;
			this.Inphieu = true;
		}

		// Token: 0x04000318 RID: 792
		private string _characteristics;
	}
}
