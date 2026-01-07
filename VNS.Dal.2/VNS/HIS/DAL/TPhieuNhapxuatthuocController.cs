using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200026A RID: 618
	[DataObject]
	public class TPhieuNhapxuatthuocController
	{
		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x06004C88 RID: 19592 RVA: 0x00131FB0 File Offset: 0x001301B0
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

		// Token: 0x06004C89 RID: 19593 RVA: 0x00132020 File Offset: 0x00130220
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuNhapxuatthuocCollection FetchAll()
		{
			TPhieuNhapxuatthuocCollection tphieuNhapxuatthuocCollection = new TPhieuNhapxuatthuocCollection();
			Query query = new Query(TPhieuNhapxuatthuoc.Schema);
			tphieuNhapxuatthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuNhapxuatthuocCollection;
		}

		// Token: 0x06004C8A RID: 19594 RVA: 0x00132054 File Offset: 0x00130254
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocCollection FetchByID(object IdPhieu)
		{
			return new TPhieuNhapxuatthuocCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06004C8B RID: 19595 RVA: 0x00132080 File Offset: 0x00130280
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocCollection FetchByQuery(Query qry)
		{
			TPhieuNhapxuatthuocCollection tphieuNhapxuatthuocCollection = new TPhieuNhapxuatthuocCollection();
			tphieuNhapxuatthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuNhapxuatthuocCollection;
		}

		// Token: 0x06004C8C RID: 19596 RVA: 0x001320A8 File Offset: 0x001302A8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TPhieuNhapxuatthuoc>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06004C8D RID: 19597 RVA: 0x001320C4 File Offset: 0x001302C4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TPhieuNhapxuatthuoc>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06004C8E RID: 19598 RVA: 0x001320E0 File Offset: 0x001302E0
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

		// Token: 0x06004C8F RID: 19599 RVA: 0x0013224C File Offset: 0x0013044C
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

		// Token: 0x04000E0C RID: 3596
		private TPhieuNhapxuatthuoc thisSchemaLoad = new TPhieuNhapxuatthuoc();

		// Token: 0x04000E0D RID: 3597
		private string userName = string.Empty;
	}
}
