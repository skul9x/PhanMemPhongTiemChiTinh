using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E2 RID: 482
	[DataObject]
	public class SysFunctionController
	{
		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x001099B0 File Offset: 0x00107BB0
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

		// Token: 0x06003F88 RID: 16264 RVA: 0x00109A20 File Offset: 0x00107C20
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysFunctionCollection FetchAll()
		{
			SysFunctionCollection sysFunctionCollection = new SysFunctionCollection();
			Query query = new Query(SysFunction.Schema);
			sysFunctionCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysFunctionCollection;
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x00109A54 File Offset: 0x00107C54
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysFunctionCollection FetchByID(object PkIid)
		{
			return new SysFunctionCollection().Where("PK_iID", PkIid).Load();
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x00109A80 File Offset: 0x00107C80
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysFunctionCollection FetchByQuery(Query qry)
		{
			SysFunctionCollection sysFunctionCollection = new SysFunctionCollection();
			sysFunctionCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysFunctionCollection;
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x00109AA8 File Offset: 0x00107CA8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkIid)
		{
			return ActiveRecord<SysFunction>.Delete(PkIid) == 1;
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x00109AC4 File Offset: 0x00107CC4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkIid)
		{
			return ActiveRecord<SysFunction>.Destroy(PkIid) == 1;
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x00109AE0 File Offset: 0x00107CE0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long PkIid, string FpSBranchID)
		{
			Query query = new Query(SysFunction.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("PkIid", PkIid).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x00109B2C File Offset: 0x00107D2C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string FpSBranchID, string SFunctionName, string SDLLname, string SFormName, string SAssemblyName, bool? BEnable, string SDesc)
		{
			new SysFunction
			{
				FpSBranchID = FpSBranchID,
				SFunctionName = SFunctionName,
				SDLLname = SDLLname,
				SFormName = SFormName,
				SAssemblyName = SAssemblyName,
				BEnable = BEnable,
				SDesc = SDesc
			}.Save(this.UserName);
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x00109B8C File Offset: 0x00107D8C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long PkIid, string FpSBranchID, string SFunctionName, string SDLLname, string SFormName, string SAssemblyName, bool? BEnable, string SDesc)
		{
			SysFunction sysFunction = new SysFunction();
			sysFunction.MarkOld();
			sysFunction.IsLoaded = true;
			sysFunction.PkIid = PkIid;
			sysFunction.FpSBranchID = FpSBranchID;
			sysFunction.SFunctionName = SFunctionName;
			sysFunction.SDLLname = SDLLname;
			sysFunction.SFormName = SFormName;
			sysFunction.SAssemblyName = SAssemblyName;
			sysFunction.BEnable = BEnable;
			sysFunction.SDesc = SDesc;
			sysFunction.Save(this.UserName);
		}

		// Token: 0x04000C40 RID: 3136
		private SysFunction thisSchemaLoad = new SysFunction();

		// Token: 0x04000C41 RID: 3137
		private string userName = string.Empty;
	}
}
