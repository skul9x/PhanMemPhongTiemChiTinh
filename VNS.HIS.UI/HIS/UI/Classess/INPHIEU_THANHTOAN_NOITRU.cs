using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Classess
{
	// Token: 0x02000003 RID: 3
	public class INPHIEU_THANHTOAN_NOITRU
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public INPHIEU_THANHTOAN_NOITRU(DateTime ngayinphieu)
		{
			this._ngayinphieu = ngayinphieu;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020E1 File Offset: 0x000002E1
		public INPHIEU_THANHTOAN_NOITRU()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020F8 File Offset: 0x000002F8
		private KcbPhieuDct CreatePhieuDongChiTra(KcbLuotkham objLuotkham, DataTable m_dtPayment)
		{
			return new KcbPhieuDct
			{
				MaPhieuDct = Utility.sDbnull(THU_VIEN_CHUNG.TaomaDongChiTra(globalVariables.SysDate)),
				MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham),
				IdBenhnhan = new long?((long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan)),
				LoaiThanhtoan = new byte?(0),
				NguoiTao = globalVariables.UserName,
				TrangthaiXml = new byte?(0),
				NgayTao = globalVariables.SysDate,
				IpMaytao = globalVariables.gv_strIPAddress,
				MatheBhyt = Utility.sDbnull(objLuotkham.MatheBhyt, ""),
				MaKhoaThuchien = Utility.sDbnull(objLuotkham.MaKhoaThuchien, ""),
				TenMaytao = globalVariables.gv_strComputerName,
				TongTien = new decimal?((decimal)m_dtPayment.Compute("SUM(TT_DCT)", "1=1")),
				BnhanChitra = new decimal?((decimal)m_dtPayment.Compute("SUM(BN_CT)", "1=1")),
				BhytChitra = new decimal?((decimal)m_dtPayment.Compute("SUM(BHYT_CT)", "1=1")),
				TrangthaiXml = new byte?(0)
			};
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000227C File Offset: 0x0000047C
		private void GetChanDoanPhu(string IDC_Phu, ref string ICD_Name, ref string ICD_Code)
		{
			try
			{
				List<string> list = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string row = enumerator.Current;
						DataRow dataRow = (from p in globalVariables.gv_dtDmucBenh.AsEnumerable()
						where row != null && p[DmucBenh.Columns.MaBenh].Equals(row)
						select p).FirstOrDefault<DataRow>();
						if (dataRow != null)
						{
							ICD_Name = ICD_Name + dataRow["ten_benh"].ToString() + ";";
							ICD_Code = ICD_Code + dataRow["ma_benh"].ToString() + ";";
						}
					}
				}
				if (ICD_Name.Trim() != "")
				{
					ICD_Name = ICD_Name.Substring(0, ICD_Name.Length - 1);
				}
				if (ICD_Code.Trim() != "")
				{
					ICD_Code = ICD_Code.Substring(0, ICD_Code.Length - 1);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000024BC File Offset: 0x000006BC
		public bool InPhoiBHYT(KcbLuotkham objLuotkham, DataTable m_dtPayment, DateTime ngayIn)
		{
			bool result;
			try
			{
				KcbPhieuDct kcbPhieuDct = this.CreatePhieuDongChiTra(objLuotkham, m_dtPayment);
				kcbPhieuDct.NgayTao = ngayIn;
				ActionResult actionResult = new KCB_THANHTOAN().UpdatePhieuDCT(kcbPhieuDct, objLuotkham);
				if (actionResult == ActionResult.Success)
				{
					DataTable dataTable = new KCB_THANHTOAN().NoiTruLaythongtinInphoiBHYT(-1, Utility.sDbnull(objLuotkham.MaLuotkham, ""), new int?(Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1)), 0);
					THU_VIEN_CHUNG.CreateXML(dataTable);
					Utility.CreateBarcodeData(ref dataTable, Utility.sDbnull(objLuotkham.MaLuotkham, ""));
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu để in phôi BHYT ", "Thông báo");
						return false;
					}
					string text = "";
					string text2 = "";
					if (dataTable.Rows.Count > 0)
					{
						this.GetChanDoanPhu(Utility.sDbnull(dataTable.Rows[0]["ma_benhphu"], ""), ref text, ref text2);
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["chuan_doanphu"] = ((Utility.sDbnull(dataRow["chuan_doanphu"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chuan_doanphu"]) + ";" + text));
						if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "1" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "0" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "4" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "8")
						{
							dataRow["ten_loaidichvu"] = string.Empty;
							dataRow["STT"] = 1;
							dataRow["id_loaidichvu"] = -1;
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "2")
						{
							string maLoaidichvu = Utility.sDbnull(dataRow["id_loaidichvu"], -1);
							DataRow dataRow2 = (from p in globalVariables.gv_dtDmucChung.AsEnumerable()
							where p[DmucChung.Columns.Loai].Equals("LOAIDICHVUCLS") && p[DmucChung.Columns.Ma].Equals(maLoaidichvu)
							select p).FirstOrDefault<DataRow>();
							if (dataRow2 != null)
							{
								dataRow["ten_loaidichvu"] = Utility.sDbnull(dataRow2["ten"].ToString());
								dataRow["STT"] = Utility.sDbnull(dataRow2["stt_hthi"]);
							}
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "3" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "5")
						{
							int drugId = Utility.Int32Dbnull(dataRow["id_dichvu"], -1);
							DataRow objDrug = (from p in globalVariables.gv_dtDanhMucThuoc.AsEnumerable()
							where p[DmucThuoc.Columns.IdThuoc].Equals(drugId)
							select p).FirstOrDefault<DataRow>();
							DataRow dataRow3 = (from p in globalVariables.gv_dtLoaiThuoc.AsEnumerable()
							where objDrug != null && p[DmucLoaithuoc.Columns.IdLoaithuoc].Equals(objDrug["id_loaithuoc"].ToString())
							select p).FirstOrDefault<DataRow>();
							if (dataRow3 != null && objDrug != null)
							{
								objDrug["kieu_thuocvattu"] = dataRow3["kieu_thuocvattu"];
							}
							if (objDrug != null && objDrug["kieu_thuocvattu"].ToString() == "THUOC")
							{
								dataRow["id_loaidichvu"] = "THUOC";
								dataRow["STT"] = 1;
								dataRow["ten_loaidichvu"] = "3.1 Trong danh mục BHYT";
							}
							else
							{
								dataRow["id_loaidichvu"] = "VTTH";
								dataRow["STT"] = 2;
								dataRow["ten_loaidichvu"] = "Vật tư tiêu hao";
							}
						}
						if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "9")
						{
							dataRow["id_loaidichvu"] = 1;
							dataRow["STT"] = 1;
							dataRow["ten_loaidichvu"] = "Chi phí thêm  ";
						}
					}
					dataTable.AcceptChanges();
					new INPHIEU_THANHTOAN_NOITRU(kcbPhieuDct.NgayTao).INPHOI_BHYT(dataTable, ngayIn, objLuotkham);
				}
				result = (actionResult == ActionResult.Success);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thực hiện in phôi BHYT\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002A68 File Offset: 0x00000C68
		private decimal SumOfTotal_BH(DataTable dataTable, string sFildName)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + sFildName + ")", "1=1"), 0);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002AA0 File Offset: 0x00000CA0
		public void INPHOI_BHYT(DataTable mDtReportPhieuThu, DateTime ngayIn, KcbLuotkham objPatientExam)
		{
			Utility.UpdateLogotoDatatable(ref mDtReportPhieuThu);
			THU_VIEN_CHUNG.NoiTru_Sapxepthutuin(ref mDtReportPhieuThu, true);
			mDtReportPhieuThu.DefaultView.Sort = "stt_in,stt_hthi_dichvu,stt_hthi_chitiet,stt_in_thuoc,ten_chitietdichvu";
			mDtReportPhieuThu.AcceptChanges();
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("BHYT_InPhoi_02", ref text, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, true);
				frmPrintPreview.NGAY = this._ngayinphieu;
				try
				{
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "BHYT_InPhoi_02";
					report.SetDataSource(mDtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT").ToString(CultureInfo.InvariantCulture)));
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_BH", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT_BHYT").ToString(CultureInfo.InvariantCulture)));
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_BN", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT_BN").ToString(CultureInfo.InvariantCulture)));
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_Khac", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "bnhan_tutra").ToString(CultureInfo.InvariantCulture)));
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, this._ngayinphieu));
					frmPrintPreview.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInPhoiBHYT))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						if (frmPrintPreview.ShowDialog() == DialogResult.OK)
						{
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
						}
					}
					else
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
						frmPrintPreview.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x04000001 RID: 1
		private DateTime _ngayinphieu;

		// Token: 0x04000002 RID: 2
		private MoneyByLetter sMoneyByLetter = new MoneyByLetter();
	}
}
