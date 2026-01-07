using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000156 RID: 342
	[DataObject]
	public class SysDelegateUserController
	{
		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x000B0EEC File Offset: 0x000AF0EC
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

		// Token: 0x06002B19 RID: 11033 RVA: 0x000B0F5C File Offset: 0x000AF15C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysDelegateUserCollection FetchAll()
		{
			SysDelegateUserCollection sysDelegateUserCollection = new SysDelegateUserCollection();
			Query query = new Query(SysDelegateUser.Schema);
			sysDelegateUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysDelegateUserCollection;
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x000B0F90 File Offset: 0x000AF190
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysDelegateUserCollection FetchByID(object Id)
		{
			return new SysDelegateUserCollection().Where("ID", Id).Load();
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x000B0FBC File Offset: 0x000AF1BC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysDelegateUserCollection FetchByQuery(Query qry)
		{
			SysDelegateUserCollection sysDelegateUserCollection = new SysDelegateUserCollection();
			sysDelegateUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysDelegateUserCollection;
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000B0FE4 File Offset: 0x000AF1E4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysDelegateUser>.Delete(Id) == 1;
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x000B1000 File Offset: 0x000AF200
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysDelegateUser>.Destroy(Id) == 1;
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000B101C File Offset: 0x000AF21C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, string MainUser, string DelegateUser)
		{
			new SysDelegateUser
			{
				BranchID = BranchID,
				MainUser = MainUser,
				DelegateUser = DelegateUser
			}.Save(this.UserName);
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x000B1058 File Offset: 0x000AF258
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string BranchID, string MainUser, string DelegateUser)
		{
			SysDelegateUser sysDelegateUser = new SysDelegateUser();
			sysDelegateUser.MarkOld();
			sysDelegateUser.IsLoaded = true;
			sysDelegateUser.Id = Id;
			sysDelegateUser.BranchID = BranchID;
			sysDelegateUser.MainUser = MainUser;
			sysDelegateUser.DelegateUser = DelegateUser;
			sysDelegateUser.Save(this.UserName);
		}

		// Token: 0x04000813 RID: 2067
		private SysDelegateUser thisSchemaLoad = new SysDelegateUser();

		// Token: 0x04000814 RID: 2068
		private string userName = string.Empty;
	}
}
