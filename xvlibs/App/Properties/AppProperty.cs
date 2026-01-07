using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using AppType;

namespace App.Properties
{
	// Token: 0x02000051 RID: 81
	public class AppProperty
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0000C294 File Offset: 0x0000A494
		public AppProperty()
		{
			this.HThumbnail = false;
			this.ExposureMode = ExposureType.HardExposure;
			this.ShowDefaultSchedules = true;
			this.HideBV = false;
			this.LAN = LANType.VN;
			this.CIP = false;
			this.Force2Vertical = false;
			this.SaveMode = SaveType.DicomDataset;
			this.ViewerIfNoImage = false;
			this.UCHeight = 32;
			this.UCWidth = 140;
			this.AllowMultiSelect = false;
			this.SelectedBackColor = Color.SteelBlue;
			this.NormalBackColor = Color.WhiteSmoke;
			this.SelectedForeColor = Color.White;
			this.NormalForeColor = Color.Black;
			this.NormalFont = new Font("Arial", 10f, FontStyle.Regular);
			this.SelectedFont = new Font("Arial", 10f, FontStyle.Regular);
			this.ViewOnClick = false;
			this.ToolBackColor = SystemColors.WindowFrame;
			this.ThumbnailBackColor = SystemColors.InactiveCaptionText;
			this._HardKeyType = AppEnum.HardKeyType.SOFTKEY;
			this.ForcetoEnterSex = false;
			this.AutoGetAgeFromPatientName = false;
			this.AutoExcludeAgeFromPatientName = false;
			this.AutoCorrectPatientNameWithNoNumber = false;
			this._FullScreenType = FullScreenType.Noborder;
			this.AutoDel_Num2DeleteInGb = 50m;
			this.AutoDel_DiskLimit = 20m;
			this.AutoDel_Diskvolume = "D";
			this.AutoDel_ShowMsgAfterDelete = false;
			this.AutoDel_FreeMode = FreeMode.Show;
			this.AutoDel_AutoDelete = false;
			this.AutoDel_AppName = "AutoFreeDisk.exe";
			this.AutoDel_Autocheck = true;
			this.useUniqueName = true;
			this.useLocalName = false;
			this.AutoSizeViewer = true;
			this.AutoSaveAnn = true;
			this.AutoLoadAnn = true;
			this.AutoOffsetAndScale = true;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000C444 File Offset: 0x0000A644
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000C45B File Offset: 0x0000A65B
		[DisplayName("AutoOffsetAndScale")]
		[Description("AutoOffsetAndScale")]
		[Category("View Settings ")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool AutoOffsetAndScale { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000C464 File Offset: 0x0000A664
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000C47B File Offset: 0x0000A67B
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("AutoSaveAnn")]
		[Category("View Settings ")]
		[DisplayName("AutoSaveAnn")]
		public bool AutoSaveAnn { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000C484 File Offset: 0x0000A684
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000C49B File Offset: 0x0000A69B
		[Description("AutoLoadAnn")]
		[DisplayName("AutoLoadAnn")]
		[Category("View Settings ")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool AutoLoadAnn { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000C4A4 File Offset: 0x0000A6A4
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000C4BB File Offset: 0x0000A6BB
		[DisplayName("Auto size viewer by paper size")]
		[ReadOnly(false)]
		[Category("View Settings ")]
		[Description("Auto size viewer by paper size")]
		[Browsable(true)]
		public bool AutoSizeViewer { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000C4DB File Offset: 0x0000A6DB
		[Category("Cấu hình tự động xóa ảnh")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("true=Tự động kiểm tra sau 100 giây. false=Người dùng tự kích hoạt chương trình kiểm tra bằng tay")]
		[DisplayName("AutoCheck")]
		public bool AutoDel_Autocheck { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000C4E4 File Offset: 0x0000A6E4
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000C4FB File Offset: 0x0000A6FB
		[DisplayName("AutoFreeDisk Name")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tự động xóa ảnh")]
		[Description("Tên file thực thi xóa dữ liệu(.exe)")]
		public string AutoDel_AppName { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000C504 File Offset: 0x0000A704
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000C51B File Offset: 0x0000A71B
		[Browsable(true)]
		[Description("Dung lượng xóa tối đa 1 lần(Gb)")]
		[DisplayName("Dung lượng xóa tối đa")]
		[ReadOnly(false)]
		[Category("Cấu hình tự động xóa ảnh")]
		public decimal AutoDel_Num2DeleteInGb { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000C524 File Offset: 0x0000A724
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000C53B File Offset: 0x0000A73B
		[Description("Xóa khi dung lượng ổ cứng nhỏ hơn hoặc bằng <=...Gb")]
		[DisplayName("Xóa khi dung lượng ổ cứng nhỏ hơn ...Gb ")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình tự động xóa ảnh")]
		public decimal AutoDel_DiskLimit { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000C544 File Offset: 0x0000A744
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000C55B File Offset: 0x0000A75B
		[Category("Cấu hình tự động xóa ảnh")]
		[Browsable(true)]
		[DisplayName("Ổ cứng cần theo dõi")]
		[ReadOnly(false)]
		[Description("Tên ổ cứng cần theo dõi")]
		public string AutoDel_Diskvolume { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000C564 File Offset: 0x0000A764
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000C57B File Offset: 0x0000A77B
		[Browsable(true)]
		[DisplayName("Show Message after free Disk")]
		[ReadOnly(false)]
		[Category("Cấu hình tự động xóa ảnh")]
		[Description("Show Message after free Disk")]
		public bool AutoDel_ShowMsgAfterDelete { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000C584 File Offset: 0x0000A784
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000C59B File Offset: 0x0000A79B
		[DisplayName("Tự động xóa")]
		[Description("True=Tự động xóa. False=Hiển thị để người dùng tự tay bấm nút xóa")]
		[ReadOnly(false)]
		[Category("Cấu hình tự động xóa ảnh")]
		[Browsable(true)]
		public bool AutoDel_AutoDelete { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000C5BB File Offset: 0x0000A7BB
		[Category("Cấu hình tự động xóa ảnh")]
		[Browsable(true)]
		[Description("Cách hiển thị phần tự động xóa(Chạy ngầm(Hide) hoặc Hiển thị cho người dùng nhìn thấy(Show))")]
		[DisplayName("Free mode")]
		[ReadOnly(false)]
		public FreeMode AutoDel_FreeMode { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000C5DB File Offset: 0x0000A7DB
		[DisplayName("FullScreenType")]
		[ReadOnly(false)]
		[Category("Application settings")]
		[Description("FullScreenType")]
		[Browsable(true)]
		public FullScreenType _FullScreenType { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000C5FB File Offset: 0x0000A7FB
		[Category("Patient settings")]
		[DisplayName("AutoCorrect patient name")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("AutoCorrect Patient Name With No Number")]
		public bool AutoCorrectPatientNameWithNoNumber { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000C604 File Offset: 0x0000A804
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000C61B File Offset: 0x0000A81B
		[DisplayName("Auto Age")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Patient settings")]
		[Description("Auto get age from patient name")]
		public bool AutoGetAgeFromPatientName { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000C624 File Offset: 0x0000A824
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000C63B File Offset: 0x0000A83B
		[Browsable(true)]
		[Description("Auto delete age from patient name")]
		[DisplayName("AutodeleteAge")]
		[ReadOnly(false)]
		[Category("Patient settings")]
		public bool AutoExcludeAgeFromPatientName { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000C644 File Offset: 0x0000A844
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000C65B File Offset: 0x0000A85B
		[Description("Patient sex must be entered before begin exam")]
		[DisplayName("Sex Input")]
		[ReadOnly(false)]
		[Category("Patient settings")]
		[Browsable(true)]
		public bool ForcetoEnterSex { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000C664 File Offset: 0x0000A864
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000C67B File Offset: 0x0000A87B
		[DisplayName("ViewOnClick")]
		[ReadOnly(false)]
		[Category("Thumbnail settings")]
		[Description("View image when mouse click on thumbnail")]
		[Browsable(true)]
		public bool ViewOnClick { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000C684 File Offset: 0x0000A884
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000C69B File Offset: 0x0000A89B
		[DisplayName("MultiSelect")]
		[Description("MultiSelect exam")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Application settings")]
		public bool AllowMultiSelect { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000C6A4 File Offset: 0x0000A8A4
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000C6BB File Offset: 0x0000A8BB
		[Description("Exam Width")]
		[DisplayName("Exam Width")]
		[ReadOnly(false)]
		[Category("Application settings")]
		[Browsable(true)]
		public int UCWidth { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000C6DB File Offset: 0x0000A8DB
		[Category("Application settings")]
		[DisplayName("Exam Height")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Exam Height")]
		public int UCHeight { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000C6E4 File Offset: 0x0000A8E4
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000C6FB File Offset: 0x0000A8FB
		[Browsable(true)]
		[Description("Dicom save mode")]
		[DisplayName("Dicom save mode")]
		[ReadOnly(false)]
		[Category("Application settings")]
		public SaveType SaveMode { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000C704 File Offset: 0x0000A904
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000C71B File Offset: 0x0000A91B
		[Description("Thumbnail save mode")]
		[DisplayName("Thumbnail save mode")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Application settings")]
		public SaveThumbType SaveThumbMode { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000C724 File Offset: 0x0000A924
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000C73B File Offset: 0x0000A93B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Horizontal view")]
		[Category("Application settings")]
		[Description("Horizontal view")]
		public bool HThumbnail { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000C744 File Offset: 0x0000A944
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000C75B File Offset: 0x0000A95B
		[Description("Display Viewer frame even no image")]
		[DisplayName("ViewerIfNoImage")]
		[Category("Application settings")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool ViewerIfNoImage { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000C764 File Offset: 0x0000A964
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000C77B File Offset: 0x0000A97B
		[Browsable(true)]
		[DisplayName("Force2Vertical")]
		[Category("Aplication settings")]
		[Description("forced to vertical thumbnail if have any new exams")]
		[ReadOnly(false)]
		public bool Force2Vertical { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000C784 File Offset: 0x0000A984
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000C79B File Offset: 0x0000A99B
		[Description("Show default bodypart-viewposition screen")]
		[DisplayName("ShowDefaultSchedules")]
		[Category("Application settings")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool ShowDefaultSchedules { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000C7BB File Offset: 0x0000A9BB
		[DisplayName("HideBV")]
		[ReadOnly(false)]
		[Category("Application settings")]
		[Description("Hide bodypart-viewposition screen")]
		[Browsable(true)]
		public bool HideBV { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000C7C4 File Offset: 0x0000A9C4
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000C7DB File Offset: 0x0000A9DB
		[Category("Application settings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Select HardKeyType")]
		[DisplayName("HardKeyType")]
		public AppEnum.HardKeyType _HardKeyType { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000C7FB File Offset: 0x0000A9FB
		[DisplayName("LAN")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Application settings")]
		[Description("Display language")]
		public LANType LAN { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000C804 File Offset: 0x0000AA04
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000C81B File Offset: 0x0000AA1B
		[Browsable(true)]
		[Description("ExposureMode")]
		[DisplayName("ExposureMode")]
		[ReadOnly(false)]
		[Category("Application settings")]
		public ExposureType ExposureMode { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000C824 File Offset: 0x0000AA24
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000C83B File Offset: 0x0000AA3B
		[Description("Display CIP")]
		[DisplayName("Show CIP")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Application settings")]
		public bool CIP { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000C844 File Offset: 0x0000AA44
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000C85B File Offset: 0x0000AA5B
		[Category("Schedule settings")]
		[DisplayName("Use LocalName")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("use Schedule local name")]
		public bool useLocalName { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000C864 File Offset: 0x0000AA64
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000C87B File Offset: 0x0000AA7B
		[DisplayName("Use UniqueName")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Schedule settings")]
		[Description("use Schedule unique name")]
		public bool useUniqueName { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000C884 File Offset: 0x0000AA84
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000C89B File Offset: 0x0000AA9B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Schedule settings")]
		[XmlIgnore]
		[DisplayName("ToolBackColor")]
		[Description("ToolBackColor")]
		public Color ToolBackColor { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		[Browsable(false)]
		[XmlElement("ToolBackColor")]
		public string _ToolBackColor
		{
			get
			{
				return this.ToolBackColor.Name;
			}
			set
			{
				this.ToolBackColor = Color.FromName(value);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000C8EB File Offset: 0x0000AAEB
		[DisplayName("ThumbnailBackColor")]
		[ReadOnly(false)]
		[Category("Schedule settings")]
		[Description("ThumbnailBackColor")]
		[XmlIgnore]
		[Browsable(true)]
		public Color ThumbnailBackColor { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000C8F4 File Offset: 0x0000AAF4
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000C914 File Offset: 0x0000AB14
		[XmlElement("ThumbnailBackColor")]
		[Browsable(false)]
		public string _ThumbnailBackColor
		{
			get
			{
				return this.ThumbnailBackColor.Name;
			}
			set
			{
				this.ThumbnailBackColor = Color.FromName(value);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000C924 File Offset: 0x0000AB24
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000C93B File Offset: 0x0000AB3B
		[Description("NormalBackColor")]
		[Category("Schedule settings")]
		[DisplayName("NormalBackColor")]
		[ReadOnly(false)]
		[Browsable(true)]
		[XmlIgnore]
		public Color NormalBackColor { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000C944 File Offset: 0x0000AB44
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000C964 File Offset: 0x0000AB64
		[XmlElement("NormalBackColor")]
		[Browsable(false)]
		public string _NormalBackColor
		{
			get
			{
				return this.NormalBackColor.Name;
			}
			set
			{
				this.NormalBackColor = Color.FromName(value);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000C974 File Offset: 0x0000AB74
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000C98B File Offset: 0x0000AB8B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Schedule settings")]
		[Description("SelectedBackColor")]
		[DisplayName("SelectedBackColor")]
		[XmlIgnore]
		public Color SelectedBackColor { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000C994 File Offset: 0x0000AB94
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		[XmlElement("SelectedBackColor")]
		[Browsable(false)]
		public string _SelectedBackColor
		{
			get
			{
				return this.SelectedBackColor.Name;
			}
			set
			{
				this.SelectedBackColor = Color.FromName(value);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000C9DB File Offset: 0x0000ABDB
		[ReadOnly(false)]
		[XmlIgnore]
		[Browsable(true)]
		[DisplayName("NormalForeColor")]
		[Category("Schedule settings")]
		[Description("NormalForeColor")]
		public Color NormalForeColor { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000C9E4 File Offset: 0x0000ABE4
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000CA04 File Offset: 0x0000AC04
		[XmlElement("NormalForeColor")]
		[Browsable(false)]
		public string _NormalForeColor
		{
			get
			{
				return this.NormalForeColor.Name;
			}
			set
			{
				this.NormalForeColor = Color.FromName(value);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000CA14 File Offset: 0x0000AC14
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000CA2B File Offset: 0x0000AC2B
		[Description("SelectedForeColor")]
		[ReadOnly(false)]
		[DisplayName("SelectedForeColor")]
		[Browsable(true)]
		[Category("Schedule settings")]
		[XmlIgnore]
		public Color SelectedForeColor { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000CA34 File Offset: 0x0000AC34
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000CA54 File Offset: 0x0000AC54
		[XmlElement("SelectedForeColor")]
		[Browsable(false)]
		public string _SelectedForeColor
		{
			get
			{
				return this.SelectedForeColor.Name;
			}
			set
			{
				this.SelectedForeColor = Color.FromName(value);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000CA64 File Offset: 0x0000AC64
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000CA7B File Offset: 0x0000AC7B
		[XmlIgnore]
		[ReadOnly(false)]
		[DisplayName("NormalFont")]
		[Browsable(true)]
		[Category("Schedule settings")]
		[Description("NormalFont")]
		public Font NormalFont { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000CA84 File Offset: 0x0000AC84
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000CAA1 File Offset: 0x0000ACA1
		[XmlElement(" NormalFontName")]
		[Browsable(false)]
		public string NormalFontName
		{
			get
			{
				return this.NormalFont.Name;
			}
			set
			{
				this.NormalFont = new Font(value, this.NormalFontsize, this.NormalFontstyle);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000CAC0 File Offset: 0x0000ACC0
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000CADD File Offset: 0x0000ACDD
		[Browsable(false)]
		[XmlElement(" NormalFontsize")]
		public float NormalFontsize
		{
			get
			{
				return this.NormalFont.Size;
			}
			set
			{
				this.NormalFont = new Font(this.NormalFontName, value, this.NormalFontstyle);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000CB19 File Offset: 0x0000AD19
		[XmlElement(" NormalFontstyle")]
		[Browsable(false)]
		public FontStyle NormalFontstyle
		{
			get
			{
				return this.NormalFont.Style;
			}
			set
			{
				this.NormalFont = new Font(this.NormalFontName, this.NormalFontsize, value);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000CB38 File Offset: 0x0000AD38
		// (set) Token: 0x06000218 RID: 536 RVA: 0x0000CB4F File Offset: 0x0000AD4F
		[Browsable(true)]
		[Category("Schedule settings")]
		[ReadOnly(false)]
		[XmlIgnore]
		[Description("SelectedFont")]
		[DisplayName("SelectedFont")]
		public Font SelectedFont { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000CB58 File Offset: 0x0000AD58
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0000CB75 File Offset: 0x0000AD75
		[XmlElement("SelectedFontName")]
		[Browsable(false)]
		public string SelectedFontName
		{
			get
			{
				return this.SelectedFont.Name;
			}
			set
			{
				this.SelectedFont = new Font(value, this.SelectedFontsize, this.SelectedFontstyle);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000CB94 File Offset: 0x0000AD94
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000CBB1 File Offset: 0x0000ADB1
		[XmlElement("SelectedFontsize")]
		[Browsable(false)]
		public float SelectedFontsize
		{
			get
			{
				return this.SelectedFont.Size;
			}
			set
			{
				this.SelectedFont = new Font(this.SelectedFontName, value, this.SelectedFontstyle);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000CBD0 File Offset: 0x0000ADD0
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000CBED File Offset: 0x0000ADED
		[Browsable(false)]
		[XmlElement("SelectedFontstyle")]
		public FontStyle SelectedFontstyle
		{
			get
			{
				return this.SelectedFont.Style;
			}
			set
			{
				this.SelectedFont = new Font(this.SelectedFontName, this.SelectedFontsize, value);
			}
		}
	}
}
