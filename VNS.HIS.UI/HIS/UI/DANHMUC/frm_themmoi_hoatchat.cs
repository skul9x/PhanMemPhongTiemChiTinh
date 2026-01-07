using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200006D RID: 109
	public partial class frm_themmoi_hoatchat : Form
	{
		// Token: 0x06000747 RID: 1863 RVA: 0x00100344 File Offset: 0x000FE544
		public frm_themmoi_hoatchat()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtSurveyName.LostFocus += this.txtSurveyName_LostFocus;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x001003A0 File Offset: 0x000FE5A0
		private void txtSurveyName_LostFocus(object sender, EventArgs e)
		{
			this.txtSurveyName.Text = Utility.chuanhoachuoi(this.txtSurveyName.Text);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x001003BF File Offset: 0x000FE5BF
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x001003C9 File Offset: 0x000FE5C9
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x001003D4 File Offset: 0x000FE5D4
		private void frm_themmoi_hoatchat_Load(object sender, EventArgs e)
		{
			this.m_blnLoaded = true;
			if (this.em_Action == action.Update)
			{
				this.GetData();
			}
			this.MofifyCommand();
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00100408 File Offset: 0x000FE608
		private void frm_themmoi_hoatchat_KeyDown(object sender, KeyEventArgs e)
		{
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
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.ClearControl();
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00100490 File Offset: 0x000FE690
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				if (this.IsValidData())
				{
					this.PerformActionInsert();
				}
				break;
			case action.Update:
				if (this.InValiUpdateData())
				{
					this.PerformActionUpdate();
				}
				break;
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x001004E0 File Offset: 0x000FE6E0
		private bool IsValidData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtSurveyCode, "Bạn phải nhập mã hoạt chất");
				this.txtSurveyCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtSurveyName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtSurveyName, "Bạn phải nhập tên hoạt chất");
				this.txtSurveyName.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucHoatchat.Schema).Where(DmucHoatchat.Columns.TenHoatchat).IsEqualTo(this.txtSurveyName.Text);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã hoạt chất, Yêu cầu nhập lại");
					this.txtSurveyCode.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x001005CC File Offset: 0x000FE7CC
		private bool InValiUpdateData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtSurveyCode, "Bạn phải nhập mã hoạt chất");
				this.txtSurveyCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtSurveyName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtSurveyName, "Bạn phải nhập tên hoạt chất");
				this.txtSurveyName.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00100660 File Offset: 0x000FE860
		private void PerformActionInsert()
		{
			DmucHoatchat.Insert(this.txtSurveyCode.Text, this.txtSurveyName.Text, new int?(Utility.Int32Dbnull(this.txtsoluong.Value)), this.txtsDesc.Text, new int?(Utility.Int32Dbnull(this.txtIntOrder.Value)), new byte?(Utility.ByteDbnull(this.chktrangthai.Checked)), new DateTime?(globalVariables.SysDate), globalVariables.UserName, null, null);
			DataRow dataRow = this.dthoatchat.NewRow();
			dataRow[DmucHoatchat.Columns.IdHoatchat] = Utility.Int16Dbnull(this._QuerySurvey.GetMax(DmucHoatchat.Columns.IdHoatchat), -1);
			dataRow[DmucHoatchat.Columns.MaHoatchat] = this.txtSurveyCode.Text;
			dataRow[DmucHoatchat.Columns.TenHoatchat] = Utility.sDbnull(this.txtSurveyName.Text, "");
			dataRow[DmucHoatchat.Columns.GhiChu] = Utility.sDbnull(this.txtsDesc.Text, "");
			dataRow[DmucHoatchat.Columns.SttHienthi] = Utility.Int32Dbnull(this.txtIntOrder.Text, "0");
			dataRow[DmucHoatchat.Columns.SoHoatchat] = Utility.Int32Dbnull(this.txtsoluong.Text, "0");
			dataRow[DmucHoatchat.Columns.NguoiTao] = Utility.sDbnull(globalVariables.UserName, "");
			dataRow[DmucHoatchat.Columns.NgayTao] = Utility.sDbnull(globalVariables.SysDate, "");
			this.dthoatchat.Rows.Add(dataRow);
			if (this.grdList != null)
			{
				Utility.GotoNewRowJanus(this.grdList, DmucHoatchat.Columns.IdHoatchat, this.txtidhoatchat.Text);
			}
			base.Close();
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00100858 File Offset: 0x000FEA58
		private void PerformActionUpdate()
		{
			new Update(DmucHoatchat.Schema).Set(DmucHoatchat.TenHoatchatColumn).EqualTo(this.txtSurveyName.Text).Set(DmucHoatchat.SoHoatchatColumn).EqualTo(Utility.Int32Dbnull(this.txtsoluong.Value)).Set(DmucHoatchat.SttHienthiColumn).EqualTo(Utility.Int32Dbnull(this.txtIntOrder.Value)).Set(DmucHoatchat.MaHoatchatColumn).EqualTo(this.txtSurveyCode.Text.Trim()).Set(DmucHoatchat.GhiChuColumn).EqualTo(this.txtsDesc.Text).Set(DmucHoatchat.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(DmucHoatchat.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(DmucHoatchat.Columns.TrangThai).EqualTo(this.chktrangthai.Checked).Where(DmucHoatchat.IdHoatchatColumn).IsEqualTo(Utility.Int32Dbnull(this.txtidhoatchat.Text, -1)).Execute();
			DataRow[] array = this.dthoatchat.Select(string.Concat(new object[]
			{
				DmucHoatchat.Columns.IdHoatchat,
				"='",
				Utility.Int32Dbnull(this.txtidhoatchat.Text, -1),
				"'"
			}));
			if (array.GetLength(0) > 0)
			{
				array[0][DmucHoatchat.Columns.MaHoatchat] = this.txtSurveyCode.Text;
				array[0][DmucHoatchat.Columns.TenHoatchat] = Utility.sDbnull(this.txtSurveyName.Text, "");
				array[0][DmucHoatchat.Columns.SttHienthi] = Utility.Int32Dbnull(this.txtIntOrder.Value);
				array[0][DmucHoatchat.Columns.SoHoatchat] = Utility.Int32Dbnull(this.txtsoluong.Value);
				array[0][DmucHoatchat.Columns.GhiChu] = Utility.sDbnull(this.txtsDesc.Text, "");
				array[0][DmucHoatchat.Columns.TrangThai] = Utility.Int32Dbnull(this.chktrangthai.Checked);
				array[0][DmucHoatchat.Columns.NguoiSua] = Utility.sDbnull(globalVariables.UserName, "");
				array[0][DmucHoatchat.Columns.NgaySua] = Utility.sDbnull(globalVariables.SysDate, "");
			}
			base.Close();
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00100B14 File Offset: 0x000FED14
		private void GetData()
		{
			DmucHoatchat dmucHoatchat = ReadOnlyRecord<DmucHoatchat>.FetchByID(Utility.sDbnull(this.txtidhoatchat.Text, ""));
			if (dmucHoatchat != null)
			{
				this.txtsDesc.Text = dmucHoatchat.GhiChu;
				this.txtSurveyCode.Text = dmucHoatchat.MaHoatchat;
				this.txtSurveyName.Text = dmucHoatchat.TenHoatchat;
				this.txtsoluong.Value = Utility.Int32Dbnull(dmucHoatchat.SoHoatchat, 0);
				this.txtIntOrder.Value = Utility.DecimaltoDbnull(dmucHoatchat.SttHienthi, 0);
				this.chktrangthai.Checked = Utility.Byte2Bool(dmucHoatchat.TrangThai);
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00100BE0 File Offset: 0x000FEDE0
		private void MofifyCommand()
		{
			if (string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtSurveyCode, "Bạn phải nhập mã hoạt chất");
				this.txtSurveyCode.Focus();
			}
			if (string.IsNullOrEmpty(this.txtSurveyName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtSurveyName, "Bạn phải nhập tên hoạt chất");
			}
			if (this.em_Action == action.Insert)
			{
				this.txtIntOrder.Value = Utility.Int32Dbnull(new Select(new Aggregate[]
				{
					Aggregate.Max(DmucHoatchat.Columns.SttHienthi)
				}).From(DmucHoatchat.Schema).ExecuteScalar()) + 1;
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00100CAD File Offset: 0x000FEEAD
		private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00100CB8 File Offset: 0x000FEEB8
		private void ClearControl()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				this.em_Action = action.Insert;
				this.txtSurveyCode.Focus();
			}
		}

		// Token: 0x04000E00 RID: 3584
		private bool m_blnLoaded = false;

		// Token: 0x04000E01 RID: 3585
		public action em_Action = action.Insert;

		// Token: 0x04000E02 RID: 3586
		public GridEX grdList;

		// Token: 0x04000E03 RID: 3587
		private Query _QuerySurvey = DmucHoatchat.CreateQuery();

		// Token: 0x04000E04 RID: 3588
		public DataTable dthoatchat;
	}
}
