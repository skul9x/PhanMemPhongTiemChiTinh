using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000109 RID: 265
	[DataObject]
	public class NoitruPhieudinhduongController
	{
		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x000846B8 File Offset: 0x000828B8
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

		// Token: 0x060022DD RID: 8925 RVA: 0x00084728 File Offset: 0x00082928
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhieudinhduongCollection FetchAll()
		{
			NoitruPhieudinhduongCollection noitruPhieudinhduongCollection = new NoitruPhieudinhduongCollection();
			Query query = new Query(NoitruPhieudinhduong.Schema);
			noitruPhieudinhduongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhieudinhduongCollection;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x0008475C File Offset: 0x0008295C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudinhduongCollection FetchByID(object Id)
		{
			return new NoitruPhieudinhduongCollection().Where("Id", Id).Load();
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x00084788 File Offset: 0x00082988
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudinhduongCollection FetchByQuery(Query qry)
		{
			NoitruPhieudinhduongCollection noitruPhieudinhduongCollection = new NoitruPhieudinhduongCollection();
			noitruPhieudinhduongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhieudinhduongCollection;
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000847B0 File Offset: 0x000829B0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruPhieudinhduong>.Delete(Id) == 1;
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000847CC File Offset: 0x000829CC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruPhieudinhduong>.Destroy(Id) == 1;
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000847E8 File Offset: 0x000829E8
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

		// Token: 0x060022E3 RID: 8931 RVA: 0x0008483C File Offset: 0x00082A3C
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

		// Token: 0x04000751 RID: 1873
		private NoitruPhieudinhduong thisSchemaLoad = new NoitruPhieudinhduong();

		// Token: 0x04000752 RID: 1874
		private string userName = string.Empty;
	}
}
