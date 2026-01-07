using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x0200002B RID: 43
	public partial class frm_baocao_tonkho : Form
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00058270 File Offset: 0x00056470
		public frm_baocao_tonkho(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KieuKho = args.Split(new char[]
			{
				'-'
			})[0];
			this.KIEU_THUOC_VT = args.Split(new char[]
			{
				'-'
			})[1];
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_tonkho_Load;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_tonkho_KeyDown;
			this.cboKho.SelectedIndexChanged += this.cboKho_SelectedIndexChanged;
			this.chkChanle.CheckedChanged += this.chkChanle_CheckedChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.gridEXExporter1.GridEX = this.grdListKhoChan;
			this.CauHinh();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00058400 File Offset: 0x00056600
		private void modifyTieude()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (this.chkTheoNhomThuoc.Checked)
				{
					if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
					{
						this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khochan_theonhom");
						this.grdListKhoChan.BringToFront();
					}
					else
					{
						this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khole_theonhom");
						this.grdListKhole.BringToFront();
					}
				}
				else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khochan");
					this.grdListKhoChan.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khole");
					this.grdListKhole.BringToFront();
				}
			}
			else if (this.chkTheoNhomThuoc.Checked)
			{
				if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khochan_theonhom");
					this.grdListKhoChan.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khole_theonhom");
					this.grdListKhole.BringToFront();
				}
			}
			else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khochan");
				this.grdListKhoChan.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khole");
				this.grdListKhole.BringToFront();
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00058665 File Offset: 0x00056865
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00058670 File Offset: 0x00056870
		private void chkChanle_CheckedChanged(object sender, EventArgs e)
		{
			if (this._item != null && this._item.KieuKho == "CHANLE")
			{
				this.modifyTieude();
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000586AF File Offset: 0x000568AF
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000586B2 File Offset: 0x000568B2
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000586B8 File Offset: 0x000568B8
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				this.SelectStock();
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000586DC File Offset: 0x000568DC
		private void SelectStock()
		{
			if (Utility.Int32Dbnull(this.cboKho.SelectedValue, -1) < 0)
			{
				this._item = null;
			}
			else
			{
				this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.cboKho.SelectedValue)).ExecuteSingle<TDmucKho>();
				this.GetKieuThuocVT();
				this.BindThuocVT();
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00058761 File Offset: 0x00056961
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00058774 File Offset: 0x00056974
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000587EC File Offset: 0x000569EC
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00058878 File Offset: 0x00056A78
		private void GetKieuThuocVT()
		{
			try
			{
				if (this._item != null)
				{
					this.KIEU_THUOC_VT = this._item.KhoThuocVt;
					this.lblLoaikho.Text = ((this._item.KieuKho == "CHAN") ? "Kho chẵn" : ((this._item.KieuKho == "LE") ? "Kho lẻ" : "Kho chẵn lẻ"));
					this.chkChanle.Enabled = (this._item.KieuKho == "CHANLE");
					this.modifyTieude();
				}
				else
				{
					this.lblLoaikho.Text = "Không xác định";
					this.KIEU_THUOC_VT = "ALL";
				}
			}
			catch
			{
				this.KIEU_THUOC_VT = "ALL";
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00058968 File Offset: 0x00056B68
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00058976 File Offset: 0x00056B76
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00058980 File Offset: 0x00056B80
		private void frm_baocao_tonkho_Load(object sender, EventArgs e)
		{
			DataTable data;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khochan");
				data = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khochan");
				data = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				})));
			}
			DataBinding.BindData(this.cboKho, data, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboKho_SelectedIndexChanged(this.cboKho, e);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00058AE8 File Offset: 0x00056CE8
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00058B1C File Offset: 0x00056D1C
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				string nhomThuoc = this.txtLoaithuoc.MyID.ToString();
				DataTable dataTable;
				if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					dataTable = BAOCAO_THUOC.ThuocBaocaoBiendongthuocTrongkhotong(this.chkByDate.Checked ? this.dtFromDate.Text : Utility.sDbnull("01/01/1900"), this.chkByDate.Checked ? this.dtToDate.Text : globalVariables.SysDate.ToString(), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
				}
				else
				{
					dataTable = BAOCAO_THUOC.ThuocBaocaoBiendongthuocTrongkhole(this.chkByDate.Checked ? this.dtFromDate.Text : Utility.sDbnull("01/01/1900"), this.chkByDate.Checked ? this.dtToDate.Text : globalVariables.SysDate.ToString(), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
				}
				Utility.SetDataSourceForDataGridEx((this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked)) ? this.grdListKhoChan : this.grdListKhole, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
					{
						THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_khochan.xml");
						thuoc_baocao.BaocaoNhapxuattonKhochan(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text), this.chkTheoNhomThuoc.Checked);
					}
					else
					{
						THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_khole.xml");
						thuoc_baocao.BaocaoNhapxuattonKhole(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text), this.chkTheoNhomThuoc.Checked);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00058E60 File Offset: 0x00057060
		private void frm_baocao_tonkho_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdBaoCao.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00058EC5 File Offset: 0x000570C5
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00058EC8 File Offset: 0x000570C8
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					if (this.grdListKhoChan.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
						return;
					}
					this.gridEXExporter1.GridEX = this.grdListKhoChan;
				}
				else
				{
					if (this.grdListKhole.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
						return;
					}
					this.gridEXExporter1.GridEX = this.grdListKhole;
				}
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.TIEUDE);
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string fileName = this.saveFileDialog1.FileName;
					FileStream fileStream = new FileStream(fileName, FileMode.Create);
					fileStream.CanWrite.CompareTo(true);
					fileStream.CanRead.CompareTo(true);
					this.gridEXExporter1.Export(fileStream);
					fileStream.Dispose();
				}
				this.saveFileDialog1.Dispose();
				this.saveFileDialog1.Reset();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00059060 File Offset: 0x00057260
		private void frm_baocao_tonkho_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00059063 File Offset: 0x00057263
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040004D1 RID: 1233
		private HisDuocProperties HisDuocProperties;

		// Token: 0x040004D2 RID: 1234
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040004D3 RID: 1235
		private TDmucKho _item = null;

		// Token: 0x040004D4 RID: 1236
		private bool allowChanged = false;

		// Token: 0x040004D5 RID: 1237
		private string KieuKho = "";

		// Token: 0x040004D6 RID: 1238
		private DataTable m_dtDrugData = new DataTable();
	}
}
