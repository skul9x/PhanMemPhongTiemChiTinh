using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200006B RID: 107
	public class QheGiaThuocProperties
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x000212FC File Offset: 0x0001F4FC
		public QheGiaThuocProperties()
		{
			this.TudongDieuChinhGiaPTTT = false;
			this.TudongDieuChinhGiaDichVu = false;
			this.TudongDieuChinhGiaBHYT = true;
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x00021320 File Offset: 0x0001F520
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00021337 File Offset: 0x0001F537
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[Description("Tự động điều chỉnh giá. Giá phụ thu trái tuyến BHYT=Giá DV-Giá BHYT")]
		[DisplayName("Tự điều chỉnh giá phụ thu trái tuyến")]
		[ReadOnly(false)]
		public bool TudongDieuChinhGiaPTTT { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00021340 File Offset: 0x0001F540
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00021357 File Offset: 0x0001F557
		[DisplayName("Tự điều chỉnh giá Dịch vụ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("Tự động điều chỉnh giá Dịch vụ. Giá Dịch vụ của một thuốc trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaDichVu { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00021360 File Offset: 0x0001F560
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00021377 File Offset: 0x0001F577
		[Description("Tự động điều chỉnh giá BHYT. Giá BHYT của một thuốc trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Browsable(true)]
		[DisplayName("Tự điều chỉnh giá BHYT")]
		public bool TudongDieuChinhGiaBHYT { get; set; }
	}
}
