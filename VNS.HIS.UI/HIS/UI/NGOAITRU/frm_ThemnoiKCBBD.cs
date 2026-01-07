using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000FA RID: 250
	public partial class frm_ThemnoiKCBBD : Form
	{
		// Token: 0x06001A66 RID: 6758 RVA: 0x00341D0C File Offset: 0x0033FF0C
		public frm_ThemnoiKCBBD()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.Load += this.frm_ThemnoiKCBBD_Load;
			this.txtMaThanhPho.TextChanged += this.txtMaThanhPho_TextChanged;
			base.KeyDown += this.frm_ThemnoiKCBBD_KeyDown;
			this.txtTen.KeyDown += this.txtTen_KeyDown;
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00341D98 File Offset: 0x0033FF98
		private void txtMaThanhPho_TextChanged(object sender, EventArgs e)
		{
			DataRow[] array = this.m_dtDataThanhPho.Select("ma_diachinh='" + this.txtMaThanhPho.Text.Trim() + "'");
			if (array.Length > 0)
			{
				this.txtTenThanhPho.Text = Utility.sDbnull(array[0]["ten_diachinh"], "");
			}
			else
			{
				this.txtTenThanhPho.Text = "";
			}
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x00341E14 File Offset: 0x00340014
		private void txtTen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtTen.Text.Trim() != "")
			{
				this.cmdAccept_Click(this.cmdAccept, new EventArgs());
			}
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x00341E68 File Offset: 0x00340068
		private void frm_ThemnoiKCBBD_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x00341E8E File Offset: 0x0034008E
		private void frm_ThemnoiKCBBD_Load(object sender, EventArgs e)
		{
			this.txtTen.Focus();
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x00341E9D File Offset: 0x0034009D
		public void SetInfor(string MA, string NOI_CAP)
		{
			this.txtMa.Text = MA;
			this.txtMaThanhPho.Text = NOI_CAP;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00341EBC File Offset: 0x003400BC
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			try
			{
				QueryCommand queryCommand = DmucNoiKCBBD.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = string.Concat(new string[]
				{
					"Select * from dmuc_noiKCBBD WHERE ma_kcbbd='",
					this.txtMa.Text,
					"' AND ma_diachinh='",
					this.txtMaThanhPho.Text.Trim(),
					"'"
				});
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					new DmucNoiKCBBD
					{
						MaDiachinh = this.txtMaThanhPho.Text.Trim(),
						MaKcbbd = this.txtMa.Text.Trim(),
						TenKcbbd = this.txtTen.Text.Trim(),
						SttHthi = new short?(9999),
						IsNew = true
					}.Save();
					base.DialogResult = DialogResult.OK;
					base.Close();
				}
				else
				{
					Utility.ShowMsg(string.Format("Mã {0}: đang thuộc về nơi KCBBĐ {1}. Mời bạn kiểm tra lại", this.txtMa, Utility.sDbnull(dataTable.Rows[0]["ten_kcbbd"].ToString(), "")));
					this.txtMa.Focus();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x00342040 File Offset: 0x00340240
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x04002B29 RID: 11049
		public DataTable m_dtDataThanhPho = new DataTable();
	}
}
