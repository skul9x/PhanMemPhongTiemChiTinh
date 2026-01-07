using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace VNS.Properties
{
	// Token: 0x0200006E RID: 110
	public class AppProperties
	{
		// Token: 0x06000309 RID: 777 RVA: 0x0001C658 File Offset: 0x0001A858
		public AppProperties()
		{
			this.MenuStype = 1;
			this.UID = "";
			this.REM = true;
			this.PWD = "";
			this.GridView = false;
			this.AppName = "HIS";
			this.AutoLogin = false;
			this.OpenningList = "";
			this.AutoOpen = true;
			this.OpenOnlyCurrent = true;
			this.CurrentOpenning = "";
			this.AutoHideHeader = true;
			this.MenuFont = new Font("Arial", 9f, FontStyle.Regular);
			this.Click = false;
			this.TabDoubleClick2Close = false;
			this.CloseAfterPWDChange = true;
			this.ShowActiveControl = false;
			this.Makhoathien = "KKB";
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0001C728 File Offset: 0x0001A928
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0001C73F File Offset: 0x0001A93F
		[Category("Cấu hình ứng dụng")]
		[Description("Mã khoa thực hiện")]
		[DisplayName("Mã khoa thực hiện")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string Makhoathien { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0001C748 File Offset: 0x0001A948
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0001C75F File Offset: 0x0001A95F
		[DisplayName("ShowActiveControl(F11)")]
		[Description("ShowActiveControl(F11))")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		public bool ShowActiveControl { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0001C768 File Offset: 0x0001A968
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0001C77F File Offset: 0x0001A97F
		[ReadOnly(false)]
		[Description("Đóng ngay sau khi thay đổi mật khẩu)")]
		[DisplayName("Đóng ngay sau khi thay đổi mật khẩu")]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		public bool CloseAfterPWDChange { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0001C788 File Offset: 0x0001A988
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0001C79F File Offset: 0x0001A99F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Mở chức năng bằng cách Click chuột")]
		[Category("Cấu hình ứng dụng")]
		[Description("true=Click chuột. False= Kích đúp chuột(Double Click)")]
		public bool Click { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0001C7A8 File Offset: 0x0001A9A8
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0001C7BF File Offset: 0x0001A9BF
		[Category("Cấu hình ứng dụng")]
		[Description("Tắt chức năng bằng cách kích đúp chuột vào Tab đang mở")]
		[DisplayName("Tắt chức năng bằng cách kích đúp chuột vào Tab đang mở")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool TabDoubleClick2Close { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0001C7C8 File Offset: 0x0001A9C8
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0001C7DF File Offset: 0x0001A9DF
		[DisplayName("CurrentOpenning")]
		[Category("Cấu hình ứng dụng")]
		[Description("CurrentOpenning")]
		[Browsable(false)]
		[ReadOnly(false)]
		public string CurrentOpenning { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0001C7E8 File Offset: 0x0001A9E8
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0001C7FF File Offset: 0x0001A9FF
		[Category("Cấu hình ứng dụng")]
		[Browsable(false)]
		[ReadOnly(false)]
		[DisplayName("OpenningList")]
		[Description("OpenningList")]
		public string OpenningList { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0001C808 File Offset: 0x0001AA08
		// (set) Token: 0x06000319 RID: 793 RVA: 0x0001C81F File Offset: 0x0001AA1F
		[DisplayName("App Name")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("App Name")]
		public string AppName { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0001C828 File Offset: 0x0001AA28
		// (set) Token: 0x0600031B RID: 795 RVA: 0x0001C83F File Offset: 0x0001AA3F
		[Category("Cấu hình ứng dụng")]
		[Description("MenuStype")]
		[DisplayName("MenuStype")]
		[Browsable(true)]
		[ReadOnly(false)]
		public int MenuStype { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0001C848 File Offset: 0x0001AA48
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0001C85F File Offset: 0x0001AA5F
		[Category("Cấu hình ứng dụng")]
		[Description("UID")]
		[DisplayName("UID")]
		[ReadOnly(false)]
		[Browsable(false)]
		public string UID { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0001C868 File Offset: 0x0001AA68
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0001C87F File Offset: 0x0001AA7F
		[Category("Cấu hình ứng dụng")]
		[DisplayName("PWD")]
		[ReadOnly(false)]
		[Browsable(false)]
		[Description("PWD")]
		public string PWD { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0001C888 File Offset: 0x0001AA88
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0001C89F File Offset: 0x0001AA9F
		[DisplayName("Remember me")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("Remember me")]
		public bool REM { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0001C8A8 File Offset: 0x0001AAA8
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0001C8BF File Offset: 0x0001AABF
		[Category("Cấu hình ứng dụng")]
		[ReadOnly(false)]
		[DisplayName("Kê đơn thuốc dùng lưới")]
		[Description("Kê đơn thuốc dùng lưới")]
		[Browsable(true)]
		public bool GridView { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0001C8C8 File Offset: 0x0001AAC8
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0001C8DF File Offset: 0x0001AADF
		[DisplayName("AutoLogin")]
		[Category("Cấu hình ứng dụng")]
		[Browsable(false)]
		[Description("AutoLogin")]
		[ReadOnly(false)]
		public bool AutoLogin { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0001C8E8 File Offset: 0x0001AAE8
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0001C8FF File Offset: 0x0001AAFF
		[Category("Cấu hình ứng dụng")]
		[Description("AutoOpen")]
		[DisplayName("AutoOpen")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool AutoOpen { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0001C908 File Offset: 0x0001AB08
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0001C91F File Offset: 0x0001AB1F
		[DisplayName("AutoHide App Header")]
		[Description("AutoHide App Header")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		public bool AutoHideHeader { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0001C928 File Offset: 0x0001AB28
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0001C93F File Offset: 0x0001AB3F
		[ReadOnly(false)]
		[Description("OpenOnlyCurrent")]
		[DisplayName("OpenOnlyCurrent")]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		public bool OpenOnlyCurrent { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0001C948 File Offset: 0x0001AB48
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0001C95F File Offset: 0x0001AB5F
		[ReadOnly(false)]
		[XmlIgnore]
		[DisplayName("MenuFont")]
		[Category("Schedule color settings")]
		[Description("MenuFont")]
		[Browsable(true)]
		public Font MenuFont { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0001C968 File Offset: 0x0001AB68
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0001C985 File Offset: 0x0001AB85
		[XmlElement(" MenuFontName")]
		[Browsable(false)]
		public string MenuFontName
		{
			get
			{
				return this.MenuFont.Name;
			}
			set
			{
				this.MenuFont = new Font(value, this.MenuFontsize, this.MenuFontstyle);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0001C9C1 File Offset: 0x0001ABC1
		[XmlElement(" MenuFontsize")]
		[Browsable(false)]
		public float MenuFontsize
		{
			get
			{
				return this.MenuFont.Size;
			}
			set
			{
				this.MenuFont = new Font(this.MenuFontName, value, this.MenuFontstyle);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0001C9FD File Offset: 0x0001ABFD
		[Browsable(false)]
		[XmlElement(" MenuFontstyle")]
		public FontStyle MenuFontstyle
		{
			get
			{
				return this.MenuFont.Style;
			}
			set
			{
				this.MenuFont = new Font(this.MenuFontName, this.MenuFontsize, value);
			}
		}
	}
}
