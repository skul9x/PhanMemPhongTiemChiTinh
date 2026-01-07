using System;
using System.ComponentModel;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000087 RID: 135
	public class ThuocProperties
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x00024018 File Offset: 0x00022218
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00024078 File Offset: 0x00022278
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0002408F File Offset: 0x0002228F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình xuất thuốc khi kê đơn")]
		[Description("Cho phép hiển thị cấu hình xuất thuốc khi kê đơn. Mặc định nếu không cho phép thì trừ theo STT bán,Ngày hết hạn gần nhất")]
		[DisplayName("Hiển thị cấu hình xuất thuốc khi kê đơn")]
		public bool ApdungCauhinhXuatthuoc { get; set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00024098 File Offset: 0x00022298
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x000240AF File Offset: 0x000222AF
		[DisplayName("Cho phép sửa giá bán")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cập nhật số lượng tồn")]
		[Description("Cho phép sửa giá bán")]
		public bool Chophepsuagiaban { get; set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x000240B8 File Offset: 0x000222B8
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x000240CF File Offset: 0x000222CF
		[Category("Cấu hình cập nhật số lượng tồn")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Cho phép sửa số lượng tồn(Chỉ dùng khi chưa chạy các chức năng nhập xuất thuốc)")]
		[DisplayName("Cho phép sửa số lượng tồn(Chỉ dùng khi chưa chạy các chức năng nhập xuất thuốc)")]
		public bool Chophepsuasoluong { get; set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x000240D8 File Offset: 0x000222D8
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x000240EF File Offset: 0x000222EF
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Nhóm thuốc theo lại khi in danh mục thuốc")]
		[DisplayName("Nhóm thuốc khi in danh mục")]
		public bool NhomthuocIndanhmuc { get; set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x000240F8 File Offset: 0x000222F8
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x0002410F File Offset: 0x0002230F
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Nhóm thuốc theo mục khi in giá")]
		[DisplayName("Nhóm thuốc khi in giá")]
		public bool NhomthuocIngia { get; set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00024118 File Offset: 0x00022318
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0002412F File Offset: 0x0002232F
		[DisplayName("Lưu ngay sau khi sửa trên lưới")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Cho phép sau khi sửa trên lưới, nhấn enter sẽ lưu ngay thông tin")]
		public bool LuuNgaysaukhisua { get; set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00024138 File Offset: 0x00022338
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0002414F File Offset: 0x0002234F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Tiêu đề in danh mục thuốc")]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Tiêu đề danh mục thuốc")]
		public string TieudeInDanhmucThuoc { get; set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00024158 File Offset: 0x00022358
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0002416F File Offset: 0x0002236F
		[Browsable(true)]
		[DisplayName("Tiêu đề in giá thuốc")]
		[ReadOnly(false)]
		[Category("Cấu hình danh mục thuốc")]
		[Description("Tiêu đề in giá thuốc")]
		public string TieudeBaocaoGiathuoc { get; set; }
	}
}
