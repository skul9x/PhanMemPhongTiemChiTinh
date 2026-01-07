using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000271 RID: 625
	[DataObject]
	public class TPhieutrathuocKholeVekhochanChitietController
	{
		// Token: 0x17001A4A RID: 6730
		// (get) Token: 0x06004D7E RID: 19838 RVA: 0x001357B8 File Offset: 0x001339B8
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

		// Token: 0x06004D7F RID: 19839 RVA: 0x00135828 File Offset: 0x00133A28
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieutrathuocKholeVekhochanChitietCollection FetchAll()
		{
			TPhieutrathuocKholeVekhochanChitietCollection tphieutrathuocKholeVekhochanChitietCollection = new TPhieutrathuocKholeVekhochanChitietCollection();
			Query query = new Query(TPhieutrathuocKholeVekhochanChitiet.Schema);
			tphieutrathuocKholeVekhochanChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieutrathuocKholeVekhochanChitietCollection;
		}

		// Token: 0x06004D80 RID: 19840 RVA: 0x0013585C File Offset: 0x00133A5C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanChitietCollection FetchByID(object IdPhieuChitiet)
		{
			return new TPhieutrathuocKholeVekhochanChitietCollection().Where("id_phieu_chitiet", IdPhieuChitiet).Load();
		}

		// Token: 0x06004D81 RID: 19841 RVA: 0x00135888 File Offset: 0x00133A88
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanChitietCollection FetchByQuery(Query qry)
		{
			TPhieutrathuocKholeVekhochanChitietCollection tphieutrathuocKholeVekhochanChitietCollection = new TPhieutrathuocKholeVekhochanChitietCollection();
			tphieutrathuocKholeVekhochanChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieutrathuocKholeVekhochanChitietCollection;
		}

		// Token: 0x06004D82 RID: 19842 RVA: 0x001358B0 File Offset: 0x00133AB0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochanChitiet>.Delete(IdPhieuChitiet) == 1;
		}

		// Token: 0x06004D83 RID: 19843 RVA: 0x001358CC File Offset: 0x00133ACC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochanChitiet>.Destroy(IdPhieuChitiet) == 1;
		}

		// Token: 0x06004D84 RID: 19844 RVA: 0x001358E8 File Offset: 0x00133AE8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdPhieu, DateTime NgayHethan, int IdThuoc, decimal GiaNhap, decimal GiaBan, decimal? DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, int SoLuong, string SoLo, int? ChietKhau, decimal ThanhTien, decimal Vat, long? IdThuockho, long? IdChuyen, string MaNhacungcap, string KieuThuocvattu, short? ThangDu, decimal? GiaBhyt, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
		{
			new TPhieutrathuocKholeVekhochanChitiet
			{
				IdPhieu = IdPhieu,
				NgayHethan = NgayHethan,
				IdThuoc = IdThuoc,
				GiaNhap = GiaNhap,
				GiaBan = GiaBan,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				SoLuong = SoLuong,
				SoLo = SoLo,
				ChietKhau = ChietKhau,
				ThanhTien = ThanhTien,
				Vat = Vat,
				IdThuockho = IdThuockho,
				IdChuyen = IdChuyen,
				MaNhacungcap = MaNhacungcap,
				KieuThuocvattu = KieuThuocvattu,
				ThangDu = ThangDu,
				GiaBhyt = GiaBhyt,
				NgayNhap = NgayNhap,
				SoDky = SoDky,
				SoQdinhthau = SoQdinhthau
			}.Save(this.UserName);
		}

		// Token: 0x06004D85 RID: 19845 RVA: 0x001359CC File Offset: 0x00133BCC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuChitiet, long IdPhieu, DateTime NgayHethan, int IdThuoc, decimal GiaNhap, decimal GiaBan, decimal? DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, int SoLuong, string SoLo, int? ChietKhau, decimal ThanhTien, decimal Vat, long? IdThuockho, long? IdChuyen, string MaNhacungcap, string KieuThuocvattu, short? ThangDu, decimal? GiaBhyt, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
		{
			TPhieutrathuocKholeVekhochanChitiet tphieutrathuocKholeVekhochanChitiet = new TPhieutrathuocKholeVekhochanChitiet();
			tphieutrathuocKholeVekhochanChitiet.MarkOld();
			tphieutrathuocKholeVekhochanChitiet.IsLoaded = true;
			tphieutrathuocKholeVekhochanChitiet.IdPhieuChitiet = IdPhieuChitiet;
			tphieutrathuocKholeVekhochanChitiet.IdPhieu = IdPhieu;
			tphieutrathuocKholeVekhochanChitiet.NgayHethan = NgayHethan;
			tphieutrathuocKholeVekhochanChitiet.IdThuoc = IdThuoc;
			tphieutrathuocKholeVekhochanChitiet.GiaNhap = GiaNhap;
			tphieutrathuocKholeVekhochanChitiet.GiaBan = GiaBan;
			tphieutrathuocKholeVekhochanChitiet.DonGia = DonGia;
			tphieutrathuocKholeVekhochanChitiet.PhuthuDungtuyen = PhuthuDungtuyen;
			tphieutrathuocKholeVekhochanChitiet.PhuthuTraituyen = PhuthuTraituyen;
			tphieutrathuocKholeVekhochanChitiet.SoLuong = SoLuong;
			tphieutrathuocKholeVekhochanChitiet.SoLo = SoLo;
			tphieutrathuocKholeVekhochanChitiet.ChietKhau = ChietKhau;
			tphieutrathuocKholeVekhochanChitiet.ThanhTien = ThanhTien;
			tphieutrathuocKholeVekhochanChitiet.Vat = Vat;
			tphieutrathuocKholeVekhochanChitiet.IdThuockho = IdThuockho;
			tphieutrathuocKholeVekhochanChitiet.IdChuyen = IdChuyen;
			tphieutrathuocKholeVekhochanChitiet.MaNhacungcap = MaNhacungcap;
			tphieutrathuocKholeVekhochanChitiet.KieuThuocvattu = KieuThuocvattu;
			tphieutrathuocKholeVekhochanChitiet.ThangDu = ThangDu;
			tphieutrathuocKholeVekhochanChitiet.GiaBhyt = GiaBhyt;
			tphieutrathuocKholeVekhochanChitiet.NgayNhap = NgayNhap;
			tphieutrathuocKholeVekhochanChitiet.SoDky = SoDky;
			tphieutrathuocKholeVekhochanChitiet.SoQdinhthau = SoQdinhthau;
			tphieutrathuocKholeVekhochanChitiet.Save(this.UserName);
		}

		// Token: 0x04000E39 RID: 3641
		private TPhieutrathuocKholeVekhochanChitiet thisSchemaLoad = new TPhieutrathuocKholeVekhochanChitiet();

		// Token: 0x04000E3A RID: 3642
		private string userName = string.Empty;
	}
}
