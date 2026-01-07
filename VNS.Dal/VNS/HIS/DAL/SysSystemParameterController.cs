using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018E RID: 398
	[DataObject]
	public class SysSystemParameterController
	{
		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x000BE928 File Offset: 0x000BCB28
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

		// Token: 0x06002FE4 RID: 12260 RVA: 0x000BE998 File Offset: 0x000BCB98
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysSystemParameterCollection FetchAll()
		{
			SysSystemParameterCollection sysSystemParameterCollection = new SysSystemParameterCollection();
			Query query = new Query(SysSystemParameter.Schema);
			sysSystemParameterCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysSystemParameterCollection;
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000BE9CC File Offset: 0x000BCBCC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSystemParameterCollection FetchByID(object Id)
		{
			return new SysSystemParameterCollection().Where("ID", Id).Load();
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x000BE9F8 File Offset: 0x000BCBF8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSystemParameterCollection FetchByQuery(Query qry)
		{
			SysSystemParameterCollection sysSystemParameterCollection = new SysSystemParameterCollection();
			sysSystemParameterCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysSystemParameterCollection;
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000BEA20 File Offset: 0x000BCC20
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysSystemParameter>.Delete(Id) == 1;
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000BEA3C File Offset: 0x000BCC3C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysSystemParameter>.Destroy(Id) == 1;
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x000BEA58 File Offset: 0x000BCC58
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string FpSBranchID, string SName, string SDataType, string SValue, int IMonth, int IYear, short IStatus, string SDesc)
		{
			new SysSystemParameter
			{
				FpSBranchID = FpSBranchID,
				SName = SName,
				SDataType = SDataType,
				SValue = SValue,
				IMonth = IMonth,
				IYear = IYear,
				IStatus = IStatus,
				SDesc = SDesc
			}.Save(this.UserName);
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x000BEAC0 File Offset: 0x000BCCC0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string FpSBranchID, string SName, string SDataType, string SValue, int IMonth, int IYear, short IStatus, string SDesc)
		{
			SysSystemParameter sysSystemParameter = new SysSystemParameter();
			sysSystemParameter.MarkOld();
			sysSystemParameter.IsLoaded = true;
			sysSystemParameter.Id = Id;
			sysSystemParameter.FpSBranchID = FpSBranchID;
			sysSystemParameter.SName = SName;
			sysSystemParameter.SDataType = SDataType;
			sysSystemParameter.SValue = SValue;
			sysSystemParameter.IMonth = IMonth;
			sysSystemParameter.IYear = IYear;
			sysSystemParameter.IStatus = IStatus;
			sysSystemParameter.SDesc = SDesc;
			sysSystemParameter.Save(this.UserName);
		}

		// Token: 0x040008A0 RID: 2208
		private SysSystemParameter thisSchemaLoad = new SysSystemParameter();

		// Token: 0x040008A1 RID: 2209
		private string userName = string.Empty;
	}
}
