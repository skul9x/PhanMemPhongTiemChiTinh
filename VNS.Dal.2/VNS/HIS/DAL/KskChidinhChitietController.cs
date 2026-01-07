using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000135 RID: 309
	[DataObject]
	public class KskChidinhChitietController
	{
		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x0009FAFC File Offset: 0x0009DCFC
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

		// Token: 0x060029D7 RID: 10711 RVA: 0x0009FB6C File Offset: 0x0009DD6C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KskChidinhChitietCollection FetchAll()
		{
			KskChidinhChitietCollection kskChidinhChitietCollection = new KskChidinhChitietCollection();
			Query query = new Query(KskChidinhChitiet.Schema);
			kskChidinhChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kskChidinhChitietCollection;
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x0009FBA0 File Offset: 0x0009DDA0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskChidinhChitietCollection FetchByID(object IdChiDinhCT)
		{
			return new KskChidinhChitietCollection().Where("IdChiDinhCT", IdChiDinhCT).Load();
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x0009FBCC File Offset: 0x0009DDCC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskChidinhChitietCollection FetchByQuery(Query qry)
		{
			KskChidinhChitietCollection kskChidinhChitietCollection = new KskChidinhChitietCollection();
			kskChidinhChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kskChidinhChitietCollection;
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x0009FBF4 File Offset: 0x0009DDF4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChiDinhCT)
		{
			return ActiveRecord<KskChidinhChitiet>.Delete(IdChiDinhCT) == 1;
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x0009FC10 File Offset: 0x0009DE10
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChiDinhCT)
		{
			return ActiveRecord<KskChidinhChitiet>.Destroy(IdChiDinhCT) == 1;
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x0009FC2C File Offset: 0x0009DE2C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string IdChiDinh)
		{
			new KskChidinhChitiet
			{
				IdChiDinh = IdChiDinh
			}.Save(this.UserName);
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x0009FC58 File Offset: 0x0009DE58
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChiDinhCT, string IdChiDinh)
		{
			KskChidinhChitiet kskChidinhChitiet = new KskChidinhChitiet();
			kskChidinhChitiet.MarkOld();
			kskChidinhChitiet.IsLoaded = true;
			kskChidinhChitiet.IdChiDinhCT = IdChiDinhCT;
			kskChidinhChitiet.IdChiDinh = IdChiDinh;
			kskChidinhChitiet.Save(this.UserName);
		}

		// Token: 0x040008F7 RID: 2295
		private KskChidinhChitiet thisSchemaLoad = new KskChidinhChitiet();

		// Token: 0x040008F8 RID: 2296
		private string userName = string.Empty;
	}
}
