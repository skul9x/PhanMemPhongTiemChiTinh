using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000222 RID: 546
	[DataObject]
	public class SysTieudeController
	{
		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x060044FA RID: 17658 RVA: 0x00119124 File Offset: 0x00117324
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

		// Token: 0x060044FB RID: 17659 RVA: 0x00119194 File Offset: 0x00117394
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysTieudeCollection FetchAll()
		{
			SysTieudeCollection sysTieudeCollection = new SysTieudeCollection();
			Query query = new Query(SysTieude.Schema);
			sysTieudeCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysTieudeCollection;
		}

		// Token: 0x060044FC RID: 17660 RVA: 0x001191C8 File Offset: 0x001173C8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTieudeCollection FetchByID(object MaTieude)
		{
			return new SysTieudeCollection().Where("ma_tieude", MaTieude).Load();
		}

		// Token: 0x060044FD RID: 17661 RVA: 0x001191F4 File Offset: 0x001173F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysTieudeCollection FetchByQuery(Query qry)
		{
			SysTieudeCollection sysTieudeCollection = new SysTieudeCollection();
			sysTieudeCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysTieudeCollection;
		}

		// Token: 0x060044FE RID: 17662 RVA: 0x0011921C File Offset: 0x0011741C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaTieude)
		{
			return ActiveRecord<SysTieude>.Delete(MaTieude) == 1;
		}

		// Token: 0x060044FF RID: 17663 RVA: 0x00119238 File Offset: 0x00117438
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaTieude)
		{
			return ActiveRecord<SysTieude>.Destroy(MaTieude) == 1;
		}

		// Token: 0x06004500 RID: 17664 RVA: 0x00119254 File Offset: 0x00117454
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

		// Token: 0x06004501 RID: 17665 RVA: 0x001192A8 File Offset: 0x001174A8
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

		// Token: 0x04000CDF RID: 3295
		private SysTieude thisSchemaLoad = new SysTieude();

		// Token: 0x04000CE0 RID: 3296
		private string userName = string.Empty;
	}
}
