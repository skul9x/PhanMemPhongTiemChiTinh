using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000085 RID: 133
	[DataObject]
	public class DynamicFieldController
	{
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0002C130 File Offset: 0x0002A330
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

		// Token: 0x06000D3A RID: 3386 RVA: 0x0002C1A0 File Offset: 0x0002A3A0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DynamicFieldCollection FetchAll()
		{
			DynamicFieldCollection dynamicFieldCollection = new DynamicFieldCollection();
			Query query = new Query(DynamicField.Schema);
			dynamicFieldCollection.LoadAndCloseReader(query.ExecuteReader());
			return dynamicFieldCollection;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0002C1D4 File Offset: 0x0002A3D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldCollection FetchByID(object Id)
		{
			return new DynamicFieldCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0002C200 File Offset: 0x0002A400
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldCollection FetchByQuery(Query qry)
		{
			DynamicFieldCollection dynamicFieldCollection = new DynamicFieldCollection();
			dynamicFieldCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dynamicFieldCollection;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0002C228 File Offset: 0x0002A428
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DynamicField>.Delete(Id) == 1;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0002C244 File Offset: 0x0002A444
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DynamicField>.Destroy(Id) == 1;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0002C260 File Offset: 0x0002A460
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string Ma, string Mota, short? Stt, int? IdDichvuchitiet, string Bodypart, string Viewposition, byte? Rtxt, byte? TopLabel, string MaDoc)
		{
			new DynamicField
			{
				Ma = Ma,
				Mota = Mota,
				Stt = Stt,
				IdDichvuchitiet = IdDichvuchitiet,
				Bodypart = Bodypart,
				Viewposition = Viewposition,
				Rtxt = Rtxt,
				TopLabel = TopLabel,
				MaDoc = MaDoc
			}.Save(this.UserName);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0002C2D0 File Offset: 0x0002A4D0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string Ma, string Mota, short? Stt, int? IdDichvuchitiet, string Bodypart, string Viewposition, byte? Rtxt, byte? TopLabel, string MaDoc)
		{
			DynamicField dynamicField = new DynamicField();
			dynamicField.MarkOld();
			dynamicField.IsLoaded = true;
			dynamicField.Id = Id;
			dynamicField.Ma = Ma;
			dynamicField.Mota = Mota;
			dynamicField.Stt = Stt;
			dynamicField.IdDichvuchitiet = IdDichvuchitiet;
			dynamicField.Bodypart = Bodypart;
			dynamicField.Viewposition = Viewposition;
			dynamicField.Rtxt = Rtxt;
			dynamicField.TopLabel = TopLabel;
			dynamicField.MaDoc = MaDoc;
			dynamicField.Save(this.UserName);
		}

		// Token: 0x040002B5 RID: 693
		private DynamicField thisSchemaLoad = new DynamicField();

		// Token: 0x040002B6 RID: 694
		private string userName = string.Empty;
	}
}
