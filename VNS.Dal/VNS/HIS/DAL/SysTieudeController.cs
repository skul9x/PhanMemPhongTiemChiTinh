using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000192 RID: 402
	[DataObject]
	public class SysTieudeController
	{
		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x000BF6BC File Offset: 0x000BD8BC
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

		// Token: 0x06003035 RID: 12341 RVA: 0x000BF72C File Offset: 0x000BD92C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysTieudeCollection FetchAll()
		{
			SysTieudeCollection sysTieudeCollection = new SysTieudeCollection();
			Query query = new Query(SysTieude.Schema);
			sysTieudeCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysTieudeCollection;
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x000BF760 File Offset: 0x000BD960
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTieudeCollection FetchByID(object MaTieude)
		{
			return new SysTieudeCollection().Where("ma_tieude", MaTieude).Load();
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x000BF78C File Offset: 0x000BD98C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTieudeCollection FetchByQuery(Query qry)
		{
			SysTieudeCollection sysTieudeCollection = new SysTieudeCollection();
			sysTieudeCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysTieudeCollection;
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x000BF7B4 File Offset: 0x000BD9B4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaTieude)
		{
			return ActiveRecord<SysTieude>.Delete(MaTieude) == 1;
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x000BF7D0 File Offset: 0x000BD9D0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaTieude)
		{
			return ActiveRecord<SysTieude>.Destroy(MaTieude) == 1;
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x000BF7EC File Offset: 0x000BD9EC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaTieude, string NoiDung, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new SysTieude
			{
				MaTieude = MaTieude,
				NoiDung = NoiDung,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600303B RID: 12347 RVA: 0x000BF840 File Offset: 0x000BDA40
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaTieude, string NoiDung, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			SysTieude sysTieude = new SysTieude();
			sysTieude.MarkOld();
			sysTieude.IsLoaded = true;
			sysTieude.MaTieude = MaTieude;
			sysTieude.NoiDung = NoiDung;
			sysTieude.NguoiTao = NguoiTao;
			sysTieude.NgayTao = NgayTao;
			sysTieude.NguoiSua = NguoiSua;
			sysTieude.NgaySua = NgaySua;
			sysTieude.Save(this.UserName);
		}

		// Token: 0x040008A8 RID: 2216
		private SysTieude thisSchemaLoad = new SysTieude();

		// Token: 0x040008A9 RID: 2217
		private string userName = string.Empty;
	}
}
