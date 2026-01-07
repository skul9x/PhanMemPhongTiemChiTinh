using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C2 RID: 450
	[DataObject]
	public class TLichsuHieuchinhDonthuocController
	{
		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060034D3 RID: 13523 RVA: 0x000CDE9C File Offset: 0x000CC09C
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

		// Token: 0x060034D4 RID: 13524 RVA: 0x000CDF0C File Offset: 0x000CC10C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLichsuHieuchinhDonthuocCollection FetchAll()
		{
			TLichsuHieuchinhDonthuocCollection tlichsuHieuchinhDonthuocCollection = new TLichsuHieuchinhDonthuocCollection();
			Query query = new Query(TLichsuHieuchinhDonthuoc.Schema);
			tlichsuHieuchinhDonthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlichsuHieuchinhDonthuocCollection;
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000CDF40 File Offset: 0x000CC140
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocCollection FetchByID(object IdHieuchinh)
		{
			return new TLichsuHieuchinhDonthuocCollection().Where("id_hieuchinh", IdHieuchinh).Load();
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x000CDF6C File Offset: 0x000CC16C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocCollection FetchByQuery(Query qry)
		{
			TLichsuHieuchinhDonthuocCollection tlichsuHieuchinhDonthuocCollection = new TLichsuHieuchinhDonthuocCollection();
			tlichsuHieuchinhDonthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlichsuHieuchinhDonthuocCollection;
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x000CDF94 File Offset: 0x000CC194
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuoc>.Delete(IdHieuchinh) == 1;
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x000CDFB0 File Offset: 0x000CC1B0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuoc>.Destroy(IdHieuchinh) == 1;
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x000CDFCC File Offset: 0x000CC1CC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string NguoiTao, DateTime NgayTao)
		{
			new TLichsuHieuchinhDonthuoc
			{
				NguoiTao = NguoiTao,
				NgayTao = NgayTao
			}.Save(this.UserName);
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x000CE000 File Offset: 0x000CC200
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdHieuchinh, string NguoiTao, DateTime NgayTao)
		{
			TLichsuHieuchinhDonthuoc tlichsuHieuchinhDonthuoc = new TLichsuHieuchinhDonthuoc();
			tlichsuHieuchinhDonthuoc.MarkOld();
			tlichsuHieuchinhDonthuoc.IsLoaded = true;
			tlichsuHieuchinhDonthuoc.IdHieuchinh = IdHieuchinh;
			tlichsuHieuchinhDonthuoc.NguoiTao = NguoiTao;
			tlichsuHieuchinhDonthuoc.NgayTao = NgayTao;
			tlichsuHieuchinhDonthuoc.Save(this.UserName);
		}

		// Token: 0x0400094D RID: 2381
		private TLichsuHieuchinhDonthuoc thisSchemaLoad = new TLichsuHieuchinhDonthuoc();

		// Token: 0x0400094E RID: 2382
		private string userName = string.Empty;
	}
}
