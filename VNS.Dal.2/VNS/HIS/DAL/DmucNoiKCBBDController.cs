using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000079 RID: 121
	[DataObject]
	public class DmucNoiKCBBDController
	{
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00026E9C File Offset: 0x0002509C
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

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00026F0C File Offset: 0x0002510C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNoiKCBBDCollection FetchAll()
		{
			DmucNoiKCBBDCollection dmucNoiKCBBDCollection = new DmucNoiKCBBDCollection();
			Query query = new Query(DmucNoiKCBBD.Schema);
			dmucNoiKCBBDCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNoiKCBBDCollection;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00026F40 File Offset: 0x00025140
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNoiKCBBDCollection FetchByID(object IdKcbbd)
		{
			return new DmucNoiKCBBDCollection().Where("id_kcbbd", IdKcbbd).Load();
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00026F6C File Offset: 0x0002516C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNoiKCBBDCollection FetchByQuery(Query qry)
		{
			DmucNoiKCBBDCollection dmucNoiKCBBDCollection = new DmucNoiKCBBDCollection();
			dmucNoiKCBBDCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNoiKCBBDCollection;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00026F94 File Offset: 0x00025194
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKcbbd)
		{
			return ActiveRecord<DmucNoiKCBBD>.Delete(IdKcbbd) == 1;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00026FB0 File Offset: 0x000251B0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKcbbd)
		{
			return ActiveRecord<DmucNoiKCBBD>.Destroy(IdKcbbd) == 1;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00026FCC File Offset: 0x000251CC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDiachinh, string MaKcbbd, string TenKcbbd, short? SttHthi, string MotaThem, string DiaChi)
		{
			new DmucNoiKCBBD
			{
				MaDiachinh = MaDiachinh,
				MaKcbbd = MaKcbbd,
				TenKcbbd = TenKcbbd,
				SttHthi = SttHthi,
				MotaThem = MotaThem,
				DiaChi = DiaChi
			}.Save(this.UserName);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00027020 File Offset: 0x00025220
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdKcbbd, string MaDiachinh, string MaKcbbd, string TenKcbbd, short? SttHthi, string MotaThem, string DiaChi)
		{
			DmucNoiKCBBD dmucNoiKCBBD = new DmucNoiKCBBD();
			dmucNoiKCBBD.MarkOld();
			dmucNoiKCBBD.IsLoaded = true;
			dmucNoiKCBBD.IdKcbbd = IdKcbbd;
			dmucNoiKCBBD.MaDiachinh = MaDiachinh;
			dmucNoiKCBBD.MaKcbbd = MaKcbbd;
			dmucNoiKCBBD.TenKcbbd = TenKcbbd;
			dmucNoiKCBBD.SttHthi = SttHthi;
			dmucNoiKCBBD.MotaThem = MotaThem;
			dmucNoiKCBBD.DiaChi = DiaChi;
			dmucNoiKCBBD.Save(this.UserName);
		}

		// Token: 0x04000273 RID: 627
		private DmucNoiKCBBD thisSchemaLoad = new DmucNoiKCBBD();

		// Token: 0x04000274 RID: 628
		private string userName = string.Empty;
	}
}
