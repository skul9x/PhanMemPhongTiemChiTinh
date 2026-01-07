using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000127 RID: 295
	public partial class frm_DM_ConfigPaymentPrint : Form
	{
		// Token: 0x06001F59 RID: 8025 RVA: 0x003D5159 File Offset: 0x003D3359
		public frm_DM_ConfigPaymentPrint()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x003D5184 File Offset: 0x003D3384
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x003D518E File Offset: 0x003D338E
		private void frm_DM_ConfigPaymentPrint_Load(object sender, EventArgs e)
		{
			this.LoadListPrint();
			this.IntitalData();
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x003D51A0 File Offset: 0x003D33A0
		private void IntitalData()
		{
			SysUserPrinter sysUserPrinter = ReadOnlyRecord<SysUserPrinter>.FetchByID(globalVariables.UserName);
			if (sysUserPrinter != null)
			{
				this.txtQuantity.Value = Utility.Int32Dbnull(sysUserPrinter.PagerCopy, 1);
				this.txtLapBangKe.Text = sysUserPrinter.CreatedBy;
				this.txtGiamdinhbaohiem.Text = sysUserPrinter.InsuranceBy;
				this.txtDaidienkhamchuabenh.Text = sysUserPrinter.HospitalBy;
				this.txtKetoan.Text = sysUserPrinter.InsuranceBy;
				this.cboListPrint.SelectedIndex = Utility.GetSelectedIndex(this.cboListPrint, sysUserPrinter.PrinterName);
			}
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x003D5250 File Offset: 0x003D3450
		private void LoadListPrint()
		{
			foreach (object obj in PrinterSettings.InstalledPrinters)
			{
				string item = (string)obj;
				this.ListPrinter.Add(item);
			}
			this.cboListPrint.DataSource = this.ListPrinter;
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x003D52D0 File Offset: 0x003D34D0
		private void cmdSave_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new Select().From(SysUserPrinter.Schema).Where(SysUserPrinter.Columns.SysUserName).IsEqualTo(globalVariables.UserName);
			if (sqlQuery.GetRecordCount() <= 0)
			{
				new SysUserPrinterController().Insert(globalVariables.UserName, new int?(this.txtQuantity.Value), Utility.sDbnull(this.cboListPrint.Text, ""), this.txtKetoan.Text, this.txtLapBangKe.Text, this.txtGiamdinhbaohiem.Text, this.txtDaidienkhamchuabenh.Text);
			}
			else
			{
				new Update(SysUserPrinter.Schema).Set(SysUserPrinter.Columns.PrinterName).EqualTo(this.cboListPrint.Text).Set(SysUserPrinter.Columns.CreatedBy).EqualTo(this.txtLapBangKe.Text).Set(SysUserPrinter.Columns.AccountName).EqualTo(this.txtKetoan.Text).Set(SysUserPrinter.Columns.InsuranceBy).EqualTo(this.txtGiamdinhbaohiem.Text).Set(SysUserPrinter.Columns.HospitalBy).EqualTo(this.txtDaidienkhamchuabenh.Text).Set(SysUserPrinter.Columns.PagerCopy).EqualTo(Utility.Int32Dbnull(this.txtQuantity.Text, 1)).Where(SysUserPrinter.Columns.SysUserName).IsEqualTo(globalVariables.UserName).Execute();
			}
			Utility.ShowMsg("Bạn cập nhập thông tin thành công", "Thông báo");
			base.Close();
		}

		// Token: 0x04003305 RID: 13061
		private List<string> ListPrinter = new List<string>();
	}
}
