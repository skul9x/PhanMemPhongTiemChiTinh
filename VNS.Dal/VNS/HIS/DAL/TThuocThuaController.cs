using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FE RID: 510
	[DataObject]
	public class TThuocThuaController
	{
		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06003C45 RID: 15429 RVA: 0x000E8F54 File Offset: 0x000E7154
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

		// Token: 0x06003C46 RID: 15430 RVA: 0x000E8FC4 File Offset: 0x000E71C4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThuocThuaCollection FetchAll()
		{
			TThuocThuaCollection tthuocThuaCollection = new TThuocThuaCollection();
			Query query = new Query(TThuocThua.Schema);
			tthuocThuaCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthuocThuaCollection;
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x000E8FF8 File Offset: 0x000E71F8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocThuaCollection FetchByID(object IdKho)
		{
			return new TThuocThuaCollection().Where("id_kho", IdKho).Load();
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x000E9024 File Offset: 0x000E7224
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocThuaCollection FetchByQuery(Query qry)
		{
			TThuocThuaCollection tthuocThuaCollection = new TThuocThuaCollection();
			tthuocThuaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthuocThuaCollection;
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x000E904C File Offset: 0x000E724C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKho)
		{
			return ActiveRecord<TThuocThua>.Delete(IdKho) == 1;
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x000E9068 File Offset: 0x000E7268
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKho)
		{
			return ActiveRecord<TThuocThua>.Destroy(IdKho) == 1;
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x000E9084 File Offset: 0x000E7284
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdKho, int IdThuoc, long IdDonthuoc, long IdChitietDonthuoc)
		{
			Query query = new Query(TThuocThua.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdKho", IdKho).AND("IdThuoc", IdThuoc).AND("IdDonthuoc", IdDonthuoc).AND("IdChitietDonthuoc", IdChitietDonthuoc);
			query.Execute();
			return true;
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x000E90F4 File Offset: 0x000E72F4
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

		// Token: 0x06003C4D RID: 15437 RVA: 0x000E9140 File Offset: 0x000E7340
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

		// Token: 0x04000AAB RID: 2731
		private TThuocThua thisSchemaLoad = new TThuocThua();

		// Token: 0x04000AAC RID: 2732
		private string userName = string.Empty;
	}
}
