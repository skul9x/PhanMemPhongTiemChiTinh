using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000152 RID: 338
	[DataObject]
	public class SysConfigRadioController
	{
		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06002ACD RID: 10957 RVA: 0x000B0394 File Offset: 0x000AE594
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

		// Token: 0x06002ACE RID: 10958 RVA: 0x000B0404 File Offset: 0x000AE604
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysConfigRadioCollection FetchAll()
		{
			SysConfigRadioCollection sysConfigRadioCollection = new SysConfigRadioCollection();
			Query query = new Query(SysConfigRadio.Schema);
			sysConfigRadioCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysConfigRadioCollection;
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000B0438 File Offset: 0x000AE638
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysConfigRadioCollection FetchByID(object SysId)
		{
			return new SysConfigRadioCollection().Where("Sys_ID", SysId).Load();
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000B0464 File Offset: 0x000AE664
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysConfigRadioCollection FetchByQuery(Query qry)
		{
			SysConfigRadioCollection sysConfigRadioCollection = new SysConfigRadioCollection();
			sysConfigRadioCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysConfigRadioCollection;
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000B048C File Offset: 0x000AE68C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SysId)
		{
			return ActiveRecord<SysConfigRadio>.Delete(SysId) == 1;
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000B04A8 File Offset: 0x000AE6A8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SysId)
		{
			return ActiveRecord<SysConfigRadio>.Destroy(SysId) == 1;
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000B04C4 File Offset: 0x000AE6C4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string UserName, string PassWord, string Domain, string PathUNC)
		{
			new SysConfigRadio
			{
				UserName = UserName,
				PassWord = PassWord,
				Domain = Domain,
				PathUNC = PathUNC
			}.Save(UserName);
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000B0504 File Offset: 0x000AE704
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int SysId, string UserName, string PassWord, string Domain, string PathUNC)
		{
			SysConfigRadio sysConfigRadio = new SysConfigRadio();
			sysConfigRadio.MarkOld();
			sysConfigRadio.IsLoaded = true;
			sysConfigRadio.SysId = SysId;
			sysConfigRadio.UserName = UserName;
			sysConfigRadio.PassWord = PassWord;
			sysConfigRadio.Domain = Domain;
			sysConfigRadio.PathUNC = PathUNC;
			sysConfigRadio.Save(UserName);
		}

		// Token: 0x0400080D RID: 2061
		private SysConfigRadio thisSchemaLoad = new SysConfigRadio();

		// Token: 0x0400080E RID: 2062
		private string userName = string.Empty;
	}
}
