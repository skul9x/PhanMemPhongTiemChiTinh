using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200000C RID: 12
	public class QheGiaCLSProperties
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00003F6C File Offset: 0x0000216C
		public QheGiaCLSProperties()
		{
			this.TudongDieuChinhGiaPTTT = false;
			this.TudongDieuChinhGiaDichVu = false;
			this.TudongDieuChinhGiaBHYT = true;
			this.TieudeBaocaoGiaCls = "GIÁ DỊCH VỤ CẬN LÂM SÀNG";
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003F9C File Offset: 0x0000219C
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00003FB3 File Offset: 0x000021B3
		[Description("Tiêu đề in giá CLS")]
		[ReadOnly(false)]
		[Category("Cấu hình giá CLS")]
		[Browsable(true)]
		[DisplayName("Tiêu đề in giá CLS")]
		public string TieudeBaocaoGiaCls { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00003FBC File Offset: 0x000021BC
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00003FD3 File Offset: 0x000021D3
		[DisplayName("Tự điều chỉnh giá phụ thu trái tuyến")]
		[ReadOnly(false)]
		[Description("Tự động điều chỉnh giá. Giá phụ thu trái tuyến BHYT=Giá DV-Giá BHYT")]
		[Browsable(true)]
		[Category("Cấu hình giá CLS")]
		public bool TudongDieuChinhGiaPTTT { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00003FDC File Offset: 0x000021DC
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00003FF3 File Offset: 0x000021F3
		[DisplayName("Tự điều chỉnh giá Dịch vụ")]
		[ReadOnly(false)]
		[Category("Cấu hình giá CLS")]
		[Browsable(true)]
		[Description("Tự động điều chỉnh giá Dịch vụ. Giá Dịch vụ của một dịch vụ trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaDichVu { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00003FFC File Offset: 0x000021FC
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00004013 File Offset: 0x00002213
		[DisplayName("Tự điều chỉnh giá BHYT")]
		[Browsable(true)]
		[Category("Cấu hình giá CLS")]
		[ReadOnly(false)]
		[Description("Tự động điều chỉnh giá BHYT. Giá BHYT của một dịch vụ trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaBHYT { get; set; }
	}
}
