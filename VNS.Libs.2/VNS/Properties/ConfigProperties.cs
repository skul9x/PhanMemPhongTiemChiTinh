using System;
using System.ComponentModel;
using VNS.Libs.AppType;

namespace VNS.Properties
{
	// Token: 0x0200000A RID: 10
	public class ConfigProperties
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00003ADC File Offset: 0x00001CDC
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003B98 File Offset: 0x00001D98
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00003BAF File Offset: 0x00001DAF
		[Description("Địa chỉ Webservice")]
		[DisplayName("Địa chỉ Webservice")]
		[ReadOnly(false)]
		[Category("Webservice settings")]
		[Browsable(true)]
		public string WSURL { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003BB8 File Offset: 0x00001DB8
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00003BCF File Offset: 0x00001DCF
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Webservice settings")]
		[Description("true=Kết nối qua Webservice để nhận chuỗi kết nối chung và kiểm tra giấy phép sử dụng trên máy chủ CSDL. False = Từng máy đăng ký và tự cấu hình vào CSDL")]
		[DisplayName("Kết nối qua Webservice")]
		public bool RunUnderWS { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003BD8 File Offset: 0x00001DD8
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00003BEF File Offset: 0x00001DEF
		[Browsable(true)]
		[Category("HIS License settings")]
		[ReadOnly(false)]
		[Description("Kiểu giấy phép")]
		[DisplayName("HIS License Type")]
		public AppEnum.HardKeyType HIS_HardKeyType { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003BF8 File Offset: 0x00001DF8
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003C0F File Offset: 0x00001E0F
		[Description("Kiểu ứng dụng")]
		[Browsable(true)]
		[ReadOnly(false)]
		[DisplayName("HIS Application Mode")]
		[Category("HIS License settings")]
		public AppEnum.AppMode HIS_AppMode { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003C18 File Offset: 0x00001E18
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00003C2F File Offset: 0x00001E2F
		[DisplayName("số mã bệnh phẩm nhỏ nhất")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Số mã bệnh phẩm nhỏ nhất khi bác sĩ chỉ định CLS")]
		[Category("Department Settings")]
		public int Min { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003C38 File Offset: 0x00001E38
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00003C4F File Offset: 0x00001E4F
		[Category("Department Settings")]
		[Description("Số mã bệnh phẩm lớn nhất khi bác sĩ chỉ định CLS")]
		[ReadOnly(false)]
		[DisplayName("Số mã bệnh phẩm lớn nhất")]
		[Browsable(true)]
		public int Max { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003C58 File Offset: 0x00001E58
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00003C6F File Offset: 0x00001E6F
		[ReadOnly(false)]
		[Category("Department Settings")]
		[Description("Mã đơn vị(Bệnh viện) sử dụng phần mềm")]
		[DisplayName("Mã đơn vị thực hiện")]
		[Browsable(true)]
		public string MaDvi { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003C78 File Offset: 0x00001E78
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00003C8F File Offset: 0x00001E8F
		[ReadOnly(false)]
		[Category("Department Settings")]
		[Browsable(true)]
		[Description("Mã khoa đang sử dụng hệ thống phần mềm")]
		[DisplayName("Mã khoa thực hiện")]
		public string MaKhoa { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003C98 File Offset: 0x00001E98
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00003CAF File Offset: 0x00001EAF
		[Description("Mã phòng đang sử dụng hệ thống phần mềm")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Department Settings")]
		[DisplayName("Mã phòng thực hiện")]
		public string Maphong { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003CB8 File Offset: 0x00001EB8
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00003CCF File Offset: 0x00001ECF
		[Category("Department Settings")]
		[Browsable(true)]
		[DisplayName("Số máy lẻ khoa sử dụng")]
		[Description("Số máy lẻ của khoa sử dụng")]
		[ReadOnly(false)]
		public string Somayle { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00003CD8 File Offset: 0x00001ED8
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00003CEF File Offset: 0x00001EEF
		[Browsable(true)]
		[Description("DataBase Server")]
		[DisplayName("DataBase Server")]
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		public string DataBaseServer { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003CF8 File Offset: 0x00001EF8
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00003D0F File Offset: 0x00001F0F
		[Browsable(true)]
		[Category("DataBase Settings")]
		[Description("DataBase Name")]
		[DisplayName("DataBase Name")]
		[ReadOnly(false)]
		public string DataBaseName { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003D18 File Offset: 0x00001F18
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00003D2F File Offset: 0x00001F2F
		[Description("DataBase User")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("DataBase Settings")]
		[DisplayName("DataBase User")]
		public string UID { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003D38 File Offset: 0x00001F38
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00003D4F File Offset: 0x00001F4F
		[ReadOnly(false)]
		[Category("DataBase Settings")]
		[Browsable(true)]
		[DisplayName("DataBase Password")]
		[Description("DataBase Password")]
		public string PWD { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003D58 File Offset: 0x00001F58
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00003D6F File Offset: 0x00001F6F
		[Category("DataBase Settings")]
		[Description("ProviderName")]
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("ProviderName")]
		public string ORM { get; set; }
	}
}
