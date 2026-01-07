using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000BD RID: 189
	[DataObject]
	public class KcbLoghuyController
	{
		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x0005CF5C File Offset: 0x0005B15C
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

		// Token: 0x06001877 RID: 6263 RVA: 0x0005CFCC File Offset: 0x0005B1CC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLoghuyCollection FetchAll()
		{
			KcbLoghuyCollection kcbLoghuyCollection = new KcbLoghuyCollection();
			Query query = new Query(KcbLoghuy.Schema);
			kcbLoghuyCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLoghuyCollection;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0005D000 File Offset: 0x0005B200
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLoghuyCollection FetchByID(object Id)
		{
			return new KcbLoghuyCollection().Where("Id", Id).Load();
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x0005D02C File Offset: 0x0005B22C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLoghuyCollection FetchByQuery(Query qry)
		{
			KcbLoghuyCollection kcbLoghuyCollection = new KcbLoghuyCollection();
			kcbLoghuyCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLoghuyCollection;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0005D054 File Offset: 0x0005B254
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbLoghuy>.Delete(Id) == 1;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0005D070 File Offset: 0x0005B270
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbLoghuy>.Destroy(Id) == 1;
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0005D08C File Offset: 0x0005B28C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhanvien, long IdBenhnhan, string MaLuotkham, DateTime NgayHuy, decimal SotienHuy, byte LoaiphieuHuy, string LydoHuy, DateTime NgayTao, string NguoiTao)
		{
			new KcbLoghuy
			{
				IdNhanvien = IdNhanvien,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NgayHuy = NgayHuy,
				SotienHuy = SotienHuy,
				LoaiphieuHuy = LoaiphieuHuy,
				LydoHuy = LydoHuy,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao
			}.Save(this.UserName);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0005D0FC File Offset: 0x0005B2FC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, short IdNhanvien, long IdBenhnhan, string MaLuotkham, DateTime NgayHuy, decimal SotienHuy, byte LoaiphieuHuy, string LydoHuy, DateTime NgayTao, string NguoiTao)
		{
			KcbLoghuy kcbLoghuy = new KcbLoghuy();
			kcbLoghuy.MarkOld();
			kcbLoghuy.IsLoaded = true;
			kcbLoghuy.Id = Id;
			kcbLoghuy.IdNhanvien = IdNhanvien;
			kcbLoghuy.IdBenhnhan = IdBenhnhan;
			kcbLoghuy.MaLuotkham = MaLuotkham;
			kcbLoghuy.NgayHuy = NgayHuy;
			kcbLoghuy.SotienHuy = SotienHuy;
			kcbLoghuy.LoaiphieuHuy = LoaiphieuHuy;
			kcbLoghuy.LydoHuy = LydoHuy;
			kcbLoghuy.NgayTao = NgayTao;
			kcbLoghuy.NguoiTao = NguoiTao;
			kcbLoghuy.Save(this.UserName);
		}

		// Token: 0x04000543 RID: 1347
		private KcbLoghuy thisSchemaLoad = new KcbLoghuy();

		// Token: 0x04000544 RID: 1348
		private string userName = string.Empty;
	}
}
