using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200027E RID: 638
	[DataObject]
	public class TPhieuXuatthuocBenhnhanController
	{
		// Token: 0x17001AE3 RID: 6883
		// (get) Token: 0x06004F1F RID: 20255 RVA: 0x0013B94C File Offset: 0x00139B4C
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

		// Token: 0x06004F20 RID: 20256 RVA: 0x0013B9BC File Offset: 0x00139BBC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuXuatthuocBenhnhanCollection FetchAll()
		{
			TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new TPhieuXuatthuocBenhnhanCollection();
			Query query = new Query(TPhieuXuatthuocBenhnhan.Schema);
			tphieuXuatthuocBenhnhanCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuXuatthuocBenhnhanCollection;
		}

		// Token: 0x06004F21 RID: 20257 RVA: 0x0013B9F0 File Offset: 0x00139BF0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanCollection FetchByID(object IdPhieu)
		{
			return new TPhieuXuatthuocBenhnhanCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06004F22 RID: 20258 RVA: 0x0013BA1C File Offset: 0x00139C1C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuXuatthuocBenhnhanCollection FetchByQuery(Query qry)
		{
			TPhieuXuatthuocBenhnhanCollection tphieuXuatthuocBenhnhanCollection = new TPhieuXuatthuocBenhnhanCollection();
			tphieuXuatthuocBenhnhanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuXuatthuocBenhnhanCollection;
		}

		// Token: 0x06004F23 RID: 20259 RVA: 0x0013BA44 File Offset: 0x00139C44
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhan>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06004F24 RID: 20260 RVA: 0x0013BA60 File Offset: 0x00139C60
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TPhieuXuatthuocBenhnhan>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06004F25 RID: 20261 RVA: 0x0013BA7C File Offset: 0x00139C7C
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

		// Token: 0x06004F26 RID: 20262 RVA: 0x0013BBD8 File Offset: 0x00139DD8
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

		// Token: 0x04000E8A RID: 3722
		private TPhieuXuatthuocBenhnhan thisSchemaLoad = new TPhieuXuatthuocBenhnhan();

		// Token: 0x04000E8B RID: 3723
		private string userName = string.Empty;
	}
}
