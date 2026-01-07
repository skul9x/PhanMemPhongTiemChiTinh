using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using SubSonic;
using VMS.LIS.Model;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000039 RID: 57
	public class cls_SignInfor
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00010110 File Offset: 0x0000E310
		public bool _TonTai
		{
			get
			{
				return this.exists;
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00010128 File Offset: 0x0000E328
		public cls_SignInfor()
		{
			this.exists = false;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000101C0 File Offset: 0x0000E3C0
		public cls_SignInfor(string sv_sBieuMau, string sv_sDonVi)
		{
			this.exists = true;
			SqlCommand sqlCommand = new SqlCommand();
			DataTable dataTable = new DataTable();
			try
			{
				SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(sv_sBieuMau).And(SysTrinhky.Columns.ObjectName).IsEqualTo(GlobalVariables.UserName);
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
							this.mv_NOI_DUNG = (string)dataTable.Rows[0]["trinhky"];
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

		// Token: 0x060001C9 RID: 457 RVA: 0x000103C4 File Offset: 0x0000E5C4
		public cls_SignInfor(FieldObject rpt, string sv_sDonVi, string baoCao, string pv_sContent)
		{
			this.exists = false;
			try
			{
				this.mv_TEN_BIEUBC = baoCao;
				this.mv_TEN_DOITUONG = "txtNguoiKy1";
				this.mv_FONT_CHU = rpt.Font.Name;
				this.mv_CO_CHU = (int)rpt.Font.Size;
				switch (rpt.Font.Style)
				{
				case FontStyle.Regular:
					this.mv_KIEU_CHU = "Bình thường";
					break;
				case FontStyle.Bold:
					this.mv_KIEU_CHU = "Chữ đậm";
					break;
				case FontStyle.Italic:
					this.mv_KIEU_CHU = "Chữ nghiêng";
					break;
				default:
					this.mv_KIEU_CHU = "Bình thường";
					break;
				}
				this.mv_NOI_DUNG = pv_sContent.Replace("\"", "");
				this.mv_MA_DVIQLY = sv_sDonVi;
				this.mv_NGAY_CAPNHAT = default(DateTime);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00010528 File Offset: 0x0000E728
		public void setValueToRPT(ref FieldObject rpt)
		{
			Font font = null;
			try
			{
				string text = this.mv_KIEU_CHU.Trim().ToUpper();
				if (text != null)
				{
					if (text == "CHỮ ĐẬM")
					{
						font = new Font(this.mv_FONT_CHU, (float)this.mv_CO_CHU, FontStyle.Bold);
						goto IL_99;
					}
					if (text == "CHỮ NGHIÊNG")
					{
						font = new Font(this.mv_FONT_CHU, (float)this.mv_CO_CHU, FontStyle.Italic);
						goto IL_99;
					}
					if (text == "BÌNH THƯỜNG")
					{
						font = new Font(this.mv_FONT_CHU, (float)this.mv_CO_CHU, FontStyle.Regular);
						goto IL_99;
					}
				}
				font = new Font(this.mv_FONT_CHU, (float)this.mv_CO_CHU, FontStyle.Regular);
				IL_99:;
			}
			catch (Exception ex)
			{
				font = new Font("Arial", 13f, FontStyle.Regular);
			}
			rpt.ApplyFont(font);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00010604 File Offset: 0x0000E804
		public void updateRPTtoDB(TextObject rpt, string madonvi, string filenane)
		{
			SqlCommand sqlCommand = new SqlCommand();
			string text;
			if (this.exists)
			{
				text = "Update Sys_TRINHKY set";
				text = text + " OBJECTName = N'" + this.mv_TEN_DOITUONG + "'";
				text = text + " ,Font_Name = N'" + this.mv_FONT_CHU + "'";
				text = text + " ,Font_Size = " + this.mv_CO_CHU;
				text = text + " ,Font_Stype = N'" + this.mv_KIEU_CHU + "'";
				text = text + " ,ObjectContent = N'" + this.mv_NOI_DUNG + "'";
				text = text + " Where ReportNAME = N'" + this.mv_TEN_BIEUBC + "'";
			}
			else
			{
				text = "Insert Into Sys_TRINHKY(ReportNAME, ObjectName,  Font_Name, Font_Size, Font_Stype, ObjectContent)";
				text += " Values(";
				text = text + " N'" + this.mv_TEN_BIEUBC + "'";
				text = text + " ,N'" + this.mv_TEN_DOITUONG + "'";
				text = text + " ,N'" + this.mv_FONT_CHU + "'";
				text = text + " ," + this.mv_CO_CHU;
				text = text + " ,N'" + this.mv_KIEU_CHU + "'";
				text = text + " ,N'" + this.mv_NOI_DUNG + "')";
			}
			try
			{
				sqlCommand.Connection = GlobalVariables.SqlConn;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = text;
				sqlCommand.ExecuteNonQuery();
				this.exists = true;
			}
			catch (Exception ex)
			{
				this.exists = false;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000107AC File Offset: 0x0000E9AC
		private SysTrinhky CreateTrinhKy()
		{
			return new SysTrinhky
			{
				Trinhky = this.mv_NOI_DUNG,
				ReportName = this.mv_TEN_BIEUBC,
				ObjectName = GlobalVariables.UserName
			};
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000107EC File Offset: 0x0000E9EC
		public void updateRPTtoDB()
		{
			SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.mv_TEN_BIEUBC).And(SysTrinhky.Columns.ObjectName).IsEqualTo(GlobalVariables.UserName);
			if (sqlQuery.GetRecordCount() > 0)
			{
				SysTrinhky sysTrinhky = this.CreateTrinhKy();
				new Update(SysTrinhky.Schema).Set(SysTrinhky.Columns.Trinhky).EqualTo(sysTrinhky.Trinhky).Where(SysTrinhky.Columns.ReportName).IsEqualTo(sysTrinhky.ReportName).And(SysTrinhky.Columns.ObjectName).IsEqualTo(sysTrinhky.ObjectName).Execute();
			}
			else
			{
				SysTrinhky sysTrinhky2 = this.CreateTrinhKy();
				sysTrinhky2.IsNew = true;
				sysTrinhky2.Save();
			}
		}

		// Token: 0x040000A6 RID: 166
		private bool exists = false;

		// Token: 0x040000A7 RID: 167
		public int mv_CHIEU_DAI = 0;

		// Token: 0x040000A8 RID: 168
		public int mv_CHIEU_RONG = 0;

		// Token: 0x040000A9 RID: 169
		public int mv_CO_CHU = 12;

		// Token: 0x040000AA RID: 170
		public string mv_FONT_CHU = "Arial";

		// Token: 0x040000AB RID: 171
		public string mv_KIEU_CHU = "Regular";

		// Token: 0x040000AC RID: 172
		public string mv_MA_DVIQLY = "";

		// Token: 0x040000AD RID: 173
		public DateTime mv_NGAY_CAPNHAT = default(DateTime);

		// Token: 0x040000AE RID: 174
		public string mv_NOI_DUNG = "";

		// Token: 0x040000AF RID: 175
		public string mv_TEN_BIEUBC = "";

		// Token: 0x040000B0 RID: 176
		public string mv_TEN_DOITUONG = "";

		// Token: 0x040000B1 RID: 177
		public int mv_TOADO_DOC = 0;

		// Token: 0x040000B2 RID: 178
		public int mv_TOADO_NGANG = 0;
	}
}
