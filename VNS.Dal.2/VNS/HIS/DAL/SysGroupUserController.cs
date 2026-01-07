using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EE RID: 494
	[DataObject]
	public class SysGroupUserController
	{
		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x0600406B RID: 16491 RVA: 0x0010BD14 File Offset: 0x00109F14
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

		// Token: 0x0600406C RID: 16492 RVA: 0x0010BD84 File Offset: 0x00109F84
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysGroupUserCollection FetchAll()
		{
			SysGroupUserCollection sysGroupUserCollection = new SysGroupUserCollection();
			Query query = new Query(SysGroupUser.Schema);
			sysGroupUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysGroupUserCollection;
		}

		// Token: 0x0600406D RID: 16493 RVA: 0x0010BDB8 File Offset: 0x00109FB8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupUserCollection FetchByID(object BranchID)
		{
			return new SysGroupUserCollection().Where("BranchID", BranchID).Load();
		}

		// Token: 0x0600406E RID: 16494 RVA: 0x0010BDE4 File Offset: 0x00109FE4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupUserCollection FetchByQuery(Query qry)
		{
			SysGroupUserCollection sysGroupUserCollection = new SysGroupUserCollection();
			sysGroupUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysGroupUserCollection;
		}

		// Token: 0x0600406F RID: 16495 RVA: 0x0010BE0C File Offset: 0x0010A00C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object BranchID)
		{
			return ActiveRecord<SysGroupUser>.Delete(BranchID) == 1;
		}

		// Token: 0x06004070 RID: 16496 RVA: 0x0010BE28 File Offset: 0x0010A028
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object BranchID)
		{
			return ActiveRecord<SysGroupUser>.Destroy(BranchID) == 1;
		}

		// Token: 0x06004071 RID: 16497 RVA: 0x0010BE44 File Offset: 0x0010A044
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string BranchID, int GroupID, string UserID)
		{
			Query query = new Query(SysGroupUser.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("BranchID", BranchID).AND("GroupID", GroupID).AND("UserID", UserID);
			query.Execute();
			return true;
		}

		// Token: 0x06004072 RID: 16498 RVA: 0x0010BE9C File Offset: 0x0010A09C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, int GroupID, string UserID)
		{
			new SysGroupUser
			{
				BranchID = BranchID,
				GroupID = GroupID,
				UserID = UserID
			}.Save(this.UserName);
		}

		// Token: 0x06004073 RID: 16499 RVA: 0x0010BED8 File Offset: 0x0010A0D8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string BranchID, int GroupID, string UserID)
		{
			SysGroupUser sysGroupUser = new SysGroupUser();
			sysGroupUser.MarkOld();
			sysGroupUser.IsLoaded = true;
			sysGroupUser.BranchID = BranchID;
			sysGroupUser.GroupID = GroupID;
			sysGroupUser.UserID = UserID;
			sysGroupUser.Save(this.UserName);
		}

		// Token: 0x04000C52 RID: 3154
		private SysGroupUser thisSchemaLoad = new SysGroupUser();

		// Token: 0x04000C53 RID: 3155
		private string userName = string.Empty;
	}
}
