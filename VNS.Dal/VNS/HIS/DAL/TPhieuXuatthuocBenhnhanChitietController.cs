using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E9 RID: 489
	[DataObject]
	public class TPhieuXuatthuocBenhnhanChitietController
	{
		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06003A01 RID: 14849 RVA: 0x000E0F24 File Offset: 0x000DF124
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

		// Token: 0x06003A02 RID: 14850 RVA: 0x000E0F94 File Offset: 0x000DF194
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuXuatthuocBenhnhanChitietCollection FetchAll()
		{
			TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new TPhieuXuatthuocBenhnhanChitietCollection();
			Query query = new Query(TPhieuXuatthuocBenhnhanChitiet.Schema);
			tphieuXuatthuocBenhnhanChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuXuatthuocBenhnhanChitietCollection;
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x000E0FC8 File Offset: 0x000DF1C8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanChitietCollection FetchByID(object IdPhieuChitiet)
		{
			return new TPhieuXuatthuocBenhnhanChitietCollection().Where("id_phieu_chitiet", IdPhieuChitiet).Load();
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x000E0FF4 File Offset: 0x000DF1F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanChitietCollection FetchByQuery(Query qry)
		{
			TPhieuXuatthuocBenhnhanChitietCollection tphieuXuatthuocBenhnhanChitietCollection = new TPhieuXuatthuocBenhnhanChitietCollection();
			tphieuXuatthuocBenhnhanChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuXuatthuocBenhnhanChitietCollection;
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x000E101C File Offset: 0x000DF21C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhanChitiet>.Delete(IdPhieuChitiet) == 1;
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x000E1038 File Offset: 0x000DF238
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuChitiet)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhanChitiet>.Destroy(IdPhieuChitiet) == 1;
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x000E1054 File Offset: 0x000DF254
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdPhieu, short? IdKho, int IdThuoc, int SoLuong, decimal DonGia, decimal GiaNhap, decimal? GiaBan, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string SoLo, int Vat, DateTime NgayHethan, long IdChitietdonthuoc, long? IdDonthuoc, string ChiDan, long? IdThuockho, string MaNhacungcap, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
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

		// Token: 0x06003A08 RID: 14856 RVA: 0x000E1130 File Offset: 0x000DF330
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuChitiet, long IdPhieu, short? IdKho, int IdThuoc, int SoLuong, decimal DonGia, decimal GiaNhap, decimal? GiaBan, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string SoLo, int Vat, DateTime NgayHethan, long IdChitietdonthuoc, long? IdDonthuoc, string ChiDan, long? IdThuockho, string MaNhacungcap, DateTime? NgayNhap, string SoDky, string SoQdinhthau)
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

		// Token: 0x04000A4A RID: 2634
		private TPhieuXuatthuocBenhnhanChitiet thisSchemaLoad = new TPhieuXuatthuocBenhnhanChitiet();

		// Token: 0x04000A4B RID: 2635
		private string userName = string.Empty;
	}
}
