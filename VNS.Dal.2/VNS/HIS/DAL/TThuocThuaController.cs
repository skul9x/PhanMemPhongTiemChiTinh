using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000296 RID: 662
	[DataObject]
	public class TThuocThuaController
	{
		// Token: 0x17001BA1 RID: 7073
		// (get) Token: 0x060051A5 RID: 20901 RVA: 0x001441B0 File Offset: 0x001423B0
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

		// Token: 0x060051A6 RID: 20902 RVA: 0x00144220 File Offset: 0x00142420
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThuocThuaCollection FetchAll()
		{
			TThuocThuaCollection tthuocThuaCollection = new TThuocThuaCollection();
			Query query = new Query(TThuocThua.Schema);
			tthuocThuaCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthuocThuaCollection;
		}

		// Token: 0x060051A7 RID: 20903 RVA: 0x00144254 File Offset: 0x00142454
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocThuaCollection FetchByID(object IdKho)
		{
			return new TThuocThuaCollection().Where("id_kho", IdKho).Load();
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x00144280 File Offset: 0x00142480
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocThuaCollection FetchByQuery(Query qry)
		{
			TThuocThuaCollection tthuocThuaCollection = new TThuocThuaCollection();
			tthuocThuaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthuocThuaCollection;
		}

		// Token: 0x060051A9 RID: 20905 RVA: 0x001442A8 File Offset: 0x001424A8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKho)
		{
			return ActiveRecord<TThuocThua>.Delete(IdKho) == 1;
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x001442C4 File Offset: 0x001424C4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKho)
		{
			return ActiveRecord<TThuocThua>.Destroy(IdKho) == 1;
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x001442E0 File Offset: 0x001424E0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdKho, int IdThuoc, long IdDonthuoc, long IdChitietDonthuoc)
		{
			Query query = new Query(TThuocThua.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdKho", IdKho).AND("IdThuoc", IdThuoc).AND("IdDonthuoc", IdDonthuoc).AND("IdChitietDonthuoc", IdChitietDonthuoc);
			query.Execute();
			return true;
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x00144350 File Offset: 0x00142550
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdKho, int IdThuoc, long IdDonthuoc, long IdChitietDonthuoc, int SoluongThua)
		{
			new TThuocThua
			{
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				IdDonthuoc = IdDonthuoc,
				IdChitietDonthuoc = IdChitietDonthuoc,
				SoluongThua = SoluongThua
			}.Save(this.UserName);
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x0014439C File Offset: 0x0014259C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdKho, int IdThuoc, long IdDonthuoc, long IdChitietDonthuoc, int SoluongThua)
		{
			TThuocThua tthuocThua = new TThuocThua();
			tthuocThua.MarkOld();
			tthuocThua.IsLoaded = true;
			tthuocThua.IdKho = IdKho;
			tthuocThua.IdThuoc = IdThuoc;
			tthuocThua.IdDonthuoc = IdDonthuoc;
			tthuocThua.IdChitietDonthuoc = IdChitietDonthuoc;
			tthuocThua.SoluongThua = SoluongThua;
			tthuocThua.Save(this.UserName);
		}

		// Token: 0x04000EEF RID: 3823
		private TThuocThua thisSchemaLoad = new TThuocThua();

		// Token: 0x04000EF0 RID: 3824
		private string userName = string.Empty;
	}
}
