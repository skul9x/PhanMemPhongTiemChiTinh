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
	// Token: 0x0200006B RID: 107
	public partial class frm_SysUsers : Form
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0001BE00 File Offset: 0x0001A000
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0001BE17 File Offset: 0x0001A017
		public string TenBaoCao { get; set; }

		// Token: 0x060002FD RID: 765 RVA: 0x0001BE20 File Offset: 0x0001A020
		public frm_SysUsers()
		{
			this.InitializeComponent();
			Utility.loadIconToForm(this);
			Utility.GetResizeForm(this);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001BE80 File Offset: 0x0001A080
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

		// Token: 0x060002FF RID: 767 RVA: 0x0001C048 File Offset: 0x0001A248
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0001C054 File Offset: 0x0001A254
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

		// Token: 0x06000301 RID: 769 RVA: 0x0001C0F0 File Offset: 0x0001A2F0
		private void frm_SysUsers_ResizeEnd(object sender, EventArgs e)
		{
			Utility.SetResize(this);
		}

		// Token: 0x04000299 RID: 665
		public string FontName = "";

		// Token: 0x0400029A RID: 666
		public string FontSize = "";

		// Token: 0x0400029B RID: 667
		public string FontStyle = "";

		// Token: 0x0400029C RID: 668
		public string NoiDung = "";
	}
}
