using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000099 RID: 153
	[DataObject]
	public class KcbDangkyKcbController
	{
		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000463C4 File Offset: 0x000445C4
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

		// Token: 0x060012D3 RID: 4819 RVA: 0x00046434 File Offset: 0x00044634
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDangkyKcbCollection FetchAll()
		{
			KcbDangkyKcbCollection kcbDangkyKcbCollection = new KcbDangkyKcbCollection();
			Query query = new Query(KcbDangkyKcb.Schema);
			kcbDangkyKcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDangkyKcbCollection;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00046468 File Offset: 0x00044668
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkyKcbCollection FetchByID(object IdKham)
		{
			return new KcbDangkyKcbCollection().Where("id_kham", IdKham).Load();
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00046494 File Offset: 0x00044694
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkyKcbCollection FetchByQuery(Query qry)
		{
			KcbDangkyKcbCollection kcbDangkyKcbCollection = new KcbDangkyKcbCollection();
			kcbDangkyKcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDangkyKcbCollection;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x000464BC File Offset: 0x000446BC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKham)
		{
			return ActiveRecord<KcbDangkyKcb>.Delete(IdKham) == 1;
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000464D8 File Offset: 0x000446D8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKham)
		{
			return ActiveRecord<KcbDangkyKcb>.Destroy(IdKham) == 1;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x000464F4 File Offset: 0x000446F4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string MadoituongGia, decimal DonGia, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal? BhytChitra, decimal? BnhanChitra, DateTime? NgayDangky, DateTime? NgayTiepdon, decimal? PhuThu, short? IdPhongkham, short? IdBacsikham, byte TrangthaiThanhtoan, long? IdThanhtoan, DateTime? NgayThanhtoan, string NguoiThanhtoan, byte? TrangthaiIn, byte? TrangThai, byte? TrangthaiHuy, short? SttKham, short? IdDichvuKcb, string TenDichvuKcb, byte? Noitru, string MaKhoaThuchien, byte? TuTuc, byte? KhamNgoaigio, string MaPhongStt, long? IdCha, byte? LaPhidichvukemtheo, string MaDoituongkcb, short? IdDoituongkcb, byte? IdLoaidoituongkcb, short? IdKhoakcb, string NhomBaocao, string NguoiChuyen, DateTime? NgayChuyen, string LydoChuyen, byte? TrangthaiChuyen, int? IdKieukham, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, byte? NguonThanhtoan, string NguoiTao, DateTime? NgaySua, string NguoiSua, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? DachidinhCls, byte? DakeDonthuoc)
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
				DakeDonthuoc = DakeDonthuoc
			}.Save(this.UserName);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x00046714 File Offset: 0x00044914
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdKham, long IdBenhnhan, string MaLuotkham, string MadoituongGia, decimal DonGia, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal? BhytChitra, decimal? BnhanChitra, DateTime? NgayDangky, DateTime? NgayTiepdon, decimal? PhuThu, short? IdPhongkham, short? IdBacsikham, byte TrangthaiThanhtoan, long? IdThanhtoan, DateTime? NgayThanhtoan, string NguoiThanhtoan, byte? TrangthaiIn, byte? TrangThai, byte? TrangthaiHuy, short? SttKham, short? IdDichvuKcb, string TenDichvuKcb, byte? Noitru, string MaKhoaThuchien, byte? TuTuc, byte? KhamNgoaigio, string MaPhongStt, long? IdCha, byte? LaPhidichvukemtheo, string MaDoituongkcb, short? IdDoituongkcb, byte? IdLoaidoituongkcb, short? IdKhoakcb, string NhomBaocao, string NguoiChuyen, DateTime? NgayChuyen, string LydoChuyen, byte? TrangthaiChuyen, int? IdKieukham, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, byte? NguonThanhtoan, string NguoiTao, DateTime? NgaySua, string NguoiSua, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? DachidinhCls, byte? DakeDonthuoc)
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
			kcbDangkyKcb.Save(this.UserName);
		}

		// Token: 0x0400040D RID: 1037
		private KcbDangkyKcb thisSchemaLoad = new KcbDangkyKcb();

		// Token: 0x0400040E RID: 1038
		private string userName = string.Empty;
	}
}
