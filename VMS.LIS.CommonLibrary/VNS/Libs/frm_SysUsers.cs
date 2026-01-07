using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VMS.LIS.CommonLibrary;
using VMS.LIS.Model;

namespace VNS.Libs
{
	// Token: 0x0200004B RID: 75
	public partial class frm_SysUsers : Form
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00017594 File Offset: 0x00015794
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x000175AB File Offset: 0x000157AB
		public string TenBaoCao { get; set; }

		// Token: 0x060002A1 RID: 673 RVA: 0x000175B4 File Offset: 0x000157B4
		public frm_SysUsers()
		{
			this.InitializeComponent();
			Utility.GetResizeForm(this);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0001760C File Offset: 0x0001580C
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

		// Token: 0x060002A3 RID: 675 RVA: 0x000177D4 File Offset: 0x000159D4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000177E0 File Offset: 0x000159E0
		private void frm_SysUsers_Load(object sender, EventArgs e)
		{
			SysUserCollection sysUserCollection = new Select().From(SysUser.Schema).ExecuteAsCollection<SysUserCollection>();
			Utility.SetDataSourceForDataGridEx(this.grdSysUser, sysUserCollection.ToDataTable(), true, true, "", "");
			SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(this.TenBaoCao).And(SysTrinhky.Columns.ObjectName).IsEqualTo(GlobalVariables.UserName);
			SysTrinhky sysTrinhky = sqlQuery.ExecuteSingle<SysTrinhky>();
			if (sysTrinhky != null)
			{
				this.NoiDung = Utility.sDbnull(sysTrinhky.Trinhky);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0001787C File Offset: 0x00015A7C
		private void frm_SysUsers_ResizeEnd(object sender, EventArgs e)
		{
			Utility.SetResize(this);
		}

		// Token: 0x04000121 RID: 289
		public string FontName = "";

		// Token: 0x04000122 RID: 290
		public string FontSize = "";

		// Token: 0x04000123 RID: 291
		public string FontStyle = "";

		// Token: 0x04000124 RID: 292
		public string NoiDung = "";
	}
}
