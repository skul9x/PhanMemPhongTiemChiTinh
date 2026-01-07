using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000181 RID: 385
	[DataObject]
	public class NoitruGiabuonggiuongController
	{
		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x060033F7 RID: 13303 RVA: 0x000C5984 File Offset: 0x000C3B84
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

		// Token: 0x060033F8 RID: 13304 RVA: 0x000C59F4 File Offset: 0x000C3BF4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruGiabuonggiuongCollection FetchAll()
		{
			NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongCollection();
			Query query = new Query(NoitruGiabuonggiuong.Schema);
			noitruGiabuonggiuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruGiabuonggiuongCollection;
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000C5A28 File Offset: 0x000C3C28
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruGiabuonggiuongCollection FetchByID(object IdGia)
		{
			return new NoitruGiabuonggiuongCollection().Where("id_gia", IdGia).Load();
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000C5A54 File Offset: 0x000C3C54
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruGiabuonggiuongCollection FetchByQuery(Query qry)
		{
			NoitruGiabuonggiuongCollection noitruGiabuonggiuongCollection = new NoitruGiabuonggiuongCollection();
			noitruGiabuonggiuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruGiabuonggiuongCollection;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000C5A7C File Offset: 0x000C3C7C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdGia)
		{
			return ActiveRecord<NoitruGiabuonggiuong>.Delete(IdGia) == 1;
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000C5A98 File Offset: 0x000C3C98
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdGia)
		{
			return ActiveRecord<NoitruGiabuonggiuong>.Destroy(IdGia) == 1;
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000C5AB4 File Offset: 0x000C3CB4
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

		// Token: 0x060033FE RID: 13310 RVA: 0x000C5B50 File Offset: 0x000C3D50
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

		// Token: 0x04000AEE RID: 2798
		private NoitruGiabuonggiuong thisSchemaLoad = new NoitruGiabuonggiuong();

		// Token: 0x04000AEF RID: 2799
		private string userName = string.Empty;
	}
}
