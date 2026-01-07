using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000078 RID: 120
	public class HisDuocProperties
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x00022760 File Offset: 0x00020960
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

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x000228A0 File Offset: 0x00020AA0
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x000228B7 File Offset: 0x00020AB7
		[Category("Cấu hình thuốc - vật tư")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("THUOC=Chức năng dành cho thuốc. VT=Chức năng dành cho Vật tư tiêu hao")]
		[DisplayName("Kiểu thuốc vật tư")]
		public string KieuThuocVattu { get; set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x000228C0 File Offset: 0x00020AC0
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x000228D7 File Offset: 0x00020AD7
		[Category("Cấu hình phần chốt thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Hiển thị chi tiết đơn thuốc tại chức năng chốt thuốc")]
		[DisplayName("Hiển thị chi tiết đơn thuốc tại chức năng chốt thuốc")]
		public bool Hienthichitietkhichotthuoc { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x000228E0 File Offset: 0x00020AE0
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x000228F7 File Offset: 0x00020AF7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phần chốt thuốc")]
		[Description("Tự động tìm kiếm khi chuyển trạng thái tại chức năng chốt thuốc")]
		[DisplayName("Tự động tìm kiếm khi chuyển trạng thái tại chức năng chốt thuốc")]
		public bool TimkiemkhiChontrangthai { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00022900 File Offset: 0x00020B00
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00022917 File Offset: 0x00020B17
		[DisplayName("Cho phép hủy chốt")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình phần chốt thuốc")]
		[Description("True=Cho phép người dùng hủy chốt thuốc. False= Không cho phép")]
		public bool ChoPhepHuyChotThuoc { get; set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00022920 File Offset: 0x00020B20
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00022937 File Offset: 0x00020B37
		[Category("Cấu hình phần chốt thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("True=Cho phép người dùng nhập ngày chốt thuốc. False= Không cho phép")]
		[DisplayName("Nhập ngày chốt")]
		public bool Chophepnhapngaychot { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00022940 File Offset: 0x00020B40
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00022957 File Offset: 0x00020B57
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		public bool LocDonThuocKhiDuyet { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00022960 File Offset: 0x00020B60
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00022977 File Offset: 0x00020B77
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép cấu hình thông tin chỉnh ngày duyệt đơn thuốc")]
		[DisplayName("Cho phép chỉnh ngày duyệt đơn thuốc")]
		public bool ChoPhepChinhNgayDuyet { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00022980 File Offset: 0x00020B80
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00022997 File Offset: 0x00020B97
		[DisplayName("Ngoại Trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lấy thông tin đơn thuốc ngoại trú")]
		public bool NgoaiTru { get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x000229A0 File Offset: 0x00020BA0
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x000229B7 File Offset: 0x00020BB7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Nội Trú")]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Lấy thông tin đơn thuốc nội trú")]
		public bool NoiTru { get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x000229C0 File Offset: 0x00020BC0
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x000229D7 File Offset: 0x00020BD7
		[Browsable(true)]
		[DisplayName("Hủy xác nhận đơn thuốc")]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép hủy xác nhận đơn")]
		public bool HuyXacNhan { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x000229E0 File Offset: 0x00020BE0
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x000229F7 File Offset: 0x00020BF7
		[Description("Cho phép xóa chi tiết")]
		[DisplayName("Cho phép xóa chi tiết")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		public bool Chophepxoachitiet { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00022A00 File Offset: 0x00020C00
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00022A17 File Offset: 0x00020C17
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[Description("Cho phép chọn duyệt đơn thuốc hay theo chi tiết của đơn thuốc (đơn tách)")]
		[DisplayName("Kiểu duyệt đơn thuốc")]
		public string KieuDuyetDonThuoc { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00022A20 File Offset: 0x00020C20
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00022A37 File Offset: 0x00020C37
		[Category("Cấu Hình Duyệt đơn thuốc tại kho ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép thêm mới, sửa xóa thông tin đơn thuốc")]
		[DisplayName("Thêm,sửa, xóa đơn thuốc kê cho bảo hiểm y tế")]
		public bool ThemBHYTDonThuoc { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00022A40 File Offset: 0x00020C40
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00022A57 File Offset: 0x00020C57
		[Category("Cấu Hình Lấy thông tin ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cấu hình phiếu xuất thuốc gây nghiện")]
		[DisplayName("Đơn vị")]
		public string Tendonvi { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00022A60 File Offset: 0x00020C60
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00022A77 File Offset: 0x00020C77
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình Lấy thông tin ")]
		[Description("Cấu hình phiếu xuất thuốc gây nghiện")]
		[DisplayName("Mã nhóm thuốc gây nghiện")]
		public string MathuocGaynghien { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x00022A80 File Offset: 0x00020C80
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x00022A97 File Offset: 0x00020C97
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép chọn duyệt đơn thuốc tại khoa hoặc tại quầy ")]
		[DisplayName("Kiểu duyệt đơn thuốc tại quầy")]
		public string DuyetDonThuoctaiKhoVaQuay { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00022AA0 File Offset: 0x00020CA0
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00022AB7 File Offset: 0x00020CB7
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép kê đơn thuốc tại quầy lấy thông tin vật tư hoặc thuốc. Nếu là thuốc thì cầu hình là : THUOC, Nếu là vật tư thì lấy thông tin :VT ")]
		[DisplayName("Thông tin lấy dữ liệu tại kê đơn thuốc tại quầy")]
		public string KieuLayThongTinThuoc { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00022AC0 File Offset: 0x00020CC0
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x00022AD7 File Offset: 0x00020CD7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("cho phép thanh toán tại quầy thuốc, hủy đơn thuốc ")]
		[DisplayName("Thông tin cho phép thanh toán tại quầy thuốc")]
		public bool ThanhToanThuoc { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00022AE0 File Offset: 0x00020CE0
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00022AF7 File Offset: 0x00020CF7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Thêm, sửa, xóa đơn thuốc tại quầy ")]
		[DisplayName("Thêm, sửa, xóa đơn thuốc tại quầy")]
		public bool ThemSuaXoaThuocTaiQuay { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00022B00 File Offset: 0x00020D00
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x00022B17 File Offset: 0x00020D17
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Xóa thông tin chi tiết đơn thuốc bán tại quầy ")]
		[DisplayName("xóa thông tin chi tiết bán thuốc tại quầy")]
		public bool XoaDonThuocChiTietTaiQuay { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00022B20 File Offset: 0x00020D20
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00022B37 File Offset: 0x00020D37
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép phát thuốc ")]
		[DisplayName("Cho phép phát thuốc tại quầy")]
		public bool ChoPhepPhatThuocTaiQuay { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00022B40 File Offset: 0x00020D40
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00022B57 File Offset: 0x00020D57
		[Description("Mặc định kê tại quầy thuốc ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[DisplayName("Mặc định kê đơn thuốc tại quầy")]
		public bool MacDinhKeDonThuocTaiQuay { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00022B60 File Offset: 0x00020D60
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00022B77 File Offset: 0x00020D77
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Lọc thông tin trạng thái duyệt thuốc khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[DisplayName("Lọc xác nhận ngay khi duyệt tại quầy")]
		public bool LocDonThuocKhiDuyetTaiQuay { get; set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00022B80 File Offset: 0x00020D80
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00022B97 File Offset: 0x00020D97
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình kê đơn thuốc tại quầy ")]
		[Description("Cho phép cấu hình thông tin chỉnh ngày duyệt đơn thuốc thực hiện tại quầy")]
		[DisplayName("Cho phép chỉnh ngày duyệt đơn thuốc")]
		public bool ChoPhepChinhNgayDuyetTaiQuay { get; set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00022BA0 File Offset: 0x00020DA0
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00022BB7 File Offset: 0x00020DB7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cập nhập số lượng tồn")]
		[Description("Cho phép sửa trực tiếp số lượng tồn trên lưới")]
		[DisplayName("Cho phép sửa số lượng tồn trên lưới")]
		public bool ChoPhepSuaSLuongTon { get; set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00022BC0 File Offset: 0x00020DC0
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00022BD7 File Offset: 0x00020DD7
		[Category("Cập nhập số lượng tồn")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Thời gian tự động lấy số liệu tính bằng giây. 0= Không tự động lấy số liệu")]
		[DisplayName("Thời gian tự động lấy số liệu tính bằng giây")]
		public uint Tudonglaysolieu { get; set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00022BE0 File Offset: 0x00020DE0
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00022BF7 File Offset: 0x00020DF7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cập nhập số lượng tồn")]
		[Description("Hỏi khi cập nhật các thông tin về thuốc")]
		[DisplayName("Cho phép Hỏi khi cập nhật các thông tin về thuốc")]
		public bool Hoikhiupdatethongtinthuoc { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00022C00 File Offset: 0x00020E00
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00022C17 File Offset: 0x00020E17
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình trừ kho thuốc")]
		[Description("Nếu là true thì sẽ xóa thông tin bản ghi số lượng tồn trong kho nếu=0, nếu là false thì không làm gì")]
		[DisplayName("Xóa thông tin trừ kho nếu thuốc đã hết")]
		public bool XoaDulieuKhiThuocDaHet { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00022C20 File Offset: 0x00020E20
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00022C37 File Offset: 0x00020E37
		[Category("Cấu hình quyền xuất/nhập kho")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được thêm phiếu xuất/nhập")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00022C40 File Offset: 0x00020E40
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00022C57 File Offset: 0x00020E57
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được sửa thêm phiếu xuất/nhập")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00022C60 File Offset: 0x00020E60
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00022C77 File Offset: 0x00020E77
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền được xóa phiếu xuất/nhập")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00022C80 File Offset: 0x00020E80
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00022C97 File Offset: 0x00020E97
		[DisplayName("Quyền được xác nhận phiếu xuất/nhập")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00022CA0 File Offset: 0x00020EA0
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00022CB7 File Offset: 0x00020EB7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được hủy xác nhận phiếu xuất/nhập")]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00022CC0 File Offset: 0x00020EC0
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00022CD7 File Offset: 0x00020ED7
		[Browsable(true)]
		[DisplayName("Quyền in phiếu")]
		[ReadOnly(false)]
		[Category("Cấu hình quyền xuất/nhập kho")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenInphieu { get; set; }

		// Token: 0x04000321 RID: 801
		private string _characteristics;
	}
}
