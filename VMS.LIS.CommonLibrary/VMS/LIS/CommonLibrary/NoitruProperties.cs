using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000064 RID: 100
	public class NoitruProperties
	{
		// Token: 0x060003FA RID: 1018 RVA: 0x00020954 File Offset: 0x0001EB54
		public NoitruProperties()
		{
			this.InphieuNhapvienNgaysaukhiNhapvien = true;
			this.ThoatNgaysaukhiNhapvienthanhcong = true;
			this.Songaysaochep = 0;
			this.Saochepngaytruocdo = true;
			this.HienthithuocControngkho = true;
			this.ViewOnClick = false;
			this.Hienthitatcaphieudieutrikhisaochep = true;
			this.Songayhienthi = -1;
			this.SaochepVTTH = false;
			this.SaochepThuoc = false;
			this.SaochepYLenh = false;
			this.SaochepCLS = false;
			this.SaochepDinhDuong = false;
			this.InsaukhiLuu = true;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x000209DC File Offset: 0x0001EBDC
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x000209F3 File Offset: 0x0001EBF3
		[Browsable(false)]
		[ReadOnly(false)]
		[DisplayName("In sau khi lưu")]
		[Category("Cấu hình tạm ứng")]
		[Description("In sau khi lưu")]
		public bool InsaukhiLuu { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x000209FC File Offset: 0x0001EBFC
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x00020A13 File Offset: 0x0001EC13
		[Category("Cấu hình sao chép")]
		[Description("Sao chép VTTH")]
		[ReadOnly(false)]
		[DisplayName("Sao chép VTTH")]
		[Browsable(false)]
		public bool SaochepVTTH { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00020A1C File Offset: 0x0001EC1C
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00020A33 File Offset: 0x0001EC33
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình sao chép")]
		[Description("Sao chép thuốc")]
		[DisplayName("Sao chép thuốc")]
		public bool SaochepThuoc { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00020A3C File Offset: 0x0001EC3C
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00020A53 File Offset: 0x0001EC53
		[DisplayName("Sao chép Y lệnh")]
		[Category("Cấu hình sao chép")]
		[Description("Sao chép Y lệnh")]
		[Browsable(false)]
		[ReadOnly(false)]
		public bool SaochepYLenh { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00020A5C File Offset: 0x0001EC5C
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00020A73 File Offset: 0x0001EC73
		[DisplayName("Sao chép CLS")]
		[Category("Cấu hình sao chép")]
		[Description("Sao chép CLS")]
		[Browsable(false)]
		[ReadOnly(false)]
		public bool SaochepCLS { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00020A7C File Offset: 0x0001EC7C
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00020A93 File Offset: 0x0001EC93
		[Category("Cấu hình sao chép")]
		[Browsable(false)]
		[Description("Sao chép phiếu dinh dưỡng")]
		[DisplayName("Sao chép phiếu dinh dưỡng")]
		[ReadOnly(false)]
		public bool SaochepDinhDuong { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00020A9C File Offset: 0x0001EC9C
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00020AB3 File Offset: 0x0001ECB3
		[Category("Cấu hình Phiếu điều trị")]
		[DisplayName("Số ngày hiển thị phiếu điều trị")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Số ngày điều trị hiển thị trên lưới Phiếu điều trị kể từ ngày hiện tại trở về trước(<=0 nghĩa là hiển thị tất cả)")]
		public int Songayhienthi { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00020ABC File Offset: 0x0001ECBC
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00020AD3 File Offset: 0x0001ECD3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("Hiển thị tất cả phiếu điều trị của bệnh nhân khi tìm kiếm phiếu điều trị trong chức năng sao chép. Bạn có thể chọn/hủy mục Hiển thị tất cả trong chức năng sap chép phiếu điều trị")]
		[DisplayName("Hiển thị tất cả phiếu điều trị khi sao chép")]
		public bool Hienthitatcaphieudieutrikhisaochep { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00020ADC File Offset: 0x0001ECDC
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00020AF3 File Offset: 0x0001ECF3
		[Category("Cấu hình Phiếu điều trị")]
		[DisplayName("Hiển thị thông tin phiếu điều trị ngay sau khi chọn")]
		[Description("Hiển thị thông tin phiếu điều trị ngay sau khi chọn trên lưới không cần bấm vào nút Hiển thị(hình kính lúp)")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool ViewOnClick { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00020AFC File Offset: 0x0001ECFC
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x00020B13 File Offset: 0x0001ED13
		[Browsable(true)]
		[DisplayName("Chỉ hiển thị thuốc còn trong kho để sao chép")]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("true=Chỉ hiển thị thuốc còn trong kho để sao chép")]
		public bool HienthithuocControngkho { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00020B1C File Offset: 0x0001ED1C
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00020B33 File Offset: 0x0001ED33
		[DisplayName("Số ngày sao chép khi sử dụng menu sao chép cls+đơn thuốc")]
		[Description("Số ngày sao chép khi sử dụng menu sao chép cls+đơn thuốc(Nếu để giá trị=0 có nghĩa là sẽ hiển thị tất cả các ngày điều trị khác ngày đang chọn)")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		public int Songaysaochep { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00020B3C File Offset: 0x0001ED3C
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00020B53 File Offset: 0x0001ED53
		[DisplayName("Chỉ sao chép các ngày trước ngày lập phiếu đang chọn")]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("true=Chỉ sao chép các ngày trước ngày lập phiếu đang chọn. False=Không phân biệt ngày trước hoặc sau")]
		[Browsable(true)]
		public bool Saochepngaytruocdo { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00020B5C File Offset: 0x0001ED5C
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00020B73 File Offset: 0x0001ED73
		[DisplayName("In phiếu nhập viện ngay sau khi nhập viện")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình nội trú")]
		[Description("Tự đôngk in phiếu nhập viện ngay sau khi nhập viện tại chức năng thăm khám")]
		public bool InphieuNhapvienNgaysaukhiNhapvien { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00020B7C File Offset: 0x0001ED7C
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00020B93 File Offset: 0x0001ED93
		[DisplayName("Thoát form nhập viện ngay sau khi nhấn nút nhập viện thành công")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình nội trú")]
		[Description("Thoát form nhập viện ngay sau khi nhấn nút nhập viện thành công")]
		public bool ThoatNgaysaukhiNhapvienthanhcong { get; set; }
	}
}
