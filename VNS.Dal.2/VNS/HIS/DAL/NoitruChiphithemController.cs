using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000175 RID: 373
	[DataObject]
	public class NoitruChiphithemController
	{
		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x000C193C File Offset: 0x000BFB3C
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

		// Token: 0x060032BD RID: 12989 RVA: 0x000C19AC File Offset: 0x000BFBAC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruChiphithemCollection FetchAll()
		{
			NoitruChiphithemCollection noitruChiphithemCollection = new NoitruChiphithemCollection();
			Query query = new Query(NoitruChiphithem.Schema);
			noitruChiphithemCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruChiphithemCollection;
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x000C19E0 File Offset: 0x000BFBE0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruChiphithemCollection FetchByID(object Id)
		{
			return new NoitruChiphithemCollection().Where("Id", Id).Load();
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000C1A0C File Offset: 0x000BFC0C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruChiphithemCollection FetchByQuery(Query qry)
		{
			NoitruChiphithemCollection noitruChiphithemCollection = new NoitruChiphithemCollection();
			noitruChiphithemCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruChiphithemCollection;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000C1A34 File Offset: 0x000BFC34
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruChiphithem>.Delete(Id) == 1;
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x000C1A50 File Offset: 0x000BFC50
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruChiphithem>.Destroy(Id) == 1;
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x000C1A6C File Offset: 0x000BFC6C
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

		// Token: 0x060032C3 RID: 12995 RVA: 0x000C1B08 File Offset: 0x000BFD08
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

		// Token: 0x04000ABE RID: 2750
		private NoitruChiphithem thisSchemaLoad = new NoitruChiphithem();

		// Token: 0x04000ABF RID: 2751
		private string userName = string.Empty;
	}
}
