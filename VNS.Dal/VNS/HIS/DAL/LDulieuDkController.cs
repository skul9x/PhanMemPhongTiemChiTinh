using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E9 RID: 233
	[DataObject]
	public class LDulieuDkController
	{
		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06001ECE RID: 7886 RVA: 0x0007585C File Offset: 0x00073A5C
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

		// Token: 0x06001ECF RID: 7887 RVA: 0x000758CC File Offset: 0x00073ACC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public LDulieuDkCollection FetchAll()
		{
			LDulieuDkCollection ldulieuDkCollection = new LDulieuDkCollection();
			Query query = new Query(LDulieuDk.Schema);
			ldulieuDkCollection.LoadAndCloseReader(query.ExecuteReader());
			return ldulieuDkCollection;
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x00075900 File Offset: 0x00073B00
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public LDulieuDkCollection FetchByID(object IdDuLieuDk)
		{
			return new LDulieuDkCollection().Where("ID_DuLieu_DK", IdDuLieuDk).Load();
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x0007592C File Offset: 0x00073B2C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public LDulieuDkCollection FetchByQuery(Query qry)
		{
			LDulieuDkCollection ldulieuDkCollection = new LDulieuDkCollection();
			ldulieuDkCollection.LoadAndCloseReader(qry.ExecuteReader());
			return ldulieuDkCollection;
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x00075954 File Offset: 0x00073B54
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDuLieuDk)
		{
			return ActiveRecord<LDulieuDk>.Delete(IdDuLieuDk) == 1;
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x00075970 File Offset: 0x00073B70
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDuLieuDk)
		{
			return ActiveRecord<LDulieuDk>.Destroy(IdDuLieuDk) == 1;
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x0007598C File Offset: 0x00073B8C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? ThuTuIn, string TenKq, string TenThongSo, string DonVi, string TbNam, string TbNu, int? ChoPhepHienThi, int? ChoPhepIn, string GhiChu, int? IdLoaiXn)
		{
			new LDulieuDk
			{
				ThuTuIn = ThuTuIn,
				TenKq = TenKq,
				TenThongSo = TenThongSo,
				DonVi = DonVi,
				TbNam = TbNam,
				TbNu = TbNu,
				ChoPhepHienThi = ChoPhepHienThi,
				ChoPhepIn = ChoPhepIn,
				GhiChu = GhiChu,
				IdLoaiXn = IdLoaiXn
			}.Save(this.UserName);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00075A04 File Offset: 0x00073C04
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdDuLieuDk, int? ThuTuIn, string TenKq, string TenThongSo, string DonVi, string TbNam, string TbNu, int? ChoPhepHienThi, int? ChoPhepIn, string GhiChu, int? IdLoaiXn)
		{
			LDulieuDk ldulieuDk = new LDulieuDk();
			ldulieuDk.MarkOld();
			ldulieuDk.IsLoaded = true;
			ldulieuDk.IdDuLieuDk = IdDuLieuDk;
			ldulieuDk.ThuTuIn = ThuTuIn;
			ldulieuDk.TenKq = TenKq;
			ldulieuDk.TenThongSo = TenThongSo;
			ldulieuDk.DonVi = DonVi;
			ldulieuDk.TbNam = TbNam;
			ldulieuDk.TbNu = TbNu;
			ldulieuDk.ChoPhepHienThi = ChoPhepHienThi;
			ldulieuDk.ChoPhepIn = ChoPhepIn;
			ldulieuDk.GhiChu = GhiChu;
			ldulieuDk.IdLoaiXn = IdLoaiXn;
			ldulieuDk.Save(this.UserName);
		}

		// Token: 0x0400068F RID: 1679
		private LDulieuDk thisSchemaLoad = new LDulieuDk();

		// Token: 0x04000690 RID: 1680
		private string userName = string.Empty;
	}
}
