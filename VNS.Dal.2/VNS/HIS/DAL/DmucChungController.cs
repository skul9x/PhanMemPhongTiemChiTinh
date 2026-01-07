using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000025 RID: 37
	[DataObject]
	public class DmucChungController
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000AF30 File Offset: 0x00009130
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

		// Token: 0x06000333 RID: 819 RVA: 0x0000AFA0 File Offset: 0x000091A0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucChungCollection FetchAll()
		{
			DmucChungCollection dmucChungCollection = new DmucChungCollection();
			Query query = new Query(DmucChung.Schema);
			dmucChungCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucChungCollection;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000AFD4 File Offset: 0x000091D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChungCollection FetchByID(object Ma)
		{
			return new DmucChungCollection().Where("MA", Ma).Load();
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000B000 File Offset: 0x00009200
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChungCollection FetchByQuery(Query qry)
		{
			DmucChungCollection dmucChungCollection = new DmucChungCollection();
			dmucChungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucChungCollection;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000B028 File Offset: 0x00009228
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Ma)
		{
			return ActiveRecord<DmucChung>.Delete(Ma) == 1;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000B044 File Offset: 0x00009244
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Ma)
		{
			return ActiveRecord<DmucChung>.Destroy(Ma) == 1;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000B060 File Offset: 0x00009260
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string Ma, string Loai)
		{
			Query query = new Query(DmucChung.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("Ma", Ma).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000B0A8 File Offset: 0x000092A8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string Ma, string Loai, string Ten, int SttHthi, int TrangThai, byte? TrangthaiMacdinh, string VietTat, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new DmucChung
			{
				Ma = Ma,
				Loai = Loai,
				Ten = Ten,
				SttHthi = SttHthi,
				TrangThai = TrangThai,
				TrangthaiMacdinh = TrangthaiMacdinh,
				VietTat = VietTat,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000B134 File Offset: 0x00009334
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string Ma, string Loai, string Ten, int SttHthi, int TrangThai, byte? TrangthaiMacdinh, string VietTat, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			DmucChung dmucChung = new DmucChung();
			dmucChung.MarkOld();
			dmucChung.IsLoaded = true;
			dmucChung.Ma = Ma;
			dmucChung.Loai = Loai;
			dmucChung.Ten = Ten;
			dmucChung.SttHthi = SttHthi;
			dmucChung.TrangThai = TrangThai;
			dmucChung.TrangthaiMacdinh = TrangthaiMacdinh;
			dmucChung.VietTat = VietTat;
			dmucChung.MotaThem = MotaThem;
			dmucChung.NguoiTao = NguoiTao;
			dmucChung.NgayTao = NgayTao;
			dmucChung.NguoiSua = NguoiSua;
			dmucChung.NgaySua = NgaySua;
			dmucChung.Save(this.UserName);
		}

		// Token: 0x04000126 RID: 294
		private DmucChung thisSchemaLoad = new DmucChung();

		// Token: 0x04000127 RID: 295
		private string userName = string.Empty;
	}
}
