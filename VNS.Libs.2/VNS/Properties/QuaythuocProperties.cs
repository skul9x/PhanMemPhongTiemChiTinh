using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000007 RID: 7
	public class QuaythuocProperties
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000380C File Offset: 0x00001A0C
		public QuaythuocProperties()
		{
			this.Tudongthanhtoan = false;
			this.Themmoilientuc = false;
			this.TudonginBienlai = true;
			this.BoquaChidanthem = true;
			this.TuDongLuusotay = true;
			this.QuestionDelete = true;
			this.CloseAfterSave = true;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000385C File Offset: 0x00001A5C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00003873 File Offset: 0x00001A73
		[Browsable(true)]
		[Category("Cấu hình quầy thuốc")]
		[Description("Thoát form ngay sau khi lưu đơn thuốc")]
		[DisplayName("Thoát form ngay sau khi lưu đơn thuốc")]
		[ReadOnly(false)]
		public bool CloseAfterSave { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000387C File Offset: 0x00001A7C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00003893 File Offset: 0x00001A93
		[Description("Hỏi khi người dùng xóa thuốc")]
		[Browsable(true)]
		[Category("Cấu hình quầy thuốc")]
		[DisplayName("Hỏi khi người dùng xóa thuốc")]
		[ReadOnly(false)]
		public bool QuestionDelete { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000389C File Offset: 0x00001A9C
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000038B3 File Offset: 0x00001AB3
		[Category("Cấu hình quầy thuốc")]
		[DisplayName("Tự động lưu sổ tay đơn thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Tự động lưu sổ tay đơn thuốc")]
		public bool TuDongLuusotay { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000038BC File Offset: 0x00001ABC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000038D3 File Offset: 0x00001AD3
		[Description("Thanh toán ngay sau khi ghi")]
		[Category("Cấu hình quầy thuốc")]
		[DisplayName("Thanh toán ngay sau khi ghi")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool Tudongthanhtoan { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000038DC File Offset: 0x00001ADC
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000038F3 File Offset: 0x00001AF3
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("In biên lai ngay sau khi thanh toán")]
		[DisplayName("In biên lai ngay sau khi thanh toán")]
		[Category("Cấu hình quầy thuốc")]
		public bool TudonginBienlai { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000038FC File Offset: 0x00001AFC
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00003913 File Offset: 0x00001B13
		[Description("Thêm mới liên tục")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quầy thuốc")]
		[DisplayName("Thêm mới liên tục")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000391C File Offset: 0x00001B1C
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00003933 File Offset: 0x00001B33
		[Category("Cấu hình quầy thuốc")]
		[Description("Bỏ qua không nhảy vào mục Chỉ dẫn thêm")]
		[ReadOnly(false)]
		[DisplayName("Bỏ qua không nhảy vào mục Chỉ dẫn thêm")]
		[Browsable(true)]
		public bool BoquaChidanthem { get; set; }
	}
}
