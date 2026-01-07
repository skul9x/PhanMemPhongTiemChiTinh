using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000158 RID: 344
	[DataObject]
	public class MethaDonthuocChitietController
	{
		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x000B34F4 File Offset: 0x000B16F4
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

		// Token: 0x06002EFC RID: 12028 RVA: 0x000B3564 File Offset: 0x000B1764
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public MethaDonthuocChitietCollection FetchAll()
		{
			MethaDonthuocChitietCollection methaDonthuocChitietCollection = new MethaDonthuocChitietCollection();
			Query query = new Query(MethaDonthuocChitiet.Schema);
			methaDonthuocChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return methaDonthuocChitietCollection;
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000B3598 File Offset: 0x000B1798
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaDonthuocChitietCollection FetchByID(object IdDonthuocChitiet)
		{
			return new MethaDonthuocChitietCollection().Where("id_donthuoc_chitiet", IdDonthuocChitiet).Load();
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000B35C4 File Offset: 0x000B17C4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaDonthuocChitietCollection FetchByQuery(Query qry)
		{
			MethaDonthuocChitietCollection methaDonthuocChitietCollection = new MethaDonthuocChitietCollection();
			methaDonthuocChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return methaDonthuocChitietCollection;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000B35EC File Offset: 0x000B17EC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDonthuocChitiet)
		{
			return ActiveRecord<MethaDonthuocChitiet>.Delete(IdDonthuocChitiet) == 1;
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x000B3608 File Offset: 0x000B1808
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDonthuocChitiet)
		{
			return ActiveRecord<MethaDonthuocChitiet>.Destroy(IdDonthuocChitiet) == 1;
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x000B3624 File Offset: 0x000B1824
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdDonthuocChitiet, long IdDonthuoc, DateTime? NgayKedon, int? IdThuoc, long? IdThuockho, int? IdKho, int? IdLoaithuoc, decimal? SoLuong, DateTime? NgayHethan, decimal? SoluongSua, decimal? SoluongLinh, decimal? DonGia, DateTime? NgayNhap, decimal? GiaNhap, decimal? GiaBan, decimal? GiaBhyt, string SoLo, decimal? Vat, byte? TuTuc, decimal? Phuthu, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? TrangThai, byte? DaDung, byte? HuyThuoc, string NguoiHuy, DateTime? NgayHuy, string LydoHuy, long? IdHoadon, byte? TrangthaiThanhtoan, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string LastAction)
		{
			new MethaDonthuocChitiet
			{
				IdDonthuocChitiet = IdDonthuocChitiet,
				IdDonthuoc = IdDonthuoc,
				NgayKedon = NgayKedon,
				IdThuoc = IdThuoc,
				IdThuockho = IdThuockho,
				IdKho = IdKho,
				IdLoaithuoc = IdLoaithuoc,
				SoLuong = SoLuong,
				NgayHethan = NgayHethan,
				SoluongSua = SoluongSua,
				SoluongLinh = SoluongLinh,
				DonGia = DonGia,
				NgayNhap = NgayNhap,
				GiaNhap = GiaNhap,
				GiaBan = GiaBan,
				GiaBhyt = GiaBhyt,
				SoLo = SoLo,
				Vat = Vat,
				TuTuc = TuTuc,
				Phuthu = Phuthu,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				TrangThai = TrangThai,
				DaDung = DaDung,
				HuyThuoc = HuyThuoc,
				NguoiHuy = NguoiHuy,
				NgayHuy = NgayHuy,
				LydoHuy = LydoHuy,
				IdHoadon = IdHoadon,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				LastAction = LastAction
			}.Save(this.UserName);
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x000B3780 File Offset: 0x000B1980
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdDonthuocChitiet, long IdDonthuoc, DateTime? NgayKedon, int? IdThuoc, long? IdThuockho, int? IdKho, int? IdLoaithuoc, decimal? SoLuong, DateTime? NgayHethan, decimal? SoluongSua, decimal? SoluongLinh, decimal? DonGia, DateTime? NgayNhap, decimal? GiaNhap, decimal? GiaBan, decimal? GiaBhyt, string SoLo, decimal? Vat, byte? TuTuc, decimal? Phuthu, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? TrangThai, byte? DaDung, byte? HuyThuoc, string NguoiHuy, DateTime? NgayHuy, string LydoHuy, long? IdHoadon, byte? TrangthaiThanhtoan, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string LastAction)
		{
			MethaDonthuocChitiet methaDonthuocChitiet = new MethaDonthuocChitiet();
			methaDonthuocChitiet.MarkOld();
			methaDonthuocChitiet.IsLoaded = true;
			methaDonthuocChitiet.IdDonthuocChitiet = IdDonthuocChitiet;
			methaDonthuocChitiet.IdDonthuoc = IdDonthuoc;
			methaDonthuocChitiet.NgayKedon = NgayKedon;
			methaDonthuocChitiet.IdThuoc = IdThuoc;
			methaDonthuocChitiet.IdThuockho = IdThuockho;
			methaDonthuocChitiet.IdKho = IdKho;
			methaDonthuocChitiet.IdLoaithuoc = IdLoaithuoc;
			methaDonthuocChitiet.SoLuong = SoLuong;
			methaDonthuocChitiet.NgayHethan = NgayHethan;
			methaDonthuocChitiet.SoluongSua = SoluongSua;
			methaDonthuocChitiet.SoluongLinh = SoluongLinh;
			methaDonthuocChitiet.DonGia = DonGia;
			methaDonthuocChitiet.NgayNhap = NgayNhap;
			methaDonthuocChitiet.GiaNhap = GiaNhap;
			methaDonthuocChitiet.GiaBan = GiaBan;
			methaDonthuocChitiet.GiaBhyt = GiaBhyt;
			methaDonthuocChitiet.SoLo = SoLo;
			methaDonthuocChitiet.Vat = Vat;
			methaDonthuocChitiet.TuTuc = TuTuc;
			methaDonthuocChitiet.Phuthu = Phuthu;
			methaDonthuocChitiet.PhuthuDungtuyen = PhuthuDungtuyen;
			methaDonthuocChitiet.PhuthuTraituyen = PhuthuTraituyen;
			methaDonthuocChitiet.TrangThai = TrangThai;
			methaDonthuocChitiet.DaDung = DaDung;
			methaDonthuocChitiet.HuyThuoc = HuyThuoc;
			methaDonthuocChitiet.NguoiHuy = NguoiHuy;
			methaDonthuocChitiet.NgayHuy = NgayHuy;
			methaDonthuocChitiet.LydoHuy = LydoHuy;
			methaDonthuocChitiet.IdHoadon = IdHoadon;
			methaDonthuocChitiet.TrangthaiThanhtoan = TrangthaiThanhtoan;
			methaDonthuocChitiet.NguoiTao = NguoiTao;
			methaDonthuocChitiet.NgayTao = NgayTao;
			methaDonthuocChitiet.NguoiSua = NguoiSua;
			methaDonthuocChitiet.NgaySua = NgaySua;
			methaDonthuocChitiet.LastAction = LastAction;
			methaDonthuocChitiet.Save(this.UserName);
		}

		// Token: 0x04000A04 RID: 2564
		private MethaDonthuocChitiet thisSchemaLoad = new MethaDonthuocChitiet();

		// Token: 0x04000A05 RID: 2565
		private string userName = string.Empty;
	}
}
