using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E0 RID: 224
	[DataObject]
	public class KcbThanhtoanChitietController
	{
		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x00072BFC File Offset: 0x00070DFC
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

		// Token: 0x06001E05 RID: 7685 RVA: 0x00072C6C File Offset: 0x00070E6C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbThanhtoanChitietCollection FetchAll()
		{
			KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new KcbThanhtoanChitietCollection();
			Query query = new Query(KcbThanhtoanChitiet.Schema);
			kcbThanhtoanChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbThanhtoanChitietCollection;
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x00072CA0 File Offset: 0x00070EA0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanChitietCollection FetchByID(object IdChitiet)
		{
			return new KcbThanhtoanChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x00072CCC File Offset: 0x00070ECC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanChitietCollection FetchByQuery(Query qry)
		{
			KcbThanhtoanChitietCollection kcbThanhtoanChitietCollection = new KcbThanhtoanChitietCollection();
			kcbThanhtoanChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbThanhtoanChitietCollection;
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00072CF4 File Offset: 0x00070EF4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<KcbThanhtoanChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00072D10 File Offset: 0x00070F10
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<KcbThanhtoanChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x00072D2C File Offset: 0x00070F2C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdThanhtoan, string MadoituongGia, decimal? PtramBhytGoc, decimal PtramBhyt, int SoLuong, decimal DonGia, decimal BnhanChitra, decimal BhytChitra, decimal PhuThu, byte TuTuc, int IdPhieu, int IdPhieuChitiet, int IdDichvu, int IdChitietdichvu, string TenChitietdichvu, string TenBhyt, string DonviTinh, int? SttIn, int? IdKhoakcb, short? IdPhongkham, short? IdBacsiChidinh, byte IdLoaithanhtoan, string TenLoaithanhtoan, string MaDoituongKcb, string KieuChietkhau, decimal? TileChietkhau, decimal? TienChietkhau, byte? TrangthaiHuy, byte? TrangthaiBhyt, byte? TrangthaiChuyen, byte? TinhChiphi, byte NoiTru, int? IdGoi, byte? TrongGoi, long? IdKham, byte? NguonGoc, long? IdThanhtoanhuy, long? IdLichsuDoituongKcb, string MatheBhyt, DateTime NgayTao, string NguoiTao)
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
				NguoiTao = NguoiTao
			}.Save(this.UserName);
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x00072EBC File Offset: 0x000710BC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitiet, long IdThanhtoan, string MadoituongGia, decimal? PtramBhytGoc, decimal PtramBhyt, int SoLuong, decimal DonGia, decimal BnhanChitra, decimal BhytChitra, decimal PhuThu, byte TuTuc, int IdPhieu, int IdPhieuChitiet, int IdDichvu, int IdChitietdichvu, string TenChitietdichvu, string TenBhyt, string DonviTinh, int? SttIn, int? IdKhoakcb, short? IdPhongkham, short? IdBacsiChidinh, byte IdLoaithanhtoan, string TenLoaithanhtoan, string MaDoituongKcb, string KieuChietkhau, decimal? TileChietkhau, decimal? TienChietkhau, byte? TrangthaiHuy, byte? TrangthaiBhyt, byte? TrangthaiChuyen, byte? TinhChiphi, byte NoiTru, int? IdGoi, byte? TrongGoi, long? IdKham, byte? NguonGoc, long? IdThanhtoanhuy, long? IdLichsuDoituongKcb, string MatheBhyt, DateTime NgayTao, string NguoiTao)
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
			kcbThanhtoanChitiet.Save(this.UserName);
		}

		// Token: 0x04000673 RID: 1651
		private KcbThanhtoanChitiet thisSchemaLoad = new KcbThanhtoanChitiet();

		// Token: 0x04000674 RID: 1652
		private string userName = string.Empty;
	}
}
