using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014D RID: 333
	[DataObject]
	public class LDulieuDkController
	{
		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06002CDC RID: 11484 RVA: 0x000AAB08 File Offset: 0x000A8D08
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

		// Token: 0x06002CDD RID: 11485 RVA: 0x000AAB78 File Offset: 0x000A8D78
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public LDulieuDkCollection FetchAll()
		{
			LDulieuDkCollection ldulieuDkCollection = new LDulieuDkCollection();
			Query query = new Query(LDulieuDk.Schema);
			ldulieuDkCollection.LoadAndCloseReader(query.ExecuteReader());
			return ldulieuDkCollection;
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000AABAC File Offset: 0x000A8DAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public LDulieuDkCollection FetchByID(object IdDuLieuDk)
		{
			return new LDulieuDkCollection().Where("ID_DuLieu_DK", IdDuLieuDk).Load();
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000AABD8 File Offset: 0x000A8DD8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public LDulieuDkCollection FetchByQuery(Query qry)
		{
			LDulieuDkCollection ldulieuDkCollection = new LDulieuDkCollection();
			ldulieuDkCollection.LoadAndCloseReader(qry.ExecuteReader());
			return ldulieuDkCollection;
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000AAC00 File Offset: 0x000A8E00
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDuLieuDk)
		{
			return ActiveRecord<LDulieuDk>.Delete(IdDuLieuDk) == 1;
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000AAC1C File Offset: 0x000A8E1C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDuLieuDk)
		{
			return ActiveRecord<LDulieuDk>.Destroy(IdDuLieuDk) == 1;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000AAC38 File Offset: 0x000A8E38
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

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000AACB0 File Offset: 0x000A8EB0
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

		// Token: 0x04000987 RID: 2439
		private LDulieuDk thisSchemaLoad = new LDulieuDk();

		// Token: 0x04000988 RID: 2440
		private string userName = string.Empty;
	}
}
