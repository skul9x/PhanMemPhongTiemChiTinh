using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005D RID: 93
	[DataObject]
	public class DmucNhomcanlamsangController
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0001E478 File Offset: 0x0001C678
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

		// Token: 0x060008F2 RID: 2290 RVA: 0x0001E4E8 File Offset: 0x0001C6E8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNhomcanlamsangCollection FetchAll()
		{
			DmucNhomcanlamsangCollection dmucNhomcanlamsangCollection = new DmucNhomcanlamsangCollection();
			Query query = new Query(DmucNhomcanlamsang.Schema);
			dmucNhomcanlamsangCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNhomcanlamsangCollection;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0001E51C File Offset: 0x0001C71C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangCollection FetchByID(object Id)
		{
			return new DmucNhomcanlamsangCollection().Where("Id", Id).Load();
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0001E548 File Offset: 0x0001C748
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangCollection FetchByQuery(Query qry)
		{
			DmucNhomcanlamsangCollection dmucNhomcanlamsangCollection = new DmucNhomcanlamsangCollection();
			dmucNhomcanlamsangCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNhomcanlamsangCollection;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0001E570 File Offset: 0x0001C770
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucNhomcanlamsang>.Delete(Id) == 1;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0001E58C File Offset: 0x0001C78C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucNhomcanlamsang>.Destroy(Id) == 1;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0001E5A8 File Offset: 0x0001C7A8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaNhom, string TenNhom, string MotaThem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, string MaLoainhom, byte? LoaiNhom)
		{
			new DmucNhomcanlamsang
			{
				MaNhom = MaNhom,
				TenNhom = TenNhom,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				MaLoainhom = MaLoainhom,
				LoaiNhom = LoaiNhom
			}.Save(this.UserName);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0001E618 File Offset: 0x0001C818
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short Id, string MaNhom, string TenNhom, string MotaThem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, string MaLoainhom, byte? LoaiNhom)
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = new DmucNhomcanlamsang();
			dmucNhomcanlamsang.MarkOld();
			dmucNhomcanlamsang.IsLoaded = true;
			dmucNhomcanlamsang.Id = Id;
			dmucNhomcanlamsang.MaNhom = MaNhom;
			dmucNhomcanlamsang.TenNhom = TenNhom;
			dmucNhomcanlamsang.MotaThem = MotaThem;
			dmucNhomcanlamsang.NguoiTao = NguoiTao;
			dmucNhomcanlamsang.NgayTao = NgayTao;
			dmucNhomcanlamsang.NguoiSua = NguoiSua;
			dmucNhomcanlamsang.NgaySua = NgaySua;
			dmucNhomcanlamsang.MaLoainhom = MaLoainhom;
			dmucNhomcanlamsang.LoaiNhom = LoaiNhom;
			dmucNhomcanlamsang.Save(this.UserName);
		}

		// Token: 0x040001E0 RID: 480
		private DmucNhomcanlamsang thisSchemaLoad = new DmucNhomcanlamsang();

		// Token: 0x040001E1 RID: 481
		private string userName = string.Empty;
	}
}
