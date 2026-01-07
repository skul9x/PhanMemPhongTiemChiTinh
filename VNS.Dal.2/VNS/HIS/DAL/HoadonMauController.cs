using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000099 RID: 153
	[DataObject]
	public class HoadonMauController
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x00031F5C File Offset: 0x0003015C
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

		// Token: 0x06000F21 RID: 3873 RVA: 0x00031FCC File Offset: 0x000301CC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonMauCollection FetchAll()
		{
			HoadonMauCollection hoadonMauCollection = new HoadonMauCollection();
			Query query = new Query(HoadonMau.Schema);
			hoadonMauCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonMauCollection;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00032000 File Offset: 0x00030200
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonMauCollection FetchByID(object IdHoadonMau)
		{
			return new HoadonMauCollection().Where("id_hoadon_mau", IdHoadonMau).Load();
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0003202C File Offset: 0x0003022C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonMauCollection FetchByQuery(Query qry)
		{
			HoadonMauCollection hoadonMauCollection = new HoadonMauCollection();
			hoadonMauCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonMauCollection;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00032054 File Offset: 0x00030254
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHoadonMau)
		{
			return ActiveRecord<HoadonMau>.Delete(IdHoadonMau) == 1;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00032070 File Offset: 0x00030270
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHoadonMau)
		{
			return ActiveRecord<HoadonMau>.Destroy(IdHoadonMau) == 1;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0003208C File Offset: 0x0003028C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MauHoadon, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, DateTime NgayHieuluc, DateTime NgayHethieuluc, short TrangThai, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			new HoadonMau
			{
				MauHoadon = MauHoadon,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				SerieDau = SerieDau,
				SerieCuoi = SerieCuoi,
				NgayHieuluc = NgayHieuluc,
				NgayHethieuluc = NgayHethieuluc,
				TrangThai = TrangThai,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua
			}.Save(this.UserName);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00032118 File Offset: 0x00030318
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdHoadonMau, string MauHoadon, string KiHieu, string MaQuyen, string SerieDau, string SerieCuoi, DateTime NgayHieuluc, DateTime NgayHethieuluc, short TrangThai, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			HoadonMau hoadonMau = new HoadonMau();
			hoadonMau.MarkOld();
			hoadonMau.IsLoaded = true;
			hoadonMau.IdHoadonMau = IdHoadonMau;
			hoadonMau.MauHoadon = MauHoadon;
			hoadonMau.KiHieu = KiHieu;
			hoadonMau.MaQuyen = MaQuyen;
			hoadonMau.SerieDau = SerieDau;
			hoadonMau.SerieCuoi = SerieCuoi;
			hoadonMau.NgayHieuluc = NgayHieuluc;
			hoadonMau.NgayHethieuluc = NgayHethieuluc;
			hoadonMau.TrangThai = TrangThai;
			hoadonMau.NgayTao = NgayTao;
			hoadonMau.NguoiTao = NguoiTao;
			hoadonMau.NgaySua = NgaySua;
			hoadonMau.NguoiSua = NguoiSua;
			hoadonMau.Save(this.UserName);
		}

		// Token: 0x040002F8 RID: 760
		private HoadonMau thisSchemaLoad = new HoadonMau();

		// Token: 0x040002F9 RID: 761
		private string userName = string.Empty;
	}
}
