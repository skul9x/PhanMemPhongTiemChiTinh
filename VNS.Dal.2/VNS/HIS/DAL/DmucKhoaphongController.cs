using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000055 RID: 85
	[DataObject]
	public class DmucKhoaphongController
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0001DA50 File Offset: 0x0001BC50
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

		// Token: 0x0600089E RID: 2206 RVA: 0x0001DAC0 File Offset: 0x0001BCC0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucKhoaphongCollection FetchAll()
		{
			DmucKhoaphongCollection dmucKhoaphongCollection = new DmucKhoaphongCollection();
			Query query = new Query(DmucKhoaphong.Schema);
			dmucKhoaphongCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucKhoaphongCollection;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0001DAF4 File Offset: 0x0001BCF4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKhoaphongCollection FetchByID(object IdKhoaphong)
		{
			return new DmucKhoaphongCollection().Where("id_khoaphong", IdKhoaphong).Load();
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0001DB20 File Offset: 0x0001BD20
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKhoaphongCollection FetchByQuery(Query qry)
		{
			DmucKhoaphongCollection dmucKhoaphongCollection = new DmucKhoaphongCollection();
			dmucKhoaphongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucKhoaphongCollection;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0001DB48 File Offset: 0x0001BD48
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKhoaphong)
		{
			return ActiveRecord<DmucKhoaphong>.Delete(IdKhoaphong) == 1;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0001DB64 File Offset: 0x0001BD64
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKhoaphong)
		{
			return ActiveRecord<DmucKhoaphong>.Destroy(IdKhoaphong) == 1;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0001DB80 File Offset: 0x0001BD80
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

		// Token: 0x060008A4 RID: 2212 RVA: 0x0001DC40 File Offset: 0x0001BE40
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

		// Token: 0x04000210 RID: 528
		private DmucKhoaphong thisSchemaLoad = new DmucKhoaphong();

		// Token: 0x04000211 RID: 529
		private string userName = string.Empty;
	}
}
