using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.UI.QMS
{
	// Token: 0x020000FD RID: 253
	public partial class frm_SoKham_GoiLai : Form
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06001A87 RID: 6791 RVA: 0x00343CC8 File Offset: 0x00341EC8
		// (remove) Token: 0x06001A88 RID: 6792 RVA: 0x00343D04 File Offset: 0x00341F04
		public event frm_SoKham_GoiLai.OnActiveQMS _OnActiveQMS;

		// Token: 0x06001A89 RID: 6793 RVA: 0x00343D40 File Offset: 0x00341F40
		public frm_SoKham_GoiLai()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdReset.Click += this.cmdReset_Click;
			this.grdListGoiLaiSoKham.DoubleClick += this.grdListGoiLaiSoKham_DoubleClick;
			this.grdListGoiLaiSoKham.ColumnHeaderClick += this.grdListGoiLaiSoKham_ColumnHeaderClick;
			this.grdListGoiLaiSoKham.RowCheckStateChanged += this.grdListGoiLaiSoKham_RowCheckStateChanged;
			this.cmdReset4me.Click += this.cmdReset4me_Click;
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00343DEE File Offset: 0x00341FEE
		private void grdListGoiLaiSoKham_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			this.ModifyCommands();
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00343DF8 File Offset: 0x00341FF8
		private void grdListGoiLaiSoKham_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommands();
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00343E04 File Offset: 0x00342004
		private void cmdReset4me_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdListGoiLaiSoKham))
				{
					Utility.ShowMsg("Bạn cần chọn ít nhất 1 dòng QMS cần khôi phục để dùng cho máy của bạn");
					this.grdListGoiLaiSoKham.MoveFirst();
				}
				else
				{
					int num = Utility.Int32Dbnull(this.grdListGoiLaiSoKham.CurrentRow.Cells[KcbQm.Columns.Id].Value);
					new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(1).Set(KcbQm.Columns.MaQuay).EqualTo(PropertyLib._HISQMSProperties.MaQuay).Where(KcbQm.Columns.Id).IsEqualTo(num).Execute();
					DataRow[] array = this.m_dtData.Select(KcbQm.Columns.Id + "=" + num.ToString());
					if (array.Length > 0)
					{
						array[0][KcbQm.Columns.TrangThai] = 1;
					}
					this.m_dtData.AcceptChanges();
					if (this._OnActiveQMS != null)
					{
						this._OnActiveQMS();
					}
					this.ModifyCommands();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x00343F50 File Offset: 0x00342150
		private void grdListGoiLaiSoKham_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x00343F53 File Offset: 0x00342153
		private void ModifyCommands()
		{
			this.cmdReset.Enabled = (this.grdListGoiLaiSoKham.GetCheckedRows().Length > 0);
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x00343F74 File Offset: 0x00342174
		private void cmdReset_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdListGoiLaiSoKham.GetCheckedRows().Length <= 0 && Utility.isValidGrid(this.grdListGoiLaiSoKham))
				{
					this.grdListGoiLaiSoKham.CurrentRow.BeginEdit();
					this.grdListGoiLaiSoKham.CurrentRow.IsChecked = true;
					this.grdListGoiLaiSoKham.CurrentRow.EndEdit();
				}
				foreach (GridEXRow gridEXRow in this.grdListGoiLaiSoKham.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbQm.Columns.Id].Value);
					new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(0).Set(KcbQm.Columns.MaQuay).EqualTo(string.Empty).Where(KcbQm.Columns.Id).IsEqualTo(num).Execute();
					DataRow[] array = this.m_dtData.Select(KcbQm.Columns.Id + "=" + num.ToString());
					if (array.Length > 0)
					{
						array[0][KcbQm.Columns.TrangThai] = 0;
					}
				}
				this.m_dtData.AcceptChanges();
				this.ModifyCommands();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x003440F8 File Offset: 0x003422F8
		private void frm_SoKham_GoiLai_Load(object sender, EventArgs e)
		{
			this.GetData();
			this.ModifyCommands();
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0034410C File Offset: 0x0034230C
		private void GetData()
		{
			this.m_dtData = SPs.QmsLaysoQMSGoilai("-1", globalVariables.MA_KHOA_THIEN, new int?(PropertyLib._HISQMSProperties.LoaiQMS)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdListGoiLaiSoKham, this.m_dtData, false, true, "trang_thai>=3", "So_qms asc");
		}

		// Token: 0x04002B4B RID: 11083
		private DataTable m_dtData = new DataTable();

		// Token: 0x020000FE RID: 254
		// (Invoke) Token: 0x06001A95 RID: 6805
		public delegate void OnActiveQMS();
	}
}
