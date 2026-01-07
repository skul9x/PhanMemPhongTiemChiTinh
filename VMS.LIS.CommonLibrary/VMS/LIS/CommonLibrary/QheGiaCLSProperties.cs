using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200006A RID: 106
	public class QheGiaCLSProperties
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x0002124C File Offset: 0x0001F44C
		public QheGiaCLSProperties()
		{
			this.TudongDieuChinhGiaPTTT = false;
			this.TudongDieuChinhGiaDichVu = false;
			this.TudongDieuChinhGiaBHYT = true;
			this.TieudeBaocaoGiaCls = "GIÁ DỊCH VỤ CẬN LÂM SÀNG";
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0002127C File Offset: 0x0001F47C
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00021293 File Offset: 0x0001F493
		[ReadOnly(false)]
		[Description("Tiêu đề in giá CLS")]
		[DisplayName("Tiêu đề in giá CLS")]
		[Browsable(true)]
		[Category("Cấu hình giá CLS")]
		public string TieudeBaocaoGiaCls { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0002129C File Offset: 0x0001F49C
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x000212B3 File Offset: 0x0001F4B3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tự điều chỉnh giá phụ thu trái tuyến")]
		[Category("Cấu hình giá CLS")]
		[Description("Tự động điều chỉnh giá. Giá phụ thu trái tuyến BHYT=Giá DV-Giá BHYT")]
		public bool TudongDieuChinhGiaPTTT { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x000212BC File Offset: 0x0001F4BC
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x000212D3 File Offset: 0x0001F4D3
		[Category("Cấu hình giá CLS")]
		[Description("Tự động điều chỉnh giá Dịch vụ. Giá Dịch vụ của một dịch vụ trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		[DisplayName("Tự điều chỉnh giá Dịch vụ")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool TudongDieuChinhGiaDichVu { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x000212DC File Offset: 0x0001F4DC
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x000212F3 File Offset: 0x0001F4F3
		[ReadOnly(false)]
		[DisplayName("Tự điều chỉnh giá BHYT")]
		[Browsable(true)]
		[Category("Cấu hình giá CLS")]
		[Description("Tự động điều chỉnh giá BHYT. Giá BHYT của một dịch vụ trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaBHYT { get; set; }
	}
}
