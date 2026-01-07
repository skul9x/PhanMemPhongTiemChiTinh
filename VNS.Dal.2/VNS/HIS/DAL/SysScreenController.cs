using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000216 RID: 534
	[DataObject]
	public class SysScreenController
	{
		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x0600440A RID: 17418 RVA: 0x00116A28 File Offset: 0x00114C28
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

		// Token: 0x0600440B RID: 17419 RVA: 0x00116A98 File Offset: 0x00114C98
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysScreenCollection FetchAll()
		{
			SysScreenCollection sysScreenCollection = new SysScreenCollection();
			Query query = new Query(SysScreen.Schema);
			sysScreenCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysScreenCollection;
		}

		// Token: 0x0600440C RID: 17420 RVA: 0x00116ACC File Offset: 0x00114CCC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysScreenCollection FetchByID(object Id)
		{
			return new SysScreenCollection().Where("ID", Id).Load();
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x00116AF8 File Offset: 0x00114CF8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysScreenCollection FetchByQuery(Query qry)
		{
			SysScreenCollection sysScreenCollection = new SysScreenCollection();
			sysScreenCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysScreenCollection;
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x00116B20 File Offset: 0x00114D20
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysScreen>.Delete(Id) == 1;
		}

		// Token: 0x0600440F RID: 17423 RVA: 0x00116B3C File Offset: 0x00114D3C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysScreen>.Destroy(Id) == 1;
		}

		// Token: 0x06004410 RID: 17424 RVA: 0x00116B58 File Offset: 0x00114D58
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? RoleId, string UserId, DateTime? CreatedDate)
		{
			new SysScreen
			{
				RoleId = RoleId,
				UserId = UserId,
				CreatedDate = CreatedDate
			}.Save(this.UserName);
		}

		// Token: 0x06004411 RID: 17425 RVA: 0x00116B94 File Offset: 0x00114D94
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, int? RoleId, string UserId, DateTime? CreatedDate)
		{
			SysScreen sysScreen = new SysScreen();
			sysScreen.MarkOld();
			sysScreen.IsLoaded = true;
			sysScreen.Id = Id;
			sysScreen.RoleId = RoleId;
			sysScreen.UserId = UserId;
			sysScreen.CreatedDate = CreatedDate;
			sysScreen.Save(this.UserName);
		}

		// Token: 0x04000CC8 RID: 3272
		private SysScreen thisSchemaLoad = new SysScreen();

		// Token: 0x04000CC9 RID: 3273
		private string userName = string.Empty;
	}
}
