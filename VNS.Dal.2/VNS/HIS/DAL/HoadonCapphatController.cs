using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000091 RID: 145
	[DataObject]
	public class HoadonCapphatController
	{
		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0002F1AC File Offset: 0x0002D3AC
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

		// Token: 0x06000E46 RID: 3654 RVA: 0x0002F21C File Offset: 0x0002D41C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonCapphatCollection FetchAll()
		{
			HoadonCapphatCollection hoadonCapphatCollection = new HoadonCapphatCollection();
			Query query = new Query(HoadonCapphat.Schema);
			hoadonCapphatCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonCapphatCollection;
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0002F250 File Offset: 0x0002D450
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonCapphatCollection FetchByID(object IdCapphat)
		{
			return new HoadonCapphatCollection().Where("id_capphat", IdCapphat).Load();
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0002F27C File Offset: 0x0002D47C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonCapphatCollection FetchByQuery(Query qry)
		{
			HoadonCapphatCollection hoadonCapphatCollection = new HoadonCapphatCollection();
			hoadonCapphatCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonCapphatCollection;
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0002F2A4 File Offset: 0x0002D4A4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCapphat)
		{
			return ActiveRecord<HoadonCapphat>.Delete(IdCapphat) == 1;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0002F2C0 File Offset: 0x0002D4C0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCapphat)
		{
			return ActiveRecord<HoadonCapphat>.Destroy(IdCapphat) == 1;
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0002F2DC File Offset: 0x0002D4DC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdHoadonMau, string MaNhanvien, string MauHoadon, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, string SerieHientai, DateTime NgayCapphat, short TrangThai)
		{
			new HoadonCapphat
			{
				IdHoadonMau = IdHoadonMau,
				MaNhanvien = MaNhanvien,
				MauHoadon = MauHoadon,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				SerieDau = SerieDau,
				SerieCuoi = SerieCuoi,
				SerieHientai = SerieHientai,
				NgayCapphat = NgayCapphat,
				TrangThai = TrangThai
			}.Save(this.UserName);
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0002F354 File Offset: 0x0002D554
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdCapphat, long IdHoadonMau, string MaNhanvien, string MauHoadon, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, string SerieHientai, DateTime NgayCapphat, short TrangThai)
		{
			HoadonCapphat hoadonCapphat = new HoadonCapphat();
			hoadonCapphat.MarkOld();
			hoadonCapphat.IsLoaded = true;
			hoadonCapphat.IdCapphat = IdCapphat;
			hoadonCapphat.IdHoadonMau = IdHoadonMau;
			hoadonCapphat.MaNhanvien = MaNhanvien;
			hoadonCapphat.MauHoadon = MauHoadon;
			hoadonCapphat.KiHieu = KiHieu;
			hoadonCapphat.MaQuyen = MaQuyen;
			hoadonCapphat.SerieDau = SerieDau;
			hoadonCapphat.SerieCuoi = SerieCuoi;
			hoadonCapphat.SerieHientai = SerieHientai;
			hoadonCapphat.NgayCapphat = NgayCapphat;
			hoadonCapphat.TrangThai = TrangThai;
			hoadonCapphat.Save(this.UserName);
		}

		// Token: 0x040002D5 RID: 725
		private HoadonCapphat thisSchemaLoad = new HoadonCapphat();

		// Token: 0x040002D6 RID: 726
		private string userName = string.Empty;
	}
}
