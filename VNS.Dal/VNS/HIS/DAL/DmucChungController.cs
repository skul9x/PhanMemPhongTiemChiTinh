using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000021 RID: 33
	[DataObject]
	public class DmucChungController
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000948C File Offset: 0x0000768C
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

		// Token: 0x060002A0 RID: 672 RVA: 0x000094FC File Offset: 0x000076FC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucChungCollection FetchAll()
		{
			DmucChungCollection dmucChungCollection = new DmucChungCollection();
			Query query = new Query(DmucChung.Schema);
			dmucChungCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucChungCollection;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00009530 File Offset: 0x00007730
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChungCollection FetchByID(object Ma)
		{
			return new DmucChungCollection().Where("MA", Ma).Load();
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000955C File Offset: 0x0000775C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChungCollection FetchByQuery(Query qry)
		{
			DmucChungCollection dmucChungCollection = new DmucChungCollection();
			dmucChungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucChungCollection;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00009584 File Offset: 0x00007784
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Ma)
		{
			return ActiveRecord<DmucChung>.Delete(Ma) == 1;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000095A0 File Offset: 0x000077A0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Ma)
		{
			return ActiveRecord<DmucChung>.Destroy(Ma) == 1;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x000095BC File Offset: 0x000077BC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string Ma, string Loai)
		{
			Query query = new Query(DmucChung.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("Ma", Ma).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00009604 File Offset: 0x00007804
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

		// Token: 0x060002A7 RID: 679 RVA: 0x00009690 File Offset: 0x00007890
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

		// Token: 0x040000E2 RID: 226
		private DmucChung thisSchemaLoad = new DmucChung();

		// Token: 0x040000E3 RID: 227
		private string userName = string.Empty;
	}
}
