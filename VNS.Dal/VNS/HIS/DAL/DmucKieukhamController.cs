using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004D RID: 77
	[DataObject]
	public class DmucKieukhamController
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00019F98 File Offset: 0x00018198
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

		// Token: 0x06000781 RID: 1921 RVA: 0x0001A008 File Offset: 0x00018208
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucKieukhamCollection FetchAll()
		{
			DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamCollection();
			Query query = new Query(DmucKieukham.Schema);
			dmucKieukhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucKieukhamCollection;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0001A03C File Offset: 0x0001823C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieukhamCollection FetchByID(object IdKieukham)
		{
			return new DmucKieukhamCollection().Where("id_kieukham", IdKieukham).Load();
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0001A068 File Offset: 0x00018268
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieukhamCollection FetchByQuery(Query qry)
		{
			DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamCollection();
			dmucKieukhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucKieukhamCollection;
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0001A090 File Offset: 0x00018290
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKieukham)
		{
			return ActiveRecord<DmucKieukham>.Delete(IdKieukham) == 1;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0001A0AC File Offset: 0x000182AC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKieukham)
		{
			return ActiveRecord<DmucKieukham>.Destroy(IdKieukham) == 1;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0001A0C8 File Offset: 0x000182C8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaKieukham, string TenKieukham, decimal? DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, short? SttHthi, string MaDoituongkcb, string NhomBaocao, byte? TrangThai, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new DmucKieukham
			{
				MaKieukham = MaKieukham,
				TenKieukham = TenKieukham,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				SttHthi = SttHthi,
				MaDoituongkcb = MaDoituongkcb,
				NhomBaocao = NhomBaocao,
				TrangThai = TrangThai,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0001A15C File Offset: 0x0001835C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdKieukham, string MaKieukham, string TenKieukham, decimal? DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, short? SttHthi, string MaDoituongkcb, string NhomBaocao, byte? TrangThai, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			DmucKieukham dmucKieukham = new DmucKieukham();
			dmucKieukham.MarkOld();
			dmucKieukham.IsLoaded = true;
			dmucKieukham.IdKieukham = IdKieukham;
			dmucKieukham.MaKieukham = MaKieukham;
			dmucKieukham.TenKieukham = TenKieukham;
			dmucKieukham.DonGia = DonGia;
			dmucKieukham.PhuthuDungtuyen = PhuthuDungtuyen;
			dmucKieukham.PhuthuTraituyen = PhuthuTraituyen;
			dmucKieukham.SttHthi = SttHthi;
			dmucKieukham.MaDoituongkcb = MaDoituongkcb;
			dmucKieukham.NhomBaocao = NhomBaocao;
			dmucKieukham.TrangThai = TrangThai;
			dmucKieukham.NguoiTao = NguoiTao;
			dmucKieukham.NgayTao = NgayTao;
			dmucKieukham.NguoiSua = NguoiSua;
			dmucKieukham.NgaySua = NgaySua;
			dmucKieukham.Save(this.UserName);
		}

		// Token: 0x040001B1 RID: 433
		private DmucKieukham thisSchemaLoad = new DmucKieukham();

		// Token: 0x040001B2 RID: 434
		private string userName = string.Empty;
	}
}
