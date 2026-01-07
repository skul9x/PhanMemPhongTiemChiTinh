using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000282 RID: 642
	[DataObject]
	public class TThanhphanKiemkeController
	{
		// Token: 0x17001AED RID: 6893
		// (get) Token: 0x06004F6A RID: 20330 RVA: 0x0013C6E0 File Offset: 0x0013A8E0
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

		// Token: 0x06004F6B RID: 20331 RVA: 0x0013C750 File Offset: 0x0013A950
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThanhphanKiemkeCollection FetchAll()
		{
			TThanhphanKiemkeCollection tthanhphanKiemkeCollection = new TThanhphanKiemkeCollection();
			Query query = new Query(TThanhphanKiemke.Schema);
			tthanhphanKiemkeCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthanhphanKiemkeCollection;
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x0013C784 File Offset: 0x0013A984
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThanhphanKiemkeCollection FetchByID(object Id)
		{
			return new TThanhphanKiemkeCollection().Where("id", Id).Load();
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x0013C7B0 File Offset: 0x0013A9B0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThanhphanKiemkeCollection FetchByQuery(Query qry)
		{
			TThanhphanKiemkeCollection tthanhphanKiemkeCollection = new TThanhphanKiemkeCollection();
			tthanhphanKiemkeCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthanhphanKiemkeCollection;
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x0013C7D8 File Offset: 0x0013A9D8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<TThanhphanKiemke>.Delete(Id) == 1;
		}

		// Token: 0x06004F6F RID: 20335 RVA: 0x0013C7F4 File Offset: 0x0013A9F4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<TThanhphanKiemke>.Destroy(Id) == 1;
		}

		// Token: 0x06004F70 RID: 20336 RVA: 0x0013C810 File Offset: 0x0013AA10
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? IdKho, string ThanhPhan, string Mota)
		{
			new TThanhphanKiemke
			{
				IdKho = IdKho,
				ThanhPhan = ThanhPhan,
				Mota = Mota
			}.Save(this.UserName);
		}

		// Token: 0x06004F71 RID: 20337 RVA: 0x0013C84C File Offset: 0x0013AA4C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, int? IdKho, string ThanhPhan, string Mota)
		{
			TThanhphanKiemke tthanhphanKiemke = new TThanhphanKiemke();
			tthanhphanKiemke.MarkOld();
			tthanhphanKiemke.IsLoaded = true;
			tthanhphanKiemke.Id = Id;
			tthanhphanKiemke.IdKho = IdKho;
			tthanhphanKiemke.ThanhPhan = ThanhPhan;
			tthanhphanKiemke.Mota = Mota;
			tthanhphanKiemke.Save(this.UserName);
		}

		// Token: 0x04000E90 RID: 3728
		private TThanhphanKiemke thisSchemaLoad = new TThanhphanKiemke();

		// Token: 0x04000E91 RID: 3729
		private string userName = string.Empty;
	}
}
