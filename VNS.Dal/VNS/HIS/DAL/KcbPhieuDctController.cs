using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C9 RID: 201
	[DataObject]
	public class KcbPhieuDctController
	{
		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x00067188 File Offset: 0x00065388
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

		// Token: 0x06001AD8 RID: 6872 RVA: 0x000671F8 File Offset: 0x000653F8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuDctCollection FetchAll()
		{
			KcbPhieuDctCollection kcbPhieuDctCollection = new KcbPhieuDctCollection();
			Query query = new Query(KcbPhieuDct.Schema);
			kcbPhieuDctCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuDctCollection;
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x0006722C File Offset: 0x0006542C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuDctCollection FetchByID(object IdPhieuDct)
		{
			return new KcbPhieuDctCollection().Where("id_phieu_dct", IdPhieuDct).Load();
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x00067258 File Offset: 0x00065458
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuDctCollection FetchByQuery(Query qry)
		{
			KcbPhieuDctCollection kcbPhieuDctCollection = new KcbPhieuDctCollection();
			kcbPhieuDctCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuDctCollection;
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00067280 File Offset: 0x00065480
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuDct)
		{
			return ActiveRecord<KcbPhieuDct>.Delete(IdPhieuDct) == 1;
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x0006729C File Offset: 0x0006549C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuDct)
		{
			return ActiveRecord<KcbPhieuDct>.Destroy(IdPhieuDct) == 1;
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x000672B8 File Offset: 0x000654B8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieuDct, string MaLuotkham, long? IdBenhnhan, decimal? TongTien, decimal? BhytChitra, decimal? BnhanChitra, string NguoiTao, DateTime NgayTao, DateTime? NgaySua, string NguoiSua, byte? LoaiThanhtoan, string MaKhoaThuchien, string TenLoaithanhtoan, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? TrangthaiXml)
		{
			new KcbPhieuDct
			{
				MaPhieuDct = MaPhieuDct,
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				TongTien = TongTien,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				LoaiThanhtoan = LoaiThanhtoan,
				MaKhoaThuchien = MaKhoaThuchien,
				TenLoaithanhtoan = TenLoaithanhtoan,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				TrangthaiXml = TrangthaiXml
			}.Save(this.UserName);
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x0006738C File Offset: 0x0006558C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuDct, string MaPhieuDct, string MaLuotkham, long? IdBenhnhan, decimal? TongTien, decimal? BhytChitra, decimal? BnhanChitra, string NguoiTao, DateTime NgayTao, DateTime? NgaySua, string NguoiSua, byte? LoaiThanhtoan, string MaKhoaThuchien, string TenLoaithanhtoan, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? TrangthaiXml)
		{
			KcbPhieuDct kcbPhieuDct = new KcbPhieuDct();
			kcbPhieuDct.MarkOld();
			kcbPhieuDct.IsLoaded = true;
			kcbPhieuDct.IdPhieuDct = IdPhieuDct;
			kcbPhieuDct.MaPhieuDct = MaPhieuDct;
			kcbPhieuDct.MaLuotkham = MaLuotkham;
			kcbPhieuDct.IdBenhnhan = IdBenhnhan;
			kcbPhieuDct.TongTien = TongTien;
			kcbPhieuDct.BhytChitra = BhytChitra;
			kcbPhieuDct.BnhanChitra = BnhanChitra;
			kcbPhieuDct.NguoiTao = NguoiTao;
			kcbPhieuDct.NgayTao = NgayTao;
			kcbPhieuDct.NgaySua = NgaySua;
			kcbPhieuDct.NguoiSua = NguoiSua;
			kcbPhieuDct.LoaiThanhtoan = LoaiThanhtoan;
			kcbPhieuDct.MaKhoaThuchien = MaKhoaThuchien;
			kcbPhieuDct.TenLoaithanhtoan = TenLoaithanhtoan;
			kcbPhieuDct.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbPhieuDct.MatheBhyt = MatheBhyt;
			kcbPhieuDct.IpMaytao = IpMaytao;
			kcbPhieuDct.IpMaysua = IpMaysua;
			kcbPhieuDct.TenMaytao = TenMaytao;
			kcbPhieuDct.TenMaysua = TenMaysua;
			kcbPhieuDct.TrangthaiXml = TrangthaiXml;
			kcbPhieuDct.Save(this.UserName);
		}

		// Token: 0x040005D5 RID: 1493
		private KcbPhieuDct thisSchemaLoad = new KcbPhieuDct();

		// Token: 0x040005D6 RID: 1494
		private string userName = string.Empty;
	}
}
