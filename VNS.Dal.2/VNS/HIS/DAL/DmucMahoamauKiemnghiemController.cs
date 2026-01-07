using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000069 RID: 105
	[DataObject]
	public class DmucMahoamauKiemnghiemController
	{
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00022A44 File Offset: 0x00020C44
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

		// Token: 0x06000A57 RID: 2647 RVA: 0x00022AB4 File Offset: 0x00020CB4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucMahoamauKiemnghiemCollection FetchAll()
		{
			DmucMahoamauKiemnghiemCollection dmucMahoamauKiemnghiemCollection = new DmucMahoamauKiemnghiemCollection();
			Query query = new Query(DmucMahoamauKiemnghiem.Schema);
			dmucMahoamauKiemnghiemCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucMahoamauKiemnghiemCollection;
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00022AE8 File Offset: 0x00020CE8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucMahoamauKiemnghiemCollection FetchByID(object Id)
		{
			return new DmucMahoamauKiemnghiemCollection().Where("id", Id).Load();
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00022B14 File Offset: 0x00020D14
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucMahoamauKiemnghiemCollection FetchByQuery(Query qry)
		{
			DmucMahoamauKiemnghiemCollection dmucMahoamauKiemnghiemCollection = new DmucMahoamauKiemnghiemCollection();
			dmucMahoamauKiemnghiemCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucMahoamauKiemnghiemCollection;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00022B3C File Offset: 0x00020D3C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucMahoamauKiemnghiem>.Delete(Id) == 1;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00022B58 File Offset: 0x00020D58
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucMahoamauKiemnghiem>.Destroy(Id) == 1;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00022B74 File Offset: 0x00020D74
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDichvu, int Nam, int Stt)
		{
			new DmucMahoamauKiemnghiem
			{
				MaDichvu = MaDichvu,
				Nam = Nam,
				Stt = Stt
			}.Save(this.UserName);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00022BB0 File Offset: 0x00020DB0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string MaDichvu, int Nam, int Stt)
		{
			DmucMahoamauKiemnghiem dmucMahoamauKiemnghiem = new DmucMahoamauKiemnghiem();
			dmucMahoamauKiemnghiem.MarkOld();
			dmucMahoamauKiemnghiem.IsLoaded = true;
			dmucMahoamauKiemnghiem.Id = Id;
			dmucMahoamauKiemnghiem.MaDichvu = MaDichvu;
			dmucMahoamauKiemnghiem.Nam = Nam;
			dmucMahoamauKiemnghiem.Stt = Stt;
			dmucMahoamauKiemnghiem.Save(this.UserName);
		}

		// Token: 0x04000244 RID: 580
		private DmucMahoamauKiemnghiem thisSchemaLoad = new DmucMahoamauKiemnghiem();

		// Token: 0x04000245 RID: 581
		private string userName = string.Empty;
	}
}
