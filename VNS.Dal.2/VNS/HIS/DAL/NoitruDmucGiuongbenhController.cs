using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017D RID: 381
	[DataObject]
	public class NoitruDmucGiuongbenhController
	{
		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600338B RID: 13195 RVA: 0x000C42D0 File Offset: 0x000C24D0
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

		// Token: 0x0600338C RID: 13196 RVA: 0x000C4340 File Offset: 0x000C2540
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruDmucGiuongbenhCollection FetchAll()
		{
			NoitruDmucGiuongbenhCollection noitruDmucGiuongbenhCollection = new NoitruDmucGiuongbenhCollection();
			Query query = new Query(NoitruDmucGiuongbenh.Schema);
			noitruDmucGiuongbenhCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruDmucGiuongbenhCollection;
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x000C4374 File Offset: 0x000C2574
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucGiuongbenhCollection FetchByID(object IdGiuong)
		{
			return new NoitruDmucGiuongbenhCollection().Where("id_giuong", IdGiuong).Load();
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x000C43A0 File Offset: 0x000C25A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucGiuongbenhCollection FetchByQuery(Query qry)
		{
			NoitruDmucGiuongbenhCollection noitruDmucGiuongbenhCollection = new NoitruDmucGiuongbenhCollection();
			noitruDmucGiuongbenhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruDmucGiuongbenhCollection;
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x000C43C8 File Offset: 0x000C25C8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdGiuong)
		{
			return ActiveRecord<NoitruDmucGiuongbenh>.Delete(IdGiuong) == 1;
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x000C43E4 File Offset: 0x000C25E4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdGiuong)
		{
			return ActiveRecord<NoitruDmucGiuongbenh>.Destroy(IdGiuong) == 1;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x000C4400 File Offset: 0x000C2600
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaGiuong, string TenGiuong, short IdKhoanoitru, short IdBuong, decimal GiaDichvu, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? GiaKhac, short SonguoiToida, string MotaThem, string MaDonvitinh, byte? TrangThai, byte? TthaiTunguyen, byte? DangSudung, short? SttHthi, string TenBhyt, string MaBhyt)
		{
			new NoitruDmucGiuongbenh
			{
				MaGiuong = MaGiuong,
				TenGiuong = TenGiuong,
				IdKhoanoitru = IdKhoanoitru,
				IdBuong = IdBuong,
				GiaDichvu = GiaDichvu,
				GiaBhyt = GiaBhyt,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				GiaKhac = GiaKhac,
				SonguoiToida = SonguoiToida,
				MotaThem = MotaThem,
				MaDonvitinh = MaDonvitinh,
				TrangThai = TrangThai,
				TthaiTunguyen = TthaiTunguyen,
				DangSudung = DangSudung,
				SttHthi = SttHthi,
				TenBhyt = TenBhyt,
				MaBhyt = MaBhyt
			}.Save(this.UserName);
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x000C44C0 File Offset: 0x000C26C0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdGiuong, string MaGiuong, string TenGiuong, short IdKhoanoitru, short IdBuong, decimal GiaDichvu, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? GiaKhac, short SonguoiToida, string MotaThem, string MaDonvitinh, byte? TrangThai, byte? TthaiTunguyen, byte? DangSudung, short? SttHthi, string TenBhyt, string MaBhyt)
		{
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
			noitruDmucGiuongbenh.MarkOld();
			noitruDmucGiuongbenh.IsLoaded = true;
			noitruDmucGiuongbenh.IdGiuong = IdGiuong;
			noitruDmucGiuongbenh.MaGiuong = MaGiuong;
			noitruDmucGiuongbenh.TenGiuong = TenGiuong;
			noitruDmucGiuongbenh.IdKhoanoitru = IdKhoanoitru;
			noitruDmucGiuongbenh.IdBuong = IdBuong;
			noitruDmucGiuongbenh.GiaDichvu = GiaDichvu;
			noitruDmucGiuongbenh.GiaBhyt = GiaBhyt;
			noitruDmucGiuongbenh.PhuthuDungtuyen = PhuthuDungtuyen;
			noitruDmucGiuongbenh.PhuthuTraituyen = PhuthuTraituyen;
			noitruDmucGiuongbenh.GiaKhac = GiaKhac;
			noitruDmucGiuongbenh.SonguoiToida = SonguoiToida;
			noitruDmucGiuongbenh.MotaThem = MotaThem;
			noitruDmucGiuongbenh.MaDonvitinh = MaDonvitinh;
			noitruDmucGiuongbenh.TrangThai = TrangThai;
			noitruDmucGiuongbenh.TthaiTunguyen = TthaiTunguyen;
			noitruDmucGiuongbenh.DangSudung = DangSudung;
			noitruDmucGiuongbenh.SttHthi = SttHthi;
			noitruDmucGiuongbenh.TenBhyt = TenBhyt;
			noitruDmucGiuongbenh.MaBhyt = MaBhyt;
			noitruDmucGiuongbenh.Save(this.UserName);
		}

		// Token: 0x04000ADD RID: 2781
		private NoitruDmucGiuongbenh thisSchemaLoad = new NoitruDmucGiuongbenh();

		// Token: 0x04000ADE RID: 2782
		private string userName = string.Empty;
	}
}
