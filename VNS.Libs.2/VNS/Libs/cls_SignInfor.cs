using System;
using System.Data;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000067 RID: 103
	public class cls_SignInfor
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
		public bool _TonTai
		{
			get
			{
				return this.exists;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001C3D0 File Offset: 0x0001A5D0
		public cls_SignInfor()
		{
			this.exists = false;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001C468 File Offset: 0x0001A668
		public cls_SignInfor(string sv_sBieuMau, string sv_sDonVi)
		{
			this.exists = true;
			DataTable dataTable = new DataTable();
			try
			{
				SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(sv_sBieuMau).And(SysTrinhky.Columns.ObjectName).IsEqualTo(globalVariables.UserName);
				dataTable = sqlQuery.ExecuteDataSet().Tables[0];
			}
			catch (Exception ex)
			{
				this.exists = false;
			}
			if (this.exists)
			{
				try
				{
					if (dataTable.Rows.Count > 0)
					{
						this.mv_TEN_BIEUBC = (string)dataTable.Rows[0]["ReportName"];
						try
						{
							this.mv_TEN_DOITUONG = (string)dataTable.Rows[0]["ObjectName"];
						}
						catch (Exception ex)
						{
							this.mv_TEN_DOITUONG = " ";
						}
						try
						{
							this.mv_NOI_DUNG = (string)dataTable.Rows[0][SysTrinhky.Columns.Trinhky];
						}
						catch (Exception ex)
						{
							this.mv_NOI_DUNG = " ";
						}
					}
					else
					{
						this.exists = false;
					}
				}
				catch (Exception ex)
				{
					this.exists = false;
				}
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001C664 File Offset: 0x0001A864
		public cls_SignInfor(ParameterField rpt, string sv_sDonVi, string baoCao, string pv_sContent)
		{
			this.exists = false;
			try
			{
				this.mv_TEN_BIEUBC = baoCao;
				this.mv_TEN_DOITUONG = "txtTrinhky";
				this.mv_NOI_DUNG = pv_sContent.Replace("\"", "");
				this.mv_MA_DVIQLY = sv_sDonVi;
				this.mv_NGAY_CAPNHAT = default(DateTime);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001C750 File Offset: 0x0001A950
		public void updateRPTtoDB(TextObject rpt, string madonvi, string filenane)
		{
			SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.mv_TEN_BIEUBC);
			if (sqlQuery.GetRecordCount() > 0)
			{
				SysTrinhky sysTrinhky = this.CreateTrinhKy();
				new Update(SysTrinhky.Schema).Set(SysTrinhky.Columns.Trinhky).EqualTo(sysTrinhky.Trinhky).Where(SysTrinhky.Columns.ReportName).IsEqualTo(sysTrinhky.ReportName).Execute();
			}
			else
			{
				SysTrinhky sysTrinhky2 = this.CreateTrinhKy();
				sysTrinhky2.IsNew = true;
				sysTrinhky2.Save();
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001C7F0 File Offset: 0x0001A9F0
		public void updateRPTtoDB()
		{
			SysTrinhky sysTrinhky = this.CreateTrinhKy();
			new Delete().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(sysTrinhky.ReportName).And(SysTrinhky.Columns.ObjectName).IsEqualTo(sysTrinhky.ObjectName).Execute();
			sysTrinhky.IsNew = true;
			sysTrinhky.Save();
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001C854 File Offset: 0x0001AA54
		private SysTrinhky CreateTrinhKy()
		{
			return new SysTrinhky
			{
				Trinhky = this.mv_NOI_DUNG,
				ReportName = this.mv_TEN_BIEUBC,
				ObjectName = globalVariables.UserName
			};
		}

		// Token: 0x040002ED RID: 749
		public string mv_TEN_BIEUBC = "";

		// Token: 0x040002EE RID: 750
		public string mv_TEN_DOITUONG = "";

		// Token: 0x040002EF RID: 751
		public int mv_CHIEU_RONG = 0;

		// Token: 0x040002F0 RID: 752
		public int mv_CHIEU_DAI = 0;

		// Token: 0x040002F1 RID: 753
		public int mv_TOADO_DOC = 0;

		// Token: 0x040002F2 RID: 754
		public int mv_TOADO_NGANG = 0;

		// Token: 0x040002F3 RID: 755
		public string mv_FONT_CHU = "Arial";

		// Token: 0x040002F4 RID: 756
		public int mv_CO_CHU = 12;

		// Token: 0x040002F5 RID: 757
		public string mv_KIEU_CHU = "Regular";

		// Token: 0x040002F6 RID: 758
		public string mv_NOI_DUNG = "";

		// Token: 0x040002F7 RID: 759
		public string mv_MA_DVIQLY = "";

		// Token: 0x040002F8 RID: 760
		public DateTime mv_NGAY_CAPNHAT = default(DateTime);

		// Token: 0x040002F9 RID: 761
		private bool exists = false;
	}
}
