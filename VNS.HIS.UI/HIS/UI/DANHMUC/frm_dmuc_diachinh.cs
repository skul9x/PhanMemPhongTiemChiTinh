using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010A RID: 266
	public partial class frm_dmuc_diachinh : Form
	{
		// Token: 0x06001BE0 RID: 7136 RVA: 0x0036D674 File Offset: 0x0036B874
		public frm_dmuc_diachinh()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.grdSurveys.SelectionChanged += this.grdSurveys_SelectionChanged;
			this.grdSurveys.FilterApplied += this.grdSurveys_FilterApplied;
			this.cboSurvery.SelectedIndexChanged += this.cboSurvery_SelectedIndexChanged;
			this.cmdRefresh.Click += this.cmdRefresh_Click;
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x0036D71C File Offset: 0x0036B91C
		private void cmdRefresh_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			globalVariables.gv_dtDmucDiachinh = new Select().From(VDmucDiachinh.Schema).ExecuteDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdSurveys, globalVariables.gv_dtDmucDiachinh, true, true, "1=1", DmucDiachinh.Columns.SttHthi);
			this.cboLoaiDiachinh_SelectedIndexChanged(this.cboLoaiDiachinh, e);
			Utility.DefaultNow(this);
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0036D788 File Offset: 0x0036B988
		private void cboSurvery_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					Utility.WaitNow(this);
					string rowFilter = "1=1";
					globalVariables.gv_dtDmucDiachinh.DefaultView.RowFilter = rowFilter;
					if (this.cboLoaiDiachinh.SelectedIndex - 1 <= 1)
					{
						if (this.cboSurvery.SelectedIndex > 0)
						{
							rowFilter = DmucDiachinh.Columns.MaCha + "='" + this.cboSurvery.SelectedValue.ToString() + "'";
						}
						else
						{
							rowFilter = DmucDiachinh.Columns.LoaiDiachinh + "=" + (this.cboLoaiDiachinh.SelectedIndex - 1).ToString();
						}
					}
					else
					{
						rowFilter = DmucDiachinh.Columns.LoaiDiachinh + "=" + (this.cboLoaiDiachinh.SelectedIndex - 1).ToString();
					}
					globalVariables.gv_dtDmucDiachinh.DefaultView.RowFilter = rowFilter;
				}
			}
			catch
			{
			}
			finally
			{
				if (this.grdSurveys.GetDataRows().Length > 0)
				{
					this.grdSurveys.MoveFirst();
				}
				this.ModifyCommand();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0036D8D0 File Offset: 0x0036BAD0
		private void frm_dmuc_diachinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0036D9B0 File Offset: 0x0036BBB0
		private void frm_dmuc_diachinh_Load(object sender, EventArgs e)
		{
			this.cboLoaiDiachinh.SelectedIndex = 0;
			Utility.SetDataSourceForDataGridEx(this.grdSurveys, globalVariables.gv_dtDmucDiachinh, true, true, "1=1", DmucDiachinh.Columns.SttHthi);
			this.ModifyCommand();
			this.m_blnLoaded = true;
			this.cboLoaiDiachinh_SelectedIndexChanged(this.cboLoaiDiachinh, e);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0036DA04 File Offset: 0x0036BC04
		private void ModifyCommand()
		{
			bool enabled = Utility.isValidGrid(this.grdSurveys);
			this.cmdEdit.Enabled = enabled;
			this.cmdDelete.Enabled = enabled;
			this.cmdPrint.Enabled = enabled;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0036DA48 File Offset: 0x0036BC48
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			if (this.isValidData())
			{
				if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin đang chọn hay không", "Thông báo", true))
				{
					int num = new Delete().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(this.v_Survey_code).Execute();
					if (num > 0)
					{
						this.grdSurveys.CurrentRow.Delete();
						this.grdSurveys.UpdateData();
						this.grdSurveys.Refresh();
						DataRow[] array = globalVariables.gv_dtDmucDiachinh.Select(DmucDiachinh.Columns.MaDiachinh + "='" + this.v_Survey_code + "'");
						if (array.Length > 0)
						{
							globalVariables.gv_dtDmucDiachinh.Rows.Remove(array[0]);
						}
						Utility.ShowMsg("Bạn xóa thông tin địa chính đang chọn thành công", "Thông báo");
					}
					else
					{
						Utility.ShowMsg("Có lỗi trong khi xóa thông tin địa chính", "Thông báo");
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x0036DB54 File Offset: 0x0036BD54
		private bool isValidData()
		{
			this.v_Survey_code = Utility.sDbnull(this.grdSurveys.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
			SqlQuery sqlQuery = new Select().From(DmucNoiKCBBD.Schema).Where(DmucNoiKCBBD.Columns.MaDiachinh).IsEqualTo(this.v_Survey_code);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Mã địa chính đã được sử dụng trong bảng Nơi KCBBD. Bạn không thể xóa", "Thông báo");
				this.grdSurveys.Focus();
				result = false;
			}
			else
			{
				this.v_Survey_code = Utility.sDbnull(this.grdSurveys.GetValue("Survey_Code"), "");
				SqlQuery sqlQuery2 = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.NoicapBhyt).IsEqualTo(this.v_Survey_code);
				if (sqlQuery2.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Mã địa chính đã được sử dụng trong bảng Lượt khám. Bạn không thể xóa", "Thông báo");
					this.grdSurveys.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0036DC53 File Offset: 0x0036BE53
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x0036DC60 File Offset: 0x0036BE60
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new frm_themmoi_diachinh
			{
				grdList = this.grdSurveys,
				em_Action = action.Insert
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x0036DC98 File Offset: 0x0036BE98
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			new frm_themmoi_diachinh
			{
				em_Action = action.Update,
				grdList = this.grdSurveys,
				txtSurveyCode = 
				{
					Text = this.v_Survey_code.ToString(),
					Enabled = false
				}
			}.ShowDialog();
			this.ModifyCommand();
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x0036DCF4 File Offset: 0x0036BEF4
		private void grdSurveys_SelectionChanged(object sender, EventArgs e)
		{
			if (this.grdSurveys.CurrentRow != null)
			{
				this.v_Survey_code = Utility.sDbnull(this.grdSurveys.CurrentRow.Cells[DmucDiachinh.Columns.MaDiachinh].Value, "");
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0036DD45 File Offset: 0x0036BF45
		private void grdSurveys_FilterApplied(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0036DD4F File Offset: 0x0036BF4F
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x0036DD5E File Offset: 0x0036BF5E
		private void grdSurveys_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0036DD61 File Offset: 0x0036BF61
		private void grdSurveys_Leave(object sender, EventArgs e)
		{
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x0036DD64 File Offset: 0x0036BF64
		private void cboLoaiDiachinh_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					this.lbldiachinh.Text = "Chọn " + this.cboLoaiDiachinh.Text + ":";
					if (this.cboLoaiDiachinh.SelectedIndex <= 0)
					{
						DataBinding.BindDataCombox(this.cboSurvery, null, DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh);
						globalVariables.gv_dtDmucDiachinh.DefaultView.RowFilter = "1=1";
						this.lbldiachinh.Enabled = (this.cboSurvery.Enabled = false);
						if (this.grdSurveys.GetDataRows().Length > 0)
						{
							this.grdSurveys.MoveFirst();
						}
						this.ModifyCommand();
					}
					else
					{
						DataRow[] array = globalVariables.gv_dtDmucDiachinh.Select(DmucDiachinh.Columns.LoaiDiachinh + "=" + (this.cboLoaiDiachinh.SelectedIndex - 1).ToString());
						if (this.cboLoaiDiachinh.SelectedIndex - 1 <= 1)
						{
							this.lbldiachinh.Enabled = (this.cboSurvery.Enabled = true);
							if (array.Length > 0)
							{
								DataBinding.BindDataCombox(this.cboSurvery, array.CopyToDataTable<DataRow>(), DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh, "Chọn", true);
							}
							else
							{
								DataBinding.BindDataCombox(this.cboSurvery, null, DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh, "Chọn", true);
							}
							if (array.Length > 0)
							{
								this.cboSurvery_SelectedIndexChanged(this.cboSurvery, e);
							}
						}
						else
						{
							DataBinding.BindDataCombox(this.cboSurvery, null, DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh);
							this.lbldiachinh.Enabled = (this.cboSurvery.Enabled = false);
							if (array.Length > 0)
							{
								this.cboSurvery_SelectedIndexChanged(this.cboSurvery, e);
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x04002DAA RID: 11690
		private bool m_blnLoaded = false;

		// Token: 0x04002DAB RID: 11691
		private string v_Survey_code = "";
	}
}
