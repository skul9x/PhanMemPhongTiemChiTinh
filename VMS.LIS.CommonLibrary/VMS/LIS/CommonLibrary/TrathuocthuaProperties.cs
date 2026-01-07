using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000074 RID: 116
	public class TrathuocthuaProperties
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x00022528 File Offset: 0x00020728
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x000225A0 File Offset: 0x000207A0
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x000225B7 File Offset: 0x000207B7
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[ReadOnly(false)]
		[DisplayName("Tự động tìm kiếm khi chuyển trạng thái")]
		[Browsable(true)]
		[Description("Tự động tìm kiếm khi chuyển trạng thái")]
		public bool TimkiemkhiChontrangthai { get; set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x000225C0 File Offset: 0x000207C0
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x000225D7 File Offset: 0x000207D7
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[Description("Lọc thông tin trạng thái duyệt thuốc sau khi duyệt,Nếu bạn chọn false thì sẽ không thay đổi, nếu true sẽ lọc trên lưới ngay khi duyệt")]
		[DisplayName("Lọc xác nhận ngay khi duyệt")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool Locphieusaukhiduyet { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x000225E0 File Offset: 0x000207E0
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x000225F7 File Offset: 0x000207F7
		[Category("Cấu hình trả thuốc thừa")]
		[DisplayName("Quyền được thêm phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenThemPhieu { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00022600 File Offset: 0x00020800
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00022617 File Offset: 0x00020817
		[DisplayName("Quyền được sửa thêm phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenSuaPhieu { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00022620 File Offset: 0x00020820
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00022637 File Offset: 0x00020837
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Quyền được xóa phiếu")]
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXoaPhieu { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00022640 File Offset: 0x00020840
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x00022657 File Offset: 0x00020857
		[Browsable(true)]
		[DisplayName("Quyền được xác nhận phiếu")]
		[ReadOnly(false)]
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenXacNhanPhieu { get; set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00022660 File Offset: 0x00020860
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00022677 File Offset: 0x00020877
		[DisplayName("Quyền được hủy xác nhận phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		public bool QuyenHuyXacNhanPhieu { get; set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00022680 File Offset: 0x00020880
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00022697 File Offset: 0x00020897
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình trả thuốc thừa")]
		[Description("Nếu là true cho phép, false là ẩn quyển")]
		[DisplayName("Quyền in phiếu")]
		public bool QuyenInphieu { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x000226A0 File Offset: 0x000208A0
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x000226B7 File Offset: 0x000208B7
		[DisplayName("Số ngày lùi khi tìm kiếm phiếu trả thuốc thừa")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[Description("Đến ngày=ngày hiện tại. Từ ngày được tính bằng đến ngày trừ số ngày lùi. Nếu Số ngày lùi=0 thì Từ ngày=Đến ngày")]
		public int Songayluitimphieu { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x000226C0 File Offset: 0x000208C0
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x000226D7 File Offset: 0x000208D7
		[DisplayName("In ngay sau khi lưu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu ập nhật phiếu trả thuốc thừa")]
		[Description("In ngay sau khi lưu")]
		public bool Insaukhiluu { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x000226E0 File Offset: 0x000208E0
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x000226F7 File Offset: 0x000208F7
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Loại phiếu in")]
		[Category("Cấu hình in phiếu trả thuốc thừa")]
		[Description("Loại phiếu in")]
		public LoaiphieuIn Kieuin { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00022700 File Offset: 0x00020900
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x00022717 File Offset: 0x00020917
		[Browsable(true)]
		[DisplayName("Tìm theo ngày trả thuốc")]
		[ReadOnly(false)]
		[Category("Cấu hình tìm kiếm phiếu trả thuốc thừa")]
		[Description("True=Tìm theo ngày trả thuốc.False=Tìm theo ngày lập phiếu")]
		public bool Timtheongaytra { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00022720 File Offset: 0x00020920
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00022737 File Offset: 0x00020937
		[DisplayName("Hiển thị chọn in phiếu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình in phiếu trả thuốc thừa")]
		[Description("Hiển thị chọn in phiếu")]
		public bool Hienthichonin { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00022740 File Offset: 0x00020940
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00022757 File Offset: 0x00020957
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu ập nhật phiếu trả thuốc thừa")]
		[Description("0=Chuyển về trạng thái cập nhật;1=thoát sau khi Lưu;2= Chuyển về trạng thái thêm mới phiếu khác")]
		[DisplayName("Thoát sau khi lưu")]
		public int ThoatsaukhiLuu { get; set; }
	}
}
