using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000129 RID: 297
	[DataObject]
	public class KnDangkyXnController
	{
		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x060028C4 RID: 10436 RVA: 0x0009C744 File Offset: 0x0009A944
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

		// Token: 0x060028C5 RID: 10437 RVA: 0x0009C7B4 File Offset: 0x0009A9B4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KnDangkyXnCollection FetchAll()
		{
			KnDangkyXnCollection knDangkyXnCollection = new KnDangkyXnCollection();
			Query query = new Query(KnDangkyXn.Schema);
			knDangkyXnCollection.LoadAndCloseReader(query.ExecuteReader());
			return knDangkyXnCollection;
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x0009C7E8 File Offset: 0x0009A9E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnDangkyXnCollection FetchByID(object MaDangky)
		{
			return new KnDangkyXnCollection().Where("ma_dangky", MaDangky).Load();
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x0009C814 File Offset: 0x0009AA14
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnDangkyXnCollection FetchByQuery(Query qry)
		{
			KnDangkyXnCollection knDangkyXnCollection = new KnDangkyXnCollection();
			knDangkyXnCollection.LoadAndCloseReader(qry.ExecuteReader());
			return knDangkyXnCollection;
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x0009C83C File Offset: 0x0009AA3C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDangky)
		{
			return ActiveRecord<KnDangkyXn>.Delete(MaDangky) == 1;
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x0009C858 File Offset: 0x0009AA58
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDangky)
		{
			return ActiveRecord<KnDangkyXn>.Destroy(MaDangky) == 1;
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x0009C874 File Offset: 0x0009AA74
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDangky, long IdKhachhang, DateTime NgayDangky, byte? TrakqTaiphong, byte? TrakqFax, byte? TrakqEmail, byte? TrakqGuithu, byte? KqQcvn, short? TrangThai, byte? UuTien, string YeucauKhac, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua)
		{
			new KnDangkyXn
			{
				MaDangky = MaDangky,
				IdKhachhang = IdKhachhang,
				NgayDangky = NgayDangky,
				TrakqTaiphong = TrakqTaiphong,
				TrakqFax = TrakqFax,
				TrakqEmail = TrakqEmail,
				TrakqGuithu = TrakqGuithu,
				KqQcvn = KqQcvn,
				TrangThai = TrangThai,
				UuTien = UuTien,
				YeucauKhac = YeucauKhac,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua
			}.Save(this.UserName);
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x0009C934 File Offset: 0x0009AB34
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDangky, long IdKhachhang, DateTime NgayDangky, byte? TrakqTaiphong, byte? TrakqFax, byte? TrakqEmail, byte? TrakqGuithu, byte? KqQcvn, short? TrangThai, byte? UuTien, string YeucauKhac, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua)
		{
			KnDangkyXn knDangkyXn = new KnDangkyXn();
			knDangkyXn.MarkOld();
			knDangkyXn.IsLoaded = true;
			knDangkyXn.MaDangky = MaDangky;
			knDangkyXn.IdKhachhang = IdKhachhang;
			knDangkyXn.NgayDangky = NgayDangky;
			knDangkyXn.TrakqTaiphong = TrakqTaiphong;
			knDangkyXn.TrakqFax = TrakqFax;
			knDangkyXn.TrakqEmail = TrakqEmail;
			knDangkyXn.TrakqGuithu = TrakqGuithu;
			knDangkyXn.KqQcvn = KqQcvn;
			knDangkyXn.TrangThai = TrangThai;
			knDangkyXn.UuTien = UuTien;
			knDangkyXn.YeucauKhac = YeucauKhac;
			knDangkyXn.MotaThem = MotaThem;
			knDangkyXn.NguoiTao = NguoiTao;
			knDangkyXn.NgayTao = NgayTao;
			knDangkyXn.NguoiSua = NguoiSua;
			knDangkyXn.NgaySua = NgaySua;
			knDangkyXn.IpMaytao = IpMaytao;
			knDangkyXn.IpMaysua = IpMaysua;
			knDangkyXn.Save(this.UserName);
		}

		// Token: 0x040008D5 RID: 2261
		private KnDangkyXn thisSchemaLoad = new KnDangkyXn();

		// Token: 0x040008D6 RID: 2262
		private string userName = string.Empty;
	}
}
