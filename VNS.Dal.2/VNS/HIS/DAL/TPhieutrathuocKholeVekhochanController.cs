using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000272 RID: 626
	[DataObject]
	public class TPhieutrathuocKholeVekhochanController
	{
		// Token: 0x17001A4B RID: 6731
		// (get) Token: 0x06004D87 RID: 19847 RVA: 0x00135AE8 File Offset: 0x00133CE8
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

		// Token: 0x06004D88 RID: 19848 RVA: 0x00135B58 File Offset: 0x00133D58
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieutrathuocKholeVekhochanCollection FetchAll()
		{
			TPhieutrathuocKholeVekhochanCollection tphieutrathuocKholeVekhochanCollection = new TPhieutrathuocKholeVekhochanCollection();
			Query query = new Query(TPhieutrathuocKholeVekhochan.Schema);
			tphieutrathuocKholeVekhochanCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieutrathuocKholeVekhochanCollection;
		}

		// Token: 0x06004D89 RID: 19849 RVA: 0x00135B8C File Offset: 0x00133D8C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanCollection FetchByID(object IdPhieu)
		{
			return new TPhieutrathuocKholeVekhochanCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x00135BB8 File Offset: 0x00133DB8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocKholeVekhochanCollection FetchByQuery(Query qry)
		{
			TPhieutrathuocKholeVekhochanCollection tphieutrathuocKholeVekhochanCollection = new TPhieutrathuocKholeVekhochanCollection();
			tphieutrathuocKholeVekhochanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieutrathuocKholeVekhochanCollection;
		}

		// Token: 0x06004D8B RID: 19851 RVA: 0x00135BE0 File Offset: 0x00133DE0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochan>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06004D8C RID: 19852 RVA: 0x00135BFC File Offset: 0x00133DFC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TPhieutrathuocKholeVekhochan>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06004D8D RID: 19853 RVA: 0x00135C18 File Offset: 0x00133E18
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

		// Token: 0x06004D8E RID: 19854 RVA: 0x00135CE4 File Offset: 0x00133EE4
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

		// Token: 0x04000E3B RID: 3643
		private TPhieutrathuocKholeVekhochan thisSchemaLoad = new TPhieutrathuocKholeVekhochan();

		// Token: 0x04000E3C RID: 3644
		private string userName = string.Empty;
	}
}
