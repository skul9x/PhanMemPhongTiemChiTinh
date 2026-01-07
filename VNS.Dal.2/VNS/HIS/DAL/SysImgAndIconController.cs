using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F6 RID: 502
	[DataObject]
	public class SysImgAndIconController
	{
		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x0600410E RID: 16654 RVA: 0x0010D818 File Offset: 0x0010BA18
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

		// Token: 0x0600410F RID: 16655 RVA: 0x0010D888 File Offset: 0x0010BA88
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysImgAndIconCollection FetchAll()
		{
			SysImgAndIconCollection sysImgAndIconCollection = new SysImgAndIconCollection();
			Query query = new Query(SysImgAndIcon.Schema);
			sysImgAndIconCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysImgAndIconCollection;
		}

		// Token: 0x06004110 RID: 16656 RVA: 0x0010D8BC File Offset: 0x0010BABC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysImgAndIconCollection FetchByID(object Id)
		{
			return new SysImgAndIconCollection().Where("ID", Id).Load();
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x0010D8E8 File Offset: 0x0010BAE8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysImgAndIconCollection FetchByQuery(Query qry)
		{
			SysImgAndIconCollection sysImgAndIconCollection = new SysImgAndIconCollection();
			sysImgAndIconCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysImgAndIconCollection;
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x0010D910 File Offset: 0x0010BB10
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysImgAndIcon>.Delete(Id) == 1;
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x0010D92C File Offset: 0x0010BB2C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysImgAndIcon>.Destroy(Id) == 1;
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x0010D948 File Offset: 0x0010BB48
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

		// Token: 0x06004115 RID: 16661 RVA: 0x0010D984 File Offset: 0x0010BB84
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

		// Token: 0x04000C62 RID: 3170
		private SysImgAndIcon thisSchemaLoad = new SysImgAndIcon();

		// Token: 0x04000C63 RID: 3171
		private string userName = string.Empty;
	}
}
