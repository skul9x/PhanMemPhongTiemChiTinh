using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200027D RID: 637
	[DataObject]
	public class TPhieuXuatthuocBenhnhanChitietController
	{
		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x06004F16 RID: 20246 RVA: 0x0013B62C File Offset: 0x0013982C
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

		// Token: 0x06004F17 RID: 20247 RVA: 0x0013B69C File Offset: 0x0013989C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuXuatthuocBenhnhanChitietCollection FetchAll()
		{
			TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new TPhieuXuatthuocBenhnhanChitietCollection();
			Query query = new Query(TPhieuXuatthuocBenhnhanChitiet.Schema);
			tphieuXuatthuocBenhnhanChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuXuatthuocBenhnhanChitietCollection;
		}

		// Token: 0x06004F18 RID: 20248 RVA: 0x0013B6D0 File Offset: 0x001398D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanChitietCollection FetchByID(object IdPhieuChitiet)
		{
			return new TPhieuXuatthuocBenhnhanChitietCollection().Where("id_phieu_chitiet", IdPhieuChitiet).Load();
		}

		// Token: 0x06004F19 RID: 20249 RVA: 0x0013B6FC File Offset: 0x001398FC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanChitietCollection FetchByQuery(Query qry)
		{
			TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new TPhieuXuatthuocBenhnhanChitietCollection();
			tphieuXuatthuocBenhnhanChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuXuatthuocBenhnhanChitietCollection;
		}

		// Token: 0x06004F1A RID: 20250 RVA: 0x0013B724 File Offset: 0x00139924
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhanChitiet>.Delete(IdPhieuChitiet) == 1;
		}

		// Token: 0x06004F1B RID: 20251 RVA: 0x0013B740 File Offset: 0x00139940
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhanChitiet>.Destroy(IdPhieuChitiet) == 1;
		}

		// Token: 0x06004F1C RID: 20252 RVA: 0x0013B75C File Offset: 0x0013995C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdPhieu, short? IdKho, int IdThuoc, decimal SoLuong, decimal DonGia, decimal GiaNhap, decimal? GiaBan, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string SoLo, int Vat, DateTime NgayHethan, long IdChitietdonthuoc, long? IdDonthuoc, string ChiDan, long? IdThuockho, string MaNhacungcap, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
		{
			new TPhieuXuatthuocBenhnhanChitiet
			{
				IdPhieu = IdPhieu,
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				SoLuong = SoLuong,
				DonGia = DonGia,
				GiaNhap = GiaNhap,
				GiaBan = GiaBan,
				GiaBhyt = GiaBhyt,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				SoLo = SoLo,
				Vat = Vat,
				NgayHethan = NgayHethan,
				IdChitietdonthuoc = IdChitietdonthuoc,
				IdDonthuoc = IdDonthuoc,
				ChiDan = ChiDan,
				IdThuockho = IdThuockho,
				MaNhacungcap = MaNhacungcap,
				NgayNhap = NgayNhap,
				SoDky = SoDky,
				SoQdinhthau = SoQdinhthau
			}.Save(this.UserName);
		}

		// Token: 0x06004F1D RID: 20253 RVA: 0x0013B838 File Offset: 0x00139A38
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuChitiet, long IdPhieu, short? IdKho, int IdThuoc, decimal SoLuong, decimal DonGia, decimal GiaNhap, decimal? GiaBan, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string SoLo, int Vat, DateTime NgayHethan, long IdChitietdonthuoc, long? IdDonthuoc, string ChiDan, long? IdThuockho, string MaNhacungcap, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
		{
			TPhieuXuatthuocBenhnhanChitiet tphieuXuatthuocBenhnhanChitiet = new TPhieuXuatthuocBenhnhanChitiet();
			tphieuXuatthuocBenhnhanChitiet.MarkOld();
			tphieuXuatthuocBenhnhanChitiet.IsLoaded = true;
			tphieuXuatthuocBenhnhanChitiet.IdPhieuChitiet = IdPhieuChitiet;
			tphieuXuatthuocBenhnhanChitiet.IdPhieu = IdPhieu;
			tphieuXuatthuocBenhnhanChitiet.IdKho = IdKho;
			tphieuXuatthuocBenhnhanChitiet.IdThuoc = IdThuoc;
			tphieuXuatthuocBenhnhanChitiet.SoLuong = SoLuong;
			tphieuXuatthuocBenhnhanChitiet.DonGia = DonGia;
			tphieuXuatthuocBenhnhanChitiet.GiaNhap = GiaNhap;
			tphieuXuatthuocBenhnhanChitiet.GiaBan = GiaBan;
			tphieuXuatthuocBenhnhanChitiet.GiaBhyt = GiaBhyt;
			tphieuXuatthuocBenhnhanChitiet.PhuthuDungtuyen = PhuthuDungtuyen;
			tphieuXuatthuocBenhnhanChitiet.PhuthuTraituyen = PhuthuTraituyen;
			tphieuXuatthuocBenhnhanChitiet.SoLo = SoLo;
			tphieuXuatthuocBenhnhanChitiet.Vat = Vat;
			tphieuXuatthuocBenhnhanChitiet.NgayHethan = NgayHethan;
			tphieuXuatthuocBenhnhanChitiet.IdChitietdonthuoc = IdChitietdonthuoc;
			tphieuXuatthuocBenhnhanChitiet.IdDonthuoc = IdDonthuoc;
			tphieuXuatthuocBenhnhanChitiet.ChiDan = ChiDan;
			tphieuXuatthuocBenhnhanChitiet.IdThuockho = IdThuockho;
			tphieuXuatthuocBenhnhanChitiet.MaNhacungcap = MaNhacungcap;
			tphieuXuatthuocBenhnhanChitiet.NgayNhap = NgayNhap;
			tphieuXuatthuocBenhnhanChitiet.SoDky = SoDky;
			tphieuXuatthuocBenhnhanChitiet.SoQdinhthau = SoQdinhthau;
			tphieuXuatthuocBenhnhanChitiet.Save(this.UserName);
		}

		// Token: 0x04000E88 RID: 3720
		private TPhieuXuatthuocBenhnhanChitiet thisSchemaLoad = new TPhieuXuatthuocBenhnhanChitiet();

		// Token: 0x04000E89 RID: 3721
		private string userName = string.Empty;
	}
}
