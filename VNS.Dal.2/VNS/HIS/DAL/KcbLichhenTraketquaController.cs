using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E5 RID: 229
	[DataObject]
	public class KcbLichhenTraketquaController
	{
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06001F1E RID: 7966 RVA: 0x00077600 File Offset: 0x00075800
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

		// Token: 0x06001F1F RID: 7967 RVA: 0x00077670 File Offset: 0x00075870
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLichhenTraketquaCollection FetchAll()
		{
			KcbLichhenTraketquaCollection kcbLichhenTraketquaCollection = new KcbLichhenTraketquaCollection();
			Query query = new Query(KcbLichhenTraketqua.Schema);
			kcbLichhenTraketquaCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLichhenTraketquaCollection;
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x000776A4 File Offset: 0x000758A4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichhenTraketquaCollection FetchByID(object Id)
		{
			return new KcbLichhenTraketquaCollection().Where("id", Id).Load();
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x000776D0 File Offset: 0x000758D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichhenTraketquaCollection FetchByQuery(Query qry)
		{
			KcbLichhenTraketquaCollection kcbLichhenTraketquaCollection = new KcbLichhenTraketquaCollection();
			kcbLichhenTraketquaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLichhenTraketquaCollection;
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x000776F8 File Offset: 0x000758F8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbLichhenTraketqua>.Delete(Id) == 1;
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x00077714 File Offset: 0x00075914
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbLichhenTraketqua>.Destroy(Id) == 1;
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x00077730 File Offset: 0x00075930
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, long IdBenhnhan, DateTime? NgayGuimau, DateTime? NgayHen, string NguoiHen, string PhuongthucTra, string Noidung, string Ghichu)
		{
			new KcbLichhenTraketqua
			{
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				NgayGuimau = NgayGuimau,
				NgayHen = NgayHen,
				NguoiHen = NguoiHen,
				PhuongthucTra = PhuongthucTra,
				Noidung = Noidung,
				Ghichu = Ghichu
			}.Save(this.UserName);
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x00077798 File Offset: 0x00075998
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string MaLuotkham, long IdBenhnhan, DateTime? NgayGuimau, DateTime? NgayHen, string NguoiHen, string PhuongthucTra, string Noidung, string Ghichu)
		{
			KcbLichhenTraketqua kcbLichhenTraketqua = new KcbLichhenTraketqua();
			kcbLichhenTraketqua.MarkOld();
			kcbLichhenTraketqua.IsLoaded = true;
			kcbLichhenTraketqua.Id = Id;
			kcbLichhenTraketqua.MaLuotkham = MaLuotkham;
			kcbLichhenTraketqua.IdBenhnhan = IdBenhnhan;
			kcbLichhenTraketqua.NgayGuimau = NgayGuimau;
			kcbLichhenTraketqua.NgayHen = NgayHen;
			kcbLichhenTraketqua.NguoiHen = NguoiHen;
			kcbLichhenTraketqua.PhuongthucTra = PhuongthucTra;
			kcbLichhenTraketqua.Noidung = Noidung;
			kcbLichhenTraketqua.Ghichu = Ghichu;
			kcbLichhenTraketqua.Save(this.UserName);
		}

		// Token: 0x040006E1 RID: 1761
		private KcbLichhenTraketqua thisSchemaLoad = new KcbLichhenTraketqua();

		// Token: 0x040006E2 RID: 1762
		private string userName = string.Empty;
	}
}
