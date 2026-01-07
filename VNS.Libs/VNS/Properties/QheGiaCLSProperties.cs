using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000072 RID: 114
	public class QheGiaCLSProperties
	{
		// Token: 0x06000361 RID: 865 RVA: 0x0001CDA4 File Offset: 0x0001AFA4
		public QheGiaCLSProperties()
		{
			this.TudongDieuChinhGiaPTTT = false;
			this.TudongDieuChinhGiaDichVu = false;
			this.TudongDieuChinhGiaBHYT = true;
			this.TieudeBaocaoGiaCls = "GIÁ DỊCH VỤ CẬN LÂM SÀNG";
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0001CDEB File Offset: 0x0001AFEB
		[Category("Cấu hình giá CLS")]
		[Description("Tiêu đề in giá CLS")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Tiêu đề in giá CLS")]
		public string TieudeBaocaoGiaCls { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0001CDF4 File Offset: 0x0001AFF4
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0001CE0B File Offset: 0x0001B00B
		[Description("Tự động điều chỉnh giá. Giá phụ thu trái tuyến BHYT=Giá DV-Giá BHYT")]
		[DisplayName("Tự điều chỉnh giá phụ thu trái tuyến")]
		[ReadOnly(false)]
		[Category("Cấu hình giá CLS")]
		[Browsable(true)]
		public bool TudongDieuChinhGiaPTTT { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0001CE14 File Offset: 0x0001B014
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0001CE2B File Offset: 0x0001B02B
		[ReadOnly(false)]
		[DisplayName("Tự điều chỉnh giá Dịch vụ")]
		[Browsable(true)]
		[Category("Cấu hình giá CLS")]
		[Description("Tự động điều chỉnh giá Dịch vụ. Giá Dịch vụ của một dịch vụ trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		public bool TudongDieuChinhGiaDichVu { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0001CE34 File Offset: 0x0001B034
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0001CE4B File Offset: 0x0001B04B
		[ReadOnly(false)]
		[Category("Cấu hình giá CLS")]
		[DisplayName("Tự điều chỉnh giá BHYT")]
		[Description("Tự động điều chỉnh giá BHYT. Giá BHYT của một dịch vụ trong toàn viện là giống nhau nếu chỉnh sửa giá tại bất kỳ khoa khám chữa bệnh nào")]
		[Browsable(true)]
		public bool TudongDieuChinhGiaBHYT { get; set; }
	}
}
