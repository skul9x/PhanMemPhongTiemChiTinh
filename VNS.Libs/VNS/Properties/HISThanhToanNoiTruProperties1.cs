using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000080 RID: 128
	public class HISThanhToanNoiTruProperties1
	{
		// Token: 0x060004C3 RID: 1219 RVA: 0x0001EA8C File Offset: 0x0001CC8C
		public HISThanhToanNoiTruProperties1()
		{
			this.IsDalinh = false;
			this.IsGhepNgoaiTru = true;
			this.IsThanhToanRaVien = true;
			this.ThanhToanlaRaVien = true;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001EAB8 File Offset: 0x0001CCB8
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0001EACF File Offset: 0x0001CCCF
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Những dịch vụ nội trú đã dùng xác nhận")]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho phép thanh toán nội trú những dịch vụ đã dùng đã xác nhận")]
		public bool IsDalinh { get; set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001EAD8 File Offset: 0x0001CCD8
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0001EAEF File Offset: 0x0001CCEF
		[Browsable(true)]
		[DisplayName("In ghép của bảo hiểm y tế ngoại trú vào nội trú")]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho phép in ghép cả ngoại trú của BHYT")]
		public bool IsGhepNgoaiTru { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001EAF8 File Offset: 0x0001CCF8
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001EB0F File Offset: 0x0001CD0F
		[DisplayName("In ghép của bảo hiểm y tế ngoại trú vào nội trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho phép in ghép cả ngoại trú của BHYT")]
		public bool IsThanhToanRaVien { get; set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001EB18 File Offset: 0x0001CD18
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0001EB2F File Offset: 0x0001CD2F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Cấu hình cho thanh toán là bật trạng thái lên 3")]
		[DisplayName("Thanh toán bật trạng thái bệnh nhân lên 3")]
		public bool ThanhToanlaRaVien { get; set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0001EB38 File Offset: 0x0001CD38
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x0001EB4F File Offset: 0x0001CD4F
		[DisplayName("Hoàn ứng bật trạng thái ra viện lên là 3")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Hoàn ứng là ra viện luôn bật trạng thái lên 3")]
		public bool HoanUngLaRaVien { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001EB58 File Offset: 0x0001CD58
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x0001EB6F File Offset: 0x0001CD6F
		[DisplayName("Tự động chuyển thanh toán khi in phôi")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu Hình thanh toán nội trú ")]
		[Description("Tự động chuyển thanh toán khi in phôi")]
		public bool IsInPhoiChuyenThanhToan { get; set; }
	}
}
