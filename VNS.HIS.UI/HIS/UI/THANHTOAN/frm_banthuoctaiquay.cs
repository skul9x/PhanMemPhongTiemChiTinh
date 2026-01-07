using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000113 RID: 275
	public partial class frm_banthuoctaiquay : Form
	{
		// Token: 0x06001C9B RID: 7323 RVA: 0x0037F864 File Offset: 0x0037DA64
		public frm_banthuoctaiquay()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.dtFromDate.Value = (this.dtPaymentDate.Value = (this.dtInput_Date.Value = (this.dtToDate.Value = globalVariables.SysDate)));
			Utility.grdExVisiableColName(this.grdPayment, "cmdHUY_PHIEUTHU", globalVariables.IsAdmin);
			if (this.grdPayment.RootTable.Columns.Contains(KcbThanhtoan.Columns.NgayThanhtoan))
			{
				this.grdPayment.RootTable.Columns[KcbThanhtoan.Columns.NgayThanhtoan].Selectable = (Utility.Coquyen("quyen_suangay_thanhtoan") || globalVariables.IsAdmin);
			}
			this.cmdCauHinh.Visible = globalVariables.IsAdmin;
			this.LoadLaserPrinters();
			this.CauHinh();
			this.InitEvents();
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x0037FA50 File Offset: 0x0037DC50
		private void InitEvents()
		{
			base.Load += this.frm_THANHTOAN_NGOAITRU_Load;
			base.KeyDown += this.frm_THANHTOAN_NGOAITRU_KeyDown;
			this.txtTenBenhNhan.KeyDown += this.txtTenBenhNhan_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdThanhToan.Click += this.cmdThanhToan_Click;
			this.cmdHuyThanhToan.Click += this.cmdHuyThanhToan_Click;
			this.grdPayment.CellUpdated += this.grdPayment_CellUpdated;
			this.grdPayment.ColumnButtonClick += this.grdPayment_ColumnButtonClick;
			this.grdPayment.SelectionChanged += this.grdPayment_SelectionChanged;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.chkCreateDate.CheckedChanged += this.chkCreateDate_CheckedChanged;
			this.tsmSuaSoBienLai.Click += this.tsmSuaSoBienLai_Click;
			this.tsmInLaiBienLai.Click += this.tsmInLaiBienLai_Click;
			this.tmsHuyHoaDon.Click += this.tmsHuyHoaDon_Click;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.ColumnButtonClick += this.grdList_ColumnButtonClick;
			this.grdList.FormattingRow += this.grdList_FormattingRow;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.cmdPrintProperties.Click += this.cmdPrintProperties_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkCreateDate.Checked);
			this.chkHoixacnhanhuythanhtoan.CheckedChanged += this.chkHoixacnhanhuythanhtoan_CheckedChanged;
			this.chkHoixacnhanthanhtoan.CheckedChanged += this.chkHoixacnhanthanhtoan_CheckedChanged;
			this.chkPreviewHoadon.CheckedChanged += this.chkPreviewHoadon_CheckedChanged;
			this.chkPreviewInBienlai.CheckedChanged += this.chkPreviewInBienlai_CheckedChanged;
			this.chkTudonginhoadonsauthanhtoan.CheckedChanged += this.chkTudonginhoadonsauthanhtoan_CheckedChanged;
			this.chkViewtruockhihuythanhtoan.CheckedChanged += this.chkViewtruockhihuythanhtoan_CheckedChanged;
			this.cbomayinphoiBHYT.SelectedIndexChanged += this.cbomayinphoiBHYT_SelectedIndexChanged;
			this.chkHienthiDichvusaukhinhannutthanhtoan.CheckedChanged += this.chkHienthichuathanhtoan_CheckedChanged;
			this.chkAutoPayment.CheckedChanged += this.chkAutoPayment_CheckedChanged;
			this.cmdSaveforNext.Click += this.cmdSaveforNext_Click;
			this.cmdInBienlai.Click += this.cmdInBienlai_Click;
			this.mnuHuyChietkhau.Click += this.mnuHuyChietkhau_Click;
			this.cmdNew.Click += this.cmdNew_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.grdChitiet.UpdatingCell += this.grdChitiet_UpdatingCell;
			this.grdChitiet.CellUpdated += this.grdChitiet_CellUpdated;
			this.grdChitiet.ColumnHeaderClick += this.grdChitiet_ColumnHeaderClick;
			this.grdChitiet.RowCheckStateChanged += this.grdChitiet_RowCheckStateChanged;
			this.grdChitiet.GroupsChanged += this.grdChitiet_GroupsChanged;
			this.grdChitiet.EditingCell += this.grdChitiet_EditingCell;
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x0037FE52 File Offset: 0x0037E052
		private void chkAutoPayment_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._QuaythuocProperties.Tudongthanhtoan = this.chkAutoPayment.Checked;
			PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x0037FE78 File Offset: 0x0037E078
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn ít nhất một Bệnh nhân để thực hiện xóa đơn thuốc");
				}
				else if (this.isValidPres(Utility.Int32Dbnull(this.grdList.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1)))
				{
					if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa đơn thuốc ra khỏi hệ thống\n.Lưu ý: Toàn bộ đơn thuốc cũng bị xóa theo", "Cảnh báo", true))
					{
						string text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbDonthuoc.Columns.MaLuotkham].Value, "");
						long num = Utility.Int64Dbnull(this.grdList.CurrentRow.Cells[KcbDonthuoc.Columns.IdBenhnhan].Value, -1);
						long num2 = Utility.Int64Dbnull(this.grdList.CurrentRow.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1);
						ActionResult actionResult = new KCB_KEDONTHUOC().XoaDonthuoctaiquay(num, text, num2);
						if (actionResult == ActionResult.Success)
						{
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa đơn thuốc tại quầy của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}", new object[]
							{
								text,
								num,
								num2,
								globalVariables.UserName
							}), action.Delete, "UI");
							DataRow[] array = this.m_dtSearchdata.Select(KcbDonthuoc.Columns.IdBenhnhan + "=" + Utility.sDbnull(this.grdList.GetValue(KcbDonthuoc.Columns.IdBenhnhan), "-1"));
							if (array.Length > 0)
							{
								this.m_dtSearchdata.Rows.Remove(array[0]);
								this.m_dtSearchdata.AcceptChanges();
								this.m_dtChitietthanhtoan.Rows.Clear();
							}
							this.ClearControl();
							this.ModifyPresCommand();
							this.ModifyCommand();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xóa đơn thuốc tại quầy", ex);
			}
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x003800A4 File Offset: 0x0037E2A4
		private void PrintPres(int presID, string forcedTitle)
		{
			DataTable dataTable = this._KCB_KEDONTHUOC.LaythongtinDonthuoc_In(presID);
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA5.xml");
			Utility.CreateBarcodeData(ref dataTable, presID.ToString());
			dataTable.AcceptChanges();
			Utility.UpdateLogotoDatatable(ref dataTable);
			string arg = "A5";
			if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
			{
				arg = "A4";
			}
			if (dataTable.Rows.Count > 0)
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				foreach (DataRow dataRow in dataTable.AsEnumerable())
				{
					if (Utility.Int64Dbnull(dataRow[KcbDonthuoc.Columns.IdDonthuoc]) == (long)presID)
					{
						if (!list.Contains(Utility.sDbnull(dataRow["tu_tuc"])))
						{
							list.Add(Utility.sDbnull(dataRow["tu_tuc"]));
						}
						if (!list2.Contains(Utility.sDbnull(dataRow["report_code"])))
						{
							list2.Add(Utility.sDbnull(dataRow["report_code"], "thamkham_InDonthuoc"));
						}
					}
				}
				foreach (string obj in list)
				{
					int num = Utility.Int32Dbnull(obj);
					foreach (string obj2 in list2)
					{
						string text = Utility.sDbnull(obj2);
						string pVal = "";
						string path = "";
						text = string.Format("{0}{1}", text, arg);
						text = ((num == 0) ? text : string.Format("{0}_tutuc", text));
						ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
						DataRow[] source = dataTable.Select(" tu_tuc = " + num + " ");
						if (source.Any<DataRow>())
						{
							DataTable dataSource = source.CopyToDataTable<DataRow>();
							if (report == null)
							{
								return;
							}
							Utility.WaitNow(this);
							ReportDocument reportDocument = report;
							frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", reportDocument, true, true);
							try
							{
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = text;
								reportDocument.SetDataSource(dataSource);
								Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
								Utility.SetParameterValue(reportDocument, "ReportTitle", pVal);
								Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
								Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
								frmPrintPreview.crptViewer.ReportSource = reportDocument;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
									frmPrintPreview.ShowDialog();
									this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
								}
								else
								{
									frmPrintPreview.addTrinhKy_OnFormLoad();
									reportDocument.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									reportDocument.PrintToPrinter(1, false, 0, 0);
								}
								Utility.DefaultNow(this);
							}
							catch (Exception ex)
							{
								Utility.DefaultNow(this);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x003804F0 File Offset: 0x0037E6F0
		private bool Donthuoc_DangXacnhan(int pres_id)
		{
			KcbDonthuoc kcbDonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(pres_id).And(KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
			return kcbDonthuoc != null;
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00380550 File Offset: 0x0037E750
		private bool isValidPres(int Pres_ID)
		{
			bool result;
			try
			{
				if (this.Donthuoc_DangXacnhan(Pres_ID))
				{
					Utility.ShowMsg("Đơn thuốc này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị hủy thanh toán để hủy xác nhận trước khi thực hiện sửa");
					result = false;
				}
				else
				{
					KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(Pres_ID).ExecuteAsCollection<KcbDonthuocChitietCollection>();
					if (kcbDonthuocChitietCollection.Count > 0)
					{
						Utility.ShowMsg("Đơn thuốc bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn thuốc bạn phải hủy thanh toán");
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x00380610 File Offset: 0x0037E810
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn ít nhất một Bệnh nhân để thực hiện xóa đơn thuốc");
				}
				else
				{
					this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(Utility.Int32Dbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan)));
					this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham))).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objBenhnhan.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
					if (this.objBenhnhan != null)
					{
						int num = Utility.Int32Dbnull(this.grdChitiet.GetValue("id_phieu"));
						if (this.isValidPres(num))
						{
							KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
							if (kcbDonthuoc != null)
							{
								frm_kedonthuoctaiquay frm_kedonthuoctaiquay = new frm_kedonthuoctaiquay();
								frm_kedonthuoctaiquay.m_dtPatients = this.m_dtSearchdata;
								frm_kedonthuoctaiquay.m_enAct = action.Update;
								frm_kedonthuoctaiquay._OnPayment += this.frm__OnPayment;
								frm_kedonthuoctaiquay.Noi_tru = 0;
								frm_kedonthuoctaiquay.objBenhnhan = this.objBenhnhan;
								frm_kedonthuoctaiquay._objLuotkham = this.objLuotkham;
								frm_kedonthuoctaiquay.id_kham = -1;
								frm_kedonthuoctaiquay.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
								frm_kedonthuoctaiquay.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
								frm_kedonthuoctaiquay.ShowDialog();
								if (!frm_kedonthuoctaiquay.m_blnCancel)
								{
									this.GetData();
									THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Cập nhật đơn thuốc tại quầy của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}", new object[]
									{
										this.objLuotkham.MaLuotkham,
										this.objLuotkham.IdBenhnhan,
										num,
										globalVariables.UserName
									}), action.Delete, "UI");
									this.cmdThanhToan.Focus();
									this.ModifyPresCommand();
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x00380844 File Offset: 0x0037EA44
		private void frm__OnPayment(long idBn)
		{
			Utility.GotoNewRowJanus(this.grdList, KcbDanhsachBenhnhan.Columns.IdBenhnhan, idBn.ToString());
			this.GetData();
			this.cmdThanhToan.PerformClick();
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x00380874 File Offset: 0x0037EA74
		private void ModifyPresCommand()
		{
			this.cmdUpdate.Enabled = Utility.isValidGrid(this.grdChitiet);
			this.cmdDelete.Enabled = Utility.isValidGrid(this.grdChitiet);
			this.cmdindonthuoc.Enabled = Utility.isValidGrid(this.grdChitiet);
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x003808C8 File Offset: 0x0037EAC8
		private void cmdNew_Click(object sender, EventArgs e)
		{
			try
			{
				frm_kedonthuoctaiquay frm_kedonthuoctaiquay = new frm_kedonthuoctaiquay();
				frm_kedonthuoctaiquay.m_enAct = action.Insert;
				frm_kedonthuoctaiquay.m_dtPatients = this.m_dtSearchdata;
				frm_kedonthuoctaiquay._OnPayment += this.frm__OnPayment;
				frm_kedonthuoctaiquay.objBenhnhan = null;
				frm_kedonthuoctaiquay._objLuotkham = null;
				frm_kedonthuoctaiquay.id_kham = -1;
				frm_kedonthuoctaiquay.txtPres_ID.Text = "-1";
				frm_kedonthuoctaiquay.Noi_tru = 0;
				frm_kedonthuoctaiquay.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_kedonthuoctaiquay.ShowDialog();
				if (!frm_kedonthuoctaiquay.m_blnCancel)
				{
					Utility.GotoNewRowJanus(this.grdList, KcbDanhsachBenhnhan.Columns.IdBenhnhan, Utility.sDbnull(frm_kedonthuoctaiquay.objBenhnhan.IdBenhnhan));
					this.GetData();
					this.cmdThanhToan.Focus();
					this.ModifyPresCommand();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.CatchException(ex);
				}
			}
			finally
			{
			}
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x003809CC File Offset: 0x0037EBCC
		private void cmdPrintProperties_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._MayInProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x003809F4 File Offset: 0x0037EBF4
		private void chkPreviewInBienlai_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInBienlai = this.chkPreviewInBienlai.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00380A30 File Offset: 0x0037EC30
		private void grdChitiet_EditingCell(object sender, EditingCellEventArgs e)
		{
			if (this.grdChitiet.CurrentColumn != null)
			{
				this.grdChitiet.CurrentColumn.InputMask = "";
			}
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00380A66 File Offset: 0x0037EC66
		private void grdChitiet_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			this.TinhToanSoTienPhaithu();
			this.ModifyCommand();
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00380A78 File Offset: 0x0037EC78
		private void mnuHuyChietkhau_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdChitiet.GetDataRows())
				{
					if (Utility.Int64Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 1) == 0L)
					{
						gridEXRow.BeginEdit();
						gridEXRow.Cells["tile_chietkhau"].Value = 0;
						gridEXRow.Cells["tien_chietkhau"].Value = 0;
						gridEXRow.EndEdit();
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.TinhToanSoTienPhaithu();
			}
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00380B54 File Offset: 0x0037ED54
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdList) && e.KeyCode == Keys.Return)
			{
				this.GetData();
			}
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00380B90 File Offset: 0x0037ED90
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(true, payment_ID);
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x00380BC8 File Offset: 0x0037EDC8
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(false, payment_ID);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00380C18 File Offset: 0x0037EE18
		private void chkHienthichuathanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded && this.m_dtChitietthanhtoan != null && this.m_dtChitietthanhtoan.Columns.Count > 0 && this.m_dtChitietthanhtoan.Rows.Count > 0)
			{
				this.m_dtChitietthanhtoan.DefaultView.RowFilter = "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : "");
			}
			PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan = this.chkHienthiDichvusaukhinhannutthanhtoan.Checked;
			PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00380CBC File Offset: 0x0037EEBC
		private void cmdSaveforNext_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00380CD8 File Offset: 0x0037EED8
		private void cbomayinphoiBHYT_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInBienlai = this.cbomayinphoiBHYT.Text;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00380D14 File Offset: 0x0037EF14
		private void chkViewtruockhihuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkViewtruockhihuythanhtoan.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00380D50 File Offset: 0x0037EF50
		private void chkTudonginhoadonsauthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan = this.chkTudonginhoadonsauthanhtoan.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00380D8C File Offset: 0x0037EF8C
		private void chkPreviewHoadon_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInHoadon = this.chkPreviewHoadon.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00380DC8 File Offset: 0x0037EFC8
		private void chkHoixacnhanthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan = this.chkHoixacnhanthanhtoan.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00380E04 File Offset: 0x0037F004
		private void chkHoixacnhanhuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan = this.chkHoixacnhanhuythanhtoan.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x00380E40 File Offset: 0x0037F040
		// (set) Token: 0x06001CB7 RID: 7351 RVA: 0x00380E58 File Offset: 0x0037F058
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x00380E6C File Offset: 0x0037F06C
		// (set) Token: 0x06001CB8 RID: 7352 RVA: 0x00380E62 File Offset: 0x0037F062
		private GridEXRow gridExRow { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x00380E84 File Offset: 0x0037F084
		// (set) Token: 0x06001CBB RID: 7355 RVA: 0x00380E9B File Offset: 0x0037F09B
		private Color getColorMessage { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06001CBC RID: 7356 RVA: 0x00380EA4 File Offset: 0x0037F0A4
		// (set) Token: 0x06001CBD RID: 7357 RVA: 0x00380EBB File Offset: 0x0037F0BB
		private string Maluotkham { get; set; }

		// Token: 0x06001CBE RID: 7358 RVA: 0x00380EC4 File Offset: 0x0037F0C4
		private void CauHinh()
		{
			try
			{
				this.dtPaymentDate.Enabled = Utility.Coquyen("quyen_suangay_thanhtoan");
				this.chkHoixacnhanhuythanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan;
				this.chkHienthiDichvusaukhinhannutthanhtoan.Checked = PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan;
				this.chkHoixacnhanthanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan;
				this.chkPreviewHoadon.Checked = PropertyLib._MayInProperties.PreviewInHoadon;
				this.chkPreviewInBienlai.Checked = PropertyLib._MayInProperties.PreviewInBienlai;
				this.chkTudonginhoadonsauthanhtoan.Checked = PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan;
				this.chkViewtruockhihuythanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan;
				this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				this.grdPayment.RootTable.Columns[KcbThanhtoan.Columns.Serie].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.uiStatusBar1.Visible = !PropertyLib._ThanhtoanProperties.HideStatusBar;
				this.grdPayment.ContextMenuStrip = ((THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1") ? this.ctxBienlai : null);
				this.grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.KieuChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.BnhanChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.BhytChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdChitiet.RootTable.Columns["TT_BN"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdChitiet.RootTable.Columns["TT_BHYT"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdChitiet.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdChitiet.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.PhuThu].Visible = PropertyLib._ThanhtoanProperties.Hienthiphuthu;
				this.grdChitiet.RootTable.Columns["TT_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00381218 File Offset: 0x0037F418
		private void LoadLaserPrinters()
		{
			try
			{
				this.cbomayinphoiBHYT.Items.Clear();
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string item = PrinterSettings.InstalledPrinters[i];
					this.cbomayinphoiBHYT.Items.Add(item);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi kho nạp danh sách máy in \n" + ex.Message);
			}
			finally
			{
				if (this.cbomayinphoiBHYT.Items.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy máy in cài đặt trong máy tính của bạn", "Cảnh báo");
				}
			}
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x003812DC File Offset: 0x0037F4DC
		private void setProperties()
		{
			try
			{
				foreach (object obj in this.pnlThongtintien.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						EditBox editBox = new EditBox();
						editBox = (EditBox)control;
						editBox.Clear();
						editBox.ReadOnly = true;
						editBox.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
						editBox.KeyPress += this.txtEventTongTien_KeyPress;
						editBox.TextChanged += this.txtEventTongTien_TextChanged;
					}
				}
				foreach (object obj2 in this.pnlThongtinBN.Controls)
				{
					Control control = (Control)obj2;
					if (control is EditBox)
					{
						EditBox editBox2 = new EditBox();
						if (editBox2.Tag != "NO")
						{
							editBox2 = (EditBox)control;
							editBox2.ReadOnly = true;
							editBox2.BackColor = Color.White;
						}
						editBox2.ForeColor = Color.Black;
					}
					if (control is UICheckBox)
					{
						UICheckBox uicheckBox = new UICheckBox();
						if (uicheckBox.Tag != "NO")
						{
							uicheckBox = (UICheckBox)control;
							uicheckBox.Enabled = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x003814DC File Offset: 0x0037F6DC
		private void ModifyCommand()
		{
			try
			{
				this.cmdHuyThanhToan.Enabled = (this.grdPayment.GetDataRows().Length > 0 && this.objBenhnhan != null);
				this.cmdThanhToan.Enabled = (this.grdChitiet.GetCheckedRows().Length > 0 && this.objBenhnhan != null);
				this.cmdInhoadon.Enabled = (this.grdPayment.GetDataRows().Length > 0 && this.grdPayment.CurrentRow != null && this.grdPayment.CurrentRow.RowType == RowType.Record && this.objBenhnhan != null);
				this.cmdInBienlai.Visible = (this.grdPayment.GetDataRows().Length > 0 && this.grdPayment.CurrentRow != null && this.grdPayment.CurrentRow.RowType == RowType.Record && this.objBenhnhan != null);
				if (this.grdList.GetDataRows().Count<GridEXRow>() < 0)
				{
					this.GetData();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00381624 File Offset: 0x0037F824
		private void txtEventTongTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00381630 File Offset: 0x0037F830
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x0038164C File Offset: 0x0037F84C
		private void chkCreateDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkCreateDate.Checked);
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00381680 File Offset: 0x0037F880
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TimKiemBenhNhan();
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x0038168C File Offset: 0x0037F88C
		private void FilterThanhToan()
		{
			try
			{
				string rowFilter = "1=1";
				this.m_dtSearchdata.DefaultView.RowFilter = rowFilter;
				this.m_dtSearchdata.AcceptChanges();
			}
			catch (Exception)
			{
				Utility.ShowMsgBox("Lỗi trong quá trình Defaultview");
			}
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x003816E4 File Offset: 0x0037F8E4
		private void TimKiemBenhNhan()
		{
			try
			{
				int kieuTimkiem = -1;
				if (this.radTatca.Checked)
				{
					kieuTimkiem = -1;
				}
				if (this.radTaiQuay.Checked)
				{
					kieuTimkiem = 2;
				}
				if (this.radPhongkham.Checked)
				{
					kieuTimkiem = 0;
				}
				this.m_dtSearchdata = Quaythuoc.QuaythuocLaydanhsachkhachhang(new int?(Utility.Int32Dbnull(this.txtIdBN.Text, -1)), Utility.sDbnull(this.txtTenBenhNhan.Text), new DateTime?(this.chkCreateDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkCreateDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.Int32Dbnull(this.cboStock.SelectedValue, -1), kieuTimkiem);
				Utility.AddColumToDataTable(ref this.m_dtSearchdata, "CHON", typeof(int));
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtSearchdata, true, true, "1=1", "");
				this.ClearControl();
				this.grdList.MoveFirst();
				this.UpdateGroup();
				this.grdList.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x00381864 File Offset: 0x0037FA64
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "CHONBN")
			{
				this.GetData();
			}
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x003818D8 File Offset: 0x0037FAD8
		private void UpdateGroup()
		{
			try
			{
				var source = from x in this.m_dtSearchdata.AsEnumerable()
				group x by x.Field("ma_doituong_kcb") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (source.Count() >= 2)
				{
					if (this.grdList.RootTable.Groups.Count <= 0)
					{
						GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
						GridEXGroup gridEXGroup = new GridEXGroup(column);
						gridEXGroup.GroupPrefix = "Nhóm đối tượng KCB: ";
						this.grdList.RootTable.Groups.Add(gridEXGroup);
					}
				}
				else
				{
					GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
					GridEXGroup gridEXGroup = new GridEXGroup(column);
					this.grdList.RootTable.Groups.Clear();
				}
				this.grdList.UpdateData();
				this.grdList.Refresh();
			}
			catch
			{
			}
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00381A28 File Offset: 0x0037FC28
		private void ClearControl()
		{
			try
			{
				foreach (object obj in this.pnlThongtintien.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
				}
				foreach (object obj2 in this.pnlThongtinBN.Controls)
				{
					Control control = (Control)obj2;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
				}
				this.dtPaymentDate.Value = globalVariables.SysDate;
				this.grdChitiet.DataSource = null;
				this.grdPayment.DataSource = null;
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x00381B5C File Offset: 0x0037FD5C
		private void GetData()
		{
			try
			{
				this.ClearControl();
				if (Utility.isValidGrid(this.grdList))
				{
					this.txtPatient_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
					this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(Utility.Int32Dbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan)));
					this.objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)));
					this.id_donthuoc = Utility.Int32Dbnull(this.grdList.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
					this.gridExRow = this.grdList.GetRow();
					if (this.objBenhnhan != null || this.objLuotkham != null)
					{
						if (this.objBenhnhan != null)
						{
							this.dtInput_Date.Value = this.objLuotkham.NgayTiepdon;
							this.txtPatient_ID.Text = this.objBenhnhan.IdBenhnhan.ToString();
							this.txtMaLankham.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
							this.txtYear_Of_Birth.Text = Utility.sDbnull(this.objBenhnhan.NamSinh, "");
							this.txtPatientName.Text = this.objBenhnhan.TenBenhnhan;
							this.txtDiaChi.Text = this.objBenhnhan.DiaChi;
						}
						this.GetDataChiTiet();
						this.LaydanhsachLichsuthanhtoan();
					}
					else
					{
						this.grdPayment.DataSource = null;
						this.grdChitiet.DataSource = null;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi:" + ex.Message);
			}
			finally
			{
				this.ModifyPresCommand();
				this.ModifyCommand();
				this.tabThongTinCanThanhToan.SelectedIndex = 0;
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00381DFC File Offset: 0x0037FFFC
		private void TinhTienTraLai()
		{
			List<GridEXRow> source = (from thuoc in this.grdThongTinDaThanhToan.GetDataRows().AsEnumerable<GridEXRow>()
			where Utility.Int32Dbnull(thuoc.Cells["SLUONG_TRALAI"].Value) > 0
			select thuoc).ToList<GridEXRow>();
			decimal num = source.Sum((GridEXRow c) => Utility.DecimaltoDbnull(c.Cells["TT_TRALAI"].Value));
			this.txttongtientralai.Text = Utility.sDbnull(num.ToString("N"));
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x00381E88 File Offset: 0x00380088
		private void LaydanhsachLichsuthanhtoan()
		{
			try
			{
				long idDonThuoc = Utility.Int64Dbnull(this.grdList.GetValue("id_donthuoc"));
				this.m_dtPayment = this._THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(this.txtMaLankham.Text, ""), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), new int?(4), new byte?(0), 0, "-1");
				Utility.SetDataSourceForDataGridEx(this.grdPayment, this.m_dtPayment, false, true, "1=1", "");
				if (this.m_dtPayment.Rows.Count <= 0)
				{
					this.txtsotiendathu.Text = "0";
					this.txtDachietkhau.Text = "0";
				}
				else
				{
					this.txtDachietkhau.Text = this.m_dtPayment.Compute("SUM(tongtien_chietkhau)", "1=1").ToString();
					this.txtsotiendathu.Text = (Utility.DecimaltoDbnull(this.m_dtPayment.Compute("SUM(BN_CT)", "1=1"), 0) - Utility.DecimaltoDbnull(this.txtDachietkhau.Text, 0)).ToString();
					this.dtPaymentDate.Value = Convert.ToDateTime(this.m_dtPayment.Rows[0]["ngay_thanhtoan"].ToString());
					int num = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells["id_thanhtoan"].Value);
					this.m_dtpaymentDetail = this._THANHTOAN.QuayThuocLayThongtindonthuocdathanhtoan(idDonThuoc, this.objDKho.IdKho, 0, (long)num);
					Utility.SetDataSourceForDataGridEx(this.grdThongTinDaThanhToan, this.m_dtpaymentDetail, false, true, "1=1", "");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi lấy thông tin lịch sử thanh toán của bệnh nhân", ex);
			}
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x0038209C File Offset: 0x0038029C
		private void GetDataChiTiet()
		{
			try
			{
				long num = Utility.Int64Dbnull(this.grdList.GetValue("id_donthuoc"));
				this.m_dtChitietthanhtoan = Quaythuoc.QuaythuocLaydonthuockhachhang(new int?(Utility.Int32Dbnull(num, -1)));
				this.m_dtChitietthanhtoan.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this.m_dtChitietthanhtoan, false, true, "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : ""), "");
				if (this.grdChitiet.GetDataRows().Any<GridEXRow>())
				{
					int keyValue = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbDonthuocChitiet.Columns.IdKho));
					this.objDKho = ReadOnlyRecord<TDmucKho>.FetchByID(keyValue);
				}
				this.UpdateTuCheckKhiChuaThanhToan();
				this.SetSumTotalProperties();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi:" + ex.Message);
			}
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x003821A4 File Offset: 0x003803A4
		private void UpdateTuCheckKhiChuaThanhToan()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdChitiet.GetDataRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						gridEXRow.IsChecked = (Utility.Int32Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 0) == 0 && Utility.Int32Dbnull(gridEXRow.Cells["trangthai_huy"].Value, 0) == 0);
						if (Utility.Int32Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 0) == 1)
						{
							gridEXRow.Cells["sluong_mua"].Column.EditType = EditType.NoEdit;
						}
						else
						{
							gridEXRow.Cells["sluong_mua"].Column.EditType = EditType.TextBox;
						}
					}
				}
				this.grdChitiet.UpdateData();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x003822DC File Offset: 0x003804DC
		private void SetSumTotalProperties()
		{
			try
			{
				GridEXColumn gridExColumn = this.getGridExColumn(this.grdChitiet, "trangthai_thanhtoan");
				GridEXColumn gridExColumn2 = this.getGridExColumn(this.grdChitiet, "TT_KHONG_PHUTHU");
				GridEXColumn gridExColumn3 = this.getGridExColumn(this.grdChitiet, "TT_BN_KHONG_TUTUC");
				GridEXColumn gridExColumn4 = this.getGridExColumn(this.grdChitiet, "TT");
				GridEXColumn gridExColumn5 = this.getGridExColumn(this.grdChitiet, KcbThanhtoanChitiet.Columns.TienChietkhau);
				GridEXColumn gridExColumn6 = this.getGridExColumn(this.grdChitiet, "TT_BHYT");
				GridEXColumn gridExColumn7 = this.getGridExColumn(this.grdChitiet, "TT_BN");
				GridEXColumn gridExColumn8 = this.getGridExColumn(this.grdChitiet, "tu_tuc");
				GridEXColumn gridExColumn9 = this.getGridExColumn(this.grdChitiet, "trangthai_huy");
				GridEXColumn gridExColumn10 = this.getGridExColumn(this.grdChitiet, "TT_PHUTHU");
				GridEXFilterCondition defaultVal = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition filterCondition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition filterCondition2 = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 1);
				GridEXFilterCondition gridEXFilterCondition2 = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition condition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition3 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition4 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				gridEXFilterCondition4.AddCondition(condition);
				GridEXColumn gridExColumn11 = this.getGridExColumn(this.grdChitiet, "bnhan_chitra");
				decimal num = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn3, Janus.Windows.GridEX.AggregateFunction.Sum), defaultVal);
				decimal num2 = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn4, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num3 = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn5, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num4 = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn6, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				decimal num5 = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				this.Chuathanhtoan = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, filterCondition2));
				decimal num6 = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn10, Janus.Windows.GridEX.AggregateFunction.Sum));
				decimal num7 = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(gridExColumn11, Janus.Windows.GridEX.AggregateFunction.Sum, filterCondition));
				this.txtSoTienCanNop.Text = Utility.sDbnull(this.Chuathanhtoan);
				this.TinhToanSoTienPhaithu();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi:" + ex.Message);
			}
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00382640 File Offset: 0x00380840
		private void TinhToanSoTienPhaithu()
		{
			try
			{
				List<GridEXRow> source = (from thanhtoan in this.grdChitiet.GetCheckedRows()
				where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0 && Utility.Int32Dbnull(thanhtoan.Cells["trangthai_thanhtoan"].Value) == 0
				select thanhtoan).ToList<GridEXRow>();
				List<GridEXRow> source2 = (from thanhtoan in this.grdChitiet.GetCheckedRows()
				where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0
				select thanhtoan).ToList<GridEXRow>();
				decimal d = source.Sum((GridEXRow c) => Utility.DecimaltoDbnull(c.Cells["TT_BN"].Value));
				decimal num = source2.Sum((GridEXRow c) => Utility.DecimaltoDbnull(c.Cells["tien_chietkhau"].Value));
				this.txtSoTienCanNop.Text = Utility.sDbnull(d - num);
				this.txtTienChietkhau.Text = Utility.sDbnull(num);
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi:" + ex.Message);
			}
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x00382774 File Offset: 0x00380974
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00382797 File Offset: 0x00380997
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x003827A4 File Offset: 0x003809A4
		private void GetStockRelatedToDoctor()
		{
			try
			{
				this.dtStockList = new DataTable();
				this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_QUAYTHUOC();
				DataBinding.BindDataCombobox(this.cboStock, this.dtStockList, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
				this.cboStock.SelectedIndex = Utility.GetSelectedIndex(this.cboStock, PropertyLib._ThamKhamProperties.IDKho.ToString());
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin combobox");
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x00382834 File Offset: 0x00380A34
		private void frm_THANHTOAN_NGOAITRU_Load(object sender, EventArgs e)
		{
			this.setProperties();
			this.GetStockRelatedToDoctor();
			this.ClearControl();
			if (PropertyLib._ThanhtoanProperties.SearchWhenStart)
			{
				this.cmdSearch_Click(this.cmdSearch, e);
			}
			this.m_blnHasloaded = true;
			this.ModifyPresCommand();
			this.ModifyCommand();
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x0038288C File Offset: 0x00380A8C
		private void cmdThanhToan_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdThanhToan, false);
				if (!this.blnJustPayment)
				{
					this.blnJustPayment = true;
					if (this.IsValidata())
					{
						this.PayCheckDate(this.dtInput_Date.Value);
						this.PerformAction();
						this.blnJustPayment = false;
					}
				}
			}
			catch
			{
				this.blnJustPayment = false;
			}
			finally
			{
				Utility.EnableButton(this.cmdThanhToan, true);
				this.ModifyCommand();
				this.blnJustPayment = false;
			}
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x00382938 File Offset: 0x00380B38
		private void PerformAction()
		{
			try
			{
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtMaLankham.Text, "")).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtPatient_ID.Text, -1)).ExecuteSingle<KcbLuotkham>();
				if (this.objLuotkham == null)
				{
					Utility.ShowMsg("Không tồn tại bệnh nhân!");
				}
				else if (this.objBenhnhan != null)
				{
					if (!this.INPHIEU_CLICK)
					{
						if (PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan && !Utility.AcceptQuestion("Bạn có muốn thanh toán cho bệnh nhân này không", "Thông báo thanh toán", true))
						{
							return;
						}
					}
					string str = "";
					bool flag = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0) > 0m;
					if (flag)
					{
					}
					List<KcbThanhtoanChitiet> list = this.Taodulieuthanhtoanchitiet(ref str);
					if (list == null)
					{
						Utility.ShowMsg("Lỗi khi tạo dữ liệu thanh toán chi tiết. Liên hệ đơn vị cung cấp phần mềm để được hỗ trợ\n" + str);
					}
					else
					{
						this.TongtienCK_chitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
						if (this.chkChietkhauthem.Checked || this.TongtienCK_chitiet > 0m)
						{
							frm_ChietkhauTrenHoadon frm_ChietkhauTrenHoadon = new frm_ChietkhauTrenHoadon();
							frm_ChietkhauTrenHoadon.TongCKChitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
							frm_ChietkhauTrenHoadon.TongtienBN = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text) + Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
							frm_ChietkhauTrenHoadon.ShowDialog();
							if (!frm_ChietkhauTrenHoadon.m_blnCancel)
							{
								this.TongtienCK = frm_ChietkhauTrenHoadon.TongtienCK;
								this.TongtienCK_Hoadon = frm_ChietkhauTrenHoadon.TongCKHoadon;
								this.ma_ldoCk = frm_ChietkhauTrenHoadon.ma_ldoCk;
							}
							else
							{
								if (this.TongtienCK_chitiet > 0m)
								{
									Utility.ShowMsg("Bạn vừa thực hiện hủy thao tác nhập thông tin chiết khấu. Yêu cầu bạn nhập lý do chiết khấu(Do tiền chiết khấu >0). Mời bạn bấm lại nút thanh toán để bắt đầu lại");
									return;
								}
								if (!Utility.AcceptQuestion("Bạn vừa thực hiện hủy thao tác nhập thông tin chiết khấu. Bạn có muốn tiếp tục thanh toán không cần chiết khấu hay không?"))
								{
									return;
								}
							}
						}
						ActionResult actionResult = this._THANHTOAN.ThanhtoanDonthuoctaiquay(this.CreatePayment(), this.objBenhnhan, list, ref this.v_Payment_ID, -1L, false);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								this.LaydanhsachLichsuthanhtoan();
								this.GetDataChiTiet();
								Utility.GotoNewRowJanus(this.grdPayment, KcbThanhtoan.Columns.IdThanhtoan, this.v_Payment_ID.ToString());
								if (this.v_Payment_ID <= 0)
								{
									this.grdPayment.MoveFirst();
								}
								if (flag && PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan)
								{
									int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KIEUINHOADON", "1", false));
									if (num == 1 || num == 3)
									{
										this.InHoadon();
									}
									if (num == 2 || num == 3)
									{
										new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(false, this.v_Payment_ID);
									}
								}
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
								{
								}
								if (PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan)
								{
									this.ShowPaymentDetail(this.v_Payment_ID);
								}
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Hand);
						}
						this.INPHIEU_CLICK = false;
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.TongtienCK = 0m;
				this.TongtienCK_chitiet = 0m;
				this.TongtienCK_Hoadon = 0m;
				this.ma_ldoCk = "";
				this.ModifyPresCommand();
				this.ModifyCommand();
			}
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00382D84 File Offset: 0x00380F84
		private void ShowPaymentDetail(int v_Payment_ID)
		{
			if (this.objBenhnhan != null)
			{
				new frm_HuyThanhtoan_Quaythuoc
				{
					v_Payment_Id = v_Payment_ID,
					Chuathanhtoan = this.Chuathanhtoan,
					txtSoTienCanNop = 
					{
						Text = this.txtSoTienCanNop.Text
					},
					TotalPayment = this.grdPayment.GetDataRows().Length,
					ShowCancel = false
				}.ShowDialog();
			}
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00382DF4 File Offset: 0x00380FF4
		private List<KcbThanhtoanChitiet> Taodulieuthanhtoanchitiet(ref string errMsg)
		{
			List<KcbThanhtoanChitiet> result;
			try
			{
				List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
				foreach (GridEXRow gridEXRow in this.grdChitiet.GetCheckedRows())
				{
					list.Add(new KcbThanhtoanChitiet
					{
						IdThanhtoan = -1L,
						IdChitiet = -1L,
						PtramBhyt = Utility.Int16Dbnull(this.objLuotkham.PtramBhyt),
						SoLuong = new decimal?(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.SluongMua].Value, 0)),
						PtramBhytGoc = this.objLuotkham.PtramBhytGoc,
						BnhanChitra = Utility.DecimaltoDbnull(gridEXRow.Cells["don_gia"].Value, 0),
						BhytChitra = 0m,
						DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells["don_gia"].Value, 0),
						PhuThu = Utility.DecimaltoDbnull(gridEXRow.Cells["PHU_THU"].Value, 0),
						TuTuc = Utility.ByteDbnull(gridEXRow.Cells["tu_tuc"].Value, 0),
						IdPhieu = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value),
						IdKham = new long?((long)Utility.Int32Dbnull(gridEXRow.Cells["Id_Kham"].Value)),
						IdPhieuChitiet = Utility.Int32Dbnull(gridEXRow.Cells["Id_Phieu_Chitiet"].Value, -1),
						IdDichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_dichvu"].Value, -1),
						IdChitietdichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_Chitietdichvu"].Value, -1),
						TenChitietdichvu = Utility.sDbnull(gridEXRow.Cells["Ten_Chitietdichvu"].Value, "Không xác định").Trim(),
						TenBhyt = Utility.sDbnull(gridEXRow.Cells["ten_bhyt"].Value, "Không xác định").Trim(),
						DonviTinh = Utility.chuanhoachuoi(Utility.sDbnull(gridEXRow.Cells["Ten_donvitinh"].Value, "Lượt")),
						SttIn = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["stt_in"].Value, 0)),
						IdPhongkham = new short?(Utility.Int16Dbnull(gridEXRow.Cells["id_phongkham"].Value, -1)),
						IdBacsiChidinh = new short?(Utility.Int16Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1)),
						IdLoaithanhtoan = Utility.ByteDbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1),
						TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1)),
						TienChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TienChietkhau].Value, 0m)),
						TileChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TileChietkhau].Value, 0m)),
						MaDoituongKcb = "DV",
						KieuChietkhau = "%",
						IdThanhtoanhuy = new long?(-1L),
						TrangthaiHuy = new byte?(0),
						TrangthaiBhyt = new byte?(0),
						TrangthaiChuyen = new byte?(0),
						IdKhoakcb = new int?((int)globalVariables.IdKhoaNhanvien),
						TinhChiphi = new byte?(1),
						IdLichsuDoituongKcb = this.objLuotkham.IdLichsuDoituongKcb,
						MatheBhyt = "-1",
						TyleTt = new decimal?(100m),
						NoiTru = 0,
						NguonGoc = new byte?(0),
						NgayTao = globalVariables.SysDate,
						NguoiTao = globalVariables.UserName
					});
				}
				result = list;
			}
			catch (Exception ex)
			{
				errMsg = ex.Message;
				result = null;
			}
			return result;
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x003832E0 File Offset: 0x003814E0
		private void PayCheckDate(DateTime InputDate)
		{
			if (globalVariables.SysDate.Date != InputDate.Date)
			{
				frm_ChonngayThanhtoan frm_ChonngayThanhtoan = new frm_ChonngayThanhtoan();
				frm_ChonngayThanhtoan.pdt_InputDate = this.dtInput_Date.Value;
				frm_ChonngayThanhtoan.ShowDialog();
				if (frm_ChonngayThanhtoan.b_Cancel)
				{
					this.dtPaymentDate.Value = frm_ChonngayThanhtoan.pdt_InputDate;
				}
			}
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x0038334C File Offset: 0x0038154C
		private KcbThanhtoan CreatePayment()
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.IdThanhtoan = -1L;
			kcbThanhtoan.MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text);
			kcbThanhtoan.IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1);
			kcbThanhtoan.MaDoituongKcb = this.objLuotkham.MaDoituongKcb;
			kcbThanhtoan.IdDoituongKcb = new short?(this.objLuotkham.IdDoituongKcb);
			KcbThanhtoan kcbThanhtoan2 = kcbThanhtoan;
			byte? idLoaidoituongKcb = this.objLuotkham.IdLoaidoituongKcb;
			kcbThanhtoan2.IdLoaidoituongKcb = ((idLoaidoituongKcb != null) ? new short?((short)idLoaidoituongKcb.GetValueOrDefault()) : null);
			kcbThanhtoan.NgayThanhtoan = this.dtPaymentDate.Value;
			kcbThanhtoan.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
			kcbThanhtoan.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			kcbThanhtoan.KieuThanhtoan = 4;
			kcbThanhtoan.TrangthaiIn = new int?(0);
			kcbThanhtoan.NoiTru = 0;
			kcbThanhtoan.NgayIn = null;
			kcbThanhtoan.NguoiIn = string.Empty;
			kcbThanhtoan.NgayTonghop = null;
			kcbThanhtoan.NguoiTonghop = string.Empty;
			kcbThanhtoan.NgayChot = null;
			kcbThanhtoan.TrangthaiChot = new byte?(0);
			kcbThanhtoan.TongTien = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0);
			kcbThanhtoan.PtramBhyt = new short?(Utility.Int16Dbnull(this.objLuotkham.PtramBhyt));
			kcbThanhtoan.MaPttt = "TM";
			kcbThanhtoan.BnhanChitra = -1m;
			kcbThanhtoan.BhytChitra = -1m;
			kcbThanhtoan.TileChietkhau = 0m;
			kcbThanhtoan.KieuChietkhau = "T";
			kcbThanhtoan.TongtienChietkhau = this.TongtienCK;
			kcbThanhtoan.TongtienChietkhauChitiet = new decimal?(this.TongtienCK_chitiet);
			kcbThanhtoan.TongtienChietkhauHoadon = new decimal?(this.TongtienCK_Hoadon);
			kcbThanhtoan.MauHoadon = "";
			kcbThanhtoan.KiHieu = "";
			kcbThanhtoan.IdCapphat = new int?(-1);
			kcbThanhtoan.MaQuyen = "";
			kcbThanhtoan.Serie = "";
			kcbThanhtoan.MaLydoChietkhau = this.ma_ldoCk;
			kcbThanhtoan.NgayTao = globalVariables.SysDate;
			kcbThanhtoan.NguoiTao = globalVariables.UserName;
			kcbThanhtoan.IpMaytao = globalVariables.gv_strIPAddress;
			return kcbThanhtoan;
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x003835BC File Offset: 0x003817BC
		private bool IsValidata()
		{
			bool flag = false;
			GridEXRow[] checkedRows = this.grdChitiet.GetCheckedRows();
			bool result;
			if (Utility.sDbnull(this.txtMaLankham.Text, "") == "")
			{
				Utility.ShowMsg("Không tồn tại đơn thuốc để thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else if (Utility.Int64Dbnull(this.txtPatient_ID.Text, -1) <= 0L)
			{
				Utility.ShowMsg("Không tồn tại bệnh nhân để thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else if (this.grdChitiet.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất một dịch vụ chưa thanh toán để thực hiện thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdChitiet.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdChitiet.GetCheckedRows())
				{
					if (gridEXRow.Cells["trangthai_thanhtoan"].Value.ToString() == "1")
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Bạn phải chọn các bản ghi chưa thực hiện thanh toán mới thanh toán được", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdChitiet.Focus();
					result = false;
				}
				else
				{
					foreach (GridEXRow gridEXRow in this.grdChitiet.GetCheckedRows())
					{
						if (gridEXRow.Cells["trangthai_huy"].Value.ToString() == "1")
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						Utility.ShowMsg("Bạn phải chọn bản ghi chưa được hủy mới thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
						this.grdChitiet.Focus();
						result = false;
					}
					else
					{
						foreach (GridEXRow gridEXRow in this.grdChitiet.GetCheckedRows())
						{
							switch (Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value))
							{
							case 1:
							{
								int num = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
								SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num);
								if (sqlQuery.GetRecordCount() <= 0)
								{
									Utility.ShowMsg("Bản ghi liên quan đến tiền khám đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa", "Thông báo", MessageBoxIcon.Exclamation);
									return false;
								}
								break;
							}
							case 2:
							{
								int num2 = Utility.Int32Dbnull(gridEXRow.Cells["Id_Phieu_Chitiet"].Value);
								SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num2);
								if (sqlQuery.GetRecordCount() <= 0)
								{
									Utility.ShowMsg("Bản ghi liên quan đến dịch vụ Cận lâm sàng đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa", "Thông báo", MessageBoxIcon.Exclamation);
									return false;
								}
								break;
							}
							case 3:
							{
								int num3 = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
								int num4 = Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdDichvu].Value);
								SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(num3).And(KcbDonthuocChitiet.Columns.IdThuoc).IsEqualTo(num4);
								if (sqlQuery.GetRecordCount() <= 0)
								{
									Utility.ShowMsg("Bản ghi liên quan đến đơn thuốc đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa", "Thông báo", MessageBoxIcon.Exclamation);
									return false;
								}
								break;
							}
							}
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x003839AC File Offset: 0x00381BAC
		private void grdPayment_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "cmdPHIEU_THU")
			{
				this.CallPhieuThu();
			}
			if (e.Column.Key == "cmdHUY_PHIEUTHU")
			{
				this.HuyThanhtoan();
			}
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x00383A04 File Offset: 0x00381C04
		private void HuyThanhtoan()
		{
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("QUAYTHUOC_THANHTOAN_TUDONG_CAPPHAT", "0", false) == "0")
			{
				int num = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				DataTable dataTable = this._THANHTOAN.KiemtraTrangthaidonthuocTruockhihuythanhtoan((long)num);
				if (dataTable.Rows.Count > 0)
				{
					Utility.ShowMsg("Đã có thuốc được duyệt cấp phát. Bạn không thể hủy thanh toán.");
					return;
				}
			}
			this._maLydohuy = "";
			if (Utility.isValidGrid(this.grdPayment))
			{
				if (this.grdPayment.CurrentRow != null)
				{
					this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
					string text = Utility.sDbnull(this.grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.MaLuotkham].Value, "");
					long num2 = Utility.Int64Dbnull(this.grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdBenhnhan].Value, -1);
					long num3 = Utility.Int64Dbnull(this.grdList.CurrentRow.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1);
					KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
					if (kcbThanhtoan != null)
					{
						int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SONGAY_HUYTHANHTOAN", "0", true), 0);
						int num5 = (int)Math.Ceiling((globalVariables.SysDate.Date - kcbThanhtoan.NgayThanhtoan.Date).TotalDays);
						if (num5 > num4)
						{
							Utility.ShowMsg("Hệ thống không cho phép bạn hủy thanh toán đã quá ngày. Cần liên hệ quản trị hệ thống để được trợ giúp");
						}
						else if (PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan)
						{
							frm_HuyThanhtoan_Quaythuoc frm_HuyThanhtoan_Quaythuoc = new frm_HuyThanhtoan_Quaythuoc();
							frm_HuyThanhtoan_Quaythuoc.v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1);
							frm_HuyThanhtoan_Quaythuoc.Chuathanhtoan = this.Chuathanhtoan;
							frm_HuyThanhtoan_Quaythuoc.TotalPayment = this.grdPayment.GetDataRows().Length;
							frm_HuyThanhtoan_Quaythuoc.txtSoTienCanNop.Text = this.txtSoTienCanNop.Text;
							frm_HuyThanhtoan_Quaythuoc.ShowCancel = true;
							frm_HuyThanhtoan_Quaythuoc.ShowDialog();
							if (!frm_HuyThanhtoan_Quaythuoc.m_blnCancel)
							{
								this.GetData();
							}
						}
						else
						{
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
							{
								frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện...", "Lý do hủy thanh toán");
								frm_Chondanhmucdungchung.ShowDialog();
								if (frm_Chondanhmucdungchung.m_blnCancel)
								{
									return;
								}
								this._maLydohuy = frm_Chondanhmucdungchung.ma;
							}
							int idHdonLog = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
							bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
							ActionResult actionResult = this._THANHTOAN.HuyThanhtoanDonthuoctaiquay(Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1), null, this._maLydohuy, idHdonLog, huyBienlai);
							ActionResult actionResult2 = actionResult;
							switch (actionResult2)
							{
							case ActionResult.Error:
								Utility.ShowMsg("Lỗi trong quá trình hủy thông tin thanh toán", "Thông báo", MessageBoxIcon.Hand);
								break;
							case ActionResult.Exceed:
							case ActionResult.Exception:
							case ActionResult.NotEnoughDrugInStock:
								break;
							case ActionResult.ExistedRecord:
								break;
							case ActionResult.Success:
								this.GetData();
								THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy thanh toán đơn thuốc tại quầy của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}", new object[]
								{
									text,
									num2,
									num3,
									globalVariables.UserName
								}), action.Delete, "UI");
								break;
							case ActionResult.UNKNOW:
								Utility.ShowMsg("Lỗi không xác định", "Thông báo", MessageBoxIcon.Hand);
								break;
							default:
								if (actionResult2 != ActionResult.Cancel)
								{
								}
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x00383E40 File Offset: 0x00382040
		private void CallPhieuThu()
		{
			if (this.grdPayment.CurrentRow != null)
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
				if (kcbThanhtoan != null)
				{
					new frm_HuyThanhtoan_Quaythuoc
					{
						v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1),
						Chuathanhtoan = this.Chuathanhtoan,
						TotalPayment = this.grdPayment.GetDataRows().Length,
						txtSoTienCanNop = 
						{
							Text = this.txtSoTienCanNop.Text
						},
						ShowCancel = false
					}.ShowDialog();
				}
			}
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x00383F03 File Offset: 0x00382103
		private void cmdHuyThanhToan_Click(object sender, EventArgs e)
		{
			this.HuyThanhtoan();
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00383F10 File Offset: 0x00382110
		private void grdPayment_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePaymentDate();
			}
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00383F44 File Offset: 0x00382144
		private void UpdatePaymentDate()
		{
			if (Utility.AcceptQuestion("Bạn có muốn thay đổi thông tin chỉnh ngày thanh toán,Nếu bạn chỉnh ngày thanh toán, sẽ ảnh hưởng tới báo cáo", "Thông báo", true))
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells["Id_thanhtoan"].Value, -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
				if (kcbThanhtoan != null)
				{
					kcbThanhtoan.NgayThanhtoan = Convert.ToDateTime(this.grdPayment.GetValue(KcbThanhtoan.Columns.NgayThanhtoan));
					ActionResult actionResult = this._THANHTOAN.UpdateNgayThanhtoan(kcbThanhtoan);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							Utility.ShowMsg("Bạn chỉnh sửa ngày thanh toán thành công", "Thông báo");
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00384010 File Offset: 0x00382210
		private void frm_THANHTOAN_NGOAITRU_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F3 || (e.Control && e.KeyCode == Keys.F))
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.GetData();
			}
			if (e.KeyCode == Keys.T && e.Control)
			{
				this.cmdThanhToan.PerformClick();
			}
			if (e.KeyCode == Keys.F1)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 0;
			}
			if (e.KeyCode == Keys.F2)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 1;
			}
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x003840EA File Offset: 0x003822EA
		private void cmdLaylaiThongTin_Click(object sender, EventArgs e)
		{
			this.GetData();
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x003840F4 File Offset: 0x003822F4
		private void grdChitiet_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdChitiet.RowCheckStateChanged -= this.grdChitiet_RowCheckStateChanged;
				this.TinhToanSoTienPhaithu();
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.grdChitiet.RowCheckStateChanged += this.grdChitiet_RowCheckStateChanged;
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x00384180 File Offset: 0x00382380
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00384183 File Offset: 0x00382383
		private void grdChitiet_GroupsChanged(object sender, GroupsChangedEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00384190 File Offset: 0x00382390
		private void grdChitiet_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "sluong_mua")
			{
				int num = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan));
				int num2 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbDonthuocChitiet.Columns.TrangThai));
				decimal num3 = Convert.ToDecimal(e.InitialValue);
				if (num == 1)
				{
					Utility.ShowMsg("Bản ghi đã được thanh toán. \n Nên bản không thể sửa được số lượng mua");
					e.Value = num3;
					e.Cancel = true;
					return;
				}
				if (num2 == 1)
				{
					Utility.ShowMsg("Bản ghi đã được cấp phát. \n Nên bản không thể sửa được số lượng mua");
					e.Value = num3;
					e.Cancel = true;
					return;
				}
				if (num == 0 || num2 == 0)
				{
					int num4 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbThanhtoanChitiet.Columns.IdPhieuChitiet));
					int num5 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbThanhtoanChitiet.Columns.IdPhieu));
					decimal num6 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbDonthuocChitiet.Columns.SoLuong));
					int num7 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbDonthuocChitiet.Columns.IdThuockho));
					int num8 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbThanhtoanChitiet.Columns.IdChitietdichvu));
					int num9 = Utility.Int32Dbnull(this.grdChitiet.GetValue(KcbDonthuocChitiet.Columns.IdKho));
					KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(num4);
					decimal num10 = Utility.DecimaltoDbnull(e.Value);
					if (this.objDKho != null && Utility.Int32Dbnull(this.objDKho.KtraTon) == 1)
					{
						decimal d = CommonLoadDuoc.SoLuongTonTrongKho(-1L, num9, num8, (long)num7, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
						if (num10 - kcbDonthuocChitiet.SluongMua > d)
						{
							Utility.ShowMsg("Số lượng  kê vượt quá số lượng  trong kho. Mời bạn kiểm tra lại", "Cảnh báo", MessageBoxIcon.Hand);
							e.Cancel = true;
							return;
						}
					}
					int num11 = new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.SluongMua).EqualTo(num10).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num4).AndExpression(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0).Or(KcbDonthuocChitiet.Columns.TrangThai).IsNull().CloseExpression().Execute();
					if (num11 > 0)
					{
						SPs.KcbTblKedonthuocTemptInsert(new long?((long)num4), new long?((long)num5), new int?(num9), new int?(num8), new long?((long)num7), new byte?(0), new DateTime?(globalVariables.SysDate), new decimal?(num10), new short?(Utility.Int16Dbnull(LoaiPhieu.PhieuXuatKhoBenhNhan))).Execute();
						decimal num12 = Utility.DecimaltoDbnull(num10) * (Utility.DecimaltoDbnull(this.grdChitiet.GetValue("don_gia")) + Utility.DecimaltoDbnull(this.grdChitiet.GetValue("phu_thu")));
						this.grdChitiet.CurrentRow.BeginEdit();
						this.grdChitiet.CurrentRow.Cells["TT"].Value = num12;
						this.grdChitiet.CurrentRow.Cells["TT_BN"].Value = num12;
						this.grdChitiet.CurrentRow.Cells["bnhan_chitra"].Value = num12;
						this.grdChitiet.CurrentRow.BeginEdit();
					}
				}
			}
			if (e.Column.Key == "tile_chietkhau" || e.Column.Key == "tien_chietkhau")
			{
				if (Utility.isValidGrid(this.grdChitiet) && Utility.Int64Dbnull(this.grdChitiet.CurrentRow.Cells["trangthai_thanhtoan"].Value, 1) == 1L)
				{
					Utility.ShowMsg("Chi tiết bạn chọn đã được thanh toán nên bạn không thể chiết khấu được nữa. Mời bạn kiểm tra lại");
					return;
				}
				if (e.Column.Key == "tile_chietkhau")
				{
					if (Utility.DecimaltoDbnull(e.Value, 0) > 100m)
					{
						Utility.ShowMsg("Tỉ lệ chiết khấu không được phép vượt quá 100 %. Mời bạn kiểm tra lại");
						e.Cancel = true;
						return;
					}
					this.grdChitiet.CurrentRow.Cells["tien_chietkhau"].Value = Utility.DecimaltoDbnull(this.grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0) * Utility.DecimaltoDbnull(e.Value, 0) / 100m;
				}
				else
				{
					if (Utility.DecimaltoDbnull(e.Value, 0) > Utility.DecimaltoDbnull(this.grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0))
					{
						Utility.ShowMsg("Tiền chiết khấu không được lớn hơn(>) tiền Bệnh nhân chi trả(" + Utility.DecimaltoDbnull(this.grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0).ToString() + "). Mời bạn kiểm tra lại");
						e.Cancel = true;
						return;
					}
					this.grdChitiet.CurrentRow.Cells["tile_chietkhau"].Value = Utility.DecimaltoDbnull(e.Value, 0) / Utility.DecimaltoDbnull(this.grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0) * 100m;
				}
			}
			this.ModifyCommand();
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00384848 File Offset: 0x00382A48
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				this.GetData();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00384884 File Offset: 0x00382A84
		private void grdChitiet_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.TinhToanSoTienPhaithu();
			e.Column.InputMask = "{0:#,#.##}";
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x003848A0 File Offset: 0x00382AA0
		private void txtTenBenhNhan_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch_Click(this.cmdSearch, new EventArgs());
				if (this.grdList.RowCount == 1)
				{
					this.grdList.MoveFirst();
					this.grdList_DoubleClick(this.grdList, new EventArgs());
				}
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x00384908 File Offset: 0x00382B08
		private void tsmSuaSoBienLai_Click(object sender, EventArgs e)
		{
			this.SuaSoBienLai();
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x00384914 File Offset: 0x00382B14
		private void SuaSoBienLai()
		{
			try
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdThanhtoan).IsEqualTo(this.v_Payment_ID).And(HoadonLog.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<HoadonLog>();
				if (hoadonLog != null)
				{
					frm_SUA_SOBIENLAI frm_SUA_SOBIENLAI = new frm_SUA_SOBIENLAI();
					frm_SUA_SOBIENLAI._HoadonLog = hoadonLog;
					frm_SUA_SOBIENLAI.ShowDialog();
					if (!frm_SUA_SOBIENLAI.m_blnCancel)
					{
						this.grdPayment.CurrentRow.BeginEdit();
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MauHoadon].Value = frm_SUA_SOBIENLAI._HoadonLog.MauHoadon;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.KiHieu].Value = frm_SUA_SOBIENLAI._HoadonLog.KiHieu;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MaQuyen].Value = frm_SUA_SOBIENLAI._HoadonLog.MaQuyen;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.Serie].Value = frm_SUA_SOBIENLAI._HoadonLog.Serie;
						this.grdPayment.CurrentRow.EndEdit();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình sửa số biên lai");
			}
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x00384AB8 File Offset: 0x00382CB8
		private void tsmInLaiBienLai_Click(object sender, EventArgs e)
		{
			try
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				DataTable dataSource = this._THANHTOAN.Laythongtinhoadondo((long)this.v_Payment_ID);
				string text = "";
				string text2 = "";
				ReportDocument report = Utility.GetReport("thanhtoan_RedInvoice", ref text, ref text2);
				if (report != null)
				{
					if (this.printDialog1.ShowDialog() == DialogResult.OK)
					{
						report.PrintOptions.PrinterName = Utility.sDbnull(this.printDialog1.PrinterSettings.PrinterName);
						report.SetDataSource(dataSource);
						report.PrintToPrinter(0, true, 0, 0);
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình in phiếu");
				throw;
			}
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x00384B98 File Offset: 0x00382D98
		private void tmsHuyHoaDon_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPayment))
				{
					if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy hóa đơn này không. Chú ý: Hủy hóa đơn đồng nghĩa với việc bạn hủy thanh toán?", "Xác nhận hủy hóa đơn", true))
					{
						int num = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
						if (num > 0)
						{
							int num2 = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
							DataTable dataTable = this._THANHTOAN.KiemtraTrangthaidonthuocTruockhihuythanhtoan((long)num2);
							if (dataTable.Rows.Count > 0)
							{
								Utility.ShowMsg("Đã có thuốc được duyệt cấp phát. Bạn không thể hủy thanh toán.");
							}
							else
							{
								bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYHOADON_XOABIENLAI", "0", true) == "1";
								ActionResult actionResult = this._THANHTOAN.HuyThongTinLanThanhToan(ReadOnlyRecord<KcbThanhtoan>.FetchByID(num2), null, "", num, huyBienlai);
								if (actionResult == ActionResult.Success)
								{
									this.HuyThanhtoan();
									Utility.ShowMsg("Đã hủy hóa đơn thành công");
									this.GetData();
								}
								else if (actionResult == ActionResult.Error)
								{
									Utility.ShowMsg("Có lỗi trong quá trình hủy thanh toán");
								}
								else
								{
									Utility.ShowMsg("Có lỗi trong quá trình hủy hóa đơn thanh toán.");
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình hủy hóa đơn");
				throw;
			}
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x00384D24 File Offset: 0x00382F24
		private void ModifyContextMenu()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					int num = Utility.Int32Dbnull(this.grdPayment.GetValue(HoadonLog.Columns.IdHdonLog), -1);
					int num2 = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.TrangthaiChot), 0);
					this.tsmSuaSoBienLai.Visible = (num > 0);
					this.tmsHuyHoaDon.Visible = (num > 0 && num2 == 0);
					this.tsmInLaiBienLai.Visible = (num > 0);
					if (num2 == 0)
					{
						if (num > 0)
						{
							this.mnuLayhoadondo.Text = "Bỏ hóa đơn đỏ cho thanh toán đang chọn";
							this.mnuLayhoadondo.Tag = 0;
						}
						else
						{
							this.mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho thanh toán đang chọn";
							this.mnuLayhoadondo.Tag = 1;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tùy biến menu biên lai", ex);
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00384E54 File Offset: 0x00383054
		private void grdPayment_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyContextMenu();
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00384E60 File Offset: 0x00383060
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._QuaythuocProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00384E88 File Offset: 0x00383088
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdPayment))
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất một phiếu thanh toán để in hóa đơn trong lưới bên dưới", "thông báo");
			}
			else
			{
				this.InHoadon();
			}
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00384EC0 File Offset: 0x003830C0
		private void InHoadon()
		{
			try
			{
				long num = (long)Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan(num);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(Utility.Int32Dbnull(num));
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình in hóa đơn", "Thông báo lỗi", MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình in hóa đơn\n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x00384F64 File Offset: 0x00383164
		private KcbPhieuthu CreatePhieuThu(int _Payment_ID, decimal TONG_TIEN)
		{
			return new KcbPhieuthu
			{
				IdThanhtoan = (long)_Payment_ID,
				MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0),
				SoluongChungtugoc = new short?(1),
				LoaiPhieuthu = new byte?(Convert.ToByte(0)),
				NgayThuchien = globalVariables.SysDate,
				SoTien = TONG_TIEN,
				SotienGoc = new decimal?(TONG_TIEN),
				NguoiNop = globalVariables.UserName,
				TaikhoanCo = "",
				TaikhoanNo = "",
				LydoNop = "Thu tiền bệnh nhân"
			};
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00385008 File Offset: 0x00383208
		private void cmdindonthuoc_Click(object sender, EventArgs e)
		{
			try
			{
				int presID = Utility.Int32Dbnull(this.grdChitiet.GetValue("Id_phieu"));
				this.PrintPres(presID, "");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00385060 File Offset: 0x00383260
		private void cmdxoabenhnhan_Click(object sender, EventArgs e)
		{
			if (!this.grdChitiet.GetDataRows().Any<GridEXRow>() && Utility.Int32Dbnull(this.txtPatient_ID.Text) > 0 && !string.IsNullOrEmpty(this.txtMaLankham.Text))
			{
			}
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x003850AD File Offset: 0x003832AD
		private void mnuxoabenhnhan_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x003850B0 File Offset: 0x003832B0
		private void grdThongTinDaThanhToan_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "SLUONG_TRALAI")
			{
				decimal num = Utility.DecimaltoDbnull(e.Value);
				decimal num2 = Utility.DecimaltoDbnull(num) * (Utility.DecimaltoDbnull(this.grdChitiet.GetValue("don_gia")) + Utility.DecimaltoDbnull(this.grdChitiet.GetValue("phu_thu")));
				this.grdThongTinDaThanhToan.CurrentRow.BeginEdit();
				this.grdThongTinDaThanhToan.CurrentRow.Cells["TT_TRALAI"].Value = num2;
				this.grdThongTinDaThanhToan.CurrentRow.BeginEdit();
				this.TinhTienTraLai();
			}
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x0038517C File Offset: 0x0038337C
		public static bool KiemTraDaTraLai(int presId)
		{
			SqlQuery sqlQuery = new Select().From<KcbDonthuocChitiet>().Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(presId).And(KcbDonthuocChitiet.Columns.SluongTralai).IsGreaterThan(0);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Đơn thuốc đã có dữ liệu trả lại, không thể trả lại nhiều lần\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x003851EC File Offset: 0x003833EC
		private KcbLuotkham CreatePatientExam()
		{
			this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaLankham.Text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).ExecuteSingle<KcbLuotkham>();
			return this.objLuotkham;
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x0038528C File Offset: 0x0038348C
		private void cmdTraLaiTien_Click(object sender, EventArgs e)
		{
			try
			{
				frm_banthuoctaiquay.KiemTraDaTraLai(this.id_donthuoc);
				bool flag = false;
				foreach (GridEXRow gridEXRow in this.grdThongTinDaThanhToan.GetDataRows())
				{
					if (Utility.DoubletoDbnull(gridEXRow.Cells["SLUONG_TRALAI"].Value) > 0.0)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					Utility.ShowMsg("Bạn chưa nhập số lượng thuốc trả lại\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					foreach (GridEXRow gridEXRow2 in this.grdThongTinDaThanhToan.GetDataRows())
					{
						int num = Utility.Int32Dbnull(this.gridExRow.Cells["id_phieu_chitiet"].Value);
						double num2 = Utility.DoubletoDbnull(this.gridExRow.Cells["SLUONG_TRALAI"].Value);
						double num3 = Utility.DoubletoDbnull(this.gridExRow.Cells["so_luong"].Value);
						if (num2 > num3)
						{
							Utility.ShowMsg("Bạn không thể trả số lượng thuốc lớn hơn số lượng thuốc đã phát, Vui lòng kiểm tra lại");
							break;
						}
						int num4 = new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.SluongTralai).EqualTo(num2).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
						if (num4 < 0)
						{
							Utility.ShowMsg("Bản ghi đã bị thay đổi\n Mời bạn lấy lại dữ liệu", "Thông báo");
							break;
						}
						if (Utility.AcceptQuestion("Bạn có chắc chắn muốn trả lại tiền các thuốc đang được chọn cho Bệnh nhân hay không?", "Thông báo", true))
						{
							if (this.objLuotkham == null)
							{
								this.objLuotkham = this.CreatePatientExam();
							}
							KcbThanhtoan objPhieuchi = this.TaophieuThanhtoanHuy();
							string[] value = (from p in this.grdThongTinDaThanhToan.GetCheckedRows()
							select Utility.sDbnull(p.Cells["ten_chitietdichvu"].Value, "")).ToArray<string>();
							string noidunghuy = string.Join(";", value);
							frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOTRATIEN", "TRẢ TIỀN LẠI CHO BỆNH NHÂN", "Chọn lý do trả trước khi thực hiện", "Lý do trả tiền");
							frm_Chondanhmucdungchung.ShowDialog();
							if (frm_Chondanhmucdungchung.m_blnCancel)
							{
								break;
							}
							ActionResult actionResult = this._quaythuoc.TralaiThuoc(objPhieuchi, this.objLuotkham, this.TaodulieuthanhtoanchitietHuy(), frm_Chondanhmucdungchung.ma, noidunghuy, frm_Chondanhmucdungchung.ten);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 != ActionResult.Success)
								{
									switch (actionResult2)
									{
									case ActionResult.PresIsConfirmed:
										Utility.ShowMsg("Đã có thuốc được xác nhận cấp phát. Bạn không thể trả lại tiền !", "Thông báo");
										break;
									case ActionResult.AssginIsConfirmed:
										Utility.ShowMsg("Đã có dịch vụ được thực hiện rồi. Bạn không thể trả lại tiền !", "Thông báo");
										break;
									}
								}
							}
							else
							{
								Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin", "Thông báo");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x003855C0 File Offset: 0x003837C0
		private List<KcbThanhtoanChitiet> TaodulieuthanhtoanchitietHuy()
		{
			List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
			foreach (GridEXRow gridEXRow in this.grdThongTinDaThanhToan.GetCheckedRows())
			{
				KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
				kcbThanhtoanChitiet.IdThanhtoan = -1L;
				kcbThanhtoanChitiet.IdChitiet = -1L;
				kcbThanhtoanChitiet.TinhChiphi = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TinhChiphi].Value, 1));
				if (this.objLuotkham.PtramBhyt != null)
				{
					kcbThanhtoanChitiet.PtramBhyt = this.objLuotkham.PtramBhyt.Value;
				}
				if (this.objLuotkham.PtramBhytGoc != null)
				{
					kcbThanhtoanChitiet.PtramBhytGoc = new decimal?(this.objLuotkham.PtramBhytGoc.Value);
				}
				kcbThanhtoanChitiet.SoLuong = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells["sluong_tralai"].Value, 0));
				kcbThanhtoanChitiet.BnhanChitra = 0m;
				kcbThanhtoanChitiet.BhytChitra = 0m;
				kcbThanhtoanChitiet.DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.DonGia].Value, 0);
				kcbThanhtoanChitiet.TyleTt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TyleTt].Value, 0));
				kcbThanhtoanChitiet.PhuThu = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.PhuThu].Value, 0);
				kcbThanhtoanChitiet.TienChietkhau = new decimal?(0m);
				kcbThanhtoanChitiet.TileChietkhau = new decimal?(0m);
				kcbThanhtoanChitiet.TrongGoi = new byte?(Utility.ByteDbnull(gridEXRow.Cells["trong_goi"].Value, 0));
				kcbThanhtoanChitiet.TuTuc = Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TuTuc].Value, 0);
				kcbThanhtoanChitiet.IdPhieu = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
				kcbThanhtoanChitiet.IdKham = new long?((long)Utility.Int32Dbnull(gridEXRow.Cells["Id_Kham"].Value));
				kcbThanhtoanChitiet.IdPhieuChitiet = Utility.Int32Dbnull(gridEXRow.Cells["Id_Phieu_Chitiet"].Value, -1);
				kcbThanhtoanChitiet.IdDichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_dichvu"].Value, -1);
				kcbThanhtoanChitiet.IdChitietdichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_Chitietdichvu"].Value, -1);
				kcbThanhtoanChitiet.TenChitietdichvu = Utility.sDbnull(gridEXRow.Cells["Ten_Chitietdichvu"].Value, "Không xác định").Trim();
				kcbThanhtoanChitiet.TenBhyt = Utility.sDbnull(gridEXRow.Cells["ten_bhyt"].Value, "Không xác định").Trim();
				kcbThanhtoanChitiet.DonviTinh = Utility.chuanhoachuoi(Utility.sDbnull(gridEXRow.Cells["Ten_donvitinh"].Value, "Lượt"));
				kcbThanhtoanChitiet.SttIn = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["stt_in"].Value, 0));
				kcbThanhtoanChitiet.IdKhoakcb = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["id_khoakcb"].Value, -1));
				kcbThanhtoanChitiet.IdPhongkham = new short?(Utility.Int16Dbnull(gridEXRow.Cells["id_phongkham"].Value, -1));
				kcbThanhtoanChitiet.IdBacsiChidinh = new short?(Utility.Int16Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1));
				kcbThanhtoanChitiet.IdLoaithanhtoan = Utility.ByteDbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1);
				kcbThanhtoanChitiet.IdLichsuDoituongKcb = new long?(Utility.Int64Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb].Value, -1));
				kcbThanhtoanChitiet.MatheBhyt = Utility.sDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.MatheBhyt].Value, -1);
				kcbThanhtoanChitiet.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1));
				kcbThanhtoanChitiet.MaDoituongKcb = this.objLuotkham.MaDoituongKcb;
				kcbThanhtoanChitiet.KieuChietkhau = "%";
				kcbThanhtoanChitiet.IdThanhtoanhuy = new long?(-1L);
				kcbThanhtoanChitiet.TrangthaiHuy = new byte?(1);
				kcbThanhtoanChitiet.TrangthaiBhyt = new byte?(0);
				kcbThanhtoanChitiet.TrangthaiChuyen = new byte?(0);
				kcbThanhtoanChitiet.NoiTru = 0;
				kcbThanhtoanChitiet.NguonGoc = new byte?(0);
				kcbThanhtoanChitiet.NgayTao = globalVariables.SysDate;
				kcbThanhtoanChitiet.NguoiTao = globalVariables.UserName;
				list.Add(kcbThanhtoanChitiet);
			}
			return list;
		}

		// Token: 0x06001CFE RID: 7422 RVA: 0x00385B1C File Offset: 0x00383D1C
		private KcbThanhtoan TaophieuThanhtoanHuy()
		{
			return new KcbThanhtoan
			{
				MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text, ""),
				IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1),
				NgayTao = globalVariables.SysDate,
				NguoiTao = globalVariables.UserName,
				KieuThanhtoan = 1,
				MaKhoaThuchien = globalVariables.MA_KHOA_THIEN,
				NoiTru = 0,
				TrangthaiIn = new int?(0),
				NgayIn = null,
				NguoiIn = string.Empty,
				NgayTonghop = null,
				NguoiTonghop = string.Empty,
				NgayChot = null,
				TrangthaiChot = new byte?(0),
				MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate),
				NgayThanhtoan = globalVariables.SysDate,
				IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien,
				IpMaytao = globalVariables.gv_strIPAddress,
				TenMaytao = globalVariables.gv_strComputerName
			};
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00385C46 File Offset: 0x00383E46
		private void tabThongTinCanThanhToan_SelectedTabChanged(object sender, TabEventArgs e)
		{
		}

		// Token: 0x04002EC5 RID: 11973
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x04002EC6 RID: 11974
		private Quaythuoc _quaythuoc = new Quaythuoc();

		// Token: 0x04002EC7 RID: 11975
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistance.txt");

		// Token: 0x04002EC8 RID: 11976
		private int Distance = 400;

		// Token: 0x04002EC9 RID: 11977
		private int HOADON_CAPPHAT_ID = -1;

		// Token: 0x04002ECA RID: 11978
		private bool INPHIEU_CLICK;

		// Token: 0x04002ECB RID: 11979
		private bool m_blnHasloaded;

		// Token: 0x04002ECC RID: 11980
		private bool blnJustPayment;

		// Token: 0x04002ECD RID: 11981
		private DataTable dtCapPhat;

		// Token: 0x04002ECE RID: 11982
		private DataTable dtStockList = null;

		// Token: 0x04002ECF RID: 11983
		private DataTable dtPatientPayment;

		// Token: 0x04002ED0 RID: 11984
		private DataTable m_dtChiPhiDaThanhToan = new DataTable();

		// Token: 0x04002ED1 RID: 11985
		private TDmucKho objDKho;

		// Token: 0x04002ED2 RID: 11986
		private DataTable m_dtChitietthanhtoan;

		// Token: 0x04002ED3 RID: 11987
		private DataTable m_dtSearchdata = new DataTable();

		// Token: 0x04002ED4 RID: 11988
		private DataTable m_dtPayment;

		// Token: 0x04002ED5 RID: 11989
		private DataTable m_dtpaymentDetail;

		// Token: 0x04002ED6 RID: 11990
		private DataTable m_dtPhieuChi = new DataTable();

		// Token: 0x04002ED7 RID: 11991
		private DataTable m_dtReportPhieuThu;

		// Token: 0x04002ED8 RID: 11992
		private string sFileName = "RedInvoicePrinterConfig.txt";

		// Token: 0x04002ED9 RID: 11993
		private int v_Payment_ID = -1;

		// Token: 0x04002EDA RID: 11994
		private readonly KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();

		// Token: 0x04002EDB RID: 11995
		private KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04002EDC RID: 11996
		private KcbLuotkham objLuotkham = null;

		// Token: 0x04002EDD RID: 11997
		private int id_donthuoc = -1;

		// Token: 0x04002EDE RID: 11998
		private decimal Chuathanhtoan = 0m;

		// Token: 0x04002EDF RID: 11999
		private bool hasLoadedRedInvoice = false;

		// Token: 0x04002EE0 RID: 12000
		public decimal TongtienCK = 0m;

		// Token: 0x04002EE1 RID: 12001
		public decimal TongtienCK_Hoadon = 0m;

		// Token: 0x04002EE2 RID: 12002
		public decimal TongtienCK_chitiet = 0m;

		// Token: 0x04002EE3 RID: 12003
		public string ma_ldoCk = "";

		// Token: 0x04002EE4 RID: 12004
		private string _maLydohuy = "";
	}
}
