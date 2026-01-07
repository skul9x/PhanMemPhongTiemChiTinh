using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000118 RID: 280
	[DataObject]
	public class KcbThanhtoanChitietController
	{
		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x00093D4C File Offset: 0x00091F4C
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

		// Token: 0x06002690 RID: 9872 RVA: 0x00093DBC File Offset: 0x00091FBC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbThanhtoanChitietCollection FetchAll()
		{
			KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new KcbThanhtoanChitietCollection();
			Query query = new Query(KcbThanhtoanChitiet.Schema);
			kcbThanhtoanChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbThanhtoanChitietCollection;
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x00093DF0 File Offset: 0x00091FF0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanChitietCollection FetchByID(object IdChitiet)
		{
			return new KcbThanhtoanChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x00093E1C File Offset: 0x0009201C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanChitietCollection FetchByQuery(Query qry)
		{
			KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new KcbThanhtoanChitietCollection();
			kcbThanhtoanChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbThanhtoanChitietCollection;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x00093E44 File Offset: 0x00092044
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<KcbThanhtoanChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x00093E60 File Offset: 0x00092060
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<KcbThanhtoanChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x00093E7C File Offset: 0x0009207C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdThanhtoan, string MadoituongGia, decimal? PtramBhytGoc, decimal PtramBhyt, decimal? SoLuong, decimal DonGia, decimal BnhanChitra, decimal BhytChitra, decimal PhuThu, byte TuTuc, int IdPhieu, int IdPhieuChitiet, int IdDichvu, int IdChitietdichvu, string TenChitietdichvu, string TenBhyt, string DonviTinh, int? SttIn, int? IdKhoakcb, short? IdPhongkham, short? IdBacsiChidinh, byte IdLoaithanhtoan, string TenLoaithanhtoan, string MaDoituongKcb, string KieuChietkhau, decimal? TileChietkhau, decimal? TienChietkhau, byte? TrangthaiHuy, byte? TrangthaiBhyt, byte? TrangthaiChuyen, byte? TinhChiphi, byte NoiTru, int? IdGoi, byte? TrongGoi, long? IdKham, byte? NguonGoc, long? IdThanhtoanhuy, long? IdLichsuDoituongKcb, string MatheBhyt, DateTime NgayTao, string NguoiTao, decimal? TyleTt)
		{
			new KcbThanhtoanChitiet
			{
				IdThanhtoan = IdThanhtoan,
				MadoituongGia = MadoituongGia,
				PtramBhytGoc = PtramBhytGoc,
				PtramBhyt = PtramBhyt,
				SoLuong = SoLuong,
				DonGia = DonGia,
				BnhanChitra = BnhanChitra,
				BhytChitra = BhytChitra,
				PhuThu = PhuThu,
				TuTuc = TuTuc,
				IdPhieu = IdPhieu,
				IdPhieuChitiet = IdPhieuChitiet,
				IdDichvu = IdDichvu,
				IdChitietdichvu = IdChitietdichvu,
				TenChitietdichvu = TenChitietdichvu,
				TenBhyt = TenBhyt,
				DonviTinh = DonviTinh,
				SttIn = SttIn,
				IdKhoakcb = IdKhoakcb,
				IdPhongkham = IdPhongkham,
				IdBacsiChidinh = IdBacsiChidinh,
				IdLoaithanhtoan = IdLoaithanhtoan,
				TenLoaithanhtoan = TenLoaithanhtoan,
				MaDoituongKcb = MaDoituongKcb,
				KieuChietkhau = KieuChietkhau,
				TileChietkhau = TileChietkhau,
				TienChietkhau = TienChietkhau,
				TrangthaiHuy = TrangthaiHuy,
				TrangthaiBhyt = TrangthaiBhyt,
				TrangthaiChuyen = TrangthaiChuyen,
				TinhChiphi = TinhChiphi,
				NoiTru = NoiTru,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				IdKham = IdKham,
				NguonGoc = NguonGoc,
				IdThanhtoanhuy = IdThanhtoanhuy,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				TyleTt = TyleTt
			}.Save(this.UserName);
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x00094014 File Offset: 0x00092214
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitiet, long IdThanhtoan, string MadoituongGia, decimal? PtramBhytGoc, decimal PtramBhyt, decimal? SoLuong, decimal DonGia, decimal BnhanChitra, decimal BhytChitra, decimal PhuThu, byte TuTuc, int IdPhieu, int IdPhieuChitiet, int IdDichvu, int IdChitietdichvu, string TenChitietdichvu, string TenBhyt, string DonviTinh, int? SttIn, int? IdKhoakcb, short? IdPhongkham, short? IdBacsiChidinh, byte IdLoaithanhtoan, string TenLoaithanhtoan, string MaDoituongKcb, string KieuChietkhau, decimal? TileChietkhau, decimal? TienChietkhau, byte? TrangthaiHuy, byte? TrangthaiBhyt, byte? TrangthaiChuyen, byte? TinhChiphi, byte NoiTru, int? IdGoi, byte? TrongGoi, long? IdKham, byte? NguonGoc, long? IdThanhtoanhuy, long? IdLichsuDoituongKcb, string MatheBhyt, DateTime NgayTao, string NguoiTao, decimal? TyleTt)
		{
			KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
			kcbThanhtoanChitiet.MarkOld();
			kcbThanhtoanChitiet.IsLoaded = true;
			kcbThanhtoanChitiet.IdChitiet = IdChitiet;
			kcbThanhtoanChitiet.IdThanhtoan = IdThanhtoan;
			kcbThanhtoanChitiet.MadoituongGia = MadoituongGia;
			kcbThanhtoanChitiet.PtramBhytGoc = PtramBhytGoc;
			kcbThanhtoanChitiet.PtramBhyt = PtramBhyt;
			kcbThanhtoanChitiet.SoLuong = SoLuong;
			kcbThanhtoanChitiet.DonGia = DonGia;
			kcbThanhtoanChitiet.BnhanChitra = BnhanChitra;
			kcbThanhtoanChitiet.BhytChitra = BhytChitra;
			kcbThanhtoanChitiet.PhuThu = PhuThu;
			kcbThanhtoanChitiet.TuTuc = TuTuc;
			kcbThanhtoanChitiet.IdPhieu = IdPhieu;
			kcbThanhtoanChitiet.IdPhieuChitiet = IdPhieuChitiet;
			kcbThanhtoanChitiet.IdDichvu = IdDichvu;
			kcbThanhtoanChitiet.IdChitietdichvu = IdChitietdichvu;
			kcbThanhtoanChitiet.TenChitietdichvu = TenChitietdichvu;
			kcbThanhtoanChitiet.TenBhyt = TenBhyt;
			kcbThanhtoanChitiet.DonviTinh = DonviTinh;
			kcbThanhtoanChitiet.SttIn = SttIn;
			kcbThanhtoanChitiet.IdKhoakcb = IdKhoakcb;
			kcbThanhtoanChitiet.IdPhongkham = IdPhongkham;
			kcbThanhtoanChitiet.IdBacsiChidinh = IdBacsiChidinh;
			kcbThanhtoanChitiet.IdLoaithanhtoan = IdLoaithanhtoan;
			kcbThanhtoanChitiet.TenLoaithanhtoan = TenLoaithanhtoan;
			kcbThanhtoanChitiet.MaDoituongKcb = MaDoituongKcb;
			kcbThanhtoanChitiet.KieuChietkhau = KieuChietkhau;
			kcbThanhtoanChitiet.TileChietkhau = TileChietkhau;
			kcbThanhtoanChitiet.TienChietkhau = TienChietkhau;
			kcbThanhtoanChitiet.TrangthaiHuy = TrangthaiHuy;
			kcbThanhtoanChitiet.TrangthaiBhyt = TrangthaiBhyt;
			kcbThanhtoanChitiet.TrangthaiChuyen = TrangthaiChuyen;
			kcbThanhtoanChitiet.TinhChiphi = TinhChiphi;
			kcbThanhtoanChitiet.NoiTru = NoiTru;
			kcbThanhtoanChitiet.IdGoi = IdGoi;
			kcbThanhtoanChitiet.TrongGoi = TrongGoi;
			kcbThanhtoanChitiet.IdKham = IdKham;
			kcbThanhtoanChitiet.NguonGoc = NguonGoc;
			kcbThanhtoanChitiet.IdThanhtoanhuy = IdThanhtoanhuy;
			kcbThanhtoanChitiet.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbThanhtoanChitiet.MatheBhyt = MatheBhyt;
			kcbThanhtoanChitiet.NgayTao = NgayTao;
			kcbThanhtoanChitiet.NguoiTao = NguoiTao;
			kcbThanhtoanChitiet.TyleTt = TyleTt;
			kcbThanhtoanChitiet.Save(this.UserName);
		}

		// Token: 0x04000866 RID: 2150
		private KcbThanhtoanChitiet thisSchemaLoad = new KcbThanhtoanChitiet();

		// Token: 0x04000867 RID: 2151
		private string userName = string.Empty;
	}
}
