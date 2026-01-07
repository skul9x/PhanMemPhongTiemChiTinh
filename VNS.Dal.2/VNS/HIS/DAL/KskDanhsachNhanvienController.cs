using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013D RID: 317
	[DataObject]
	public class KskDanhsachNhanvienController
	{
		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06002ACF RID: 10959 RVA: 0x000A3184 File Offset: 0x000A1384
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

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000A31F4 File Offset: 0x000A13F4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KskDanhsachNhanvienCollection FetchAll()
		{
			KskDanhsachNhanvienCollection kskDanhsachNhanvienCollection = new KskDanhsachNhanvienCollection();
			Query query = new Query(KskDanhsachNhanvien.Schema);
			kskDanhsachNhanvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return kskDanhsachNhanvienCollection;
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000A3228 File Offset: 0x000A1428
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskDanhsachNhanvienCollection FetchByID(object IdNhanVien)
		{
			return new KskDanhsachNhanvienCollection().Where("IdNhanVien", IdNhanVien).Load();
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000A3254 File Offset: 0x000A1454
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskDanhsachNhanvienCollection FetchByQuery(Query qry)
		{
			KskDanhsachNhanvienCollection kskDanhsachNhanvienCollection = new KskDanhsachNhanvienCollection();
			kskDanhsachNhanvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kskDanhsachNhanvienCollection;
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000A327C File Offset: 0x000A147C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanVien)
		{
			return ActiveRecord<KskDanhsachNhanvien>.Delete(IdNhanVien) == 1;
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000A3298 File Offset: 0x000A1498
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanVien)
		{
			return ActiveRecord<KskDanhsachNhanvien>.Destroy(IdNhanVien) == 1;
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000A32B4 File Offset: 0x000A14B4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaNhanVien, string TenNhanVien, short? NamSinh, DateTime? NgaySinh, string GioiTinh, byte? IdGioiTinh, string NgheNghiep, string SoDienThoai, string CoQuan, string Email, string Cmt, string DiaChi, string DanToc, string TonGiao, string NguoiTiepDon, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			new KskDanhsachNhanvien
			{
				MaNhanVien = MaNhanVien,
				TenNhanVien = TenNhanVien,
				NamSinh = NamSinh,
				NgaySinh = NgaySinh,
				GioiTinh = GioiTinh,
				IdGioiTinh = IdGioiTinh,
				NgheNghiep = NgheNghiep,
				SoDienThoai = SoDienThoai,
				CoQuan = CoQuan,
				Email = Email,
				Cmt = Cmt,
				DiaChi = DiaChi,
				DanToc = DanToc,
				TonGiao = TonGiao,
				NguoiTiepDon = NguoiTiepDon,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua
			}.Save(this.UserName);
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000A3380 File Offset: 0x000A1580
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdNhanVien, string MaNhanVien, string TenNhanVien, short? NamSinh, DateTime? NgaySinh, string GioiTinh, byte? IdGioiTinh, string NgheNghiep, string SoDienThoai, string CoQuan, string Email, string Cmt, string DiaChi, string DanToc, string TonGiao, string NguoiTiepDon, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			KskDanhsachNhanvien kskDanhsachNhanvien = new KskDanhsachNhanvien();
			kskDanhsachNhanvien.MarkOld();
			kskDanhsachNhanvien.IsLoaded = true;
			kskDanhsachNhanvien.IdNhanVien = IdNhanVien;
			kskDanhsachNhanvien.MaNhanVien = MaNhanVien;
			kskDanhsachNhanvien.TenNhanVien = TenNhanVien;
			kskDanhsachNhanvien.NamSinh = NamSinh;
			kskDanhsachNhanvien.NgaySinh = NgaySinh;
			kskDanhsachNhanvien.GioiTinh = GioiTinh;
			kskDanhsachNhanvien.IdGioiTinh = IdGioiTinh;
			kskDanhsachNhanvien.NgheNghiep = NgheNghiep;
			kskDanhsachNhanvien.SoDienThoai = SoDienThoai;
			kskDanhsachNhanvien.CoQuan = CoQuan;
			kskDanhsachNhanvien.Email = Email;
			kskDanhsachNhanvien.Cmt = Cmt;
			kskDanhsachNhanvien.DiaChi = DiaChi;
			kskDanhsachNhanvien.DanToc = DanToc;
			kskDanhsachNhanvien.TonGiao = TonGiao;
			kskDanhsachNhanvien.NguoiTiepDon = NguoiTiepDon;
			kskDanhsachNhanvien.NgayTao = NgayTao;
			kskDanhsachNhanvien.NguoiTao = NguoiTao;
			kskDanhsachNhanvien.NgaySua = NgaySua;
			kskDanhsachNhanvien.NguoiSua = NguoiSua;
			kskDanhsachNhanvien.Save(this.UserName);
		}

		// Token: 0x04000924 RID: 2340
		private KskDanhsachNhanvien thisSchemaLoad = new KskDanhsachNhanvien();

		// Token: 0x04000925 RID: 2341
		private string userName = string.Empty;
	}
}
