using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000010 RID: 16
	[DataObject]
	public class DmucBenhanController
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00005FF4 File Offset: 0x000041F4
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

		// Token: 0x06000176 RID: 374 RVA: 0x00006064 File Offset: 0x00004264
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBenhanCollection FetchAll()
		{
			DmucBenhanCollection dmucBenhanCollection = new DmucBenhanCollection();
			Query query = new Query(DmucBenhan.Schema);
			dmucBenhanCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBenhanCollection;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006098 File Offset: 0x00004298
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhanCollection FetchByID(object Id)
		{
			return new DmucBenhanCollection().Where("id", Id).Load();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000060C4 File Offset: 0x000042C4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhanCollection FetchByQuery(Query qry)
		{
			DmucBenhanCollection dmucBenhanCollection = new DmucBenhanCollection();
			dmucBenhanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBenhanCollection;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000060EC File Offset: 0x000042EC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucBenhan>.Delete(Id) == 1;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006108 File Offset: 0x00004308
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucBenhan>.Destroy(Id) == 1;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006124 File Offset: 0x00004324
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string NhomBa, string MaBenhan, string TenBenhan, short? IdGioitinh, short? SttHienthi, byte? Trangthai, string NgayTao)
		{
			new DmucBenhan
			{
				NhomBa = NhomBa,
				MaBenhan = MaBenhan,
				TenBenhan = TenBenhan,
				IdGioitinh = IdGioitinh,
				SttHienthi = SttHienthi,
				Trangthai = Trangthai,
				NgayTao = NgayTao
			}.Save(this.UserName);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006184 File Offset: 0x00004384
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short Id, string NhomBa, string MaBenhan, string TenBenhan, short? IdGioitinh, short? SttHienthi, byte? Trangthai, string NgayTao)
		{
			DmucBenhan dmucBenhan = new DmucBenhan();
			dmucBenhan.MarkOld();
			dmucBenhan.IsLoaded = true;
			dmucBenhan.Id = Id;
			dmucBenhan.NhomBa = NhomBa;
			dmucBenhan.MaBenhan = MaBenhan;
			dmucBenhan.TenBenhan = TenBenhan;
			dmucBenhan.IdGioitinh = IdGioitinh;
			dmucBenhan.SttHienthi = SttHienthi;
			dmucBenhan.Trangthai = Trangthai;
			dmucBenhan.NgayTao = NgayTao;
			dmucBenhan.Save(this.UserName);
		}

		// Token: 0x040000F2 RID: 242
		private DmucBenhan thisSchemaLoad = new DmucBenhan();

		// Token: 0x040000F3 RID: 243
		private string userName = string.Empty;
	}
}
