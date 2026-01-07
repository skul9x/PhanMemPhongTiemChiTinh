using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000115 RID: 277
	[DataObject]
	public class NoitruTamungController
	{
		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x00089B50 File Offset: 0x00087D50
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

		// Token: 0x06002457 RID: 9303 RVA: 0x00089BC0 File Offset: 0x00087DC0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruTamungCollection FetchAll()
		{
			NoitruTamungCollection noitruTamungCollection = new NoitruTamungCollection();
			Query query = new Query(NoitruTamung.Schema);
			noitruTamungCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruTamungCollection;
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x00089BF4 File Offset: 0x00087DF4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruTamungCollection FetchByID(object Id)
		{
			return new NoitruTamungCollection().Where("id", Id).Load();
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x00089C20 File Offset: 0x00087E20
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruTamungCollection FetchByQuery(Query qry)
		{
			NoitruTamungCollection noitruTamungCollection = new NoitruTamungCollection();
			noitruTamungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruTamungCollection;
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x00089C48 File Offset: 0x00087E48
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruTamung>.Delete(Id) == 1;
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x00089C64 File Offset: 0x00087E64
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruTamung>.Destroy(Id) == 1;
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00089C80 File Offset: 0x00087E80
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, decimal? SoTien, byte TrangThai, DateTime? NgayTamung, byte? KieuTamung, string MotaThem, int? IdTnv, string NguoiSua, DateTime? NgaySua, string NguoiTao, DateTime NgayTao, short? IdKhoanoitru, long? IdBuonggiuong, int? IdBuong, int? IdGiuong, byte? Noitru, long? IdTamung)
		{
			new NoitruTamung
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				SoTien = SoTien,
				TrangThai = TrangThai,
				NgayTamung = NgayTamung,
				KieuTamung = KieuTamung,
				MotaThem = MotaThem,
				IdTnv = IdTnv,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				IdKhoanoitru = IdKhoanoitru,
				IdBuonggiuong = IdBuonggiuong,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				Noitru = Noitru,
				IdTamung = IdTamung
			}.Save(this.UserName);
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00089D40 File Offset: 0x00087F40
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, decimal? SoTien, byte TrangThai, DateTime? NgayTamung, byte? KieuTamung, string MotaThem, int? IdTnv, string NguoiSua, DateTime? NgaySua, string NguoiTao, DateTime NgayTao, short? IdKhoanoitru, long? IdBuonggiuong, int? IdBuong, int? IdGiuong, byte? Noitru, long? IdTamung)
		{
			NoitruTamung noitruTamung = new NoitruTamung();
			noitruTamung.MarkOld();
			noitruTamung.IsLoaded = true;
			noitruTamung.Id = Id;
			noitruTamung.IdBenhnhan = IdBenhnhan;
			noitruTamung.MaLuotkham = MaLuotkham;
			noitruTamung.SoTien = SoTien;
			noitruTamung.TrangThai = TrangThai;
			noitruTamung.NgayTamung = NgayTamung;
			noitruTamung.KieuTamung = KieuTamung;
			noitruTamung.MotaThem = MotaThem;
			noitruTamung.IdTnv = IdTnv;
			noitruTamung.NguoiSua = NguoiSua;
			noitruTamung.NgaySua = NgaySua;
			noitruTamung.NguoiTao = NguoiTao;
			noitruTamung.NgayTao = NgayTao;
			noitruTamung.IdKhoanoitru = IdKhoanoitru;
			noitruTamung.IdBuonggiuong = IdBuonggiuong;
			noitruTamung.IdBuong = IdBuong;
			noitruTamung.IdGiuong = IdGiuong;
			noitruTamung.Noitru = Noitru;
			noitruTamung.IdTamung = IdTamung;
			noitruTamung.Save(this.UserName);
		}

		// Token: 0x04000796 RID: 1942
		private NoitruTamung thisSchemaLoad = new NoitruTamung();

		// Token: 0x04000797 RID: 1943
		private string userName = string.Empty;
	}
}
