using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005D RID: 93
	[DataObject]
	public class DmucKieukhamController
	{
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00020178 File Offset: 0x0001E378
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

		// Token: 0x06000964 RID: 2404 RVA: 0x000201E8 File Offset: 0x0001E3E8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucKieukhamCollection FetchAll()
		{
			DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamCollection();
			Query query = new Query(DmucKieukham.Schema);
			dmucKieukhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucKieukhamCollection;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002021C File Offset: 0x0001E41C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieukhamCollection FetchByID(object IdKieukham)
		{
			return new DmucKieukhamCollection().Where("id_kieukham", IdKieukham).Load();
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00020248 File Offset: 0x0001E448
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieukhamCollection FetchByQuery(Query qry)
		{
			DmucKieukhamCollection dmucKieukhamCollection = new DmucKieukhamCollection();
			dmucKieukhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucKieukhamCollection;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00020270 File Offset: 0x0001E470
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKieukham)
		{
			return ActiveRecord<DmucKieukham>.Delete(IdKieukham) == 1;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002028C File Offset: 0x0001E48C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKieukham)
		{
			return ActiveRecord<DmucKieukham>.Destroy(IdKieukham) == 1;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000202A8 File Offset: 0x0001E4A8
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

		// Token: 0x0600096A RID: 2410 RVA: 0x0002033C File Offset: 0x0001E53C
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

		// Token: 0x0400022C RID: 556
		private DmucKieukham thisSchemaLoad = new DmucKieukham();

		// Token: 0x0400022D RID: 557
		private string userName = string.Empty;
	}
}
