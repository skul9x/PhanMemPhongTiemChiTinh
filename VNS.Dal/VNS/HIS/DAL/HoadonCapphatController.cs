using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000079 RID: 121
	[DataObject]
	public class HoadonCapphatController
	{
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00027014 File Offset: 0x00025214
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

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00027084 File Offset: 0x00025284
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonCapphatCollection FetchAll()
		{
			HoadonCapphatCollection hoadonCapphatCollection = new HoadonCapphatCollection();
			Query query = new Query(HoadonCapphat.Schema);
			hoadonCapphatCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonCapphatCollection;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000270B8 File Offset: 0x000252B8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonCapphatCollection FetchByID(object IdCapphat)
		{
			return new HoadonCapphatCollection().Where("id_capphat", IdCapphat).Load();
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000270E4 File Offset: 0x000252E4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonCapphatCollection FetchByQuery(Query qry)
		{
			HoadonCapphatCollection hoadonCapphatCollection = new HoadonCapphatCollection();
			hoadonCapphatCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonCapphatCollection;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0002710C File Offset: 0x0002530C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCapphat)
		{
			return ActiveRecord<HoadonCapphat>.Delete(IdCapphat) == 1;
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00027128 File Offset: 0x00025328
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCapphat)
		{
			return ActiveRecord<HoadonCapphat>.Destroy(IdCapphat) == 1;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00027144 File Offset: 0x00025344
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

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000271BC File Offset: 0x000253BC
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

		// Token: 0x04000245 RID: 581
		private HoadonCapphat thisSchemaLoad = new HoadonCapphat();

		// Token: 0x04000246 RID: 582
		private string userName = string.Empty;
	}
}
