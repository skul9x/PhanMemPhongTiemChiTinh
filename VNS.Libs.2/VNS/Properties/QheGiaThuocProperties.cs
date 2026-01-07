using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200000D RID: 13
	public class QheGiaThuocProperties
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x0000401C File Offset: 0x0000221C
		public QheGiaThuocProperties()
		{
			this.TudongDieuChinhGiaPTTT = false;
			this.TudongDieuChinhGiaDichVu = false;
			this.TudongDieuChinhGiaBHYT = true;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00004040 File Offset: 0x00002240
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00004057 File Offset: 0x00002257
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[Description("Tự động điều chỉnh giá. Giá phụ thu trái tuyến BHYT=Giá DV-Giá BHYT")]
		[DisplayName("Tự điều chỉnh giá phụ thu trái tuyến")]
		public bool TudongDieuChinhGiaPTTT { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00004060 File Offset: 0x00002260
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00004077 File Offset: 0x00002277
		[Description("Tự động điều chỉnh giá Dịch vụ. Giá Dịch vụ của một thuốc trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		[ReadOnly(false)]
		[DisplayName("Tự điều chỉnh giá Dịch vụ")]
		[Category("Cấu hình ứng dụng")]
		[Browsable(true)]
		public bool TudongDieuChinhGiaDichVu { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004080 File Offset: 0x00002280
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00004097 File Offset: 0x00002297
		[DisplayName("Tự điều chỉnh giá BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("Tự động điều chỉnh giá BHYT. Giá BHYT của một thuốc trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaBHYT { get; set; }
	}
}
