using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x0200008A RID: 138
	public class ThuocProperties
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x0001F784 File Offset: 0x0001D984
		public ThuocProperties()
		{
			this.TieudeInDanhmucThuoc = "Danh mục thuốc";
			this.TieudeBaocaoGiathuoc = "GIÁ THUỐC ĐỐI TƯỢNG";
			this.NhomthuocIngia = true;
			this.NhomthuocIngia = true;
			this.LuuNgaysaukhisua = false;
			this.Chophepsuagiaban = true;
			this.Chophepsuasoluong = false;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001F7DC File Offset: 0x0001D9DC
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001F7F3 File Offset: 0x0001D9F3
		[DisplayName("Cho phép sửa giá bán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cập nhật số lượng tồn")]
		[Description("Cho phép sửa giá bán")]
		public bool Chophepsuagiaban { get; set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0001F7FC File Offset: 0x0001D9FC
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0001F813 File Offset: 0x0001DA13
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình cập nhật số lượng tồn")]
		[Description("Cho phép sửa số lượng tồn(Chỉ dùng khi chưa chạy các chức năng nhập xuất thuốc)")]
		[DisplayName("Cho phép sửa số lượng tồn(Chỉ dùng khi chưa chạy các chức năng nhập xuất thuốc)")]
		public bool Chophepsuasoluong { get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001F81C File Offset: 0x0001DA1C
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x0001F833 File Offset: 0x0001DA33
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Nhóm thuốc khi in danh mục")]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Nhóm thuốc theo lại khi in danh mục thuốc")]
		public bool NhomthuocIndanhmuc { get; set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001F83C File Offset: 0x0001DA3C
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x0001F853 File Offset: 0x0001DA53
		[Browsable(true)]
		[DisplayName("Nhóm thuốc khi in giá")]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Nhóm thuốc theo mục khi in giá")]
		public bool NhomthuocIngia { get; set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x0001F85C File Offset: 0x0001DA5C
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x0001F873 File Offset: 0x0001DA73
		[Browsable(true)]
		[DisplayName("Lưu ngay sau khi sửa trên lưới")]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Cho phép sau khi sửa trên lưới, nhấn enter sẽ lưu ngay thông tin")]
		public bool LuuNgaysaukhisua { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001F87C File Offset: 0x0001DA7C
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x0001F893 File Offset: 0x0001DA93
		[DisplayName("Tiêu đề in danh mục thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Tiêu đề danh mục thuốc")]
		public string TieudeInDanhmucThuoc { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001F89C File Offset: 0x0001DA9C
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001F8B3 File Offset: 0x0001DAB3
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tiêu đề in giá thuốc")]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Tiêu đề in giá thuốc")]
		public string TieudeBaocaoGiathuoc { get; set; }
	}
}
