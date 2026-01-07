using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011D RID: 285
	[DataObject]
	public class QheCamchidinhChungphieuController
	{
		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x0008B2A0 File Offset: 0x000894A0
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

		// Token: 0x060024EB RID: 9451 RVA: 0x0008B310 File Offset: 0x00089510
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheCamchidinhChungphieuCollection FetchAll()
		{
			QheCamchidinhChungphieuCollection qheCamchidinhChungphieuCollection = new QheCamchidinhChungphieuCollection();
			Query query = new Query(QheCamchidinhChungphieu.Schema);
			qheCamchidinhChungphieuCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheCamchidinhChungphieuCollection;
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x0008B344 File Offset: 0x00089544
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheCamchidinhChungphieuCollection FetchByID(object IdDichvu)
		{
			return new QheCamchidinhChungphieuCollection().Where("id_dichvu", IdDichvu).Load();
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0008B370 File Offset: 0x00089570
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheCamchidinhChungphieuCollection FetchByQuery(Query qry)
		{
			QheCamchidinhChungphieuCollection qheCamchidinhChungphieuCollection = new QheCamchidinhChungphieuCollection();
			qheCamchidinhChungphieuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheCamchidinhChungphieuCollection;
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x0008B398 File Offset: 0x00089598
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvu)
		{
			return ActiveRecord<QheCamchidinhChungphieu>.Delete(IdDichvu) == 1;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0008B3B4 File Offset: 0x000895B4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvu)
		{
			return ActiveRecord<QheCamchidinhChungphieu>.Destroy(IdDichvu) == 1;
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x0008B3D0 File Offset: 0x000895D0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdDichvu, int IdDichvuCamchidinhchung, byte Loai)
		{
			Query query = new Query(QheCamchidinhChungphieu.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdDichvu", IdDichvu).AND("IdDichvuCamchidinhchung", IdDichvuCamchidinhchung).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0008B430 File Offset: 0x00089630
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdDichvu, int IdDichvuCamchidinhchung, byte Loai)
		{
			new QheCamchidinhChungphieu
			{
				IdDichvu = IdDichvu,
				IdDichvuCamchidinhchung = IdDichvuCamchidinhchung,
				Loai = Loai
			}.Save(this.UserName);
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x0008B46C File Offset: 0x0008966C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdDichvu, int IdDichvuCamchidinhchung, byte Loai)
		{
			QheCamchidinhChungphieu qheCamchidinhChungphieu = new QheCamchidinhChungphieu();
			qheCamchidinhChungphieu.MarkOld();
			qheCamchidinhChungphieu.IsLoaded = true;
			qheCamchidinhChungphieu.IdDichvu = IdDichvu;
			qheCamchidinhChungphieu.IdDichvuCamchidinhchung = IdDichvuCamchidinhchung;
			qheCamchidinhChungphieu.Loai = Loai;
			qheCamchidinhChungphieu.Save(this.UserName);
		}

		// Token: 0x040007A1 RID: 1953
		private QheCamchidinhChungphieu thisSchemaLoad = new QheCamchidinhChungphieu();

		// Token: 0x040007A2 RID: 1954
		private string userName = string.Empty;
	}
}
