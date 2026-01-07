using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.Libs;
using VNS.Libs.Utilities.UserControls;
using VNS.UCs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000100 RID: 256
	public partial class frm_themmoi_dichvucls_chitiet : Form
	{
		// Token: 0x06001ACA RID: 6858 RVA: 0x0034A300 File Offset: 0x00348500
		public frm_themmoi_dichvucls_chitiet()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.cmdExit.Click += this.cmdExit_Click;
			this.btnNew.Click += this.btnNew_Click;
			this.txtServiceDetailName.LostFocus += this.txtServiceDetailName_LostFocus;
			this.cboDepartment.SelectedIndexChanged += this.cboDepartment_SelectedIndexChanged;
			this.chkHienThi.Checked = true;
			this.txtDonvitinh._OnShowData += this.txtDonvitinh__OnShowData;
			this.txtPhuongphapthu._OnShowData += this.txtPhuongphapthu__OnShowData;
			this.txtDichvu._OnEnterMe += this.txtDichvu__OnEnterMe;
			this.chkKiemnghiem.CheckedChanged += this.chkKiemnghiem_CheckedChanged;
			this.txtServiceDetailCode.LostFocus += this.txtServiceDetailCode_LostFocus;
			this.txtMauKQ._OnEnterMe += this.txtMauKQ__OnEnterMe;
			this.txtMauKQ._OnShowData += this.txtMauKQ__OnShowData;
			this.mnuMacdinh.Click += this.mnuMacdinh_Click;
			this.txtNhominphoiBHYT._OnShowData += this.txtNhominphoiBHYT__OnShowData;
			this.txtppvocam._OnShowData += this.txtppvocam__OnShowData;
			this.txtloaipttt._OnShowData += this.txtloaipttt__OnShowData;
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x0034A504 File Offset: 0x00348704
		private void txtNhominphoiBHYT__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhominphoiBHYT.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhominphoiBHYT.myCode;
				this.txtNhominphoiBHYT.Init();
				this.txtNhominphoiBHYT.SetCode(myCode);
				this.txtNhominphoiBHYT.Focus();
			}
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x0034A568 File Offset: 0x00348768
		private void txtloaipttt__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtloaipttt.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtloaipttt.myCode;
				this.txtloaipttt.Init();
				this.txtloaipttt.SetCode(myCode);
				this.txtloaipttt.Focus();
			}
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x0034A5CC File Offset: 0x003487CC
		private void txtppvocam__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtppvocam.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtppvocam.myCode;
				this.txtppvocam.Init();
				this.txtppvocam.SetCode(myCode);
				this.txtppvocam.Focus();
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x0034A630 File Offset: 0x00348830
		private void mnuMacdinh_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdMauKQ))
			{
				foreach (GridEXRow gridEXRow in this.grdMauKQ.GetDataRows())
				{
					gridEXRow.BeginEdit();
					if (gridEXRow.Cells["MA"].Value.ToString() == this.grdMauKQ.CurrentRow.Cells["MA"].Value.ToString())
					{
						gridEXRow.Cells["mac_dinh"].Value = 1;
					}
					else
					{
						gridEXRow.Cells["mac_dinh"].Value = 0;
					}
					gridEXRow.EndEdit();
				}
			}
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0034A710 File Offset: 0x00348910
		private void txtMauKQ__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtMauKQ.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				this.dtMauQK = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo("MAUKETQUA").ExecuteDataSet().Tables[0];
				if (!this.dtMauQK.Columns.Contains("mac_dinh"))
				{
					this.dtMauQK.Columns.Add(new DataColumn("mac_dinh", typeof(byte)));
				}
				Utility.SetDataSourceForDataGridEx_Basic(this.grdMauKQ, this.dtMauQK, true, true, "1=1", "mac_dinh desc," + DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten);
				if (this.objDichVuChitiet != null)
				{
					this.LoadQheMauKQ(this.objDichVuChitiet.IdChitietdichvu);
				}
				string myCode = this.txtMauKQ.myCode;
				this.txtMauKQ.Init();
				this.txtMauKQ.SetCode(myCode);
				this.txtMauKQ.Focus();
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x0034A840 File Offset: 0x00348A40
		private void txtMauKQ__OnEnterMe()
		{
			foreach (GridEXRow gridEXRow in this.grdMauKQ.GetDataRows())
			{
				gridEXRow.BeginEdit();
				if (Utility.sDbnull(gridEXRow.Cells[DmucChung.Columns.Ma].Value) == Utility.sDbnull(this.txtMauKQ.MyCode))
				{
					gridEXRow.Cells["CHON"].Value = 1;
					gridEXRow.IsChecked = true;
					break;
				}
				gridEXRow.BeginEdit();
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0034A8E0 File Offset: 0x00348AE0
		private void txtServiceDetailCode_LostFocus(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtMaBhyt.Text) == "")
			{
				this.txtMaBhyt.Text = this.txtServiceDetailCode.Text;
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0034A928 File Offset: 0x00348B28
		private void chkKiemnghiem_CheckedChanged(object sender, EventArgs e)
		{
			this.txtsoluongchitieu.Enabled = (this.txtPhuongphapthu.Enabled = (this.txtKihieuDat.Enabled = this.chkKiemnghiem.Checked));
			if (this.chkKiemnghiem.Checked)
			{
				this.txtsoluongchitieu.Focus();
			}
			else
			{
				this.txtsoluongchitieu.Clear();
				this.txtPhuongphapthu.SetCode("-1");
				this.txtKihieuDat.Clear();
			}
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0034A9B8 File Offset: 0x00348BB8
		private void txtDichvu__OnEnterMe()
		{
			foreach (GridEXRow gridEXRow in this.grdDanhsachCamChidinhChungphieu.GetDataRows())
			{
				gridEXRow.BeginEdit();
				if (Utility.Int32Dbnull(gridEXRow.Cells[QheCamchidinhChungphieu.Columns.IdDichvu].Value) == Utility.Int32Dbnull(this.txtDichvu.MyID))
				{
					gridEXRow.Cells["CHON"].Value = 1;
					gridEXRow.IsChecked = true;
					break;
				}
				gridEXRow.BeginEdit();
			}
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0034AA54 File Offset: 0x00348C54
		private void txtPhuongphapthu__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtPhuongphapthu.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtPhuongphapthu.myCode;
				this.txtPhuongphapthu.Init();
				this.txtPhuongphapthu.SetCode(myCode);
				this.txtPhuongphapthu.Focus();
			}
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x0034AAB8 File Offset: 0x00348CB8
		private void txtDonvitinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDonvitinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				this.txtDonvitinh.Focus();
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0034AB1C File Offset: 0x00348D1C
		private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				DataTable data = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1), 1);
				DataBinding.BindDataCombobox(this.cboPhongthuchien, data, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa phòng", true);
			}
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x0034AB9C File Offset: 0x00348D9C
		private void frmServiceDetail_Load(object sender, EventArgs e)
		{
			this.BindService();
			DataTable dataTable = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_STT_INPHOI", "STT_INPHOIBHYT", true)).And(DmucChung.Columns.MotaThem).IsEqualTo("2").ExecuteDataSet().Tables[0];
			this.txtNhominphoiBHYT.Init(dataTable, new List<string>
			{
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ten
			});
			this.txtDonvitinh.Init();
			this.txtMauKQ.Init();
			this.txtPhuongphapthu.Init();
			this.m_dtqheCamchidinhCLSChungphieu = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(0).ExecuteDataSet().Tables[0];
			this.m_dtqhemauKQ = new Select().From(QheDichvuMauketqua.Schema).ExecuteDataSet().Tables[0];
			DataTable dataTable2 = SPs.DmucLaydanhmucDichvuclsChitiet(new int?(1), new int?(-1)).GetDataSet().Tables[0];
			Utility.AddColumToDataTable(ref dataTable2, "CHON", typeof(int));
			this.txtDichvu.Init(dataTable2, new List<string>
			{
				DmucDichvuclsChitiet.Columns.IdDichvu,
				DmucDichvuclsChitiet.Columns.MaChitietdichvu,
				DmucDichvuclsChitiet.Columns.TenChitietdichvu
			});
			Utility.SetDataSourceForDataGridEx_Basic(this.grdDanhsachCamChidinhChungphieu, dataTable2, true, true, "1=1", string.Concat(new string[]
			{
				"CHON DESC,",
				VDmucDichvuclsChitiet.Columns.SttHthiLoaidvu,
				",",
				VDmucDichvuclsChitiet.Columns.SttHthiDichvu,
				",",
				VDmucDichvuclsChitiet.Columns.SttHthi,
				",",
				VDmucDichvuclsChitiet.Columns.TenChitietdichvu
			}));
			DataTable dataTable3 = this.txtMauKQ.dtData.Copy();
			if (!dataTable3.Columns.Contains("mac_dinh"))
			{
				dataTable3.Columns.Add(new DataColumn("mac_dinh", typeof(byte)));
			}
			EnumerableRowCollection<DataRow> source = from p in this.m_dtqhemauKQ.AsEnumerable()
			where Utility.ByteDbnull(p[QheDichvuMauketqua.Columns.MacDinh], 0) == 1
			select p;
			if (source.Any<DataRow>())
			{
				DataRow[] array = dataTable3.Select("MA='" + source.FirstOrDefault<DataRow>()[QheDichvuMauketqua.Columns.MaMauKQ] + "'");
				if (array.Length > 0)
				{
					array[0]["mac_dinh"] = 1;
				}
				dataTable3.AcceptChanges();
			}
			this.txtMauKQ.Init(dataTable3, new List<string>
			{
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ten
			});
			Utility.SetDataSourceForDataGridEx_Basic(this.grdMauKQ, dataTable3, true, true, "1=1", "mac_dinh desc," + DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten);
			this.m_blnLoaded = true;
			this.SetControlStatus();
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x0034AEF8 File Offset: 0x003490F8
		private void ClearControl()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				this.m_enAction = action.Insert;
				this.txtServiceDetailCode.Focus();
			}
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x0034AFAC File Offset: 0x003491AC
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x0034AFB8 File Offset: 0x003491B8
		private void btnNew_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				switch (this.m_enAction)
				{
				case action.Insert:
					this.Insert();
					break;
				case action.Update:
					this.Update();
					break;
				}
			}
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x0034AFFC File Offset: 0x003491FC
		private void frmServiceDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F5)
			{
				this.ClearControl();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.btnNew.PerformClick();
			}
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x0034B084 File Offset: 0x00349284
		private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x0034B090 File Offset: 0x00349290
		private void SetControlStatus()
		{
			if (this.m_enAction == action.Update)
			{
				this.getData();
			}
			if (this.m_enAction == action.Insert)
			{
				try
				{
					this.txtIntOrder.Value = ++Utility.DecimaltoDbnull(this.query.GetMax(DmucDichvuclsChitiet.Columns.SttHthi), 0);
					this.txtID.Text = Utility.sDbnull(++Utility.DecimaltoDbnull(this.query.GetMax(DmucDichvuclsChitiet.Columns.IdDichvu), 0));
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x0034B148 File Offset: 0x00349348
		private void BindService()
		{
			this.dtpNgayCongBo.Value = (this.dtpNgayHieuLuc.Value = globalVariables.SysDate);
			this.dtpNgayKetthuc.Value = this.dtpNgayCongBo.Value.AddYears(1);
			this.m_dtDichvuCLS = new Select().From(DmucDichvucl.Schema).ExecuteDataSet().Tables[0];
			DataTable dataTable = this.m_dtDichvuCLS.Clone();
			if (globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(QheNhanvienDanhmuc.Columns.Loai + "= 0").Length <= 0)
			{
				dataTable = this.m_dtDichvuCLS.Copy();
			}
			else
			{
				foreach (object obj in this.m_dtDichvuCLS.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucDichvucl.Columns.IdLoaidichvu]), "0"))
					{
						dataTable.ImportRow(dataRow);
					}
				}
			}
			this.txtLoaiDichvu.Init(dataTable, new List<string>
			{
				DmucDichvucl.Columns.IdDichvu,
				DmucDichvucl.Columns.MaDichvu,
				DmucDichvucl.Columns.TenDichvu
			});
			DataTable data = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAOCLS", true);
			DataBinding.BindDataCombox(this.cbonhombaocao, data, DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			this.m_dtKhoaChucNang = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 1);
			DataBinding.BindDataCombobox(this.cboDepartment, this.m_dtKhoaChucNang, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn---", true);
			this.LoadServicesDetails();
			if (File.Exists(Application.StartupPath + "\\CAUHINH\\chkthemmoidichvulientuc.txt"))
			{
				this.chkThemmoilientuc.Checked = (Convert.ToInt16(File.ReadAllText(Application.StartupPath + "\\CAUHINH\\chkthemmoidichvulientuc.txt")) == 1);
			}
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x0034B370 File Offset: 0x00349570
		private void LoadServicesDetails()
		{
			DataTable dataTable = new Select().From(DmucDichvuclsChitiet.Schema).Where(DmucDichvuclsChitiet.Columns.CoChitiet).IsEqualTo(1).ExecuteDataSet().Tables[0];
			this.txtDichvuCha.Init(dataTable, new List<string>
			{
				DmucDichvuclsChitiet.Columns.IdChitietdichvu,
				DmucDichvuclsChitiet.Columns.MaChitietdichvu,
				DmucDichvuclsChitiet.Columns.TenChitietdichvu
			});
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x0034B3EC File Offset: 0x003495EC
		private void getData()
		{
			this.objDichVuChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(this.txtID.Text, -1));
			if (this.objDichVuChitiet != null)
			{
				this.txtServiceDetailName.Text = Utility.sDbnull(this.objDichVuChitiet.TenChitietdichvu, "");
				this.txtTenBHYT.Text = Utility.sDbnull(this.objDichVuChitiet.TenChitietdichvuBhyt, "");
				this.txtServiceDetailCode.Text = Utility.sDbnull(this.objDichVuChitiet.MaChitietdichvu, "");
				this.txtMaBhyt.Text = Utility.sDbnull(this.objDichVuChitiet.MaChitietdichvuBhyt, "");
				this.txtmaqd.Text = Utility.sDbnull(this.objDichVuChitiet.MaQd, "");
				this.txtsttbhyt.Text = Utility.sDbnull(this.objDichVuChitiet.SttDmbhyt, "");
				this.txtDongia.Text = Utility.sDbnull(this.objDichVuChitiet.DonGia, "0");
				this.txtGiaBHYT.Text = Utility.sDbnull(this.objDichVuChitiet.GiaBhyt, "0");
				this.txtPTDT.Text = Utility.sDbnull(this.objDichVuChitiet.PhuthuDungtuyen, "0");
				this.txtPTTT.Text = Utility.sDbnull(this.objDichVuChitiet.PhuthuTraituyen, "0");
				this.txtchidan.Text = this.objDichVuChitiet.ChiDan;
				this.txtMotathem.Text = Utility.sDbnull(this.objDichVuChitiet.MotaThem, "");
				this.txtBTNam.Text = Utility.sDbnull(this.drServiceDetail[DmucDichvuclsChitiet.Columns.BinhthuongNam], "");
				this.txtBTNu.Text = Utility.sDbnull(this.drServiceDetail[DmucDichvuclsChitiet.Columns.BinhthuongNu], "");
				this.txtIntOrder.Value = Utility.DecimaltoDbnull(this.objDichVuChitiet.SttHthi, 1);
				this.chkTutuc.Checked = Utility.Byte2Bool(this.objDichVuChitiet.TuTuc);
				this.chkLachiphithem.Checked = Utility.Byte2Bool(this.objDichVuChitiet.LaChiphithem);
				this.txtDonvitinh.SetCode(Utility.sDbnull(this.objDichVuChitiet.MaDonvitinh));
				this.txtLoaiDichvu.MyID = Utility.sDbnull(this.objDichVuChitiet.IdDichvu, "-1");
				this.chkHienThi.Checked = (Utility.sDbnull(this.objDichVuChitiet.HienThi, "0") == "1");
				this.chkCochitiet.Checked = Utility.Byte2Bool(this.objDichVuChitiet.CoChitiet);
				this.chkSingle.Checked = Utility.Byte2Bool(this.objDichVuChitiet.SingleService);
				this.chkKiemnghiem.Checked = Utility.Byte2Bool(this.objDichVuChitiet.LaDvuKiemnghiem);
				this.chkTrangthai.Checked = (Utility.sDbnull(this.objDichVuChitiet.TrangThai, "0") == "1");
				this.txtLoaiDichvu.SetId(Utility.sDbnull(this.objDichVuChitiet.IdDichvu, "-1"));
				this.txtDichvuCha.SetId(Utility.sDbnull(this.objDichVuChitiet.IdCha, "-1"));
				this.txtsoluongchitieu.Text = Utility.sDbnull(this.objDichVuChitiet.SoluongChitieu, "1");
				this.txtPhuongphapthu.SetCode(this.objDichVuChitiet.MaPhuongphapthu);
				this.txtNhominphoiBHYT.SetCode(this.objDichVuChitiet.NhomInphoiBHYT);
				this.txtloaipttt.SetCode(this.objDichVuChitiet.LoaiPttt);
				this.txtppvocam.SetCode(this.objDichVuChitiet.PpVocam);
				this.txtmadichvu.Text = Utility.sDbnull(this.objDichVuChitiet.XmlMadichvu);
				this.txtmachiso.Text = Utility.sDbnull(this.objDichVuChitiet.XmlMachiso);
				this.txttenchiso.Text = Utility.sDbnull(this.objDichVuChitiet.XmlTenchiso);
				this.txtmamay.Text = Utility.sDbnull(this.objDichVuChitiet.XmlMamay);
				if (this.objDichVuChitiet.NgayKetthuc == null)
				{
					this.dtpNgayCongBo.IsNullDate = true;
				}
				else
				{
					this.dtpNgayCongBo.Value = Convert.ToDateTime(this.objDichVuChitiet.NgayCongbo);
				}
				if (this.objDichVuChitiet.NgayBatdau == null)
				{
					this.dtpNgayHieuLuc.IsNullDate = true;
				}
				else
				{
					this.dtpNgayHieuLuc.Value = Convert.ToDateTime(this.objDichVuChitiet.NgayBatdau);
				}
				if (this.objDichVuChitiet.NgayKetthuc == null)
				{
					this.dtpNgayKetthuc.IsNullDate = true;
				}
				else
				{
					this.dtpNgayKetthuc.Value = Convert.ToDateTime(this.objDichVuChitiet.NgayKetthuc);
				}
				this.txtKihieuDat.Text = this.objDichVuChitiet.KihieuDinhtinhDat;
				if (Utility.Int32Dbnull(this.objDichVuChitiet.IdKhoaThuchien, -1) > 0)
				{
					this.cboDepartment.SelectedIndex = Utility.GetSelectedIndex(this.cboDepartment, this.objDichVuChitiet.IdKhoaThuchien.Value.ToString());
				}
				if (Utility.Int32Dbnull(this.objDichVuChitiet.IdPhongThuchien, -1) > 0)
				{
					this.cboPhongthuchien.SelectedIndex = Utility.GetSelectedIndex(this.cboPhongthuchien, this.objDichVuChitiet.IdPhongThuchien.Value.ToString());
				}
				this.cbonhombaocao.SelectedIndex = Utility.GetSelectedIndex(this.cbonhombaocao, this.objDichVuChitiet.NhomBaocao);
				this.LoadQheCamchidinhchung(this.objDichVuChitiet.IdChitietdichvu);
				this.LoadQheMauKQ(this.objDichVuChitiet.IdChitietdichvu);
			}
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x0034BAE8 File Offset: 0x00349CE8
		private void LoadQheMauKQ(int id_chitiet)
		{
			DataRow[] source = this.m_dtqhemauKQ.Select(QheDichvuMauketqua.Columns.IdDichvuChitiet + "=" + id_chitiet);
			GridEXRow[] dataRows = this.grdMauKQ.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<DataRow> source2 = from kho in source.AsEnumerable<DataRow>()
				where Utility.sDbnull(kho[QheDichvuMauketqua.Columns.MaMauKQ], "-1") == Utility.sDbnull(gridExRow.Cells[DmucChung.Columns.Ma].Value)
				select kho;
				if (source2.Count<DataRow>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x0034BC50 File Offset: 0x00349E50
		private void LoadQheCamchidinhchung(int id_chitiet)
		{
			DataRow[] source = this.m_dtqheCamchidinhCLSChungphieu.Select(string.Concat(new object[]
			{
				QheCamchidinhChungphieu.Columns.IdDichvu,
				"=",
				id_chitiet,
				" OR ",
				QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung,
				"=",
				id_chitiet
			}));
			GridEXRow[] dataRows = this.grdDanhsachCamChidinhChungphieu.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				if (Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value) != id_chitiet)
				{
					IEnumerable<DataRow> source2 = from kho in source.AsEnumerable<DataRow>()
					where Utility.Int32Dbnull(kho[QheCamchidinhChungphieu.Columns.IdDichvu], 0) == Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value) || Utility.Int32Dbnull(kho[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung], 0) == Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value)
					select kho;
					if (source2.Count<DataRow>() > 0)
					{
						gridExRow.Cells["CHON"].Value = 1;
						gridExRow.IsChecked = true;
					}
					else
					{
						gridExRow.Cells["CHON"].Value = 0;
						gridExRow.IsChecked = false;
					}
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x0034BDD4 File Offset: 0x00349FD4
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (string.IsNullOrEmpty(this.txtServiceDetailCode.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã dịch vụ", true);
				this.txtServiceDetailCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtMaBhyt.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã theo QĐ 29", true);
				this.txtMaBhyt.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtServiceDetailName.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên dịch vụ", true);
				this.txtServiceDetailName.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtTenBHYT.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên dịch vụ theo QĐ 29 ", true);
				this.txtTenBHYT.Focus();
				result = false;
			}
			else
			{
				if (this.m_enAction == action.Insert)
				{
				}
				if (this.m_enAction == action.Update)
				{
				}
				if (Utility.Int32Dbnull(this.txtLoaiDichvu.MyID, "-1") <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải chọn Dịch vụ", true);
					this.txtLoaiDichvu.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x0034BF50 File Offset: 0x0034A150
		private void Insert()
		{
			int num = this.LuuThongtin();
			if (num > -1)
			{
				Utility.SetMsg(this.lblMsg, "Thêm thông tin thành công", false);
				try
				{
					this.ProcessData(num);
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi trong quá trình thêm mới thông tin");
				}
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện không thành công", true);
			}
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x0034BFC8 File Offset: 0x0034A1C8
		private int LuuThongtin()
		{
			int result;
			try
			{
				this.objDichVuChitiet = new DmucDichvuclsChitiet();
				this.objDichVuChitiet.IsNew = true;
				this.objDichVuChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(this.txtDongia.Text, 0));
				this.objDichVuChitiet.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0));
				this.objDichVuChitiet.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
				this.objDichVuChitiet.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
				this.objDichVuChitiet.IdChitietdichvu = Utility.Int32Dbnull(this.txtID.Text, -1);
				this.objDichVuChitiet.IdDichvu = Utility.Int16Dbnull(this.txtLoaiDichvu.MyID, -1);
				this.objDichVuChitiet.TenChitietdichvu = Utility.DoTrim(this.txtServiceDetailName.Text);
				this.objDichVuChitiet.TenChitietdichvuBhyt = Utility.DoTrim(this.txtTenBHYT.Text);
				this.objDichVuChitiet.MaChitietdichvu = Utility.sDbnull(this.txtServiceDetailCode.Text, "");
				this.objDichVuChitiet.MaChitietdichvuBhyt = Utility.sDbnull(this.txtMaBhyt.Text, "");
				this.objDichVuChitiet.SttHthi = new int?(Utility.Int32Dbnull(this.txtIntOrder.Value));
				this.objDichVuChitiet.MaDonvitinh = this.txtDonvitinh.myCode;
				this.objDichVuChitiet.NgayTao = new DateTime?(globalVariables.SysDate);
				this.objDichVuChitiet.NguoiTao = globalVariables.UserName;
				this.objDichVuChitiet.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
				this.objDichVuChitiet.BinhthuongNam = Utility.DoTrim(this.txtBTNam.Text);
				this.objDichVuChitiet.BinhthuongNu = Utility.DoTrim(this.txtBTNu.Text);
				this.objDichVuChitiet.ChiDan = Utility.DoTrim(this.txtchidan.Text);
				this.objDichVuChitiet.TrangThai = new byte?(this.chkTrangthai.Checked ? 1 : 0);
				this.objDichVuChitiet.TuTuc = new byte?(Utility.Bool2byte(this.chkTutuc.Checked));
				this.objDichVuChitiet.LaDvuKiemnghiem = new byte?(Utility.Bool2byte(this.chkKiemnghiem.Checked));
				this.objDichVuChitiet.LaChiphithem = new byte?(Utility.Bool2byte(this.chkLachiphithem.Checked));
				this.objDichVuChitiet.IdCha = new int?(Utility.Int32Dbnull(this.txtDichvuCha.MyID, -1));
				this.objDichVuChitiet.CoChitiet = new byte?(Utility.Bool2byte(this.chkCochitiet.Checked));
				this.objDichVuChitiet.SingleService = new byte?(Utility.Bool2byte(this.chkSingle.Checked));
				this.objDichVuChitiet.NhomBaocao = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
				this.objDichVuChitiet.IdKhoaThuchien = new short?(Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1));
				this.objDichVuChitiet.IdPhongThuchien = new short?(Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1));
				this.objDichVuChitiet.KihieuDinhtinhDat = Utility.sDbnull(this.txtKihieuDat.Text);
				this.objDichVuChitiet.MaPhuongphapthu = this.txtPhuongphapthu.myCode;
				this.objDichVuChitiet.NhomInphoiBHYT = this.txtNhominphoiBHYT.myCode;
				this.objDichVuChitiet.NgayCongbo = new DateTime?(this.dtpNgayCongBo.Value);
				this.objDichVuChitiet.NgayBatdau = new DateTime?(this.dtpNgayHieuLuc.Value);
				this.objDichVuChitiet.NgayKetthuc = new DateTime?(this.dtpNgayKetthuc.Value);
				this.objDichVuChitiet.SoluongChitieu = new int?((int)Utility.DecimaltoDbnull(this.txtsoluongchitieu.Text, 1));
				this.objDichVuChitiet.XmlMadichvu = Utility.sDbnull(this.txtmadichvu.Text);
				this.objDichVuChitiet.XmlMachiso = Utility.sDbnull(this.txtmachiso.Text);
				this.objDichVuChitiet.XmlTenchiso = Utility.sDbnull(this.txttenchiso.Text);
				this.objDichVuChitiet.XmlMamay = Utility.sDbnull(this.txtmamay.Text);
				this.objDichVuChitiet.IsNew = true;
				dmucDichvuCLS_busrule.Insert(this.objDichVuChitiet, this.GetQheCamchidinhChungphieuCollection(), this.GetQheDichvuMauKq());
				result = this.objDichVuChitiet.IdChitietdichvu;
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x0034C510 File Offset: 0x0034A710
		private QheDichvuMauketquaCollection GetQheDichvuMauKq()
		{
			QheDichvuMauketquaCollection qheDichvuMauketquaCollection = new QheDichvuMauketquaCollection();
			foreach (GridEXRow gridEXRow in this.grdMauKQ.GetCheckedRows())
			{
				qheDichvuMauketquaCollection.Add(new QheDichvuMauketqua
				{
					IdDichvuChitiet = -1,
					MaMauKQ = Utility.sDbnull(gridEXRow.Cells[DmucChung.Columns.Ma].Value),
					MacDinh = Utility.ByteDbnull(gridEXRow.Cells["mac_dinh"].Value),
					IsNew = true
				});
			}
			return qheDichvuMauketquaCollection;
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x0034C5B8 File Offset: 0x0034A7B8
		private QheCamchidinhChungphieuCollection GetQheCamchidinhChungphieuCollection()
		{
			QheCamchidinhChungphieuCollection qheCamchidinhChungphieuCollection = new QheCamchidinhChungphieuCollection();
			foreach (GridEXRow gridEXRow in this.grdDanhsachCamChidinhChungphieu.GetCheckedRows())
			{
				qheCamchidinhChungphieuCollection.Add(new QheCamchidinhChungphieu
				{
					IdDichvu = -1,
					Loai = 0,
					IdDichvuCamchidinhchung = Utility.Int32Dbnull(gridEXRow.Cells[VDmucDichvuclsChitiet.Columns.IdChitietdichvu].Value),
					IsNew = true
				});
			}
			return qheCamchidinhChungphieuCollection;
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x0034C648 File Offset: 0x0034A848
		private void ProcessData(int serviceDetailId)
		{
			DataRow dataRow = this.dtDataServiceDetail.NewRow();
			dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvuBhyt] = Utility.DoTrim(this.txtTenBHYT.Text);
			dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(this.txtServiceDetailName.Text, "");
			dataRow[DmucDichvuclsChitiet.Columns.MaChitietdichvu] = Utility.sDbnull(this.txtServiceDetailCode.Text, "");
			dataRow[DmucDichvuclsChitiet.Columns.MaChitietdichvuBhyt] = Utility.sDbnull(this.txtMaBhyt.Text, "");
			dataRow[DmucDichvuclsChitiet.Columns.MaQd] = Utility.sDbnull(this.txtmaqd.Text, "");
			dataRow[DmucDichvuclsChitiet.Columns.SttDmbhyt] = Utility.sDbnull(this.txtsttbhyt.Text, "");
			dataRow[DmucDichvuclsChitiet.Columns.NgayTao] = globalVariables.SysDate;
			dataRow[DmucDichvuclsChitiet.Columns.NguoiTao] = globalVariables.UserName;
			dataRow[DmucDichvuclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
			dataRow[DmucDichvuclsChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0);
			dataRow[DmucDichvuclsChitiet.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
			dataRow[DmucDichvuclsChitiet.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
			dataRow[DmucDichvuclsChitiet.Columns.SttHthi] = this.txtIntOrder.Value;
			dataRow[DmucDichvuclsChitiet.Columns.IdDichvu] = Utility.Int16Dbnull(this.txtLoaiDichvu.MyID, -1);
			dataRow[DmucDichvuclsChitiet.Columns.NgayTao] = globalVariables.SysDate;
			dataRow[DmucDichvuclsChitiet.Columns.NguoiTao] = globalVariables.UserName;
			dataRow[DmucDichvuclsChitiet.Columns.IdChitietdichvu] = serviceDetailId;
			dataRow[DmucDichvuclsChitiet.Columns.TuTuc] = Utility.Bool2byte(this.chkTutuc.Checked);
			dataRow[DmucDichvuclsChitiet.Columns.LaChiphithem] = Utility.Bool2byte(this.chkLachiphithem.Checked);
			dataRow[DmucDichvuclsChitiet.Columns.CoChitiet] = Utility.Bool2byte(this.chkCochitiet.Checked);
			dataRow[DmucDichvuclsChitiet.Columns.SingleService] = Utility.Bool2byte(this.chkSingle.Checked);
			dataRow[DmucDichvuclsChitiet.Columns.IdCha] = Utility.Int32Dbnull(this.txtDichvuCha.MyID, -1);
			dataRow[DmucDichvuclsChitiet.Columns.HienThi] = (this.chkHienThi.Checked ? 1 : 0);
			dataRow[DmucDichvuclsChitiet.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
			dataRow[DmucDichvucl.Columns.TenDichvu] = this.txtLoaiDichvu.Text;
			dataRow[DmucDichvuclsChitiet.Columns.ChiDan] = Utility.DoTrim(this.txtchidan.Text);
			dataRow[DmucDichvuclsChitiet.Columns.MaDonvitinh] = this.txtDonvitinh.myCode;
			dataRow["ten_donvitinh"] = this.txtDonvitinh.Text;
			dataRow[DmucDichvuclsChitiet.Columns.BinhthuongNam] = Utility.DoTrim(this.txtBTNam.Text);
			dataRow[DmucDichvuclsChitiet.Columns.BinhthuongNu] = Utility.DoTrim(this.txtBTNu.Text);
			dataRow[DmucDichvucl.Columns.IdKhoaThuchien] = Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1);
			dataRow[DmucDichvucl.Columns.IdPhongThuchien] = Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1);
			dataRow[DmucDichvuclsChitiet.Columns.NhomInphoiBHYT] = this.txtNhominphoiBHYT.myCode;
			dataRow[DmucDichvuclsChitiet.Columns.LoaiPttt] = this.txtloaipttt.myCode;
			dataRow[DmucDichvuclsChitiet.Columns.PpVocam] = this.txtppvocam.myCode;
			dataRow[DmucDichvuclsChitiet.Columns.NgayCongbo] = this.dtpNgayCongBo.Value;
			dataRow[DmucDichvuclsChitiet.Columns.NgayBatdau] = this.dtpNgayHieuLuc.Value;
			dataRow[DmucDichvuclsChitiet.Columns.NgayKetthuc] = this.dtpNgayKetthuc.Value;
			dataRow[DmucDichvuclsChitiet.Columns.KihieuDinhtinhDat] = Utility.sDbnull(this.txtKihieuDat.Text);
			dataRow[DmucDichvuclsChitiet.Columns.MaPhuongphapthu] = this.txtPhuongphapthu.myCode;
			dataRow[DmucDichvuclsChitiet.Columns.SoluongChitieu] = (int)Utility.DecimaltoDbnull(this.txtsoluongchitieu.Text, 1);
			dataRow[DmucDichvuclsChitiet.Columns.LaDvuKiemnghiem] = Utility.Bool2byte(this.chkKiemnghiem.Checked);
			dataRow[DmucDichvuclsChitiet.Columns.XmlMadichvu] = Utility.sDbnull(this.txtmadichvu.Text);
			dataRow[DmucDichvuclsChitiet.Columns.XmlMachiso] = Utility.sDbnull(this.txtmachiso.Text);
			dataRow[DmucDichvuclsChitiet.Columns.XmlTenchiso] = Utility.sDbnull(this.txttenchiso.Text);
			dataRow[DmucDichvuclsChitiet.Columns.XmlMamay] = Utility.sDbnull(this.txtmamay.Text);
			if (this.cboDepartment.SelectedIndex > 0)
			{
				dataRow[VDmucDichvucl.Columns.TenKhoaThuchien] = Utility.sDbnull(this.cboDepartment.Text);
			}
			else
			{
				dataRow[VDmucDichvucl.Columns.TenKhoaThuchien] = "";
			}
			if (this.cboPhongthuchien.SelectedIndex > 0)
			{
				dataRow[VDmucDichvucl.Columns.TenPhongThuchien] = Utility.sDbnull(this.cboPhongthuchien.Text);
			}
			else
			{
				dataRow[VDmucDichvucl.Columns.TenPhongThuchien] = "";
			}
			dataRow[VDmucDichvucl.Columns.MaDichvu] = this.txtLoaiDichvu.MyCode;
			dataRow[DmucDichvuclsChitiet.Columns.NhomBaocao] = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
			dataRow["ten_nhombaocao_chitiet"] = Utility.sDbnull(this.cbonhombaocao.Text, "");
			this.dtDataServiceDetail.Rows.Add(dataRow);
			this.dtDataServiceDetail.AcceptChanges();
			if (Utility.Int32Dbnull(this.txtDichvuCha.MyID, -1) <= 0)
			{
				Utility.GotoNewRowJanus(this.grdlist, DmucDichvuclsChitiet.Columns.IdChitietdichvu, serviceDetailId.ToString());
			}
			else
			{
				Utility.GotoNewRowJanus(this.grdlistChitiet, DmucDichvuclsChitiet.Columns.IdChitietdichvu, serviceDetailId.ToString());
			}
			if (!this.chkThemmoilientuc.Checked)
			{
				base.Close();
			}
			else
			{
				this.m_enAction = action.Insert;
				if (this.chkCochitiet.Checked)
				{
					this.LoadServicesDetails();
				}
				this.chkCochitiet.Checked = false;
				this.chkTutuc.Checked = false;
				this.chkHienThi.Checked = true;
				this.chkTrangthai.Checked = true;
				this.ClearControl();
				this.SetControlStatus();
			}
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x0034CD90 File Offset: 0x0034AF90
		private new void Update()
		{
			try
			{
				this.objDichVuChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(this.txtID.Text, 0));
				this.objDichVuChitiet.MarkOld();
				this.objDichVuChitiet.DonGia = new decimal?(Utility.DecimaltoDbnull(this.txtDongia.Text, 0));
				this.objDichVuChitiet.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0));
				this.objDichVuChitiet.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
				this.objDichVuChitiet.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
				this.objDichVuChitiet.LaDvuKiemnghiem = new byte?(Utility.Bool2byte(this.chkKiemnghiem.Checked));
				this.objDichVuChitiet.IdChitietdichvu = Utility.Int32Dbnull(this.txtID.Text, -1);
				this.objDichVuChitiet.IdDichvu = Utility.Int16Dbnull(this.txtLoaiDichvu.MyID, -1);
				this.objDichVuChitiet.TenChitietdichvu = Utility.DoTrim(this.txtServiceDetailName.Text);
				this.objDichVuChitiet.TenChitietdichvuBhyt = Utility.DoTrim(this.txtTenBHYT.Text);
				this.objDichVuChitiet.MaChitietdichvu = Utility.sDbnull(this.txtServiceDetailCode.Text, "");
				this.objDichVuChitiet.MaChitietdichvuBhyt = Utility.sDbnull(this.txtMaBhyt.Text, "");
				this.objDichVuChitiet.MaQd = Utility.sDbnull(this.txtmaqd.Text, "");
				this.objDichVuChitiet.SttDmbhyt = Utility.sDbnull(this.txtsttbhyt.Text, "");
				this.objDichVuChitiet.SttHthi = new int?(Utility.Int32Dbnull(this.txtIntOrder.Value));
				this.objDichVuChitiet.MaDonvitinh = this.txtDonvitinh.myCode;
				this.objDichVuChitiet.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objDichVuChitiet.NguoiSua = globalVariables.UserName;
				this.objDichVuChitiet.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
				this.objDichVuChitiet.BinhthuongNam = Utility.DoTrim(this.txtBTNam.Text);
				this.objDichVuChitiet.BinhthuongNu = Utility.DoTrim(this.txtBTNu.Text);
				this.objDichVuChitiet.ChiDan = Utility.DoTrim(this.txtchidan.Text);
				this.objDichVuChitiet.TrangThai = new byte?(this.chkTrangthai.Checked ? 1 : 0);
				this.objDichVuChitiet.TuTuc = new byte?(Utility.Bool2byte(this.chkTutuc.Checked));
				this.objDichVuChitiet.LaChiphithem = new byte?(Utility.Bool2byte(this.chkLachiphithem.Checked));
				this.objDichVuChitiet.IdCha = new int?(Utility.Int32Dbnull(this.txtDichvuCha.MyID, -1));
				this.objDichVuChitiet.CoChitiet = new byte?(Utility.Bool2byte(this.chkCochitiet.Checked));
				this.objDichVuChitiet.SingleService = new byte?(Utility.Bool2byte(this.chkSingle.Checked));
				this.objDichVuChitiet.NhomBaocao = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
				this.objDichVuChitiet.IdKhoaThuchien = new short?(Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1));
				this.objDichVuChitiet.IdPhongThuchien = new short?(Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1));
				this.objDichVuChitiet.KihieuDinhtinhDat = Utility.sDbnull(this.txtKihieuDat.Text);
				this.objDichVuChitiet.MaPhuongphapthu = this.txtPhuongphapthu.myCode;
				this.objDichVuChitiet.NhomInphoiBHYT = this.txtNhominphoiBHYT.myCode;
				this.objDichVuChitiet.LoaiPttt = this.txtloaipttt.myCode;
				this.objDichVuChitiet.PpVocam = this.txtppvocam.myCode;
				this.objDichVuChitiet.NgayCongbo = new DateTime?(this.dtpNgayCongBo.Value);
				this.objDichVuChitiet.NgayBatdau = new DateTime?(this.dtpNgayHieuLuc.Value);
				this.objDichVuChitiet.NgayKetthuc = new DateTime?(this.dtpNgayKetthuc.Value);
				this.objDichVuChitiet.SoluongChitieu = new int?((int)Utility.DecimaltoDbnull(this.txtsoluongchitieu.Text, 1));
				this.objDichVuChitiet.XmlMadichvu = Utility.sDbnull(this.txtmadichvu.Text);
				this.objDichVuChitiet.XmlMachiso = Utility.sDbnull(this.txtmachiso.Text);
				this.objDichVuChitiet.XmlTenchiso = Utility.sDbnull(this.txttenchiso.Text);
				this.objDichVuChitiet.XmlMamay = Utility.sDbnull(this.txtmamay.Text);
				this.objDichVuChitiet.IsNew = false;
				this.objDichVuChitiet.MarkOld();
				dmucDichvuCLS_busrule.Insert(this.objDichVuChitiet, this.GetQheCamchidinhChungphieuCollection(), this.GetQheDichvuMauKq());
				this.ProcessData1();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x0034D368 File Offset: 0x0034B568
		private void ProcessData1()
		{
			try
			{
				foreach (object obj in this.dtDataServiceDetail.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.Int32Dbnull(dataRow[DmucDichvuclsChitiet.Columns.IdChitietdichvu], -1) == Utility.Int32Dbnull(this.txtID.Text, 0))
					{
						dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvuBhyt] = Utility.DoTrim(this.txtTenBHYT.Text);
						dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(this.txtServiceDetailName.Text, "");
						dataRow[DmucDichvuclsChitiet.Columns.MaChitietdichvu] = Utility.sDbnull(this.txtServiceDetailCode.Text, "");
						dataRow[DmucDichvuclsChitiet.Columns.MaChitietdichvuBhyt] = Utility.sDbnull(this.txtMaBhyt.Text, "");
						dataRow[DmucDichvuclsChitiet.Columns.MaQd] = Utility.sDbnull(this.txtmaqd.Text, "");
						dataRow[DmucDichvuclsChitiet.Columns.SttDmbhyt] = Utility.sDbnull(this.txtsttbhyt.Text, "");
						dataRow[DmucDichvuclsChitiet.Columns.NgaySua] = globalVariables.SysDate;
						dataRow[DmucDichvuclsChitiet.Columns.NguoiSua] = globalVariables.UserName;
						dataRow[DmucDichvuclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
						dataRow[DmucDichvuclsChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0);
						dataRow[DmucDichvuclsChitiet.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
						dataRow[DmucDichvuclsChitiet.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
						dataRow[DmucDichvuclsChitiet.Columns.TuTuc] = Utility.Bool2byte(this.chkTutuc.Checked);
						dataRow[DmucDichvuclsChitiet.Columns.LaChiphithem] = Utility.Bool2byte(this.chkLachiphithem.Checked);
						dataRow[DmucDichvuclsChitiet.Columns.CoChitiet] = Utility.Bool2byte(this.chkCochitiet.Checked);
						dataRow[DmucDichvuclsChitiet.Columns.SingleService] = Utility.Bool2byte(this.chkSingle.Checked);
						dataRow[DmucDichvuclsChitiet.Columns.IdCha] = Utility.Int32Dbnull(this.txtDichvuCha.MyID, -1);
						dataRow[DmucDichvuclsChitiet.Columns.SttHthi] = this.txtIntOrder.Value;
						dataRow[DmucDichvuclsChitiet.Columns.MotaThem] = Utility.DoTrim(this.txtMotathem.Text);
						dataRow[DmucDichvuclsChitiet.Columns.IdDichvu] = Utility.Int16Dbnull(this.txtLoaiDichvu.MyID, -1);
						dataRow[DmucDichvuclsChitiet.Columns.BinhthuongNam] = Utility.DoTrim(this.txtBTNam.Text);
						dataRow[DmucDichvuclsChitiet.Columns.BinhthuongNu] = Utility.DoTrim(this.txtBTNu.Text);
						dataRow[DmucDichvuclsChitiet.Columns.ChiDan] = Utility.DoTrim(this.txtchidan.Text);
						dataRow[DmucDichvuclsChitiet.Columns.IdKhoaThuchien] = Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1);
						dataRow[DmucDichvuclsChitiet.Columns.IdPhongThuchien] = Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1);
						dataRow[DmucDichvuclsChitiet.Columns.KihieuDinhtinhDat] = Utility.sDbnull(this.txtKihieuDat.Text);
						dataRow[DmucDichvuclsChitiet.Columns.MaPhuongphapthu] = this.txtPhuongphapthu.myCode;
						dataRow[DmucDichvuclsChitiet.Columns.NhomInphoiBHYT] = this.txtNhominphoiBHYT.myCode;
						dataRow[DmucDichvuclsChitiet.Columns.LoaiPttt] = this.txtloaipttt.myCode;
						dataRow[DmucDichvuclsChitiet.Columns.PpVocam] = this.txtppvocam.myCode;
						dataRow[DmucDichvuclsChitiet.Columns.SoluongChitieu] = (int)Utility.DecimaltoDbnull(this.txtsoluongchitieu.Text, 1);
						dataRow[DmucDichvuclsChitiet.Columns.LaDvuKiemnghiem] = Utility.Bool2byte(this.chkKiemnghiem.Checked);
						dataRow[VDmucDichvucl.Columns.MaDichvu] = this.txtLoaiDichvu.MyCode;
						if (this.cboDepartment.SelectedIndex > 0)
						{
							dataRow[VDmucDichvuclsChitiet.Columns.TenKhoaThuchien] = Utility.sDbnull(this.cboDepartment.Text);
						}
						else
						{
							dataRow[VDmucDichvuclsChitiet.Columns.TenKhoaThuchien] = "";
						}
						if (this.cboPhongthuchien.SelectedIndex > 0)
						{
							dataRow[VDmucDichvuclsChitiet.Columns.TenPhongThuchien] = Utility.sDbnull(this.cboPhongthuchien.Text);
						}
						else
						{
							dataRow[VDmucDichvucl.Columns.TenPhongThuchien] = "";
						}
						dataRow[DmucDichvuclsChitiet.Columns.HienThi] = (this.chkHienThi.Checked ? 1 : 0);
						dataRow[DmucDichvuclsChitiet.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
						dataRow[DmucDichvucl.Columns.TenDichvu] = this.txtLoaiDichvu.Text;
						dataRow[DmucDichvuclsChitiet.Columns.NhomBaocao] = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
						dataRow["ten_nhombaocao_chitiet"] = Utility.sDbnull(this.cbonhombaocao.Text, "");
						dataRow[DmucDichvuclsChitiet.Columns.MaDonvitinh] = this.txtDonvitinh.myCode;
						dataRow["ten_donvitinh"] = this.txtDonvitinh.Text;
						break;
					}
				}
				this.dtDataServiceDetail.AcceptChanges();
				if (Utility.Int32Dbnull(this.txtDichvuCha.MyID, -1) <= 0)
				{
					Utility.GotoNewRowJanus(this.grdlist, DmucDichvuclsChitiet.Columns.IdChitietdichvu, this.txtID.Text);
				}
				else
				{
					Utility.GotoNewRowJanus(this.grdlistChitiet, DmucDichvuclsChitiet.Columns.IdChitietdichvu, this.txtID.Text);
				}
			}
			catch (Exception)
			{
			}
			base.Close();
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x0034DA08 File Offset: 0x0034BC08
		private void txtServiceDetailName_LostFocus(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtTenBHYT.Text) == "")
			{
				this.txtTenBHYT.Text = this.txtServiceDetailName.Text;
			}
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x0034DA4E File Offset: 0x0034BC4E
		private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x0034DA58 File Offset: 0x0034BC58
		private void chkThemmoilientuc_CheckedChanged(object sender, EventArgs e)
		{
			File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkthemmoidichvulientuc.txt", this.chkThemmoilientuc.Checked ? "1" : "0");
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x0034DA8A File Offset: 0x0034BC8A
		private void txtMaBhyt_TextChanged(object sender, EventArgs e)
		{
			this.txtmadichvu.Text = this.txtMaBhyt.Text;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x0034DAA4 File Offset: 0x0034BCA4
		private void btnNew_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x04002BA8 RID: 11176
		private readonly Query query = DmucDichvuclsChitiet.CreateQuery();

		// Token: 0x04002BA9 RID: 11177
		public DataRow drServiceDetail;

		// Token: 0x04002BAA RID: 11178
		public DataTable dtDataServiceDetail = new DataTable();

		// Token: 0x04002BAB RID: 11179
		private DataTable dtMauQK = new DataTable();

		// Token: 0x04002BAC RID: 11180
		public GridEX grdlist;

		// Token: 0x04002BAD RID: 11181
		public GridEX grdlistChitiet;

		// Token: 0x04002BAE RID: 11182
		private bool m_blnLoaded;

		// Token: 0x04002BAF RID: 11183
		private DataTable m_dtDichvuCLS = new DataTable();

		// Token: 0x04002BB0 RID: 11184
		private DataTable m_dtqheCamchidinhCLSChungphieu = new DataTable();

		// Token: 0x04002BB1 RID: 11185
		private DataTable m_dtqhemauKQ = new DataTable();

		// Token: 0x04002BB2 RID: 11186
		public action m_enAction = action.Insert;

		// Token: 0x04002BB3 RID: 11187
		private DmucDichvuclsChitiet objDichVuChitiet;

		// Token: 0x04002BB4 RID: 11188
		public int Service_ID = -1;

		// Token: 0x04002BB5 RID: 11189
		private DataTable m_dtKhoaChucNang = new DataTable();

		// Token: 0x04002BB7 RID: 11191
		private Banner banner1;
	}
}
