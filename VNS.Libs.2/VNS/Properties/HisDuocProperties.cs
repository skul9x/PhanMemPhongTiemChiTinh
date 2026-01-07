using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200001A RID: 26
	public class HisDuocProperties
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x00005618 File Offset: 0x00003818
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
			this.Hoikhiupdatethongtinthuoc = true;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00005758 File Offset: 0x00003958
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000576F File Offset: 0x0000396F
		[Browsable(true)]
		[Description("THUOC=Chức năng dành cho thuốc. VT=Chức năng dành cho Vật tư tiêu hao")]
		[DisplayName("Kiểu thuốc vật tư")]
		[ReadOnly(false)]
		[Category("Cấu hình thuốc - vật tư")]
		public string KieuThuocVattu { get; set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00005778 File Offset: 0x00003978
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000578F File Offset: 0x0000398F
		[DisplayName("Hiển thị chi tiết đơn thuốc tại chức năng chốt thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phần chốt thuốc")]
		[Description("Hiển thị chi tiết đơn thuốc tại chức năng chốt thuốc")]
		public bool Hienthichitietkhichotthuoc { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00005798 File Offset: 0x00003998
		// (set) Token: 0x060001EE RID: 494 RVA: 0x000057AF File Offset: 0x000039AF
		[Description("Tự động tìm kiếm khi chuyển trạng thái tại chức năng chốt thuốc")]
		[DisplayName("Tự động tìm kiếm khi chuyển trạng thái tại chức năng chốt thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phần chốt thuốc")]
		public bool TimkiemkhiChontrangthai { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001EF RID: 495 RVA: 0x000057B8 File Offset: 0x000039B8
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x000057CF File Offset: 0x000039CF
		[Browsable(true)]
		[Description("True=Cho phép người dùng hủy chốt thuốc. False= Không cho phép")]
		[DisplayName("Cho phép hủy chốt")]
		[ReadOnly(false)]
		[Category("Cấu hình phần chốt thuốc")]
		public bool ChoPhepHuyChotThuoc { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000057D8 File Offset: 0x000039D8
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x000057EF File Offset: 0x000039EF
		[Browsable(true)]
		[Category("Cấu hình phần chốt thuốc")]
		[Description("True=Cho phép người dùng nhập ngày chốt thuốc. False= Không cho phép")]
		[ReadOnly(false)]
		[DisplayName("Nhập ngày chốt")]
		public bool Chophepnhapngaychot { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000057F8 File Offset: 0x000039F8
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000580F File Offset: 0x00003A0F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		public bool LocDonThuocKhiDuyet { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00005818 File Offset: 0x00003A18
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000582F File Offset: 0x00003A2F
		[Browsable(true)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[DisplayName("Cho phép chỉnh ngày duyệt đơn thuốc")]
		[ReadOnly(false)]
		[Description("Cho phép cấu hình thông tin chỉnh ngày duyệt đơn thuốc")]
		public bool ChoPhepChinhNgayDuyet { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00005838 File Offset: 0x00003A38
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000584F File Offset: 0x00003A4F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lấy thông tin đơn thuốc ngoại trú")]
		[DisplayName("Ngoại Trú")]
		public bool NgoaiTru { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00005858 File Offset: 0x00003A58
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000586F File Offset: 0x00003A6F
		[DisplayName("Nội Trú")]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Browsable(true)]
		[Description("Lấy thông tin đơn thuốc nội trú")]
		[ReadOnly(false)]
		public bool NoiTru { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00005878 File Offset: 0x00003A78
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000588F File Offset: 0x00003A8F
		[ReadOnly(false)]
		[DisplayName("Hủy xác nhận đơn thuốc")]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Browsable(true)]
		[Description("Cho phép hủy xác nhận đơn")]
		public bool HuyXacNhan { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00005898 File Offset: 0x00003A98
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000058AF File Offset: 0x00003AAF
		[Description("Cho phép xóa chi tiết")]
		[ReadOnly(false)]
		[DisplayName("Cho phép xóa chi tiết")]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Browsable(true)]
		public bool Chophepxoachitiet { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000058B8 File Offset: 0x00003AB8
		// (set) Token: 0x06000200 RID: 512 RVA: 0x000058CF File Offset: 0x00003ACF
		[Description("Cho phép chọn duyệt đơn thuốc hay theo chi tiết của đơn thuốc (đơn tách)")]
		[DisplayName("Kiểu duyệt đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		public string KieuDuyetDonThuoc { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000201 RID: 513 RVA: 0x000058D8 File Offset: 0x00003AD8
		// (set) Token: 0x06000202 RID: 514 RVA: 0x000058EF File Offset: 0x00003AEF
		[Browsable(true)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[DisplayName("Thêm,sửa, xóa đơn thuốc kê cho bảo hiểm y tế")]
		[Description("Cho phép thêm mới, sửa xóa thông tin đơn thuốc")]
		[ReadOnly(false)]
		public bool ThemBHYTDonThuoc { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000203 RID: 515 RVA: 0x000058F8 File Offset: 0x00003AF8
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000590F File Offset: 0x00003B0F
		[Browsable(true)]
		[DisplayName("Đơn vị")]
		[ReadOnly(false)]
		[Category("Cấu Hình Lấy thông tin ")]
		[Description("Cấu hình phiếu xuất thuốc gây nghiện")]
		public string Tendonvi { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00005918 File Offset: 0x00003B18
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000592F File Offset: 0x00003B2F
		[ReadOnly(false)]
		[Category("Cấu Hình Lấy thông tin ")]
		[DisplayName("Mã nhóm thuốc gây nghiện")]
		[Description("Cấu hình phiếu xuất thuốc gây nghiện")]
		[Browsable(true)]
		public string MathuocGaynghien { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00005938 File Offset: 0x00003B38
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000594F File Offset: 0x00003B4F
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Browsable(true)]
		[Description("Cho phép chọn duyệt đơn thuốc tại khoa hoặc tại quầy ")]
		[DisplayName("Kiểu duyệt đơn thuốc tại quầy")]
		public string DuyetDonThuoctaiKhoVaQuay { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00005958 File Offset: 0x00003B58
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000596F File Offset: 0x00003B6F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép kê đơn thuốc tại quầy lấy thông tin vật tư hoặc thuốc. Nếu là thuốc thì cầu hình là : THUOC, Nếu là vật tư thì lấy thông tin :VT ")]
		[DisplayName("Thông tin lấy dữ liệu tại kê đơn thuốc tại quầy")]
		public string KieuLayThongTinThuoc { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00005978 File Offset: 0x00003B78
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000598F File Offset: 0x00003B8F
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Thông tin cho phép thanh toán tại quầy thuốc")]
		[Description("cho phép thanh toán tại quầy thuốc, hủy đơn thuốc ")]
		public bool ThanhToanThuoc { get; set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00005998 File Offset: 0x00003B98
		// (set) Token: 0x0600020E RID: 526 RVA: 0x000059AF File Offset: 0x00003BAF
		[Browsable(true)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[DisplayName("Thêm, sửa, xóa đơn thuốc tại quầy")]
		[ReadOnly(false)]
		[Description("Thêm, sửa, xóa đơn thuốc tại quầy ")]
		public bool ThemSuaXoaThuocTaiQuay { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600020F RID: 527 RVA: 0x000059B8 File Offset: 0x00003BB8
		// (set) Token: 0x06000210 RID: 528 RVA: 0x000059CF File Offset: 0x00003BCF
		[ReadOnly(false)]
		[Description("Xóa thông tin chi tiết đơn thuốc bán tại quầy ")]
		[DisplayName("xóa thông tin chi tiết bán thuốc tại quầy")]
		[Browsable(true)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		public bool XoaDonThuocChiTietTaiQuay { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000211 RID: 529 RVA: 0x000059D8 File Offset: 0x00003BD8
		// (set) Token: 0x06000212 RID: 530 RVA: 0x000059EF File Offset: 0x00003BEF
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Browsable(true)]
		[DisplayName("Cho phép phát thuốc tại quầy")]
		[ReadOnly(false)]
		[Description("Cho phép phát thuốc ")]
		public bool ChoPhepPhatThuocTaiQuay { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000059F8 File Offset: 0x00003BF8
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00005A0F File Offset: 0x00003C0F
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Mặc định kê tại quầy thuốc ")]
		[DisplayName("Mặc định kê đơn thuốc tại quầy")]
		[Browsable(true)]
		public bool MacDinhKeDonThuocTaiQuay { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00005A18 File Offset: 0x00003C18
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00005A2F File Offset: 0x00003C2F
		[Browsable(true)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[DisplayName("Lọc xác nhận ngay khi duyệt tại quầy")]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[ReadOnly(false)]
		public bool LocDonThuocKhiDuyetTaiQuay { get; set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00005A38 File Offset: 0x00003C38
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00005A4F File Offset: 0x00003C4F
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép cấu hình thông tin chỉnh ngày duyệt đơn thuốc thực hiện tại quầy")]
		[DisplayName("Cho phép chỉnh ngày duyệt đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool ChoPhepChinhNgayDuyetTaiQuay { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00005A58 File Offset: 0x00003C58
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00005A6F File Offset: 0x00003C6F
		[DisplayName("Cho phép sửa số lượng tồn trên lưới")]
		[Category("Cập nhập số lượng tồn")]
		[Description("Cho phép sửa trực tiếp số lượng tồn trên lưới")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool ChoPhepSuaSLuongTon { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00005A78 File Offset: 0x00003C78
		// (set) Token: 0x0600021C RID: 540 RVA: 0x00005A8F File Offset: 0x00003C8F
		[Description("Thời gian tự động lấy số liệu tính bằng giây. 0= Không tự động lấy số liệu")]
		[Category("Cập nhập số lượng tồn")]
		[DisplayName("Thời gian tự động lấy số liệu tính bằng giây")]
		[Browsable(true)]
		[ReadOnly(false)]
		public uint Tudonglaysolieu { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00005A98 File Offset: 0x00003C98
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00005AAF File Offset: 0x00003CAF
		[ReadOnly(false)]
		[Description("Hỏi khi cập nhật các thông tin về thuốc")]
		[DisplayName("Cho phép Hỏi khi cập nhật các thông tin về thuốc")]
		[Browsable(true)]
		[Category("Cập nhập số lượng tồn")]
		public bool Hoikhiupdatethongtinthuoc { get; set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00005AB8 File Offset: 0x00003CB8
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00005ACF File Offset: 0x00003CCF
		[Browsable(true)]
		[Description("Nếu là true thì sẽ xóa thông tin bản ghi số lượng tồn trong kho nếu=0, nếu là false thì không làm gì")]
		[DisplayName("Xóa thông tin trừ kho nếu thuốc đã hết")]
		[Category("Cấu hình trừ kho thuốc")]
		[ReadOnly(false)]
		public bool XoaDulieuKhiThuocDaHet { get; set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00005AD8 File Offset: 0x00003CD8
		// (set) Token: 0x06000222 RID: 546 RVA: 0x00005AEF File Offset: 0x00003CEF
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[Category("Cấu hình quyền xuất/nhập kho")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00005AF8 File Offset: 0x00003CF8
		// (set) Token: 0x06000224 RID: 548 RVA: 0x00005B0F File Offset: 0x00003D0F
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00005B18 File Offset: 0x00003D18
		// (set) Token: 0x06000226 RID: 550 RVA: 0x00005B2F File Offset: 0x00003D2F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00005B38 File Offset: 0x00003D38
		// (set) Token: 0x06000228 RID: 552 RVA: 0x00005B4F File Offset: 0x00003D4F
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00005B58 File Offset: 0x00003D58
		// (set) Token: 0x0600022A RID: 554 RVA: 0x00005B6F File Offset: 0x00003D6F
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600022B RID: 555 RVA: 0x00005B78 File Offset: 0x00003D78
		// (set) Token: 0x0600022C RID: 556 RVA: 0x00005B8F File Offset: 0x00003D8F
		[ReadOnly(false)]
		[DisplayName("Quyền in phiếu")]
		[Browsable(true)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenInphieu { get; set; }

		// Token: 0x040000EE RID: 238
		private string _characteristics;
	}
}
