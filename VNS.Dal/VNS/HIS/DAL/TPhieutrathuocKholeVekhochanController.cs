using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DE RID: 478
	[DataObject]
	public class TPhieutrathuocKholeVekhochanController
	{
		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06003872 RID: 14450 RVA: 0x000DB3E0 File Offset: 0x000D95E0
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

		// Token: 0x06003873 RID: 14451 RVA: 0x000DB450 File Offset: 0x000D9650
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieutrathuocKholeVekhochanCollection FetchAll()
		{
			TPhieutrathuocKholeVekhochanCollection tphieutrathuocKholeVekhochanCollection = new TPhieutrathuocKholeVekhochanCollection();
			Query query = new Query(TPhieutrathuocKholeVekhochan.Schema);
			tphieutrathuocKholeVekhochanCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieutrathuocKholeVekhochanCollection;
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000DB484 File Offset: 0x000D9684
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanCollection FetchByID(object IdPhieu)
		{
			return new TPhieutrathuocKholeVekhochanCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000DB4B0 File Offset: 0x000D96B0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanCollection FetchByQuery(Query qry)
		{
			TPhieutrathuocKholeVekhochanCollection tphieutrathuocKholeVekhochanCollection = new TPhieutrathuocKholeVekhochanCollection();
			tphieutrathuocKholeVekhochanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieutrathuocKholeVekhochanCollection;
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000DB4D8 File Offset: 0x000D96D8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochan>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000DB4F4 File Offset: 0x000D96F4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochan>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x000DB510 File Offset: 0x000D9710
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieu, DateTime? NgayTra, short? IdNhanvien, short? IdKhotra, short? IdKhoatra, short? IdKhonhan, short? IdKhoaThuchien, string NguoiTao, DateTime? NgayTao, string MaNhacungcap, byte? LoaiPhieu, string TenLoaiphieu, byte? TrangThai, DateTime? NgaySua, string NguoiSua, string NguoiXacnhan, DateTime? NgayXacnhan, string KieuThuocvattu, string MotaThem)
		{
			new TPhieutrathuocKholeVekhochan
			{
				MaPhieu = MaPhieu,
				NgayTra = NgayTra,
				IdNhanvien = IdNhanvien,
				IdKhotra = IdKhotra,
				IdKhoatra = IdKhoatra,
				IdKhonhan = IdKhonhan,
				IdKhoaThuchien = IdKhoaThuchien,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				MaNhacungcap = MaNhacungcap,
				LoaiPhieu = LoaiPhieu,
				TenLoaiphieu = TenLoaiphieu,
				TrangThai = TrangThai,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				NguoiXacnhan = NguoiXacnhan,
				NgayXacnhan = NgayXacnhan,
				KieuThuocvattu = KieuThuocvattu,
				MotaThem = MotaThem
			}.Save(this.UserName);
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x000DB5DC File Offset: 0x000D97DC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieu, string MaPhieu, DateTime? NgayTra, short? IdNhanvien, short? IdKhotra, short? IdKhoatra, short? IdKhonhan, short? IdKhoaThuchien, string NguoiTao, DateTime? NgayTao, string MaNhacungcap, byte? LoaiPhieu, string TenLoaiphieu, byte? TrangThai, DateTime? NgaySua, string NguoiSua, string NguoiXacnhan, DateTime? NgayXacnhan, string KieuThuocvattu, string MotaThem)
		{
			TPhieutrathuocKholeVekhochan tphieutrathuocKholeVekhochan = new TPhieutrathuocKholeVekhochan();
			tphieutrathuocKholeVekhochan.MarkOld();
			tphieutrathuocKholeVekhochan.IsLoaded = true;
			tphieutrathuocKholeVekhochan.IdPhieu = IdPhieu;
			tphieutrathuocKholeVekhochan.MaPhieu = MaPhieu;
			tphieutrathuocKholeVekhochan.NgayTra = NgayTra;
			tphieutrathuocKholeVekhochan.IdNhanvien = IdNhanvien;
			tphieutrathuocKholeVekhochan.IdKhotra = IdKhotra;
			tphieutrathuocKholeVekhochan.IdKhoatra = IdKhoatra;
			tphieutrathuocKholeVekhochan.IdKhonhan = IdKhonhan;
			tphieutrathuocKholeVekhochan.IdKhoaThuchien = IdKhoaThuchien;
			tphieutrathuocKholeVekhochan.NguoiTao = NguoiTao;
			tphieutrathuocKholeVekhochan.NgayTao = NgayTao;
			tphieutrathuocKholeVekhochan.MaNhacungcap = MaNhacungcap;
			tphieutrathuocKholeVekhochan.LoaiPhieu = LoaiPhieu;
			tphieutrathuocKholeVekhochan.TenLoaiphieu = TenLoaiphieu;
			tphieutrathuocKholeVekhochan.TrangThai = TrangThai;
			tphieutrathuocKholeVekhochan.NgaySua = NgaySua;
			tphieutrathuocKholeVekhochan.NguoiSua = NguoiSua;
			tphieutrathuocKholeVekhochan.NguoiXacnhan = NguoiXacnhan;
			tphieutrathuocKholeVekhochan.NgayXacnhan = NgayXacnhan;
			tphieutrathuocKholeVekhochan.KieuThuocvattu = KieuThuocvattu;
			tphieutrathuocKholeVekhochan.MotaThem = MotaThem;
			tphieutrathuocKholeVekhochan.Save(this.UserName);
		}

		// Token: 0x040009FD RID: 2557
		private TPhieutrathuocKholeVekhochan thisSchemaLoad = new TPhieutrathuocKholeVekhochan();

		// Token: 0x040009FE RID: 2558
		private string userName = string.Empty;
	}
}
