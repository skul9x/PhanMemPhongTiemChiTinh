using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000191 RID: 401
	[DataObject]
	public class NoitruPhieudinhduongController
	{
		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x06003667 RID: 13927 RVA: 0x000CF46C File Offset: 0x000CD66C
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

		// Token: 0x06003668 RID: 13928 RVA: 0x000CF4DC File Offset: 0x000CD6DC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhieudinhduongCollection FetchAll()
		{
			NoitruPhieudinhduongCollection noitruPhieudinhduongCollection = new NoitruPhieudinhduongCollection();
			Query query = new Query(NoitruPhieudinhduong.Schema);
			noitruPhieudinhduongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhieudinhduongCollection;
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x000CF510 File Offset: 0x000CD710
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudinhduongCollection FetchByID(object Id)
		{
			return new NoitruPhieudinhduongCollection().Where("Id", Id).Load();
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x000CF53C File Offset: 0x000CD73C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudinhduongCollection FetchByQuery(Query qry)
		{
			NoitruPhieudinhduongCollection noitruPhieudinhduongCollection = new NoitruPhieudinhduongCollection();
			noitruPhieudinhduongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhieudinhduongCollection;
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x000CF564 File Offset: 0x000CD764
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruPhieudinhduong>.Delete(Id) == 1;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x000CF580 File Offset: 0x000CD780
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruPhieudinhduong>.Destroy(Id) == 1;
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x000CF59C File Offset: 0x000CD79C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(DateTime NgayLap, long? IdPhieudieutri, string MaHoly, string MaDinhduong, DateTime NgayTao, string NguoiTao)
		{
			new NoitruPhieudinhduong
			{
				NgayLap = NgayLap,
				IdPhieudieutri = IdPhieudieutri,
				MaHoly = MaHoly,
				MaDinhduong = MaDinhduong,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao
			}.Save(this.UserName);
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x000CF5F0 File Offset: 0x000CD7F0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, DateTime NgayLap, long? IdPhieudieutri, string MaHoly, string MaDinhduong, DateTime NgayTao, string NguoiTao)
		{
			NoitruPhieudinhduong noitruPhieudinhduong = new NoitruPhieudinhduong();
			noitruPhieudinhduong.MarkOld();
			noitruPhieudinhduong.IsLoaded = true;
			noitruPhieudinhduong.Id = Id;
			noitruPhieudinhduong.NgayLap = NgayLap;
			noitruPhieudinhduong.IdPhieudieutri = IdPhieudieutri;
			noitruPhieudinhduong.MaHoly = MaHoly;
			noitruPhieudinhduong.MaDinhduong = MaDinhduong;
			noitruPhieudinhduong.NgayTao = NgayTao;
			noitruPhieudinhduong.NguoiTao = NguoiTao;
			noitruPhieudinhduong.Save(this.UserName);
		}

		// Token: 0x04000B72 RID: 2930
		private NoitruPhieudinhduong thisSchemaLoad = new NoitruPhieudinhduong();

		// Token: 0x04000B73 RID: 2931
		private string userName = string.Empty;
	}
}
