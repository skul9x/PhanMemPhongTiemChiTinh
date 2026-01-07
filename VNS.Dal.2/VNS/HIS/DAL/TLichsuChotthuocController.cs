using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200024E RID: 590
	[DataObject]
	public class TLichsuChotthuocController
	{
		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x0600494E RID: 18766 RVA: 0x00126D74 File Offset: 0x00124F74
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

		// Token: 0x0600494F RID: 18767 RVA: 0x00126DE4 File Offset: 0x00124FE4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLichsuChotthuocCollection FetchAll()
		{
			TLichsuChotthuocCollection tlichsuChotthuocCollection = new TLichsuChotthuocCollection();
			Query query = new Query(TLichsuChotthuoc.Schema);
			tlichsuChotthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlichsuChotthuocCollection;
		}

		// Token: 0x06004950 RID: 18768 RVA: 0x00126E18 File Offset: 0x00125018
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuChotthuocCollection FetchByID(object IdChot)
		{
			return new TLichsuChotthuocCollection().Where("id_chot", IdChot).Load();
		}

		// Token: 0x06004951 RID: 18769 RVA: 0x00126E44 File Offset: 0x00125044
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLichsuChotthuocCollection FetchByQuery(Query qry)
		{
			TLichsuChotthuocCollection tlichsuChotthuocCollection = new TLichsuChotthuocCollection();
			tlichsuChotthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlichsuChotthuocCollection;
		}

		// Token: 0x06004952 RID: 18770 RVA: 0x00126E6C File Offset: 0x0012506C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChot)
		{
			return ActiveRecord<TLichsuChotthuoc>.Delete(IdChot) == 1;
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x00126E88 File Offset: 0x00125088
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChot)
		{
			return ActiveRecord<TLichsuChotthuoc>.Destroy(IdChot) == 1;
		}

		// Token: 0x06004954 RID: 18772 RVA: 0x00126EA4 File Offset: 0x001250A4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(DateTime NgayChot, string NguoiChot, byte? Noitru)
		{
			new TLichsuChotthuoc
			{
				NgayChot = NgayChot,
				NguoiChot = NguoiChot,
				Noitru = Noitru
			}.Save(this.UserName);
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x00126EE0 File Offset: 0x001250E0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChot, DateTime NgayChot, string NguoiChot, byte? Noitru)
		{
			TLichsuChotthuoc tlichsuChotthuoc = new TLichsuChotthuoc();
			tlichsuChotthuoc.MarkOld();
			tlichsuChotthuoc.IsLoaded = true;
			tlichsuChotthuoc.IdChot = IdChot;
			tlichsuChotthuoc.NgayChot = NgayChot;
			tlichsuChotthuoc.NguoiChot = NguoiChot;
			tlichsuChotthuoc.Noitru = Noitru;
			tlichsuChotthuoc.Save(this.UserName);
		}

		// Token: 0x04000D7E RID: 3454
		private TLichsuChotthuoc thisSchemaLoad = new TLichsuChotthuoc();

		// Token: 0x04000D7F RID: 3455
		private string userName = string.Empty;
	}
}
