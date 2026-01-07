using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000242 RID: 578
	[DataObject]
	public class TblKedonthuocTemptController
	{
		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x06004830 RID: 18480 RVA: 0x0012367C File Offset: 0x0012187C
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

		// Token: 0x06004831 RID: 18481 RVA: 0x001236EC File Offset: 0x001218EC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TblKedonthuocTemptCollection FetchAll()
		{
			TblKedonthuocTemptCollection tblKedonthuocTemptCollection = new TblKedonthuocTemptCollection();
			Query query = new Query(TblKedonthuocTempt.Schema);
			tblKedonthuocTemptCollection.LoadAndCloseReader(query.ExecuteReader());
			return tblKedonthuocTemptCollection;
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x00123720 File Offset: 0x00121920
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TblKedonthuocTemptCollection FetchByID(object IdChitietdonthuoc)
		{
			return new TblKedonthuocTemptCollection().Where("id_chitietdonthuoc", IdChitietdonthuoc).Load();
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x0012374C File Offset: 0x0012194C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TblKedonthuocTemptCollection FetchByQuery(Query qry)
		{
			TblKedonthuocTemptCollection tblKedonthuocTemptCollection = new TblKedonthuocTemptCollection();
			tblKedonthuocTemptCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tblKedonthuocTemptCollection;
		}

		// Token: 0x06004834 RID: 18484 RVA: 0x00123774 File Offset: 0x00121974
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitietdonthuoc)
		{
			return ActiveRecord<TblKedonthuocTempt>.Delete(IdChitietdonthuoc) == 1;
		}

		// Token: 0x06004835 RID: 18485 RVA: 0x00123790 File Offset: 0x00121990
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitietdonthuoc)
		{
			return ActiveRecord<TblKedonthuocTempt>.Destroy(IdChitietdonthuoc) == 1;
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x001237AC File Offset: 0x001219AC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdChitietdonthuoc, long IdDonthuoc, int IdKho, int IdThuoc, long IdThuockho, byte TrangThai, DateTime NgayKedon, decimal SoLuong, short? LoaiPhieu)
		{
			new TblKedonthuocTempt
			{
				IdChitietdonthuoc = IdChitietdonthuoc,
				IdDonthuoc = IdDonthuoc,
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				IdThuockho = IdThuockho,
				TrangThai = TrangThai,
				NgayKedon = NgayKedon,
				SoLuong = SoLuong,
				LoaiPhieu = LoaiPhieu
			}.Save(this.UserName);
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x0012381C File Offset: 0x00121A1C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitietdonthuoc, long IdDonthuoc, int IdKho, int IdThuoc, long IdThuockho, byte TrangThai, DateTime NgayKedon, decimal SoLuong, short? LoaiPhieu)
		{
			TblKedonthuocTempt tblKedonthuocTempt = new TblKedonthuocTempt();
			tblKedonthuocTempt.MarkOld();
			tblKedonthuocTempt.IsLoaded = true;
			tblKedonthuocTempt.IdChitietdonthuoc = IdChitietdonthuoc;
			tblKedonthuocTempt.IdDonthuoc = IdDonthuoc;
			tblKedonthuocTempt.IdKho = IdKho;
			tblKedonthuocTempt.IdThuoc = IdThuoc;
			tblKedonthuocTempt.IdThuockho = IdThuockho;
			tblKedonthuocTempt.TrangThai = TrangThai;
			tblKedonthuocTempt.NgayKedon = NgayKedon;
			tblKedonthuocTempt.SoLuong = SoLuong;
			tblKedonthuocTempt.LoaiPhieu = LoaiPhieu;
			tblKedonthuocTempt.Save(this.UserName);
		}

		// Token: 0x04000D58 RID: 3416
		private TblKedonthuocTempt thisSchemaLoad = new TblKedonthuocTempt();

		// Token: 0x04000D59 RID: 3417
		private string userName = string.Empty;
	}
}
