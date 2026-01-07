using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x020000F1 RID: 241
	public partial class frm_DSACH_BN_TKIEM : Form
	{
		// Token: 0x06001745 RID: 5957 RVA: 0x002DBCB8 File Offset: 0x002D9EB8
		public frm_DSACH_BN_TKIEM(string args)
		{
			this._args = args;
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_DSACH_BN_TKIEM_KeyDown;
			this.grdPatient.DoubleClick += this.grdPatient_DoubleClick;
			this.grdPatient.KeyDown += this.grdPatient_KeyDown;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.txtPatientCode.KeyDown += this.txtPatientCode_KeyDown;
			base.DialogResult = DialogResult.Cancel;
			this.dtmFrom.Value = (this.dtmTo.Value = globalVariables.SysDate);
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x002DBDD0 File Offset: 0x002D9FD0
		public void FillAndSearchData(bool theongay, string IdBenhnhan, string MaLuotkham, string TenBenhnhan, string CMT, string Dienthoai, string IdDoituongKCB)
		{
			this.chkByDate.Checked = theongay;
			this.txtPatient_ID.Text = IdBenhnhan;
			this.txtPatientCode.Text = MaLuotkham;
			this.txtPatientName.Text = TenBenhnhan;
			this.txtCMT.Text = CMT;
			this.txtDienthoai.Text = Dienthoai;
			this.cboObjectType.SelectedIndex = Utility.GetSelectedIndex(this.cboObjectType, IdDoituongKCB);
			this.TimKiemThongTin(true);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x002DBE50 File Offset: 0x002DA050
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				DataTable dataTable = new DataTable();
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtPatientCode.Text.Trim()) != "")
				{
					string text = this.txtPatient_ID.Text.Trim();
					string text2 = this.txtPatientName.Text.Trim();
					int selectedIndex = this.cboObjectType.SelectedIndex;
					string text3 = Utility.GetYY(DateTime.Now) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtPatientCode.Text, 0), "000000");
					this.txtPatient_ID.Clear();
					this.txtPatientName.Clear();
					this.cboObjectType.SelectedIndex = -1;
					this.txtPatientCode.Text = text3;
					this.radTatCa.Checked = true;
					this.TimKiemThongTin(false);
					this.cboObjectType.SelectedIndex = selectedIndex;
					this.txtPatientName.Text = text2;
					this.txtPatient_ID.Text = text;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x002DBFA0 File Offset: 0x002DA1A0
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin(true);
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x002DBFAC File Offset: 0x002DA1AC
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtmTo.Enabled = (this.dtmFrom.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x002DBFE0 File Offset: 0x002DA1E0
		private void TimKiemThongTin(bool theongay)
		{
			try
			{
				int value = -1;
				if (this.radNgoaiTru.Checked)
				{
					value = 0;
				}
				if (this.radNoiTru.Checked)
				{
					value = 1;
				}
				DateTime value2 = this.dtmFrom.Value;
				DateTime value3 = this.dtmTo.Value;
				if (theongay)
				{
					value2 = new DateTime(1990, 1, 1);
				}
				DataTable dataSource = new KCB_DANGKY().KcbTiepdonTimkiemBenhnhan(value2, value3, new int?(Utility.Int32Dbnull(this.cboObjectType.SelectedValue, -1)), new int?(value), Utility.sDbnull(this.txtPatientName.Text), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), Utility.sDbnull(this.txtPatientCode.Text), Utility.sDbnull(this.txtCMT.Text), Utility.sDbnull(this.txtDienthoai.Text), globalVariables.MA_KHOA_THIEN, 0, 100, Utility.sDbnull("ALL"));
				Utility.SetDataSourceForDataGridEx(this.grdPatient, dataSource, true, true, "1=1", KcbDanhsachBenhnhan.Columns.IdBenhnhan + " desc");
				this.grdPatient.MoveFirst();
				Utility.focusCell(this.grdPatient, KcbDanhsachBenhnhan.Columns.TenBenhnhan);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
			}
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x002DC188 File Offset: 0x002DA388
		private void grdPatient_DoubleClick(object sender, EventArgs e)
		{
			this.grdPatient_KeyDown(this.grdPatient, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x002DC1A0 File Offset: 0x002DA3A0
		private void frm_DSACH_BN_TKIEM_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.DialogResult = DialogResult.Cancel;
				this.has_Cancel = true;
				base.Close();
			}
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x002DC1F0 File Offset: 0x002DA3F0
		private void frm_DSACH_BN_TKIEM_Load(object sender, EventArgs e)
		{
			try
			{
				this.dtmFrom.Value = DateTime.Now;
				this.dtmTo.Value = DateTime.Now;
				this.cboTrangthainoitru.SelectedIndex = 0;
				if (!this.AutoSearch)
				{
					Utility.SetDataSourceForDataGridEx(this.grdPatient, this.dtPatient, true, true, "1=1", KcbDanhsachBenhnhan.Columns.IdBenhnhan + " desc");
					this.grdPatient.MoveFirst();
					Utility.focusCell(this.grdPatient, KcbDanhsachBenhnhan.Columns.TenBenhnhan);
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình load thông tin bệnh nhân");
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x002DC2A4 File Offset: 0x002DA4A4
		private void grdPatient_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPatient))
				{
					if (e.KeyCode == Keys.Return)
					{
						this.MaLuotkham = Utility.sDbnull(this.grdPatient.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, "");
						this.IdBenhnhan = Utility.Int64Dbnull(this.grdPatient.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value, -1);
						base.DialogResult = DialogResult.OK;
						this.has_Cancel = false;
						base.Close();
					}
					else if (e.KeyCode == Keys.Escape)
					{
						base.DialogResult = DialogResult.Cancel;
						base.Close();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chọn bệnh nhân");
			}
		}

		// Token: 0x0400271E RID: 10014
		public string MaLuotkham = "";

		// Token: 0x0400271F RID: 10015
		public long IdBenhnhan = -1L;

		// Token: 0x04002720 RID: 10016
		public bool has_Cancel = true;

		// Token: 0x04002721 RID: 10017
		public int DepartmentId = -1;

		// Token: 0x04002722 RID: 10018
		public bool AutoSearch = false;

		// Token: 0x04002723 RID: 10019
		private string _args = "ALL";

		// Token: 0x04002724 RID: 10020
		public DataTable dtPatient;
	}
}
