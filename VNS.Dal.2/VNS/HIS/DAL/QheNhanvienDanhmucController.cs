using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C1 RID: 449
	[DataObject]
	public class QheNhanvienDanhmucController
	{
		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x06003AEF RID: 15087 RVA: 0x000DD488 File Offset: 0x000DB688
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

		// Token: 0x06003AF0 RID: 15088 RVA: 0x000DD4F8 File Offset: 0x000DB6F8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhanvienDanhmucCollection FetchAll()
		{
			QheNhanvienDanhmucCollection qheNhanvienDanhmucCollection = new QheNhanvienDanhmucCollection();
			Query query = new Query(QheNhanvienDanhmuc.Schema);
			qheNhanvienDanhmucCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhanvienDanhmucCollection;
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x000DD52C File Offset: 0x000DB72C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienDanhmucCollection FetchByID(object IdNhanvien)
		{
			return new QheNhanvienDanhmucCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x06003AF2 RID: 15090 RVA: 0x000DD558 File Offset: 0x000DB758
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienDanhmucCollection FetchByQuery(Query qry)
		{
			QheNhanvienDanhmucCollection qheNhanvienDanhmucCollection = new QheNhanvienDanhmucCollection();
			qheNhanvienDanhmucCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhanvienDanhmucCollection;
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x000DD580 File Offset: 0x000DB780
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienDanhmuc>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x000DD59C File Offset: 0x000DB79C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienDanhmuc>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x000DD5B8 File Offset: 0x000DB7B8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdNhanvien, string IdDichvu, byte Loai)
		{
			Query query = new Query(QheNhanvienDanhmuc.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdNhanvien", IdNhanvien).AND("IdDichvu", IdDichvu).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x000DD614 File Offset: 0x000DB814
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhanvien, string IdDichvu, byte Loai)
		{
			new QheNhanvienDanhmuc
			{
				IdNhanvien = IdNhanvien,
				IdDichvu = IdDichvu,
				Loai = Loai
			}.Save(this.UserName);
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x000DD650 File Offset: 0x000DB850
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdNhanvien, string IdDichvu, byte Loai)
		{
			QheNhanvienDanhmuc qheNhanvienDanhmuc = new QheNhanvienDanhmuc();
			qheNhanvienDanhmuc.MarkOld();
			qheNhanvienDanhmuc.IsLoaded = true;
			qheNhanvienDanhmuc.IdNhanvien = IdNhanvien;
			qheNhanvienDanhmuc.IdDichvu = IdDichvu;
			qheNhanvienDanhmuc.Loai = Loai;
			qheNhanvienDanhmuc.Save(this.UserName);
		}

		// Token: 0x04000C0F RID: 3087
		private QheNhanvienDanhmuc thisSchemaLoad = new QheNhanvienDanhmuc();

		// Token: 0x04000C10 RID: 3088
		private string userName = string.Empty;
	}
}
