using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000045 RID: 69
	[DataObject]
	public class DmucDonthuocmauController
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00018744 File Offset: 0x00016944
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

		// Token: 0x06000700 RID: 1792 RVA: 0x000187B4 File Offset: 0x000169B4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDonthuocmauCollection FetchAll()
		{
			DmucDonthuocmauCollection dmucDonthuocmauCollection = new DmucDonthuocmauCollection();
			Query query = new Query(DmucDonthuocmau.Schema);
			dmucDonthuocmauCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDonthuocmauCollection;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000187E8 File Offset: 0x000169E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDonthuocmauCollection FetchByID(object Id)
		{
			return new DmucDonthuocmauCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00018814 File Offset: 0x00016A14
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDonthuocmauCollection FetchByQuery(Query qry)
		{
			DmucDonthuocmauCollection dmucDonthuocmauCollection = new DmucDonthuocmauCollection();
			dmucDonthuocmauCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDonthuocmauCollection;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001883C File Offset: 0x00016A3C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucDonthuocmau>.Delete(Id) == 1;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00018858 File Offset: 0x00016A58
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucDonthuocmau>.Destroy(Id) == 1;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00018874 File Offset: 0x00016A74
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDonthuoc, string TenDonthuoc, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string LoaiDon, string Loainhom)
		{
			new DmucDonthuocmau
			{
				MaDonthuoc = MaDonthuoc,
				TenDonthuoc = TenDonthuoc,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				LoaiDon = LoaiDon,
				Loainhom = Loainhom
			}.Save(this.UserName);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000188E4 File Offset: 0x00016AE4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MaDonthuoc, string TenDonthuoc, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string LoaiDon, string Loainhom)
		{
			DmucDonthuocmau dmucDonthuocmau = new DmucDonthuocmau();
			dmucDonthuocmau.MarkOld();
			dmucDonthuocmau.IsLoaded = true;
			dmucDonthuocmau.Id = Id;
			dmucDonthuocmau.MaDonthuoc = MaDonthuoc;
			dmucDonthuocmau.TenDonthuoc = TenDonthuoc;
			dmucDonthuocmau.MotaThem = MotaThem;
			dmucDonthuocmau.NguoiTao = NguoiTao;
			dmucDonthuocmau.NgayTao = NgayTao;
			dmucDonthuocmau.NguoiSua = NguoiSua;
			dmucDonthuocmau.NgaySua = NgaySua;
			dmucDonthuocmau.LoaiDon = LoaiDon;
			dmucDonthuocmau.Loainhom = Loainhom;
			dmucDonthuocmau.Save(this.UserName);
		}

		// Token: 0x040001D2 RID: 466
		private DmucDonthuocmau thisSchemaLoad = new DmucDonthuocmau();

		// Token: 0x040001D3 RID: 467
		private string userName = string.Empty;
	}
}
