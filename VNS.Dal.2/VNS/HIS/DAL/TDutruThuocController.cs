using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200024A RID: 586
	[DataObject]
	public class TDutruThuocController
	{
		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x06004902 RID: 18690 RVA: 0x00126198 File Offset: 0x00124398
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

		// Token: 0x06004903 RID: 18691 RVA: 0x00126208 File Offset: 0x00124408
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TDutruThuocCollection FetchAll()
		{
			TDutruThuocCollection tdutruThuocCollection = new TDutruThuocCollection();
			Query query = new Query(TDutruThuoc.Schema);
			tdutruThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tdutruThuocCollection;
		}

		// Token: 0x06004904 RID: 18692 RVA: 0x0012623C File Offset: 0x0012443C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDutruThuocCollection FetchByID(object IdThuoc)
		{
			return new TDutruThuocCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x06004905 RID: 18693 RVA: 0x00126268 File Offset: 0x00124468
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDutruThuocCollection FetchByQuery(Query qry)
		{
			TDutruThuocCollection tdutruThuocCollection = new TDutruThuocCollection();
			tdutruThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tdutruThuocCollection;
		}

		// Token: 0x06004906 RID: 18694 RVA: 0x00126290 File Offset: 0x00124490
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<TDutruThuoc>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06004907 RID: 18695 RVA: 0x001262AC File Offset: 0x001244AC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<TDutruThuoc>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06004908 RID: 18696 RVA: 0x001262C8 File Offset: 0x001244C8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdThuoc, short IdKho, string KieuThuocVt)
		{
			Query query = new Query(TDutruThuoc.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThuoc", IdThuoc).AND("IdKho", IdKho).AND("KieuThuocVt", KieuThuocVt);
			query.Execute();
			return true;
		}

		// Token: 0x06004909 RID: 18697 RVA: 0x00126324 File Offset: 0x00124524
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdThuoc, short IdKho, string KieuThuocVt, int? SoluongDutru, short IdKhonhan, int IdThuockho)
		{
			new TDutruThuoc
			{
				IdThuoc = IdThuoc,
				IdKho = IdKho,
				KieuThuocVt = KieuThuocVt,
				SoluongDutru = SoluongDutru,
				IdKhonhan = IdKhonhan,
				IdThuockho = IdThuockho
			}.Save(this.UserName);
		}

		// Token: 0x0600490A RID: 18698 RVA: 0x00126378 File Offset: 0x00124578
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdThuoc, short IdKho, string KieuThuocVt, int? SoluongDutru, short IdKhonhan, int IdThuockho)
		{
			TDutruThuoc tdutruThuoc = new TDutruThuoc();
			tdutruThuoc.MarkOld();
			tdutruThuoc.IsLoaded = true;
			tdutruThuoc.IdThuoc = IdThuoc;
			tdutruThuoc.IdKho = IdKho;
			tdutruThuoc.KieuThuocVt = KieuThuocVt;
			tdutruThuoc.SoluongDutru = SoluongDutru;
			tdutruThuoc.IdKhonhan = IdKhonhan;
			tdutruThuoc.IdThuockho = IdThuockho;
			tdutruThuoc.Save(this.UserName);
		}

		// Token: 0x04000D78 RID: 3448
		private TDutruThuoc thisSchemaLoad = new TDutruThuoc();

		// Token: 0x04000D79 RID: 3449
		private string userName = string.Empty;
	}
}
