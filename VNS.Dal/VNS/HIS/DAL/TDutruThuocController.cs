using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B6 RID: 438
	[DataObject]
	public class TDutruThuocController
	{
		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060033ED RID: 13293 RVA: 0x000CBA8C File Offset: 0x000C9C8C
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

		// Token: 0x060033EE RID: 13294 RVA: 0x000CBAFC File Offset: 0x000C9CFC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TDutruThuocCollection FetchAll()
		{
			TDutruThuocCollection tdutruThuocCollection = new TDutruThuocCollection();
			Query query = new Query(TDutruThuoc.Schema);
			tdutruThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tdutruThuocCollection;
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000CBB30 File Offset: 0x000C9D30
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDutruThuocCollection FetchByID(object IdThuoc)
		{
			return new TDutruThuocCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000CBB5C File Offset: 0x000C9D5C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDutruThuocCollection FetchByQuery(Query qry)
		{
			TDutruThuocCollection tdutruThuocCollection = new TDutruThuocCollection();
			tdutruThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tdutruThuocCollection;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000CBB84 File Offset: 0x000C9D84
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<TDutruThuoc>.Delete(IdThuoc) == 1;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000CBBA0 File Offset: 0x000C9DA0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<TDutruThuoc>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x000CBBBC File Offset: 0x000C9DBC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdThuoc, short IdKho, string KieuThuocVt)
		{
			Query query = new Query(TDutruThuoc.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThuoc", IdThuoc).AND("IdKho", IdKho).AND("KieuThuocVt", KieuThuocVt);
			query.Execute();
			return true;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000CBC18 File Offset: 0x000C9E18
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

		// Token: 0x060033F5 RID: 13301 RVA: 0x000CBC6C File Offset: 0x000C9E6C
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

		// Token: 0x0400093A RID: 2362
		private TDutruThuoc thisSchemaLoad = new TDutruThuoc();

		// Token: 0x0400093B RID: 2363
		private string userName = string.Empty;
	}
}
