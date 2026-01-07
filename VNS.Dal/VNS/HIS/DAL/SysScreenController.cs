using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000186 RID: 390
	[DataObject]
	public class SysScreenController
	{
		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x000BCFC0 File Offset: 0x000BB1C0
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

		// Token: 0x06002F45 RID: 12101 RVA: 0x000BD030 File Offset: 0x000BB230
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysScreenCollection FetchAll()
		{
			SysScreenCollection sysScreenCollection = new SysScreenCollection();
			Query query = new Query(SysScreen.Schema);
			sysScreenCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysScreenCollection;
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000BD064 File Offset: 0x000BB264
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysScreenCollection FetchByID(object Id)
		{
			return new SysScreenCollection().Where("ID", Id).Load();
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000BD090 File Offset: 0x000BB290
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysScreenCollection FetchByQuery(Query qry)
		{
			SysScreenCollection sysScreenCollection = new SysScreenCollection();
			sysScreenCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysScreenCollection;
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000BD0B8 File Offset: 0x000BB2B8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysScreen>.Delete(Id) == 1;
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000BD0D4 File Offset: 0x000BB2D4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysScreen>.Destroy(Id) == 1;
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000BD0F0 File Offset: 0x000BB2F0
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

		// Token: 0x06002F4B RID: 12107 RVA: 0x000BD12C File Offset: 0x000BB32C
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

		// Token: 0x04000891 RID: 2193
		private SysScreen thisSchemaLoad = new SysScreen();

		// Token: 0x04000892 RID: 2194
		private string userName = string.Empty;
	}
}
