using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004D RID: 77
	[DataObject]
	public class DmucGoikhamController
	{
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0001ADE0 File Offset: 0x00018FE0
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

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001AE50 File Offset: 0x00019050
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucGoikhamCollection FetchAll()
		{
			DmucGoikhamCollection dmucGoikhamCollection = new DmucGoikhamCollection();
			Query query = new Query(DmucGoikham.Schema);
			dmucGoikhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucGoikhamCollection;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0001AE84 File Offset: 0x00019084
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamCollection FetchByID(object IdGoi)
		{
			return new DmucGoikhamCollection().Where("id_goi", IdGoi).Load();
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0001AEB0 File Offset: 0x000190B0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamCollection FetchByQuery(Query qry)
		{
			DmucGoikhamCollection dmucGoikhamCollection = new DmucGoikhamCollection();
			dmucGoikhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucGoikhamCollection;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001AED8 File Offset: 0x000190D8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdGoi)
		{
			return ActiveRecord<DmucGoikham>.Delete(IdGoi) == 1;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0001AEF4 File Offset: 0x000190F4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdGoi)
		{
			return ActiveRecord<DmucGoikham>.Destroy(IdGoi) == 1;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0001AF10 File Offset: 0x00019110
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

		// Token: 0x060007CC RID: 1996 RVA: 0x0001AF9C File Offset: 0x0001919C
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

		// Token: 0x040001EE RID: 494
		private DmucGoikham thisSchemaLoad = new DmucGoikham();

		// Token: 0x040001EF RID: 495
		private string userName = string.Empty;
	}
}
