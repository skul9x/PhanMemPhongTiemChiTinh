using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000079 RID: 121
	public class HISCLSProperties
	{
		// Token: 0x060003DF RID: 991 RVA: 0x0001D834 File Offset: 0x0001BA34
		public HISCLSProperties()
		{
			this.IsChuyenCLS = true;
			this.MaDTTuDong = "DV";
			this.GiaCLSNOITRU = "THEOKHOA";
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0001D860 File Offset: 0x0001BA60
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0001D877 File Offset: 0x0001BA77
		[Browsable(true)]
		[DisplayName("Cho phép chuyển cận lâm sàng")]
		[ReadOnly(false)]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		[Description("Cho phép chuyển cận lâm sàng mới cho phép thực hiện ")]
		public bool IsChuyenCLS { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0001D880 File Offset: 0x0001BA80
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0001D897 File Offset: 0x0001BA97
		[DisplayName("Mã đối tượng cho phép chuyển cận ngay khi thanh toán")]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		[Description("Mã đối tượng khai báo ngăn cách nhau dấu phẩy, mã đối tượng sẽ được chuyển cận sang cận lâm sang ngay ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string MaDTTuDong { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0001D8A0 File Offset: 0x0001BAA0
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0001D8B7 File Offset: 0x0001BAB7
		[Category("Cấu hình lấy giá CLS nội trú ")]
		[Description("Lấy giá CLS. THEOKHOA: giá cls tính theo khoa đang sử dụng. KKB: giá theo Khoa khám bênh. KYC: giá theo Khoa Yêu cầu... ")]
		[DisplayName("Giá cận lâm sàng khoa nội trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string GiaCLSNOITRU { get; set; }
	}
}
