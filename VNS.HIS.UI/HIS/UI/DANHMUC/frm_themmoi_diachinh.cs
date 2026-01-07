using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000109 RID: 265
	public partial class frm_themmoi_diachinh : Form
	{
		// Token: 0x06001BCD RID: 7117 RVA: 0x0036BCAC File Offset: 0x00369EAC
		public frm_themmoi_diachinh()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtSurveyName.LostFocus += this.txtSurveyName_LostFocus;
			this.cboSurveyType.SelectedIndexChanged += this.cboSurveyType_SelectedIndexChanged;
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x0036BD20 File Offset: 0x00369F20
		private void cboSurveyType_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					DataRow[] array = globalVariables.gv_dtDmucDiachinh.Select(DmucDiachinh.Columns.LoaiDiachinh + "=" + (this.cboSurveyType.SelectedIndex - 1).ToString());
					if (this.cboSurveyType.SelectedIndex > 0)
					{
						this.cboDiachinhcaptren.Enabled = (this.lblCaptren.Enabled = true);
						if (array.Length > 0)
						{
							DataBinding.BindDataCombox(this.cboDiachinhcaptren, array.CopyToDataTable<DataRow>(), DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh, "Chọn", true);
						}
						else
						{
							DataBinding.BindDataCombox(this.cboDiachinhcaptren, null, DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh, "Chọn", true);
						}
					}
					else
					{
						DataBinding.BindDataCombox(this.cboDiachinhcaptren, null, DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh);
						this.cboDiachinhcaptren.Enabled = (this.lblCaptren.Enabled = false);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x0036BE40 File Offset: 0x0036A040
		private void txtSurveyName_LostFocus(object sender, EventArgs e)
		{
			this.txtSurveyName.Text = Utility.chuanhoachuoi(this.txtSurveyName.Text);
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0036BE5F File Offset: 0x0036A05F
		private void IntialData()
		{
			this.cboSurveyType.SelectedIndex = 0;
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x0036BE6F File Offset: 0x0036A06F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x0036BE79 File Offset: 0x0036A079
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x0036BE84 File Offset: 0x0036A084
		private void frm_themmoi_diachinh_Load(object sender, EventArgs e)
		{
			this.m_blnLoaded = true;
			if (this.em_Action == action.Update)
			{
				this.GetData();
			}
			this.cboSurveyType_SelectedIndexChanged(this.cboSurveyType, new EventArgs());
			this.MofifyCommand();
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x0036BECC File Offset: 0x0036A0CC
		private void frm_themmoi_diachinh_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001BD5 RID: 7125 RVA: 0x0036BF54 File Offset: 0x0036A154
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				if (this.isValidData())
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

		// Token: 0x06001BD6 RID: 7126 RVA: 0x0036BFA4 File Offset: 0x0036A1A4
		private bool isValidData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtSurveyCode, "Bạn phải nhập mã địa chính");
				this.txtSurveyCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtSurveyName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtSurveyName, "Bạn phải nhập tên địa chính");
				this.txtSurveyName.Focus();
				result = false;
			}
			else
			{
				if (this.cboDiachinhcaptren.Enabled)
				{
					if (this.cboDiachinhcaptren.SelectedIndex <= 0)
					{
						Utility.SetMsgError(this.errorProvider3, this.cboDiachinhcaptren, "Bạn phải chọn kiểu địa chính");
						this.cboDiachinhcaptren.Focus();
						return false;
					}
				}
				SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(this.txtSurveyCode.Text);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã địa chính, Yêu cầu nhập lại");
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

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0036C0E0 File Offset: 0x0036A2E0
		private bool InValiUpdateData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtSurveyCode, "Bạn phải nhập mã địa chính");
				this.txtSurveyCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtSurveyName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtSurveyName, "Bạn phải nhập tên địa chính");
				this.txtSurveyName.Focus();
				result = false;
			}
			else
			{
				if (this.cboDiachinhcaptren.Enabled)
				{
					if (this.cboDiachinhcaptren.SelectedIndex <= 0)
					{
						Utility.SetMsgError(this.errorProvider3, this.cboDiachinhcaptren, "Bạn phải chọn kiểu địa chính");
						this.cboDiachinhcaptren.Focus();
						return false;
					}
				}
				SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.TenDiachinh).IsEqualTo(this.txtSurveyName.Text).And(DmucDiachinh.Columns.MaDiachinh).IsNotEqualTo(this.txtSurveyCode.Text);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Đã tồn tại tên địa chính, Yêu cầu nhập lại");
					this.txtSurveyName.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x0036C238 File Offset: 0x0036A438
		private void PerformActionInsert()
		{
			DmucDiachinh.Insert(this.txtSurveyCode.Text, this.txtSurveyName.Text, (this.cboDiachinhcaptren.Enabled && this.cboDiachinhcaptren.SelectedIndex > 0) ? Utility.sDbnull(this.cboDiachinhcaptren.SelectedValue, "") : "", new short?(Utility.Int16Dbnull(this.txtIntOrder.Text, "")), new byte?(Convert.ToByte(this.cboSurveyType.SelectedIndex)), this.txtsDesc.Text);
			DataRow dataRow = globalVariables.gv_dtDmucDiachinh.NewRow();
			dataRow[DmucDiachinh.Columns.MaDiachinh] = this.txtSurveyCode.Text;
			dataRow[DmucDiachinh.Columns.TenDiachinh] = Utility.sDbnull(this.txtSurveyName.Text, "");
			dataRow[DmucDiachinh.Columns.MaCha] = ((this.cboDiachinhcaptren.Enabled && this.cboDiachinhcaptren.SelectedIndex > 0) ? Utility.sDbnull(this.cboDiachinhcaptren.SelectedValue, "") : "");
			dataRow[DmucDiachinh.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
			dataRow[DmucDiachinh.Columns.LoaiDiachinh] = Convert.ToByte(this.cboSurveyType.SelectedIndex);
			dataRow["ten_loaidiachinh"] = Utility.getTenloaiDiachinh(this.cboSurveyType.SelectedIndex);
			dataRow["ten_diachinh_captren"] = Utility.sDbnull(this.cboDiachinhcaptren.Text, "");
			dataRow[DmucDiachinh.Columns.SttHthi] = Utility.Int16Dbnull(this.txtIntOrder.Text, "0");
			globalVariables.gv_dtDmucDiachinh.Rows.Add(dataRow);
			if (this.grdList != null)
			{
				Utility.GotoNewRowJanus(this.grdList, DmucDiachinh.Columns.MaDiachinh, this.txtSurveyCode.Text);
			}
			base.Close();
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x0036C444 File Offset: 0x0036A644
		private void PerformActionUpdate()
		{
			new Update(DmucDiachinh.Schema).Set(DmucDiachinh.TenDiachinhColumn).EqualTo(this.txtSurveyName.Text).Set(DmucDiachinh.LoaiDiachinhColumn).EqualTo(Convert.ToByte(this.cboSurveyType.SelectedIndex)).Set(DmucDiachinh.MaChaColumn).EqualTo((this.cboDiachinhcaptren.Enabled && this.cboDiachinhcaptren.SelectedIndex > 0) ? Utility.sDbnull(this.cboDiachinhcaptren.SelectedValue, "") : "").Set(DmucDiachinh.MotaThemColumn).EqualTo(this.txtsDesc.Text).Where(DmucDiachinh.MaDiachinhColumn).IsEqualTo(Utility.sDbnull(this.txtSurveyCode.Text, "-1")).Execute();
			DataRow[] array = globalVariables.gv_dtDmucDiachinh.Select(DmucDiachinh.Columns.MaDiachinh + "='" + Utility.sDbnull(this.txtSurveyCode.Text, -1) + "'");
			if (array.GetLength(0) > 0)
			{
				array[0][DmucDiachinh.Columns.MaDiachinh] = this.txtSurveyCode.Text;
				array[0][DmucDiachinh.Columns.TenDiachinh] = Utility.sDbnull(this.txtSurveyName.Text, "");
				array[0][DmucDiachinh.Columns.MaCha] = ((this.cboDiachinhcaptren.Enabled && this.cboDiachinhcaptren.SelectedIndex > 0) ? Utility.sDbnull(this.cboDiachinhcaptren.SelectedValue, "") : "");
				array[0][DmucDiachinh.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
				array[0][DmucDiachinh.Columns.LoaiDiachinh] = Convert.ToByte(this.cboSurveyType.SelectedIndex);
				array[0]["ten_loaidiachinh"] = Utility.getTenloaiDiachinh(this.cboSurveyType.SelectedIndex);
				array[0]["ten_diachinh_captren"] = Utility.sDbnull(this.cboDiachinhcaptren.Text, "");
				array[0][DmucDiachinh.Columns.SttHthi] = Utility.Int16Dbnull(this.txtIntOrder.Text, "0");
			}
			base.Close();
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0036C6A8 File Offset: 0x0036A8A8
		private void GetData()
		{
			DmucDiachinh dmucDiachinh = ReadOnlyRecord<DmucDiachinh>.FetchByID(Utility.sDbnull(this.txtSurveyCode.Text, ""));
			if (dmucDiachinh != null)
			{
				this.txtsDesc.Text = dmucDiachinh.MotaThem;
				this.txtSurveyCode.Text = dmucDiachinh.MaDiachinh;
				this.txtSurveyName.Text = dmucDiachinh.TenDiachinh;
				this.cboDiachinhcaptren.Enabled = (this.lblCaptren.Enabled = (dmucDiachinh.LoaiDiachinh <= 1));
				this.txtIntOrder.Value = Utility.DecimaltoDbnull(dmucDiachinh.SttHthi, 0);
				this.cboSurveyType.SelectedIndex = (int)dmucDiachinh.LoaiDiachinh.Value;
				this.cboDiachinhcaptren.Enabled = (this.lblCaptren.Enabled = (this.cboSurveyType.SelectedIndex > 0));
				if (this.cboDiachinhcaptren.Enabled)
				{
					this.cboDiachinhcaptren.SelectedIndex = Utility.GetSelectedIndex(this.cboDiachinhcaptren, Utility.sDbnull(dmucDiachinh.MaCha, ""));
				}
			}
			this.txtSurveyCode.Enabled = false;
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x0036C7F8 File Offset: 0x0036A9F8
		private void MofifyCommand()
		{
			if (string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtSurveyCode, "Bạn phải nhập mã đia chính");
				this.txtSurveyCode.Focus();
			}
			if (string.IsNullOrEmpty(this.txtSurveyName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtSurveyName, "Bạn phải nhập tên địa chính");
			}
			if (this.cboDiachinhcaptren.Enabled)
			{
				if (this.cboDiachinhcaptren.SelectedIndex <= 0)
				{
					Utility.SetMsgError(this.errorProvider3, this.cboDiachinhcaptren, "Bạn phải chọn đơn vị địa chính cấp trên");
				}
			}
			if (this.em_Action == action.Insert)
			{
				if (this.cboDiachinhcaptren.Enabled)
				{
					this.txtIntOrder.Value = ++Utility.DecimaltoDbnull(new Select(new Aggregate[]
					{
						Aggregate.Max(DmucDiachinh.Columns.SttHthi)
					}).From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(0).ExecuteScalar());
				}
				else
				{
					this.txtIntOrder.Value = ++Utility.DecimaltoDbnull(new Select(new Aggregate[]
					{
						Aggregate.Max(DmucDiachinh.Columns.SttHthi)
					}).From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(1).ExecuteScalar());
				}
			}
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0036C982 File Offset: 0x0036AB82
		private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0036C98C File Offset: 0x0036AB8C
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

		// Token: 0x04002D92 RID: 11666
		private bool m_blnLoaded = false;

		// Token: 0x04002D93 RID: 11667
		public action em_Action = action.Insert;

		// Token: 0x04002D94 RID: 11668
		public GridEX grdList;

		// Token: 0x04002D95 RID: 11669
		private Query _QuerySurvey = DmucDiachinh.CreateQuery();
	}
}
