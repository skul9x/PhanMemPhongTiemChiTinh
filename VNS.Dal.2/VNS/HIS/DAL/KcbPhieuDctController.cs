using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FD RID: 253
	[DataObject]
	public class KcbPhieuDctController
	{
		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x00086064 File Offset: 0x00084264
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

		// Token: 0x060022D3 RID: 8915 RVA: 0x000860D4 File Offset: 0x000842D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuDctCollection FetchAll()
		{
			KcbPhieuDctCollection kcbPhieuDctCollection = new KcbPhieuDctCollection();
			Query query = new Query(KcbPhieuDct.Schema);
			kcbPhieuDctCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuDctCollection;
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x00086108 File Offset: 0x00084308
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuDctCollection FetchByID(object IdPhieuDct)
		{
			return new KcbPhieuDctCollection().Where("id_phieu_dct", IdPhieuDct).Load();
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x00086134 File Offset: 0x00084334
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuDctCollection FetchByQuery(Query qry)
		{
			KcbPhieuDctCollection kcbPhieuDctCollection = new KcbPhieuDctCollection();
			kcbPhieuDctCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuDctCollection;
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0008615C File Offset: 0x0008435C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuDct)
		{
			return ActiveRecord<KcbPhieuDct>.Delete(IdPhieuDct) == 1;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x00086178 File Offset: 0x00084378
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuDct)
		{
			return ActiveRecord<KcbPhieuDct>.Destroy(IdPhieuDct) == 1;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x00086194 File Offset: 0x00084394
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

		// Token: 0x060022D9 RID: 8921 RVA: 0x00086268 File Offset: 0x00084468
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

		// Token: 0x040007AB RID: 1963
		private KcbPhieuDct thisSchemaLoad = new KcbPhieuDct();

		// Token: 0x040007AC RID: 1964
		private string userName = string.Empty;
	}
}
