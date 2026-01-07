using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000ED RID: 237
	[DataObject]
	public class NoitruChiphithemController
	{
		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x00076E84 File Offset: 0x00075084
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

		// Token: 0x06001F3B RID: 7995 RVA: 0x00076EF4 File Offset: 0x000750F4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruChiphithemCollection FetchAll()
		{
			NoitruChiphithemCollection noitruChiphithemCollection = new NoitruChiphithemCollection();
			Query query = new Query(NoitruChiphithem.Schema);
			noitruChiphithemCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruChiphithemCollection;
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x00076F28 File Offset: 0x00075128
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruChiphithemCollection FetchByID(object Id)
		{
			return new NoitruChiphithemCollection().Where("Id", Id).Load();
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x00076F54 File Offset: 0x00075154
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruChiphithemCollection FetchByQuery(Query qry)
		{
			NoitruChiphithemCollection noitruChiphithemCollection = new NoitruChiphithemCollection();
			noitruChiphithemCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruChiphithemCollection;
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x00076F7C File Offset: 0x0007517C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruChiphithem>.Delete(Id) == 1;
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x00076F98 File Offset: 0x00075198
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruChiphithem>.Destroy(Id) == 1;
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x00076FB4 File Offset: 0x000751B4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string MaChiphi, int SoLuong, decimal DonGia, decimal BnhanChitra, decimal? BhytChitra, decimal? PhuThu, DateTime? NgayThanhtoan, byte? TrangthaiThanhtoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new NoitruChiphithem
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MaChiphi = MaChiphi,
				SoLuong = SoLuong,
				DonGia = DonGia,
				BnhanChitra = BnhanChitra,
				BhytChitra = BhytChitra,
				PhuThu = PhuThu,
				NgayThanhtoan = NgayThanhtoan,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x00077050 File Offset: 0x00075250
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, string MaChiphi, int SoLuong, decimal DonGia, decimal BnhanChitra, decimal? BhytChitra, decimal? PhuThu, DateTime? NgayThanhtoan, byte? TrangthaiThanhtoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			NoitruChiphithem noitruChiphithem = new NoitruChiphithem();
			noitruChiphithem.MarkOld();
			noitruChiphithem.IsLoaded = true;
			noitruChiphithem.Id = Id;
			noitruChiphithem.IdBenhnhan = IdBenhnhan;
			noitruChiphithem.MaLuotkham = MaLuotkham;
			noitruChiphithem.MaChiphi = MaChiphi;
			noitruChiphithem.SoLuong = SoLuong;
			noitruChiphithem.DonGia = DonGia;
			noitruChiphithem.BnhanChitra = BnhanChitra;
			noitruChiphithem.BhytChitra = BhytChitra;
			noitruChiphithem.PhuThu = PhuThu;
			noitruChiphithem.NgayThanhtoan = NgayThanhtoan;
			noitruChiphithem.TrangthaiThanhtoan = TrangthaiThanhtoan;
			noitruChiphithem.NguoiTao = NguoiTao;
			noitruChiphithem.NgayTao = NgayTao;
			noitruChiphithem.NguoiSua = NguoiSua;
			noitruChiphithem.NgaySua = NgaySua;
			noitruChiphithem.Save(this.UserName);
		}

		// Token: 0x040006A0 RID: 1696
		private NoitruChiphithem thisSchemaLoad = new NoitruChiphithem();

		// Token: 0x040006A1 RID: 1697
		private string userName = string.Empty;
	}
}
