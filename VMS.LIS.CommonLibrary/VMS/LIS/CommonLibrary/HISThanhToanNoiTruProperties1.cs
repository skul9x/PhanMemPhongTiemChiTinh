using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200007C RID: 124
	public class HISThanhToanNoiTruProperties1
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x00023390 File Offset: 0x00021590
		public HISThanhToanNoiTruProperties1()
		{
			this.IsDalinh = false;
			this.IsGhepNgoaiTru = true;
			this.IsThanhToanRaVien = true;
			this.ThanhToanlaRaVien = true;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x000233BC File Offset: 0x000215BC
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x000233D3 File Offset: 0x000215D3
		[Category("Cấu Hình thanh toán nội trú ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cấu hình cho phép thanh toán nội trú những dịch vụ đã dùng đã xác nhận")]
		[DisplayName("Những dịch vụ nội trú đã dùng xác nhận")]
		public bool IsDalinh { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000233DC File Offset: 0x000215DC
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000233F3 File Offset: 0x000215F3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho phép in ghép cả ngoại trú của BHYT")]
		[DisplayName("In ghép của bảo hiểm y tế ngoại trú vào nội trú")]
		public bool IsGhepNgoaiTru { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000233FC File Offset: 0x000215FC
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x00023413 File Offset: 0x00021613
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho phép in ghép cả ngoại trú của BHYT")]
		[DisplayName("In ghép của bảo hiểm y tế ngoại trú vào nội trú")]
		public bool IsThanhToanRaVien { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0002341C File Offset: 0x0002161C
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00023433 File Offset: 0x00021633
		[Category("Cấu Hình thanh toán nội trú ")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cấu hình cho thanh toán là bật trạng thái lên 3")]
		[DisplayName("Thanh toán bật trạng thái bệnh nhân lên 3")]
		public bool ThanhToanlaRaVien { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0002343C File Offset: 0x0002163C
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00023453 File Offset: 0x00021653
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Hoàn ứng là ra viện luôn bật trạng thái lên 3")]
		[DisplayName("Hoàn ứng bật trạng thái ra viện lên là 3")]
		public bool HoanUngLaRaVien { get; set; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0002345C File Offset: 0x0002165C
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00023473 File Offset: 0x00021673
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Tự động chuyển thanh toán khi in phôi")]
		[DisplayName("Tự động chuyển thanh toán khi in phôi")]
		public bool IsInPhoiChuyenThanhToan { get; set; }
	}
}
