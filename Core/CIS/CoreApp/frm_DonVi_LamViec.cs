using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace CIS.CoreApp
{
	// Token: 0x02000013 RID: 19
	public partial class frm_DonVi_LamViec : Form
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000B3E3 File Offset: 0x000095E3
		public frm_DonVi_LamViec()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000B403 File Offset: 0x00009603
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000B410 File Offset: 0x00009610
		private void frm_DonVi_LamViec_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000B47C File Offset: 0x0000967C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo("LIS");
			if (sqlQuery.GetRecordCount() <= 0)
			{
				new SysManagementUnit
				{
					PkSBranchID = "LIS",
					SName = this.txtDonVi.Text,
					SParentBranchName = this.txtDonViCapTren.Text,
					SAddress = this.txtDiaChi.Text,
					SPhone = this.txtDienThoai.Text,
					IsNew = true
				}.Save();
			}
			else
			{
				SysManagementUnit sysManagementUnit = new SysManagementUnit();
				sysManagementUnit.MarkOld();
				sysManagementUnit.IsLoaded = true;
				sysManagementUnit.PkSBranchID = "LIS";
				sysManagementUnit.SName = this.txtDonVi.Text;
				sysManagementUnit.SParentBranchName = this.txtDonViCapTren.Text;
				sysManagementUnit.SAddress = this.txtDiaChi.Text;
				sysManagementUnit.SPhone = this.txtDienThoai.Text;
				sysManagementUnit.Save();
			}
			Utility.ShowMsg("Bạn thực hiện lưu thành công", "Thông báo");
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000B5AC File Offset: 0x000097AC
		private void GetData()
		{
			SqlQuery sqlQuery = new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo("LIS");
			SysManagementUnit sysManagementUnit = sqlQuery.ExecuteSingle<SysManagementUnit>();
			if (sysManagementUnit != null)
			{
				this.txtDiaChi.Text = sysManagementUnit.SAddress;
				this.txtDienThoai.Text = sysManagementUnit.SPhone;
				this.txtDonViCapTren.Text = sysManagementUnit.SParentBranchName;
				this.txtDonVi.Text = sysManagementUnit.SName;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000B637 File Offset: 0x00009837
		private void frm_DonVi_LamViec_Load(object sender, EventArgs e)
		{
			this.GetData();
		}
	}
}
