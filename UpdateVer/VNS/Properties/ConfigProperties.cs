using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000005 RID: 5
	public class ConfigProperties
	{
		// Token: 0x0600001F RID: 31 RVA: 0x000035D8 File Offset: 0x000017D8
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
			this.RunUnderWS = true;
			this.WSURL = "http://localhost:1695/AdminWS.asmx";
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00003684 File Offset: 0x00001884
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000369B File Offset: 0x0000189B
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Webservice settings")]
		[Description("Địa chỉ Webservice")]
		[DisplayName("Địa chỉ Webservice")]
		public string WSURL { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000036A4 File Offset: 0x000018A4
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000036BB File Offset: 0x000018BB
		[Category("Webservice settings")]
		[DisplayName("Kết nối qua Webservice")]
		[Description("true=Kết nối qua Webservice để nhận chuỗi kết nối chung và kiểm tra giấy phép sử dụng trên máy chủ CSDL. False = Từng máy đăng ký và tự cấu hình vào CSDL")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool RunUnderWS { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000036C4 File Offset: 0x000018C4
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000036DB File Offset: 0x000018DB
		public int Min { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000036E4 File Offset: 0x000018E4
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000036FB File Offset: 0x000018FB
		[Description("Số mã bệnh phẩm lớn nhất khi bác sĩ chỉ định CLS")]
		[Category("Department Settings")]
		[Browsable(true)]
		[DisplayName("Số mã bệnh phẩm lớn nhất")]
		[ReadOnly(false)]
		public int Max { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00003704 File Offset: 0x00001904
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000371B File Offset: 0x0000191B
		[Browsable(true)]
		[Category("Department Settings")]
		[Description("Mã đơn vị(Bệnh viện) sử dụng phần mềm")]
		[DisplayName("Mã đơn vị thực hiện")]
		[ReadOnly(false)]
		public string MaDvi { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00003724 File Offset: 0x00001924
		// (set) Token: 0x0600002B RID: 43 RVA: 0x0000373B File Offset: 0x0000193B
		[Description("Mã khoa đang sử dụng hệ thống phần mềm")]
		[DisplayName("Mã khoa thực hiện")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Department Settings")]
		public string MaKhoa { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00003744 File Offset: 0x00001944
		// (set) Token: 0x0600002D RID: 45 RVA: 0x0000375B File Offset: 0x0000195B
		[ReadOnly(false)]
		[Description("Mã phòng đang sử dụng hệ thống phần mềm")]
		[Browsable(true)]
		[DisplayName("Mã phòng thực hiện")]
		[Category("Department Settings")]
		public string Maphong { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00003764 File Offset: 0x00001964
		// (set) Token: 0x0600002F RID: 47 RVA: 0x0000377B File Offset: 0x0000197B
		[ReadOnly(false)]
		[Description("Số máy lẻ của khoa sử dụng")]
		[DisplayName("Số máy lẻ khoa sử dụng")]
		[Category("Department Settings")]
		[Browsable(true)]
		public string Somayle { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003784 File Offset: 0x00001984
		// (set) Token: 0x06000031 RID: 49 RVA: 0x0000379B File Offset: 0x0000199B
		[DisplayName("DataBase Server")]
		[Category("DataBase Settings")]
		[ReadOnly(false)]
		[Description("DataBase Server")]
		[Browsable(true)]
		public string DataBaseServer { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000037A4 File Offset: 0x000019A4
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000037BB File Offset: 0x000019BB
		[Description("DataBase Name")]
		[Browsable(true)]
		[DisplayName("DataBase Name")]
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		public string DataBaseName { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000037C4 File Offset: 0x000019C4
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000037DB File Offset: 0x000019DB
		[Browsable(true)]
		[DisplayName("DataBase User")]
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		[Description("DataBase User")]
		public string UID { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000037E4 File Offset: 0x000019E4
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000037FB File Offset: 0x000019FB
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("DataBase Settings")]
		[Description("DataBase Password")]
		[DisplayName("DataBase Password")]
		public string PWD { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003804 File Offset: 0x00001A04
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000381B File Offset: 0x00001A1B
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		[DisplayName("ProviderName")]
		[Browsable(true)]
		[Description("ProviderName")]
		public string ORM { get; set; }
	}
}
