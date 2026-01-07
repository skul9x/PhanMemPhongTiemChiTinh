using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017A RID: 378
	[DataObject]
	public class SysReportController
	{
		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000BA054 File Offset: 0x000B8254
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

		// Token: 0x06002E3E RID: 11838 RVA: 0x000BA0C4 File Offset: 0x000B82C4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysReportCollection FetchAll()
		{
			SysReportCollection sysReportCollection = new SysReportCollection();
			Query query = new Query(SysReport.Schema);
			sysReportCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysReportCollection;
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000BA0F8 File Offset: 0x000B82F8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysReportCollection FetchByID(object MaBaocao)
		{
			return new SysReportCollection().Where("ma_baocao", MaBaocao).Load();
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x000BA124 File Offset: 0x000B8324
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysReportCollection FetchByQuery(Query qry)
		{
			SysReportCollection sysReportCollection = new SysReportCollection();
			sysReportCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysReportCollection;
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x000BA14C File Offset: 0x000B834C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaBaocao)
		{
			return ActiveRecord<SysReport>.Delete(MaBaocao) == 1;
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x000BA168 File Offset: 0x000B8368
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaBaocao)
		{
			return ActiveRecord<SysReport>.Destroy(MaBaocao) == 1;
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000BA184 File Offset: 0x000B8384
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaBaocao, string MaNhom, string TieuDe, string FileRieng, string FileChuan, string MoTa, short? PrintNumber, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new SysReport
			{
				MaBaocao = MaBaocao,
				MaNhom = MaNhom,
				TieuDe = TieuDe,
				FileRieng = FileRieng,
				FileChuan = FileChuan,
				MoTa = MoTa,
				PrintNumber = PrintNumber,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x000BA208 File Offset: 0x000B8408
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaBaocao, string MaNhom, string TieuDe, string FileRieng, string FileChuan, string MoTa, short? PrintNumber, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			SysReport sysReport = new SysReport();
			sysReport.MarkOld();
			sysReport.IsLoaded = true;
			sysReport.MaBaocao = MaBaocao;
			sysReport.MaNhom = MaNhom;
			sysReport.TieuDe = TieuDe;
			sysReport.FileRieng = FileRieng;
			sysReport.FileChuan = FileChuan;
			sysReport.MoTa = MoTa;
			sysReport.PrintNumber = PrintNumber;
			sysReport.NguoiTao = NguoiTao;
			sysReport.NgayTao = NgayTao;
			sysReport.NguoiSua = NguoiSua;
			sysReport.NgaySua = NgaySua;
			sysReport.Save(this.UserName);
		}

		// Token: 0x04000873 RID: 2163
		private SysReport thisSchemaLoad = new SysReport();

		// Token: 0x04000874 RID: 2164
		private string userName = string.Empty;
	}
}
