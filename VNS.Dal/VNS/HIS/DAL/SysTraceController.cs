using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000196 RID: 406
	[DataObject]
	public class SysTraceController
	{
		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x0600309C RID: 12444 RVA: 0x000C0B80 File Offset: 0x000BED80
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

		// Token: 0x0600309D RID: 12445 RVA: 0x000C0BF0 File Offset: 0x000BEDF0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysTraceCollection FetchAll()
		{
			SysTraceCollection sysTraceCollection = new SysTraceCollection();
			Query query = new Query(SysTrace.Schema);
			sysTraceCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysTraceCollection;
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000C0C24 File Offset: 0x000BEE24
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTraceCollection FetchByID(object Id)
		{
			return new SysTraceCollection().Where("ID", Id).Load();
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000C0C50 File Offset: 0x000BEE50
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTraceCollection FetchByQuery(Query qry)
		{
			SysTraceCollection sysTraceCollection = new SysTraceCollection();
			sysTraceCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysTraceCollection;
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000C0C78 File Offset: 0x000BEE78
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysTrace>.Delete(Id) == 1;
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000C0C94 File Offset: 0x000BEE94
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysTrace>.Destroy(Id) == 1;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000C0CB0 File Offset: 0x000BEEB0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long Id, string BranchID)
		{
			Query query = new Query(SysTrace.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("Id", Id).AND("BranchID", BranchID);
			query.Execute();
			return true;
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000C0CFC File Offset: 0x000BEEFC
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

		// Token: 0x060030A4 RID: 12452 RVA: 0x000C0D8C File Offset: 0x000BEF8C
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

		// Token: 0x040008B8 RID: 2232
		private SysTrace thisSchemaLoad = new SysTrace();

		// Token: 0x040008B9 RID: 2233
		private string userName = string.Empty;
	}
}
