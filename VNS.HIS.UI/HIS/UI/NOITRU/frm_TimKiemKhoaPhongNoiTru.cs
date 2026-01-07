using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E9 RID: 233
	public partial class frm_TimKiemKhoaPhongNoiTru : Form
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x002C85D0 File Offset: 0x002C67D0
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x002C85E7 File Offset: 0x002C67E7
		public int IdKhoaphong { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x002C85F0 File Offset: 0x002C67F0
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x002C8607 File Offset: 0x002C6807
		public string SearchName { get; set; }

		// Token: 0x0600167A RID: 5754 RVA: 0x002C8610 File Offset: 0x002C6810
		public frm_TimKiemKhoaPhongNoiTru()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x002C866A File Offset: 0x002C686A
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x002C8674 File Offset: 0x002C6874
		private void cmdChapNhan_Click(object sender, EventArgs e)
		{
			this.AcceptData();
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x002C8680 File Offset: 0x002C6880
		private void AcceptData()
		{
			if (this.grdKhoaNoiTru.CurrentRow != null)
			{
				this.IdKhoaphong = Utility.Int32Dbnull(this.grdKhoaNoiTru.GetValue(DmucKhoaphong.Columns.IdKhoaphong));
				this.MaKhoaphong = Utility.sDbnull(this.grdKhoaNoiTru.GetValue(DmucKhoaphong.Columns.MaKhoaphong));
				this.b_Cancel = true;
				base.Close();
			}
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x002C86E8 File Offset: 0x002C68E8
		private void frm_TimKiemKhoaPhongNoiTru_Load(object sender, EventArgs e)
		{
			this.m_dtkhoanoitru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0, this.idkhoaloaibo);
			Utility.SetDataSourceForDataGridEx(this.grdKhoaNoiTru, this.m_dtkhoanoitru, true, true, this._rowFilter, "");
			if (this.IdKhoaphong > 0)
			{
				Utility.GonewRowJanus(this.grdKhoaNoiTru, DmucKhoaphong.Columns.IdKhoaphong, this.IdKhoaphong.ToString());
			}
			this.txtTimKiem.Text = Utility.sDbnull(this.SearchName);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x002C8774 File Offset: 0x002C6974
		private void grdKhoaNoiTru_DoubleClick(object sender, EventArgs e)
		{
			this.AcceptData();
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x002C8780 File Offset: 0x002C6980
		private void txtTimKiem_TextChanged(object sender, EventArgs e)
		{
			string rowFilter = "1=1";
			try
			{
				rowFilter = string.Concat(new string[]
				{
					"ma_khoaphong like '%",
					Utility.DoTrim(this.txtTimKiem.Text),
					"%' OR ten_khoaphong like '%",
					Utility.DoTrim(this.txtTimKiem.Text),
					"%'"
				});
			}
			catch (Exception ex)
			{
				rowFilter = "1=2";
			}
			finally
			{
				this.m_dtkhoanoitru.DefaultView.RowFilter = "1=1";
				this.m_dtkhoanoitru.DefaultView.RowFilter = rowFilter;
				this.m_dtkhoanoitru.AcceptChanges();
				this.grdKhoaNoiTru.MoveFirst();
			}
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x002C8854 File Offset: 0x002C6A54
		private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x002C8858 File Offset: 0x002C6A58
		private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Next)
			{
				this.grdKhoaNoiTru.Focus();
			}
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x002C8894 File Offset: 0x002C6A94
		private void grdKhoaNoiTru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.AcceptData();
			}
		}

		// Token: 0x04002613 RID: 9747
		public int idkhoaloaibo = -1;

		// Token: 0x04002614 RID: 9748
		public string MaKhoaphong = "";

		// Token: 0x04002615 RID: 9749
		public bool b_Cancel = false;

		// Token: 0x04002616 RID: 9750
		public string _rowFilter = "1=1";

		// Token: 0x04002617 RID: 9751
		private DataTable m_dtkhoanoitru = new DataTable();
	}
}
