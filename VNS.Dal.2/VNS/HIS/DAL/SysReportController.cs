using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020A RID: 522
	[DataObject]
	public class SysReportController
	{
		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x06004303 RID: 17155 RVA: 0x00113ABC File Offset: 0x00111CBC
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

		// Token: 0x06004304 RID: 17156 RVA: 0x00113B2C File Offset: 0x00111D2C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysReportCollection FetchAll()
		{
			SysReportCollection sysReportCollection = new SysReportCollection();
			Query query = new Query(SysReport.Schema);
			sysReportCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysReportCollection;
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x00113B60 File Offset: 0x00111D60
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysReportCollection FetchByID(object MaBaocao)
		{
			return new SysReportCollection().Where("ma_baocao", MaBaocao).Load();
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x00113B8C File Offset: 0x00111D8C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysReportCollection FetchByQuery(Query qry)
		{
			SysReportCollection sysReportCollection = new SysReportCollection();
			sysReportCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysReportCollection;
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x00113BB4 File Offset: 0x00111DB4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaBaocao)
		{
			return ActiveRecord<SysReport>.Delete(MaBaocao) == 1;
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x00113BD0 File Offset: 0x00111DD0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaBaocao)
		{
			return ActiveRecord<SysReport>.Destroy(MaBaocao) == 1;
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x00113BEC File Offset: 0x00111DEC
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

		// Token: 0x0600430A RID: 17162 RVA: 0x00113C70 File Offset: 0x00111E70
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

		// Token: 0x04000CAA RID: 3242
		private SysReport thisSchemaLoad = new SysReport();

		// Token: 0x04000CAB RID: 3243
		private string userName = string.Empty;
	}
}
