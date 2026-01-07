using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000041 RID: 65
	[DataObject]
	public class DmucGoikhamController
	{
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00015F74 File Offset: 0x00014174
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

		// Token: 0x06000646 RID: 1606 RVA: 0x00015FE4 File Offset: 0x000141E4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucGoikhamCollection FetchAll()
		{
			DmucGoikhamCollection dmucGoikhamCollection = new DmucGoikhamCollection();
			Query query = new Query(DmucGoikham.Schema);
			dmucGoikhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucGoikhamCollection;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00016018 File Offset: 0x00014218
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamCollection FetchByID(object IdGoi)
		{
			return new DmucGoikhamCollection().Where("id_goi", IdGoi).Load();
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00016044 File Offset: 0x00014244
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamCollection FetchByQuery(Query qry)
		{
			DmucGoikhamCollection dmucGoikhamCollection = new DmucGoikhamCollection();
			dmucGoikhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucGoikhamCollection;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001606C File Offset: 0x0001426C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdGoi)
		{
			return ActiveRecord<DmucGoikham>.Delete(IdGoi) == 1;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00016088 File Offset: 0x00014288
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdGoi)
		{
			return ActiveRecord<DmucGoikham>.Destroy(IdGoi) == 1;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000160A4 File Offset: 0x000142A4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaGoi, string TenGoi, decimal DonGia, string Maloaigoi, byte Noitru, short? SongaySudung, byte LagoiMaukiemnghiem, string Motathem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new DmucGoikham
			{
				MaGoi = MaGoi,
				TenGoi = TenGoi,
				DonGia = DonGia,
				Maloaigoi = Maloaigoi,
				Noitru = Noitru,
				SongaySudung = SongaySudung,
				LagoiMaukiemnghiem = LagoiMaukiemnghiem,
				Motathem = Motathem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00016130 File Offset: 0x00014330
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdGoi, string MaGoi, string TenGoi, decimal DonGia, string Maloaigoi, byte Noitru, short? SongaySudung, byte LagoiMaukiemnghiem, string Motathem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			DmucGoikham dmucGoikham = new DmucGoikham();
			dmucGoikham.MarkOld();
			dmucGoikham.IsLoaded = true;
			dmucGoikham.IdGoi = IdGoi;
			dmucGoikham.MaGoi = MaGoi;
			dmucGoikham.TenGoi = TenGoi;
			dmucGoikham.DonGia = DonGia;
			dmucGoikham.Maloaigoi = Maloaigoi;
			dmucGoikham.Noitru = Noitru;
			dmucGoikham.SongaySudung = SongaySudung;
			dmucGoikham.LagoiMaukiemnghiem = LagoiMaukiemnghiem;
			dmucGoikham.Motathem = Motathem;
			dmucGoikham.NguoiTao = NguoiTao;
			dmucGoikham.NgayTao = NgayTao;
			dmucGoikham.NguoiSua = NguoiSua;
			dmucGoikham.NgaySua = NgaySua;
			dmucGoikham.Save(this.UserName);
		}

		// Token: 0x04000181 RID: 385
		private DmucGoikham thisSchemaLoad = new DmucGoikham();

		// Token: 0x04000182 RID: 386
		private string userName = string.Empty;
	}
}
