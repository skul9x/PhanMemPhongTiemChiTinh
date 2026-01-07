using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EA RID: 490
	[DataObject]
	public class TPhieuXuatthuocBenhnhanController
	{
		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x06003A0A RID: 14858 RVA: 0x000E1244 File Offset: 0x000DF444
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

		// Token: 0x06003A0B RID: 14859 RVA: 0x000E12B4 File Offset: 0x000DF4B4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuXuatthuocBenhnhanCollection FetchAll()
		{
			TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new TPhieuXuatthuocBenhnhanCollection();
			Query query = new Query(TPhieuXuatthuocBenhnhan.Schema);
			tphieuXuatthuocBenhnhanCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuXuatthuocBenhnhanCollection;
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x000E12E8 File Offset: 0x000DF4E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanCollection FetchByID(object IdPhieu)
		{
			return new TPhieuXuatthuocBenhnhanCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x000E1314 File Offset: 0x000DF514
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanCollection FetchByQuery(Query qry)
		{
			TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new TPhieuXuatthuocBenhnhanCollection();
			tphieuXuatthuocBenhnhanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuXuatthuocBenhnhanCollection;
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x000E133C File Offset: 0x000DF53C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhan>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x000E1358 File Offset: 0x000DF558
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhan>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x000E1374 File Offset: 0x000DF574
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long? IdDonthuoc, long? IdBenhnhan, string MaLuotkham, string MaPhieu, DateTime? NgayXacnhan, DateTime? NgayChot, long? IdChot, DateTime? NgayHuychot, string NguoiHuychot, string LydoHuychot, DateTime? NgayKedon, string TenBenhnhan, string TenKhongdau, string GioiTinh, string ChanDoan, string MabenhChinh, string DiaChi, int? NamSinh, string MatheBhyt, short? IdDoituongKcb, string MaDoituongKcb, int? IdCapphat, short? IdNhanvien, short? IdKhoaChidinh, short? IdPhongChidinh, short? IdBacsiKedon, short? IdKho, byte? Noitru, string NguoiPhatthuoc, string NguoiTao, DateTime? NgayTao, byte? LoaiPhieu, string TenLoaiphieu, byte? QuayThuoc, string KieuThuocvattu)
		{
			new TPhieuXuatthuocBenhnhan
			{
				IdDonthuoc = IdDonthuoc,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MaPhieu = MaPhieu,
				NgayXacnhan = NgayXacnhan,
				NgayChot = NgayChot,
				IdChot = IdChot,
				NgayHuychot = NgayHuychot,
				NguoiHuychot = NguoiHuychot,
				LydoHuychot = LydoHuychot,
				NgayKedon = NgayKedon,
				TenBenhnhan = TenBenhnhan,
				TenKhongdau = TenKhongdau,
				GioiTinh = GioiTinh,
				ChanDoan = ChanDoan,
				MabenhChinh = MabenhChinh,
				DiaChi = DiaChi,
				NamSinh = NamSinh,
				MatheBhyt = MatheBhyt,
				IdDoituongKcb = IdDoituongKcb,
				MaDoituongKcb = MaDoituongKcb,
				IdCapphat = IdCapphat,
				IdNhanvien = IdNhanvien,
				IdKhoaChidinh = IdKhoaChidinh,
				IdPhongChidinh = IdPhongChidinh,
				IdBacsiKedon = IdBacsiKedon,
				IdKho = IdKho,
				Noitru = Noitru,
				NguoiPhatthuoc = NguoiPhatthuoc,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				LoaiPhieu = LoaiPhieu,
				TenLoaiphieu = TenLoaiphieu,
				QuayThuoc = QuayThuoc,
				KieuThuocvattu = KieuThuocvattu
			}.Save(this.UserName);
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000E14D0 File Offset: 0x000DF6D0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieu, long? IdDonthuoc, long? IdBenhnhan, string MaLuotkham, string MaPhieu, DateTime? NgayXacnhan, DateTime? NgayChot, long? IdChot, DateTime? NgayHuychot, string NguoiHuychot, string LydoHuychot, DateTime? NgayKedon, string TenBenhnhan, string TenKhongdau, string GioiTinh, string ChanDoan, string MabenhChinh, string DiaChi, int? NamSinh, string MatheBhyt, short? IdDoituongKcb, string MaDoituongKcb, int? IdCapphat, short? IdNhanvien, short? IdKhoaChidinh, short? IdPhongChidinh, short? IdBacsiKedon, short? IdKho, byte? Noitru, string NguoiPhatthuoc, string NguoiTao, DateTime? NgayTao, byte? LoaiPhieu, string TenLoaiphieu, byte? QuayThuoc, string KieuThuocvattu)
		{
			TPhieuXuatthuocBenhnhan tphieuXuatthuocBenhnhan = new TPhieuXuatthuocBenhnhan();
			tphieuXuatthuocBenhnhan.MarkOld();
			tphieuXuatthuocBenhnhan.IsLoaded = true;
			tphieuXuatthuocBenhnhan.IdPhieu = IdPhieu;
			tphieuXuatthuocBenhnhan.IdDonthuoc = IdDonthuoc;
			tphieuXuatthuocBenhnhan.IdBenhnhan = IdBenhnhan;
			tphieuXuatthuocBenhnhan.MaLuotkham = MaLuotkham;
			tphieuXuatthuocBenhnhan.MaPhieu = MaPhieu;
			tphieuXuatthuocBenhnhan.NgayXacnhan = NgayXacnhan;
			tphieuXuatthuocBenhnhan.NgayChot = NgayChot;
			tphieuXuatthuocBenhnhan.IdChot = IdChot;
			tphieuXuatthuocBenhnhan.NgayHuychot = NgayHuychot;
			tphieuXuatthuocBenhnhan.NguoiHuychot = NguoiHuychot;
			tphieuXuatthuocBenhnhan.LydoHuychot = LydoHuychot;
			tphieuXuatthuocBenhnhan.NgayKedon = NgayKedon;
			tphieuXuatthuocBenhnhan.TenBenhnhan = TenBenhnhan;
			tphieuXuatthuocBenhnhan.TenKhongdau = TenKhongdau;
			tphieuXuatthuocBenhnhan.GioiTinh = GioiTinh;
			tphieuXuatthuocBenhnhan.ChanDoan = ChanDoan;
			tphieuXuatthuocBenhnhan.MabenhChinh = MabenhChinh;
			tphieuXuatthuocBenhnhan.DiaChi = DiaChi;
			tphieuXuatthuocBenhnhan.NamSinh = NamSinh;
			tphieuXuatthuocBenhnhan.MatheBhyt = MatheBhyt;
			tphieuXuatthuocBenhnhan.IdDoituongKcb = IdDoituongKcb;
			tphieuXuatthuocBenhnhan.MaDoituongKcb = MaDoituongKcb;
			tphieuXuatthuocBenhnhan.IdCapphat = IdCapphat;
			tphieuXuatthuocBenhnhan.IdNhanvien = IdNhanvien;
			tphieuXuatthuocBenhnhan.IdKhoaChidinh = IdKhoaChidinh;
			tphieuXuatthuocBenhnhan.IdPhongChidinh = IdPhongChidinh;
			tphieuXuatthuocBenhnhan.IdBacsiKedon = IdBacsiKedon;
			tphieuXuatthuocBenhnhan.IdKho = IdKho;
			tphieuXuatthuocBenhnhan.Noitru = Noitru;
			tphieuXuatthuocBenhnhan.NguoiPhatthuoc = NguoiPhatthuoc;
			tphieuXuatthuocBenhnhan.NguoiTao = NguoiTao;
			tphieuXuatthuocBenhnhan.NgayTao = NgayTao;
			tphieuXuatthuocBenhnhan.LoaiPhieu = LoaiPhieu;
			tphieuXuatthuocBenhnhan.TenLoaiphieu = TenLoaiphieu;
			tphieuXuatthuocBenhnhan.QuayThuoc = QuayThuoc;
			tphieuXuatthuocBenhnhan.KieuThuocvattu = KieuThuocvattu;
			tphieuXuatthuocBenhnhan.Save(this.UserName);
		}

		// Token: 0x04000A4C RID: 2636
		private TPhieuXuatthuocBenhnhan thisSchemaLoad = new TPhieuXuatthuocBenhnhan();

		// Token: 0x04000A4D RID: 2637
		private string userName = string.Empty;
	}
}
