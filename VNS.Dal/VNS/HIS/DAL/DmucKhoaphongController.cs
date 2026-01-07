using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000045 RID: 69
	[DataObject]
	public class DmucKhoaphongController
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00017978 File Offset: 0x00015B78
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

		// Token: 0x060006BE RID: 1726 RVA: 0x000179E8 File Offset: 0x00015BE8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucKhoaphongCollection FetchAll()
		{
			DmucKhoaphongCollection dmucKhoaphongCollection = new DmucKhoaphongCollection();
			Query query = new Query(DmucKhoaphong.Schema);
			dmucKhoaphongCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucKhoaphongCollection;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00017A1C File Offset: 0x00015C1C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKhoaphongCollection FetchByID(object IdKhoaphong)
		{
			return new DmucKhoaphongCollection().Where("id_khoaphong", IdKhoaphong).Load();
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00017A48 File Offset: 0x00015C48
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKhoaphongCollection FetchByQuery(Query qry)
		{
			DmucKhoaphongCollection dmucKhoaphongCollection = new DmucKhoaphongCollection();
			dmucKhoaphongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucKhoaphongCollection;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00017A70 File Offset: 0x00015C70
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKhoaphong)
		{
			return ActiveRecord<DmucKhoaphong>.Delete(IdKhoaphong) == 1;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00017A8C File Offset: 0x00015C8C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKhoaphong)
		{
			return ActiveRecord<DmucKhoaphong>.Destroy(IdKhoaphong) == 1;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00017AA8 File Offset: 0x00015CA8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaKhoaphong, string TenKhoaphong, short? MaCha, short SttHthi, string MotaThem, decimal? DonGia, decimal? TamUng, string NoitruNgoaitru, byte? LaKhoacapcuu, string KieuKhoaphong, byte? PhongChucnang, string MaDonvitinh, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string ChiDan, string MaPhongStt)
		{
			new DmucKhoaphong
			{
				MaKhoaphong = MaKhoaphong,
				TenKhoaphong = TenKhoaphong,
				MaCha = MaCha,
				SttHthi = SttHthi,
				MotaThem = MotaThem,
				DonGia = DonGia,
				TamUng = TamUng,
				NoitruNgoaitru = NoitruNgoaitru,
				LaKhoacapcuu = LaKhoacapcuu,
				KieuKhoaphong = KieuKhoaphong,
				PhongChucnang = PhongChucnang,
				MaDonvitinh = MaDonvitinh,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				ChiDan = ChiDan,
				MaPhongStt = MaPhongStt
			}.Save(this.UserName);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00017B68 File Offset: 0x00015D68
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdKhoaphong, string MaKhoaphong, string TenKhoaphong, short? MaCha, short SttHthi, string MotaThem, decimal? DonGia, decimal? TamUng, string NoitruNgoaitru, byte? LaKhoacapcuu, string KieuKhoaphong, byte? PhongChucnang, string MaDonvitinh, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string ChiDan, string MaPhongStt)
		{
			DmucKhoaphong dmucKhoaphong = new DmucKhoaphong();
			dmucKhoaphong.MarkOld();
			dmucKhoaphong.IsLoaded = true;
			dmucKhoaphong.IdKhoaphong = IdKhoaphong;
			dmucKhoaphong.MaKhoaphong = MaKhoaphong;
			dmucKhoaphong.TenKhoaphong = TenKhoaphong;
			dmucKhoaphong.MaCha = MaCha;
			dmucKhoaphong.SttHthi = SttHthi;
			dmucKhoaphong.MotaThem = MotaThem;
			dmucKhoaphong.DonGia = DonGia;
			dmucKhoaphong.TamUng = TamUng;
			dmucKhoaphong.NoitruNgoaitru = NoitruNgoaitru;
			dmucKhoaphong.LaKhoacapcuu = LaKhoacapcuu;
			dmucKhoaphong.KieuKhoaphong = KieuKhoaphong;
			dmucKhoaphong.PhongChucnang = PhongChucnang;
			dmucKhoaphong.MaDonvitinh = MaDonvitinh;
			dmucKhoaphong.NguoiTao = NguoiTao;
			dmucKhoaphong.NgayTao = NgayTao;
			dmucKhoaphong.NguoiSua = NguoiSua;
			dmucKhoaphong.NgaySua = NgaySua;
			dmucKhoaphong.ChiDan = ChiDan;
			dmucKhoaphong.MaPhongStt = MaPhongStt;
			dmucKhoaphong.Save(this.UserName);
		}

		// Token: 0x04000196 RID: 406
		private DmucKhoaphong thisSchemaLoad = new DmucKhoaphong();

		// Token: 0x04000197 RID: 407
		private string userName = string.Empty;
	}
}
