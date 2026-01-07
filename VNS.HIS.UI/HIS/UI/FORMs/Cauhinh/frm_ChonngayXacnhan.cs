using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000096 RID: 150
	public partial class frm_ChonngayXacnhan : Form
	{
		// Token: 0x06000B26 RID: 2854 RVA: 0x00169FD4 File Offset: 0x001681D4
		public frm_ChonngayXacnhan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_ChonngayXacnhan_KeyDown;
			this.radCurrentDate.CheckedChanged += this.radCurrentDate_CheckedChanged;
			this.radEditDate.CheckedChanged += this.radEditDate_CheckedChanged;
			this.radRegisterDate.CheckedChanged += this.radRegisterDate_CheckedChanged;
			this.dtCreateDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0016A090 File Offset: 0x00168290
		public void HienthiNhanvien(bool _visible)
		{
			this._hienthinhanvien = _visible;
			this.lblNhanvien.Visible = _visible;
			this.txtNhanvien.Visible = _visible;
			if (this._hienthinhanvien)
			{
				Utility.SetMsg(this.lblNhanvien, this.lblNhanvien.Text, true);
				base.AcceptButton = null;
			}
			if (_visible)
			{
				this.txtNhanvien.Init(THU_VIEN_CHUNG.Laydanhsachnhanvien("ALL"), new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0016A137 File Offset: 0x00168337
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0016A144 File Offset: 0x00168344
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.lblMsg, "", true);
			if (this._hienthinhanvien && Utility.Int32Dbnull(this.txtNhanvien.MyID, -1) <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập " + this.lblNhanvien.Text, true);
				this.txtNhanvien.SelectAll();
				this.txtNhanvien.Focus();
			}
			else
			{
				this.b_Cancel = false;
				this.pdt_InputDate = this.dtCreateDate.Value;
				base.Close();
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0016A1E9 File Offset: 0x001683E9
		private void frm_ChonngayXacnhan_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0016A1EC File Offset: 0x001683EC
		private void radRegisterDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtCreateDate.Value = this.pdt_InputDate;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0016A204 File Offset: 0x00168404
		private void frm_ChonngayXacnhan_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this._hienthinhanvien)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && (e.KeyCode == Keys.A || e.KeyCode == Keys.S))
			{
				this.cmdAccept.PerformClick();
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0016A289 File Offset: 0x00168489
		private void radEditDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtCreateDate.Enabled = this.radEditDate.Checked;
			this.dtCreateDate.Focus();
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0016A2AF File Offset: 0x001684AF
		private void radCurrentDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtCreateDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0016A2C3 File Offset: 0x001684C3
		private void dtCreateDate_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x040013C8 RID: 5064
		public string v_Patient_Code = "";

		// Token: 0x040013C9 RID: 5065
		public DateTime pdt_InputDate = globalVariables.SysDate;

		// Token: 0x040013CA RID: 5066
		public bool b_Cancel = true;

		// Token: 0x040013CB RID: 5067
		public bool _hienthinhanvien = false;
	}
}
