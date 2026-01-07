using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000226 RID: 550
	[DataObject]
	public class SysTraceController
	{
		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x06004562 RID: 17762 RVA: 0x0011A5E8 File Offset: 0x001187E8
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

		// Token: 0x06004563 RID: 17763 RVA: 0x0011A658 File Offset: 0x00118858
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysTraceCollection FetchAll()
		{
			SysTraceCollection sysTraceCollection = new SysTraceCollection();
			Query query = new Query(SysTrace.Schema);
			sysTraceCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysTraceCollection;
		}

		// Token: 0x06004564 RID: 17764 RVA: 0x0011A68C File Offset: 0x0011888C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTraceCollection FetchByID(object Id)
		{
			return new SysTraceCollection().Where("ID", Id).Load();
		}

		// Token: 0x06004565 RID: 17765 RVA: 0x0011A6B8 File Offset: 0x001188B8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTraceCollection FetchByQuery(Query qry)
		{
			SysTraceCollection sysTraceCollection = new SysTraceCollection();
			sysTraceCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysTraceCollection;
		}

		// Token: 0x06004566 RID: 17766 RVA: 0x0011A6E0 File Offset: 0x001188E0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysTrace>.Delete(Id) == 1;
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x0011A6FC File Offset: 0x001188FC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysTrace>.Destroy(Id) == 1;
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x0011A718 File Offset: 0x00118918
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long Id, string BranchID)
		{
			Query query = new Query(SysTrace.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("Id", Id).AND("BranchID", BranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x0011A764 File Offset: 0x00118964
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, string UserName, DateTime CreatedDate, string IpAddress, string ComputerName, string AccountName, string DLLName, string SubSystemName, int FunctionID, string FunctionName, string TableName, string Desc, short Lot)
		{
			new SysTrace
			{
				BranchID = BranchID,
				UserName = UserName,
				CreatedDate = CreatedDate,
				IpAddress = IpAddress,
				ComputerName = ComputerName,
				AccountName = AccountName,
				DLLName = DLLName,
				SubSystemName = SubSystemName,
				FunctionID = FunctionID,
				FunctionName = FunctionName,
				TableName = TableName,
				Desc = Desc,
				Lot = Lot
			}.Save(UserName);
		}

		// Token: 0x0600456A RID: 17770 RVA: 0x0011A7F4 File Offset: 0x001189F4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string BranchID, string UserName, DateTime CreatedDate, string IpAddress, string ComputerName, string AccountName, string DLLName, string SubSystemName, int FunctionID, string FunctionName, string TableName, string Desc, short Lot)
		{
			SysTrace sysTrace = new SysTrace();
			sysTrace.MarkOld();
			sysTrace.IsLoaded = true;
			sysTrace.Id = Id;
			sysTrace.BranchID = BranchID;
			sysTrace.UserName = UserName;
			sysTrace.CreatedDate = CreatedDate;
			sysTrace.IpAddress = IpAddress;
			sysTrace.ComputerName = ComputerName;
			sysTrace.AccountName = AccountName;
			sysTrace.DLLName = DLLName;
			sysTrace.SubSystemName = SubSystemName;
			sysTrace.FunctionID = FunctionID;
			sysTrace.FunctionName = FunctionName;
			sysTrace.TableName = TableName;
			sysTrace.Desc = Desc;
			sysTrace.Lot = Lot;
			sysTrace.Save(UserName);
		}

		// Token: 0x04000CEF RID: 3311
		private SysTrace thisSchemaLoad = new SysTrace();

		// Token: 0x04000CF0 RID: 3312
		private string userName = string.Empty;
	}
}
