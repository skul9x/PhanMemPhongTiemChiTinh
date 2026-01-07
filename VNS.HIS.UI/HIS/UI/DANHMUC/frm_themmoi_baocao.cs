using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007C RID: 124
	public partial class frm_themmoi_baocao : Form
	{
		// Token: 0x0600084F RID: 2127 RVA: 0x001192D9 File Offset: 0x001174D9
		public frm_themmoi_baocao()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0011930B File Offset: 0x0011750B
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00119318 File Offset: 0x00117518
		private void GetData()
		{
			try
			{
				if (this.objReport != null)
				{
					this.txtMa.Text = this.objReport.MaBaocao;
					this.cboNhom.SelectedIndex = Utility.GetSelectedIndex(this.cboNhom, this.objReport.MaNhom);
					this.txtTieude.Text = this.objReport.TieuDe;
					this.txtTenFileRieng.Text = this.objReport.FileRieng;
					this.txtTenFileMacDinh.Text = this.objReport.FileChuan;
					this.txtMoTa.Text = this.objReport.MoTa;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x001193EC File Offset: 0x001175EC
		private void frm_themmoi_baocao_Load(object sender, EventArgs e)
		{
			DataBinding.BindDataCombox(this.cboNhom, THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAO", true), DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			if (this.m_enAct == action.Update)
			{
				this.GetData();
			}
			this.txtMa.Focus();
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00119440 File Offset: 0x00117640
		private bool CheckValidData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMa.Text))
			{
				Utility.ShowMsg("Chưa nhập mã báo cáo", "Thông báo", MessageBoxIcon.Asterisk);
				this.txtMa.Focus();
				this.txtMa.SelectAll();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtTieude.Text))
			{
				Utility.ShowMsg("Chưa nhập tiêu đề báo cáo", "Thông báo", MessageBoxIcon.Asterisk);
				this.txtTieude.Focus();
				this.txtTieude.SelectAll();
				result = false;
			}
			else if (this.cboNhom.Items.Count <= 0)
			{
				Utility.ShowMsg("Chưa khởi tạo danh mục nhóm báo cáo", "Thông báo", MessageBoxIcon.Asterisk);
				this.cboNhom.Focus();
				result = false;
			}
			else if (this.txtTenFileMacDinh.Text.Trim() == "")
			{
				Utility.ShowMsg("Chưa nhập tên file chuẩn", "Thông báo", MessageBoxIcon.Asterisk);
				this.txtTenFileMacDinh.Focus();
				this.txtMa.SelectAll();
				result = false;
			}
			else
			{
				if (this.objReport.IsNew)
				{
					SysReport sysReport = new SysReportController().FetchByID(this.txtMa.Text).FirstOrDefault<SysReport>();
					if (sysReport != null)
					{
						Utility.ShowMsg("Mã báo cáo đã tồn tại. Chọn mã khác", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtMa.Focus();
						this.txtMa.SelectAll();
						return false;
					}
				}
				else
				{
					SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(Utility.DoTrim(this.txtMa.Text)).And(SysReport.Columns.MaBaocao).IsNotEqualTo(this.objReport.MaBaocao).ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						Utility.ShowMsg("Mã báo cáo đã tồn tại. Chọn mã khác", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtMa.Focus();
						this.txtMa.SelectAll();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0011966C File Offset: 0x0011786C
		private void InsertData()
		{
			try
			{
				this.objReport.MaBaocao = Utility.DoTrim(this.txtMa.Text);
				this.objReport.MaNhom = this.cboNhom.SelectedValue.ToString();
				this.objReport.TieuDe = Utility.DoTrim(this.txtTieude.Text);
				this.objReport.FileRieng = Utility.DoTrim(this.txtTenFileRieng.Text);
				this.objReport.FileChuan = Utility.DoTrim(this.txtTenFileMacDinh.Text);
				this.objReport.MoTa = Utility.DoTrim(this.txtMoTa.Text);
				this.objReport.NgayTao = new DateTime?(globalVariables.SysDate);
				this.objReport.PrintNumber = new short?(1);
				this.objReport.NguoiTao = globalVariables.UserName;
				this.objReport.IsNew = true;
				this.objReport.Save();
				this.m_enAct = action.Update;
				this.txtMa.Enabled = false;
				DataRow dataRow = this.dt_data.NewRow();
				Utility.FromObjectToDatarow(this.objReport, ref dataRow);
				dataRow["ten_nhombaocao"] = this.cboNhom.Text;
				this.dt_data.Rows.Add(dataRow);
				this.dt_data.AcceptChanges();
				Utility.GonewRowJanus(this.grdList, SysReport.Columns.MaBaocao, this.objReport.MaBaocao);
				if (this.chkThemlientuc.Checked)
				{
					this.ResetControls();
				}
				else
				{
					this.Text = "Cập nhật";
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00119844 File Offset: 0x00117A44
		private void UpdateData()
		{
			try
			{
				new Update(SysReport.Schema).Set(SysReport.Columns.MaBaocao).EqualTo(this.txtMa.Text).Set(SysReport.Columns.MaNhom).EqualTo(this.cboNhom.SelectedValue.ToString()).Set(SysReport.Columns.TieuDe).EqualTo(Utility.DoTrim(this.txtTieude.Text)).Set(SysReport.Columns.FileRieng).EqualTo(Utility.DoTrim(this.txtTenFileRieng.Text)).Set(SysReport.Columns.FileChuan).EqualTo(Utility.DoTrim(this.txtTenFileMacDinh.Text)).Set(SysReport.Columns.MoTa).EqualTo(Utility.DoTrim(this.txtMoTa.Text)).Set(SysReport.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(SysReport.Columns.NguoiSua).EqualTo(globalVariables.UserName).Where(SysReport.Columns.MaBaocao).IsEqualTo(this.objReport.MaBaocao).Execute();
				DataRow dataRow = this.dt_data.Select(SysReport.Columns.MaBaocao + "='" + this.objReport.MaBaocao + "'")[0];
				this.objReport.MaBaocao = Utility.DoTrim(this.txtMa.Text);
				this.objReport.MaNhom = this.cboNhom.SelectedValue.ToString();
				this.objReport.TieuDe = Utility.DoTrim(this.txtTieude.Text);
				this.objReport.FileRieng = Utility.DoTrim(this.txtTenFileRieng.Text);
				this.objReport.FileChuan = Utility.DoTrim(this.txtTenFileMacDinh.Text);
				this.objReport.MoTa = Utility.DoTrim(this.txtMoTa.Text);
				this.objReport.NgayTao = new DateTime?(globalVariables.SysDate);
				this.objReport.NguoiTao = globalVariables.UserName;
				Utility.FromObjectToDatarow(this.objReport, ref dataRow);
				dataRow["ten_nhombaocao"] = this.cboNhom.Text;
				this.dt_data.AcceptChanges();
				Utility.GonewRowJanus(this.grdList, SysReport.Columns.MaBaocao, this.objReport.MaBaocao);
				if (this.chkThemlientuc.Checked)
				{
					this.ResetControls();
				}
				else
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00119AF0 File Offset: 0x00117CF0
		private void ResetControls()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					control.Text = "";
				}
			}
			this.m_enAct = action.Insert;
			this.Text = "Thêm mới";
			this.objReport = new SysReport();
			this.txtMa.Enabled = true;
			this.txtMa.Focus();
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00119BAC File Offset: 0x00117DAC
		private void PerformAction()
		{
			switch (this.m_enAct)
			{
			case action.Insert:
				this.InsertData();
				break;
			case action.Update:
				this.UpdateData();
				break;
			}
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00119BE4 File Offset: 0x00117DE4
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.CheckValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00119C08 File Offset: 0x00117E08
		private void frm_themmoi_baocao_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.F5)
			{
				this.ResetControls();
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00119C8E File Offset: 0x00117E8E
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			this.ResetControls();
		}

		// Token: 0x04000FAE RID: 4014
		public SysReport objReport;

		// Token: 0x04000FAF RID: 4015
		public action m_enAct = action.Insert;

		// Token: 0x04000FB0 RID: 4016
		public GridEX grdList;

		// Token: 0x04000FB1 RID: 4017
		public DataTable dt_data = new DataTable();
	}
}
