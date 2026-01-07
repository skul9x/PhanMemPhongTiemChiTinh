using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019D RID: 413
	[DataObject]
	public class NoitruTamungController
	{
		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x060037E4 RID: 14308 RVA: 0x000D4A0C File Offset: 0x000D2C0C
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

		// Token: 0x060037E5 RID: 14309 RVA: 0x000D4A7C File Offset: 0x000D2C7C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruTamungCollection FetchAll()
		{
			NoitruTamungCollection noitruTamungCollection = new NoitruTamungCollection();
			Query query = new Query(NoitruTamung.Schema);
			noitruTamungCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruTamungCollection;
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x000D4AB0 File Offset: 0x000D2CB0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruTamungCollection FetchByID(object Id)
		{
			return new NoitruTamungCollection().Where("id", Id).Load();
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x000D4ADC File Offset: 0x000D2CDC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruTamungCollection FetchByQuery(Query qry)
		{
			NoitruTamungCollection noitruTamungCollection = new NoitruTamungCollection();
			noitruTamungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruTamungCollection;
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x000D4B04 File Offset: 0x000D2D04
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruTamung>.Delete(Id) == 1;
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x000D4B20 File Offset: 0x000D2D20
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruTamung>.Destroy(Id) == 1;
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x000D4B3C File Offset: 0x000D2D3C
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

		// Token: 0x060037EB RID: 14315 RVA: 0x000D4BFC File Offset: 0x000D2DFC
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

		// Token: 0x04000BB8 RID: 3000
		private NoitruTamung thisSchemaLoad = new NoitruTamung();

		// Token: 0x04000BB9 RID: 3001
		private string userName = string.Empty;
	}
}
