using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016A RID: 362
	[DataObject]
	public class SysImgAndIconController
	{
		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06002C9F RID: 11423 RVA: 0x000B4D10 File Offset: 0x000B2F10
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

		// Token: 0x06002CA0 RID: 11424 RVA: 0x000B4D80 File Offset: 0x000B2F80
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysImgAndIconCollection FetchAll()
		{
			SysImgAndIconCollection sysImgAndIconCollection = new SysImgAndIconCollection();
			Query query = new Query(SysImgAndIcon.Schema);
			sysImgAndIconCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysImgAndIconCollection;
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x000B4DB4 File Offset: 0x000B2FB4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysImgAndIconCollection FetchByID(object Id)
		{
			return new SysImgAndIconCollection().Where("ID", Id).Load();
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000B4DE0 File Offset: 0x000B2FE0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysImgAndIconCollection FetchByQuery(Query qry)
		{
			SysImgAndIconCollection sysImgAndIconCollection = new SysImgAndIconCollection();
			sysImgAndIconCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysImgAndIconCollection;
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x000B4E08 File Offset: 0x000B3008
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysImgAndIcon>.Delete(Id) == 1;
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x000B4E24 File Offset: 0x000B3024
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysImgAndIcon>.Destroy(Id) == 1;
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x000B4E40 File Offset: 0x000B3040
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SFileName, string SFilePath, byte[] Data)
		{
			new SysImgAndIcon
			{
				SFileName = SFileName,
				SFilePath = SFilePath,
				Data = Data
			}.Save(this.UserName);
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000B4E7C File Offset: 0x000B307C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string SFileName, string SFilePath, byte[] Data)
		{
			SysImgAndIcon sysImgAndIcon = new SysImgAndIcon();
			sysImgAndIcon.MarkOld();
			sysImgAndIcon.IsLoaded = true;
			sysImgAndIcon.Id = Id;
			sysImgAndIcon.SFileName = SFileName;
			sysImgAndIcon.SFilePath = SFilePath;
			sysImgAndIcon.Data = Data;
			sysImgAndIcon.Save(this.UserName);
		}

		// Token: 0x04000835 RID: 2101
		private SysImgAndIcon thisSchemaLoad = new SysImgAndIcon();

		// Token: 0x04000836 RID: 2102
		private string userName = string.Empty;
	}
}
