using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000006 RID: 6
	public class NoitruProperties
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000035C4 File Offset: 0x000017C4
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000364C File Offset: 0x0000184C
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003663 File Offset: 0x00001863
		[ReadOnly(false)]
		[Browsable(false)]
		[Category("Cấu hình tạm ứng")]
		[Description("In sau khi lưu")]
		[DisplayName("In sau khi lưu")]
		public bool InsaukhiLuu { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000366C File Offset: 0x0000186C
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003683 File Offset: 0x00001883
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình sao chép")]
		[Description("Sao chép VTTH")]
		[DisplayName("Sao chép VTTH")]
		public bool SaochepVTTH { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000368C File Offset: 0x0000188C
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000036A3 File Offset: 0x000018A3
		[ReadOnly(false)]
		[Browsable(false)]
		[Category("Cấu hình sao chép")]
		[Description("Sao chép thuốc")]
		[DisplayName("Sao chép thuốc")]
		public bool SaochepThuoc { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000036AC File Offset: 0x000018AC
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000036C3 File Offset: 0x000018C3
		[Description("Sao chép Y lệnh")]
		[ReadOnly(false)]
		[DisplayName("Sao chép Y lệnh")]
		[Browsable(false)]
		[Category("Cấu hình sao chép")]
		public bool SaochepYLenh { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000036CC File Offset: 0x000018CC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000036E3 File Offset: 0x000018E3
		[ReadOnly(false)]
		[DisplayName("Sao chép CLS")]
		[Browsable(false)]
		[Category("Cấu hình sao chép")]
		[Description("Sao chép CLS")]
		public bool SaochepCLS { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000036EC File Offset: 0x000018EC
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003703 File Offset: 0x00001903
		[Browsable(false)]
		[Category("Cấu hình sao chép")]
		[ReadOnly(false)]
		[Description("Sao chép phiếu dinh dưỡng")]
		[DisplayName("Sao chép phiếu dinh dưỡng")]
		public bool SaochepDinhDuong { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000370C File Offset: 0x0000190C
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003723 File Offset: 0x00001923
		[Category("Cấu hình Phiếu điều trị")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Số ngày điều trị hiển thị trên lưới Phiếu điều trị kể từ ngày hiện tại trở về trước(<=0 nghĩa là hiển thị tất cả)")]
		[DisplayName("Số ngày hiển thị phiếu điều trị")]
		public int Songayhienthi { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000372C File Offset: 0x0000192C
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003743 File Offset: 0x00001943
		[Category("Cấu hình Phiếu điều trị")]
		[DisplayName("Hiển thị tất cả phiếu điều trị khi sao chép")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Hiển thị tất cả phiếu điều trị của bệnh nhân khi tìm kiếm phiếu điều trị trong chức năng sao chép. Bạn có thể chọn/hủy mục Hiển thị tất cả trong chức năng sap chép phiếu điều trị")]
		public bool Hienthitatcaphieudieutrikhisaochep { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000374C File Offset: 0x0000194C
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003763 File Offset: 0x00001963
		[Browsable(true)]
		[Category("Cấu hình Phiếu điều trị")]
		[ReadOnly(false)]
		[DisplayName("Hiển thị thông tin phiếu điều trị ngay sau khi chọn")]
		[Description("Hiển thị thông tin phiếu điều trị ngay sau khi chọn trên lưới không cần bấm vào nút Hiển thị(hình kính lúp)")]
		public bool ViewOnClick { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000376C File Offset: 0x0000196C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00003783 File Offset: 0x00001983
		[Description("true=Chỉ hiển thị thuốc còn trong kho để sao chép")]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[DisplayName("Chỉ hiển thị thuốc còn trong kho để sao chép")]
		[Browsable(true)]
		public bool HienthithuocControngkho { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000378C File Offset: 0x0000198C
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000037A3 File Offset: 0x000019A3
		[Category("Cấu hình Phiếu điều trị")]
		[Description("Số ngày sao chép khi sử dụng menu sao chép cls+đơn thuốc(Nếu để giá trị=0 có nghĩa là sẽ hiển thị tất cả các ngày điều trị khác ngày đang chọn)")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Số ngày sao chép khi sử dụng menu sao chép cls+đơn thuốc")]
		public int Songaysaochep { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000037AC File Offset: 0x000019AC
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000037C3 File Offset: 0x000019C3
		[DisplayName("Chỉ sao chép các ngày trước ngày lập phiếu đang chọn")]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("true=Chỉ sao chép các ngày trước ngày lập phiếu đang chọn. False=Không phân biệt ngày trước hoặc sau")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool Saochepngaytruocdo { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000037CC File Offset: 0x000019CC
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000037E3 File Offset: 0x000019E3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("In phiếu nhập viện ngay sau khi nhập viện")]
		[Description("Tự đôngk in phiếu nhập viện ngay sau khi nhập viện tại chức năng thăm khám")]
		[Category("Cấu hình nội trú")]
		public bool InphieuNhapvienNgaysaukhiNhapvien { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000037EC File Offset: 0x000019EC
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00003803 File Offset: 0x00001A03
		[Description("Thoát form nhập viện ngay sau khi nhấn nút nhập viện thành công")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình nội trú")]
		[DisplayName("Thoát form nhập viện ngay sau khi nhấn nút nhập viện thành công")]
		public bool ThoatNgaysaukhiNhapvienthanhcong { get; set; }
	}
}
