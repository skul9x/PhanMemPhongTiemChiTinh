using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C5 RID: 197
	[DataObject]
	public class KcbDangkyKcbController
	{
		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x0006304C File Offset: 0x0006124C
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

		// Token: 0x06001A11 RID: 6673 RVA: 0x000630BC File Offset: 0x000612BC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDangkyKcbCollection FetchAll()
		{
			KcbDangkyKcbCollection kcbDangkyKcbCollection = new KcbDangkyKcbCollection();
			Query query = new Query(KcbDangkyKcb.Schema);
			kcbDangkyKcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDangkyKcbCollection;
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x000630F0 File Offset: 0x000612F0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkyKcbCollection FetchByID(object IdKham)
		{
			return new KcbDangkyKcbCollection().Where("id_kham", IdKham).Load();
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0006311C File Offset: 0x0006131C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkyKcbCollection FetchByQuery(Query qry)
		{
			KcbDangkyKcbCollection kcbDangkyKcbCollection = new KcbDangkyKcbCollection();
			kcbDangkyKcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDangkyKcbCollection;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00063144 File Offset: 0x00061344
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKham)
		{
			return ActiveRecord<KcbDangkyKcb>.Delete(IdKham) == 1;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00063160 File Offset: 0x00061360
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKham)
		{
			return ActiveRecord<KcbDangkyKcb>.Destroy(IdKham) == 1;
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x0006317C File Offset: 0x0006137C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string MadoituongGia, decimal DonGia, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal? BhytChitra, decimal? BnhanChitra, DateTime? NgayDangky, DateTime? NgayTiepdon, decimal? PhuThu, short? IdPhongkham, short? IdBacsikham, byte TrangthaiThanhtoan, long? IdThanhtoan, DateTime? NgayThanhtoan, string NguoiThanhtoan, byte? TrangthaiIn, byte? TrangThai, byte? TrangthaiHuy, short? SttKham, short? IdDichvuKcb, string TenDichvuKcb, byte? Noitru, string MaKhoaThuchien, byte? TuTuc, byte? KhamNgoaigio, string MaPhongStt, long? IdCha, byte? LaPhidichvukemtheo, string MaDoituongkcb, short? IdDoituongkcb, byte? IdLoaidoituongkcb, short? IdKhoakcb, string NhomBaocao, string NguoiChuyen, DateTime? NgayChuyen, string LydoChuyen, byte? TrangthaiChuyen, int? IdKieukham, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, byte? NguonThanhtoan, string NguoiTao, DateTime? NgaySua, string NguoiSua, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? DachidinhCls, byte? DakeDonthuoc, decimal? TyleTt)
		{
			new KcbDangkyKcb
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MadoituongGia = MadoituongGia,
				DonGia = DonGia,
				PtramBhytGoc = PtramBhytGoc,
				PtramBhyt = PtramBhyt,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				NgayDangky = NgayDangky,
				NgayTiepdon = NgayTiepdon,
				PhuThu = PhuThu,
				IdPhongkham = IdPhongkham,
				IdBacsikham = IdBacsikham,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				IdThanhtoan = IdThanhtoan,
				NgayThanhtoan = NgayThanhtoan,
				NguoiThanhtoan = NguoiThanhtoan,
				TrangthaiIn = TrangthaiIn,
				TrangThai = TrangThai,
				TrangthaiHuy = TrangthaiHuy,
				SttKham = SttKham,
				IdDichvuKcb = IdDichvuKcb,
				TenDichvuKcb = TenDichvuKcb,
				Noitru = Noitru,
				MaKhoaThuchien = MaKhoaThuchien,
				TuTuc = TuTuc,
				KhamNgoaigio = KhamNgoaigio,
				MaPhongStt = MaPhongStt,
				IdCha = IdCha,
				LaPhidichvukemtheo = LaPhidichvukemtheo,
				MaDoituongkcb = MaDoituongkcb,
				IdDoituongkcb = IdDoituongkcb,
				IdLoaidoituongkcb = IdLoaidoituongkcb,
				IdKhoakcb = IdKhoakcb,
				NhomBaocao = NhomBaocao,
				NguoiChuyen = NguoiChuyen,
				NgayChuyen = NgayChuyen,
				LydoChuyen = LydoChuyen,
				TrangthaiChuyen = TrangthaiChuyen,
				IdKieukham = IdKieukham,
				TileChietkhau = TileChietkhau,
				TienChietkhau = TienChietkhau,
				KieuChietkhau = KieuChietkhau,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				NguonThanhtoan = NguonThanhtoan,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				DachidinhCls = DachidinhCls,
				DakeDonthuoc = DakeDonthuoc,
				TyleTt = TyleTt
			}.Save(this.UserName);
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x000633A4 File Offset: 0x000615A4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdKham, long IdBenhnhan, string MaLuotkham, string MadoituongGia, decimal DonGia, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal? BhytChitra, decimal? BnhanChitra, DateTime? NgayDangky, DateTime? NgayTiepdon, decimal? PhuThu, short? IdPhongkham, short? IdBacsikham, byte TrangthaiThanhtoan, long? IdThanhtoan, DateTime? NgayThanhtoan, string NguoiThanhtoan, byte? TrangthaiIn, byte? TrangThai, byte? TrangthaiHuy, short? SttKham, short? IdDichvuKcb, string TenDichvuKcb, byte? Noitru, string MaKhoaThuchien, byte? TuTuc, byte? KhamNgoaigio, string MaPhongStt, long? IdCha, byte? LaPhidichvukemtheo, string MaDoituongkcb, short? IdDoituongkcb, byte? IdLoaidoituongkcb, short? IdKhoakcb, string NhomBaocao, string NguoiChuyen, DateTime? NgayChuyen, string LydoChuyen, byte? TrangthaiChuyen, int? IdKieukham, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, byte? NguonThanhtoan, string NguoiTao, DateTime? NgaySua, string NguoiSua, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? DachidinhCls, byte? DakeDonthuoc, decimal? TyleTt)
		{
			KcbDangkyKcb kcbDangkyKcb = new KcbDangkyKcb();
			kcbDangkyKcb.MarkOld();
			kcbDangkyKcb.IsLoaded = true;
			kcbDangkyKcb.IdKham = IdKham;
			kcbDangkyKcb.IdBenhnhan = IdBenhnhan;
			kcbDangkyKcb.MaLuotkham = MaLuotkham;
			kcbDangkyKcb.MadoituongGia = MadoituongGia;
			kcbDangkyKcb.DonGia = DonGia;
			kcbDangkyKcb.PtramBhytGoc = PtramBhytGoc;
			kcbDangkyKcb.PtramBhyt = PtramBhyt;
			kcbDangkyKcb.BhytChitra = BhytChitra;
			kcbDangkyKcb.BnhanChitra = BnhanChitra;
			kcbDangkyKcb.NgayDangky = NgayDangky;
			kcbDangkyKcb.NgayTiepdon = NgayTiepdon;
			kcbDangkyKcb.PhuThu = PhuThu;
			kcbDangkyKcb.IdPhongkham = IdPhongkham;
			kcbDangkyKcb.IdBacsikham = IdBacsikham;
			kcbDangkyKcb.TrangthaiThanhtoan = TrangthaiThanhtoan;
			kcbDangkyKcb.IdThanhtoan = IdThanhtoan;
			kcbDangkyKcb.NgayThanhtoan = NgayThanhtoan;
			kcbDangkyKcb.NguoiThanhtoan = NguoiThanhtoan;
			kcbDangkyKcb.TrangthaiIn = TrangthaiIn;
			kcbDangkyKcb.TrangThai = TrangThai;
			kcbDangkyKcb.TrangthaiHuy = TrangthaiHuy;
			kcbDangkyKcb.SttKham = SttKham;
			kcbDangkyKcb.IdDichvuKcb = IdDichvuKcb;
			kcbDangkyKcb.TenDichvuKcb = TenDichvuKcb;
			kcbDangkyKcb.Noitru = Noitru;
			kcbDangkyKcb.MaKhoaThuchien = MaKhoaThuchien;
			kcbDangkyKcb.TuTuc = TuTuc;
			kcbDangkyKcb.KhamNgoaigio = KhamNgoaigio;
			kcbDangkyKcb.MaPhongStt = MaPhongStt;
			kcbDangkyKcb.IdCha = IdCha;
			kcbDangkyKcb.LaPhidichvukemtheo = LaPhidichvukemtheo;
			kcbDangkyKcb.MaDoituongkcb = MaDoituongkcb;
			kcbDangkyKcb.IdDoituongkcb = IdDoituongkcb;
			kcbDangkyKcb.IdLoaidoituongkcb = IdLoaidoituongkcb;
			kcbDangkyKcb.IdKhoakcb = IdKhoakcb;
			kcbDangkyKcb.NhomBaocao = NhomBaocao;
			kcbDangkyKcb.NguoiChuyen = NguoiChuyen;
			kcbDangkyKcb.NgayChuyen = NgayChuyen;
			kcbDangkyKcb.LydoChuyen = LydoChuyen;
			kcbDangkyKcb.TrangthaiChuyen = TrangthaiChuyen;
			kcbDangkyKcb.IdKieukham = IdKieukham;
			kcbDangkyKcb.TileChietkhau = TileChietkhau;
			kcbDangkyKcb.TienChietkhau = TienChietkhau;
			kcbDangkyKcb.KieuChietkhau = KieuChietkhau;
			kcbDangkyKcb.IdGoi = IdGoi;
			kcbDangkyKcb.TrongGoi = TrongGoi;
			kcbDangkyKcb.NguonThanhtoan = NguonThanhtoan;
			kcbDangkyKcb.NguoiTao = NguoiTao;
			kcbDangkyKcb.NgaySua = NgaySua;
			kcbDangkyKcb.NguoiSua = NguoiSua;
			kcbDangkyKcb.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbDangkyKcb.MatheBhyt = MatheBhyt;
			kcbDangkyKcb.IpMaytao = IpMaytao;
			kcbDangkyKcb.IpMaysua = IpMaysua;
			kcbDangkyKcb.TenMaytao = TenMaytao;
			kcbDangkyKcb.TenMaysua = TenMaysua;
			kcbDangkyKcb.DachidinhCls = DachidinhCls;
			kcbDangkyKcb.DakeDonthuoc = DakeDonthuoc;
			kcbDangkyKcb.TyleTt = TyleTt;
			kcbDangkyKcb.Save(this.UserName);
		}

		// Token: 0x040005CC RID: 1484
		private KcbDangkyKcb thisSchemaLoad = new KcbDangkyKcb();

		// Token: 0x040005CD RID: 1485
		private string userName = string.Empty;
	}
}
