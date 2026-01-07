using System;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000032 RID: 50
	public class cls_SignInfor
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00010904 File Offset: 0x0000EB04
		public bool _TonTai
		{
			get
			{
				return this.exists;
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0001091C File Offset: 0x0000EB1C
		public cls_SignInfor()
		{
			this.exists = false;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000109B4 File Offset: 0x0000EBB4
		public cls_SignInfor(string sv_sBieuMau, string sv_sDonVi)
		{
			this.exists = true;
			SqlCommand sqlCommand = new SqlCommand();
			DataTable dataTable = new DataTable();
			try
			{
				SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(sv_sBieuMau);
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

		// Token: 0x060001A5 RID: 421 RVA: 0x00010BA4 File Offset: 0x0000EDA4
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

		// Token: 0x060001A6 RID: 422 RVA: 0x00010C90 File Offset: 0x0000EE90
		public void updateRPTtoDB(TextObject rpt, string madonvi, string filenane)
		{
			SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.mv_TEN_BIEUBC).And(SysTrinhky.Columns.ObjectName).IsEqualTo(globalVariables.UserName);
			if (sqlQuery.GetRecordCount() > 0)
			{
				SysTrinhky sysTrinhky = this.CreateTrinhKy();
				new Update(SysTrinhky.Schema).Set(SysTrinhky.Columns.Trinhky).EqualTo(sysTrinhky.Trinhky).Where(SysTrinhky.Columns.ObjectName).IsEqualTo(sysTrinhky.ObjectName).And(SysTrinhky.Columns.ReportName).IsEqualTo(sysTrinhky.ReportName).Execute();
			}
			else
			{
				SysTrinhky sysTrinhky2 = this.CreateTrinhKy();
				sysTrinhky2.IsNew = true;
				sysTrinhky2.Save();
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00010D5C File Offset: 0x0000EF5C
		public void updateRPTtoDB()
		{
			SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.mv_TEN_BIEUBC).And(SysTrinhky.Columns.ObjectName).IsEqualTo(globalVariables.UserName);
			if (sqlQuery.GetRecordCount() > 0)
			{
				SysTrinhky sysTrinhky = this.CreateTrinhKy();
				new Update(SysTrinhky.Schema).Set(SysTrinhky.Columns.Trinhky).EqualTo(sysTrinhky.Trinhky).Where(SysTrinhky.Columns.ObjectName).IsEqualTo(sysTrinhky.ObjectName).And(SysTrinhky.Columns.ReportName).IsEqualTo(sysTrinhky.ReportName).Execute();
			}
			else
			{
				SysTrinhky sysTrinhky2 = this.CreateTrinhKy();
				sysTrinhky2.IsNew = true;
				sysTrinhky2.Save();
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00010E28 File Offset: 0x0000F028
		private SysTrinhky CreateTrinhKy()
		{
			return new SysTrinhky
			{
				Trinhky = this.mv_NOI_DUNG,
				ReportName = this.mv_TEN_BIEUBC,
				ObjectName = globalVariables.UserName
			};
		}

		// Token: 0x040000CF RID: 207
		public string mv_TEN_BIEUBC = "";

		// Token: 0x040000D0 RID: 208
		public string mv_TEN_DOITUONG = "";

		// Token: 0x040000D1 RID: 209
		public int mv_CHIEU_RONG = 0;

		// Token: 0x040000D2 RID: 210
		public int mv_CHIEU_DAI = 0;

		// Token: 0x040000D3 RID: 211
		public int mv_TOADO_DOC = 0;

		// Token: 0x040000D4 RID: 212
		public int mv_TOADO_NGANG = 0;

		// Token: 0x040000D5 RID: 213
		public string mv_FONT_CHU = "Arial";

		// Token: 0x040000D6 RID: 214
		public int mv_CO_CHU = 12;

		// Token: 0x040000D7 RID: 215
		public string mv_KIEU_CHU = "Regular";

		// Token: 0x040000D8 RID: 216
		public string mv_NOI_DUNG = "";

		// Token: 0x040000D9 RID: 217
		public string mv_MA_DVIQLY = "";

		// Token: 0x040000DA RID: 218
		public DateTime mv_NGAY_CAPNHAT = default(DateTime);

		// Token: 0x040000DB RID: 219
		private bool exists = false;
	}
}
