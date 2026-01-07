using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000081 RID: 129
	[DataObject]
	public class HoadonMauController
	{
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x000299B8 File Offset: 0x00027BB8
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

		// Token: 0x06000C81 RID: 3201 RVA: 0x00029A28 File Offset: 0x00027C28
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonMauCollection FetchAll()
		{
			HoadonMauCollection hoadonMauCollection = new HoadonMauCollection();
			Query query = new Query(HoadonMau.Schema);
			hoadonMauCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonMauCollection;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00029A5C File Offset: 0x00027C5C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonMauCollection FetchByID(object IdHoadonMau)
		{
			return new HoadonMauCollection().Where("id_hoadon_mau", IdHoadonMau).Load();
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00029A88 File Offset: 0x00027C88
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonMauCollection FetchByQuery(Query qry)
		{
			HoadonMauCollection hoadonMauCollection = new HoadonMauCollection();
			hoadonMauCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonMauCollection;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00029AB0 File Offset: 0x00027CB0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHoadonMau)
		{
			return ActiveRecord<HoadonMau>.Delete(IdHoadonMau) == 1;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00029ACC File Offset: 0x00027CCC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHoadonMau)
		{
			return ActiveRecord<HoadonMau>.Destroy(IdHoadonMau) == 1;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00029AE8 File Offset: 0x00027CE8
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

		// Token: 0x06000C87 RID: 3207 RVA: 0x00029B74 File Offset: 0x00027D74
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

		// Token: 0x04000264 RID: 612
		private HoadonMau thisSchemaLoad = new HoadonMau();

		// Token: 0x04000265 RID: 613
		private string userName = string.Empty;
	}
}
