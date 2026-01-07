using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000024 RID: 36
	public class MayInProperties
	{
		// Token: 0x0600029C RID: 668 RVA: 0x00006454 File Offset: 0x00004654
		public MayInProperties()
		{
			this.TenMayInPhieuKCB = "";
			this.TenMayInHoadon = "";
			this.TenMayInBienlai = "";
			this.Tenmayincuoicung = "";
			this.PreviewInPhoiBHYT = true;
			this.PreviewInHoadon = true;
			this.PreviewInBienlai = true;
			this.PreviewInDonthuoc = true;
			this.PreviewInCLS = true;
			this.PreviewPhieuKCB = true;
			this.PreviewInTomtatDieutriNgoaitru = true;
			this.PreviewPhieuTamung = true;
			this.CoGiayInBienlai = Papersize.A4;
			this.CoGiayInTomtatDieutriNgoaitru = Papersize.A4;
			this.CoGiayInDonthuoc = Papersize.A4;
			this.CoGiayInCLS = Papersize.A4;
			this.CoGiayInPhieuKCB = Papersize.A4;
			this.CoGiayInBienlaiTaiQuay = Papersize.A4;
			this.KieuInPhieuKCB = KieuIn.Innhiet;
			this.InPhieuKCBsaukhiluu = true;
			this.InHoadonSaukhithanhtoan_KCB = false;
			this.InCLSsaukhiluu = false;
			this.InDonthuocsaukhiluu = false;
			this.mauinhoadon = "mau1";
			this.mauinbienlai = "mau1";
			this.TudonginhoadonSaukhiThanhtoan = true;
			this.TudonginPhieuchiSaukhitratien = true;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000655C File Offset: 0x0000475C
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00006573 File Offset: 0x00004773
		[DisplayName("Tự dộng in phiếu chi sau khi trả tiền")]
		[Category("Cấu hình phiếu chi")]
		[Description("Tự dộng in phiếu chi sau khi trả tiền")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool TudonginPhieuchiSaukhitratien { get; set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000657C File Offset: 0x0000477C
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00006593 File Offset: 0x00004793
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tự dộng in sau khi thanh toán")]
		[Category("Cấu hình tính năng in hóa đơn")]
		[DisplayName("Tự dộng in sau khi thanh toán")]
		public bool TudonginhoadonSaukhiThanhtoan { get; set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000659C File Offset: 0x0000479C
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x000065B3 File Offset: 0x000047B3
		[DisplayName("Mẫu hóa đơn")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[Description("giá trị=mau1 hoặc mau2")]
		public string mauinhoadon { get; set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000065BC File Offset: 0x000047BC
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x000065D3 File Offset: 0x000047D3
		[Description("giá trị=mau1 hoặc mau2")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tính năng in hóa đơn")]
		[DisplayName("Mẫu biên lai")]
		public string mauinbienlai { get; set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000065DC File Offset: 0x000047DC
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x000065F3 File Offset: 0x000047F3
		[DisplayName("In CLS sau khi lưu")]
		[ReadOnly(false)]
		[Description("In CLS sau khi lưu")]
		[Browsable(true)]
		[Category("Cấu hình xác nhận công việc")]
		public bool InCLSsaukhiluu { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000065FC File Offset: 0x000047FC
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00006613 File Offset: 0x00004813
		[Description("In đơn thuốc sau khi lưu")]
		[DisplayName("In đơn thuốc sau khi lưu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xác nhận công việc")]
		public bool InDonthuocsaukhiluu { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000661C File Offset: 0x0000481C
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00006633 File Offset: 0x00004833
		[ReadOnly(false)]
		[DisplayName("In hóa đơn sau khi thanh toán ở chức năng Tiếp đón")]
		[Browsable(true)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In hóa đơn sau khi thanh toán")]
		public bool InHoadonSaukhithanhtoan_KCB { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000663C File Offset: 0x0000483C
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00006653 File Offset: 0x00004853
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình xác nhận công việc")]
		[Description("In phiếu khám ngay sau khi lưu Bệnh nhân")]
		[DisplayName("In phiếu KCB ngay sau khi lưu Bệnh nhân")]
		public bool InPhieuKCBsaukhiluu { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000665C File Offset: 0x0000485C
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00006673 File Offset: 0x00004873
		[DisplayName("Cỡ giấy in tóm tắt điều trị ngoại trú")]
		[Description("Cỡ giấy in tóm tắt điều trị ngoại trú")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		public Papersize CoGiayInTomtatDieutriNgoaitru { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000667C File Offset: 0x0000487C
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00006693 File Offset: 0x00004893
		[Browsable(true)]
		[Description("Cỡ giấy in biên lai")]
		[DisplayName("Cỡ giấy in biên lai")]
		[Category("Cấu hình cỡ giấy")]
		[ReadOnly(false)]
		public Papersize CoGiayInBienlai { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000669C File Offset: 0x0000489C
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x000066B3 File Offset: 0x000048B3
		[DisplayName("Cỡ giấy in biên lai tại quầy")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in biên lai tại quầy")]
		public Papersize CoGiayInBienlaiTaiQuay { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x000066BC File Offset: 0x000048BC
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x000066D3 File Offset: 0x000048D3
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in đơn thuốc")]
		[DisplayName("Cỡ giấy in đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		public Papersize CoGiayInDonthuoc { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x000066DC File Offset: 0x000048DC
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x000066F3 File Offset: 0x000048F3
		[Browsable(true)]
		[DisplayName("Cỡ giấy in cận lâm sàng")]
		[Description("Cỡ giấy in cận lâm sàng")]
		[ReadOnly(false)]
		[Category("Cấu hình cỡ giấy")]
		public Papersize CoGiayInCLS { get; set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000066FC File Offset: 0x000048FC
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00006713 File Offset: 0x00004913
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình cỡ giấy")]
		[Description("Cỡ giấy in phiếu KCB")]
		[DisplayName("Cỡ giấy in phiếu KCB")]
		public Papersize CoGiayInPhieuKCB { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000671C File Offset: 0x0000491C
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00006733 File Offset: 0x00004933
		[Description("Tên máy in nhiệt cho phần phiếu khám hoặc phiếu hóa sinh")]
		[DisplayName("Tên máy in phiếu KCB")]
		[Category("Cấu hình tên máy in")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string TenMayInPhieuKCB { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000673C File Offset: 0x0000493C
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00006753 File Offset: 0x00004953
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tên máy in")]
		[Description("Tên máy in hóa đơn")]
		[DisplayName("Tên máy in hóa đơn")]
		public string TenMayInHoadon { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000675C File Offset: 0x0000495C
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00006773 File Offset: 0x00004973
		[Browsable(true)]
		[DisplayName("Tên máy in khác")]
		[ReadOnly(false)]
		[Description("Tên máy in phôi BHYT, biên lai, hóa đơn, đơn thuốc, CLS...")]
		[Category("Cấu hình tên máy in")]
		public string TenMayInBienlai { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000677C File Offset: 0x0000497C
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x00006793 File Offset: 0x00004993
		[Category("Cấu hình tên máy in")]
		[Browsable(true)]
		[DisplayName("Tên máy in cuối cùng")]
		[Description("Tên máy in cuối cùng được sử dụng bởi người dùng máy tính này")]
		[ReadOnly(false)]
		public string Tenmayincuoicung { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000679C File Offset: 0x0000499C
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x000067B3 File Offset: 0x000049B3
		[Category("Cấu hình in nhiệt")]
		[ReadOnly(false)]
		[DisplayName("Kiểu in")]
		[Browsable(true)]
		[Description("In nhiệt hoặc in laser")]
		public KieuIn KieuInPhieuKCB { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x000067BC File Offset: 0x000049BC
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x000067D3 File Offset: 0x000049D3
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in tóm tắt điều trị ngoại trú")]
		[DisplayName("Xem trước khi in tóm tắt điều trị ngoại trú")]
		public bool PreviewInTomtatDieutriNgoaitru { get; set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x000067DC File Offset: 0x000049DC
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x000067F3 File Offset: 0x000049F3
		[ReadOnly(false)]
		[DisplayName("Xem trước khi in phôi BHYT")]
		[Browsable(true)]
		[Description("Xem trước khi in phôi BHYT")]
		[Category("Cấu hình xem trước khi in")]
		public bool PreviewInPhoiBHYT { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x000067FC File Offset: 0x000049FC
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x00006813 File Offset: 0x00004A13
		[Category("Cấu hình xem trước khi in")]
		[Browsable(true)]
		[DisplayName("Xem trước khi in hóa đơn")]
		[Description("Xem trước khi in hóa đơn")]
		[ReadOnly(false)]
		public bool PreviewInHoadon { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000681C File Offset: 0x00004A1C
		// (set) Token: 0x060002CA RID: 714 RVA: 0x00006833 File Offset: 0x00004A33
		[DisplayName("Xem trước khi in biên lai")]
		[ReadOnly(false)]
		[Description("Xem trước khi in biên lai")]
		[Browsable(true)]
		[Category("Cấu hình xem trước khi in")]
		public bool PreviewInBienlai { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000683C File Offset: 0x00004A3C
		// (set) Token: 0x060002CC RID: 716 RVA: 0x00006853 File Offset: 0x00004A53
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in đơn thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("Xem trước khi in đơn thuốc")]
		public bool PreviewInDonthuoc { get; set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000685C File Offset: 0x00004A5C
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00006873 File Offset: 0x00004A73
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xem trước khi in")]
		[Description("Xem trước khi in CLS")]
		[DisplayName("Xem trước khi in CLS")]
		public bool PreviewInCLS { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000687C File Offset: 0x00004A7C
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00006893 File Offset: 0x00004A93
		[ReadOnly(false)]
		[DisplayName("Xem trước khi in phiếu tiếp đón KCB")]
		[Browsable(true)]
		[Description("Xem trước khi in phiếu tiếp đón KCB")]
		[Category("Cấu hình xem trước khi in")]
		public bool PreviewPhieuKCB { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000689C File Offset: 0x00004A9C
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x000068B3 File Offset: 0x00004AB3
		[Category("Cấu hình xem trước khi in Tạm ứng")]
		[Description("Xem phiếu tạm ứng trước khi in")]
		[DisplayName("Xem phiếu tạm ứng trước khi in")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool PreviewPhieuTamung { get; set; }
	}
}
