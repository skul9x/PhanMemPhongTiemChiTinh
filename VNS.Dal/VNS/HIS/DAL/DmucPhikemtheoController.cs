using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000065 RID: 101
	[DataObject]
	public class DmucPhikemtheoController
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0001FDB4 File Offset: 0x0001DFB4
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

		// Token: 0x0600098E RID: 2446 RVA: 0x0001FE24 File Offset: 0x0001E024
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucPhikemtheoCollection FetchAll()
		{
			DmucPhikemtheoCollection dmucPhikemtheoCollection = new DmucPhikemtheoCollection();
			Query query = new Query(DmucPhikemtheo.Schema);
			dmucPhikemtheoCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucPhikemtheoCollection;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0001FE58 File Offset: 0x0001E058
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucPhikemtheoCollection FetchByID(object IdKhoakcb)
		{
			return new DmucPhikemtheoCollection().Where("id_khoakcb", IdKhoakcb).Load();
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0001FE84 File Offset: 0x0001E084
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucPhikemtheoCollection FetchByQuery(Query qry)
		{
			DmucPhikemtheoCollection dmucPhikemtheoCollection = new DmucPhikemtheoCollection();
			dmucPhikemtheoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucPhikemtheoCollection;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0001FEAC File Offset: 0x0001E0AC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKhoakcb)
		{
			return ActiveRecord<DmucPhikemtheo>.Delete(IdKhoakcb) == 1;
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0001FEC8 File Offset: 0x0001E0C8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKhoakcb)
		{
			return ActiveRecord<DmucPhikemtheo>.Destroy(IdKhoakcb) == 1;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0001FEE4 File Offset: 0x0001E0E4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdKhoakcb, int IdPhikemtheo, int IdPhikemtheongoaigio)
		{
			Query query = new Query(DmucPhikemtheo.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdKhoakcb", IdKhoakcb).AND("IdPhikemtheo", IdPhikemtheo).AND("IdPhikemtheongoaigio", IdPhikemtheongoaigio);
			query.Execute();
			return true;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0001FF44 File Offset: 0x0001E144
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdKhoakcb, int IdPhikemtheo, int IdPhikemtheongoaigio)
		{
			new DmucPhikemtheo
			{
				IdKhoakcb = IdKhoakcb,
				IdPhikemtheo = IdPhikemtheo,
				IdPhikemtheongoaigio = IdPhikemtheongoaigio
			}.Save(this.UserName);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0001FF80 File Offset: 0x0001E180
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdKhoakcb, int IdPhikemtheo, int IdPhikemtheongoaigio)
		{
			DmucPhikemtheo dmucPhikemtheo = new DmucPhikemtheo();
			dmucPhikemtheo.MarkOld();
			dmucPhikemtheo.IsLoaded = true;
			dmucPhikemtheo.IdKhoakcb = IdKhoakcb;
			dmucPhikemtheo.IdPhikemtheo = IdPhikemtheo;
			dmucPhikemtheo.IdPhikemtheongoaigio = IdPhikemtheongoaigio;
			dmucPhikemtheo.Save(this.UserName);
		}

		// Token: 0x040001EE RID: 494
		private DmucPhikemtheo thisSchemaLoad = new DmucPhikemtheo();

		// Token: 0x040001EF RID: 495
		private string userName = string.Empty;
	}
}
