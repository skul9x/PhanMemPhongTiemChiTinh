using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006D RID: 109
	[DataObject]
	public class DynamicFieldController
	{
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x00023F98 File Offset: 0x00022198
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

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00024008 File Offset: 0x00022208
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DynamicFieldCollection FetchAll()
		{
			DynamicFieldCollection dynamicFieldCollection = new DynamicFieldCollection();
			Query query = new Query(DynamicField.Schema);
			dynamicFieldCollection.LoadAndCloseReader(query.ExecuteReader());
			return dynamicFieldCollection;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0002403C File Offset: 0x0002223C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldCollection FetchByID(object Id)
		{
			return new DynamicFieldCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00024068 File Offset: 0x00022268
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldCollection FetchByQuery(Query qry)
		{
			DynamicFieldCollection dynamicFieldCollection = new DynamicFieldCollection();
			dynamicFieldCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dynamicFieldCollection;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00024090 File Offset: 0x00022290
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DynamicField>.Delete(Id) == 1;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000240AC File Offset: 0x000222AC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DynamicField>.Destroy(Id) == 1;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000240C8 File Offset: 0x000222C8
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

		// Token: 0x06000AAC RID: 2732 RVA: 0x00024138 File Offset: 0x00022338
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

		// Token: 0x04000225 RID: 549
		private DynamicField thisSchemaLoad = new DynamicField();

		// Token: 0x04000226 RID: 550
		private string userName = string.Empty;
	}
}
