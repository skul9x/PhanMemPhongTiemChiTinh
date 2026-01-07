using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F5 RID: 245
	[DataObject]
	public class NoitruDmucGiuongbenhController
	{
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x0007972C File Offset: 0x0007792C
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

		// Token: 0x06002007 RID: 8199 RVA: 0x0007979C File Offset: 0x0007799C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruDmucGiuongbenhCollection FetchAll()
		{
			NoitruDmucGiuongbenhCollection noitruDmucGiuongbenhCollection = new NoitruDmucGiuongbenhCollection();
			Query query = new Query(NoitruDmucGiuongbenh.Schema);
			noitruDmucGiuongbenhCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruDmucGiuongbenhCollection;
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000797D0 File Offset: 0x000779D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucGiuongbenhCollection FetchByID(object IdGiuong)
		{
			return new NoitruDmucGiuongbenhCollection().Where("id_giuong", IdGiuong).Load();
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000797FC File Offset: 0x000779FC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucGiuongbenhCollection FetchByQuery(Query qry)
		{
			NoitruDmucGiuongbenhCollection noitruDmucGiuongbenhCollection = new NoitruDmucGiuongbenhCollection();
			noitruDmucGiuongbenhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruDmucGiuongbenhCollection;
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x00079824 File Offset: 0x00077A24
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdGiuong)
		{
			return ActiveRecord<NoitruDmucGiuongbenh>.Delete(IdGiuong) == 1;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x00079840 File Offset: 0x00077A40
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdGiuong)
		{
			return ActiveRecord<NoitruDmucGiuongbenh>.Destroy(IdGiuong) == 1;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0007985C File Offset: 0x00077A5C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaGiuong, string TenGiuong, short IdKhoanoitru, short IdBuong, decimal GiaDichvu, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? GiaKhac, short SonguoiToida, string MotaThem, string MaDonvitinh, byte? TrangThai, byte? TthaiTunguyen, byte? DangSudung, short? SttHthi, string TenBhyt)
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
				TenBhyt = TenBhyt
			}.Save(this.UserName);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x00079914 File Offset: 0x00077B14
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdGiuong, string MaGiuong, string TenGiuong, short IdKhoanoitru, short IdBuong, decimal GiaDichvu, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? GiaKhac, short SonguoiToida, string MotaThem, string MaDonvitinh, byte? TrangThai, byte? TthaiTunguyen, byte? DangSudung, short? SttHthi, string TenBhyt)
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
			noitruDmucGiuongbenh.Save(this.UserName);
		}

		// Token: 0x040006BE RID: 1726
		private NoitruDmucGiuongbenh thisSchemaLoad = new NoitruDmucGiuongbenh();

		// Token: 0x040006BF RID: 1727
		private string userName = string.Empty;
	}
}
