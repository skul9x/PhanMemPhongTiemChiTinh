using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200006F RID: 111
	public class NoitruProperties
	{
		// Token: 0x06000334 RID: 820 RVA: 0x0001CA1C File Offset: 0x0001AC1C
		public NoitruProperties()
		{
			this.InphieuNhapvienNgaysaukhiNhapvien = true;
			this.ThoatNgaysaukhiNhapvienthanhcong = true;
			this.HienthiKhoatheonguoidung = false;
			this.Xoakhihuygiuong = false;
			this.Sogiotinh = 5;
			this.Tinh1Ngayneunhohon24h = true;
			this.Songaysaochep = 0;
			this.Saochepngaytruocdo = true;
			this.HienthithuocControngkho = true;
			this.ChonBacsi = true;
			this.ViewOnClick = false;
			this.HienthiPhieudieutritheokhoa = false;
			this.Hienthitatcaphieudieutrikhisaochep = true;
			this.Chophepchonkhoanoitrudieutri = false;
			this.Songayhienthi = -1;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0001CAAC File Offset: 0x0001ACAC
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0001CAC3 File Offset: 0x0001ACC3
		[Browsable(true)]
		[DisplayName("Cho phép chọn khoa nội trú khi lập phiếu điều trị")]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("Cho phép chọn khoa nội trú khi lập phiếu điều trị. Nếu không sẽ chỉ hiển thị đúng khoa của Bệnh nhân đang nằm(nếu đã phân buồng giường) hoặc khoa cấu hình theo máy(Nếu chưa phân buồng giường)")]
		public bool Chophepchonkhoanoitrudieutri { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0001CACC File Offset: 0x0001ACCC
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0001CAE3 File Offset: 0x0001ACE3
		[DisplayName("Số ngày hiển thị phiếu điều trị")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("Số ngày điều trị hiển thị trên lưới Phiếu điều trị kể từ ngày hiện tại trở về trước(<=0 nghĩa là hiển thị tất cả)")]
		public int Songayhienthi { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0001CAEC File Offset: 0x0001ACEC
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0001CB03 File Offset: 0x0001AD03
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Hiển thị tất cả phiếu điều trị của bệnh nhân khi tìm kiếm phiếu điều trị trong chức năng sao chép. Bạn có thể chọn/hủy mục Hiển thị tất cả trong chức năng sap chép phiếu điều trị")]
		[DisplayName("Hiển thị tất cả phiếu điều trị khi sao chép")]
		[Category("Cấu hình Phiếu điều trị")]
		public bool Hienthitatcaphieudieutrikhisaochep { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0001CB0C File Offset: 0x0001AD0C
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0001CB23 File Offset: 0x0001AD23
		[Description("Hiển thị thông tin phiếu điều trị ngay sau khi chọn trên lưới không cần bấm vào nút Hiển thị(hình kính lúp)")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Hiển thị thông tin phiếu điều trị ngay sau khi chọn")]
		[Category("Cấu hình Phiếu điều trị")]
		public bool ViewOnClick { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0001CB2C File Offset: 0x0001AD2C
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0001CB43 File Offset: 0x0001AD43
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("true=Bắt nhập bác sĩ điều trị khi lập phiếu điều trị")]
		[DisplayName("Bắt nhập bác sĩ điều trị")]
		[Browsable(true)]
		public bool ChonBacsi { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0001CB4C File Offset: 0x0001AD4C
		// (set) Token: 0x06000340 RID: 832 RVA: 0x0001CB63 File Offset: 0x0001AD63
		[DisplayName("Hiển thị phiếu theo khoa")]
		[Description("true=Hiển thị phiếu theo khoa. false= Hiển thị cả phiếu điều trị của khoa khác")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Phiếu điều trị")]
		public bool HienthiPhieudieutritheokhoa { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0001CB83 File Offset: 0x0001AD83
		[DisplayName("Chỉ hiển thị thuốc còn trong kho để sao chép")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("true=Chỉ hiển thị thuốc còn trong kho để sao chép")]
		public bool HienthithuocControngkho { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0001CB8C File Offset: 0x0001AD8C
		// (set) Token: 0x06000344 RID: 836 RVA: 0x0001CBA3 File Offset: 0x0001ADA3
		[Category("Cấu hình Phiếu điều trị")]
		[Description("Số ngày sao chép khi sử dụng menu sao chép cls+đơn thuốc(Nếu để giá trị=0 có nghĩa là sẽ hiển thị tất cả các ngày điều trị khác ngày đang chọn)")]
		[DisplayName("Số ngày sao chép khi sử dụng menu sao chép cls+đơn thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		public int Songaysaochep { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0001CBAC File Offset: 0x0001ADAC
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0001CBC3 File Offset: 0x0001ADC3
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình Phiếu điều trị")]
		[Description("true=Chỉ sao chép các ngày trước ngày lập phiếu đang chọn. False=Không phân biệt ngày trước hoặc sau")]
		[DisplayName("Chỉ sao chép các ngày trước ngày lập phiếu đang chọn")]
		public bool Saochepngaytruocdo { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0001CBCC File Offset: 0x0001ADCC
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0001CBE3 File Offset: 0x0001ADE3
		[Category("Cấu hình nội trú")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Số giờ làm tròn 1 ngày khi nằm viện")]
		[DisplayName("Số giờ làm tròn 1 ngày khi nằm viện")]
		public int Sogiotinh { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0001CBEC File Offset: 0x0001ADEC
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0001CC03 File Offset: 0x0001AE03
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình nội trú")]
		[Description("Tính tròn 1 ngày nếu thời gian nằm viện <24 giờ")]
		[DisplayName("Tính tròn 1 ngày nếu thời gian nằm viện <24 giờ")]
		public bool Tinh1Ngayneunhohon24h { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0001CC0C File Offset: 0x0001AE0C
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0001CC23 File Offset: 0x0001AE23
		[DisplayName("Xóa khi hủy giường")]
		[Browsable(true)]
		[Description("Xóa khi hủy giường")]
		[ReadOnly(false)]
		[Category("Cấu hình nội trú")]
		public bool Xoakhihuygiuong { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0001CC2C File Offset: 0x0001AE2C
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0001CC43 File Offset: 0x0001AE43
		[Browsable(true)]
		[Category("Cấu hình nội trú")]
		[DisplayName("Chỉ hiển thị khoa nội trú ứng với khoa nội trú người dùng")]
		[ReadOnly(false)]
		[Description("Chỉ hiển thị khoa nội trú ứng với khoa nội trú người dùng")]
		public bool HienthiKhoatheonguoidung { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0001CC4C File Offset: 0x0001AE4C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0001CC63 File Offset: 0x0001AE63
		[Category("Cấu hình nội trú")]
		[DisplayName("In phiếu nhập viện ngay sau khi nhập viện")]
		[Description("Tự đôngk in phiếu nhập viện ngay sau khi nhập viện tại chức năng thăm khám")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool InphieuNhapvienNgaysaukhiNhapvien { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0001CC6C File Offset: 0x0001AE6C
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0001CC83 File Offset: 0x0001AE83
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Thoát form nhập viện ngay sau khi nhấn nút nhập viện thành công")]
		[Category("Cấu hình nội trú")]
		[Description("Thoát form nhập viện ngay sau khi nhấn nút nhập viện thành công")]
		public bool ThoatNgaysaukhiNhapvienthanhcong { get; set; }
	}
}
