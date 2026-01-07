using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200008B RID: 139
	public class ThamKhamProperties
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0001F8BC File Offset: 0x0001DABC
		public ThamKhamProperties()
		{
			this.AutoLoadMemo = false;
			this.IDKho = -1;
			this.IDKhoVT = -1;
			this.ChophepIndonthuoc = true;
			this.BatnhapNgaydieutriBHYT = true;
			this.BatnhapNgaydieutriDV = false;
			this.TudongthugonCLS = false;
			this.Hienthinhomthuoc = true;
			this.Hoitruockhixoathuoc = true;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0001F91C File Offset: 0x0001DB1C
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0001F933 File Offset: 0x0001DB33
		[Browsable(false)]
		[DisplayName("ID kho vật tư vừa kê")]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		[Description("ID kho vật tư vừa kê")]
		public int IDKhoVT { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001F93C File Offset: 0x0001DB3C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0001F953 File Offset: 0x0001DB53
		[DisplayName("ID kho vừa kê")]
		[Description("ID kho vừa kê")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng kê thuốc - vật tư tiêu hao")]
		public int IDKho { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001F95C File Offset: 0x0001DB5C
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0001F973 File Offset: 0x0001DB73
		[DisplayName("Tự động thu gọn phiếu CLS")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[Description("Tự động thu gọn phiếu CLS")]
		public bool TudongthugonCLS { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0001F97C File Offset: 0x0001DB7C
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0001F993 File Offset: 0x0001DB93
		[DisplayName("Bắt nhập số ngày điều trị ngoại trú với bệnh nhân BHYT")]
		[Description("Bắt nhập số ngày điều trị ngoại trú với bệnh nhân BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool BatnhapNgaydieutriBHYT { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0001F99C File Offset: 0x0001DB9C
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0001F9B3 File Offset: 0x0001DBB3
		[DisplayName("Bắt nhập số ngày điều trị ngoại trú với bệnh nhân dịch vụ")]
		[Description("Bắt nhập số ngày điều trị ngoại trú với bệnh nhân dịch vụ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool BatnhapNgaydieutriDV { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001F9BC File Offset: 0x0001DBBC
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001F9D3 File Offset: 0x0001DBD3
		[Category("Cấu hình tính năng thăm khám")]
		[DisplayName("Hiển thị chi tiết đơn thuốc theo nhóm trên lưới")]
		[Description("Hiển thị chi tiết đơn thuốc theo nhóm trên lưới")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Hienthinhomthuoc { get; set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001F9DC File Offset: 0x0001DBDC
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001F9F3 File Offset: 0x0001DBF3
		[Browsable(true)]
		[Category("Cấu hình tính năng thăm khám")]
		[DisplayName("Hỏi trước khi xóa thuốc")]
		[ReadOnly(false)]
		[Description("Luôn hỏi người dùng khi thực hiện thao tác xóa thuốc")]
		public bool Hoitruockhixoathuoc { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001F9FC File Offset: 0x0001DBFC
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001FA13 File Offset: 0x0001DC13
		[Description("True=Hiển thị thông tin Bệnh nhân ngay sau khi Click chuột. False=Phải nhấn nút chọn")]
		[DisplayName("Xem ngay sau khi click chuột")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool ViewAfterClick { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001FA1C File Offset: 0x0001DC1C
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0001FA33 File Offset: 0x0001DC33
		[Browsable(true)]
		[Description("Tự động load sổ tay bác sĩ theo thuốc được chọn nếu BS lưu sổ tay")]
		[Category("Cấu hình tính năng thăm khám")]
		[DisplayName("Tự động load sổ tay bác sĩ")]
		[ReadOnly(false)]
		public bool AutoLoadMemo { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001FA3C File Offset: 0x0001DC3C
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001FA53 File Offset: 0x0001DC53
		[DisplayName("Thêm CLS ngay sau khi chọn")]
		[ReadOnly(false)]
		[Description("Thêm CLS ngay sau khi chọn")]
		[Browsable(true)]
		[Category("Cấu hình tính năng thăm khám")]
		public bool Chidinhnhanh { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001FA5C File Offset: 0x0001DC5C
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0001FA73 File Offset: 0x0001DC73
		[Description("Cho phép in đơn thuốc khi tạo đơn")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng thăm khám")]
		[DisplayName("Cho phép in đơn thuốc khi tạo đơn")]
		public bool ChophepIndonthuoc { get; set; }
	}
}
