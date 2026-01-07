using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000292 RID: 658
	[DataObject]
	public class TThuockhoController
	{
		// Token: 0x17001B95 RID: 7061
		// (get) Token: 0x06005157 RID: 20823 RVA: 0x00143434 File Offset: 0x00141634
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

		// Token: 0x06005158 RID: 20824 RVA: 0x001434A4 File Offset: 0x001416A4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThuockhoCollection FetchAll()
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoCollection();
			Query query = new Query(TThuockho.Schema);
			tthuockhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthuockhoCollection;
		}

		// Token: 0x06005159 RID: 20825 RVA: 0x001434D8 File Offset: 0x001416D8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuockhoCollection FetchByID(object IdThuockho)
		{
			return new TThuockhoCollection().Where("id_thuockho", IdThuockho).Load();
		}

		// Token: 0x0600515A RID: 20826 RVA: 0x00143504 File Offset: 0x00141704
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuockhoCollection FetchByQuery(Query qry)
		{
			TThuockhoCollection tthuockhoCollection = new TThuockhoCollection();
			tthuockhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthuockhoCollection;
		}

		// Token: 0x0600515B RID: 20827 RVA: 0x0014352C File Offset: 0x0014172C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuockho)
		{
			return ActiveRecord<TThuockho>.Delete(IdThuockho) == 1;
		}

		// Token: 0x0600515C RID: 20828 RVA: 0x00143548 File Offset: 0x00141748
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuockho)
		{
			return ActiveRecord<TThuockho>.Destroy(IdThuockho) == 1;
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x00143564 File Offset: 0x00141764
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdKho, int IdThuoc, DateTime NgayHethan, decimal GiaNhap, decimal GiaBan, decimal SoLuong, decimal Vat, string SoLo, string MaNhacungcap, int? SttBan, long? IdChuyen, DateTime? NgayNhap, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? ChophepKetutruc, byte? ChophepKedon, string KieuThuocvattu, string SoDky, string SoQdinhthau)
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

		// Token: 0x0600515E RID: 20830 RVA: 0x00143638 File Offset: 0x00141838
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdThuockho, int IdKho, int IdThuoc, DateTime NgayHethan, decimal GiaNhap, decimal GiaBan, decimal SoLuong, decimal Vat, string SoLo, string MaNhacungcap, int? SttBan, long? IdChuyen, DateTime? NgayNhap, decimal? GiaBhyt, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, byte? ChophepKetutruc, byte? ChophepKedon, string KieuThuocvattu, string SoDky, string SoQdinhthau)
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

		// Token: 0x04000EE8 RID: 3816
		private TThuockho thisSchemaLoad = new TThuockho();

		// Token: 0x04000EE9 RID: 3817
		private string userName = string.Empty;
	}
}
