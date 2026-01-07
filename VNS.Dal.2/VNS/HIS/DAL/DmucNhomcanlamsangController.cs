using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000075 RID: 117
	[DataObject]
	public class DmucNhomcanlamsangController
	{
		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00026004 File Offset: 0x00024204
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

		// Token: 0x06000B74 RID: 2932 RVA: 0x00026074 File Offset: 0x00024274
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNhomcanlamsangCollection FetchAll()
		{
			DmucNhomcanlamsangCollection dmucNhomcanlamsangCollection = new DmucNhomcanlamsangCollection();
			Query query = new Query(DmucNhomcanlamsang.Schema);
			dmucNhomcanlamsangCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNhomcanlamsangCollection;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x000260A8 File Offset: 0x000242A8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangCollection FetchByID(object Id)
		{
			return new DmucNhomcanlamsangCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000260D4 File Offset: 0x000242D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangCollection FetchByQuery(Query qry)
		{
			DmucNhomcanlamsangCollection dmucNhomcanlamsangCollection = new DmucNhomcanlamsangCollection();
			dmucNhomcanlamsangCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNhomcanlamsangCollection;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x000260FC File Offset: 0x000242FC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucNhomcanlamsang>.Delete(Id) == 1;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00026118 File Offset: 0x00024318
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucNhomcanlamsang>.Destroy(Id) == 1;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00026134 File Offset: 0x00024334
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

		// Token: 0x06000B7A RID: 2938 RVA: 0x000261A4 File Offset: 0x000243A4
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

		// Token: 0x0400026A RID: 618
		private DmucNhomcanlamsang thisSchemaLoad = new DmucNhomcanlamsang();

		// Token: 0x0400026B RID: 619
		private string userName = string.Empty;
	}
}
