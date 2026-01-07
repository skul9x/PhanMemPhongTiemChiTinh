using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000071 RID: 113
	public class HISCLSProperties
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00021BA0 File Offset: 0x0001FDA0
		public HISCLSProperties()
		{
			this.IsChuyenCLS = true;
			this.MaDTTuDong = "DV";
			this.GiaCLSNOITRU = "THEOKHOA";
			this.InsertAfterSelectGroup = true;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x00021BEB File Offset: 0x0001FDEB
		[Category("Cấu hình chuyển cận lâm sàng ")]
		[Description("true=Cho phép thêm chỉ định chi tiết ngay sau khi chọn nhóm.False= phải nhấn chấp nhận mới thêm chi tiết chỉ định")]
		[DisplayName("Cho phép thêm chỉ định chi tiết ngay sau khi chọn nhóm")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool InsertAfterSelectGroup { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00021BF4 File Offset: 0x0001FDF4
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x00021C0B File Offset: 0x0001FE0B
		[Description("Cho phép chuyển cận lâm sàng mới cho phép thực hiện ")]
		[DisplayName("Cho phép chuyển cận lâm sàng")]
		[ReadOnly(false)]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		[Browsable(true)]
		public bool IsChuyenCLS { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00021C14 File Offset: 0x0001FE14
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x00021C2B File Offset: 0x0001FE2B
		[Description("Mã đối tượng khai báo ngăn cách nhau dấu phẩy, mã đối tượng sẽ được chuyển cận sang cận lâm sang ngay ")]
		[ReadOnly(false)]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		[Browsable(true)]
		[DisplayName("Mã đối tượng cho phép chuyển cận ngay khi thanh toán")]
		public string MaDTTuDong { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00021C34 File Offset: 0x0001FE34
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x00021C4B File Offset: 0x0001FE4B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Giá cận lâm sàng khoa nội trú")]
		[Category("Cấu hình lấy giá CLS nội trú ")]
		[Description("Lấy giá CLS. THEOKHOA: giá cls tính theo khoa đang sử dụng. KKB: giá theo Khoa khám bênh. KYC: giá theo Khoa Yêu cầu... ")]
		public string GiaCLSNOITRU { get; set; }
	}
}
