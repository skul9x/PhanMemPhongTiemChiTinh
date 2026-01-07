using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000256 RID: 598
	[DataObject]
	public class TLichsuHieuchinhDonthuocController
	{
		// Token: 0x170018F9 RID: 6393
		// (get) Token: 0x060049E8 RID: 18920 RVA: 0x001285A8 File Offset: 0x001267A8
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

		// Token: 0x060049E9 RID: 18921 RVA: 0x00128618 File Offset: 0x00126818
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLichsuHieuchinhDonthuocCollection FetchAll()
		{
			TLichsuHieuchinhDonthuocCollection tlichsuHieuchinhDonthuocCollection = new TLichsuHieuchinhDonthuocCollection();
			Query query = new Query(TLichsuHieuchinhDonthuoc.Schema);
			tlichsuHieuchinhDonthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlichsuHieuchinhDonthuocCollection;
		}

		// Token: 0x060049EA RID: 18922 RVA: 0x0012864C File Offset: 0x0012684C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocCollection FetchByID(object IdHieuchinh)
		{
			return new TLichsuHieuchinhDonthuocCollection().Where("id_hieuchinh", IdHieuchinh).Load();
		}

		// Token: 0x060049EB RID: 18923 RVA: 0x00128678 File Offset: 0x00126878
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuHieuchinhDonthuocCollection FetchByQuery(Query qry)
		{
			TLichsuHieuchinhDonthuocCollection tlichsuHieuchinhDonthuocCollection = new TLichsuHieuchinhDonthuocCollection();
			tlichsuHieuchinhDonthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlichsuHieuchinhDonthuocCollection;
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x001286A0 File Offset: 0x001268A0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuoc>.Delete(IdHieuchinh) == 1;
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x001286BC File Offset: 0x001268BC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHieuchinh)
		{
			return ActiveRecord<TLichsuHieuchinhDonthuoc>.Destroy(IdHieuchinh) == 1;
		}

		// Token: 0x060049EE RID: 18926 RVA: 0x001286D8 File Offset: 0x001268D8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string NguoiTao, DateTime NgayTao)
		{
			new TLichsuHieuchinhDonthuoc
			{
				NguoiTao = NguoiTao,
				NgayTao = NgayTao
			}.Save(this.UserName);
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x0012870C File Offset: 0x0012690C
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

		// Token: 0x04000D8B RID: 3467
		private TLichsuHieuchinhDonthuoc thisSchemaLoad = new TLichsuHieuchinhDonthuoc();

		// Token: 0x04000D8C RID: 3468
		private string userName = string.Empty;
	}
}
