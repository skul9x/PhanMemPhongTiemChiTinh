using System;
using System.ComponentModel;
using VMS.LIS.CommonLibrary.AppType;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000068 RID: 104
	public class ConfigProperties
	{
		// Token: 0x06000432 RID: 1074 RVA: 0x00020DE8 File Offset: 0x0001EFE8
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
			this.WSURL = "http://localhost:1695/AdminWS.asmx";
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00020EA4 File Offset: 0x0001F0A4
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00020EBB File Offset: 0x0001F0BB
		[ReadOnly(false)]
		[Category("Webservice settings")]
		[Description("Địa chỉ Webservice")]
		[DisplayName("Địa chỉ Webservice")]
		[Browsable(true)]
		public string WSURL { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00020EC4 File Offset: 0x0001F0C4
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00020EDB File Offset: 0x0001F0DB
		[DisplayName("Kết nối qua Webservice")]
		[Browsable(true)]
		[Description("true=Kết nối qua Webservice để nhận chuỗi kết nối chung và kiểm tra giấy phép sử dụng trên máy chủ CSDL. False = Từng máy đăng ký và tự cấu hình vào CSDL")]
		[ReadOnly(false)]
		[Category("Webservice settings")]
		public bool RunUnderWS { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00020EE4 File Offset: 0x0001F0E4
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00020EFB File Offset: 0x0001F0FB
		[DisplayName("HIS License Type")]
		[Category("HIS License settings")]
		[Browsable(true)]
		[Description("Kiểu giấy phép")]
		[ReadOnly(false)]
		public AppEnum.HardKeyType HIS_HardKeyType { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00020F04 File Offset: 0x0001F104
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00020F1B File Offset: 0x0001F11B
		[Category("HIS License settings")]
		[Description("Kiểu ứng dụng")]
		[DisplayName("HIS Application Mode")]
		[ReadOnly(false)]
		[Browsable(true)]
		public AppEnum.AppMode HIS_AppMode { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00020F24 File Offset: 0x0001F124
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00020F3B File Offset: 0x0001F13B
		[DisplayName("số mã bệnh phẩm nhỏ nhất")]
		[Browsable(true)]
		[Description("Số mã bệnh phẩm nhỏ nhất khi bác sĩ chỉ định CLS")]
		[ReadOnly(false)]
		[Category("Department Settings")]
		public int Min { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00020F44 File Offset: 0x0001F144
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00020F5B File Offset: 0x0001F15B
		[ReadOnly(false)]
		[Category("Department Settings")]
		[Description("Số mã bệnh phẩm lớn nhất khi bác sĩ chỉ định CLS")]
		[DisplayName("Số mã bệnh phẩm lớn nhất")]
		[Browsable(true)]
		public int Max { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00020F64 File Offset: 0x0001F164
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00020F7B File Offset: 0x0001F17B
		[ReadOnly(false)]
		[Category("Department Settings")]
		[DisplayName("Mã đơn vị thực hiện")]
		[Description("Mã đơn vị(Bệnh viện) sử dụng phần mềm")]
		[Browsable(true)]
		public string MaDvi { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00020F84 File Offset: 0x0001F184
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00020F9B File Offset: 0x0001F19B
		[Category("Department Settings")]
		[Description("Mã khoa đang sử dụng hệ thống phần mềm")]
		[DisplayName("Mã khoa thực hiện")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string MaKhoa { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00020FA4 File Offset: 0x0001F1A4
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x00020FBB File Offset: 0x0001F1BB
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Mã phòng đang sử dụng hệ thống phần mềm")]
		[Category("Department Settings")]
		[DisplayName("Mã phòng thực hiện")]
		public string Maphong { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00020FC4 File Offset: 0x0001F1C4
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00020FDB File Offset: 0x0001F1DB
		[Category("Department Settings")]
		[Browsable(true)]
		[DisplayName("Số máy lẻ khoa sử dụng")]
		[Description("Số máy lẻ của khoa sử dụng")]
		[ReadOnly(false)]
		public string Somayle { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00020FE4 File Offset: 0x0001F1E4
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00020FFB File Offset: 0x0001F1FB
		[Browsable(true)]
		[DisplayName("DataBase Server")]
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		[Description("DataBase Server")]
		public string DataBaseServer { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00021004 File Offset: 0x0001F204
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x0002101B File Offset: 0x0001F21B
		[DisplayName("DataBase Name")]
		[ReadOnly(false)]
		[Description("DataBase Name")]
		[Browsable(true)]
		[Category("DataBase Settings")]
		public string DataBaseName { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00021024 File Offset: 0x0001F224
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0002103B File Offset: 0x0001F23B
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("DataBase User")]
		[Category("DataBase Settings")]
		[DisplayName("DataBase User")]
		public string UID { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00021044 File Offset: 0x0001F244
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0002105B File Offset: 0x0001F25B
		[Description("DataBase Password")]
		[Category("DataBase Settings")]
		[DisplayName("DataBase Password")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string PWD { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00021064 File Offset: 0x0001F264
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0002107B File Offset: 0x0001F27B
		[DisplayName("ProviderName")]
		[Category("DataBase Settings")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("ProviderName")]
		public string ORM { get; set; }
	}
}
