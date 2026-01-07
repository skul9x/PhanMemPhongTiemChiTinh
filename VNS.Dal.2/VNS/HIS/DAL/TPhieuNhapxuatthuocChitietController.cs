using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000269 RID: 617
	[DataObject]
	public class TPhieuNhapxuatthuocChitietController
	{
		// Token: 0x170019F0 RID: 6640
		// (get) Token: 0x06004C7F RID: 19583 RVA: 0x00131C38 File Offset: 0x0012FE38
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

		// Token: 0x06004C80 RID: 19584 RVA: 0x00131CA8 File Offset: 0x0012FEA8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuNhapxuatthuocChitietCollection FetchAll()
		{
			TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = new TPhieuNhapxuatthuocChitietCollection();
			Query query = new Query(TPhieuNhapxuatthuocChitiet.Schema);
			tphieuNhapxuatthuocChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuNhapxuatthuocChitietCollection;
		}

		// Token: 0x06004C81 RID: 19585 RVA: 0x00131CDC File Offset: 0x0012FEDC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocChitietCollection FetchByID(object IdPhieuchitiet)
		{
			return new TPhieuNhapxuatthuocChitietCollection().Where("id_phieuchitiet", IdPhieuchitiet).Load();
		}

		// Token: 0x06004C82 RID: 19586 RVA: 0x00131D08 File Offset: 0x0012FF08
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuNhapxuatthuocChitietCollection FetchByQuery(Query qry)
		{
			TPhieuNhapxuatthuocChitietCollection tphieuNhapxuatthuocChitietCollection = new TPhieuNhapxuatthuocChitietCollection();
			tphieuNhapxuatthuocChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuNhapxuatthuocChitietCollection;
		}

		// Token: 0x06004C83 RID: 19587 RVA: 0x00131D30 File Offset: 0x0012FF30
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuchitiet)
		{
			return ActiveRecord<TPhieuNhapxuatthuocChitiet>.Delete(IdPhieuchitiet) == 1;
		}

		// Token: 0x06004C84 RID: 19588 RVA: 0x00131D4C File Offset: 0x0012FF4C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuchitiet)
		{
			return ActiveRecord<TPhieuNhapxuatthuocChitiet>.Destroy(IdPhieuchitiet) == 1;
		}

		// Token: 0x06004C85 RID: 19589 RVA: 0x00131D68 File Offset: 0x0012FF68
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdPhieu, DateTime NgayHethan, int IdThuoc, decimal GiaNhap, decimal GiaBan, decimal? DonGia, short ThangDu, decimal? SoLuong, decimal? SluongChia, string SoLo, decimal? ChietKhau, decimal? ThanhTien, decimal? Vat, long? IdThuockho, long? IdChuyen, string MaNhacungcap, string MotaThem, string KieuThuocvattu, byte? CoBhyt, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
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

		// Token: 0x06004C86 RID: 19590 RVA: 0x00131E70 File Offset: 0x00130070
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuchitiet, long IdPhieu, DateTime NgayHethan, int IdThuoc, decimal GiaNhap, decimal GiaBan, decimal? DonGia, short ThangDu, decimal? SoLuong, decimal? SluongChia, string SoLo, decimal? ChietKhau, decimal? ThanhTien, decimal? Vat, long? IdThuockho, long? IdChuyen, string MaNhacungcap, string MotaThem, string KieuThuocvattu, byte? CoBhyt, decimal? GiaBhyt, decimal? GiaBhytCu, decimal? GiaPhuthuDungtuyen, decimal? GiaPhuthuTraituyen, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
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

		// Token: 0x04000E0A RID: 3594
		private TPhieuNhapxuatthuocChitiet thisSchemaLoad = new TPhieuNhapxuatthuocChitiet();

		// Token: 0x04000E0B RID: 3595
		private string userName = string.Empty;
	}
}
