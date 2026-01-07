using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A5 RID: 421
	[DataObject]
	public class QheCamchidinhChungphieuController
	{
		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06003878 RID: 14456 RVA: 0x000D615C File Offset: 0x000D435C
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

		// Token: 0x06003879 RID: 14457 RVA: 0x000D61CC File Offset: 0x000D43CC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheCamchidinhChungphieuCollection FetchAll()
		{
			QheCamchidinhChungphieuCollection qheCamchidinhChungphieuCollection = new QheCamchidinhChungphieuCollection();
			Query query = new Query(QheCamchidinhChungphieu.Schema);
			qheCamchidinhChungphieuCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheCamchidinhChungphieuCollection;
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x000D6200 File Offset: 0x000D4400
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheCamchidinhChungphieuCollection FetchByID(object IdDichvu)
		{
			return new QheCamchidinhChungphieuCollection().Where("id_dichvu", IdDichvu).Load();
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x000D622C File Offset: 0x000D442C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheCamchidinhChungphieuCollection FetchByQuery(Query qry)
		{
			QheCamchidinhChungphieuCollection qheCamchidinhChungphieuCollection = new QheCamchidinhChungphieuCollection();
			qheCamchidinhChungphieuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheCamchidinhChungphieuCollection;
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x000D6254 File Offset: 0x000D4454
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvu)
		{
			return ActiveRecord<QheCamchidinhChungphieu>.Delete(IdDichvu) == 1;
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000D6270 File Offset: 0x000D4470
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvu)
		{
			return ActiveRecord<QheCamchidinhChungphieu>.Destroy(IdDichvu) == 1;
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000D628C File Offset: 0x000D448C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdDichvu, int IdDichvuCamchidinhchung, byte Loai)
		{
			Query query = new Query(QheCamchidinhChungphieu.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdDichvu", IdDichvu).AND("IdDichvuCamchidinhchung", IdDichvuCamchidinhchung).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000D62EC File Offset: 0x000D44EC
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

		// Token: 0x06003880 RID: 14464 RVA: 0x000D6328 File Offset: 0x000D4528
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

		// Token: 0x04000BC3 RID: 3011
		private QheCamchidinhChungphieu thisSchemaLoad = new QheCamchidinhChungphieu();

		// Token: 0x04000BC4 RID: 3012
		private string userName = string.Empty;
	}
}
