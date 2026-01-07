using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E4 RID: 228
	public partial class frm_QuanlyPhieudieutri : Form
	{
		// Token: 0x06001512 RID: 5394 RVA: 0x0029CCBC File Offset: 0x0029AEBC
		public frm_QuanlyPhieudieutri()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.log = LogManager.GetCurrentClassLogger();
			this.dtInput_Date.Value = (this.dtpCreatedDate.Value = (this.dtpNgaylapphieu.Value = globalVariables.SysDate));
			this.dtFromDate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			this.LoadLaserPrinters();
			this.CauHinhThamKham();
			this.Cauhinh();
			this.InitEvents();
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0029D000 File Offset: 0x0029B200
		private void InitEvents()
		{
			base.FormClosing += this.frm_LAOKHOA_Add_TIEPDON_BN_FormClosing;
			base.Load += this.frm_QuanlyPhieudieutri_Load;
			base.KeyDown += this.frm_QuanlyPhieudieutri_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.txtPatient_Code.KeyDown += this.txtPatient_Code_KeyDown;
			this.grdPatientList.ColumnButtonClick += this.grdPatientList_ColumnButtonClick;
			this.grdPatientList.KeyDown += this.grdPatientList_KeyDown;
			this.grdPatientList.DoubleClick += this.grdPatientList_DoubleClick;
			this.grdPatientList.MouseClick += this.grdPatientList_MouseClick;
			this.grdGoidichvu.SelectionChanged += this.grdGoidichvu_SelectionChanged;
			this.grdGoidichvu.DoubleClick += this.grdGoidichvu_DoubleClick;
			this.grdAssignDetail.CellUpdated += this.grdAssignDetail_CellUpdated;
			this.grdAssignDetail.SelectionChanged += this.grdAssignDetail_SelectionChanged;
			this.cmdInsertAssign.Click += this.cmdInsertAssign_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cmdDelteAssign.Click += this.cmdDelteAssign_Click;
			this.cboLaserPrinters.SelectedIndexChanged += this.cboLaserPrinters_SelectedIndexChanged;
			this.cboA4Donthuoc.SelectedIndexChanged += this.cboA4_SelectedIndexChanged;
			this.cboPrintPreviewDonthuoc.SelectedIndexChanged += this.cboPrintPreview_SelectedIndexChanged;
			this.cmdCreateNewPres.Click += this.cmdCreateNewPres_Click;
			this.cmdUpdatePres.Click += this.cmdUpdatePres_Click;
			this.cmdDeletePres.Click += this.cmdDeletePres_Click;
			this.cmdPrintPres.Click += this.cmdPrintPres_Click;
			this.mnuDelDrug.Click += this.mnuDelDrug_Click;
			this.mnuDeleteCLS.Click += this.mnuDeleteCLS_Click;
			this.cmdThamkhamConfig.Click += this.cmdThamkhamConfig_Click;
			this.cmdNoitruConfig.Click += this.cmdNoitruConfig_Click;
			this.chkAutocollapse.CheckedChanged += this.chkAutocollapse_CheckedChanged;
			this.grd_ICD.ColumnButtonClick += this.grd_ICD_ColumnButtonClick;
			this.chkHienthichitiet.CheckedChanged += this.chkHienthichitiet_CheckedChanged;
			this.cboA4Cls.SelectedIndexChanged += this.cboA4Cls_SelectedIndexChanged;
			this.cboPrintPreviewCLS.SelectedIndexChanged += this.cboPrintPreviewCLS_SelectedIndexChanged;
			this.cboA4Tomtatdieutringoaitru.SelectedIndexChanged += this.cboA4Tomtatdieutringoaitru_SelectedIndexChanged;
			this.cboPrintPreviewTomtatdieutringoaitru.SelectedIndexChanged += this.cboPrintPreviewTomtatdieutringoaitru_SelectedIndexChanged;
			this.txtChanDoan._OnShowData += this.txtChanDoan__OnShowData;
			this.txtNhommau._OnShowData += this.txtNhommau__OnShowData;
			this.txtNhommau._OnSaveAs += this.txtNhommau__OnSaveAs;
			this.txtChanDoan._OnSaveAs += this.txtChanDoan__OnSaveAs;
			this.grdPhieudieutri.ColumnButtonClick += this.grdPhieudieutri_ColumnButtonClick;
			this.grdPhieudieutri.SelectionChanged += this.grdPhieudieutri_SelectionChanged;
			this.cmdthemphieudieutri.Click += this.cmdthemphieudieutri_Click;
			this.cmdSuaphieudieutri.Click += this.cmdSuaphieudieutri_Click;
			this.cmdxoaphieudieutri.Click += this.cmdxoaphieudieutri_Click;
			this.cmdInphieudieutri.Click += this.cmdInphieudieutri_Click;
			this.cmdSaochep.Click += this.cmdSaochep_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.cmdThemgoiDV.Click += this.cmdThemgoiDV_Click;
			this.cmdSuagoiDV.Click += this.cmdSuagoiDV_Click;
			this.cmdXoagoiDV.Click += this.cmdXoagoiDV_Click;
			this.cmdIngoiDV.Click += this.cmdIngoiDV_Click;
			this.cmdThemphieuVT.Click += this.cmdThemphieuVT_Click;
			this.cmdSuaphieuVT.Click += this.cmdSuaphieuVT_Click;
			this.cmdXoaphieuVT.Click += this.cmdXoaphieuVT_Click;
			this.cmdInphieuVT.Click += this.cmdInphieuVT_Click;
			this.cmdThemphieuVT_tronggoi.Click += this.cmdThemphieuVT_tronggoi_Click;
			this.cmdSuaphieuVT_tronggoi.Click += this.cmdSuaphieuVT_tronggoi_Click;
			this.cmdXoaphieuVT_tronggoi.Click += this.cmdXoaphieuVT_tronggoi_Click;
			this.cmdInphieuVT_tronggoi.Click += this.cmdInphieuVT_tronggoi_Click;
			this.grdPresDetail.SelectionChanged += this.grdPresDetail_SelectionChanged;
			this.cmdThemchandoan.Click += this.cmdThemchandoan_Click;
			this.cmdSuachandoan.Click += this.cmdSuachandoan_Click;
			this.cmdXoachandoan.Click += this.cmdXoachandoan_Click;
			this.cmdHuychandoan.Click += this.cmdHuychandoan_Click;
			this.cmdGhichandoan.Click += this.cmdGhichandoan_Click;
			this.grdChandoan.SelectionChanged += this.grdChandoan_SelectionChanged;
			this.cmdChuyengoi.Click += this.cmdChuyengoi_Click;
			this.lnkSize.Click += this.lnkSize_Click;
			this.cmdXoaDinhduong.Click += this.cmdXoaDinhduong_Click;
			this.grdChedoDinhduong.ColumnButtonClick += this.grdChedoDinhduong_ColumnButtonClick;
			this.cmdAdd.Click += this.cmdAdd_Click;
			this.txtSongay.KeyDown += this.txtSongay_KeyDown;
			this.dtpNgaylapphieu.KeyDown += this.dtpNgaylapphieu_KeyDown;
			this.chkViewAll.CheckedChanged += this.chkViewAll_CheckedChanged;
			this.txtHoly._OnShowData += this.txtHoly__OnShowData;
			this.txtChedodinhduong._OnShowData += this.txtChedodinhduong__OnShowData;
			this.grdBuongGiuong.MouseDoubleClick += this.grdBuongGiuong_MouseDoubleClick;
			this.txtMaluotkham.KeyDown += this.txtMaluotkham_KeyDown;
			this.grdPresDetail.UpdatingCell += this.grdPresDetail_UpdatingCell;
			this.txtMaBenhphu._OnEnterMe += this.txtMaBenhphu__OnEnterMe;
			this.grdChandoan.ColumnButtonClick += this.grdChandoan_ColumnButtonClick;
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0029D780 File Offset: 0x0029B980
		private void grdChandoan_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "cmdXoa")
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa chẩn đoán đang chọn?", "Xác nhận xóa", true))
				{
					if (this.grdChandoan.GetCheckedRows().Length <= 0)
					{
						this.grdChandoan.CurrentRow.IsChecked = true;
					}
					this.XoaChandoan();
					this.ModifyCommmands();
				}
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0029D830 File Offset: 0x0029BA30
		private void txtMaBenhphu__OnEnterMe()
		{
			if (this.txtMaBenhphu.MyCode != "-1")
			{
				EnumerableRowCollection<DataRow> source = from benh in this.dt_ICD_PHU.AsEnumerable()
				where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == this.txtMaBenhphu.MyCode
				select benh;
				if (!source.Any<DataRow>())
				{
					this.AddMaBenh(this.txtMaBenhphu.MyCode, this.txtMaBenhphu.Text);
				}
			}
			this.txtMaBenhphu.SetCode("-1");
			this.txtMaBenhphu.Focus();
			this.txtMaBenhphu.SelectAll();
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x0029D8D4 File Offset: 0x0029BAD4
		private void Modify_Thuoctralai()
		{
			try
			{
				bool flag = false;
				if (this.grdPresDetail.GetDataRows().Length > 0)
				{
					flag = (this.m_dtDonthuoc.Select(TPhieuCapphatChitiet.Columns.IdChitiet + ">0").Length > 0);
				}
				this.grdPresDetail.RootTable.Columns[TPhieuCapphatChitiet.Columns.ThucLinh].Visible = (flag && this.grdPresDetail.GetDataRows().Length > 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_THUCLINH_PHATTHUOC_BENHNHAN", "0", false) == "1" && THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOITRU_XACNHANDALINH_KHIXACNHANDONTHUOC", "0", false) == "1");
				this.grdPresDetail.RootTable.Columns[TPhieuCapphatChitiet.Columns.SoLuongtralai].Visible = (flag && this.grdPresDetail.GetDataRows().Length > 0 && !this.grdPresDetail.RootTable.Columns[TPhieuCapphatChitiet.Columns.ThucLinh].Visible && THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOITRU_XACNHANDALINH_KHIXACNHANDONTHUOC", "0", false) == "1");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0029DA24 File Offset: 0x0029BC24
		private void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPresDetail))
				{
					int num = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdPresDetail, TPhieuCapphatChitiet.Columns.TrangthaiTralai), 0);
					int num2 = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdPresDetail, TPhieuCapphatChitiet.Columns.IdPhieutralai), 0);
					long num3 = Utility.Int64Dbnull(Utility.getValueOfGridCell(this.grdPresDetail, TPhieuCapphatChitiet.Columns.IdChitiet), 0);
					decimal num4 = Utility.DecimaltoDbnull(this.grdPresDetail.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.SoLuong].Value, -1);
					if (num3 <= 0L)
					{
						Utility.ShowMsg("Chi tiết này chưa được tổng hợp lĩnh thuốc nội trú nên bạn không thể sửa lại số lượng thực lĩnh(hoặc số lượng trả lại). Đề nghị kiểm tra lại");
					}
					else if (num == 1)
					{
						Utility.ShowMsg("Chi tiết này đã được tổng hợp thành phiếu trả thuốc thừa nên bạn không thể thay đổi lại thông tin số lượng thực lĩnh(hoặc số lượng trả lại) nữa\nMời bạn kiểm tra lại");
						e.Cancel = true;
					}
					else if (num == 2)
					{
						Utility.ShowMsg("Chi tiết này đã được tổng hợp thành phiếu trả thuốc thừa và đã trả lại kho thuốc nên bạn không thể thay đổi lại thông tin số lượng thực lĩnh(hoặc số lượng trả lại) nữa\nMời bạn kiểm tra lại");
						e.Cancel = true;
					}
					else if (num2 > 0)
					{
						Utility.ShowMsg("Chi tiết này đã được tổng hợp thành phiếu trả thuốc thừa nên bạn không thể thay đổi lại thông tin số lượng thực lĩnh(hoặc số lượng trả lại) nữa\nMời bạn kiểm tra lại");
						e.Cancel = true;
					}
					else
					{
						decimal num5 = Utility.DecimaltoDbnull(e.Value, 0);
						if (num5 > num4)
						{
							Utility.ShowMsg(string.Format("Số lượng thực lĩnh (hoặc trả lại) phải nhỏ hơn hoặc bằng số lượng kê {0}", num4.ToString()));
							e.Cancel = true;
						}
						else
						{
							this.grdPresDetail.CurrentRow.BeginEdit();
							decimal so_luongtralai;
							decimal thuc_linh;
							if (e.Column.Key == TPhieuCapphatChitiet.Columns.SoLuongtralai)
							{
								so_luongtralai = num5;
								thuc_linh = num4 - num5;
								this.grdPresDetail.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.ThucLinh].Value = num4 - num5;
							}
							else
							{
								thuc_linh = num5;
								so_luongtralai = num4 - num5;
								this.grdPresDetail.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.SoLuongtralai].Value = num4 - num5;
							}
							this.grdPresDetail.CurrentRow.EndEdit();
							this.grdPresDetail.Refetch();
							CapphatThuocKhoa.CapnhatThuclinh(num3, thuc_linh, so_luongtralai);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0029DCAC File Offset: 0x0029BEAC
		private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaluotkham.Text) != "")
			{
				this.txtPatient_Code.Text = this.txtMaluotkham.Text;
				this.txtPatient_Code_KeyDown(this.txtPatient_Code, e);
			}
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0029DD10 File Offset: 0x0029BF10
		private void grdBuongGiuong_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (Utility.isValidGrid(this.grdBuongGiuong))
			{
				if (Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdBuongGiuong, NoitruPhanbuonggiuong.Columns.IdKhoanoitru.ToString()), 0) != this.idKhoaNoitru)
				{
					Utility.ShowMsg(string.Format("Khoa lập phiếu điều trị {0} khác so với khoa tìm kiếm {1} nên bạn không thể lập phiếu điều trị. Đề nghị chọn lại", Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_khoanoitru"), this.tenkhoanoitru));
				}
				else
				{
					if (Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdBuongGiuong, NoitruPhanbuonggiuong.Columns.Id.ToString()), 0) != Utility.Int32Dbnull(this.objLuotkham.IdRavien, 0))
					{
						string str = string.Concat(new string[]
						{
							Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_khoanoitru"),
							" - ",
							Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_buong"),
							" - ",
							Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_giuong")
						});
						if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn lập phiếu điều trị cho thời điểm Bệnh nhân nằm tại " + str + " đang chọn hay không?", "Cảnh báo", true))
						{
							return;
						}
					}
					this.GetNoitruPhanbuonggiuong();
					this.LaydanhsachPhieudieutri();
					this.uiTabPhieudieutri.SelectedIndex = 0;
				}
			}
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0029DE64 File Offset: 0x0029C064
		private void GetNoitruPhanbuonggiuong()
		{
			this.objNoitruPhanbuonggiuong = null;
			if (!Utility.isValidGrid(this.grdBuongGiuong))
			{
				this.txtKhoanoitru_lapphieu.Clear();
				this.txtBuong_lapphieu.Clear();
				this.txtGiuong_lapphieu.Clear();
			}
			else
			{
				this.objNoitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdBuongGiuong, NoitruPhanbuonggiuong.Columns.Id.ToString()), 0));
				this.txtKhoanoitru_lapphieu.Text = Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_khoanoitru");
				this.txtBuong_lapphieu.Text = Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_buong");
				this.txtGiuong_lapphieu.Text = Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_giuong");
			}
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0029DF30 File Offset: 0x0029C130
		private void txtChedodinhduong__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChedodinhduong.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChedodinhduong.myCode;
				this.txtChedodinhduong.Init();
				this.txtChedodinhduong.SetCode(myCode);
				this.txtChedodinhduong.Focus();
			}
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0029DF94 File Offset: 0x0029C194
		private void txtHoly__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtHoly.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtHoly.myCode;
				this.txtHoly.Init();
				this.txtHoly.SetCode(myCode);
				this.txtHoly.Focus();
			}
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0029DFF8 File Offset: 0x0029C1F8
		private void dtpNgaylapphieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.LaydanhsachPhieudieutri();
			}
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0029E020 File Offset: 0x0029C220
		private void chkViewAll_CheckedChanged(object sender, EventArgs e)
		{
			this.LaydanhsachPhieudieutri();
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0029E02C File Offset: 0x0029C22C
		private void txtSongay_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				PropertyLib._NoitruProperties.Songayhienthi = Utility.Int32Dbnull(this.txtSongay.Text, 0);
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
				this.LaydanhsachPhieudieutri();
			}
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0029E080 File Offset: 0x0029C280
		private void cmdAdd_Click(object sender, EventArgs e)
		{
			if (this.txtHoly.myCode == "-1")
			{
				this.txtHoly.Focus();
			}
			else if (this.txtChedodinhduong.myCode == "-1")
			{
				this.txtChedodinhduong.Focus();
			}
			else
			{
				if (this.m_dtChedoDinhduong.Select(NoitruPhieudinhduong.Columns.MaDinhduong + "='" + this.txtChedodinhduong.myCode + "'").Length <= 0)
				{
					NoitruPhieudinhduong noitruPhieudinhduong = new NoitruPhieudinhduong();
					noitruPhieudinhduong.IdPhieudieutri = new long?(this.objPhieudieutri.IdPhieudieutri);
					noitruPhieudinhduong.MaHoly = this.txtHoly.myCode;
					noitruPhieudinhduong.MaDinhduong = this.txtChedodinhduong.myCode;
					noitruPhieudinhduong.NgayTao = globalVariables.SysDate;
					noitruPhieudinhduong.NguoiTao = globalVariables.UserName;
					noitruPhieudinhduong.NgayLap = this.objPhieudieutri.NgayDieutri.Value;
					noitruPhieudinhduong.IsNew = true;
					noitruPhieudinhduong.Save();
					DataRow dataRow = this.m_dtChedoDinhduong.NewRow();
					Utility.FromObjectToDatarow(noitruPhieudinhduong, ref dataRow);
					dataRow["ten_holy"] = this.txtHoly.Text;
					dataRow["ten_dinhduong"] = this.txtChedodinhduong.Text;
					this.m_dtChedoDinhduong.Rows.Add(dataRow);
					this.m_dtChedoDinhduong.AcceptChanges();
					Utility.GotoNewRowJanus(this.grdChedoDinhduong, NoitruPhieudinhduong.Columns.Id, noitruPhieudinhduong.Id.ToString());
				}
				this.ModifyCommmands();
				this.txtChedodinhduong.SetCode("-1");
				this.txtChedodinhduong.Focus();
			}
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0029E24C File Offset: 0x0029C44C
		private void grdChedoDinhduong_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "cmdXoa")
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa chế độ dinh dưỡng đang chọn?", "Xác nhận xóa", true))
				{
					if (this.grdChedoDinhduong.GetCheckedRows().Length <= 0)
					{
						this.grdChedoDinhduong.CurrentRow.IsChecked = true;
					}
					this.XoaDinhduong(this.grdChedoDinhduong.CurrentRow);
					this.ModifyCommmands();
				}
			}
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x0029E2D4 File Offset: 0x0029C4D4
		private void cmdXoaDinhduong_Click(object sender, EventArgs e)
		{
			int num = this.grdChedoDinhduong.GetCheckedRows().Length;
			if (!Utility.isValidGrid(this.grdChedoDinhduong) && num <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất một dòng chế độ dinh dưỡng cần xóa");
			}
			else if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa các chế độ dinh dưỡng đang chọn?", "Xác nhận xóa", true))
			{
				if (this.grdChedoDinhduong.GetCheckedRows().Length <= 0)
				{
					this.grdChedoDinhduong.CurrentRow.IsChecked = true;
				}
				this.XoaDinhduong();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0029E368 File Offset: 0x0029C568
		private void lnkSize_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._DynamicInputProperties);
			if (frm_Properties.ShowDialog() == DialogResult.OK)
			{
				this.ShowResult();
			}
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x0029E39C File Offset: 0x0029C59C
		private void mnuShowResult_Click(object sender, EventArgs e)
		{
			this.mnuShowResult.Tag = (this.mnuShowResult.Checked ? "1" : "0");
			if (PropertyLib._ThamKhamProperties.HienthiKetquaCLSTrongluoiChidinh)
			{
				if (this.mnuShowResult.Checked)
				{
					Utility.ShowColumns(this.grdAssignDetail, this.lstResultColumns);
				}
				else
				{
					Utility.ShowColumns(this.grdAssignDetail, this.lstVisibleColumns);
				}
			}
			else
			{
				this.grdAssignDetail_SelectionChanged(this.grdAssignDetail, e);
			}
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0029E42C File Offset: 0x0029C62C
		private void cmdChuyengoi_Click(object sender, EventArgs e)
		{
			frm_chuyenVTTHvaotronggoiDV frm_chuyenVTTHvaotronggoiDV = new frm_chuyenVTTHvaotronggoiDV();
			frm_chuyenVTTHvaotronggoiDV.objLuotkham = this.objLuotkham;
			frm_chuyenVTTHvaotronggoiDV.ShowDialog();
			if (!frm_chuyenVTTHvaotronggoiDV.m_blnCancel)
			{
				this.LaythongtinPhieudieutri();
			}
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0029E468 File Offset: 0x0029C668
		private void grdChandoan_SelectionChanged(object sender, EventArgs e)
		{
			string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_CHANDOANKCB_THEOPHIEUDIEUTRI", "1", false);
			if (this.objLuotkham == null || !Utility.isValidGrid(this.grdChandoan) || a == "0" || (a == "1" && this.objPhieudieutri == null))
			{
				this.ClearChandoan();
				this.EnableChandoan(false);
				this.ModifyCommmands();
			}
			else
			{
				this.txtIdChandoan.Text = Utility.getValueOfGridCell(this.grdChandoan, KcbChandoanKetluan.Columns.IdChandoan).ToString();
				KcbChandoanKetluan kcbChandoanKetluan = ReadOnlyRecord<KcbChandoanKetluan>.FetchByID(Utility.Int32Dbnull(this.txtIdChandoan.Text, -1));
				if (kcbChandoanKetluan != null)
				{
					this.txtMach.Text = kcbChandoanKetluan.Mach;
					this.txtNhietDo.Text = kcbChandoanKetluan.Nhietdo;
					this.txtHa.Text = kcbChandoanKetluan.Huyetap;
					this.txtNhipTho.Text = kcbChandoanKetluan.Nhiptho;
					this.txtNhipTim.Text = kcbChandoanKetluan.Nhiptim;
					this.txtChanDoan._Text = kcbChandoanKetluan.Chandoan;
					this.txtChanDoanKemTheo._Text = kcbChandoanKetluan.ChandoanKemtheo;
					this.dtpNgaychandoan.Value = kcbChandoanKetluan.NgayChandoan;
					this.txtMaBenhChinh.SetCode(kcbChandoanKetluan.MabenhChinh);
					this.dt_ICD_PHU.Clear();
					string mabenhPhu = kcbChandoanKetluan.MabenhPhu;
					if (!string.IsNullOrEmpty(mabenhPhu))
					{
						string[] array = mabenhPhu.Split(new char[]
						{
							','
						});
						foreach (string text in array)
						{
							if (!string.IsNullOrEmpty(text))
							{
								DataRow dataRow = this.dt_ICD_PHU.NewRow();
								dataRow[DmucBenh.Columns.MaBenh] = text;
								dataRow[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text);
								this.dt_ICD_PHU.Rows.Add(dataRow);
								this.dt_ICD_PHU.AcceptChanges();
							}
						}
						this.grd_ICD.DataSource = this.dt_ICD_PHU;
					}
					this.cmdXoachandoan.Enabled = (this.cmdSuachandoan.Enabled = Utility.Byte2Bool(kcbChandoanKetluan.Noitru));
				}
				else
				{
					this.ClearChandoan();
					this.EnableChandoan(false);
				}
			}
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0029E6F0 File Offset: 0x0029C8F0
		private void ClearChandoan()
		{
			this.txtChanDoan.ResetText();
			this.txtChanDoanKemTheo.ResetText();
			this.txtMach.Clear();
			this.txtNhietDo.Clear();
			this.txtHa.Clear();
			this.txtNhipTho.Clear();
			this.txtNhipTim.Clear();
			this.dtpNgaychandoan.Value = globalVariables.SysDate;
			this.txtMaBenhphu.Clear();
			this.txtMaBenhChinh.Clear();
			if (this.dt_ICD_PHU != null)
			{
				this.dt_ICD_PHU.Clear();
			}
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0029E794 File Offset: 0x0029C994
		private void EnableChandoan(bool _enable)
		{
			this.txtMach.Enabled = _enable;
			this.txtNhietDo.Enabled = _enable;
			this.txtChanDoan.Enabled = _enable;
			this.txtChanDoanKemTheo.Enabled = _enable;
			this.txtHa.Enabled = _enable;
			this.txtNhipTim.Enabled = _enable;
			this.txtNhipTho.Enabled = _enable;
			this.dtpNgaychandoan.Enabled = _enable;
			this.txtMaBenhphu.Enabled = _enable;
			this.txtMaBenhChinh.Enabled = _enable;
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0029E824 File Offset: 0x0029CA24
		private bool isValidChandoan()
		{
			bool result;
			if (this.objLuotkham != null && Utility.DoTrim(this.txtMaBenhChinh.MyCode) == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập ít nhất Mã bệnh chính để tạo dữ liệu chẩn đoán", true);
				this.txtMaBenhChinh.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0029E888 File Offset: 0x0029CA88
		private void cmdGhichandoan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidChandoan())
				{
					KcbChandoanKetluan kcbChandoanKetluan = new KcbChandoanKetluan();
					if (this.m_enActChandoan == action.Update)
					{
						kcbChandoanKetluan = ReadOnlyRecord<KcbChandoanKetluan>.FetchByID(Utility.Int32Dbnull(this.txtIdChandoan.Text, -1));
						kcbChandoanKetluan.MarkOld();
						kcbChandoanKetluan.IsNew = false;
					}
					else
					{
						kcbChandoanKetluan = new KcbChandoanKetluan();
						kcbChandoanKetluan.IsNew = true;
					}
					kcbChandoanKetluan.MaLuotkham = this.objLuotkham.MaLuotkham;
					kcbChandoanKetluan.IdBenhnhan = this.objLuotkham.IdBenhnhan;
					kcbChandoanKetluan.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.MyCode, "");
					kcbChandoanKetluan.Nhommau = this.txtNhommau.Text;
					kcbChandoanKetluan.Nhietdo = Utility.sDbnull(this.txtNhietDo.Text);
					kcbChandoanKetluan.Huyetap = this.txtHa.Text;
					kcbChandoanKetluan.Mach = this.txtMach.Text;
					kcbChandoanKetluan.Nhiptim = Utility.sDbnull(this.txtNhipTim.Text);
					kcbChandoanKetluan.Nhiptho = Utility.sDbnull(this.txtNhipTho.Text);
					kcbChandoanKetluan.Chieucao = Utility.sDbnull(this.txtChieucao.Text);
					kcbChandoanKetluan.Cannang = Utility.sDbnull(this.txtCannang.Text);
					kcbChandoanKetluan.HuongDieutri = "";
					kcbChandoanKetluan.SongayDieutri = new short?(0);
					if (this.cboBSDieutri.SelectedIndex > 0)
					{
						kcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.cboBSDieutri.SelectedValue, -1);
					}
					else
					{
						kcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
					}
					string danhsachBenhphu = this.GetDanhsachBenhphu();
					kcbChandoanKetluan.MabenhPhu = Utility.sDbnull(danhsachBenhphu.ToString(), "");
					KcbChandoanKetluan kcbChandoanKetluan2 = kcbChandoanKetluan;
					short? idKhoanoitru = this.objLuotkham.IdKhoanoitru;
					kcbChandoanKetluan2.IdKhoanoitru = ((idKhoanoitru != null) ? new int?((int)idKhoanoitru.GetValueOrDefault()) : null);
					kcbChandoanKetluan.IdBuong = this.objLuotkham.IdBuong;
					kcbChandoanKetluan.IdGiuong = this.objLuotkham.IdGiuong;
					kcbChandoanKetluan.IdBuonggiuong = this.objLuotkham.IdRavien;
					kcbChandoanKetluan.IdKham = ((this.objPhieudieutri == null) ? -1L : this.objPhieudieutri.IdPhieudieutri);
					kcbChandoanKetluan.NgayTao = this.dtpCreatedDate.Value;
					kcbChandoanKetluan.NguoiTao = globalVariables.UserName;
					kcbChandoanKetluan.NgayChandoan = this.dtpNgaychandoan.Value;
					kcbChandoanKetluan.Ketluan = "";
					kcbChandoanKetluan.Chandoan = Utility.ReplaceString(this.txtChanDoan.Text);
					kcbChandoanKetluan.ChandoanKemtheo = Utility.sDbnull(this.txtChanDoanKemTheo.Text);
					kcbChandoanKetluan.IdPhieudieutri = new long?((this.objPhieudieutri == null) ? -1L : this.objPhieudieutri.IdPhieudieutri);
					kcbChandoanKetluan.MotaBenhchinh = this.txtMaBenhChinh.Text;
					kcbChandoanKetluan.Noitru = 1;
					kcbChandoanKetluan.Save();
					DataRow[] array = this.m_dtChandoanKCB.Select(KcbChandoanKetluan.Columns.IdChandoan + "=" + kcbChandoanKetluan.IdChandoan.ToString());
					if (array.Length > 0)
					{
						Utility.FromObjectToDatarow(kcbChandoanKetluan, ref array[0]);
						array[0]["sNgay_chandoan"] = this.dtpNgaychandoan.Text;
						Utility.GotoNewRowJanus(this.grdChandoan, KcbChandoanKetluan.Columns.IdChandoan, kcbChandoanKetluan.IdChandoan.ToString());
						this.m_dtChandoanKCB.AcceptChanges();
					}
					else
					{
						DataRow dataRow = this.m_dtChandoanKCB.NewRow();
						Utility.FromObjectToDatarow(kcbChandoanKetluan, ref dataRow);
						dataRow["sNgay_chandoan"] = this.dtpNgaychandoan.Text;
						this.m_dtChandoanKCB.Rows.Add(dataRow);
						this.m_dtChandoanKCB.AcceptChanges();
						Utility.GotoNewRowJanus(this.grdChandoan, KcbChandoanKetluan.Columns.IdChandoan, kcbChandoanKetluan.IdChandoan.ToString());
					}
					this.EnableChandoan(false);
					this.cmdGhichandoan.Enabled = (this.cmdHuychandoan.Enabled = false);
					this.ModifyCommmands();
					this.grdChandoan_SelectionChanged(this.grdChandoan, e);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0029ED04 File Offset: 0x0029CF04
		private void cmdHuychandoan_Click(object sender, EventArgs e)
		{
			this.m_enActChandoan = action.FirstOrFinished;
			this.EnableChandoan(false);
			this.ModifyCommmands();
			this.grdChandoan_SelectionChanged(this.grdChandoan, e);
			this.cmdGhichandoan.Enabled = (this.cmdHuychandoan.Enabled = false);
			this.cmdHuychandoan.SendToBack();
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0029ED60 File Offset: 0x0029CF60
		private void cmdXoachandoan_Click(object sender, EventArgs e)
		{
			string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_CHANDOANKCB_THEOPHIEUDIEUTRI", "1", false);
			if (this.objLuotkham != null && !Utility.isValidGrid(this.grdChandoan) && (a == "0" || (a == "1" && this.objPhieudieutri != null)))
			{
				Utility.ShowMsg("Bạn phải chọn chẩn đoán trên lưới trước khi thực hiện xóa.");
			}
			else
			{
				if (this.grdChandoan.GetCheckedRows().Length <= 0)
				{
					this.grdChandoan.CurrentRow.IsChecked = true;
				}
				this.XoaChandoan();
				this.ModifyCommmands();
			}
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0029EE0C File Offset: 0x0029D00C
		private void cmdSuachandoan_Click(object sender, EventArgs e)
		{
			this.cmdThemchandoan.Enabled = (this.cmdSuachandoan.Enabled = (this.cmdXoachandoan.Enabled = false));
			this.cmdGhichandoan.Enabled = (this.cmdHuychandoan.Enabled = true);
			this.cmdHuychandoan.BringToFront();
			this.EnableChandoan(true);
			this.m_enActChandoan = action.Update;
			this.txtMach.Focus();
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0029EE88 File Offset: 0x0029D088
		private void cmdThemchandoan_Click(object sender, EventArgs e)
		{
			this.cmdThemchandoan.Enabled = (this.cmdSuachandoan.Enabled = (this.cmdXoachandoan.Enabled = false));
			this.cmdGhichandoan.Enabled = (this.cmdHuychandoan.Enabled = true);
			this.cmdHuychandoan.BringToFront();
			this.ClearChandoan();
			this.EnableChandoan(true);
			this.m_enActChandoan = action.Insert;
			this.dtpNgaychandoan.Value = globalVariables.SysDate;
			this.txtMach.Focus();
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0029EF1C File Offset: 0x0029D11C
		private void grdGoidichvu_DoubleClick(object sender, EventArgs e)
		{
			this.grdGoidichvu_SelectionChanged(this.grdGoidichvu, e);
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0029EF30 File Offset: 0x0029D130
		private void cmdInphieuVT_tronggoi_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdVTTH_tronggoi))
			{
				int presID = Utility.Int32Dbnull(this.grdVTTH_tronggoi.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				this.PrintPres(presID, "PHIẾU VẬT TƯ TRONG GÓI");
			}
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0029EF74 File Offset: 0x0029D174
		private void cmdXoaphieuVT_tronggoi_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.IsValidVTTH_delete_trongoi())
				{
					this.PerformActionDeleteVTTH_tronggoi();
					this.ModifyCommmands();
				}
			}
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0029EFA8 File Offset: 0x0029D1A8
		private void cmdSuaphieuVT_tronggoi_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdSuaphieuVT_tronggoi.Enabled)
				{
					this.SuaphieuVattu_tronggoi();
				}
			}
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0029EFDC File Offset: 0x0029D1DC
		private void cmdThemphieuVT_tronggoi_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdThemphieuVT_tronggoi.Enabled)
				{
					this.ThemphieuVattu_tronggoi();
				}
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x0029F03C File Offset: 0x0029D23C
		private bool CanUpdateVTTH()
		{
			EnumerableRowCollection<DataRow> source = from p in this.m_dtVTTH_tronggoi.AsEnumerable()
			where Utility.Int32Dbnull(p[KcbDonthuocChitiet.Columns.TrangThai], 0) == 0
			select p;
			return source.Count<DataRow>() > 0;
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0029F087 File Offset: 0x0029D287
		private void grdGoidichvu_SelectionChanged(object sender, EventArgs e)
		{
			this.LayVTTHtronggoi();
			this.ModifyCommmands();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0029F098 File Offset: 0x0029D298
		private void LayVTTHtronggoi()
		{
			try
			{
				if (Utility.isValidGrid(this.grdGoidichvu))
				{
					this.m_dtVTTH_tronggoi = this._KCB_THAMKHAM.NoitruLaythongtinVTTHTrongoi(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this.malankham, ""), Utility.Int32Dbnull(this.txtIdPhieudieutri.Text), Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh))).Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdVTTH_tronggoi, this.m_dtVTTH_tronggoi, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
				}
				else if (this.m_dtVTTH_tronggoi != null)
				{
					this.m_dtVTTH_tronggoi.Clear();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0029F180 File Offset: 0x0029D380
		private void cmdNoitruConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0029F1A0 File Offset: 0x0029D3A0
		private void grdPresDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommmands();
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0029F1AC File Offset: 0x0029D3AC
		private void cmdXoaphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.IsValidVTTH_delete())
				{
					this.PerformActionDeleteVTTH();
					this.ModifyCommmands();
				}
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0029F1E0 File Offset: 0x0029D3E0
		private void cmdInphieuVT_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdVTTH))
			{
				int presID = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				this.PrintPres(presID, "PHIẾU VẬT TƯ NGOÀI GÓI");
			}
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0029F224 File Offset: 0x0029D424
		private void cmdSuaphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdSuaphieuVT.Enabled)
				{
					this.SuaphieuVattu();
				}
			}
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0029F258 File Offset: 0x0029D458
		private void cmdThemphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdThemphieuVT.Enabled)
				{
					this.ThemphieuVattu();
				}
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0029F28C File Offset: 0x0029D48C
		private void cmdIngoiDV_Click(object sender, EventArgs e)
		{
			try
			{
				string text = "";
				int vAssignId = Utility.Int32Dbnull(this.grdGoidichvu.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
				string vAssignCode = Utility.sDbnull(this.grdGoidichvu.GetValue(KcbChidinhcl.Columns.MaChidinh), -1);
				string nhomincls = "ALL";
				KcbInphieu.InphieuChidinhCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, vAssignId, vAssignCode, nhomincls, 0, this.chkintachgoidichvu.Checked, ref text);
				if (text != "")
				{
					this.cboLaserPrinters.Text = text;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0029F350 File Offset: 0x0029D550
		private void cmdXoagoiDV_Click(object sender, EventArgs e)
		{
			if (this.IsValidGoidichvu())
			{
				this.XoaGoidichvu();
				this.ModifyCommmands();
			}
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x0029F378 File Offset: 0x0029D578
		private void cmdSuagoiDV_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (this.InValiUpdateChiDinh())
					{
						frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("GOI", 1);
						frm_KCB_CHIDINH_CLS.HosStatus = 1;
						frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
						frm_KCB_CHIDINH_CLS.Exam_ID = -1;
						frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
						frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
						frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = Utility.sDbnull(this.grdGoidichvu.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
						frm_KCB_CHIDINH_CLS.ShowDialog();
						if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
						{
							this.LaythongtinPhieudieutri();
							this.TinhtoanTongchiphi();
							this.ModifyCommmands();
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi trong quá trình sửa phiếu :" + e);
				}
			}
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0029F484 File Offset: 0x0029D684
		private void cmdThemgoiDV_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (this.cmdInsertAssign.Enabled)
					{
						frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("GOI", 1);
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
						frm_KCB_CHIDINH_CLS.Exam_ID = -1;
						frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
						frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
						frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
						frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
						frm_KCB_CHIDINH_CLS.HosStatus = 1;
						frm_KCB_CHIDINH_CLS.ShowDialog();
						if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
						{
							this.LaythongtinPhieudieutri();
							this.TinhtoanTongchiphi();
							if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
							{
								this.grdGoidichvu.GroupMode = GroupMode.Collapsed;
							}
							Utility.GotoNewRowJanus(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChidinh, frm_KCB_CHIDINH_CLS.txtAssign_ID.Text);
							this.ModifyCommmands();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0029F5EC File Offset: 0x0029D7EC
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
			this.Cauhinh();
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0029F614 File Offset: 0x0029D814
		private void Cauhinh()
		{
			this.txtSongay.Text = PropertyLib._NoitruProperties.Songayhienthi.ToString();
			string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHIKE_VTTH_THEOGOI", "0", false);
			this.pnlVTTHTronggoi.Height = ((a == "1") ? 50 : 0);
			this.pnlVTTHTronggoi.Visible = (a == "1");
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0029F688 File Offset: 0x0029D888
		private void cmdSaochep_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn bệnh nhân trước khi thực hiện sao chép phiếu điều trị");
			}
			else if (Utility.Int32Dbnull(this.objLuotkham.IdKhoanoitru, 0) != this.idKhoaNoitru)
			{
				Utility.ShowMsg(string.Format("Khoa nội trú hiện tại của Bệnh nhân đang khác khoa tìm kiếm nên bạn không được phép sao chép phiếu điều trị.\nBạn có thể chọn vào thời điểm nằm nội trú tại khoa " + this.tenkhoanoitru + "Sau đó nhấn đúp chuột để thêm mới(hoặc sửa) phiếu điều trị cho khoảng thời gian đó.", Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_khoanoitru"), this.tenkhoanoitru));
			}
			else
			{
				frm_Saochep_phieudieutri frm_Saochep_phieudieutri = new frm_Saochep_phieudieutri();
				frm_Saochep_phieudieutri.objLuotkham = this.objLuotkham;
				frm_Saochep_phieudieutri._OnCopyComplete += this._Saochep_phieudieutri__OnCopyComplete;
				frm_Saochep_phieudieutri.ShowDialog();
			}
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0029F743 File Offset: 0x0029D943
		private void _Saochep_phieudieutri__OnCopyComplete()
		{
			this.HienthithongtinBN();
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0029F750 File Offset: 0x0029D950
		private void cmdInphieudieutri_Click(object sender, EventArgs e)
		{
			new frm_InPhieudieutri
			{
				objLuotkham = this.objLuotkham
			}.ShowDialog();
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x0029F777 File Offset: 0x0029D977
		private void cmdxoaphieudieutri_Click(object sender, EventArgs e)
		{
			this.XoaPhieudieutri();
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x0029F781 File Offset: 0x0029D981
		private void cmdSuaphieudieutri_Click(object sender, EventArgs e)
		{
			this.SuaPhieudieutri();
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x0029F78B File Offset: 0x0029D98B
		private void cmdthemphieudieutri_Click(object sender, EventArgs e)
		{
			this.Themphieudieutri();
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0029F798 File Offset: 0x0029D998
		private bool IsValidCommon()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn cần chọn Bệnh nhân!");
				result = false;
			}
			else if (Utility.Byte2Bool(this.objNoitruPhanbuonggiuong.TrangthaiChotkhoa))
			{
				Utility.ShowMsg("Thời điểm nằm buồng giường bạn đang chọn đã được chốt khoa nên bạn không thể thao tác");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để ra viện nên bạn không thể thao tác");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú để ra viện nên bạn không thể thao tácn");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã kết thúc điều trị nội trú(Đã thanh toán xong) nên bạn không thể thao tác");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0029F864 File Offset: 0x0029DA64
		private void Themphieudieutri()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.objNoitruPhanbuonggiuong == null)
				{
					this.uiTabPhieudieutri.SelectedTab = this.uiTabPhieudieutri.TabPages["Buonggiuong"];
					Utility.ShowMsg("Bạn cần chọn Thông tin Khoa-Buồng-Giường(Thời điểm) lập phiếu điều trị cho Bệnh nhân");
				}
				else if (Utility.Int16Dbnull(this.objNoitruPhanbuonggiuong.IdBuong, 0) <= 0 || Utility.Int16Dbnull(this.objNoitruPhanbuonggiuong.IdBuong, 0) <= 0)
				{
					Utility.ShowMsg("Hệ thống phát hiện Bệnh nhân chưa được phân buồng giường cho lần chuyển khoa gần nhất nên bạn không thể lập phiếu điều trị được.");
				}
				else if (Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdBuongGiuong, NoitruPhanbuonggiuong.Columns.IdKhoanoitru.ToString()), 0) != this.idKhoaNoitru)
				{
					Utility.ShowMsg(string.Format("Khoa lập phiếu điều trị {0} khác so với khoa tìm kiếm {1} nên bạn không thể lập phiếu điều trị. Đề nghị chọn lại", Utility.GetValueFromGridColumn(this.grdBuongGiuong, "ten_khoanoitru"), this.tenkhoanoitru));
				}
				else if (this.IsValidCommon())
				{
					if (!THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && !new noitru_TamungHoanung().DathanhtoanhetNgoaitru(this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham))
					{
						Utility.SetMsg(this.lblMsg, "Bệnh nhân Dịch vụ chưa thanh toán hết tiền ngoại trú nên không được phép lập phiếu điều trị", true);
					}
					else
					{
						frm_themphieudieutri frm_themphieudieutri = new frm_themphieudieutri();
						frm_themphieudieutri.txtTreat_ID.Text = "-1";
						frm_themphieudieutri.grdList = this.grdPhieudieutri;
						frm_themphieudieutri.em_Action = action.Insert;
						frm_themphieudieutri.p_TreatMent = this.m_dtPhieudieutri;
						frm_themphieudieutri.objBuongGiuong = this.objNoitruPhanbuonggiuong;
						frm_themphieudieutri.objLuotkham = this.objLuotkham;
						frm_themphieudieutri.objPhieudieutri = new NoitruPhieudieutri();
						frm_themphieudieutri.ShowDialog();
						if (frm_themphieudieutri.b_Cancel)
						{
							if (this.uiTabPhieudieutri.SelectedTab != this.tabPagePhieuDieuTri)
							{
								this.uiTabPhieudieutri.SelectedTab = this.tabPagePhieuDieuTri;
							}
							Utility.GotoNewRowJanus(this.grdPhieudieutri, NoitruPhieudieutri.Columns.IdPhieudieutri, Utility.sDbnull(frm_themphieudieutri.txtTreat_ID.Text, -1));
						}
						this.ModifyCommandPhieudieutri();
					}
				}
			}
			catch (Exception arg)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(string.Format("Lỗi trong quá trình :{0}", arg));
				}
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0029FAE4 File Offset: 0x0029DCE4
		private void SuaPhieudieutri()
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					int keyValue = Utility.Int32Dbnull(this.grdPhieudieutri.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1);
					frm_themphieudieutri frm_themphieudieutri = new frm_themphieudieutri();
					frm_themphieudieutri.objBuongGiuong = null;
					frm_themphieudieutri.objLuotkham = this.objLuotkham;
					frm_themphieudieutri.grdList = this.grdPhieudieutri;
					frm_themphieudieutri.em_Action = action.Update;
					frm_themphieudieutri.p_TreatMent = this.m_dtPhieudieutri;
					frm_themphieudieutri.txtTreat_ID.Text = keyValue.ToString();
					frm_themphieudieutri.objPhieudieutri = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(keyValue);
					frm_themphieudieutri.ShowDialog();
					if (frm_themphieudieutri.b_Cancel)
					{
					}
					this.ModifyCommandPhieudieutri();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0029FBE0 File Offset: 0x0029DDE0
		private void XoaPhieudieutri()
		{
			try
			{
				List<int> lstIdPhieudieutri = new List<int>();
				if (this.grdPhieudieutri.GetCheckedRows().Length < 0)
				{
					if (Utility.isValidGrid(this.grdPhieudieutri))
					{
						Utility.ShowMsg("Bạn phải thực hiện chọn một phiếu điều trị để xóa");
						this.grdPhieudieutri.Focus();
						return;
					}
				}
				foreach (GridEXRow gridEXRow in this.grdPhieudieutri.GetCheckedRows())
				{
					int treat_ID = Utility.Int32Dbnull(this.grdPhieudieutri.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1);
					if (!this.IsValidBeforeDelete(treat_ID))
					{
						return;
					}
				}
				lstIdPhieudieutri = (from p in this.grdPhieudieutri.GetCheckedRows()
				select Utility.Int32Dbnull(p.Cells[NoitruPhieudieutri.Columns.IdPhieudieutri].Value, -1)).ToList<int>();
				string msg = (this.grdPhieudieutri.GetCheckedRows().Length > 0) ? "Bạn có chắc chắn muốn xóa các phiếu điều trị đang chọn hay không?" : string.Format("Bạn có chắc chắn muốn xóa phiếu điều trị của ngày {0} hay không?", Utility.sDbnull(this.grdPhieudieutri.GetValue("sngay_dieutri")));
				if (Utility.AcceptQuestion(msg, "Thông báo", true))
				{
					ActionResult actionResult = new noitru_phieudieutri().Xoaphieudieutri(lstIdPhieudieutri);
					if (this.grdPhieudieutri.GetCheckedRows().Length > 0)
					{
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 != ActionResult.Success)
							{
								if (actionResult2 == ActionResult.IsNotUserName)
								{
									Utility.ShowMsg("Phiếu chỉ định này không phải của bạn, Bạn không có quyền xóa", "Thông báo", MessageBoxIcon.Exclamation);
								}
							}
							else
							{
								foreach (GridEXRow gridEXRow in this.grdPhieudieutri.GetCheckedRows())
								{
									gridEXRow.Delete();
									this.grdPhieudieutri.UpdateData();
									this.grdPhieudieutri.Refresh();
									this.m_dtPhieudieutri.AcceptChanges();
								}
								Utility.SetMsg(this.lblMsg, "Xóa phiếu điều trị thành công", false);
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình xóa thông tin", "Thông báo", MessageBoxIcon.Hand);
						}
					}
					else
					{
						this.XoaPhieuDieuTri(Utility.Int32Dbnull(this.grdPhieudieutri.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1));
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.grdPhieudieutri_SelectionChanged(this.grdPhieudieutri, new EventArgs());
				this.ModifyCommandPhieudieutri();
				this.ModifyCommmands();
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0029FE90 File Offset: 0x0029E090
		private void ModifyCommandPhieudieutri()
		{
			this.cmdthemphieudieutri.Enabled = (Utility.isValidGrid(this.grdPatientList) && this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 2);
			this.cmdSuaphieudieutri.Enabled = (Utility.isValidGrid(this.grdPhieudieutri) && this.objPhieudieutri != null && this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 2);
			this.cmdxoaphieudieutri.Enabled = (Utility.isValidGrid(this.grdPhieudieutri) && this.objPhieudieutri != null && this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 2);
			this.cmdInphieudieutri.Enabled = (Utility.isValidGrid(this.grdPhieudieutri) && this.objPhieudieutri != null && this.objLuotkham != null);
			this.cmdSaochep.Enabled = (Utility.isValidGrid(this.grdPatientList) && this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 2);
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0029FFB8 File Offset: 0x0029E1B8
		private void grdPhieudieutri_SelectionChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasLoaded)
			{
				if (PropertyLib._NoitruProperties.ViewOnClick && !this._buttonClick)
				{
					this.Selectionchanged();
				}
				this._buttonClick = false;
			}
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0029FFFC File Offset: 0x0029E1FC
		private void Selectionchanged()
		{
			try
			{
				if (Utility.isValidGrid(this.grdPhieudieutri))
				{
					this._CurIdPhieudieutri = Utility.Int32Dbnull(Utility.sDbnull(this.grdPhieudieutri.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1), -1);
					this.txtIdPhieudieutri.Text = this._CurIdPhieudieutri.ToString();
					this.objPhieudieutri = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(this._CurIdPhieudieutri);
					if (this.objPhieudieutri != null)
					{
						this.dtpNgaylapphieu.Value = this.objPhieudieutri.NgayDieutri.Value;
						this.cboBSDieutri.SelectedIndex = Utility.GetSelectedIndex(this.cboBSDieutri, Utility.sDbnull(this.objPhieudieutri.IdBacsi, "-1"));
						this.BuildContextMenu();
						this.LaythongtinPhieudieutri();
					}
					else
					{
						this.txtIdPhieudieutri.Text = "-1";
						this.grdPresDetail.DataSource = null;
						this.grdAssignDetail.DataSource = null;
						this.grdVTTH.DataSource = null;
					}
				}
				else
				{
					this.txtIdPhieudieutri.Text = "-1";
					this.grdPresDetail.DataSource = null;
					this.grdAssignDetail.DataSource = null;
					this.grdVTTH.DataSource = null;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommandPhieudieutri();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x002A01B4 File Offset: 0x0029E3B4
		private int date2Int(string date)
		{
			string[] array = date.Split(new char[]
			{
				'/'
			});
			return Utility.Int32Dbnull(array[2] + array[1] + array[0], 0);
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x002A01F4 File Offset: 0x0029E3F4
		private void BuildContextMenu()
		{
			this.ctxPhieudieutri.Items.Clear();
			if (!Utility.isValidGrid(this.grdPhieudieutri))
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("Bạn cần chọn phiếu điều trị trước khi thực hiện sao chép");
				this.ctxPhieudieutri.Items.Add(toolStripMenuItem);
			}
			else
			{
				this._CurIdPhieudieutri = Utility.Int32Dbnull(this.grdPhieudieutri.CurrentRow.Cells[NoitruPhieudieutri.Columns.IdPhieudieutri].Value.ToString());
				string text = this.grdPhieudieutri.CurrentRow.Cells["sngay_dieutri"].Value.ToString();
				int num = this.date2Int(text);
				DataRow[] array = this.m_dtPhieudieutri.Select("1=1", "sngay_dieutri DESC");
				int num2 = 1;
				foreach (DataRow dataRow in array)
				{
					string date = dataRow["sngay_dieutri"].ToString();
					int num3 = this.date2Int(date);
					int num4 = Utility.Int32Dbnull(dataRow[NoitruPhieudieutri.Columns.IdPhieudieutri].ToString(), -1);
					if (num4 != this._CurIdPhieudieutri && (PropertyLib._NoitruProperties.Songaysaochep == 0 || num2 <= PropertyLib._NoitruProperties.Songaysaochep) && (!PropertyLib._NoitruProperties.Saochepngaytruocdo || (PropertyLib._NoitruProperties.Saochepngaytruocdo && num3 < num)))
					{
						num2++;
						string text2 = "Sao chép đơn thuốc của phiếu điều trị ngày:" + dataRow["sngay_dieutri"].ToString();
						ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(text2);
						toolStripMenuItem.Tag = num4 + "!" + text;
						this.ctxPhieudieutri.Items.Add(toolStripMenuItem);
						toolStripMenuItem.Click += this.newItem_Click;
					}
				}
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x002A03E4 File Offset: 0x0029E5E4
		private void newItem_Click(object sender, EventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
			string[] array = toolStripMenuItem.Tag.ToString().Split(new char[]
			{
				'!'
			});
			int num = Utility.Int32Dbnull(array[0], -1);
			if (num != -1)
			{
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdPhieudieutriColumn).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocCollection>();
				if (kcbDonthuocCollection.Count <= 0)
				{
					Utility.ShowMsg("Phiếu điều trị bạn chọn để sao chép không có đơn thuốc. Mời bạn kiểm tra lại");
				}
				else
				{
					string[] array2 = array[1].Split(new char[]
					{
						'/'
					});
					DateTime pres_date = new DateTime(Convert.ToInt32(array2[2]), Convert.ToInt32(array2[1]), Convert.ToInt32(array2[0]));
					if (new noitru_phieudieutri().SaochepDonthuoc(this._CurIdPhieudieutri, this.objLuotkham, kcbDonthuocCollection, pres_date) == ActionResult.Success)
					{
						Utility.ShowMsg("Đã sao chép đơn thuốc thành công. Nhấn OK để kết thúc");
					}
					else
					{
						Utility.ShowMsg("Lỗi khi sao chép đơn thuốc. Liên hệ VSS để được trợ giúp!");
					}
					this.Selectionchanged();
				}
			}
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x002A0504 File Offset: 0x0029E704
		private void grdPhieudieutri_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "colView")
			{
				this._buttonClick = true;
				this.Selectionchanged();
			}
			if (e.Column.Key == "colDelete")
			{
				if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa thông tin phiếu điều trị", "Thông báo", true))
				{
					this.XoaPhieuDieuTri(Utility.Int32Dbnull(this.grdPhieudieutri.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1));
				}
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x002A0598 File Offset: 0x0029E798
		private void XoaPhieuDieuTri(int IdPhieudieutri)
		{
			try
			{
				if (this.IsValidBeforeDelete(IdPhieudieutri))
				{
					ActionResult actionResult = new noitru_phieudieutri().Xoaphieudieutri(new List<int>
					{
						IdPhieudieutri
					});
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdPhieudieutri.CurrentRow.Delete();
							this.grdPhieudieutri.UpdateData();
							this.grdPhieudieutri.Refresh();
							this.m_dtPhieudieutri.AcceptChanges();
							Utility.SetMsg(this.lblMsg, "Xóa phiếu điều trị thành công", false);
							if (!Utility.isValidGrid(this.grdPhieudieutri))
							{
								this._CurIdPhieudieutri = -1;
								this.objPhieudieutri = null;
							}
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình xóa thông tin", "Thông báo", MessageBoxIcon.Hand);
					}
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
				this.grdPhieudieutri_SelectionChanged(this.grdPhieudieutri, new EventArgs());
				this.ModifyCommandPhieudieutri();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x002A06C0 File Offset: 0x0029E8C0
		private bool IsValidBeforeDelete(int Treat_ID)
		{
			if (!globalVariables.IsAdmin)
			{
				if (globalVariables.UserName != Utility.GetValueFromGridColumn(this.grdPhieudieutri, NoitruPhieudieutri.Columns.NguoiTao))
				{
					Utility.ShowMsg("Phiếu điều trị không phải của bạn tạo,Bạn không có quyền xóa thông tin ");
					return false;
				}
			}
			int value = -1;
			StoredProcedure storedProcedure = SPs.NoitruKiemtraXoaphieudieutri(new int?(Treat_ID), new int?(value));
			storedProcedure.Execute();
			switch (Utility.Int32Dbnull(storedProcedure.OutputValues[0], -1))
			{
			case 1:
				Utility.ShowMsg(string.Format("Đơn thuốc thuộc phiếu điều trị Id={0} đã được tổng hợp(hoặc đã lĩnh thuốc) nên bạn không thể xóa. Đề nghị kiểm tra lại!", Treat_ID.ToString()));
				return false;
			case 2:
				Utility.ShowMsg(string.Format("Đơn thuốc thuộc phiếu điều trị Id={0} đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại!", Treat_ID.ToString()));
				return false;
			case 3:
				Utility.ShowMsg(string.Format("Một số chỉ dịnh Cận lâm sàng thuộc phiếu điều trị Id={0} đã được chuyển cận(hoặc có kết quả) nên bạn không thể xóa. Đề nghị kiểm tra lại!", Treat_ID.ToString()));
				return false;
			case 4:
				Utility.ShowMsg(string.Format("Một số chỉ dịnh Cận lâm sàng thuộc phiếu điều trị Id={0} đã được thanh toán. Đề nghị kiểm tra lại!", Treat_ID.ToString()));
				return false;
			}
			return true;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x002A07DC File Offset: 0x0029E9DC
		private void txtChanDoan__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtChanDoan.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoan.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtChanDoan.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtChanDoan.myCode;
					this.txtChanDoan.Init();
					this.txtChanDoan.SetCode(myCode);
					this.txtChanDoan.Focus();
				}
			}
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x002A0878 File Offset: 0x0029EA78
		private void txtNhommau__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtNhommau.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhommau.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtNhommau.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtNhommau.myCode;
					this.txtNhommau.Init();
					this.txtNhommau.SetCode(myCode);
					this.txtNhommau.Focus();
				}
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x002A0914 File Offset: 0x0029EB14
		private void txtNhommau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhommau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhommau.myCode;
				this.txtNhommau.Init();
				this.txtNhommau.SetCode(myCode);
				this.txtNhommau.Focus();
			}
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x002A0978 File Offset: 0x0029EB78
		private void txtChanDoan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChanDoan.myCode;
				this.txtChanDoan.Init();
				this.txtChanDoan.SetCode(myCode);
				this.txtChanDoan.Focus();
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x002A09DB File Offset: 0x0029EBDB
		private void cmdUnlock_Click(object sender, EventArgs e)
		{
			this.Unlock();
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x002A09E5 File Offset: 0x0029EBE5
		private void chkHienthichitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.grdAssignDetail.GroupMode = (this.chkHienthichitiet.Checked ? GroupMode.Expanded : GroupMode.Collapsed);
			this.grdAssignDetail.Refresh();
			Application.DoEvents();
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x002A0A18 File Offset: 0x0029EC18
		private void chkAutocollapse_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._ThamKhamProperties.TudongthugonCLS = this.chkAutocollapse.Checked;
			PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
			if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
			{
				this.grdAssignDetail.GroupMode = GroupMode.Collapsed;
			}
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x002A0A68 File Offset: 0x0029EC68
		private void cmdThamkhamConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThamKhamProperties);
			frm_Properties.ShowDialog();
			this.CauHinhThamKham();
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x002A0A90 File Offset: 0x0029EC90
		private void CauHinhThamKham()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.cboA4Donthuoc.Text = ((PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewDonthuoc.SelectedIndex = (PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1);
				this.cboA4Cls.Text = ((PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewCLS.SelectedIndex = (PropertyLib._MayInProperties.PreviewInCLS ? 0 : 1);
				this.cboA4Tomtatdieutringoaitru.Text = ((PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewTomtatdieutringoaitru.SelectedIndex = (PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru ? 0 : 1);
				this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				this.chkAutocollapse.Checked = PropertyLib._ThamKhamProperties.TudongthugonCLS;
				this.cmdPrintPres.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
			}
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x002A0BBC File Offset: 0x0029EDBC
		private void grdPatientList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.HienthithongtinBN();
			}
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x002A0BE4 File Offset: 0x0029EDE4
		private void grdPatientList_MouseClick(object sender, MouseEventArgs e)
		{
			if (PropertyLib._ThamKhamProperties.ViewAfterClick && !this._buttonClick)
			{
				this.HienthithongtinBN();
			}
			this._buttonClick = false;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x002A0C1A File Offset: 0x0029EE1A
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInDonthuoc = (this.cboPrintPreviewDonthuoc.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x002A0C41 File Offset: 0x0029EE41
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInDonthuoc = ((this.cboA4Donthuoc.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x002A0C6C File Offset: 0x0029EE6C
		private void cboPrintPreviewCLS_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInCLS = (this.cboPrintPreviewCLS.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x002A0C93 File Offset: 0x0029EE93
		private void cboA4Cls_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInCLS = ((this.cboA4Cls.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x002A0CBE File Offset: 0x0029EEBE
		private void cboPrintPreviewTomtatdieutringoaitru_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru = (this.cboPrintPreviewTomtatdieutringoaitru.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x002A0CE5 File Offset: 0x0029EEE5
		private void cboA4Tomtatdieutringoaitru_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru = ((this.cboA4Tomtatdieutringoaitru.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x002A0D10 File Offset: 0x0029EF10
		private void grdPatientList_DoubleClick(object sender, EventArgs e)
		{
			this.HienthithongtinBN();
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x002A0D1C File Offset: 0x0029EF1C
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x002A0D34 File Offset: 0x0029EF34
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

		// Token: 0x0600156A RID: 5482 RVA: 0x002A0D3E File Offset: 0x0029EF3E
		private void frm_LAOKHOA_Add_TIEPDON_BN_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x002A0D44 File Offset: 0x0029EF44
		private void AddShortCut_KETLUAN()
		{
			try
			{
				if (this.m_kl != null)
				{
					if (!this.m_kl.Columns.Contains("ShortCut"))
					{
						this.m_kl.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_kl.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucChung.Columns.Ten].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucChung.Columns.Ten].ToString().Trim());
						string text2 = dataRow[DmucChung.Columns.Ma].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x002A0F78 File Offset: 0x0029F178
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.cboKhoanoitru.SelectedValue, -1) < 0)
			{
				Utility.ShowMsg("Bạn cần chọn khoa nội trú để tìm bệnh nhân cần lập phiếu điều trị");
				this.cboKhoanoitru.Focus();
			}
			else
			{
				this.SearchPatient();
			}
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x002A0FC8 File Offset: 0x0029F1C8
		private void SearchPatient()
		{
			try
			{
				this.ClearControl();
				this.malankham = "";
				this.objPhieudieutri = null;
				this.objBenhnhan = null;
				this.objLuotkham = null;
				if (this.dt_ICD_PHU != null)
				{
					this.dt_ICD_PHU.Clear();
				}
				if (this.m_dtAssignDetail != null)
				{
					this.m_dtAssignDetail.Clear();
				}
				if (this.m_dtDonthuoc != null)
				{
					this.m_dtDonthuoc.Clear();
				}
				DateTime value = this.dtFromDate.Value;
				DateTime value2 = this.dtToDate.Value;
				if (this.txtMaluotkham.Text.Trim().Length == 8)
				{
					this.m_dtPatients = this._KCB_THAMKHAM.NoitruTimkiembenhnhan("01/01/1900", "01/01/1900", "", Utility.Int16Dbnull(-1), Utility.DoTrim(this.txtMaluotkham.Text), Utility.Int32Dbnull(this.cboKhoanoitru.SelectedValue, -1), -1, this.chkChuyenkhoa.Checked ? 1 : 0);
				}
				else
				{
					this.m_dtPatients = this._KCB_THAMKHAM.NoitruTimkiembenhnhan((!this.chkByDate.Checked) ? "01/01/1900" : value.ToString("dd/MM/yyyy"), (!this.chkByDate.Checked) ? "01/01/1900" : value2.ToString("dd/MM/yyyy"), "", Utility.Int16Dbnull(-1), Utility.DoTrim(this.txtMaluotkham.Text), Utility.Int32Dbnull(this.cboKhoanoitru.SelectedValue, -1), -1, this.chkChuyenkhoa.Checked ? 1 : 0);
				}
				if (!this.m_dtPatients.Columns.Contains("MAUSAC"))
				{
					this.m_dtPatients.Columns.Add("MAUSAC", typeof(int));
				}
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPatientList, this.m_dtPatients, true, true, "", KcbDanhsachBenhnhan.Columns.TenBenhnhan);
				if (this.grdPatientList.GetDataRows().Length == 1)
				{
					this.grdPatientList.MoveFirst();
				}
				if (!this.dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.MaBenh))
				{
					this.dt_ICD_PHU.Columns.Add(DmucBenh.Columns.MaBenh, typeof(string));
				}
				if (!this.dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.TenBenh))
				{
					this.dt_ICD_PHU.Columns.Add(DmucBenh.Columns.TenBenh, typeof(string));
				}
				this.grd_ICD.DataSource = this.dt_ICD_PHU;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommmands();
				this.ModifyCommandPhieudieutri();
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x002A12FC File Offset: 0x0029F4FC
		private void BindDoctorAssignInfo()
		{
			try
			{
				this.m_dtDoctorAssign = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 1);
				DataBinding.BindDataCombox(this.cboBSDieutri, this.m_dtDoctorAssign, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---", true);
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					if (this.cboBSDieutri.Items.Count > 0)
					{
						this.cboBSDieutri.SelectedIndex = 0;
					}
				}
				else if (this.cboBSDieutri.Items.Count > 0)
				{
					this.cboBSDieutri.SelectedIndex = Utility.GetSelectedIndex(this.cboBSDieutri, globalVariables.gv_intIDNhanvien.ToString());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x002A13C8 File Offset: 0x0029F5C8
		private void ModifyCommmands()
		{
			string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_CHANDOANKCB_THEOPHIEUDIEUTRI", "1", false);
			string a2 = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_GOIDICHVU_THEOPHIEUDIEUTRI", "1", false);
			string a3 = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_PHIEUVTTH_THEOPHIEUDIEUTRI", "1", false);
			try
			{
				this.cmdXoaDinhduong.Enabled = (this.grdChedoDinhduong.GetDataRows().Length > 0);
				this.cmdPrintPres.Enabled = (this.objLuotkham != null && this.grdPresDetail.RowCount > 0 && this.objPhieudieutri != null);
				this.cmdInphieuVT.Enabled = (this.objLuotkham != null && this.grdVTTH.RowCount > 0 && this.objPhieudieutri != null);
				this.cmdPrintAssign.Enabled = (this.objLuotkham != null && this.grdAssignDetail.RowCount > 0 && this.objPhieudieutri != null);
				this.cmdIngoiDV.Enabled = (this.objLuotkham != null && this.grdGoidichvu.RowCount > 0 && this.objPhieudieutri != null);
				this.chkintachgoidichvu.Enabled = (this.objLuotkham != null && this.cmdIngoiDV.Enabled);
				this.chkIntach.Enabled = (this.objLuotkham != null && this.cmdPrintAssign.Enabled);
				this.cboServicePrint.Enabled = (this.objLuotkham != null && this.cmdPrintAssign.Enabled);
				this.tabDiagInfo.Enabled = (this.objLuotkham != null && this.objPhieudieutri != null);
				this.cmdDeletePres.Enabled = (this.cmdUpdatePres.Enabled = (this.objLuotkham != null && this.grdPresDetail.RowCount > 0 && this.objPhieudieutri != null));
				this.cmdConfirm.Enabled = (this.cmdUpdate.Enabled = (this.cmdDelteAssign.Enabled = (this.objLuotkham != null && this.grdAssignDetail.RowCount > 0 && this.objPhieudieutri != null)));
				this.cmdSuagoiDV.Enabled = (this.cmdXoagoiDV.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdGoidichvu) && (a2 == "0" || (a2 == "1" && this.objPhieudieutri != null))));
				this.cmdSuaphieuVT_tronggoi.Enabled = (this.cmdXoaphieuVT_tronggoi.Enabled = (this.cmdInphieuVT_tronggoi.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdVTTH_tronggoi) && Utility.isValidGrid(this.grdGoidichvu) && (a2 == "0" || (a2 == "1" && this.objPhieudieutri != null)))));
				this.cmdXoachandoan.Enabled = (this.cmdSuachandoan.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdChandoan) && (a == "0" || (a == "1" && this.objPhieudieutri != null))));
				this.cmdXoaphieuVT.Enabled = (this.cmdSuaphieuVT.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdVTTH) && (a3 == "0" || (a3 == "1" && this.objPhieudieutri != null))));
				if (this.objLuotkham.TrangthaiNoitru > 3)
				{
					this.cmdThemchandoan.Enabled = (this.cmdInsertAssign.Enabled = (this.cmdConfirm.Enabled = (this.cmdUpdate.Enabled = (this.cmdDelteAssign.Enabled = (this.cmdThemgoiDV.Enabled = (this.cmdSuagoiDV.Enabled = (this.cmdXoagoiDV.Enabled = (this.cmdCreateNewPres.Enabled = (this.cmdUpdatePres.Enabled = (this.cmdDeletePres.Enabled = (this.cmdThemphieuVT.Enabled = (this.cmdSuaphieuVT.Enabled = (this.cmdXoaphieuVT.Enabled = false)))))))))))));
				}
				else
				{
					this.cmdThemchandoan.Enabled = (this.objLuotkham != null && (a == "0" || (a == "1" && this.objPhieudieutri != null)));
					this.cmdInsertAssign.Enabled = (this.objLuotkham != null && this.objPhieudieutri != null);
					this.cmdThemgoiDV.Enabled = (this.objLuotkham != null && this.IsValidCommon() && (a2 == "0" || (a2 == "1" && this.objPhieudieutri != null)));
					this.cmdThemphieuVT_tronggoi.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdGoidichvu));
					this.cmdThemphieuVT.Enabled = (this.objLuotkham != null && (a3 == "0" || (a3 == "1" && this.objPhieudieutri != null)));
					this.cmdCreateNewPres.Enabled = (this.objLuotkham != null && this.objPhieudieutri != null);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.Modify_Thuoctralai();
			}
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x002A1A5C File Offset: 0x0029FC5C
		private void LaythongtinPhieudieutri()
		{
			this.ds = this._KCB_THAMKHAM.NoitruLaythongtinclsThuocTheophieudieutri(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this.malankham, ""), Utility.Int32Dbnull(this.txtIdPhieudieutri.Text), 0, "-1");
			this.m_dtAssignDetail = this.ds.Tables[0];
			this.m_dtDonthuoc = this.ds.Tables[1];
			this.m_dtVTTH = this.ds.Tables[2];
			this.m_dtGoidichvu = this.ds.Tables[3];
			this.m_dtChandoanKCB = this.ds.Tables[4];
			this.m_dtChedoDinhduong = this.ds.Tables[5];
			Utility.SetDataSourceForDataGridEx_Basic(this.grdChedoDinhduong, this.m_dtChedoDinhduong, false, true, "", DmucChung.Columns.SttHthi);
			Utility.SetDataSourceForDataGridEx_Basic(this.grdChandoan, this.m_dtChandoanKCB, false, true, "", "");
			Utility.SetDataSourceForDataGridEx_Basic(this.grdAssignDetail, this.m_dtAssignDetail, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
			Utility.SetDataSourceForDataGridEx_Basic(this.grdGoidichvu, this.m_dtGoidichvu, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
			this.m_dtDonthuocChitiet_View = this.m_dtDonthuoc.Clone();
			foreach (object obj in this.m_dtDonthuoc.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtDonthuocChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.BnhanChitra,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.BhytChitra,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.PhuThu,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.TuTuc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.TuTuc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.IdDonthuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdDonthuoc], "-1")
				}));
				if (array.Length <= 0)
				{
					this.m_dtDonthuocChitiet_View.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this.m_dtDonthuocChitiet_View.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdPresDetail, this.m_dtDonthuocChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
			this.m_dtVTTHChitiet_View = this.m_dtVTTH.Clone();
			foreach (object obj2 in this.m_dtVTTH.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtVTTHChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1")
				}));
				if (array.Length <= 0)
				{
					this.m_dtVTTHChitiet_View.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this.m_dtVTTHChitiet_View.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdVTTH, this.m_dtVTTHChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
			this.HienThiChuyenCan();
			this.ModifyCommmands();
			this.BindingNhomInPhieu();
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x002A23E0 File Offset: 0x002A05E0
		private void BindingNhomInPhieu()
		{
			string text = "";
			if (this.m_dtAssignDetail.Rows.Count > 0)
			{
				foreach (DataRow dataRow in this.m_dtAssignDetail.AsEnumerable())
				{
					text = string.Concat(new object[]
					{
						text,
						"'",
						dataRow["nhom_in_cls"],
						"',"
					});
				}
				text = "(" + text.Remove(text.Length - 1) + ")";
			}
			DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
			if (dataTable.Rows.Count > 0 && Utility.sDbnull(text, "") != "")
			{
				DataRow[] source = dataTable.Select("MA IN " + text);
				if (source.Any<DataRow>())
				{
					dataTable = source.CopyToDataTable<DataRow>();
				}
			}
			DataBinding.BindDataCombobox(this.cboServicePrint, dataTable, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x002A2544 File Offset: 0x002A0744
		private void Get_DanhmucChung()
		{
			this.txtChanDoan.Init();
			this.txtNhommau.Init();
			this.txtChedodinhduong.Init();
			this.txtHoly.Init();
			this.txtMaBenhChinh.Init(globalVariables.gv_dtDmucBenh, new List<string>
			{
				DmucBenh.Columns.IdBenh,
				DmucBenh.Columns.MaBenh,
				DmucBenh.Columns.TenBenh
			});
			this.txtMaBenhphu.Init(globalVariables.gv_dtDmucBenh, new List<string>
			{
				DmucBenh.Columns.IdBenh,
				DmucBenh.Columns.MaBenh,
				DmucBenh.Columns.TenBenh
			});
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x002A25FC File Offset: 0x002A07FC
		private void frm_QuanlyPhieudieutri_Load(object sender, EventArgs e)
		{
			try
			{
				this.dtpPrintDate.Value = (this.dtpNgaychandoan.Value = globalVariables.SysDate);
				this.AllowTextChanged = false;
				this.ClearControl();
				this.lstVisibleColumns = Utility.GetVisibleColumns(this.grdAssignDetail);
				this.Get_DanhmucChung();
				this.LoadPhongkhamNoitru();
				this.BindDoctorAssignInfo();
				if (this.cboServicePrint.Items.Count > 0)
				{
					this.cboServicePrint.SelectedIndex = 0;
				}
				this.cboKhoanoitru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoanoitru, globalVariablesPrivate.objKhoaphong.IdKhoaphong.ToString());
				if (this.cboKhoanoitru.SelectedIndex != 0 && this.cboKhoanoitru.Items.Count == 1)
				{
					this.cboKhoanoitru.SelectedIndex = 0;
				}
				this.AllowTextChanged = true;
				this.m_blnHasLoaded = true;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_GOIDICHVU", "0", false) == "1")
				{
					this.tabDiagInfo.TabPages["tabPagegoimo"].TabVisible = true;
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi " + ex.Message);
			}
			finally
			{
				if (File.Exists(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt"))
				{
					this.chkIntach.Checked = (Convert.ToInt16(File.ReadAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt")) == 1);
				}
				this.ModifyCommmands();
				this.m_blnHasLoaded = true;
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.Select();
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x002A2804 File Offset: 0x002A0A04
		private void LoadTrangTraiIn()
		{
			try
			{
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy trạng thái in");
			}
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x002A2838 File Offset: 0x002A0A38
		private void LoadPhongkhamNoitru()
		{
			DataBinding.BindDataCombobox(this.cboKhoanoitru, THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa nội trú---", false, true);
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x002A2870 File Offset: 0x002A0A70
		private void LoadExamTypeRelation()
		{
			bool allowTextChanged = this.AllowTextChanged;
			try
			{
				this.AllowTextChanged = allowTextChanged;
			}
			catch
			{
				this.AllowTextChanged = allowTextChanged;
			}
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x002A28B0 File Offset: 0x002A0AB0
		private void cboDoctorAssign_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrEmpty(this.cboBSDieutri.Text))
				{
					this.cboBSDieutri.DroppedDown = true;
				}
				else
				{
					this.cboBSDieutri.DroppedDown = false;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x002A2910 File Offset: 0x002A0B10
		private KcbLuotkham CreatePatientExam()
		{
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.malankham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text));
			return sqlQuery.ExecuteSingle<KcbLuotkham>();
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x002A2974 File Offset: 0x002A0B74
		private void ClearControls(Control parent)
		{
			foreach (object obj in parent.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				else if (control is MaskedEditBox)
				{
					control.Text = "";
				}
				else if (control is AutoCompleteTextbox)
				{
					((AutoCompleteTextbox)control)._Text = "";
				}
				else if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
			}
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x002A2A5C File Offset: 0x002A0C5C
		private void ClearControl()
		{
			try
			{
				this.grd_ICD.DataSource = null;
				this.grdAssignDetail.DataSource = null;
				this.grdPresDetail.DataSource = null;
				this.grdVTTH.DataSource = null;
				this.grdPhieudieutri.DataSource = null;
				this.grdBuongGiuong.DataSource = null;
				this.grdChedoDinhduong.DataSource = null;
				this.grdTamung.DataSource = null;
				this.grdGoidichvu.DataSource = null;
				this.grdVTTH_tronggoi.DataSource = null;
				this.txtIdPhieudieutri.Text = "-1";
				this.txtGiuong.Clear();
				this.txtBuong.Clear();
				this.txtKhoanoitru.Clear();
				this.ClearControls(this.pnlPatientInfor);
				this.ClearControls(this.pnlThongtinBNKCB);
				this.ClearControls(this.pnlKetluan);
				this.ClearControls(this.pnlother);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x002A2B70 File Offset: 0x002A0D70
		private void getResult()
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x002A2B98 File Offset: 0x002A0D98
		private void GetData()
		{
			try
			{
				this.idKhoaNoitru = Utility.Int32Dbnull(this.cboKhoanoitru.SelectedValue, -1);
				this.tenkhoanoitru = this.cboKhoanoitru.Text;
				this.objPhieudieutri = null;
				string val = Utility.sDbnull(this.grdPatientList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
				this.malankham = val;
				int num = Utility.Int32Dbnull(this.grdPatientList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(val).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(num).ExecuteSingle<KcbLuotkham>();
				this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
				if (this.objLuotkham != null)
				{
					this.ClearControl();
					DmucNhanvien dmucNhanvien = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.UserNameColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.NguoiKetthuc, "")).ExecuteSingle<DmucNhanvien>();
					string text = this.objLuotkham.NguoiKetthuc;
					if (dmucNhanvien != null)
					{
						text = dmucNhanvien.TenNhanvien;
					}
					this.pnlCLS.Enabled = true;
					this.pnlDonthuoc.Enabled = true;
					this.pnlGoiDV.Enabled = true;
					this.pnlVTTH.Enabled = true;
					DataTable dataTable = this._KCB_THAMKHAM.NoitruLaythongtinBenhnhan(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1));
					if (dataTable.Rows.Count > 0)
					{
						DataRow dataRow = dataTable.Rows[0];
						if (dataRow != null)
						{
							this.dtInput_Date.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgayTiepdon]);
							this.txtGioitinh.Text = Utility.sDbnull(this.grdPatientList.GetValue(KcbDanhsachBenhnhan.Columns.GioiTinh), "");
							this.txtPatient_Name.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
							this.txtPatient_ID.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
							this.txtPatient_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaLuotkham], "");
							this.txtDiaChi.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiaChi], "");
							this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
							this.txtObjectType_Name.Text = Utility.sDbnull(dataRow[DmucDoituongkcb.Columns.TenDoituongKcb], "");
							this.txtSoBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MatheBhyt], "");
							this.txtBHTT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.PtramBhytGoc], "0");
							this.txtNgheNghiep.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.NgheNghiep], "");
							this.txtHanTheBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.NgayketthucBhyt], "");
							this.dtpNgayhethanBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.NgayketthucBhyt], globalVariables.SysDate.ToString("dd/MM/yyyy"));
							this.txtTuoi.Text = Utility.sDbnull(Utility.Int32Dbnull(globalVariables.SysDate.Year) - this.objBenhnhan.NgaySinh.Value.Year);
							this.txtKhoanoitru.Text = Utility.sDbnull(dataRow["ten_khoanoitru"], "");
							this.txtBuong.Text = Utility.sDbnull(dataRow["ten_buong"], "");
							this.txtGiuong.Text = Utility.sDbnull(dataRow["ten_giuong"], "");
							this.LayLichsuBuongGiuong();
							this.LaydanhsachPhieudieutri();
							this.LayLichsuTamung();
							this.TinhtoanTongchiphi();
						}
					}
				}
				this.ModifyCommmands();
			}
			catch
			{
			}
			finally
			{
				this.getResult();
			}
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x002A3060 File Offset: 0x002A1260
		private void LayLichsuTamung()
		{
			try
			{
				this.m_dtTamung = new KCB_THAMKHAM().NoitruTimkiemlichsuNoptientamung(this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, 0, -1, 1);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdTamung, this.m_dtTamung, false, true, "1=1", NoitruTamung.Columns.NgayTamung + " desc");
				this.grdTamung.MoveFirst();
			}
			catch (Exception ex)
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x002A30F8 File Offset: 0x002A12F8
		private void LayLichsuBuongGiuong()
		{
			try
			{
				if (this.m_dtBuongGiuong != null)
				{
					this.m_dtBuongGiuong.Rows.Clear();
				}
				this.m_dtBuongGiuong = this._KCB_THAMKHAM.NoitruTimkiemlichsuBuonggiuong(this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, "-1");
				Utility.SetDataSourceForDataGridEx_Basic(this.grdBuongGiuong, this.m_dtBuongGiuong, false, true, "1=1", NoitruPhanbuonggiuong.Columns.NgayVaokhoa + " desc");
				Utility.GotoNewRowJanus(this.grdBuongGiuong, NoitruPhanbuonggiuong.Columns.Id, Utility.Int32Dbnull(this.objLuotkham.IdRavien, 0).ToString());
				this.GetNoitruPhanbuonggiuong();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x002A31D0 File Offset: 0x002A13D0
		private void LaydanhsachPhieudieutri()
		{
			try
			{
				string idkhoanoitru = Utility.sDbnull(this.objLuotkham.IdKhoanoitru, "-1");
				if (this.objNoitruPhanbuonggiuong != null)
				{
					idkhoanoitru = Utility.sDbnull(this.objNoitruPhanbuonggiuong.IdKhoanoitru, "-1");
				}
				bool obj = Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac") || THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_CHOPHEPXEM_PHIEUDIEUTRI_CUABACSIKHAC", "0", false) == "1";
				this.m_dtPhieudieutri = this._KCB_THAMKHAM.NoitruTimkiemphieudieutriTheoluotkham(Utility.Bool2byte(obj), this.chkViewAll.Checked ? "01/01/1900" : this.dtpNgaylapphieu.Value.ToString("dd/MM/yyyy"), this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, idkhoanoitru, Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtSongay.Text, -1)));
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieudieutri, this.m_dtPhieudieutri, false, true, "1=1", NoitruPhieudieutri.Columns.NgayDieutri + " desc");
				this.grdPhieudieutri.MoveFirst();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x002A3324 File Offset: 0x002A1524
		private void LoadBenh()
		{
			try
			{
				this.AllowTextChanged = true;
				this.isLike = false;
				this.txtChanDoan._Text = Utility.sDbnull(this._KcbChandoanKetluan.Chandoan);
				this.txtChanDoanKemTheo.Text = Utility.sDbnull(this._KcbChandoanKetluan.ChandoanKemtheo);
				this.txtMaBenhChinh.SetCode(Utility.sDbnull(this._KcbChandoanKetluan.MabenhChinh));
				string text = Utility.sDbnull(this._KcbChandoanKetluan.MabenhPhu, "");
				this.isLike = true;
				this.AllowTextChanged = false;
				this.dt_ICD_PHU.Clear();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[]
					{
						','
					});
					foreach (string text2 in array)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							DataRow dataRow = this.dt_ICD_PHU.NewRow();
							dataRow[DmucBenh.Columns.MaBenh] = text2;
							dataRow[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text2);
							this.dt_ICD_PHU.Rows.Add(dataRow);
							this.dt_ICD_PHU.AcceptChanges();
						}
					}
					this.grd_ICD.DataSource = this.dt_ICD_PHU;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x002A34A4 File Offset: 0x002A16A4
		private void ModifyByLockStatus(byte lockstatus)
		{
			this.cmdCreateNewPres.Enabled = !Utility.isTrue(lockstatus);
			this.cmdUpdatePres.Enabled = (this.grdPresDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdDeletePres.Enabled = (this.grdPresDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdPrintPres.Enabled = (this.grdPresDetail.RowCount > 0 && !string.IsNullOrEmpty(this.malankham));
			this.ctxDelDrug.Enabled = this.cmdUpdatePres.Enabled;
			this.cmdInsertAssign.Enabled = !Utility.isTrue(lockstatus);
			this.cmdUpdate.Enabled = (this.grdAssignDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdDelteAssign.Enabled = (this.grdAssignDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdPrintAssign.Enabled = (this.grdAssignDetail.RowCount > 0 && !string.IsNullOrEmpty(this.malankham));
			this.chkIntach.Enabled = this.cmdPrintAssign.Enabled;
			this.cboServicePrint.Enabled = this.cmdPrintAssign.Enabled;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x002A3618 File Offset: 0x002A1818
		private string GetTenBenh(string MaBenh)
		{
			string result = "";
			DataRow[] array = globalVariables.gv_dtDmucBenh.Select(string.Format(DmucBenh.Columns.MaBenh + "='{0}'", MaBenh));
			if (array.GetLength(0) > 0)
			{
				result = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
			}
			return result;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x002A367C File Offset: 0x002A187C
		private void HienthithongtinBN()
		{
			try
			{
				if (!Utility.isValidGrid(this.grdPatientList))
				{
					this.ClearControl();
				}
				else
				{
					this.AllowTextChanged = false;
					if (this.dt_ICD_PHU != null)
					{
						this.dt_ICD_PHU.Rows.Clear();
					}
					this.GetData();
					this.ModifyByLockStatus(this.objLuotkham.Locked);
					this.txtMach.Focus();
				}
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
				this.ModifyCommmands();
				this.ModifyCommandPhieudieutri();
				this.setChanDoan();
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x002A3754 File Offset: 0x002A1954
		private void grdPatientList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "colChon")
				{
					this.HienthithongtinBN();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x002A37A4 File Offset: 0x002A19A4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x002A37B0 File Offset: 0x002A19B0
		private void Unlock()
		{
			try
			{
				if (this.objLuotkham != null)
				{
					KcbPhieuDct kcbPhieuDct = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<KcbPhieuDct>();
					if (kcbPhieuDct != null)
					{
						Utility.ShowMsg("Bệnh nhân này thuộc đối tượng BHYT đã được in phôi. Bạn cần liên hệ bộ phận thanh toán hủy in phôi để mở khóa bệnh nhân");
					}
					else
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(0).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(string.Empty).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(null).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).Execute();
						this.objLuotkham.Locked = 0;
						this.ModifyByLockStatus(this.objLuotkham.Locked);
						this.GetData();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x002A390C File Offset: 0x002A1B0C
		private void frm_QuanlyPhieudieutri_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if ((base.ActiveControl != null && base.ActiveControl.Name == this.grdPatientList.Name) || (this.TabPageChanDoan.ActiveControl != null && this.TabPageChanDoan.ActiveControl.Name == this.txtMaBenhphu.Name))
				{
					return;
				}
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				if (this.tabDiagInfo.SelectedTab == this.tabPageChiDinhCLS)
				{
					this.cmdPrintAssign_Click(this.cmdPrintAssign, new EventArgs());
				}
				else
				{
					this.cmdPrintPres_Click(this.cmdPrintPres, new EventArgs());
				}
			}
			if (e.Control & e.KeyCode == Keys.F)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.U)
			{
				this.Unlock();
			}
			if (e.Control && e.KeyCode == Keys.F5)
			{
			}
			if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F6)
			{
				this.txtPatient_Code.SelectAll();
				this.txtPatient_Code.Focus();
			}
			else
			{
				if (e.KeyCode == Keys.F1)
				{
					Utility.Showhelps(base.GetType().Assembly.ManifestModule.Name.Replace(".DLL", "").Replace(".dll", ""), base.Name);
				}
				if (e.Control && e.KeyValue == 49)
				{
					this.tabDiagInfo.SelectedTab = this.TabPageChanDoan;
					this.txtMach.Focus();
				}
				if (e.Control && e.KeyValue == 50)
				{
					this.tabDiagInfo.SelectedTab = this.tabPageChiDinhCLS;
					if (this.grdAssignDetail.RowCount <= 0)
					{
						this.cmdInsertAssign.Focus();
						this.cmdInsertAssign_Click(this.cmdInsertAssign, new EventArgs());
					}
					else
					{
						this.cmdUpdate.Focus();
						this.cmdUpdate_Click(this.cmdUpdate, new EventArgs());
					}
				}
				if (e.Control && e.KeyValue == 51)
				{
					this.tabDiagInfo.SelectedTab = this.tabPageChidinhThuoc;
					if (this.grdPresDetail.RowCount <= 0)
					{
						this.cmdCreateNewPres.Focus();
						this.cmdCreateNewPres_Click(this.cmdCreateNewPres, new EventArgs());
					}
					else
					{
						this.cmdUpdatePres.Focus();
						this.cmdUpdatePres_Click(this.cmdUpdatePres, new EventArgs());
					}
				}
				if (e.Control && e.KeyValue == 52)
				{
					if (this.tabDiagInfo.SelectedTab == this.tabPageChidinhThuoc)
					{
						this.cmdPrintPres.PerformClick();
					}
					if (this.tabDiagInfo.SelectedTab == this.tabPageChiDinhCLS)
					{
						this.cmdPrintAssign.PerformClick();
					}
				}
				if (e.Control && e.KeyCode == Keys.N)
				{
					if (this.tabDiagInfo.SelectedTab == this.tabPageChidinhThuoc)
					{
						this.cmdCreateNewPres_Click(this.cmdCreateNewPres, new EventArgs());
					}
					else
					{
						this.cmdInsertAssign_Click(this.cmdInsertAssign, new EventArgs());
					}
				}
			}
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x002A3D3C File Offset: 0x002A1F3C
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommmands();
			this.ShowResult();
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x002A3D50 File Offset: 0x002A1F50
		private void ShowResult()
		{
			try
			{
				short num = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.TrangthaiChitiet), 0);
				short num2 = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.CoChitiet), 0);
				int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietdichvu), 0);
				int value = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdDichvu), 0);
				int idchidinhchitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietchidinh), 0);
				int value2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChidinh), 0);
				string a = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaLoaidichvu), "XN");
				string machidinh = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaChidinh), "XN");
				string mabenhpham = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaBenhpham), "XN");
				if (num < 3)
				{
					this.uiTabKqCls.Width = 0;
					Application.DoEvents();
				}
				else
				{
					if (a == "XN")
					{
						this.pnlXN.BringToFront();
					}
					else
					{
						this.pnlXN.SendToBack();
					}
					if (PropertyLib._ThamKhamProperties.HienthiKetquaCLSTrongluoiChidinh)
					{
						if (num2 == 1 || a != "XN")
						{
							this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
						}
						else
						{
							this.uiTabKqCls.Width = 0;
						}
					}
					else
					{
						this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
					}
					if (num2 == 1)
					{
						Utility.ShowColumns(this.grdKetqua, this.lstKQCochitietColumns);
					}
					else
					{
						Utility.ShowColumns(this.grdKetqua, this.lstKQKhongchitietColumns);
					}
					if (a == "XN")
					{
						DataTable dataSource = SPs.ClsTimkiemketquaXNChitiet(this.objLuotkham.MaLuotkham, machidinh, mabenhpham, new int?(value2), new int?((int)num2), new int?(value), new int?(num3)).GetDataSet().Tables[0];
						Utility.SetDataSourceForDataGridEx_Basic(this.grdKetqua, dataSource, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
						Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
					}
					else
					{
						this.FillDynamicValues(num3, idchidinhchitiet);
					}
					Application.DoEvents();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x002A4014 File Offset: 0x002A2214
		private void FillDynamicValues(int IdDichvuChitiet, int idchidinhchitiet)
		{
			try
			{
				this.pnlDynamicValues.Controls.Clear();
				DataTable dynamicFieldsValues = clsHinhanh.GetDynamicFieldsValues(new int?(IdDichvuChitiet), this.txtMauKQ.myCode, "", "", new long?(-1L), new long?((long)idchidinhchitiet));
				foreach (DataRow dataRow in dynamicFieldsValues.Select("1=1", "Stt_hthi"))
				{
					dataRow[DynamicValue.Columns.IdChidinhchitiet] = Utility.Int32Dbnull(idchidinhchitiet);
					ucDynamicParam ucDynamicParam = new ucDynamicParam(dataRow, true);
					ucDynamicParam._ReadOnly = true;
					ucDynamicParam.TabStop = true;
					ucDynamicParam.TabIndex = 10 + Utility.Int32Dbnull(dataRow[DynamicField.Columns.Stt], 0);
					ucDynamicParam.Init();
					ucDynamicParam.Size = PropertyLib._DynamicInputProperties.DynamicSize;
					ucDynamicParam.txtValue.Size = PropertyLib._DynamicInputProperties.TextSize;
					ucDynamicParam.lblName.Size = PropertyLib._DynamicInputProperties.LabelSize;
					this.pnlDynamicValues.Controls.Add(ucDynamicParam);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x002A416C File Offset: 0x002A236C
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.cboKhoanoitru.SelectedValue, -1) < 0)
				{
					Utility.ShowMsg("Bạn cần chọn khoa nội trú trước khi chọn Bệnh nhân để lập phiếu điều trị");
					this.cboKhoanoitru.Focus();
				}
				else if (e.KeyCode == Keys.Return)
				{
					string text = Utility.AutoFullPatientCode(this.txtPatient_Code.Text);
					this.ClearControl();
					DataTable dataTable = this._KCB_THAMKHAM.TimkiemBenhnhan(this.txtPatient_Code.Text, -1, 1, 0);
					DataRow[] array = dataTable.Select(KcbLuotkham.Columns.MaLuotkham + "='" + text + "'");
					if (array.GetLength(0) <= 0)
					{
						if (dataTable.Rows.Count > 1)
						{
							frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
							frm_DSACH_BN_TKIEM.MaLuotkham = this.txtPatient_Code.Text;
							frm_DSACH_BN_TKIEM.dtPatient = dataTable;
							frm_DSACH_BN_TKIEM.ShowDialog();
							if (!frm_DSACH_BN_TKIEM.has_Cancel)
							{
								this.txtPatient_Code.Text = frm_DSACH_BN_TKIEM.MaLuotkham;
							}
						}
					}
					else
					{
						this.txtPatient_Code.Text = text;
					}
					this.txtMaluotkham.Text = text;
					this.m_dtPatients = this._KCB_THAMKHAM.NoitruTimkiembenhnhan("01/01/1900", "01/01/1900", "", 1, Utility.DoTrim(this.txtMaluotkham.Text), -1, -1, this.chkChuyenkhoa.Checked ? 1 : 0);
					if (!this.m_dtPatients.Columns.Contains("MAUSAC"))
					{
						this.m_dtPatients.Columns.Add("MAUSAC", typeof(int));
					}
					Utility.SetDataSourceForDataGridEx_Basic(this.grdPatientList, this.m_dtPatients, true, true, "", KcbDanhsachBenhnhan.Columns.TenBenhnhan);
					if (this.m_dtPatients.Rows.Count > 0)
					{
						this.AllowTextChanged = false;
						if (this.dt_ICD_PHU != null)
						{
							this.dt_ICD_PHU.Rows.Clear();
						}
						this.GetData();
						this.txtPatient_Code.SelectAll();
					}
					else
					{
						string text2 = this.txtPatient_Code.Text;
						this.ClearControl();
						this.ModifyCommmands();
						this.txtPatient_Code.Text = text2;
						this.txtPatient_Code.SelectAll();
					}
					this.txtMach.SelectAll();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x002A44C8 File Offset: 0x002A26C8
		private void AddMaBenh(string MaBenh, string TenBenh)
		{
			EnumerableRowCollection<DataRow> source = from benh in this.dt_ICD_PHU.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == MaBenh
			select benh;
			if (!source.Any<DataRow>())
			{
				DataRow dataRow = this.dt_ICD_PHU.NewRow();
				dataRow[DmucBenh.Columns.MaBenh] = MaBenh;
				EnumerableRowCollection<string> source2 = from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
				where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == MaBenh
				select Utility.sDbnull(benh[DmucBenh.Columns.TenBenh]);
				if (source2.Any<string>())
				{
					dataRow[DmucBenh.Columns.TenBenh] = Utility.sDbnull(source2.FirstOrDefault<string>());
				}
				this.dt_ICD_PHU.Rows.Add(dataRow);
				this.dt_ICD_PHU.AcceptChanges();
				this.grd_ICD.AutoSizeColumns();
			}
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x002A45D0 File Offset: 0x002A27D0
		private void grd_ICD_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "XOA")
				{
					this.grd_ICD.CurrentRow.Delete();
					this.dt_ICD_PHU.AcceptChanges();
					this.grd_ICD.Refetch();
					this.grd_ICD.AutoSizeColumns();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin Mã ICD");
				throw;
			}
			finally
			{
				this.setChanDoan();
			}
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x002A4670 File Offset: 0x002A2870
		private void cmdKETTHUC_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắn chắn muốn kết thúc lần khám của bệnh nhân không", "Xác nhận", true))
				{
					int num = new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).Execute();
					if (num > 0)
					{
						DataRow[] array = this.m_dtPatients.Select("id_kham=" + this.txtIdPhieudieutri.Text);
						if (array.Length > 0)
						{
							array[0]["Locked"] = 1;
						}
						Utility.ShowMsg("Đã cập nhật thông tin thành công");
						this.tabDiagInfo.Enabled = false;
						this.cmdInphieudieutri.Visible = true;
					}
					else
					{
						Utility.ShowMsg("Chưa lưu được thông tin vào cơ sở dữ liệu");
					}
					this.ModifyCommmands();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lưu thông tin");
			}
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x002A478C File Offset: 0x002A298C
		private void GetChanDoan(string ICD_chinh, string IDC_Phu, ref string ICD_Name, ref string ICD_Code)
		{
			try
			{
				List<string> paramValue = ICD_chinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Name = ICD_Name + dmucBenh.TenBenh + ";";
					ICD_Code = ICD_Code + dmucBenh.MaBenh + ";";
				}
				paramValue = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Name = ICD_Name + dmucBenh.TenBenh + ";";
					ICD_Code = ICD_Code + dmucBenh.MaBenh + ";";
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

		// Token: 0x06001590 RID: 5520 RVA: 0x002A4988 File Offset: 0x002A2B88
		private DataTable getChitietCLS()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable("Temp");
				dataTable.Columns.AddRange(new DataColumn[]
				{
					new DataColumn("LOAI_CLS", typeof(string)),
					new DataColumn("KETQUA", typeof(string)),
					new DataColumn("STT", typeof(string))
				});
				DataTable dataTable2 = SPs.KcbThamkhamLayketquacls(this.malankham).GetDataSet().Tables[0];
				if (!dataTable2.Columns.Contains("id_dichvu_temp"))
				{
					dataTable2.Columns.Add(new DataColumn("id_dichvu_temp", typeof(string)));
				}
				List<string> list = new List<string>();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = Utility.sDbnull(dataRow["id_dichvu"], "");
					if (text.Trim() == "")
					{
						text = "0";
					}
					dataRow["id_dichvu_temp"] = text;
					if (!list.Contains(text))
					{
						list.Add(text);
					}
				}
				int num = 0;
				foreach (string text in list)
				{
					num++;
					string text;
					DataRow[] array = dataTable2.Select("id_dichvu_temp='" + text + "'");
					string text2 = "";
					string text3 = "";
					foreach (DataRow dataRow2 in array)
					{
						if (text2 == "")
						{
							text2 = Utility.sDbnull(dataRow2["ten_dichvu"], "");
						}
						string text4 = text3;
						text3 = string.Concat(new string[]
						{
							text4,
							Utility.sDbnull(dataRow2["Ten_KQ"], ""),
							":",
							Utility.sDbnull(dataRow2["Ket_Qua"], ""),
							" ; "
						});
					}
					if (text3.Length > 0)
					{
						text3 = text3.Substring(0, text3.Length - 2);
					}
					DataRow dataRow3 = dataTable.NewRow();
					if (text == "0")
					{
						text2 = "#";
					}
					dataRow3["STT"] = num.ToString();
					dataRow3["LOAI_CLS"] = text2;
					dataRow3["KETQUA"] = text3;
					dataTable.Rows.Add(dataRow3);
				}
				result = dataTable;
			}
			catch
			{
				result = new DataTable();
			}
			return result;
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x002A4D20 File Offset: 0x002A2F20
		public static ReportDocument GetReport(string fileName)
		{
			ReportDocument result;
			try
			{
				ReportDocument reportDocument = new ReportDocument();
				if (File.Exists(fileName))
				{
					reportDocument.Load(fileName);
					result = reportDocument;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi nạp báo cáo " + fileName + "-->\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x002A4D8C File Offset: 0x002A2F8C
		private void mnuDelDrug_Click(object sender, EventArgs e)
		{
			if (this.IsValidThuoc_delete())
			{
				this.PerformActionDeleteSelectedDrug();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x002A4DB4 File Offset: 0x002A2FB4
		private void mnuDeleteCLS_Click(object sender, EventArgs e)
		{
			if (this.InValiSelectedCLS())
			{
				this.PerforActionDeleteSelectedCLS();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x002A4DDC File Offset: 0x002A2FDC
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SaveDefaultPrinter();
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x002A4DE8 File Offset: 0x002A2FE8
		private void LoadLaserPrinters()
		{
			if (!string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInBienlai))
			{
				PropertyLib._MayInProperties.TenMayInBienlai = Utility.GetDefaultPrinter();
				this.m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);
			}
			if (PropertyLib._ThamKhamProperties != null)
			{
				try
				{
					this.cboLaserPrinters.Items.Clear();
					for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
					{
						string item = PrinterSettings.InstalledPrinters[i];
						this.cboLaserPrinters.Items.Add(item);
					}
				}
				catch
				{
				}
				finally
				{
					this.m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);
					this.cboLaserPrinters.Text = this.m_strDefaultLazerPrinterName;
				}
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x002A4EE0 File Offset: 0x002A30E0
		private void SaveDefaultPrinter()
		{
			try
			{
				PropertyLib._MayInProperties.TenMayInBienlai = Utility.sDbnull(this.cboLaserPrinters.Text);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x002A4F44 File Offset: 0x002A3144
		private void Try2CreateFolder()
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(this.strSaveandprintPath)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(this.strSaveandprintPath));
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x002A4F94 File Offset: 0x002A3194
		private void cmdBenhAnNgoaiTru_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x002A4F97 File Offset: 0x002A3197
		private void cmdHistory_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x002A4F9C File Offset: 0x002A319C
		private void GetChanDoanChinhPhu(string ICD_chinh, string IDC_Phu, ref string ICD_chinh_Name, ref string ICD_chinh_Code, ref string ICD_Phu_Name, ref string ICD_Phu_Code)
		{
			try
			{
				List<string> paramValue = ICD_chinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_chinh_Name = ICD_chinh_Name + dmucBenh.TenBenh + ";";
					ICD_chinh_Code = ICD_chinh_Code + dmucBenh.MaBenh + ";";
				}
				paramValue = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Phu_Name = ICD_Phu_Name + dmucBenh.TenBenh + ";";
					ICD_Phu_Code = ICD_Phu_Code + dmucBenh.MaBenh + ";";
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x002A513C File Offset: 0x002A333C
		private void txtNhietDo_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x002A513F File Offset: 0x002A333F
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x002A5144 File Offset: 0x002A3344
		private void cmdDelteAssign_Click(object sender, EventArgs e)
		{
			if (this.IsValidChidinhCLS())
			{
				this.PerforActionDeleteAssign();
				this.ModifyCommmands();
			}
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x002A516C File Offset: 0x002A336C
		private bool IsValidChidinhCLS()
		{
			bool flag = false;
			bool result;
			if (this.grdAssignDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa chỉ định CLS", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Bạn chỉ có thể xóa những chỉ định chưa thanh toán !", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
						SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm cận lâm sàng hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x002A5350 File Offset: 0x002A3550
		private bool IsValidGoidichvu()
		{
			bool flag = false;
			bool result;
			if (this.grdGoidichvu.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa gói dịch vụ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdGoidichvu.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdGoidichvu.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Gói dịch vụ bạn chọn đã thanh toán nên không thể xóa. Mời bạn chọn lại !", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x002A5470 File Offset: 0x002A3670
		private void PerforActionDeleteAssign()
		{
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet((long)num);
				gridEXRow.Delete();
				this.m_dtAssignDetail.AcceptChanges();
			}
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x002A5510 File Offset: 0x002A3710
		private void XoaGoidichvu()
		{
			foreach (GridEXRow gridEXRow in this.grdGoidichvu.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.GoidichvuXoachitiet((long)num);
				gridEXRow.Delete();
				this.m_dtGoidichvu.AcceptChanges();
			}
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x002A55B0 File Offset: 0x002A37B0
		private void PerforActionDeleteSelectedCLS()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num2 = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet((long)num);
				this.grdAssignDetail.CurrentRow.Delete();
				this.m_dtAssignDetail.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Bạn nên xóa CLS bằng cách chọn và nhấn nút Xóa CLS-->" + ex.Message);
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x002A5670 File Offset: 0x002A3870
		private bool InValiUpdateChiDinh()
		{
			int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
			SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsGreaterThanOrEqualTo(1);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu này đã thanh toán, Mời bạn thêm phiếu mới để thực hiện", "Thông báo");
				this.cmdInsertAssign.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery2 = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.MaChidinh).IsEqualTo(num);
				if (sqlQuery2.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Phiếu này đã có kết quả, Mời bạn Thêm phiếu mới để thực hiện", "Thông báo");
					this.cmdInsertAssign.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x002A5764 File Offset: 0x002A3964
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (this.InValiUpdateChiDinh())
					{
						frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
						frm_KCB_CHIDINH_CLS.HosStatus = 1;
						frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
						frm_KCB_CHIDINH_CLS.Exam_ID = -1;
						frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
						frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
						frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = Utility.sDbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
						frm_KCB_CHIDINH_CLS.ShowDialog();
						if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
						{
							this.LaythongtinPhieudieutri();
							this.TinhtoanTongchiphi();
							this.ModifyCommmands();
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi trong quá trình sửa phiếu :" + e);
				}
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x002A5870 File Offset: 0x002A3A70
		private bool CheckPatientSelected()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn Bệnh nhân trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else if (this.objPhieudieutri == null)
			{
				Utility.ShowMsg("Bạn phải chọn Phiếu chỉ định trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x002A58C4 File Offset: 0x002A3AC4
		private void cmdInsertAssign_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (this.cmdInsertAssign.Enabled)
					{
						frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
						frm_KCB_CHIDINH_CLS.Exam_ID = -1;
						frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
						frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
						frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
						frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
						frm_KCB_CHIDINH_CLS.HosStatus = 1;
						frm_KCB_CHIDINH_CLS.ShowDialog();
						if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
						{
							this.LaythongtinPhieudieutri();
							this.TinhtoanTongchiphi();
							if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
							{
								this.grdAssignDetail.GroupMode = GroupMode.Collapsed;
							}
							Utility.GotoNewRowJanus(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChidinh, frm_KCB_CHIDINH_CLS.txtAssign_ID.Text);
							this.ModifyCommmands();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x002A5A2C File Offset: 0x002A3C2C
		private void cmdPrintAssign_Click(object sender, EventArgs e)
		{
			try
			{
				string text = "";
				int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
				string vAssignCode = Utility.sDbnull(this.grdAssignDetail.GetValue(KcbChidinhcl.Columns.MaChidinh), -1);
				List<string> list = new List<string>();
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
				{
					if (Utility.Int64Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value) == (long)num && !list.Contains(Utility.sDbnull(gridEXRow.Cells["nhom_in_cls"].Value)))
					{
						list.Add(Utility.sDbnull(gridEXRow.Cells["nhom_in_cls"].Value));
					}
				}
				string text2 = "ALL";
				if (this.cboServicePrint.SelectedIndex > 0)
				{
					text2 = Utility.sDbnull(this.cboServicePrint.SelectedValue, "ALL");
					int selectedIndex = this.cboServicePrint.SelectedIndex;
					if (selectedIndex != 1)
					{
					}
				}
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_INTACHTOANBO_CLS", "0", false) == "1" && this.chkIntach.Checked)
				{
					KcbInphieu.NoitruInTachToanBoPhieuCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, num, vAssignCode, list, text2, this.chkIntach.Checked, this.dtpPrintDate.Value, ref text);
				}
				else
				{
					KcbInphieu.NoitruInphieuChidinhCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, num, vAssignCode, text2, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
				}
				if (text != "")
				{
					this.cboLaserPrinters.Text = text;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x002A5CB4 File Offset: 0x002A3EB4
		private bool ExistsDonThuoc()
		{
			bool result;
			try
			{
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KE_NHIEU_DON", "N", true);
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.MaLuotkham)).ExecuteAsCollection<KcbDonthuocCollection>();
				IEnumerable<KcbDonthuoc> source = from p in kcbDonthuocCollection
				where p.IdPhieudieutri == this.objPhieudieutri.IdPhieudieutri
				select p;
				if (this.objLuotkham.MaDoituongKcb == "BHYT")
				{
					if (a == "Y" && source.Count<KcbDonthuoc>() <= 0)
					{
						result = false;
					}
					else if (a == "N" && kcbDonthuocCollection.Count > 0 && source.Count<KcbDonthuoc>() <= 0)
					{
						Utility.ShowMsg("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn thuốc tại phòng khám khác. Bạn cần trao đổi với bộ phận khác để được cấu hình kê đơn thuốc tại nhiều phòng khác khác nhau với đối tượng BHYT này", "Thông báo");
						result = false;
					}
					else
					{
						result = (kcbDonthuocCollection.Count > 0);
					}
				}
				else if (source.Count<KcbDonthuoc>() > 0)
				{
					if (source.FirstOrDefault<KcbDonthuoc>().TrangthaiThanhtoan == 0)
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi kiểm tra số lượng đơn thuốc của lần khám\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x002A5E34 File Offset: 0x002A4034
		private void cmdCreateNewPres_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdCreateNewPres.Enabled)
				{
					if (this.objLuotkham.TrangthaiNoitru >= 1 || (this.objLuotkham.TrangthaiNoitru == 0 && !this.ExistsDonThuoc()))
					{
						this.ThemMoiDonThuoc();
					}
					else
					{
						this.UpdateDonThuoc();
					}
				}
			}
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x002A5EA0 File Offset: 0x002A40A0
		private void ThemMoiDonThuoc()
		{
			try
			{
				frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("THUOC");
				frm_KCB_KE_DONTHUOC.em_Action = action.Insert;
				frm_KCB_KE_DONTHUOC.objLuotkham = this.CreatePatientExam();
				frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
				frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.MyCode;
				frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
				frm_KCB_KE_DONTHUOC.DtIcd = globalVariables.gv_dtDmucBenh;
				if (this.objPhieudieutri != null)
				{
					frm_KCB_KE_DONTHUOC.forced2Add = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
				}
				frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
				frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
				frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KE_DONTHUOC.id_kham = -1;
				frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
				frm_KCB_KE_DONTHUOC.txtPres_ID.Text = "-1";
				frm_KCB_KE_DONTHUOC.noitru = 1;
				frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KE_DONTHUOC.ShowDialog();
				if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
				{
					this.txtMaBenhChinh.SetCode(frm_KCB_KE_DONTHUOC._MabenhChinh);
					this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
					this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
					if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
					{
						this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
					}
					this.LaythongtinPhieudieutri();
					this.TinhtoanTongchiphi();
					Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
					this.ModifyCommmands();
				}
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
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x002A60D8 File Offset: 0x002A42D8
		private void setChanDoan()
		{
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x002A60DD File Offset: 0x002A42DD
		private void KeDonThuocTheoDoiTuong()
		{
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x002A60E0 File Offset: 0x002A42E0
		private void cmdUpdatePres_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdUpdatePres.Enabled)
				{
					this.UpdateDonThuoc();
				}
			}
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x002A6114 File Offset: 0x002A4314
		private bool IsValid_UpdateDonthuoc(int pres_id, string thuoc_vt)
		{
			TPhieuCapphatChitiet tphieuCapphatChitiet = new Select().From(TPhieuCapphatChitiet.Schema).Where(TPhieuCapphatChitiet.Columns.IdDonthuoc).IsEqualTo(pres_id).ExecuteSingle<TPhieuCapphatChitiet>();
			bool result;
			if (tphieuCapphatChitiet != null)
			{
				Utility.ShowMsg(string.Concat(new string[]
				{
					"Đơn ",
					thuoc_vt,
					" đã được tổng hợp lĩnh ",
					thuoc_vt,
					" nội trú nên bạn không được phép sửa. Đề nghị kiểm tra lại"
				}));
				result = false;
			}
			else
			{
				KcbDonthuoc kcbDonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(pres_id).And(KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
				if (kcbDonthuoc != null)
				{
					Utility.ShowMsg("Đơn " + thuoc_vt + " này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị kiểm tra lại");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x002A61FC File Offset: 0x002A43FC
		private void UpdateDonThuoc()
		{
			try
			{
				if (this.grdPresDetail.CurrentRow != null && this.grdPresDetail.CurrentRow.RowType == RowType.Record)
				{
					KcbLuotkham kcbLuotkham = this.CreatePatientExam();
					if (kcbLuotkham != null)
					{
						int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
						if (this.IsValid_UpdateDonthuoc(num, "thuốc"))
						{
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							if (kcbDonthuocChitietCollection.Count > 0)
							{
								Utility.ShowMsg("Đơn thuốc bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn thuốc Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp thuốc để hủy xác nhận đơn thuốc tại kho thuốc");
							}
							else
							{
								KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
								if (kcbDonthuoc != null)
								{
									frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("THUOC");
									frm_KCB_KE_DONTHUOC.em_Action = action.Update;
									frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
									frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.MyCode;
									frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
									frm_KCB_KE_DONTHUOC.DtIcd = globalVariables.gv_dtDmucBenh;
									if (this.objPhieudieutri != null)
									{
										frm_KCB_KE_DONTHUOC.forced2Add = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
									}
									frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
									frm_KCB_KE_DONTHUOC.noitru = 1;
									frm_KCB_KE_DONTHUOC.objLuotkham = this.CreatePatientExam();
									frm_KCB_KE_DONTHUOC.id_kham = -1;
									frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
									frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
									frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
									frm_KCB_KE_DONTHUOC.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
									frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
									frm_KCB_KE_DONTHUOC.ShowDialog();
									if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
									{
										this.txtMaBenhChinh.SetCode(frm_KCB_KE_DONTHUOC._MabenhChinh);
										this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
										this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
										if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
										{
											this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
										}
										this.LaythongtinPhieudieutri();
										this.TinhtoanTongchiphi();
										Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
										this.ModifyCommmands();
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x002A653C File Offset: 0x002A473C
		private List<int> GetIdChitietVTTH(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtVTTH.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc.ToString(),
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc.ToString(),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia.ToString()
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x002A66B0 File Offset: 0x002A48B0
		private List<int> GetIdChitietVTTHtronggoi(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtVTTH_tronggoi.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc.ToString(),
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc.ToString(),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia.ToString()
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x002A6824 File Offset: 0x002A4A24
		private List<int> GetIdChitiet(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtDonthuoc.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc.ToString(),
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc.ToString(),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia.ToString()
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x002A6984 File Offset: 0x002A4B84
		private void XoachandoanKcb(List<int> lstIdChandoanKcb)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtChandoanKCB.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChandoanKcb.Contains(Utility.Int32Dbnull(q[KcbChandoanKetluan.Columns.IdChandoan]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtChandoanKCB.Rows.Remove(array[i]);
				}
				this.m_dtChandoanKCB.AcceptChanges();
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x002A6A7C File Offset: 0x002A4C7C
		private void XoaDinhduong(List<int> lstIdDinhduong)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtChedoDinhduong.Select("1=1").AsEnumerable<DataRow>()
				where lstIdDinhduong.Contains(Utility.Int32Dbnull(q[NoitruPhieudinhduong.Columns.Id]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtChedoDinhduong.Rows.Remove(array[i]);
				}
				this.m_dtChedoDinhduong.AcceptChanges();
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x002A6B74 File Offset: 0x002A4D74
		private void XoaVTTHKhoiBangDulieu_trongoi(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtVTTH.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtVTTH_tronggoi.Rows.Remove(array[i]);
				}
				this.m_dtVTTH_tronggoi.AcceptChanges();
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x002A6C6C File Offset: 0x002A4E6C
		private void XoaVtthKhoiBangDulieu(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtVTTH.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtVTTH.Rows.Remove(array[i]);
				}
				this.m_dtVTTH.AcceptChanges();
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x002A6D64 File Offset: 0x002A4F64
		private void XoaThuocKhoiBangdulieu(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtDonthuoc.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtDonthuoc.Rows.Remove(array[i]);
				}
				this.m_dtDonthuoc.AcceptChanges();
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x002A6E28 File Offset: 0x002A5028
		private void ThemphieuVattu_tronggoi()
		{
			try
			{
				frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("VT");
				frm_KCB_KE_DONTHUOC.em_Action = action.Insert;
				frm_KCB_KE_DONTHUOC.objLuotkham = this.CreatePatientExam();
				frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
				frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.MyCode;
				frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
				if (this.objPhieudieutri != null)
				{
					frm_KCB_KE_DONTHUOC.forced2Add = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
				}
				frm_KCB_KE_DONTHUOC.DtIcd = globalVariables.gv_dtDmucBenh;
				frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
				frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
				frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KE_DONTHUOC.id_kham = -1;
				frm_KCB_KE_DONTHUOC.id_goidv = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
				frm_KCB_KE_DONTHUOC.trong_goi = 1;
				frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
				frm_KCB_KE_DONTHUOC.txtPres_ID.Text = "-1";
				frm_KCB_KE_DONTHUOC.noitru = 1;
				frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KE_DONTHUOC.ShowDialog();
				if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
				{
					this.txtMaBenhChinh.SetCode(frm_KCB_KE_DONTHUOC._MabenhChinh);
					this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
					this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
					if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
					{
						this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
					}
					this.LaythongtinPhieudieutri();
					this.TinhtoanTongchiphi();
					Utility.GotoNewRowJanus(this.grdVTTH_tronggoi, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
					this.ModifyCommmands();
				}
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
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x002A7088 File Offset: 0x002A5288
		private void SuaphieuVattu_tronggoi()
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (!Utility.isValidGrid(this.grdVTTH_tronggoi))
					{
						if (this.grdVTTH_tronggoi.GetDataRows().Length > 0)
						{
							this.grdVTTH_tronggoi.MoveFirst();
						}
					}
					if (Utility.isValidGrid(this.grdVTTH_tronggoi))
					{
						KcbLuotkham kcbLuotkham = this.CreatePatientExam();
						if (kcbLuotkham != null)
						{
							int num = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
							if (this.IsValid_UpdateDonthuoc(num, "vật tư"))
							{
								KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
								if (kcbDonthuocChitietCollection.Count > 0)
								{
									Utility.ShowMsg("Phiếu vật tư bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Phiếu vật tư Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư tiêu hao để hủy xác nhận Phiếu vật tư tại kho vật tư");
								}
								else
								{
									KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
									if (kcbDonthuoc != null)
									{
										frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("VT");
										frm_KCB_KE_DONTHUOC.em_Action = action.Update;
										frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
										frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.MyCode;
										frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
										frm_KCB_KE_DONTHUOC.DtIcd = globalVariables.gv_dtDmucBenh;
										frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
										if (this.objPhieudieutri != null)
										{
											frm_KCB_KE_DONTHUOC.forced2Add = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
										}
										frm_KCB_KE_DONTHUOC.noitru = 1;
										frm_KCB_KE_DONTHUOC.id_goidv = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
										frm_KCB_KE_DONTHUOC.trong_goi = 1;
										frm_KCB_KE_DONTHUOC.objLuotkham = this.CreatePatientExam();
										frm_KCB_KE_DONTHUOC.id_kham = -1;
										frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
										frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
										frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
										frm_KCB_KE_DONTHUOC.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
										frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
										frm_KCB_KE_DONTHUOC.ShowDialog();
										if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
										{
											this.txtMaBenhChinh.SetCode(frm_KCB_KE_DONTHUOC._MabenhChinh);
											this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
											this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
											if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
											{
												this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
											}
											this.LaythongtinPhieudieutri();
											this.TinhtoanTongchiphi();
											Utility.GotoNewRowJanus(this.grdVTTH_tronggoi, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
											this.ModifyCommmands();
										}
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x002A73D8 File Offset: 0x002A55D8
		private void PerformActionDeleteVTTH_tronggoi()
		{
			try
			{
				string text = "";
				int num = Utility.Int32Dbnull(this.grdVTTH_tronggoi.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				if (this.IsValid_UpdateDonthuoc(num, "vật tư"))
				{
					KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
					if (kcbDonthuocChitietCollection.Count > 0)
					{
						Utility.ShowMsg("Phiếu vật tư bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Phiếu vật tư Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư tiêu hao để hủy xác nhận Phiếu vật tư tại kho vật tư");
					}
					else
					{
						List<int> list = new List<int>();
						foreach (GridEXRow gridEXRow in this.grdVTTH_tronggoi.GetCheckedRows())
						{
							string str = "";
							int id_thuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
							int idDonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
							decimal don_gia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
							List<int> idChitietVTTHtronggoi = this.GetIdChitietVTTHtronggoi(idDonthuoc, id_thuoc, don_gia, ref str);
							text = text + "," + str;
							list.AddRange(idChitietVTTHtronggoi);
							gridEXRow.Delete();
							this.grdVTTH.UpdateData();
						}
						this._KCB_KEDONTHUOC.XoaChitietDonthuoc(text);
						this.XoaVTTHKhoiBangDulieu_trongoi(list);
						this.m_dtVTTH_tronggoi.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x002A75D4 File Offset: 0x002A57D4
		private void XoaDinhduong(GridEXRow gridExRow)
		{
			try
			{
				string text = "";
				List<int> list = new List<int>();
				int item = Utility.Int32Dbnull(gridExRow.Cells[NoitruPhieudinhduong.Columns.Id].Value, 0m);
				text = text + "," + item.ToString();
				list.Add(item);
				this.grdChedoDinhduong.Delete();
				this.grdChedoDinhduong.UpdateData();
				this._KCB_KEDONTHUOC.NoitruXoaDinhduong(text);
				this.XoaDinhduong(list);
				this.m_dtChedoDinhduong.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x002A7694 File Offset: 0x002A5894
		private void XoaDinhduong()
		{
			try
			{
				string text = "";
				List<int> list = new List<int>();
				foreach (GridEXRow gridEXRow in this.grdChedoDinhduong.GetCheckedRows())
				{
					int item = Utility.Int32Dbnull(gridEXRow.Cells[NoitruPhieudinhduong.Columns.Id].Value, 0m);
					text = text + "," + item.ToString();
					list.Add(item);
					this.grdChedoDinhduong.Delete();
					this.grdChedoDinhduong.UpdateData();
				}
				this._KCB_KEDONTHUOC.NoitruXoaDinhduong(text);
				this.XoaDinhduong(list);
				this.m_dtChedoDinhduong.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x002A7784 File Offset: 0x002A5984
		private void XoaChandoan()
		{
			try
			{
				string text = "";
				int num = Utility.Int32Dbnull(this.grdChandoan.GetValue(KcbChandoanKetluan.Columns.IdChandoan));
				List<int> list = new List<int>();
				foreach (GridEXRow gridEXRow in this.grdChandoan.GetCheckedRows())
				{
					int item = Utility.Int32Dbnull(gridEXRow.Cells[KcbChandoanKetluan.Columns.IdChandoan].Value, 0m);
					text = text + "," + item.ToString();
					list.Add(item);
					this.grdChandoan.Delete();
					this.grdChandoan.UpdateData();
				}
				this._KCB_KEDONTHUOC.NoitruXoachandoan(text);
				this.XoachandoanKcb(list);
				this.m_dtChandoanKCB.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x002A788C File Offset: 0x002A5A8C
		private void ThemphieuVattu()
		{
			try
			{
				frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("VT");
				frm_KCB_KE_DONTHUOC.em_Action = action.Insert;
				frm_KCB_KE_DONTHUOC.objLuotkham = this.CreatePatientExam();
				frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
				frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.MyCode;
				frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
				frm_KCB_KE_DONTHUOC.DtIcd = globalVariables.gv_dtDmucBenh;
				if (this.objPhieudieutri != null)
				{
					frm_KCB_KE_DONTHUOC.forced2Add = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
				}
				frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
				frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
				frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KE_DONTHUOC.id_kham = -1;
				frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
				frm_KCB_KE_DONTHUOC.txtPres_ID.Text = "-1";
				frm_KCB_KE_DONTHUOC.noitru = 1;
				frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KE_DONTHUOC.ShowDialog();
				if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
				{
					this.txtMaBenhChinh.SetCode(frm_KCB_KE_DONTHUOC._MabenhChinh);
					this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
					this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
					if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
					{
						this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
					}
					this.LaythongtinPhieudieutri();
					this.TinhtoanTongchiphi();
					Utility.GotoNewRowJanus(this.grdVTTH, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
					this.ModifyCommmands();
				}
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
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x002A7AC4 File Offset: 0x002A5CC4
		private void SuaphieuVattu()
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (Utility.isValidGrid(this.grdVTTH))
					{
						KcbLuotkham kcbLuotkham = this.CreatePatientExam();
						if (kcbLuotkham != null)
						{
							int num = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
							if (this.IsValid_UpdateDonthuoc(num, "vật tư"))
							{
								KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
								if (kcbDonthuocChitietCollection.Count > 0)
								{
									Utility.ShowMsg("Phiếu vật tư bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Phiếu vật tư Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư để hủy xác nhận Phiếu vật tư tại kho vật tư");
								}
								else
								{
									KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
									if (kcbDonthuoc != null)
									{
										frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("VT");
										frm_KCB_KE_DONTHUOC.em_Action = action.Update;
										frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
										frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.MyCode;
										if (this.objPhieudieutri != null)
										{
											frm_KCB_KE_DONTHUOC.forced2Add = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
										}
										frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
										frm_KCB_KE_DONTHUOC.DtIcd = globalVariables.gv_dtDmucBenh;
										frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
										frm_KCB_KE_DONTHUOC.noitru = 1;
										frm_KCB_KE_DONTHUOC.objLuotkham = this.CreatePatientExam();
										frm_KCB_KE_DONTHUOC.id_kham = -1;
										frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(this.txtIdPhieudieutri.Text));
										frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
										frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
										frm_KCB_KE_DONTHUOC.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
										frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
										frm_KCB_KE_DONTHUOC.ShowDialog();
										if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
										{
											this.txtMaBenhChinh.SetCode(frm_KCB_KE_DONTHUOC._MabenhChinh);
											this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
											this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
											if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
											{
												this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
											}
											this.LaythongtinPhieudieutri();
											this.TinhtoanTongchiphi();
											Utility.GotoNewRowJanus(this.grdVTTH, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
											this.ModifyCommmands();
										}
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x002A7DB4 File Offset: 0x002A5FB4
		private void PerformActionDeleteVTTH()
		{
			string text = "";
			int num = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
			if (this.IsValid_UpdateDonthuoc(num, "vật tư"))
			{
				KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
				if (kcbDonthuocChitietCollection.Count > 0)
				{
					Utility.ShowMsg("Phiếu vật tư bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Phiếu vật tư Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư để hủy xác nhận Phiếu vật tư tại kho vật tư");
				}
				else
				{
					List<int> list = new List<int>();
					foreach (GridEXRow gridEXRow in this.grdVTTH.GetCheckedRows())
					{
						string str = "";
						int id_thuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
						decimal don_gia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
						int idDonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
						List<int> idChitietVTTH = this.GetIdChitietVTTH(idDonthuoc, id_thuoc, don_gia, ref str);
						text = text + "," + str;
						list.AddRange(idChitietVTTH);
						gridEXRow.Delete();
						this.grdVTTH.UpdateData();
					}
					this._KCB_KEDONTHUOC.XoaChitietDonthuoc(text);
					this.XoaVtthKhoiBangDulieu(list);
					this.m_dtVTTH.AcceptChanges();
				}
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x002A7F80 File Offset: 0x002A6180
		private void PerformActionDeletePres()
		{
			string text = "";
			int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
			if (this.IsValid_UpdateDonthuoc(num, "thuốc"))
			{
				KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
				if (kcbDonthuocChitietCollection.Count > 0)
				{
					Utility.ShowMsg("Đơn thuốc bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Đơn thuốc Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư để hủy xác nhận thuốc tại kho thuốc");
				}
				else
				{
					List<int> list = new List<int>();
					foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
					{
						string str = "";
						int id_thuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
						decimal don_gia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
						int idDonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
						List<int> idChitiet = this.GetIdChitiet(idDonthuoc, id_thuoc, don_gia, ref str);
						text = text + "," + str;
						list.AddRange(idChitiet);
						gridEXRow.Delete();
						this.grdPresDetail.UpdateData();
					}
					this._KCB_KEDONTHUOC.XoaChitietDonthuoc(text);
					this.XoaThuocKhoiBangdulieu(list);
					this.m_dtDonthuoc.AcceptChanges();
				}
			}
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x002A814C File Offset: 0x002A634C
		private void PerformActionDeletePres_old()
		{
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1);
				int idChitietdonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
				int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(idChitietdonthuoc);
				gridEXRow.Delete();
				this.grdPresDetail.UpdateData();
				this.m_dtDonthuoc.AcceptChanges();
			}
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x002A8228 File Offset: 0x002A6428
		private void PerformActionDeleteSelectedDrug()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1);
				int idChitietdonthuoc = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
				int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(idChitietdonthuoc);
				this.grdPresDetail.CurrentRow.Delete();
				this.grdPresDetail.UpdateData();
				this.m_dtDonthuoc.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message + "-->Bạn nên dùng chức năng xóa thuốc bằng cách chọn thuốc và sử dụng nút xóa thuốc");
			}
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x002A8320 File Offset: 0x002A6520
		private bool IsValidVTTH_delete()
		{
			bool flag = false;
			bool result;
			if (this.grdVTTH.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin Vật tư tiêu hao ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdVTTH.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdVTTH.GetCheckedRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
						int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
						KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).ExecuteSingle<KcbDonthuocChitiet>();
						if (kcbDonthuocChitiet != null)
						{
							if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan))
							{
								Utility.ShowMsg("Bản ghi đã thanh toán, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
								flag = true;
								break;
							}
							if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
							{
								Utility.ShowMsg("Bản ghi đã xác nhận, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
								flag = true;
								break;
							}
						}
					}
				}
				if (flag)
				{
					this.grdVTTH.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x002A84B0 File Offset: 0x002A66B0
		private bool IsValidVTTH_delete_trongoi()
		{
			bool flag = false;
			bool result;
			if (this.grdVTTH_tronggoi.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin Vật tư tiêu hao ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdVTTH_tronggoi.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdVTTH_tronggoi.GetCheckedRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
						int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
						KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).ExecuteSingle<KcbDonthuocChitiet>();
						if (kcbDonthuocChitiet != null)
						{
							if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan))
							{
								Utility.ShowMsg("Bản ghi đã thanh toán, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
								flag = true;
								break;
							}
							if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
							{
								Utility.ShowMsg("Bản ghi đã xác nhận, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
								flag = true;
								break;
							}
						}
					}
				}
				if (flag)
				{
					this.grdVTTH_tronggoi.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x002A8640 File Offset: 0x002A6840
		private bool IsValidThuoc_delete()
		{
			bool flag = false;
			bool result;
			if (this.grdPresDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin thuốc ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdPresDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
						int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
						KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).ExecuteSingle<KcbDonthuocChitiet>();
						if (kcbDonthuocChitiet != null)
						{
							if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan))
							{
								Utility.ShowMsg("Bản ghi đã thanh toán, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
								flag = true;
								break;
							}
							if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
							{
								Utility.ShowMsg("Bản ghi đã xác nhận, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
								flag = true;
								break;
							}
						}
					}
				}
				if (flag)
				{
					this.grdPresDetail.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x002A87D0 File Offset: 0x002A69D0
		private bool InValiSelectedCLS()
		{
			bool flag = false;
			bool result;
			if (this.grdAssignDetail.RowCount <= 0 || this.grdAssignDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa chỉ định CLS", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
				if (sqlQuery.GetRecordCount() > 0)
				{
					flag = true;
				}
				if (flag)
				{
					Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
					result = false;
				}
				else
				{
					num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
					}
					if (flag)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm cận lâm sàng hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x002A8964 File Offset: 0x002A6B64
		private bool InValidDeleteSelectedDrug()
		{
			bool flag = false;
			bool result;
			if (this.grdPresDetail.RowCount <= 0 || this.grdPresDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải chọn một thuốc để xóa ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdPresDetail.Focus();
				result = false;
			}
			else
			{
				if (this.grdPresDetail.CurrentRow.RowType == RowType.Record)
				{
					int num = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
					int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Bản ghi đã thanh toán hoặc đã được tổng hợp , Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdPresDetail.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x002A8AD8 File Offset: 0x002A6CD8
		private void cmdDeletePres_Click(object sender, EventArgs e)
		{
			if (this.IsValidThuoc_delete())
			{
				this.PerformActionDeletePres();
				this.ModifyCommmands();
			}
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x002A8B00 File Offset: 0x002A6D00
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			try
			{
				int presID = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				this.PrintPres(presID, "");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x002A8B4C File Offset: 0x002A6D4C
		private void PrintPres(int PresID, string forcedTitle)
		{
			DataTable dataTable = this._KCB_KEDONTHUOC.LaythongtinDonthuoc_In(PresID);
			Utility.AddColumToDataTable(ref dataTable, "BarCode", typeof(byte[]));
			int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
			string text = "";
			string value = "";
			Utility.CreateBarcodeData(ref dataTable, PresID.ToString());
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				this.GetChanDoan(Utility.sDbnull(dataTable.Rows[0]["mabenh_chinh"], ""), Utility.sDbnull(dataTable.Rows[0]["mabenh_phu"], ""), ref text, ref value);
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["chan_doan"] = ((Utility.sDbnull(dataRow["chan_doan"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chan_doan"]) + ";" + text));
				dataRow["ma_icd"] = value;
			}
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA4.xml");
			dataTable.AcceptChanges();
			Utility.UpdateLogotoDatatable(ref dataTable);
			string text2 = "A5";
			if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
			{
				text2 = "A4";
			}
			ReportDocument reportDocument = new ReportDocument();
			string pVal = "";
			string path = "";
			string text3 = text2;
			string mv_sReportCode;
			if (text3 != null)
			{
				if (text3 == "A5")
				{
					mv_sReportCode = "thamkham_InDonthuocA5";
					reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
					goto IL_235;
				}
				if (text3 == "A4")
				{
					mv_sReportCode = "thamkham_InDonthuocA4";
					reportDocument = Utility.GetReport("thamkham_InDonthuocA4", ref pVal, ref path);
					goto IL_235;
				}
			}
			mv_sReportCode = "thamkham_InDonthuocA5";
			reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
			IL_235:
			if (reportDocument != null)
			{
				Utility.WaitNow(this);
				if (Utility.DoTrim(forcedTitle).Length > 0)
				{
					pVal = forcedTitle;
				}
				ReportDocument reportDocument2 = reportDocument;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", reportDocument2, true, true);
				try
				{
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = mv_sReportCode;
					reportDocument2.SetDataSource(dataTable);
					Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument2, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument2, "ReportTitle", pVal);
					Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = reportDocument2;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						frmPrintPreview.ShowDialog();
						this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						reportDocument2.PrintToPrinter(1, false, 0, 0);
					}
					Utility.DefaultNow(this);
				}
				catch (Exception ex)
				{
					Utility.DefaultNow(this);
				}
			}
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x002A8F58 File Offset: 0x002A7158
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x002A8F64 File Offset: 0x002A7164
		private string GetDanhsachBenhphu()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			string result;
			try
			{
				int num = 0;
				foreach (object obj in this.dt_ICD_PHU.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (num > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(Utility.sDbnull(dataRow[DmucBenh.Columns.MaBenh], ""));
					num++;
				}
				result = stringBuilder.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x002A903C File Offset: 0x002A723C
		private KcbChandoanKetluan CreateDiagInfo()
		{
			if (this._KcbChandoanKetluan == null)
			{
				this._KcbChandoanKetluan = new KcbChandoanKetluan();
				this._KcbChandoanKetluan.IsNew = true;
			}
			else
			{
				this._KcbChandoanKetluan.IsNew = false;
				this._KcbChandoanKetluan.MarkOld();
			}
			this._KcbChandoanKetluan.IdKham = Utility.Int64Dbnull(this.txtExam_ID.Text, -1);
			this._KcbChandoanKetluan.MaLuotkham = Utility.sDbnull(this.malankham, "");
			this._KcbChandoanKetluan.IdBenhnhan = Utility.Int64Dbnull(this.txtPatient_ID.Text, "-1");
			this._KcbChandoanKetluan.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.MyCode, "");
			this._KcbChandoanKetluan.Nhommau = this.txtNhommau.Text;
			this._KcbChandoanKetluan.Nhietdo = Utility.sDbnull(this.txtNhietDo.Text);
			this._KcbChandoanKetluan.Huyetap = this.txtHa.Text;
			this._KcbChandoanKetluan.Mach = this.txtMach.Text;
			this._KcbChandoanKetluan.Nhiptim = Utility.sDbnull(this.txtNhipTim.Text);
			this._KcbChandoanKetluan.Nhiptho = Utility.sDbnull(this.txtNhipTho.Text);
			this._KcbChandoanKetluan.Chieucao = Utility.sDbnull(this.txtChieucao.Text);
			this._KcbChandoanKetluan.Cannang = Utility.sDbnull(this.txtCannang.Text);
			this._KcbChandoanKetluan.HuongDieutri = "";
			this._KcbChandoanKetluan.SongayDieutri = new short?(0);
			this._KcbChandoanKetluan.Ketluan = "";
			if (this.cboBSDieutri.SelectedIndex > 0)
			{
				this._KcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.cboBSDieutri.SelectedValue, -1);
			}
			else
			{
				this._KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
			}
			string danhsachBenhphu = this.GetDanhsachBenhphu();
			this._KcbChandoanKetluan.MabenhPhu = Utility.sDbnull(danhsachBenhphu.ToString(), "");
			if (this.objPhieudieutri != null)
			{
				this._KcbChandoanKetluan.IdPhongkham = new int?(Utility.Int32Dbnull(this.objPhieudieutri.IdKhoanoitru, -1));
				DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.objPhieudieutri.IdKhoanoitru, -1));
				if (dmucKhoaphong != null)
				{
					this._KcbChandoanKetluan.TenPhongkham = Utility.sDbnull(dmucKhoaphong.TenKhoaphong, "");
				}
				this._KcbChandoanKetluan.IdPhongkham = new int?(Utility.Int32Dbnull(this.objPhieudieutri.IdKhoanoitru));
			}
			else
			{
				this._KcbChandoanKetluan.IdPhongkham = new int?((int)globalVariables.idKhoatheoMay);
			}
			this._KcbChandoanKetluan.IdKham = (long)Utility.Int32Dbnull(this.txtIdPhieudieutri.Text, -1);
			this._KcbChandoanKetluan.NgayTao = this.dtpCreatedDate.Value;
			this._KcbChandoanKetluan.NguoiTao = globalVariables.UserName;
			this._KcbChandoanKetluan.NgayChandoan = this.dtpCreatedDate.Value;
			this._KcbChandoanKetluan.Ketluan = "";
			this._KcbChandoanKetluan.Chandoan = Utility.ReplaceString(this.txtChanDoan.Text);
			this._KcbChandoanKetluan.ChandoanKemtheo = Utility.sDbnull(this.txtChanDoanKemTheo.Text);
			this._KcbChandoanKetluan.Noitru = 1;
			return this._KcbChandoanKetluan;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x002A940C File Offset: 0x002A760C
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (string.IsNullOrEmpty(this.txtPatient_Code.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn Bệnh nhân để thực hiện lập phiếu điều trị", true);
				this.txtPatient_Code.Focus();
				result = false;
			}
			else
			{
				KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.malankham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.txtPatient_ID.Text).ExecuteSingle<KcbLuotkham>();
				if (kcbLuotkham == null)
				{
					Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtPatient_Code.Focus();
					result = false;
				}
				else if (this.objLuotkham != null && this.objLuotkham.MaDoituongKcb == "BHYT" && Utility.DoTrim(this.txtMaBenhChinh.MyCode) == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập Mã bệnh chính cho đối tượng BHYT", true);
					this.tabDiagInfo.SelectedTab = this.TabPageChanDoan;
					this.txtMaBenhChinh.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x002A955C File Offset: 0x002A775C
		private void TinhtoanTongchiphi()
		{
			try
			{
				DataSet dataSet = SPs.NoitruTongchiphi(this.objLuotkham.MaLuotkham, new int?((int)this.objLuotkham.IdBenhnhan)).GetDataSet();
				decimal d = Utility.DecimaltoDbnull(dataSet.Tables[0].Compute("SUM(TT_BN)", "1=1"));
				decimal d2 = Utility.DecimaltoDbnull(dataSet.Tables[1].Compute("SUM(TT_BN)", "1=1"));
				decimal d3 = Utility.DecimaltoDbnull(dataSet.Tables[2].Compute("SUM(TT_BN)", "1=1"));
				decimal d4 = Utility.DecimaltoDbnull(dataSet.Tables[3].Compute("SUM(TT_BN)", "1=1"));
				decimal d5 = Utility.DecimaltoDbnull(dataSet.Tables[4].Compute("SUM(TT_BN)", "1=1"));
				decimal d6 = Utility.DecimaltoDbnull(this.m_dtTamung.Compute("SUM(so_tien)", "1=1"));
				decimal d7 = d + d2 + d4 + d5 + d3;
				this.lblCLS.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d.ToString()));
				this.lblThuoc.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d2.ToString()));
				this.lblVTTH.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d3.ToString()));
				this.lblBuonggiuong.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d4.ToString()));
				this.lblDichvu.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d5.ToString()));
				this.lblTongChiphi.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d7.ToString()));
				string text = THU_VIEN_CHUNG.Canhbaotamung(this.objLuotkham, dataSet, this.m_dtTamung);
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_CANHBAOTAMUNG_PHIEUDIEUTRI", "1", false) == "1")
				{
					if (text.Trim() != "")
					{
						this.ShowErrorStatus(text);
					}
					else if (this.ucError1 != null)
					{
						UIAction._Visible(this.ucError1, false);
						this.ucError1.Reset();
					}
				}
				Utility.SetMsg(this.lblChenhlech, "Tổng tạm ứng - Tổng chi phí = " + string.Format(Utility.FormatDecimal(), Convert.ToDecimal((d6 - d7).ToString())), !(d6 - d7 > 0m));
				this.lblCLS.Text = ((Utility.DoTrim(this.lblCLS.Text) == "") ? "0" : this.lblCLS.Text);
				this.lblThuoc.Text = ((Utility.DoTrim(this.lblThuoc.Text) == "") ? "0" : this.lblThuoc.Text);
				this.lblVTTH.Text = ((Utility.DoTrim(this.lblVTTH.Text) == "") ? "0" : this.lblVTTH.Text);
				this.lblBuonggiuong.Text = ((Utility.DoTrim(this.lblBuonggiuong.Text) == "") ? "0" : this.lblBuonggiuong.Text);
				this.lblDichvu.Text = ((Utility.DoTrim(this.lblDichvu.Text) == "") ? "0" : this.lblDichvu.Text);
				this.lblTongChiphi.Text = ((Utility.DoTrim(this.lblTongChiphi.Text) == "") ? "0" : this.lblTongChiphi.Text);
				this.lblChenhlech.Text = ((Utility.DoTrim(this.lblChenhlech.Text) == "") ? "Tổng tạm ứng - Tổng chi phí =0" : this.lblTongChiphi.Text);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x002A9A00 File Offset: 0x002A7C00
		private void HideErrorStatus()
		{
			try
			{
				UIAction._Visible(this.ucError1, false);
				this.ucError1.Reset();
			}
			catch
			{
			}
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x002A9A44 File Offset: 0x002A7C44
		private void ShowErrorStatus(string msg)
		{
			try
			{
				UIAction._Visible(this.ucError1, true);
				this.ucError1.Reset();
				this.ucError1.Start(msg);
			}
			catch
			{
			}
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x002A9A94 File Offset: 0x002A7C94
		private void PerformAction()
		{
			try
			{
			}
			catch (Exception ex)
			{
				this.log.Error(ex.ToString());
			}
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x002A9AD0 File Offset: 0x002A7CD0
		private void tabDiagInfo_SelectedTabChanged(object sender, TabEventArgs e)
		{
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x002A9AD4 File Offset: 0x002A7CD4
		private void chkIntach_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkIntach.Checked)
			{
				File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt", "1");
				this.cboServicePrint.Enabled = true;
			}
			else
			{
				File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt", "0");
				this.cboServicePrint.Enabled = false;
			}
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x002A9B48 File Offset: 0x002A7D48
		private void HienThiChuyenCan()
		{
			int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
			if (this.m_dtAssignDetail.Select("trangthai_chitiet >3 and id_chidinh = '" + num + "'").Length > 0)
			{
				this.cmdConfirm.Enabled = false;
				this.cmdConfirm.Text = "Đã có kết quả";
				this.cmdConfirm.Tag = 3;
			}
			if (this.m_dtAssignDetail.Select("trangthai_chuyencls in(1,2,3) and id_chidinh = '" + num + "'").Length > 0)
			{
				this.cmdConfirm.Text = "Hủy xác nhận";
				this.cmdConfirm.Tag = 2;
			}
			if (this.m_dtAssignDetail.Select("trangthai_chuyencls=0 and id_chidinh = '" + num + "'").Length > 0)
			{
				this.cmdConfirm.Enabled = true;
				this.cmdConfirm.Text = "Xác nhận";
				this.cmdConfirm.Tag = 1;
			}
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x002A9C80 File Offset: 0x002A7E80
		private void cmdXacNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.cmdConfirm.Tag.ToString() == "1")
				{
					int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
					DataRow[] array = this.m_dtAssignDetail.Select("trangthai_chuyencls=0 and id_chidinh = '" + num + "' ");
					if (array.Length == 0)
					{
						Utility.SetMsg(this.lblMsg, string.Format("Các chỉ định CLS đã được chuyển hết", new object[0]), false);
						Utility.DefaultNow(this);
					}
					else
					{
						foreach (DataRow dataRow in array)
						{
							dataRow["trangthai_chuyencls"] = 1;
						}
						this.m_dtAssignDetail.AcceptChanges();
						SPs.KcbThamkhamUpdatetrangthaiXacnhanchidinh(new long?(Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan)), Utility.sDbnull(this.objLuotkham.MaLuotkham), new long?(Utility.Int64Dbnull(num)), new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
						Utility.SetMsg(this.lblMsg, string.Format("Bạn vừa chuyển CLS thành công", new object[0]), false);
					}
				}
				else
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
						DataRow[] array = this.m_dtAssignDetail.Select("trangthai_chuyencls in (1,2,3) and id_chidinh = '" + num + "'");
						foreach (DataRow dataRow in array)
						{
							dataRow["trangthai_chuyencls"] = 0;
						}
						this.m_dtAssignDetail.AcceptChanges();
						SPs.KcbThamkhamUpdatetrangthaiHuyxacnhanchidinh(new long?(Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan)), Utility.sDbnull(this.objLuotkham.MaLuotkham), new long?(Utility.Int64Dbnull(num)), new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
						Utility.SetMsg(this.lblMsg, string.Format("Bạn vừa hủy chuyển CLS thành công", new object[0]), false);
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.HienThiChuyenCan();
			}
		}

		// Token: 0x040023F8 RID: 9208
		private KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x040023F9 RID: 9209
		private KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();

		// Token: 0x040023FA RID: 9210
		private KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x040023FB RID: 9211
		private DMUC_CHUNG _DMUC_CHUNG = new DMUC_CHUNG();

		// Token: 0x040023FC RID: 9212
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistanceThamKham.txt");

		// Token: 0x040023FD RID: 9213
		private readonly MoneyByLetter MoneyByLetter = new MoneyByLetter();

		// Token: 0x040023FE RID: 9214
		private readonly Logger log;

		// Token: 0x040023FF RID: 9215
		private readonly AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

		// Token: 0x04002400 RID: 9216
		private readonly AutoCompleteStringCollection namesCollectionBenhChinh = new AutoCompleteStringCollection();

		// Token: 0x04002401 RID: 9217
		private readonly AutoCompleteStringCollection namesCollectionBenhPhu = new AutoCompleteStringCollection();

		// Token: 0x04002402 RID: 9218
		private readonly AutoCompleteStringCollection namesCollectionKetLuan = new AutoCompleteStringCollection();

		// Token: 0x04002403 RID: 9219
		private readonly AutoCompleteStringCollection namesCollection_MaLanKham = new AutoCompleteStringCollection();

		// Token: 0x04002404 RID: 9220
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x04002405 RID: 9221
		private bool AllowTextChanged;

		// Token: 0x04002406 RID: 9222
		private bool _buttonClick = false;

		// Token: 0x04002407 RID: 9223
		private int Distance = 488;

		// Token: 0x04002408 RID: 9224
		public KcbLuotkham objLuotkham = null;

		// Token: 0x04002409 RID: 9225
		public KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x0400240A RID: 9226
		private NoitruPhieudieutri objPhieudieutri = null;

		// Token: 0x0400240B RID: 9227
		private bool Selected;

		// Token: 0x0400240C RID: 9228
		private string TEN_BENHPHU = "";

		// Token: 0x0400240D RID: 9229
		private bool hasMorethanOne = true;

		// Token: 0x0400240E RID: 9230
		private string _rowFilter = "1=1";

		// Token: 0x0400240F RID: 9231
		private bool b_Hasloaded;

		// Token: 0x04002410 RID: 9232
		private DataSet ds = new DataSet();

		// Token: 0x04002411 RID: 9233
		private DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x04002412 RID: 9234
		private bool m_blnHasLoaded;

		// Token: 0x04002413 RID: 9235
		private bool isLike = true;

		// Token: 0x04002414 RID: 9236
		private DataTable m_dtAssignDetail;

		// Token: 0x04002415 RID: 9237
		private DataTable m_dtGoidichvu;

		// Token: 0x04002416 RID: 9238
		private DataTable m_dtChandoanKCB = new DataTable();

		// Token: 0x04002417 RID: 9239
		private DataTable m_dtDataVTYT = new DataTable();

		// Token: 0x04002418 RID: 9240
		private DataTable m_dtChedoDinhduong = new DataTable();

		// Token: 0x04002419 RID: 9241
		private DataTable m_dtDoctorAssign;

		// Token: 0x0400241A RID: 9242
		private DataTable m_dtDonthuoc = new DataTable();

		// Token: 0x0400241B RID: 9243
		private DataTable m_dtVTTH = new DataTable();

		// Token: 0x0400241C RID: 9244
		private DataTable m_dtVTTH_tronggoi = new DataTable();

		// Token: 0x0400241D RID: 9245
		private DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x0400241E RID: 9246
		private DataTable m_dtVTTHChitiet_View = new DataTable();

		// Token: 0x0400241F RID: 9247
		private DataTable m_dtReport = new DataTable();

		// Token: 0x04002420 RID: 9248
		private DataTable m_hdt = new DataTable();

		// Token: 0x04002421 RID: 9249
		private DataTable m_kl;

		// Token: 0x04002422 RID: 9250
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x04002423 RID: 9251
		private action m_enActChandoan = action.FirstOrFinished;

		// Token: 0x04002424 RID: 9252
		private string malankham = "";

		// Token: 0x04002425 RID: 9253
		private DataTable m_dtPatients = new DataTable();

		// Token: 0x04002426 RID: 9254
		private frm_DanhSachKham objSoKham;

		// Token: 0x04002427 RID: 9255
		private GridEXRow row_Selected;

		// Token: 0x04002428 RID: 9256
		private bool trieuchung;

		// Token: 0x04002429 RID: 9257
		private List<string> lstVisibleColumns = new List<string>();

		// Token: 0x0400242A RID: 9258
		private List<string> lstResultColumns = new List<string>
		{
			"ten_chitietdichvu",
			"ketqua_cls",
			"binhthuong_nam",
			"binhthuong_nu"
		};

		// Token: 0x0400242B RID: 9259
		private List<string> lstKQKhongchitietColumns = new List<string>
		{
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x0400242C RID: 9260
		private List<string> lstKQCochitietColumns = new List<string>
		{
			"ten_chitietdichvu",
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x0400242D RID: 9261
		private int _CurIdPhieudieutri = -1;

		// Token: 0x0400242E RID: 9262
		private NoitruPhanbuonggiuong objNoitruPhanbuonggiuong = null;

		// Token: 0x0400242F RID: 9263
		private DataTable m_ExamTypeRelationList = new DataTable();

		// Token: 0x04002430 RID: 9264
		private int idKhoaNoitru = -1;

		// Token: 0x04002431 RID: 9265
		private string tenkhoanoitru = "";

		// Token: 0x04002432 RID: 9266
		private KcbChandoanKetluan _KcbChandoanKetluan = null;

		// Token: 0x04002433 RID: 9267
		private bool isNhapVien = false;

		// Token: 0x04002434 RID: 9268
		private DataTable m_dtTamung = null;

		// Token: 0x04002435 RID: 9269
		private DataTable m_dtPhieudieutri = null;

		// Token: 0x04002436 RID: 9270
		private DataTable m_dtBuongGiuong = null;

		// Token: 0x04002437 RID: 9271
		private DataTable m_dtReportAssignInfo;
	}
}
