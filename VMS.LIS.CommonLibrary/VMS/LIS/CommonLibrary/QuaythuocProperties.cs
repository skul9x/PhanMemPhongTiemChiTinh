using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000065 RID: 101
	public class QuaythuocProperties
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x00020B9C File Offset: 0x0001ED9C
		public QuaythuocProperties()
		{
			this.Tudongthanhtoan = false;
			this.Themmoilientuc = false;
			this.TudonginBienlai = true;
			this.BoquaChidanthem = true;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00020BC8 File Offset: 0x0001EDC8
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00020BDF File Offset: 0x0001EDDF
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình quầy thuốc")]
		[Description("Thanh toán ngay sau khi ghi")]
		[DisplayName("Thanh toán ngay sau khi ghi")]
		public bool Tudongthanhtoan { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00020BE8 File Offset: 0x0001EDE8
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00020BFF File Offset: 0x0001EDFF
		[Category("Cấu hình quầy thuốc")]
		[Browsable(true)]
		[Description("In biên lai ngay sau khi thanh toán")]
		[DisplayName("In biên lai ngay sau khi thanh toán")]
		[ReadOnly(false)]
		public bool TudonginBienlai { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00020C08 File Offset: 0x0001EE08
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00020C1F File Offset: 0x0001EE1F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình quầy thuốc")]
		[Description("Thêm mới liên tục")]
		[DisplayName("Thêm mới liên tục")]
		public bool Themmoilientuc { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00020C28 File Offset: 0x0001EE28
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00020C3F File Offset: 0x0001EE3F
		[Description("Bỏ qua không nhảy vào mục Chỉ dẫn thêm")]
		[Category("Cấu hình quầy thuốc")]
		[Browsable(true)]
		[DisplayName("Bỏ qua không nhảy vào mục Chỉ dẫn thêm")]
		[ReadOnly(false)]
		public bool BoquaChidanthem { get; set; }
	}
}
