using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D6 RID: 470
	[DataObject]
	public class TPhieuNhapxuatthuocController
	{
		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06003773 RID: 14195 RVA: 0x000D78A8 File Offset: 0x000D5AA8
		protected string UserName
		{
			get
			{
				if (this.userName.Length == 0)
				{
					if (HttpContext.Current != null)
					{
						this.userName = HttpContext.Current.User.Identity.Name;
					}
					else
					{
						this.userName = Thread.CurrentPrincipal.Identity.Name;
					}
				}
				return this.userName;
			}
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x000D7918 File Offset: 0x000D5B18
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuNhapxuatthuocCollection FetchAll()
		{
			TPhieuNhapxuatthuocCollection tphieuNhapxuatthuocCollection = new TPhieuNhapxuatthuocCollection();
			Query query = new Query(TPhieuNhapxuatthuoc.Schema);
			tphieuNhapxuatthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuNhapxuatthuocCollection;
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x000D794C File Offset: 0x000D5B4C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocCollection FetchByID(object IdPhieu)
		{
			return new TPhieuNhapxuatthuocCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000D7978 File Offset: 0x000D5B78
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocCollection FetchByQuery(Query qry)
		{
			TPhieuNhapxuatthuocCollection tphieuNhapxuatthuocCollection = new TPhieuNhapxuatthuocCollection();
			tphieuNhapxuatthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuNhapxuatthuocCollection;
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x000D79A0 File Offset: 0x000D5BA0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TPhieuNhapxuatthuoc>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x000D79BC File Offset: 0x000D5BBC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TPhieuNhapxuatthuoc>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000D79D8 File Offset: 0x000D5BD8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieu, string SoHoadon, DateTime NgayHoadon, short? IdKhonhap, short? IdKhoxuat, decimal? Vat, string MaNhacungcap, string MotaThem, string NguoiGiao, string NguoiNhan, string NguoiHuy, short? IdNhanvien, byte? SttHthi, byte? TrangThai, DateTime? NgayTao, string NguoiTao, string NguoiSua, DateTime? NgaySua, decimal? TongTien, byte? LoaiPhieu, string TenLoaiphieu, short? IdNhanvienXacnhan, string NguoiXacnhan, DateTime? NgayXacnhan, short? IdKhoalinh, string KieuThuocvattu, string SoChungtuKemtheo, byte? PhieuVay, string TkNo, string TkCo, byte? DuTru, string HoidongThanhly, string DiadiemThanhly, string YkienDexuat, DateTime? ThoigianThanhlyTu, DateTime? ThoigianThanhlyDen, byte? NoiTru)
		{
			new TPhieuNhapxuatthuoc
			{
				MaPhieu = MaPhieu,
				SoHoadon = SoHoadon,
				NgayHoadon = NgayHoadon,
				IdKhonhap = IdKhonhap,
				IdKhoxuat = IdKhoxuat,
				Vat = Vat,
				MaNhacungcap = MaNhacungcap,
				MotaThem = MotaThem,
				NguoiGiao = NguoiGiao,
				NguoiNhan = NguoiNhan,
				NguoiHuy = NguoiHuy,
				IdNhanvien = IdNhanvien,
				SttHthi = SttHthi,
				TrangThai = TrangThai,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				TongTien = TongTien,
				LoaiPhieu = LoaiPhieu,
				TenLoaiphieu = TenLoaiphieu,
				IdNhanvienXacnhan = IdNhanvienXacnhan,
				NguoiXacnhan = NguoiXacnhan,
				NgayXacnhan = NgayXacnhan,
				IdKhoalinh = IdKhoalinh,
				KieuThuocvattu = KieuThuocvattu,
				SoChungtuKemtheo = SoChungtuKemtheo,
				PhieuVay = PhieuVay,
				TkNo = TkNo,
				TkCo = TkCo,
				DuTru = DuTru,
				HoidongThanhly = HoidongThanhly,
				DiadiemThanhly = DiadiemThanhly,
				YkienDexuat = YkienDexuat,
				ThoigianThanhlyTu = ThoigianThanhlyTu,
				ThoigianThanhlyDen = ThoigianThanhlyDen,
				NoiTru = NoiTru
			}.Save(this.UserName);
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x000D7B44 File Offset: 0x000D5D44
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieu, string MaPhieu, string SoHoadon, DateTime NgayHoadon, short? IdKhonhap, short? IdKhoxuat, decimal? Vat, string MaNhacungcap, string MotaThem, string NguoiGiao, string NguoiNhan, string NguoiHuy, short? IdNhanvien, byte? SttHthi, byte? TrangThai, DateTime? NgayTao, string NguoiTao, string NguoiSua, DateTime? NgaySua, decimal? TongTien, byte? LoaiPhieu, string TenLoaiphieu, short? IdNhanvienXacnhan, string NguoiXacnhan, DateTime? NgayXacnhan, short? IdKhoalinh, string KieuThuocvattu, string SoChungtuKemtheo, byte? PhieuVay, string TkNo, string TkCo, byte? DuTru, string HoidongThanhly, string DiadiemThanhly, string YkienDexuat, DateTime? ThoigianThanhlyTu, DateTime? ThoigianThanhlyDen, byte? NoiTru)
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = new TPhieuNhapxuatthuoc();
			tphieuNhapxuatthuoc.MarkOld();
			tphieuNhapxuatthuoc.IsLoaded = true;
			tphieuNhapxuatthuoc.IdPhieu = IdPhieu;
			tphieuNhapxuatthuoc.MaPhieu = MaPhieu;
			tphieuNhapxuatthuoc.SoHoadon = SoHoadon;
			tphieuNhapxuatthuoc.NgayHoadon = NgayHoadon;
			tphieuNhapxuatthuoc.IdKhonhap = IdKhonhap;
			tphieuNhapxuatthuoc.IdKhoxuat = IdKhoxuat;
			tphieuNhapxuatthuoc.Vat = Vat;
			tphieuNhapxuatthuoc.MaNhacungcap = MaNhacungcap;
			tphieuNhapxuatthuoc.MotaThem = MotaThem;
			tphieuNhapxuatthuoc.NguoiGiao = NguoiGiao;
			tphieuNhapxuatthuoc.NguoiNhan = NguoiNhan;
			tphieuNhapxuatthuoc.NguoiHuy = NguoiHuy;
			tphieuNhapxuatthuoc.IdNhanvien = IdNhanvien;
			tphieuNhapxuatthuoc.SttHthi = SttHthi;
			tphieuNhapxuatthuoc.TrangThai = TrangThai;
			tphieuNhapxuatthuoc.NgayTao = NgayTao;
			tphieuNhapxuatthuoc.NguoiTao = NguoiTao;
			tphieuNhapxuatthuoc.NguoiSua = NguoiSua;
			tphieuNhapxuatthuoc.NgaySua = NgaySua;
			tphieuNhapxuatthuoc.TongTien = TongTien;
			tphieuNhapxuatthuoc.LoaiPhieu = LoaiPhieu;
			tphieuNhapxuatthuoc.TenLoaiphieu = TenLoaiphieu;
			tphieuNhapxuatthuoc.IdNhanvienXacnhan = IdNhanvienXacnhan;
			tphieuNhapxuatthuoc.NguoiXacnhan = NguoiXacnhan;
			tphieuNhapxuatthuoc.NgayXacnhan = NgayXacnhan;
			tphieuNhapxuatthuoc.IdKhoalinh = IdKhoalinh;
			tphieuNhapxuatthuoc.KieuThuocvattu = KieuThuocvattu;
			tphieuNhapxuatthuoc.SoChungtuKemtheo = SoChungtuKemtheo;
			tphieuNhapxuatthuoc.PhieuVay = PhieuVay;
			tphieuNhapxuatthuoc.TkNo = TkNo;
			tphieuNhapxuatthuoc.TkCo = TkCo;
			tphieuNhapxuatthuoc.DuTru = DuTru;
			tphieuNhapxuatthuoc.HoidongThanhly = HoidongThanhly;
			tphieuNhapxuatthuoc.DiadiemThanhly = DiadiemThanhly;
			tphieuNhapxuatthuoc.YkienDexuat = YkienDexuat;
			tphieuNhapxuatthuoc.ThoigianThanhlyTu = ThoigianThanhlyTu;
			tphieuNhapxuatthuoc.ThoigianThanhlyDen = ThoigianThanhlyDen;
			tphieuNhapxuatthuoc.NoiTru = NoiTru;
			tphieuNhapxuatthuoc.Save(this.UserName);
		}

		// Token: 0x040009CE RID: 2510
		private TPhieuNhapxuatthuoc thisSchemaLoad = new TPhieuNhapxuatthuoc();

		// Token: 0x040009CF RID: 2511
		private string userName = string.Empty;
	}
}
