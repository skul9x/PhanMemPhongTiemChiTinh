using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000063 RID: 99
	public class AppProperties
	{
		// Token: 0x060003CF RID: 975 RVA: 0x00020590 File Offset: 0x0001E790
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00020660 File Offset: 0x0001E860
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00020677 File Offset: 0x0001E877
		[Category("Cấu hình ứng dụng")]
		[DisplayName("Mã khoa thực hiện")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Mã khoa thực hiện")]
		public string Makhoathien { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00020680 File Offset: 0x0001E880
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00020697 File Offset: 0x0001E897
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[Description("ShowActiveControl(F11))")]
		[DisplayName("ShowActiveControl(F11)")]
		[ReadOnly(false)]
		public bool ShowActiveControl { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x000206A0 File Offset: 0x0001E8A0
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x000206B7 File Offset: 0x0001E8B7
		[Description("Đóng ngay sau khi thay đổi mật khẩu)")]
		[DisplayName("Đóng ngay sau khi thay đổi mật khẩu")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		public bool CloseAfterPWDChange { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x000206C0 File Offset: 0x0001E8C0
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x000206D7 File Offset: 0x0001E8D7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[DisplayName("Mở chức năng bằng cách Click chuột")]
		[Description("true=Click chuột. False= Kích đúp chuột(Double Click)")]
		public bool Click { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000206E0 File Offset: 0x0001E8E0
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x000206F7 File Offset: 0x0001E8F7
		[ReadOnly(false)]
		[Description("Tắt chức năng bằng cách kích đúp chuột vào Tab đang mở")]
		[DisplayName("Tắt chức năng bằng cách kích đúp chuột vào Tab đang mở")]
		[Category("Cấu hình ứng dụng")]
		[Browsable(true)]
		public bool TabDoubleClick2Close { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00020700 File Offset: 0x0001E900
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00020717 File Offset: 0x0001E917
		[DisplayName("CurrentOpenning")]
		[Description("CurrentOpenning")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		public string CurrentOpenning { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00020720 File Offset: 0x0001E920
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00020737 File Offset: 0x0001E937
		[ReadOnly(false)]
		[DisplayName("OpenningList")]
		[Category("Cấu hình ứng dụng")]
		[Browsable(false)]
		[Description("OpenningList")]
		public string OpenningList { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00020740 File Offset: 0x0001E940
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00020757 File Offset: 0x0001E957
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("App Name")]
		[DisplayName("App Name")]
		public string AppName { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00020760 File Offset: 0x0001E960
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00020777 File Offset: 0x0001E977
		[Category("Cấu hình ứng dụng")]
		[DisplayName("MenuStype")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("MenuStype")]
		public int MenuStype { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00020780 File Offset: 0x0001E980
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00020797 File Offset: 0x0001E997
		[DisplayName("UID")]
		[Browsable(false)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("UID")]
		public string UID { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x000207A0 File Offset: 0x0001E9A0
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x000207B7 File Offset: 0x0001E9B7
		[ReadOnly(false)]
		[Browsable(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("PWD")]
		[DisplayName("PWD")]
		public string PWD { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000207C0 File Offset: 0x0001E9C0
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x000207D7 File Offset: 0x0001E9D7
		[Category("Cấu hình ứng dụng")]
		[Browsable(true)]
		[Description("Remember me")]
		[DisplayName("Remember me")]
		[ReadOnly(false)]
		public bool REM { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000207E0 File Offset: 0x0001E9E0
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000207F7 File Offset: 0x0001E9F7
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("Kê đơn thuốc dùng lưới")]
		[DisplayName("Kê đơn thuốc dùng lưới")]
		public bool GridView { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00020800 File Offset: 0x0001EA00
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00020817 File Offset: 0x0001EA17
		[Description("AutoLogin")]
		[Category("Cấu hình ứng dụng")]
		[Browsable(false)]
		[DisplayName("AutoLogin")]
		[ReadOnly(false)]
		public bool AutoLogin { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00020820 File Offset: 0x0001EA20
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00020837 File Offset: 0x0001EA37
		[Description("AutoOpen")]
		[DisplayName("AutoOpen")]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Browsable(true)]
		public bool AutoOpen { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00020840 File Offset: 0x0001EA40
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00020857 File Offset: 0x0001EA57
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("AutoHide App Header")]
		[DisplayName("AutoHide App Header")]
		public bool AutoHideHeader { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00020860 File Offset: 0x0001EA60
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00020877 File Offset: 0x0001EA77
		[Browsable(true)]
		[DisplayName("OpenOnlyCurrent")]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("OpenOnlyCurrent")]
		public bool OpenOnlyCurrent { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00020880 File Offset: 0x0001EA80
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00020897 File Offset: 0x0001EA97
		[Browsable(true)]
		[XmlIgnore]
		[Description("MenuFont")]
		[ReadOnly(false)]
		[Category("Schedule color settings")]
		[DisplayName("MenuFont")]
		public Font MenuFont { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000208A0 File Offset: 0x0001EAA0
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x000208BD File Offset: 0x0001EABD
		[Browsable(false)]
		[XmlElement(" MenuFontName")]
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000208DC File Offset: 0x0001EADC
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x000208F9 File Offset: 0x0001EAF9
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00020918 File Offset: 0x0001EB18
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00020935 File Offset: 0x0001EB35
		[XmlElement(" MenuFontstyle")]
		[Browsable(false)]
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
