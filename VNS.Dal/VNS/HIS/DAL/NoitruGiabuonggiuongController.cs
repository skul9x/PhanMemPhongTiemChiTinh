using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F9 RID: 249
	[DataObject]
	public class NoitruGiabuonggiuongController
	{
		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x0007ADD0 File Offset: 0x00078FD0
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

		// Token: 0x06002073 RID: 8307 RVA: 0x0007AE40 File Offset: 0x00079040
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruGiabuonggiuongCollection FetchAll()
		{
			NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongCollection();
			Query query = new Query(NoitruGiabuonggiuong.Schema);
			noitruGiabuonggiuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruGiabuonggiuongCollection;
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x0007AE74 File Offset: 0x00079074
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruGiabuonggiuongCollection FetchByID(object IdGia)
		{
			return new NoitruGiabuonggiuongCollection().Where("id_gia", IdGia).Load();
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x0007AEA0 File Offset: 0x000790A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruGiabuonggiuongCollection FetchByQuery(Query qry)
		{
			NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongCollection();
			noitruGiabuonggiuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruGiabuonggiuongCollection;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x0007AEC8 File Offset: 0x000790C8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdGia)
		{
			return ActiveRecord<NoitruGiabuonggiuong>.Delete(IdGia) == 1;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x0007AEE4 File Offset: 0x000790E4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdGia)
		{
			return ActiveRecord<NoitruGiabuonggiuong>.Destroy(IdGia) == 1;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x0007AF00 File Offset: 0x00079100
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaGia, string TenGia, decimal GiaDichvu, decimal GiaBhyt, decimal GiaKhac, decimal PhuthuDungtuyen, decimal PhuthuTraituyen, short SttHthi, string NhomBaocao, byte TrangThai, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new NoitruGiabuonggiuong
			{
				MaGia = MaGia,
				TenGia = TenGia,
				GiaDichvu = GiaDichvu,
				GiaBhyt = GiaBhyt,
				GiaKhac = GiaKhac,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				SttHthi = SttHthi,
				NhomBaocao = NhomBaocao,
				TrangThai = TrangThai,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x0007AF9C File Offset: 0x0007919C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdGia, string MaGia, string TenGia, decimal GiaDichvu, decimal GiaBhyt, decimal GiaKhac, decimal PhuthuDungtuyen, decimal PhuthuTraituyen, short SttHthi, string NhomBaocao, byte TrangThai, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			NoitruGiabuonggiuong noitruGiabuonggiuong = new NoitruGiabuonggiuong();
			noitruGiabuonggiuong.MarkOld();
			noitruGiabuonggiuong.IsLoaded = true;
			noitruGiabuonggiuong.IdGia = IdGia;
			noitruGiabuonggiuong.MaGia = MaGia;
			noitruGiabuonggiuong.TenGia = TenGia;
			noitruGiabuonggiuong.GiaDichvu = GiaDichvu;
			noitruGiabuonggiuong.GiaBhyt = GiaBhyt;
			noitruGiabuonggiuong.GiaKhac = GiaKhac;
			noitruGiabuonggiuong.PhuthuDungtuyen = PhuthuDungtuyen;
			noitruGiabuonggiuong.PhuthuTraituyen = PhuthuTraituyen;
			noitruGiabuonggiuong.SttHthi = SttHthi;
			noitruGiabuonggiuong.NhomBaocao = NhomBaocao;
			noitruGiabuonggiuong.TrangThai = TrangThai;
			noitruGiabuonggiuong.NguoiTao = NguoiTao;
			noitruGiabuonggiuong.NgayTao = NgayTao;
			noitruGiabuonggiuong.NguoiSua = NguoiSua;
			noitruGiabuonggiuong.NgaySua = NgaySua;
			noitruGiabuonggiuong.Save(this.UserName);
		}

		// Token: 0x040006CF RID: 1743
		private NoitruGiabuonggiuong thisSchemaLoad = new NoitruGiabuonggiuong();

		// Token: 0x040006D0 RID: 1744
		private string userName = string.Empty;
	}
}
