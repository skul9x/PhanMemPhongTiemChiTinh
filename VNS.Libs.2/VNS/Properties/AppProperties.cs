using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.Libs.AppType;

namespace VNS.Properties
{
	// Token: 0x02000005 RID: 5
	public class AppProperties
	{
		// Token: 0x0600002D RID: 45 RVA: 0x000030F8 File Offset: 0x000012F8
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
			this._DepartmentType = AppEnum.DepartmentType.tatca;
			this.Sta_Cbo_CmdVisualStyle = AppEnum.Sta_Cbo_Cmd_VisualStyle.Office2007;
			this.NormalVisualStyle = AppEnum.Normal_VisualStyle.Office2007;
			this.TabVisualStyle = AppEnum.Tab_VisualStyle.Office2007;
			this.Panel_VisualStyle = AppEnum.Panel_VisualStyle.Office2007;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000031F0 File Offset: 0x000013F0
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00003207 File Offset: 0x00001407
		[ReadOnly(false)]
		[DisplayName("Panel Visual Style")]
		[Category("Visual Style")]
		[Browsable(true)]
		[Description("Panel Visual Style")]
		public AppEnum.Panel_VisualStyle Panel_VisualStyle { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003210 File Offset: 0x00001410
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00003227 File Offset: 0x00001427
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Visual Style")]
		[Description("Edit Visual Style")]
		[DisplayName("Edit Visual Style")]
		public AppEnum.Sta_Cbo_Cmd_VisualStyle Sta_Cbo_CmdVisualStyle { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00003230 File Offset: 0x00001430
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00003247 File Offset: 0x00001447
		[DisplayName("Control Visual Style")]
		[Browsable(true)]
		[Category("Visual Style")]
		[Description("Control Visual Style")]
		[ReadOnly(false)]
		public AppEnum.Normal_VisualStyle NormalVisualStyle { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003250 File Offset: 0x00001450
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003267 File Offset: 0x00001467
		[ReadOnly(false)]
		[Description("Tab Visual Style")]
		[Category("Visual Style")]
		[DisplayName("Tab Visual Style")]
		[Browsable(true)]
		public AppEnum.Tab_VisualStyle TabVisualStyle { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00003270 File Offset: 0x00001470
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003287 File Offset: 0x00001487
		[Description("Chọn kiểu hiển thị giao diện Panel")]
		[Category("Cấu hình ứng dụng")]
		[DisplayName("Chọn kiểu hiển thị giao diện Panel")]
		[Browsable(true)]
		[ReadOnly(false)]
		public PanelVisualStyle _PanelVisualStyle { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003290 File Offset: 0x00001490
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000032A7 File Offset: 0x000014A7
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Chọn kiểu hiển thị giao diện Status")]
		[DisplayName("Chọn kiểu hiển thị giao diện Status")]
		[Category("Cấu hình ứng dụng")]
		public VisualStyle _StatusVisualStyle { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000032B0 File Offset: 0x000014B0
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000032C7 File Offset: 0x000014C7
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("Loại khoa được phép khám ở máy này")]
		[Browsable(true)]
		[DisplayName("Loại khoa được phép khám ở máy này")]
		public AppEnum.DepartmentType _DepartmentType { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000032D0 File Offset: 0x000014D0
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000032E7 File Offset: 0x000014E7
		[DisplayName("Mã khoa thực hiện")]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[Description("Mã khoa thực hiện")]
		[ReadOnly(false)]
		public string Makhoathien { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000032F0 File Offset: 0x000014F0
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00003307 File Offset: 0x00001507
		[Category("Cấu hình ứng dụng")]
		[Description("ShowActiveControl(F11))")]
		[DisplayName("ShowActiveControl(F11)")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool ShowActiveControl { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003310 File Offset: 0x00001510
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003327 File Offset: 0x00001527
		[Category("Cấu hình ứng dụng")]
		[DisplayName("Đóng ngay sau khi thay đổi mật khẩu")]
		[ReadOnly(false)]
		[Description("Đóng ngay sau khi thay đổi mật khẩu)")]
		[Browsable(true)]
		public bool CloseAfterPWDChange { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003330 File Offset: 0x00001530
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00003347 File Offset: 0x00001547
		[Category("Cấu hình ứng dụng")]
		[Description("true=Click chuột. False= Kích đúp chuột(Double Click)")]
		[DisplayName("Mở chức năng bằng cách Click chuột")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Click { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003350 File Offset: 0x00001550
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003367 File Offset: 0x00001567
		[Description("Tắt chức năng bằng cách kích đúp chuột vào Tab đang mở")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tắt chức năng bằng cách kích đúp chuột vào Tab đang mở")]
		[Category("Cấu hình ứng dụng")]
		public bool TabDoubleClick2Close { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003370 File Offset: 0x00001570
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003387 File Offset: 0x00001587
		[DisplayName("CurrentOpenning")]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("CurrentOpenning")]
		[Browsable(false)]
		public string CurrentOpenning { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003390 File Offset: 0x00001590
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000033A7 File Offset: 0x000015A7
		[Category("Cấu hình ứng dụng")]
		[ReadOnly(false)]
		[Browsable(false)]
		[Description("OpenningList")]
		[DisplayName("OpenningList")]
		public string OpenningList { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000033B0 File Offset: 0x000015B0
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000033C7 File Offset: 0x000015C7
		[Category("Cấu hình ứng dụng")]
		[Description("App Name")]
		[DisplayName("App Name")]
		[ReadOnly(false)]
		[Browsable(false)]
		public string AppName { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000033D0 File Offset: 0x000015D0
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000033E7 File Offset: 0x000015E7
		[DisplayName("MenuStype")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("MenuStype")]
		[Category("Cấu hình ứng dụng")]
		public int MenuStype { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000033F0 File Offset: 0x000015F0
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003407 File Offset: 0x00001607
		[Category("Cấu hình ứng dụng")]
		[ReadOnly(false)]
		[DisplayName("UID")]
		[Browsable(false)]
		[Description("UID")]
		public string UID { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003410 File Offset: 0x00001610
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003427 File Offset: 0x00001627
		[Description("PWD")]
		[Category("Cấu hình ứng dụng")]
		[DisplayName("PWD")]
		[Browsable(false)]
		[ReadOnly(false)]
		public string PWD { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003430 File Offset: 0x00001630
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003447 File Offset: 0x00001647
		[ReadOnly(false)]
		[Description("Remember me")]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[DisplayName("Remember me")]
		public bool REM { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003450 File Offset: 0x00001650
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003467 File Offset: 0x00001667
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[Description("Kê đơn thuốc dùng lưới")]
		[ReadOnly(false)]
		[DisplayName("Kê đơn thuốc dùng lưới")]
		public bool GridView { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003470 File Offset: 0x00001670
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003487 File Offset: 0x00001687
		[Description("AutoLogin")]
		[Browsable(false)]
		[DisplayName("AutoLogin")]
		[Category("Cấu hình ứng dụng")]
		[ReadOnly(false)]
		public bool AutoLogin { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003490 File Offset: 0x00001690
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000034A7 File Offset: 0x000016A7
		[Description("AutoOpen")]
		[ReadOnly(false)]
		[DisplayName("AutoOpen")]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		public bool AutoOpen { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000034B0 File Offset: 0x000016B0
		// (set) Token: 0x0600005B RID: 91 RVA: 0x000034C7 File Offset: 0x000016C7
		[ReadOnly(false)]
		[DisplayName("AutoHide App Header")]
		[Browsable(true)]
		[Category("Cấu hình ứng dụng")]
		[Description("AutoHide App Header")]
		public bool AutoHideHeader { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000034D0 File Offset: 0x000016D0
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000034E7 File Offset: 0x000016E7
		[DisplayName("OpenOnlyCurrent")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ứng dụng")]
		[Description("OpenOnlyCurrent")]
		public bool OpenOnlyCurrent { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000034F0 File Offset: 0x000016F0
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003507 File Offset: 0x00001707
		[XmlIgnore]
		[ReadOnly(false)]
		[Description("MenuFont")]
		[Browsable(true)]
		[DisplayName("MenuFont")]
		[Category("Schedule color settings")]
		public Font MenuFont { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003510 File Offset: 0x00001710
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000352D File Offset: 0x0000172D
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000354C File Offset: 0x0000174C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003569 File Offset: 0x00001769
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003588 File Offset: 0x00001788
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000035A5 File Offset: 0x000017A5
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
