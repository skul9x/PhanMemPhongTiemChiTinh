using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000091 RID: 145
	[DataObject]
	public class KcbChidinhclController
	{
		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0003DF10 File Offset: 0x0003C110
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

		// Token: 0x060010F3 RID: 4339 RVA: 0x0003DF80 File Offset: 0x0003C180
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbChidinhclCollection FetchAll()
		{
			KcbChidinhclCollection kcbChidinhclCollection = new KcbChidinhclCollection();
			Query query = new Query(KcbChidinhcl.Schema);
			kcbChidinhclCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbChidinhclCollection;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0003DFB4 File Offset: 0x0003C1B4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChidinhclCollection FetchByID(object IdChidinh)
		{
			return new KcbChidinhclCollection().Where("id_chidinh", IdChidinh).Load();
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0003DFE0 File Offset: 0x0003C1E0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChidinhclCollection FetchByQuery(Query qry)
		{
			KcbChidinhclCollection kcbChidinhclCollection = new KcbChidinhclCollection();
			kcbChidinhclCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbChidinhclCollection;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0003E008 File Offset: 0x0003C208
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChidinh)
		{
			return ActiveRecord<KcbChidinhcl>.Delete(IdChidinh) == 1;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0003E024 File Offset: 0x0003C224
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChidinh)
		{
			return ActiveRecord<KcbChidinhcl>.Destroy(IdChidinh) == 1;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0003E040 File Offset: 0x0003C240
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long? IdKham, long? IdBuongGiuong, long? IdDieutri, int? IdKhoadieutri, string MaLuotkham, long IdBenhnhan, DateTime NgayChidinh, short? IdBacsiChidinh, short? IdPhongChidinh, DateTime? NgayThanhtoan, byte TrangthaiThanhtoan, byte? TrangThai, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, byte? TinhtrangIn, string Barcode, byte? Noitru, short? IdKhoaChidinh, string MaKhoaChidinh, string MaChidinh, string MaBenhpham, short? IdDoituongKcb, byte? IdLoaidoituongKcb, string MaDoituongKcb, byte? KieuChidinh, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string NguoigiaoMau, string NguoinhanMau, string MotaThem, byte? DaBangiaomau, int? LuongmauHoaly, int? LuongmauVisinh, int? LuongmauGui, byte? LuuMau, string DieukienLuumau, byte? ThanhlyMau, DateTime? NgayThanhly, string NguoiThanhly, string LastActionName)
		{
			new KcbChidinhcl
			{
				IdKham = IdKham,
				IdBuongGiuong = IdBuongGiuong,
				IdDieutri = IdDieutri,
				IdKhoadieutri = IdKhoadieutri,
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				NgayChidinh = NgayChidinh,
				IdBacsiChidinh = IdBacsiChidinh,
				IdPhongChidinh = IdPhongChidinh,
				NgayThanhtoan = NgayThanhtoan,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				TrangThai = TrangThai,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				TinhtrangIn = TinhtrangIn,
				Barcode = Barcode,
				Noitru = Noitru,
				IdKhoaChidinh = IdKhoaChidinh,
				MaKhoaChidinh = MaKhoaChidinh,
				MaChidinh = MaChidinh,
				MaBenhpham = MaBenhpham,
				IdDoituongKcb = IdDoituongKcb,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				MaDoituongKcb = MaDoituongKcb,
				KieuChidinh = KieuChidinh,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				NguoigiaoMau = NguoigiaoMau,
				NguoinhanMau = NguoinhanMau,
				MotaThem = MotaThem,
				DaBangiaomau = DaBangiaomau,
				LuongmauHoaly = LuongmauHoaly,
				LuongmauVisinh = LuongmauVisinh,
				LuongmauGui = LuongmauGui,
				LuuMau = LuuMau,
				DieukienLuumau = DieukienLuumau,
				ThanhlyMau = ThanhlyMau,
				NgayThanhly = NgayThanhly,
				NguoiThanhly = NguoiThanhly,
				LastActionName = LastActionName
			}.Save(this.UserName);
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0003E1FC File Offset: 0x0003C3FC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChidinh, long? IdKham, long? IdBuongGiuong, long? IdDieutri, int? IdKhoadieutri, string MaLuotkham, long IdBenhnhan, DateTime NgayChidinh, short? IdBacsiChidinh, short? IdPhongChidinh, DateTime? NgayThanhtoan, byte TrangthaiThanhtoan, byte? TrangThai, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, byte? TinhtrangIn, string Barcode, byte? Noitru, short? IdKhoaChidinh, string MaKhoaChidinh, string MaChidinh, string MaBenhpham, short? IdDoituongKcb, byte? IdLoaidoituongKcb, string MaDoituongKcb, byte? KieuChidinh, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string NguoigiaoMau, string NguoinhanMau, string MotaThem, byte? DaBangiaomau, int? LuongmauHoaly, int? LuongmauVisinh, int? LuongmauGui, byte? LuuMau, string DieukienLuumau, byte? ThanhlyMau, DateTime? NgayThanhly, string NguoiThanhly, string LastActionName)
		{
			KcbChidinhcl kcbChidinhcl = new KcbChidinhcl();
			kcbChidinhcl.MarkOld();
			kcbChidinhcl.IsLoaded = true;
			kcbChidinhcl.IdChidinh = IdChidinh;
			kcbChidinhcl.IdKham = IdKham;
			kcbChidinhcl.IdBuongGiuong = IdBuongGiuong;
			kcbChidinhcl.IdDieutri = IdDieutri;
			kcbChidinhcl.IdKhoadieutri = IdKhoadieutri;
			kcbChidinhcl.MaLuotkham = MaLuotkham;
			kcbChidinhcl.IdBenhnhan = IdBenhnhan;
			kcbChidinhcl.NgayChidinh = NgayChidinh;
			kcbChidinhcl.IdBacsiChidinh = IdBacsiChidinh;
			kcbChidinhcl.IdPhongChidinh = IdPhongChidinh;
			kcbChidinhcl.NgayThanhtoan = NgayThanhtoan;
			kcbChidinhcl.TrangthaiThanhtoan = TrangthaiThanhtoan;
			kcbChidinhcl.TrangThai = TrangThai;
			kcbChidinhcl.NguoiTao = NguoiTao;
			kcbChidinhcl.NgayTao = NgayTao;
			kcbChidinhcl.NguoiSua = NguoiSua;
			kcbChidinhcl.NgaySua = NgaySua;
			kcbChidinhcl.TinhtrangIn = TinhtrangIn;
			kcbChidinhcl.Barcode = Barcode;
			kcbChidinhcl.Noitru = Noitru;
			kcbChidinhcl.IdKhoaChidinh = IdKhoaChidinh;
			kcbChidinhcl.MaKhoaChidinh = MaKhoaChidinh;
			kcbChidinhcl.MaChidinh = MaChidinh;
			kcbChidinhcl.MaBenhpham = MaBenhpham;
			kcbChidinhcl.IdDoituongKcb = IdDoituongKcb;
			kcbChidinhcl.IdLoaidoituongKcb = IdLoaidoituongKcb;
			kcbChidinhcl.MaDoituongKcb = MaDoituongKcb;
			kcbChidinhcl.KieuChidinh = KieuChidinh;
			kcbChidinhcl.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbChidinhcl.MatheBhyt = MatheBhyt;
			kcbChidinhcl.IpMaytao = IpMaytao;
			kcbChidinhcl.IpMaysua = IpMaysua;
			kcbChidinhcl.TenMaytao = TenMaytao;
			kcbChidinhcl.TenMaysua = TenMaysua;
			kcbChidinhcl.NguoigiaoMau = NguoigiaoMau;
			kcbChidinhcl.NguoinhanMau = NguoinhanMau;
			kcbChidinhcl.MotaThem = MotaThem;
			kcbChidinhcl.DaBangiaomau = DaBangiaomau;
			kcbChidinhcl.LuongmauHoaly = LuongmauHoaly;
			kcbChidinhcl.LuongmauVisinh = LuongmauVisinh;
			kcbChidinhcl.LuongmauGui = LuongmauGui;
			kcbChidinhcl.LuuMau = LuuMau;
			kcbChidinhcl.DieukienLuumau = DieukienLuumau;
			kcbChidinhcl.ThanhlyMau = ThanhlyMau;
			kcbChidinhcl.NgayThanhly = NgayThanhly;
			kcbChidinhcl.NguoiThanhly = NguoiThanhly;
			kcbChidinhcl.LastActionName = LastActionName;
			kcbChidinhcl.Save(this.UserName);
		}

		// Token: 0x04000393 RID: 915
		private KcbChidinhcl thisSchemaLoad = new KcbChidinhcl();

		// Token: 0x04000394 RID: 916
		private string userName = string.Empty;
	}
}
