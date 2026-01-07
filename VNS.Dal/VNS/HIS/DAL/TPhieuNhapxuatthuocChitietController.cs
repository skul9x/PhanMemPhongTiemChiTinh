using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D5 RID: 469
	[DataObject]
	public class TPhieuNhapxuatthuocChitietController
	{
		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x000D7530 File Offset: 0x000D5730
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

		// Token: 0x0600376B RID: 14187 RVA: 0x000D75A0 File Offset: 0x000D57A0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuNhapxuatthuocChitietCollection FetchAll()
		{
			TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = new TPhieuNhapxuatthuocChitietCollection();
			Query query = new Query(TPhieuNhapxuatthuocChitiet.Schema);
			tphieuNhapxuatthuocChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuNhapxuatthuocChitietCollection;
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x000D75D4 File Offset: 0x000D57D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocChitietCollection FetchByID(object IdPhieuchitiet)
		{
			return new TPhieuNhapxuatthuocChitietCollection().Where("id_phieuchitiet", IdPhieuchitiet).Load();
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x000D7600 File Offset: 0x000D5800
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocChitietCollection FetchByQuery(Query qry)
		{
			TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = new TPhieuNhapxuatthuocChitietCollection();
			tphieuNhapxuatthuocChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuNhapxuatthuocChitietCollection;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x000D7628 File Offset: 0x000D5828
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuchitiet)
		{
			return ActiveRecord<TPhieuNhapxuatthuocChitiet>.Delete(IdPhieuchitiet) == 1;
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x000D7644 File Offset: 0x000D5844
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuchitiet)
		{
			return ActiveRecord<TPhieuNhapxuatthuocChitiet>.Destroy(IdPhieuchitiet) == 1;
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x000D7660 File Offset: 0x000D5860
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdPhieu, DateTime NgayHethan, int IdThuoc, decimal GiaNhap, decimal GiaBan, decimal? DonGia, short ThangDu, int SoLuong, int? SluongChia, string SoLo, decimal? ChietKhau, decimal? ThanhTien, decimal? Vat, long? IdThuockho, long? IdChuyen, string MaNhacungcap, string MotaThem, string KieuThuocvattu, byte? CoBhyt, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
		{
			new TPhieuNhapxuatthuocChitiet
			{
				IdPhieu = IdPhieu,
				NgayHethan = NgayHethan,
				IdThuoc = IdThuoc,
				GiaNhap = GiaNhap,
				GiaBan = GiaBan,
				DonGia = DonGia,
				ThangDu = ThangDu,
				SoLuong = SoLuong,
				SluongChia = SluongChia,
				SoLo = SoLo,
				ChietKhau = ChietKhau,
				ThanhTien = ThanhTien,
				Vat = Vat,
				IdThuockho = IdThuockho,
				IdChuyen = IdChuyen,
				MaNhacungcap = MaNhacungcap,
				MotaThem = MotaThem,
				KieuThuocvattu = KieuThuocvattu,
				CoBhyt = CoBhyt,
				GiaBhyt = GiaBhyt,
				GiaBhytCu = GiaBhytCu,
				GiaPhuthuDungtuyen = GiaPhuthuDungtuyen,
				GiaPhuthuTraituyen = GiaPhuthuTraituyen,
				NgayNhap = NgayNhap,
				SoDky = SoDky,
				SoQdinhthau = SoQdinhthau
			}.Save(this.UserName);
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x000D7768 File Offset: 0x000D5968
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuchitiet, long IdPhieu, DateTime NgayHethan, int IdThuoc, decimal GiaNhap, decimal GiaBan, decimal? DonGia, short ThangDu, int SoLuong, int? SluongChia, string SoLo, decimal? ChietKhau, decimal? ThanhTien, decimal? Vat, long? IdThuockho, long? IdChuyen, string MaNhacungcap, string MotaThem, string KieuThuocvattu, byte? CoBhyt, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
		{
			TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet = new TPhieuNhapxuatthuocChitiet();
			tphieuNhapxuatthuocChitiet.MarkOld();
			tphieuNhapxuatthuocChitiet.IsLoaded = true;
			tphieuNhapxuatthuocChitiet.IdPhieuchitiet = IdPhieuchitiet;
			tphieuNhapxuatthuocChitiet.IdPhieu = IdPhieu;
			tphieuNhapxuatthuocChitiet.NgayHethan = NgayHethan;
			tphieuNhapxuatthuocChitiet.IdThuoc = IdThuoc;
			tphieuNhapxuatthuocChitiet.GiaNhap = GiaNhap;
			tphieuNhapxuatthuocChitiet.GiaBan = GiaBan;
			tphieuNhapxuatthuocChitiet.DonGia = DonGia;
			tphieuNhapxuatthuocChitiet.ThangDu = ThangDu;
			tphieuNhapxuatthuocChitiet.SoLuong = SoLuong;
			tphieuNhapxuatthuocChitiet.SluongChia = SluongChia;
			tphieuNhapxuatthuocChitiet.SoLo = SoLo;
			tphieuNhapxuatthuocChitiet.ChietKhau = ChietKhau;
			tphieuNhapxuatthuocChitiet.ThanhTien = ThanhTien;
			tphieuNhapxuatthuocChitiet.Vat = Vat;
			tphieuNhapxuatthuocChitiet.IdThuockho = IdThuockho;
			tphieuNhapxuatthuocChitiet.IdChuyen = IdChuyen;
			tphieuNhapxuatthuocChitiet.MaNhacungcap = MaNhacungcap;
			tphieuNhapxuatthuocChitiet.MotaThem = MotaThem;
			tphieuNhapxuatthuocChitiet.KieuThuocvattu = KieuThuocvattu;
			tphieuNhapxuatthuocChitiet.CoBhyt = CoBhyt;
			tphieuNhapxuatthuocChitiet.GiaBhyt = GiaBhyt;
			tphieuNhapxuatthuocChitiet.GiaBhytCu = GiaBhytCu;
			tphieuNhapxuatthuocChitiet.GiaPhuthuDungtuyen = GiaPhuthuDungtuyen;
			tphieuNhapxuatthuocChitiet.GiaPhuthuTraituyen = GiaPhuthuTraituyen;
			tphieuNhapxuatthuocChitiet.NgayNhap = NgayNhap;
			tphieuNhapxuatthuocChitiet.SoDky = SoDky;
			tphieuNhapxuatthuocChitiet.SoQdinhthau = SoQdinhthau;
			tphieuNhapxuatthuocChitiet.Save(this.UserName);
		}

		// Token: 0x040009CC RID: 2508
		private TPhieuNhapxuatthuocChitiet thisSchemaLoad = new TPhieuNhapxuatthuocChitiet();

		// Token: 0x040009CD RID: 2509
		private string userName = string.Empty;
	}
}
