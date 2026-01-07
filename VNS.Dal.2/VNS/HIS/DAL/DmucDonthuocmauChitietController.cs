using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000044 RID: 68
	[DataObject]
	public class DmucDonthuocmauChitietController
	{
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x000184C4 File Offset: 0x000166C4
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

		// Token: 0x060006F7 RID: 1783 RVA: 0x00018534 File Offset: 0x00016734
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDonthuocmauChitietCollection FetchAll()
		{
			DmucDonthuocmauChitietCollection dmucDonthuocmauChitietCollection = new DmucDonthuocmauChitietCollection();
			Query query = new Query(DmucDonthuocmauChitiet.Schema);
			dmucDonthuocmauChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDonthuocmauChitietCollection;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00018568 File Offset: 0x00016768
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDonthuocmauChitietCollection FetchByID(object IdChitiet)
		{
			return new DmucDonthuocmauChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00018594 File Offset: 0x00016794
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDonthuocmauChitietCollection FetchByQuery(Query qry)
		{
			DmucDonthuocmauChitietCollection dmucDonthuocmauChitietCollection = new DmucDonthuocmauChitietCollection();
			dmucDonthuocmauChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDonthuocmauChitietCollection;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000185BC File Offset: 0x000167BC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<DmucDonthuocmauChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000185D8 File Offset: 0x000167D8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<DmucDonthuocmauChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000185F4 File Offset: 0x000167F4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdNhom, int IdLoaithuoc, int IdThuoc, decimal? SoLuong, short? SttHienthi, string DonviTinh, string SolanDung, string SoluongDung, string CachDung, string ChidanThem, string NguoiTao, DateTime? NgayTao)
		{
			new DmucDonthuocmauChitiet
			{
				IdNhom = IdNhom,
				IdLoaithuoc = IdLoaithuoc,
				IdThuoc = IdThuoc,
				SoLuong = SoLuong,
				SttHienthi = SttHienthi,
				DonviTinh = DonviTinh,
				SolanDung = SolanDung,
				SoluongDung = SoluongDung,
				CachDung = CachDung,
				ChidanThem = ChidanThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao
			}.Save(this.UserName);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00018680 File Offset: 0x00016880
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChitiet, int IdNhom, int IdLoaithuoc, int IdThuoc, decimal? SoLuong, short? SttHienthi, string DonviTinh, string SolanDung, string SoluongDung, string CachDung, string ChidanThem, string NguoiTao, DateTime? NgayTao)
		{
			DmucDonthuocmauChitiet dmucDonthuocmauChitiet = new DmucDonthuocmauChitiet();
			dmucDonthuocmauChitiet.MarkOld();
			dmucDonthuocmauChitiet.IsLoaded = true;
			dmucDonthuocmauChitiet.IdChitiet = IdChitiet;
			dmucDonthuocmauChitiet.IdNhom = IdNhom;
			dmucDonthuocmauChitiet.IdLoaithuoc = IdLoaithuoc;
			dmucDonthuocmauChitiet.IdThuoc = IdThuoc;
			dmucDonthuocmauChitiet.SoLuong = SoLuong;
			dmucDonthuocmauChitiet.SttHienthi = SttHienthi;
			dmucDonthuocmauChitiet.DonviTinh = DonviTinh;
			dmucDonthuocmauChitiet.SolanDung = SolanDung;
			dmucDonthuocmauChitiet.SoluongDung = SoluongDung;
			dmucDonthuocmauChitiet.CachDung = CachDung;
			dmucDonthuocmauChitiet.ChidanThem = ChidanThem;
			dmucDonthuocmauChitiet.NguoiTao = NguoiTao;
			dmucDonthuocmauChitiet.NgayTao = NgayTao;
			dmucDonthuocmauChitiet.Save(this.UserName);
		}

		// Token: 0x040001D0 RID: 464
		private DmucDonthuocmauChitiet thisSchemaLoad = new DmucDonthuocmauChitiet();

		// Token: 0x040001D1 RID: 465
		private string userName = string.Empty;
	}
}
