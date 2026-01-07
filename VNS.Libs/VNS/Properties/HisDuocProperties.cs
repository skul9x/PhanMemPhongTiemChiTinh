using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200007D RID: 125
	public class HisDuocProperties
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0001DFBC File Offset: 0x0001C1BC
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0001DFD3 File Offset: 0x0001C1D3
		[DisplayName("Kiểu thuốc vật tư")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình thuốc - vật tư")]
		[Description("THUOC=Chức năng dành cho thuốc. VT=Chức năng dành cho Vật tư tiêu hao")]
		public string KieuThuocVattu { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0001DFDC File Offset: 0x0001C1DC
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0001DFF3 File Offset: 0x0001C1F3
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Hiển thị chi tiết đơn thuốc tại chức năng chốt thuốc")]
		[DisplayName("Hiển thị chi tiết đơn thuốc tại chức năng chốt thuốc")]
		[Category("Cấu hình phần chốt thuốc")]
		public bool Hienthichitietkhichotthuoc { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0001DFFC File Offset: 0x0001C1FC
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0001E013 File Offset: 0x0001C213
		[Description("Tự động tìm kiếm khi chuyển trạng thái tại chức năng chốt thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tự động tìm kiếm khi chuyển trạng thái tại chức năng chốt thuốc")]
		[Category("Cấu hình phần chốt thuốc")]
		public bool TimkiemkhiChontrangthai { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001E01C File Offset: 0x0001C21C
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0001E033 File Offset: 0x0001C233
		[ReadOnly(false)]
		[Category("Cấu hình phần chốt thuốc")]
		[Description("True=Cho phép người dùng hủy chốt thuốc. False= Không cho phép")]
		[DisplayName("Cho phép hủy chốt")]
		[Browsable(true)]
		public bool ChoPhepHuyChotThuoc { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0001E03C File Offset: 0x0001C23C
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0001E053 File Offset: 0x0001C253
		[Category("Cấu hình phần chốt thuốc")]
		[Description("True=Cho phép người dùng nhập ngày chốt thuốc. False= Không cho phép")]
		[DisplayName("Nhập ngày chốt")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool Chophepnhapngaychot { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0001E05C File Offset: 0x0001C25C
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0001E073 File Offset: 0x0001C273
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		public bool LocDonThuocKhiDuyet { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0001E07C File Offset: 0x0001C27C
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0001E093 File Offset: 0x0001C293
		[DisplayName("Cho phép chỉnh ngày duyệt đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép cấu hình thông tin chỉnh ngày duyệt đơn thuốc")]
		public bool ChoPhepChinhNgayDuyet { get; set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0001E09C File Offset: 0x0001C29C
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x0001E0B3 File Offset: 0x0001C2B3
		[DisplayName("Ngoại Trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lấy thông tin đơn thuốc ngoại trú")]
		public bool NgoaiTru { get; set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0001E0BC File Offset: 0x0001C2BC
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0001E0D3 File Offset: 0x0001C2D3
		[DisplayName("Nội Trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lấy thông tin đơn thuốc nội trú")]
		public bool NoiTru { get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001E0DC File Offset: 0x0001C2DC
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0001E0F3 File Offset: 0x0001C2F3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Hủy xác nhận đơn thuốc")]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép hủy xác nhận đơn")]
		public bool HuyXacNhan { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001E0FC File Offset: 0x0001C2FC
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0001E113 File Offset: 0x0001C313
		[Browsable(true)]
		[DisplayName("Cho phép xóa chi tiết")]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép xóa chi tiết")]
		public bool Chophepxoachitiet { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0001E11C File Offset: 0x0001C31C
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0001E133 File Offset: 0x0001C333
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép chọn duyệt đơn thuốc hay theo chi tiết của đơn thuốc (đơn tách)")]
		[DisplayName("Kiểu duyệt đơn thuốc")]
		public string KieuDuyetDonThuoc { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0001E13C File Offset: 0x0001C33C
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0001E153 File Offset: 0x0001C353
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép thêm mới, sửa xóa thông tin đơn thuốc")]
		[DisplayName("Thêm,sửa, xóa đơn thuốc kê cho bảo hiểm y tế")]
		public bool ThemBHYTDonThuoc { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0001E15C File Offset: 0x0001C35C
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001E173 File Offset: 0x0001C373
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Lấy thông tin ")]
		[Description("Cấu hình phiếu xuất thuốc gây nghiện")]
		[DisplayName("Đơn vị")]
		public string Tendonvi { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0001E17C File Offset: 0x0001C37C
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0001E193 File Offset: 0x0001C393
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình Lấy thông tin ")]
		[Description("Cấu hình phiếu xuất thuốc gây nghiện")]
		[DisplayName("Mã nhóm thuốc gây nghiện")]
		public string MathuocGaynghien { get; set; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0001E19C File Offset: 0x0001C39C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0001E1B3 File Offset: 0x0001C3B3
		[DisplayName("Kiểu duyệt đơn thuốc tại quầy")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép chọn duyệt đơn thuốc tại khoa hoặc tại quầy ")]
		public string DuyetDonThuoctaiKhoVaQuay { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0001E1BC File Offset: 0x0001C3BC
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x0001E1D3 File Offset: 0x0001C3D3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Thông tin lấy dữ liệu tại kê đơn thuốc tại quầy")]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép kê đơn thuốc tại quầy lấy thông tin vật tư hoặc thuốc. Nếu là thuốc thì cầu hình là : THUOC, Nếu là vật tư thì lấy thông tin :VT ")]
		public string KieuLayThongTinThuoc { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0001E1DC File Offset: 0x0001C3DC
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0001E1F3 File Offset: 0x0001C3F3
		[Browsable(true)]
		[DisplayName("Thông tin cho phép thanh toán tại quầy thuốc")]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("cho phép thanh toán tại quầy thuốc, hủy đơn thuốc ")]
		public bool ThanhToanThuoc { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0001E213 File Offset: 0x0001C413
		[DisplayName("Thêm, sửa, xóa đơn thuốc tại quầy")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Thêm, sửa, xóa đơn thuốc tại quầy ")]
		public bool ThemSuaXoaThuocTaiQuay { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001E21C File Offset: 0x0001C41C
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0001E233 File Offset: 0x0001C433
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Xóa thông tin chi tiết đơn thuốc bán tại quầy ")]
		[DisplayName("xóa thông tin chi tiết bán thuốc tại quầy")]
		public bool XoaDonThuocChiTietTaiQuay { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0001E23C File Offset: 0x0001C43C
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0001E253 File Offset: 0x0001C453
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép phát thuốc ")]
		[DisplayName("Cho phép phát thuốc tại quầy")]
		public bool ChoPhepPhatThuocTaiQuay { get; set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0001E25C File Offset: 0x0001C45C
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0001E273 File Offset: 0x0001C473
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Mặc định kê tại quầy thuốc ")]
		[DisplayName("Mặc định kê đơn thuốc tại quầy")]
		public bool MacDinhKeDonThuocTaiQuay { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001E27C File Offset: 0x0001C47C
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0001E293 File Offset: 0x0001C493
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[DisplayName("Lọc xác nhận ngay khi duyệt tại quầy")]
		public bool LocDonThuocKhiDuyetTaiQuay { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0001E29C File Offset: 0x0001C49C
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0001E2B3 File Offset: 0x0001C4B3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép cấu hình thông tin chỉnh ngày duyệt đơn thuốc thực hiện tại quầy")]
		[DisplayName("Cho phép chỉnh ngày duyệt đơn thuốc")]
		public bool ChoPhepChinhNgayDuyetTaiQuay { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0001E2BC File Offset: 0x0001C4BC
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x0001E2D3 File Offset: 0x0001C4D3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cập nhập số lượng tồn")]
		[Description("Cho phép sửa trực tiếp số lượng tồn trên lưới")]
		[DisplayName("Cho phép sửa số lượng tồn trên lưới")]
		public bool ChoPhepSuaSLuongTon { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0001E2DC File Offset: 0x0001C4DC
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x0001E2F3 File Offset: 0x0001C4F3
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cập nhập số lượng tồn")]
		[Description("Thời gian tự động lấy số liệu tính bằng giây. 0= Không tự động lấy số liệu")]
		[DisplayName("Thời gian tự động lấy số liệu tính bằng giây")]
		public uint Tudonglaysolieu { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0001E2FC File Offset: 0x0001C4FC
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0001E313 File Offset: 0x0001C513
		[Category("Cấu hình trừ kho thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Nếu là true thì sẽ xóa thông tin bản ghi số lượng tồn trong kho nếu=0, nếu là false thì không làm gì")]
		[DisplayName("Xóa thông tin trừ kho nếu thuốc đã hết")]
		public bool XoaDulieuKhiThuocDaHet { get; set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0001E31C File Offset: 0x0001C51C
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0001E333 File Offset: 0x0001C533
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0001E33C File Offset: 0x0001C53C
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0001E353 File Offset: 0x0001C553
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0001E35C File Offset: 0x0001C55C
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0001E373 File Offset: 0x0001C573
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0001E37C File Offset: 0x0001C57C
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x0001E393 File Offset: 0x0001C593
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0001E39C File Offset: 0x0001C59C
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0001E3B3 File Offset: 0x0001C5B3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001E3BC File Offset: 0x0001C5BC
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0001E3D3 File Offset: 0x0001C5D3
		[Browsable(true)]
		[DisplayName("Quyền in phiếu")]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenInphieu { get; set; }

		// Token: 0x0600047E RID: 1150 RVA: 0x0001E3DC File Offset: 0x0001C5DC
		public HisDuocProperties()
		{
			this.TimkiemkhiChontrangthai = true;
			this.Hienthichitietkhichotthuoc = true;
			this.Tudonglaysolieu = 0U;
			this.NgoaiTru = true;
			this.KieuThuocVattu = "THUOC";
			this.NoiTru = true;
			this.HuyXacNhan = true;
			this.KieuDuyetDonThuoc = "DONTHUOC";
			this.DuyetDonThuoctaiKhoVaQuay = "KHO";
			this.KieuLayThongTinThuoc = "ALL";
			this.ThanhToanThuoc = false;
			this.ThemSuaXoaThuocTaiQuay = false;
			this.ChoPhepPhatThuocTaiQuay = true;
			this.Tendonvi = "KYDONG";
			this.MathuocGaynghien = "TGNHT";
			this.MacDinhKeDonThuocTaiQuay = true;
			this.ThemBHYTDonThuoc = true;
			this.Chophepxoachitiet = true;
			this.LocDonThuocKhiDuyet = false;
			this.ChoPhepChinhNgayDuyet = false;
			this.LocDonThuocKhiDuyetTaiQuay = false;
			this.ChoPhepChinhNgayDuyetTaiQuay = false;
			this.XoaDonThuocChiTietTaiQuay = true;
			this.XoaDulieuKhiThuocDaHet = false;
			this.ChoPhepSuaSLuongTon = true;
			this.QuyenHuyXacNhanPhieu = true;
			this.QuyenSuaPhieu = true;
			this.QuyenThemPhieu = true;
			this.QuyenXacNhanPhieu = true;
			this.QuyenXoaPhieu = true;
			this.QuyenInphieu = true;
			this.ChoPhepHuyChotThuoc = false;
			this.Chophepnhapngaychot = false;
		}

		// Token: 0x04000340 RID: 832
		private string _characteristics;
	}
}
