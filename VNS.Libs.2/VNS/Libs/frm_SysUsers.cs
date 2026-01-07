using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x020000A1 RID: 161
	public partial class frm_SysUsers : Form
	{
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00026A30 File Offset: 0x00024C30
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x00026A47 File Offset: 0x00024C47
		public string TenBaoCao { get; set; }

		// Token: 0x060006EF RID: 1775 RVA: 0x00026A50 File Offset: 0x00024C50
		public frm_SysUsers()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			Utility.GetResizeForm(this);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00026AB0 File Offset: 0x00024CB0
		private void cmdUpdateAllUser_Click(object sender, EventArgs e)
		{
			if (this.grdSysUser.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn thông tin trên lưới thực hiện ", "Thông báo");
			}
			else
			{
				try
				{
					if (this.chkOverUser.Checked)
					{
						foreach (GridEXRow gridEXRow in this.grdSysUser.GetCheckedRows())
						{
							new Delete().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.TenBaoCao).And(SysTrinhky.Columns.ObjectName).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[SysUser.Columns.PkSuid].Value, "")).Execute();
						}
					}
					foreach (GridEXRow gridEXRow in this.grdSysUser.GetCheckedRows())
					{
						SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.TenBaoCao).And(SysTrinhky.Columns.ObjectName).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[SysUser.Columns.PkSuid].Value, ""));
						if (sqlQuery.GetRecordCount() <= 0)
						{
							SysTrinhky.Insert(this.TenBaoCao, Utility.sDbnull(gridEXRow.Cells[SysUser.Columns.PkSuid].Value, ""), this.NoiDung);
						}
					}
					Utility.ShowMsg("Bạn thực hiện thành công", "Thông báo thành công");
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00026C78 File Offset: 0x00024E78
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00026C84 File Offset: 0x00024E84
		private void frm_SysUsers_Load(object sender, EventArgs e)
		{
			SysUserCollection sysUserCollection = new Select().From(SysUser.Schema).ExecuteAsCollection<SysUserCollection>();
			Utility.SetDataSourceForDataGridEx(this.grdSysUser, sysUserCollection.ToDataTable(), true, true, "", "");
			SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.TenBaoCao).And(SysTrinhky.Columns.ObjectName).IsEqualTo(globalVariables.UserName);
			SysTrinhky sysTrinhky = sqlQuery.ExecuteSingle<SysTrinhky>();
			if (sysTrinhky != null)
			{
				this.NoiDung = Utility.sDbnull(sysTrinhky.Trinhky);
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00026D20 File Offset: 0x00024F20
		private void frm_SysUsers_ResizeEnd(object sender, EventArgs e)
		{
			Utility.SetResize(this);
		}

		// Token: 0x040003C9 RID: 969
		public string FontName = "";

		// Token: 0x040003CA RID: 970
		public string FontSize = "";

		// Token: 0x040003CB RID: 971
		public string FontStyle = "";

		// Token: 0x040003CC RID: 972
		public string NoiDung = "";
	}
}
