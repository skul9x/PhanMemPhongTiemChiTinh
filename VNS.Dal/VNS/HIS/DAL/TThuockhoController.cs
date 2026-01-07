using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FA RID: 506
	[DataObject]
	public class TThuockhoController
	{
		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x000E81D8 File Offset: 0x000E63D8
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

		// Token: 0x06003BF8 RID: 15352 RVA: 0x000E8248 File Offset: 0x000E6448
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThuockhoCollection FetchAll()
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoCollection();
			Query query = new Query(TThuockho.Schema);
			tthuockhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthuockhoCollection;
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x000E827C File Offset: 0x000E647C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuockhoCollection FetchByID(object IdThuockho)
		{
			return new TThuockhoCollection().Where("id_thuockho", IdThuockho).Load();
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x000E82A8 File Offset: 0x000E64A8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuockhoCollection FetchByQuery(Query qry)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoCollection();
			tthuockhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthuockhoCollection;
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x000E82D0 File Offset: 0x000E64D0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuockho)
		{
			return ActiveRecord<TThuockho>.Delete(IdThuockho) == 1;
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x000E82EC File Offset: 0x000E64EC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuockho)
		{
			return ActiveRecord<TThuockho>.Destroy(IdThuockho) == 1;
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x000E8308 File Offset: 0x000E6508
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdKho, int IdThuoc, DateTime NgayHethan, decimal GiaNhap, decimal GiaBan, int SoLuong, decimal Vat, string SoLo, string MaNhacungcap, int? SttBan, long? IdChuyen, DateTime? NgayNhap, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? ChophepKetutruc, byte? ChophepKedon, string KieuThuocvattu, string SoDky, string SoQdinhthau)
		{
			new TThuockho
			{
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				NgayHethan = NgayHethan,
				GiaNhap = GiaNhap,
				GiaBan = GiaBan,
				SoLuong = SoLuong,
				Vat = Vat,
				SoLo = SoLo,
				MaNhacungcap = MaNhacungcap,
				SttBan = SttBan,
				IdChuyen = IdChuyen,
				NgayNhap = NgayNhap,
				GiaBhyt = GiaBhyt,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				ChophepKetutruc = ChophepKetutruc,
				ChophepKedon = ChophepKedon,
				KieuThuocvattu = KieuThuocvattu,
				SoDky = SoDky,
				SoQdinhthau = SoQdinhthau
			}.Save(this.UserName);
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x000E83DC File Offset: 0x000E65DC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdThuockho, int IdKho, int IdThuoc, DateTime NgayHethan, decimal GiaNhap, decimal GiaBan, int SoLuong, decimal Vat, string SoLo, string MaNhacungcap, int? SttBan, long? IdChuyen, DateTime? NgayNhap, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? ChophepKetutruc, byte? ChophepKedon, string KieuThuocvattu, string SoDky, string SoQdinhthau)
		{
			TThuockho tthuockho = new TThuockho();
			tthuockho.MarkOld();
			tthuockho.IsLoaded = true;
			tthuockho.IdThuockho = IdThuockho;
			tthuockho.IdKho = IdKho;
			tthuockho.IdThuoc = IdThuoc;
			tthuockho.NgayHethan = NgayHethan;
			tthuockho.GiaNhap = GiaNhap;
			tthuockho.GiaBan = GiaBan;
			tthuockho.SoLuong = SoLuong;
			tthuockho.Vat = Vat;
			tthuockho.SoLo = SoLo;
			tthuockho.MaNhacungcap = MaNhacungcap;
			tthuockho.SttBan = SttBan;
			tthuockho.IdChuyen = IdChuyen;
			tthuockho.NgayNhap = NgayNhap;
			tthuockho.GiaBhyt = GiaBhyt;
			tthuockho.PhuthuDungtuyen = PhuthuDungtuyen;
			tthuockho.PhuthuTraituyen = PhuthuTraituyen;
			tthuockho.ChophepKetutruc = ChophepKetutruc;
			tthuockho.ChophepKedon = ChophepKedon;
			tthuockho.KieuThuocvattu = KieuThuocvattu;
			tthuockho.SoDky = SoDky;
			tthuockho.SoQdinhthau = SoQdinhthau;
			tthuockho.Save(this.UserName);
		}

		// Token: 0x04000AA4 RID: 2724
		private TThuockho thisSchemaLoad = new TThuockho();

		// Token: 0x04000AA5 RID: 2725
		private string userName = string.Empty;
	}
}
