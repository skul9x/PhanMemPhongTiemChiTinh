using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000073 RID: 115
	public class QheGiaThuocProperties
	{
		// Token: 0x0600036A RID: 874 RVA: 0x0001CE54 File Offset: 0x0001B054
		public QheGiaThuocProperties()
		{
			this.TudongDieuChinhGiaPTTT = false;
			this.TudongDieuChinhGiaDichVu = false;
			this.TudongDieuChinhGiaBHYT = true;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0001CE78 File Offset: 0x0001B078
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0001CE8F File Offset: 0x0001B08F
		[Category("Cấu hình ứng dụng")]
		[Description("Tự động điều chỉnh giá. Giá phụ thu trái tuyến BHYT=Giá DV-Giá BHYT")]
		[DisplayName("Tự điều chỉnh giá phụ thu trái tuyến")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool TudongDieuChinhGiaPTTT { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0001CE98 File Offset: 0x0001B098
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0001CEAF File Offset: 0x0001B0AF
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[DisplayName("Tự điều chỉnh giá Dịch vụ")]
		[Description("Tự động điều chỉnh giá Dịch vụ. Giá Dịch vụ của một thuốc trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaDichVu { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0001CEB8 File Offset: 0x0001B0B8
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0001CECF File Offset: 0x0001B0CF
		[DisplayName("Tự điều chỉnh giá BHYT")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("Tự động điều chỉnh giá BHYT. Giá BHYT của một thuốc trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaBHYT { get; set; }
	}
}
