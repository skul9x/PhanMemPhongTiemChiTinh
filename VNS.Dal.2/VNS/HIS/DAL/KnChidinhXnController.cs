using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000125 RID: 293
	[DataObject]
	public class KnChidinhXnController
	{
		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x0600284F RID: 10319 RVA: 0x0009ABD0 File Offset: 0x00098DD0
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

		// Token: 0x06002850 RID: 10320 RVA: 0x0009AC40 File Offset: 0x00098E40
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KnChidinhXnCollection FetchAll()
		{
			KnChidinhXnCollection knChidinhXnCollection = new KnChidinhXnCollection();
			Query query = new Query(KnChidinhXn.Schema);
			knChidinhXnCollection.LoadAndCloseReader(query.ExecuteReader());
			return knChidinhXnCollection;
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x0009AC74 File Offset: 0x00098E74
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnChidinhXnCollection FetchByID(object IdChidinh)
		{
			return new KnChidinhXnCollection().Where("id_chidinh", IdChidinh).Load();
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x0009ACA0 File Offset: 0x00098EA0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnChidinhXnCollection FetchByQuery(Query qry)
		{
			KnChidinhXnCollection knChidinhXnCollection = new KnChidinhXnCollection();
			knChidinhXnCollection.LoadAndCloseReader(qry.ExecuteReader());
			return knChidinhXnCollection;
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x0009ACC8 File Offset: 0x00098EC8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChidinh)
		{
			return ActiveRecord<KnChidinhXn>.Delete(IdChidinh) == 1;
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x0009ACE4 File Offset: 0x00098EE4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChidinh)
		{
			return ActiveRecord<KnChidinhXn>.Destroy(IdChidinh) == 1;
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x0009AD00 File Offset: 0x00098F00
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdKhachhang, string MaDangky, DateTime NgayChidinh, short? TrangThai, short? TrangthaiThanhtoan, DateTime? NgayThanhtoan, string Barcode, string MaBenhpham, string MaChidinh, byte? UuTien, string MotaMau, string NguoigiaoMau, string NguoinhanMau, DateTime? NgaygiaoMau, string TinhtrangMau, byte? SosanhQcvn, decimal? LuongmauThetich, decimal? LuongmauHoaly, string NguoinhanHoaly, decimal? LuongmauVisinh, string NguoinhanVisinh, byte? DagiaoMau, byte? LuuMau, string DkLuumau, DateTime? NgayluuMau, byte? ThanhlyMau, string NguoiThanhly, DateTime? NgayThanhly, string MotaThem, DateTime? NgayhenTrakq, string NguoiTrakq, DateTime? NgayTrakq, byte? TrangthaiIn, string NguoiTao, DateTime? NgayTao, string IpMaytao, string NguoiSua, DateTime? NgaySua, string IpMaysua, string LastAction, decimal? LuongmauThauphu, string NguoinhanThauphu, string NguoigiaoVisinh, string NguoigiaoHoaly, string NguoigiaoThauphu)
		{
			new KnChidinhXn
			{
				IdKhachhang = IdKhachhang,
				MaDangky = MaDangky,
				NgayChidinh = NgayChidinh,
				TrangThai = TrangThai,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NgayThanhtoan = NgayThanhtoan,
				Barcode = Barcode,
				MaBenhpham = MaBenhpham,
				MaChidinh = MaChidinh,
				UuTien = UuTien,
				MotaMau = MotaMau,
				NguoigiaoMau = NguoigiaoMau,
				NguoinhanMau = NguoinhanMau,
				NgaygiaoMau = NgaygiaoMau,
				TinhtrangMau = TinhtrangMau,
				SosanhQcvn = SosanhQcvn,
				LuongmauThetich = LuongmauThetich,
				LuongmauHoaly = LuongmauHoaly,
				NguoinhanHoaly = NguoinhanHoaly,
				LuongmauVisinh = LuongmauVisinh,
				NguoinhanVisinh = NguoinhanVisinh,
				DagiaoMau = DagiaoMau,
				LuuMau = LuuMau,
				DkLuumau = DkLuumau,
				NgayluuMau = NgayluuMau,
				ThanhlyMau = ThanhlyMau,
				NguoiThanhly = NguoiThanhly,
				NgayThanhly = NgayThanhly,
				MotaThem = MotaThem,
				NgayhenTrakq = NgayhenTrakq,
				NguoiTrakq = NguoiTrakq,
				NgayTrakq = NgayTrakq,
				TrangthaiIn = TrangthaiIn,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				IpMaytao = IpMaytao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMaysua = IpMaysua,
				LastAction = LastAction,
				LuongmauThauphu = LuongmauThauphu,
				NguoinhanThauphu = NguoinhanThauphu,
				NguoigiaoVisinh = NguoigiaoVisinh,
				NguoigiaoHoaly = NguoigiaoHoaly,
				NguoigiaoThauphu = NguoigiaoThauphu
			}.Save(this.UserName);
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x0009AEB4 File Offset: 0x000990B4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChidinh, long IdKhachhang, string MaDangky, DateTime NgayChidinh, short? TrangThai, short? TrangthaiThanhtoan, DateTime? NgayThanhtoan, string Barcode, string MaBenhpham, string MaChidinh, byte? UuTien, string MotaMau, string NguoigiaoMau, string NguoinhanMau, DateTime? NgaygiaoMau, string TinhtrangMau, byte? SosanhQcvn, decimal? LuongmauThetich, decimal? LuongmauHoaly, string NguoinhanHoaly, decimal? LuongmauVisinh, string NguoinhanVisinh, byte? DagiaoMau, byte? LuuMau, string DkLuumau, DateTime? NgayluuMau, byte? ThanhlyMau, string NguoiThanhly, DateTime? NgayThanhly, string MotaThem, DateTime? NgayhenTrakq, string NguoiTrakq, DateTime? NgayTrakq, byte? TrangthaiIn, string NguoiTao, DateTime? NgayTao, string IpMaytao, string NguoiSua, DateTime? NgaySua, string IpMaysua, string LastAction, decimal? LuongmauThauphu, string NguoinhanThauphu, string NguoigiaoVisinh, string NguoigiaoHoaly, string NguoigiaoThauphu)
		{
			KnChidinhXn knChidinhXn = new KnChidinhXn();
			knChidinhXn.MarkOld();
			knChidinhXn.IsLoaded = true;
			knChidinhXn.IdChidinh = IdChidinh;
			knChidinhXn.IdKhachhang = IdKhachhang;
			knChidinhXn.MaDangky = MaDangky;
			knChidinhXn.NgayChidinh = NgayChidinh;
			knChidinhXn.TrangThai = TrangThai;
			knChidinhXn.TrangthaiThanhtoan = TrangthaiThanhtoan;
			knChidinhXn.NgayThanhtoan = NgayThanhtoan;
			knChidinhXn.Barcode = Barcode;
			knChidinhXn.MaBenhpham = MaBenhpham;
			knChidinhXn.MaChidinh = MaChidinh;
			knChidinhXn.UuTien = UuTien;
			knChidinhXn.MotaMau = MotaMau;
			knChidinhXn.NguoigiaoMau = NguoigiaoMau;
			knChidinhXn.NguoinhanMau = NguoinhanMau;
			knChidinhXn.NgaygiaoMau = NgaygiaoMau;
			knChidinhXn.TinhtrangMau = TinhtrangMau;
			knChidinhXn.SosanhQcvn = SosanhQcvn;
			knChidinhXn.LuongmauThetich = LuongmauThetich;
			knChidinhXn.LuongmauHoaly = LuongmauHoaly;
			knChidinhXn.NguoinhanHoaly = NguoinhanHoaly;
			knChidinhXn.LuongmauVisinh = LuongmauVisinh;
			knChidinhXn.NguoinhanVisinh = NguoinhanVisinh;
			knChidinhXn.DagiaoMau = DagiaoMau;
			knChidinhXn.LuuMau = LuuMau;
			knChidinhXn.DkLuumau = DkLuumau;
			knChidinhXn.NgayluuMau = NgayluuMau;
			knChidinhXn.ThanhlyMau = ThanhlyMau;
			knChidinhXn.NguoiThanhly = NguoiThanhly;
			knChidinhXn.NgayThanhly = NgayThanhly;
			knChidinhXn.MotaThem = MotaThem;
			knChidinhXn.NgayhenTrakq = NgayhenTrakq;
			knChidinhXn.NguoiTrakq = NguoiTrakq;
			knChidinhXn.NgayTrakq = NgayTrakq;
			knChidinhXn.TrangthaiIn = TrangthaiIn;
			knChidinhXn.NguoiTao = NguoiTao;
			knChidinhXn.NgayTao = NgayTao;
			knChidinhXn.IpMaytao = IpMaytao;
			knChidinhXn.NguoiSua = NguoiSua;
			knChidinhXn.NgaySua = NgaySua;
			knChidinhXn.IpMaysua = IpMaysua;
			knChidinhXn.LastAction = LastAction;
			knChidinhXn.LuongmauThauphu = LuongmauThauphu;
			knChidinhXn.NguoinhanThauphu = NguoinhanThauphu;
			knChidinhXn.NguoigiaoVisinh = NguoigiaoVisinh;
			knChidinhXn.NguoigiaoHoaly = NguoigiaoHoaly;
			knChidinhXn.NguoigiaoThauphu = NguoigiaoThauphu;
			knChidinhXn.Save(this.UserName);
		}

		// Token: 0x040008C1 RID: 2241
		private KnChidinhXn thisSchemaLoad = new KnChidinhXn();

		// Token: 0x040008C2 RID: 2242
		private string userName = string.Empty;
	}
}
