using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F2 RID: 498
	[DataObject]
	public class TThongtinRavienController
	{
		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x06003B2E RID: 15150 RVA: 0x000E5858 File Offset: 0x000E3A58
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

		// Token: 0x06003B2F RID: 15151 RVA: 0x000E58C8 File Offset: 0x000E3AC8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThongtinRavienCollection FetchAll()
		{
			TThongtinRavienCollection tthongtinRavienCollection = new TThongtinRavienCollection();
			Query query = new Query(TThongtinRavien.Schema);
			tthongtinRavienCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthongtinRavienCollection;
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x000E58FC File Offset: 0x000E3AFC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThongtinRavienCollection FetchByID(object SoPhieuRavien)
		{
			return new TThongtinRavienCollection().Where("SO_PHIEU_RAVIEN", SoPhieuRavien).Load();
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x000E5928 File Offset: 0x000E3B28
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThongtinRavienCollection FetchByQuery(Query qry)
		{
			TThongtinRavienCollection tthongtinRavienCollection = new TThongtinRavienCollection();
			tthongtinRavienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthongtinRavienCollection;
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000E5950 File Offset: 0x000E3B50
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SoPhieuRavien)
		{
			return ActiveRecord<TThongtinRavien>.Delete(SoPhieuRavien) == 1;
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x000E596C File Offset: 0x000E3B6C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SoPhieuRavien)
		{
			return ActiveRecord<TThongtinRavien>.Destroy(SoPhieuRavien) == 1;
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x000E5988 File Offset: 0x000E3B88
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? PatientId, string PatientCode, string MaBa, int? IdKhoaRvien, int? IdKhoaNtru, int? TrangThai, string ChanDoan, string CachDtri, string TtrangBnhanRvien, string YkienDnghi, string NxetBvien, DateTime NgayRaVien, string NguoiTao, DateTime NgayTao, string MaBenh, DateTime? NgaySua, string NguoiSua, DateTime? NgayKetthuc, string NguoiKetthuc, string LoiDanThaythuoc, string MaYte, string SoLuuTru, int? ChoPhepTtoan, string BenhKemTheo, short? IdKetQuaDtri, short? IdKieuCvien, int? IdNoiBvienCden, byte ChuyenVien, string MbenhPhu, string ChanDoanPhu, string MbenhBchung, string ChanDoanBchung, string MbenhNnhan, string ChanDoanNnhan, string MbenhGphau, string ChanDoanGphau, byte PhopTthaiLsang, byte? DaIn, DateTime? NgayCapGiayRvien, DateTime? NgayTronVien, string LyDoTronVien, short? IdNguoiXacNhanTronVien, short? IdTtrangRavien, DateTime? NgayRaVienAo)
		{
			new TThongtinRavien
			{
				PatientId = PatientId,
				PatientCode = PatientCode,
				MaBa = MaBa,
				IdKhoaRvien = IdKhoaRvien,
				IdKhoaNtru = IdKhoaNtru,
				TrangThai = TrangThai,
				ChanDoan = ChanDoan,
				CachDtri = CachDtri,
				TtrangBnhanRvien = TtrangBnhanRvien,
				YkienDnghi = YkienDnghi,
				NxetBvien = NxetBvien,
				NgayRaVien = NgayRaVien,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				MaBenh = MaBenh,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				NgayKetthuc = NgayKetthuc,
				NguoiKetthuc = NguoiKetthuc,
				LoiDanThaythuoc = LoiDanThaythuoc,
				MaYte = MaYte,
				SoLuuTru = SoLuuTru,
				ChoPhepTtoan = ChoPhepTtoan,
				BenhKemTheo = BenhKemTheo,
				IdKetQuaDtri = IdKetQuaDtri,
				IdKieuCvien = IdKieuCvien,
				IdNoiBvienCden = IdNoiBvienCden,
				ChuyenVien = ChuyenVien,
				MbenhPhu = MbenhPhu,
				ChanDoanPhu = ChanDoanPhu,
				MbenhBchung = MbenhBchung,
				ChanDoanBchung = ChanDoanBchung,
				MbenhNnhan = MbenhNnhan,
				ChanDoanNnhan = ChanDoanNnhan,
				MbenhGphau = MbenhGphau,
				ChanDoanGphau = ChanDoanGphau,
				PhopTthaiLsang = PhopTthaiLsang,
				DaIn = DaIn,
				NgayCapGiayRvien = NgayCapGiayRvien,
				NgayTronVien = NgayTronVien,
				LyDoTronVien = LyDoTronVien,
				IdNguoiXacNhanTronVien = IdNguoiXacNhanTronVien,
				IdTtrangRavien = IdTtrangRavien,
				NgayRaVienAo = NgayRaVienAo
			}.Save(this.UserName);
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x000E5B34 File Offset: 0x000E3D34
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int SoPhieuRavien, int? PatientId, string PatientCode, string MaBa, int? IdKhoaRvien, int? IdKhoaNtru, int? TrangThai, string ChanDoan, string CachDtri, string TtrangBnhanRvien, string YkienDnghi, string NxetBvien, DateTime NgayRaVien, string NguoiTao, DateTime NgayTao, string MaBenh, DateTime? NgaySua, string NguoiSua, DateTime? NgayKetthuc, string NguoiKetthuc, string LoiDanThaythuoc, string MaYte, string SoLuuTru, int? ChoPhepTtoan, string BenhKemTheo, short? IdKetQuaDtri, short? IdKieuCvien, int? IdNoiBvienCden, byte ChuyenVien, string MbenhPhu, string ChanDoanPhu, string MbenhBchung, string ChanDoanBchung, string MbenhNnhan, string ChanDoanNnhan, string MbenhGphau, string ChanDoanGphau, byte PhopTthaiLsang, byte? DaIn, DateTime? NgayCapGiayRvien, DateTime? NgayTronVien, string LyDoTronVien, short? IdNguoiXacNhanTronVien, short? IdTtrangRavien, DateTime? NgayRaVienAo)
		{
			TThongtinRavien tthongtinRavien = new TThongtinRavien();
			tthongtinRavien.MarkOld();
			tthongtinRavien.IsLoaded = true;
			tthongtinRavien.SoPhieuRavien = SoPhieuRavien;
			tthongtinRavien.PatientId = PatientId;
			tthongtinRavien.PatientCode = PatientCode;
			tthongtinRavien.MaBa = MaBa;
			tthongtinRavien.IdKhoaRvien = IdKhoaRvien;
			tthongtinRavien.IdKhoaNtru = IdKhoaNtru;
			tthongtinRavien.TrangThai = TrangThai;
			tthongtinRavien.ChanDoan = ChanDoan;
			tthongtinRavien.CachDtri = CachDtri;
			tthongtinRavien.TtrangBnhanRvien = TtrangBnhanRvien;
			tthongtinRavien.YkienDnghi = YkienDnghi;
			tthongtinRavien.NxetBvien = NxetBvien;
			tthongtinRavien.NgayRaVien = NgayRaVien;
			tthongtinRavien.NguoiTao = NguoiTao;
			tthongtinRavien.NgayTao = NgayTao;
			tthongtinRavien.MaBenh = MaBenh;
			tthongtinRavien.NgaySua = NgaySua;
			tthongtinRavien.NguoiSua = NguoiSua;
			tthongtinRavien.NgayKetthuc = NgayKetthuc;
			tthongtinRavien.NguoiKetthuc = NguoiKetthuc;
			tthongtinRavien.LoiDanThaythuoc = LoiDanThaythuoc;
			tthongtinRavien.MaYte = MaYte;
			tthongtinRavien.SoLuuTru = SoLuuTru;
			tthongtinRavien.ChoPhepTtoan = ChoPhepTtoan;
			tthongtinRavien.BenhKemTheo = BenhKemTheo;
			tthongtinRavien.IdKetQuaDtri = IdKetQuaDtri;
			tthongtinRavien.IdKieuCvien = IdKieuCvien;
			tthongtinRavien.IdNoiBvienCden = IdNoiBvienCden;
			tthongtinRavien.ChuyenVien = ChuyenVien;
			tthongtinRavien.MbenhPhu = MbenhPhu;
			tthongtinRavien.ChanDoanPhu = ChanDoanPhu;
			tthongtinRavien.MbenhBchung = MbenhBchung;
			tthongtinRavien.ChanDoanBchung = ChanDoanBchung;
			tthongtinRavien.MbenhNnhan = MbenhNnhan;
			tthongtinRavien.ChanDoanNnhan = ChanDoanNnhan;
			tthongtinRavien.MbenhGphau = MbenhGphau;
			tthongtinRavien.ChanDoanGphau = ChanDoanGphau;
			tthongtinRavien.PhopTthaiLsang = PhopTthaiLsang;
			tthongtinRavien.DaIn = DaIn;
			tthongtinRavien.NgayCapGiayRvien = NgayCapGiayRvien;
			tthongtinRavien.NgayTronVien = NgayTronVien;
			tthongtinRavien.LyDoTronVien = LyDoTronVien;
			tthongtinRavien.IdNguoiXacNhanTronVien = IdNguoiXacNhanTronVien;
			tthongtinRavien.IdTtrangRavien = IdTtrangRavien;
			tthongtinRavien.NgayRaVienAo = NgayRaVienAo;
			tthongtinRavien.Save(this.UserName);
		}

		// Token: 0x04000A87 RID: 2695
		private TThongtinRavien thisSchemaLoad = new TThongtinRavien();

		// Token: 0x04000A88 RID: 2696
		private string userName = string.Empty;
	}
}
