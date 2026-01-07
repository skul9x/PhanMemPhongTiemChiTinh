using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000EA RID: 234
	public partial class frm_TimKiem_BN : Form
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x002C8F54 File Offset: 0x002C7154
		// (set) Token: 0x06001687 RID: 5767 RVA: 0x002C8F6B File Offset: 0x002C716B
		public string ten_benhnhan { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x002C8F74 File Offset: 0x002C7174
		// (set) Token: 0x06001689 RID: 5769 RVA: 0x002C8F8B File Offset: 0x002C718B
		public string MaLuotkham { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600168A RID: 5770 RVA: 0x002C8F94 File Offset: 0x002C7194
		// (set) Token: 0x0600168B RID: 5771 RVA: 0x002C8FAB File Offset: 0x002C71AB
		public int IdBenhnhan { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x002C8FB4 File Offset: 0x002C71B4
		// (set) Token: 0x0600168D RID: 5773 RVA: 0x002C8FD1 File Offset: 0x002C71D1
		public bool SearchByDate
		{
			get
			{
				return this.chkByDate.Checked;
			}
			set
			{
				this.chkByDate.Checked = value;
			}
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x002C8FE4 File Offset: 0x002C71E4
		public frm_TimKiem_BN()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			foreach (object obj in this.grdList.RootTable.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				gridEXColumn.EditType = EditType.NoEdit;
			}
			base.KeyDown += this.frm_TimKiem_BN_KeyDown;
			this.dtDenNgay.Value = (this.dtTuNgay.Value = globalVariables.SysDate);
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.CauHinh();
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x002C9114 File Offset: 0x002C7314
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdList) && e.KeyCode == Keys.Return)
			{
				this.AcceptData();
			}
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x002C9150 File Offset: 0x002C7350
		private void frm_TimKiem_BN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x002C918F File Offset: 0x002C738F
		private void CauHinh()
		{
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x002C9194 File Offset: 0x002C7394
		private void frm_TimKiem_BN_Load(object sender, EventArgs e)
		{
			this.txtPatientCode.Text = this.MaLuotkham;
			this.txtPatientName.Text = this.ten_benhnhan;
			if (globalVariables.IsAdmin)
			{
				this.m_dtKhoaNoiTru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				this.txtKhoanoitru.Init(this.m_dtKhoaNoiTru, new List<string>
				{
					DmucKhoaphong.Columns.IdKhoaphong,
					DmucKhoaphong.Columns.MaKhoaphong,
					DmucKhoaphong.Columns.TenKhoaphong
				});
			}
			else
			{
				this.m_dtKhoaNoiTru = THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1);
				this.txtKhoanoitru.Init(this.m_dtKhoaNoiTru, new List<string>
				{
					DmucKhoaphong.Columns.IdKhoaphong,
					DmucKhoaphong.Columns.MaKhoaphong,
					DmucKhoaphong.Columns.TenKhoaphong
				});
			}
			this.TimKiem();
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x002C9288 File Offset: 0x002C7488
		private void TimKiem()
		{
			this.p_mdtDataTimKiem = SPs.NoitruTimkiembenhnhan(new int?(Utility.Int32Dbnull(this.txtKhoanoitru.MyID)), this.txtPatientCode.Text, new int?(-1), this.chkByDate.Checked ? this.dtTuNgay.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtDenNgay.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.txtPatientName.Text, new short?(1), new int?(-1), new int?(0)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.p_mdtDataTimKiem, true, true, "1=1", "");
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x002C936C File Offset: 0x002C756C
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.AcceptData();
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x002C9378 File Offset: 0x002C7578
		private void AcceptData()
		{
			if (Utility.isValidGrid(this.grdList))
			{
				this.ten_benhnhan = Utility.sDbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.TenBenhnhan));
				this.MaLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
				this.IdBenhnhan = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				this.m_blnCancel = false;
				base.Close();
			}
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x002C9404 File Offset: 0x002C7604
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtDenNgay.Enabled = (this.dtTuNgay.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x002C9438 File Offset: 0x002C7638
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiem();
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x002C9442 File Offset: 0x002C7642
		private void frm_TimKiem_BN_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x04002622 RID: 9762
		public bool m_blnCancel = true;

		// Token: 0x04002623 RID: 9763
		public DataTable p_mdtDataTimKiem = new DataTable();

		// Token: 0x04002624 RID: 9764
		private DataTable m_dtKhoaNoiTru = new DataTable();
	}
}
