using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000013 RID: 19
	public class HISCLSProperties
	{
		// Token: 0x06000158 RID: 344 RVA: 0x000049FC File Offset: 0x00002BFC
		public HISCLSProperties()
		{
			this.IsChuyenCLS = true;
			this.MaDTTuDong = "DV";
			this.GiaCLSNOITRU = "THEOKHOA";
			this.InsertAfterSelectGroup = true;
			this.ThoatSauKhiLuu = true;
			this.InNgaySauKhiLuu = false;
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00004A4C File Offset: 0x00002C4C
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00004A63 File Offset: 0x00002C63
		[ReadOnly(false)]
		[DisplayName("Cho phép thêm chỉ định chi tiết ngay sau khi chọn nhóm")]
		[Description("true=Cho phép thêm chỉ định chi tiết ngay sau khi chọn nhóm.False= phải nhấn chấp nhận mới thêm chi tiết chỉ định")]
		[Browsable(true)]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		public bool InsertAfterSelectGroup { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00004A6C File Offset: 0x00002C6C
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00004A83 File Offset: 0x00002C83
		[Browsable(true)]
		[Description("Cho phép thoát Form ngay sau khi lưu")]
		[Category("Cấu hình lưu chỉ định ")]
		[DisplayName("Cho phép thoát Form ngay sau khi lưu")]
		[ReadOnly(false)]
		public bool ThoatSauKhiLuu { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00004A8C File Offset: 0x00002C8C
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00004AA3 File Offset: 0x00002CA3
		[DisplayName("Cho phép in chỉ định ngay sau khi lưu")]
		[ReadOnly(false)]
		[Description("Cho phép in chỉ định ngay sau khi lưu")]
		[Browsable(true)]
		[Category("Cấu hình lưu chỉ định ")]
		public bool InNgaySauKhiLuu { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00004AAC File Offset: 0x00002CAC
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00004AC3 File Offset: 0x00002CC3
		[Browsable(true)]
		[Description("Cho phép chuyển cận lâm sàng mới cho phép thực hiện ")]
		[DisplayName("Cho phép chuyển cận lâm sàng")]
		[ReadOnly(false)]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		public bool IsChuyenCLS { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00004ACC File Offset: 0x00002CCC
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00004AE3 File Offset: 0x00002CE3
		[Browsable(true)]
		[Description("Mã đối tượng khai báo ngăn cách nhau dấu phẩy, mã đối tượng sẽ được chuyển cận sang cận lâm sang ngay ")]
		[DisplayName("Mã đối tượng cho phép chuyển cận ngay khi thanh toán")]
		[Category("Cấu hình chuyển cận lâm sàng ")]
		[ReadOnly(false)]
		public string MaDTTuDong { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00004AEC File Offset: 0x00002CEC
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00004B03 File Offset: 0x00002D03
		[DisplayName("Giá cận lâm sàng khoa nội trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình lấy giá CLS nội trú ")]
		[Description("Lấy giá CLS. THEOKHOA: giá cls tính theo khoa đang sử dụng. KKB: giá theo Khoa khám bênh. KYC: giá theo Khoa Yêu cầu... ")]
		public string GiaCLSNOITRU { get; set; }
	}
}
