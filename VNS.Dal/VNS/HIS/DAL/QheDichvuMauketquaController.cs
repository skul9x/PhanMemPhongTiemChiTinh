using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000125 RID: 293
	[DataObject]
	public class QheDichvuMauketquaController
	{
		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x0600257C RID: 9596 RVA: 0x0008C810 File Offset: 0x0008AA10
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

		// Token: 0x0600257D RID: 9597 RVA: 0x0008C880 File Offset: 0x0008AA80
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDichvuMauketquaCollection FetchAll()
		{
			QheDichvuMauketquaCollection qheDichvuMauketquaCollection = new QheDichvuMauketquaCollection();
			Query query = new Query(QheDichvuMauketqua.Schema);
			qheDichvuMauketquaCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDichvuMauketquaCollection;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x0008C8B4 File Offset: 0x0008AAB4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDichvuMauketquaCollection FetchByID(object IdDichvuChitiet)
		{
			return new QheDichvuMauketquaCollection().Where("id_dichvu_chitiet", IdDichvuChitiet).Load();
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x0008C8E0 File Offset: 0x0008AAE0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDichvuMauketquaCollection FetchByQuery(Query qry)
		{
			QheDichvuMauketquaCollection qheDichvuMauketquaCollection = new QheDichvuMauketquaCollection();
			qheDichvuMauketquaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDichvuMauketquaCollection;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x0008C908 File Offset: 0x0008AB08
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvuChitiet)
		{
			return ActiveRecord<QheDichvuMauketqua>.Delete(IdDichvuChitiet) == 1;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x0008C924 File Offset: 0x0008AB24
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvuChitiet)
		{
			return ActiveRecord<QheDichvuMauketqua>.Destroy(IdDichvuChitiet) == 1;
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x0008C940 File Offset: 0x0008AB40
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdDichvuChitiet, string MaMauKQ)
		{
			Query query = new Query(QheDichvuMauketqua.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdDichvuChitiet", IdDichvuChitiet).AND("MaMauKQ", MaMauKQ);
			query.Execute();
			return true;
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x0008C98C File Offset: 0x0008AB8C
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

		// Token: 0x06002584 RID: 9604 RVA: 0x0008C9C8 File Offset: 0x0008ABC8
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

		// Token: 0x040007AB RID: 1963
		private QheDichvuMauketqua thisSchemaLoad = new QheDichvuMauketqua();

		// Token: 0x040007AC RID: 1964
		private string userName = string.Empty;
	}
}
