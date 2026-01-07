using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AD RID: 429
	[DataObject]
	public class QheDichvuMauketquaController
	{
		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x000D76CC File Offset: 0x000D58CC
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

		// Token: 0x0600390B RID: 14603 RVA: 0x000D773C File Offset: 0x000D593C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDichvuMauketquaCollection FetchAll()
		{
			QheDichvuMauketquaCollection qheDichvuMauketquaCollection = new QheDichvuMauketquaCollection();
			Query query = new Query(QheDichvuMauketqua.Schema);
			qheDichvuMauketquaCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDichvuMauketquaCollection;
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x000D7770 File Offset: 0x000D5970
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDichvuMauketquaCollection FetchByID(object IdDichvuChitiet)
		{
			return new QheDichvuMauketquaCollection().Where("id_dichvu_chitiet", IdDichvuChitiet).Load();
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x000D779C File Offset: 0x000D599C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDichvuMauketquaCollection FetchByQuery(Query qry)
		{
			QheDichvuMauketquaCollection qheDichvuMauketquaCollection = new QheDichvuMauketquaCollection();
			qheDichvuMauketquaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDichvuMauketquaCollection;
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x000D77C4 File Offset: 0x000D59C4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvuChitiet)
		{
			return ActiveRecord<QheDichvuMauketqua>.Delete(IdDichvuChitiet) == 1;
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x000D77E0 File Offset: 0x000D59E0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvuChitiet)
		{
			return ActiveRecord<QheDichvuMauketqua>.Destroy(IdDichvuChitiet) == 1;
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x000D77FC File Offset: 0x000D59FC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdDichvuChitiet, string MaMauKQ)
		{
			Query query = new Query(QheDichvuMauketqua.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdDichvuChitiet", IdDichvuChitiet).AND("MaMauKQ", MaMauKQ);
			query.Execute();
			return true;
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x000D7848 File Offset: 0x000D5A48
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdDichvuChitiet, string MaMauKQ, byte MacDinh)
		{
			new QheDichvuMauketqua
			{
				IdDichvuChitiet = IdDichvuChitiet,
				MaMauKQ = MaMauKQ,
				MacDinh = MacDinh
			}.Save(this.UserName);
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x000D7884 File Offset: 0x000D5A84
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdDichvuChitiet, string MaMauKQ, byte MacDinh)
		{
			QheDichvuMauketqua qheDichvuMauketqua = new QheDichvuMauketqua();
			qheDichvuMauketqua.MarkOld();
			qheDichvuMauketqua.IsLoaded = true;
			qheDichvuMauketqua.IdDichvuChitiet = IdDichvuChitiet;
			qheDichvuMauketqua.MaMauKQ = MaMauKQ;
			qheDichvuMauketqua.MacDinh = MacDinh;
			qheDichvuMauketqua.Save(this.UserName);
		}

		// Token: 0x04000BCD RID: 3021
		private QheDichvuMauketqua thisSchemaLoad = new QheDichvuMauketqua();

		// Token: 0x04000BCE RID: 3022
		private string userName = string.Empty;
	}
}
