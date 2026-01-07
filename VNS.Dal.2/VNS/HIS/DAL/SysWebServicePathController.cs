using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200023A RID: 570
	[DataObject]
	public class SysWebServicePathController
	{
		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x0600470C RID: 18188 RVA: 0x0011F07C File Offset: 0x0011D27C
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

		// Token: 0x0600470D RID: 18189 RVA: 0x0011F0EC File Offset: 0x0011D2EC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysWebServicePathCollection FetchAll()
		{
			SysWebServicePathCollection sysWebServicePathCollection = new SysWebServicePathCollection();
			Query query = new Query(SysWebServicePath.Schema);
			sysWebServicePathCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysWebServicePathCollection;
		}

		// Token: 0x0600470E RID: 18190 RVA: 0x0011F120 File Offset: 0x0011D320
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysWebServicePathCollection FetchByID(object WebPathCode)
		{
			return new SysWebServicePathCollection().Where("WebPath_Code", WebPathCode).Load();
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x0011F14C File Offset: 0x0011D34C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysWebServicePathCollection FetchByQuery(Query qry)
		{
			SysWebServicePathCollection sysWebServicePathCollection = new SysWebServicePathCollection();
			sysWebServicePathCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysWebServicePathCollection;
		}

		// Token: 0x06004710 RID: 18192 RVA: 0x0011F174 File Offset: 0x0011D374
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object WebPathCode)
		{
			return ActiveRecord<SysWebServicePath>.Delete(WebPathCode) == 1;
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x0011F190 File Offset: 0x0011D390
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object WebPathCode)
		{
			return ActiveRecord<SysWebServicePath>.Destroy(WebPathCode) == 1;
		}

		// Token: 0x06004712 RID: 18194 RVA: 0x0011F1AC File Offset: 0x0011D3AC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string WebPathCode, string MaCoSo)
		{
			Query query = new Query(SysWebServicePath.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("WebPathCode", WebPathCode).AND("MaCoSo", MaCoSo);
			query.Execute();
			return true;
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x0011F1F4 File Offset: 0x0011D3F4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string WebPathCode, string MaCoSo, string WebPathName)
		{
			new SysWebServicePath
			{
				WebPathCode = WebPathCode,
				MaCoSo = MaCoSo,
				WebPathName = WebPathName
			}.Save(this.UserName);
		}

		// Token: 0x06004714 RID: 18196 RVA: 0x0011F230 File Offset: 0x0011D430
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string WebPathCode, string MaCoSo, string WebPathName)
		{
			SysWebServicePath sysWebServicePath = new SysWebServicePath();
			sysWebServicePath.MarkOld();
			sysWebServicePath.IsLoaded = true;
			sysWebServicePath.WebPathCode = WebPathCode;
			sysWebServicePath.MaCoSo = MaCoSo;
			sysWebServicePath.WebPathName = WebPathName;
			sysWebServicePath.Save(this.UserName);
		}

		// Token: 0x04000D1D RID: 3357
		private SysWebServicePath thisSchemaLoad = new SysWebServicePath();

		// Token: 0x04000D1E RID: 3358
		private string userName = string.Empty;
	}
}
