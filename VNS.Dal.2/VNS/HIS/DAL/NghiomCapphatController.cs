using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000165 RID: 357
	[DataObject]
	public class NghiomCapphatController
	{
		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x060030D6 RID: 12502 RVA: 0x000BADB4 File Offset: 0x000B8FB4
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

		// Token: 0x060030D7 RID: 12503 RVA: 0x000BAE24 File Offset: 0x000B9024
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NghiomCapphatCollection FetchAll()
		{
			NghiomCapphatCollection nghiomCapphatCollection = new NghiomCapphatCollection();
			Query query = new Query(NghiomCapphat.Schema);
			nghiomCapphatCollection.LoadAndCloseReader(query.ExecuteReader());
			return nghiomCapphatCollection;
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x000BAE58 File Offset: 0x000B9058
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NghiomCapphatCollection FetchByID(object IdCapphat)
		{
			return new NghiomCapphatCollection().Where("id_capphat", IdCapphat).Load();
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x000BAE84 File Offset: 0x000B9084
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NghiomCapphatCollection FetchByQuery(Query qry)
		{
			NghiomCapphatCollection nghiomCapphatCollection = new NghiomCapphatCollection();
			nghiomCapphatCollection.LoadAndCloseReader(qry.ExecuteReader());
			return nghiomCapphatCollection;
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x000BAEAC File Offset: 0x000B90AC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCapphat)
		{
			return ActiveRecord<NghiomCapphat>.Delete(IdCapphat) == 1;
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x000BAEC8 File Offset: 0x000B90C8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCapphat)
		{
			return ActiveRecord<NghiomCapphat>.Destroy(IdCapphat) == 1;
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x000BAEE4 File Offset: 0x000B90E4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdMau, string MaNhanvien, string MauNghiom, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, string SerieHientai, DateTime NgayCapphat, short TrangThai)
		{
			new NghiomCapphat
			{
				IdMau = IdMau,
				MaNhanvien = MaNhanvien,
				MauNghiom = MauNghiom,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				SerieDau = SerieDau,
				SerieCuoi = SerieCuoi,
				SerieHientai = SerieHientai,
				NgayCapphat = NgayCapphat,
				TrangThai = TrangThai
			}.Save(this.UserName);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x000BAF5C File Offset: 0x000B915C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdCapphat, long IdMau, string MaNhanvien, string MauNghiom, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, string SerieHientai, DateTime NgayCapphat, short TrangThai)
		{
			NghiomCapphat nghiomCapphat = new NghiomCapphat();
			nghiomCapphat.MarkOld();
			nghiomCapphat.IsLoaded = true;
			nghiomCapphat.IdCapphat = IdCapphat;
			nghiomCapphat.IdMau = IdMau;
			nghiomCapphat.MaNhanvien = MaNhanvien;
			nghiomCapphat.MauNghiom = MauNghiom;
			nghiomCapphat.KiHieu = KiHieu;
			nghiomCapphat.MaQuyen = MaQuyen;
			nghiomCapphat.SerieDau = SerieDau;
			nghiomCapphat.SerieCuoi = SerieCuoi;
			nghiomCapphat.SerieHientai = SerieHientai;
			nghiomCapphat.NgayCapphat = NgayCapphat;
			nghiomCapphat.TrangThai = TrangThai;
			nghiomCapphat.Save(this.UserName);
		}

		// Token: 0x04000A68 RID: 2664
		private NghiomCapphat thisSchemaLoad = new NghiomCapphat();

		// Token: 0x04000A69 RID: 2665
		private string userName = string.Empty;
	}
}
