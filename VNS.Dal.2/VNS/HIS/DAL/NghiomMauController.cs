using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016D RID: 365
	[DataObject]
	public class NghiomMauController
	{
		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x000BE874 File Offset: 0x000BCA74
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

		// Token: 0x060031D9 RID: 12761 RVA: 0x000BE8E4 File Offset: 0x000BCAE4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NghiomMauCollection FetchAll()
		{
			NghiomMauCollection nghiomMauCollection = new NghiomMauCollection();
			Query query = new Query(NghiomMau.Schema);
			nghiomMauCollection.LoadAndCloseReader(query.ExecuteReader());
			return nghiomMauCollection;
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x000BE918 File Offset: 0x000BCB18
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NghiomMauCollection FetchByID(object IdMau)
		{
			return new NghiomMauCollection().Where("id_mau", IdMau).Load();
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000BE944 File Offset: 0x000BCB44
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NghiomMauCollection FetchByQuery(Query qry)
		{
			NghiomMauCollection nghiomMauCollection = new NghiomMauCollection();
			nghiomMauCollection.LoadAndCloseReader(qry.ExecuteReader());
			return nghiomMauCollection;
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x000BE96C File Offset: 0x000BCB6C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdMau)
		{
			return ActiveRecord<NghiomMau>.Delete(IdMau) == 1;
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000BE988 File Offset: 0x000BCB88
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdMau)
		{
			return ActiveRecord<NghiomMau>.Destroy(IdMau) == 1;
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x000BE9A4 File Offset: 0x000BCBA4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MauNghiom, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, DateTime? NgayBatdau, DateTime? NgayKetthuc, short? TrangThai, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new NghiomMau
			{
				MauNghiom = MauNghiom,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				SerieDau = SerieDau,
				SerieCuoi = SerieCuoi,
				NgayBatdau = NgayBatdau,
				NgayKetthuc = NgayKetthuc,
				TrangThai = TrangThai,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x000BEA30 File Offset: 0x000BCC30
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdMau, string MauNghiom, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, DateTime? NgayBatdau, DateTime? NgayKetthuc, short? TrangThai, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			NghiomMau nghiomMau = new NghiomMau();
			nghiomMau.MarkOld();
			nghiomMau.IsLoaded = true;
			nghiomMau.IdMau = IdMau;
			nghiomMau.MauNghiom = MauNghiom;
			nghiomMau.KiHieu = KiHieu;
			nghiomMau.MaQuyen = MaQuyen;
			nghiomMau.SerieDau = SerieDau;
			nghiomMau.SerieCuoi = SerieCuoi;
			nghiomMau.NgayBatdau = NgayBatdau;
			nghiomMau.NgayKetthuc = NgayKetthuc;
			nghiomMau.TrangThai = TrangThai;
			nghiomMau.NguoiTao = NguoiTao;
			nghiomMau.NgayTao = NgayTao;
			nghiomMau.NguoiSua = NguoiSua;
			nghiomMau.NgaySua = NgaySua;
			nghiomMau.Save(this.UserName);
		}

		// Token: 0x04000A98 RID: 2712
		private NghiomMau thisSchemaLoad = new NghiomMau();

		// Token: 0x04000A99 RID: 2713
		private string userName = string.Empty;
	}
}
