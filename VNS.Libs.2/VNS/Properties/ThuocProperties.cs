using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000029 RID: 41
	public class ThuocProperties
	{
		// Token: 0x06000323 RID: 803 RVA: 0x00006EF8 File Offset: 0x000050F8
		public ThuocProperties()
		{
			this.TieudeInDanhmucThuoc = "Danh mục thuốc";
			this.TieudeBaocaoGiathuoc = "GIÁ THUỐC ĐỐI TƯỢNG";
			this.NhomthuocIngia = true;
			this.NhomthuocIngia = true;
			this.LuuNgaysaukhisua = false;
			this.Chophepsuagiaban = true;
			this.Chophepsuasoluong = false;
			this.ApdungCauhinhXuatthuoc = false;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00006F58 File Offset: 0x00005158
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00006F6F File Offset: 0x0000516F
		[DisplayName("Hiển thị cấu hình xuất thuốc khi kê đơn")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xuất thuốc khi kê đơn")]
		[Description("Cho phép hiển thị cấu hình xuất thuốc khi kê đơn. Mặc định nếu không cho phép thì trừ theo STT bán,Ngày hết hạn gần nhất")]
		public bool ApdungCauhinhXuatthuoc { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00006F78 File Offset: 0x00005178
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00006F8F File Offset: 0x0000518F
		[Category("Cấu hình cập nhật số lượng tồn")]
		[Description("Cho phép sửa giá bán")]
		[ReadOnly(false)]
		[DisplayName("Cho phép sửa giá bán")]
		[Browsable(true)]
		public bool Chophepsuagiaban { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00006F98 File Offset: 0x00005198
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00006FAF File Offset: 0x000051AF
		[ReadOnly(false)]
		[Category("Cấu hình cập nhật số lượng tồn")]
		[Description("Cho phép sửa số lượng tồn(Chỉ dùng khi chưa chạy các chức năng nhập xuất thuốc)")]
		[DisplayName("Cho phép sửa số lượng tồn(Chỉ dùng khi chưa chạy các chức năng nhập xuất thuốc)")]
		[Browsable(true)]
		public bool Chophepsuasoluong { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00006FB8 File Offset: 0x000051B8
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00006FCF File Offset: 0x000051CF
		[DisplayName("Nhóm thuốc khi in danh mục")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Nhóm thuốc theo lại khi in danh mục thuốc")]
		public bool NhomthuocIndanhmuc { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00006FD8 File Offset: 0x000051D8
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00006FEF File Offset: 0x000051EF
		[Description("Nhóm thuốc theo mục khi in giá")]
		[DisplayName("Nhóm thuốc khi in giá")]
		[Category("Cấu hình danh mục thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool NhomthuocIngia { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00006FF8 File Offset: 0x000051F8
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0000700F File Offset: 0x0000520F
		[Category("Cấu hình danh mục thuốc")]
		[Description("Cho phép sau khi sửa trên lưới, nhấn enter sẽ lưu ngay thông tin")]
		[Browsable(true)]
		[DisplayName("Lưu ngay sau khi sửa trên lưới")]
		[ReadOnly(false)]
		public bool LuuNgaysaukhisua { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00007018 File Offset: 0x00005218
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000702F File Offset: 0x0000522F
		[Description("Tiêu đề danh mục thuốc")]
		[DisplayName("Tiêu đề in danh mục thuốc")]
		[Category("Cấu hình danh mục thuốc")]
		[Browsable(true)]
		[ReadOnly(false)]
		public string TieudeInDanhmucThuoc { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00007038 File Offset: 0x00005238
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0000704F File Offset: 0x0000524F
		[DisplayName("Tiêu đề in giá thuốc")]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Tiêu đề in giá thuốc")]
		[ReadOnly(false)]
		[Browsable(true)]
		public string TieudeBaocaoGiathuoc { get; set; }
	}
}
