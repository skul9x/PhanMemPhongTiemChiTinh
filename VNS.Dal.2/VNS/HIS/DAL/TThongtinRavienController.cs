using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200028A RID: 650
	[DataObject]
	public class TThongtinRavienController
	{
		// Token: 0x17001B5F RID: 7007
		// (get) Token: 0x0600508E RID: 20622 RVA: 0x00140AB4 File Offset: 0x0013ECB4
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

		// Token: 0x0600508F RID: 20623 RVA: 0x00140B24 File Offset: 0x0013ED24
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThongtinRavienCollection FetchAll()
		{
			TThongtinRavienCollection tthongtinRavienCollection = new TThongtinRavienCollection();
			Query query = new Query(TThongtinRavien.Schema);
			tthongtinRavienCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthongtinRavienCollection;
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x00140B58 File Offset: 0x0013ED58
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThongtinRavienCollection FetchByID(object SoPhieuRavien)
		{
			return new TThongtinRavienCollection().Where("SO_PHIEU_RAVIEN", SoPhieuRavien).Load();
		}

		// Token: 0x06005091 RID: 20625 RVA: 0x00140B84 File Offset: 0x0013ED84
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThongtinRavienCollection FetchByQuery(Query qry)
		{
			TThongtinRavienCollection tthongtinRavienCollection = new TThongtinRavienCollection();
			tthongtinRavienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthongtinRavienCollection;
		}

		// Token: 0x06005092 RID: 20626 RVA: 0x00140BAC File Offset: 0x0013EDAC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SoPhieuRavien)
		{
			return ActiveRecord<TThongtinRavien>.Delete(SoPhieuRavien) == 1;
		}

		// Token: 0x06005093 RID: 20627 RVA: 0x00140BC8 File Offset: 0x0013EDC8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SoPhieuRavien)
		{
			return ActiveRecord<TThongtinRavien>.Destroy(SoPhieuRavien) == 1;
		}

		// Token: 0x06005094 RID: 20628 RVA: 0x00140BE4 File Offset: 0x0013EDE4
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

		// Token: 0x06005095 RID: 20629 RVA: 0x00140D90 File Offset: 0x0013EF90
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

		// Token: 0x04000ECB RID: 3787
		private TThongtinRavien thisSchemaLoad = new TThongtinRavien();

		// Token: 0x04000ECC RID: 3788
		private string userName = string.Empty;
	}
}
