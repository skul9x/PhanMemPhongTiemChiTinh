using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C1 RID: 449
	[DataObject]
	public class TLichsuHieuchinhDonthuocChitietController
	{
		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060034C9 RID: 13513 RVA: 0x000CDC34 File Offset: 0x000CBE34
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

		// Token: 0x060034CA RID: 13514 RVA: 0x000CDCA4 File Offset: 0x000CBEA4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLichsuHieuchinhDonthuocChitietCollection FetchAll()
		{
			TLichsuHieuchinhDonthuocChitietCollection tlichsuHieuchinhDonthuocChitietCollection = new TLichsuHieuchinhDonthuocChitietCollection();
			Query query = new Query(TLichsuHieuchinhDonthuocChitiet.Schema);
			tlichsuHieuchinhDonthuocChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlichsuHieuchinhDonthuocChitietCollection;
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000CDCD8 File Offset: 0x000CBED8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocChitietCollection FetchByID(object IdHieuchinh)
		{
			return new TLichsuHieuchinhDonthuocChitietCollection().Where("id_hieuchinh", IdHieuchinh).Load();
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000CDD04 File Offset: 0x000CBF04
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocChitietCollection FetchByQuery(Query qry)
		{
			TLichsuHieuchinhDonthuocChitietCollection tlichsuHieuchinhDonthuocChitietCollection = new TLichsuHieuchinhDonthuocChitietCollection();
			tlichsuHieuchinhDonthuocChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlichsuHieuchinhDonthuocChitietCollection;
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x000CDD2C File Offset: 0x000CBF2C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuocChitiet>.Delete(IdHieuchinh) == 1;
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x000CDD48 File Offset: 0x000CBF48
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuocChitiet>.Destroy(IdHieuchinh) == 1;
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x000CDD64 File Offset: 0x000CBF64
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IdHieuchinh, int IdDonthuoc, int IdChitietDonthuoc)
		{
			Query query = new Query(TLichsuHieuchinhDonthuocChitiet.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdHieuchinh", IdHieuchinh).AND("IdDonthuoc", IdDonthuoc).AND("IdChitietDonthuoc", IdChitietDonthuoc);
			query.Execute();
			return true;
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x000CDDC4 File Offset: 0x000CBFC4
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

		// Token: 0x060034D1 RID: 13521 RVA: 0x000CDE18 File Offset: 0x000CC018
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

		// Token: 0x0400094B RID: 2379
		private TLichsuHieuchinhDonthuocChitiet thisSchemaLoad = new TLichsuHieuchinhDonthuocChitiet();

		// Token: 0x0400094C RID: 2380
		private string userName = string.Empty;
	}
}
