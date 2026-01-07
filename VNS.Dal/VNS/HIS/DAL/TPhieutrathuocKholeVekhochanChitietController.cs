using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DD RID: 477
	[DataObject]
	public class TPhieutrathuocKholeVekhochanChitietController
	{
		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06003869 RID: 14441 RVA: 0x000DB0B0 File Offset: 0x000D92B0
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

		// Token: 0x0600386A RID: 14442 RVA: 0x000DB120 File Offset: 0x000D9320
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieutrathuocKholeVekhochanChitietCollection FetchAll()
		{
			TPhieutrathuocKholeVekhochanChitietCollection tphieutrathuocKholeVekhochanChitietCollection = new TPhieutrathuocKholeVekhochanChitietCollection();
			Query query = new Query(TPhieutrathuocKholeVekhochanChitiet.Schema);
			tphieutrathuocKholeVekhochanChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieutrathuocKholeVekhochanChitietCollection;
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x000DB154 File Offset: 0x000D9354
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanChitietCollection FetchByID(object IdPhieuChitiet)
		{
			return new TPhieutrathuocKholeVekhochanChitietCollection().Where("id_phieu_chitiet", IdPhieuChitiet).Load();
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x000DB180 File Offset: 0x000D9380
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanChitietCollection FetchByQuery(Query qry)
		{
			TPhieutrathuocKholeVekhochanChitietCollection tphieutrathuocKholeVekhochanChitietCollection = new TPhieutrathuocKholeVekhochanChitietCollection();
			tphieutrathuocKholeVekhochanChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieutrathuocKholeVekhochanChitietCollection;
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x000DB1A8 File Offset: 0x000D93A8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochanChitiet>.Delete(IdPhieuChitiet) == 1;
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x000DB1C4 File Offset: 0x000D93C4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochanChitiet>.Destroy(IdPhieuChitiet) == 1;
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x000DB1E0 File Offset: 0x000D93E0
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

		// Token: 0x06003870 RID: 14448 RVA: 0x000DB2C4 File Offset: 0x000D94C4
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

		// Token: 0x040009FB RID: 2555
		private TPhieutrathuocKholeVekhochanChitiet thisSchemaLoad = new TPhieutrathuocKholeVekhochanChitiet();

		// Token: 0x040009FC RID: 2556
		private string userName = string.Empty;
	}
}
