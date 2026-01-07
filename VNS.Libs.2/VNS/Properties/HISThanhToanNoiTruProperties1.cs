using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200001E RID: 30
	public class HISThanhToanNoiTruProperties1
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00006248 File Offset: 0x00004448
		public HISThanhToanNoiTruProperties1()
		{
			this.IsDalinh = false;
			this.IsGhepNgoaiTru = true;
			this.IsThanhToanRaVien = true;
			this.ThanhToanlaRaVien = true;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00006274 File Offset: 0x00004474
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0000628B File Offset: 0x0000448B
		[ReadOnly(false)]
		[DisplayName("Những dịch vụ nội trú đã dùng xác nhận")]
		[Browsable(true)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho phép thanh toán nội trú những dịch vụ đã dùng đã xác nhận")]
		public bool IsDalinh { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00006294 File Offset: 0x00004494
		// (set) Token: 0x06000284 RID: 644 RVA: 0x000062AB File Offset: 0x000044AB
		[Browsable(true)]
		[Description("Cấu hình cho phép in ghép cả ngoại trú của BHYT")]
		[DisplayName("In ghép của bảo hiểm y tế ngoại trú vào nội trú")]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		public bool IsGhepNgoaiTru { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000285 RID: 645 RVA: 0x000062B4 File Offset: 0x000044B4
		// (set) Token: 0x06000286 RID: 646 RVA: 0x000062CB File Offset: 0x000044CB
		[ReadOnly(false)]
		[Description("Cấu hình cho phép in ghép cả ngoại trú của BHYT")]
		[Browsable(true)]
		[DisplayName("In ghép của bảo hiểm y tế ngoại trú vào nội trú")]
		[Category("Cấu Hình thanh toán nội trú ")]
		public bool IsThanhToanRaVien { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000287 RID: 647 RVA: 0x000062D4 File Offset: 0x000044D4
		// (set) Token: 0x06000288 RID: 648 RVA: 0x000062EB File Offset: 0x000044EB
		[ReadOnly(false)]
		[Description("Cấu hình cho thanh toán là bật trạng thái lên 3")]
		[Category("Cấu Hình thanh toán nội trú ")]
		[DisplayName("Thanh toán bật trạng thái bệnh nhân lên 3")]
		[Browsable(true)]
		public bool ThanhToanlaRaVien { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000062F4 File Offset: 0x000044F4
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000630B File Offset: 0x0000450B
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Hoàn ứng là ra viện luôn bật trạng thái lên 3")]
		[Browsable(true)]
		[DisplayName("Hoàn ứng bật trạng thái ra viện lên là 3")]
		[ReadOnly(false)]
		public bool HoanUngLaRaVien { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00006314 File Offset: 0x00004514
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000632B File Offset: 0x0000452B
		[DisplayName("Tự động chuyển thanh toán khi in phôi")]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Browsable(true)]
		[Description("Tự động chuyển thanh toán khi in phôi")]
		[ReadOnly(false)]
		public bool IsInPhoiChuyenThanhToan { get; set; }
	}
}
