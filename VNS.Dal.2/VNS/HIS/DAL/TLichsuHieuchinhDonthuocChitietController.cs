using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000255 RID: 597
	[DataObject]
	public class TLichsuHieuchinhDonthuocChitietController
	{
		// Token: 0x170018F8 RID: 6392
		// (get) Token: 0x060049DE RID: 18910 RVA: 0x00128340 File Offset: 0x00126540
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

		// Token: 0x060049DF RID: 18911 RVA: 0x001283B0 File Offset: 0x001265B0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLichsuHieuchinhDonthuocChitietCollection FetchAll()
		{
			TLichsuHieuchinhDonthuocChitietCollection tlichsuHieuchinhDonthuocChitietCollection = new TLichsuHieuchinhDonthuocChitietCollection();
			Query query = new Query(TLichsuHieuchinhDonthuocChitiet.Schema);
			tlichsuHieuchinhDonthuocChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlichsuHieuchinhDonthuocChitietCollection;
		}

		// Token: 0x060049E0 RID: 18912 RVA: 0x001283E4 File Offset: 0x001265E4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocChitietCollection FetchByID(object IdHieuchinh)
		{
			return new TLichsuHieuchinhDonthuocChitietCollection().Where("id_hieuchinh", IdHieuchinh).Load();
		}

		// Token: 0x060049E1 RID: 18913 RVA: 0x00128410 File Offset: 0x00126610
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocChitietCollection FetchByQuery(Query qry)
		{
			TLichsuHieuchinhDonthuocChitietCollection tlichsuHieuchinhDonthuocChitietCollection = new TLichsuHieuchinhDonthuocChitietCollection();
			tlichsuHieuchinhDonthuocChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlichsuHieuchinhDonthuocChitietCollection;
		}

		// Token: 0x060049E2 RID: 18914 RVA: 0x00128438 File Offset: 0x00126638
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuocChitiet>.Delete(IdHieuchinh) == 1;
		}

		// Token: 0x060049E3 RID: 18915 RVA: 0x00128454 File Offset: 0x00126654
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuocChitiet>.Destroy(IdHieuchinh) == 1;
		}

		// Token: 0x060049E4 RID: 18916 RVA: 0x00128470 File Offset: 0x00126670
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IdHieuchinh, int IdDonthuoc, int IdChitietDonthuoc)
		{
			Query query = new Query(TLichsuHieuchinhDonthuocChitiet.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdHieuchinh", IdHieuchinh).AND("IdDonthuoc", IdDonthuoc).AND("IdChitietDonthuoc", IdChitietDonthuoc);
			query.Execute();
			return true;
		}

		// Token: 0x060049E5 RID: 18917 RVA: 0x001284D0 File Offset: 0x001266D0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdHieuchinh, int IdDonthuoc, int IdChitietDonthuoc, int IdThuoc, int SoluongCu, int SoluongMoi)
		{
			new TLichsuHieuchinhDonthuocChitiet
			{
				IdHieuchinh = IdHieuchinh,
				IdDonthuoc = IdDonthuoc,
				IdChitietDonthuoc = IdChitietDonthuoc,
				IdThuoc = IdThuoc,
				SoluongCu = SoluongCu,
				SoluongMoi = SoluongMoi
			}.Save(this.UserName);
		}

		// Token: 0x060049E6 RID: 18918 RVA: 0x00128524 File Offset: 0x00126724
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdHieuchinh, int IdDonthuoc, int IdChitietDonthuoc, int IdThuoc, int SoluongCu, int SoluongMoi)
		{
			TLichsuHieuchinhDonthuocChitiet tlichsuHieuchinhDonthuocChitiet = new TLichsuHieuchinhDonthuocChitiet();
			tlichsuHieuchinhDonthuocChitiet.MarkOld();
			tlichsuHieuchinhDonthuocChitiet.IsLoaded = true;
			tlichsuHieuchinhDonthuocChitiet.IdHieuchinh = IdHieuchinh;
			tlichsuHieuchinhDonthuocChitiet.IdDonthuoc = IdDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdChitietDonthuoc = IdChitietDonthuoc;
			tlichsuHieuchinhDonthuocChitiet.IdThuoc = IdThuoc;
			tlichsuHieuchinhDonthuocChitiet.SoluongCu = SoluongCu;
			tlichsuHieuchinhDonthuocChitiet.SoluongMoi = SoluongMoi;
			tlichsuHieuchinhDonthuocChitiet.Save(this.UserName);
		}

		// Token: 0x04000D89 RID: 3465
		private TLichsuHieuchinhDonthuocChitiet thisSchemaLoad = new TLichsuHieuchinhDonthuocChitiet();

		// Token: 0x04000D8A RID: 3466
		private string userName = string.Empty;
	}
}
