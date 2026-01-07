using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BD RID: 189
	[DataObject]
	public class KcbChidinhclController
	{
		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x0005ACAC File Offset: 0x00058EAC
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

		// Token: 0x06001834 RID: 6196 RVA: 0x0005AD1C File Offset: 0x00058F1C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbChidinhclCollection FetchAll()
		{
			KcbChidinhclCollection kcbChidinhclCollection = new KcbChidinhclCollection();
			Query query = new Query(KcbChidinhcl.Schema);
			kcbChidinhclCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbChidinhclCollection;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0005AD50 File Offset: 0x00058F50
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChidinhclCollection FetchByID(object IdChidinh)
		{
			return new KcbChidinhclCollection().Where("id_chidinh", IdChidinh).Load();
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0005AD7C File Offset: 0x00058F7C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChidinhclCollection FetchByQuery(Query qry)
		{
			KcbChidinhclCollection kcbChidinhclCollection = new KcbChidinhclCollection();
			kcbChidinhclCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbChidinhclCollection;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0005ADA4 File Offset: 0x00058FA4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChidinh)
		{
			return ActiveRecord<KcbChidinhcl>.Delete(IdChidinh) == 1;
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x0005ADC0 File Offset: 0x00058FC0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChidinh)
		{
			return ActiveRecord<KcbChidinhcl>.Destroy(IdChidinh) == 1;
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0005ADDC File Offset: 0x00058FDC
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

		// Token: 0x0600183A RID: 6202 RVA: 0x0005AF98 File Offset: 0x00059198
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

		// Token: 0x04000553 RID: 1363
		private KcbChidinhcl thisSchemaLoad = new KcbChidinhcl();

		// Token: 0x04000554 RID: 1364
		private string userName = string.Empty;
	}
}
