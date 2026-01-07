using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F1 RID: 241
	[DataObject]
	public class KcbLoghuyController
	{
		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x0007C134 File Offset: 0x0007A334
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

		// Token: 0x0600207B RID: 8315 RVA: 0x0007C1A4 File Offset: 0x0007A3A4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLoghuyCollection FetchAll()
		{
			KcbLoghuyCollection kcbLoghuyCollection = new KcbLoghuyCollection();
			Query query = new Query(KcbLoghuy.Schema);
			kcbLoghuyCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLoghuyCollection;
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x0007C1D8 File Offset: 0x0007A3D8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLoghuyCollection FetchByID(object Id)
		{
			return new KcbLoghuyCollection().Where("Id", Id).Load();
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x0007C204 File Offset: 0x0007A404
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLoghuyCollection FetchByQuery(Query qry)
		{
			KcbLoghuyCollection kcbLoghuyCollection = new KcbLoghuyCollection();
			kcbLoghuyCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLoghuyCollection;
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x0007C22C File Offset: 0x0007A42C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbLoghuy>.Delete(Id) == 1;
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x0007C248 File Offset: 0x0007A448
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbLoghuy>.Destroy(Id) == 1;
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x0007C264 File Offset: 0x0007A464
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhanvien, long IdBenhnhan, string MaLuotkham, string TenBenhnhan, DateTime NgayHuy, decimal SotienHuy, byte LoaiphieuHuy, string LydoHuy, DateTime NgayTao, string NguoiTao)
		{
			new KcbLoghuy
			{
				IdNhanvien = IdNhanvien,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				TenBenhnhan = TenBenhnhan,
				NgayHuy = NgayHuy,
				SotienHuy = SotienHuy,
				LoaiphieuHuy = LoaiphieuHuy,
				LydoHuy = LydoHuy,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao
			}.Save(this.UserName);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0007C2DC File Offset: 0x0007A4DC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, short IdNhanvien, long IdBenhnhan, string MaLuotkham, string TenBenhnhan, DateTime NgayHuy, decimal SotienHuy, byte LoaiphieuHuy, string LydoHuy, DateTime NgayTao, string NguoiTao)
		{
			KcbLoghuy kcbLoghuy = new KcbLoghuy();
			kcbLoghuy.MarkOld();
			kcbLoghuy.IsLoaded = true;
			kcbLoghuy.Id = Id;
			kcbLoghuy.IdNhanvien = IdNhanvien;
			kcbLoghuy.IdBenhnhan = IdBenhnhan;
			kcbLoghuy.MaLuotkham = MaLuotkham;
			kcbLoghuy.TenBenhnhan = TenBenhnhan;
			kcbLoghuy.NgayHuy = NgayHuy;
			kcbLoghuy.SotienHuy = SotienHuy;
			kcbLoghuy.LoaiphieuHuy = LoaiphieuHuy;
			kcbLoghuy.LydoHuy = LydoHuy;
			kcbLoghuy.NgayTao = NgayTao;
			kcbLoghuy.NguoiTao = NguoiTao;
			kcbLoghuy.Save(this.UserName);
		}

		// Token: 0x0400071C RID: 1820
		private KcbLoghuy thisSchemaLoad = new KcbLoghuy();

		// Token: 0x0400071D RID: 1821
		private string userName = string.Empty;
	}
}
