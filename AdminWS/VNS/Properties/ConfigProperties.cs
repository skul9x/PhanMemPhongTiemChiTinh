using System;
using System.ComponentModel;
using AppType;

namespace VNS.Properties
{
	// Token: 0x02000004 RID: 4
	public class ConfigProperties
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002630 File Offset: 0x00000830
		public ConfigProperties()
		{
			this.DataBaseServer = "192.168.1.254";
			this.DataBaseName = "PACS";
			this.UID = "sa";
			this.PWD = "123456";
			this.ORM = "ORM";
			this.MaKhoa = "KKB";
			this.Maphong = "101";
			this.Somayle = "12345678";
			this.MaDvi = "HIS";
			this.Min = 0;
			this.Max = 1000;
			this.HIS_AppMode = AppEnum.AppMode.License;
			this.HIS_HardKeyType = AppEnum.HardKeyType.SOFTKEY;
			this.RunUnderWS = true;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000026E0 File Offset: 0x000008E0
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000026F7 File Offset: 0x000008F7
		[DisplayName("Kết nối qua Webservice")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("PACS License settings")]
		[Description("true=Kết nối qua Webservice để nhận chuỗi kết nối chung và kiểm tra giấy phép sử dụng trên máy chủ CSDL. False = Từng máy đăng ký và tự cấu hình vào CSDL")]
		public bool RunUnderWS { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002700 File Offset: 0x00000900
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002717 File Offset: 0x00000917
		[Description("Kiểu giấy phép")]
		[DisplayName("HIS License Type")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("PACS License settings")]
		public AppEnum.HardKeyType HIS_HardKeyType { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002737 File Offset: 0x00000937
		[Browsable(true)]
		[DisplayName("HIS Application Mode")]
		[ReadOnly(false)]
		[Category("PACS License settings")]
		[Description("Kiểu ứng dụng")]
		public AppEnum.AppMode HIS_AppMode { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002740 File Offset: 0x00000940
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002757 File Offset: 0x00000957
		[Category("Department Settings")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Số mã bệnh phẩm nhỏ nhất khi bác sĩ chỉ định CLS")]
		[DisplayName("số mã bệnh phẩm nhỏ nhất")]
		public int Min { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002760 File Offset: 0x00000960
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002777 File Offset: 0x00000977
		[DisplayName("Số mã bệnh phẩm lớn nhất")]
		[Category("Department Settings")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Số mã bệnh phẩm lớn nhất khi bác sĩ chỉ định CLS")]
		public int Max { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002797 File Offset: 0x00000997
		[Description("Mã đơn vị(Bệnh viện) sử dụng phần mềm")]
		[ReadOnly(false)]
		[Category("Department Settings")]
		[Browsable(true)]
		[DisplayName("Mã đơn vị thực hiện")]
		public string MaDvi { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000027A0 File Offset: 0x000009A0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000027B7 File Offset: 0x000009B7
		[ReadOnly(false)]
		[Category("Department Settings")]
		[Description("Mã khoa đang sử dụng hệ thống phần mềm")]
		[DisplayName("Mã khoa thực hiện")]
		[Browsable(true)]
		public string MaKhoa { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000027C0 File Offset: 0x000009C0
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000027D7 File Offset: 0x000009D7
		[ReadOnly(false)]
		[DisplayName("Mã phòng thực hiện")]
		[Description("Mã phòng đang sử dụng hệ thống phần mềm")]
		[Browsable(true)]
		[Category("Department Settings")]
		public string Maphong { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000027E0 File Offset: 0x000009E0
		// (set) Token: 0x0600001F RID: 31 RVA: 0x000027F7 File Offset: 0x000009F7
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Department Settings")]
		[Description("Số máy lẻ của khoa sử dụng")]
		[DisplayName("Số máy lẻ khoa sử dụng")]
		public string Somayle { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002800 File Offset: 0x00000A00
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002817 File Offset: 0x00000A17
		[DisplayName("DataBase Server")]
		[Category("DataBase Settings")]
		[Description("DataBase Server")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string DataBaseServer { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002837 File Offset: 0x00000A37
		[DisplayName("DataBase Name")]
		[ReadOnly(false)]
		[Description("DataBase Name")]
		[Browsable(true)]
		[Category("DataBase Settings")]
		public string DataBaseName { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002840 File Offset: 0x00000A40
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002857 File Offset: 0x00000A57
		[Browsable(true)]
		[Category("DataBase Settings")]
		[DisplayName("DataBase User")]
		[ReadOnly(false)]
		[Description("DataBase User")]
		public string UID { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002860 File Offset: 0x00000A60
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002877 File Offset: 0x00000A77
		[ReadOnly(false)]
		[DisplayName("DataBase Password")]
		[Browsable(true)]
		[Category("DataBase Settings")]
		[Description("DataBase Password")]
		public string PWD { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002880 File Offset: 0x00000A80
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002897 File Offset: 0x00000A97
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		[Description("ProviderName")]
		[DisplayName("ProviderName")]
		public string ORM { get; set; }
	}
}
