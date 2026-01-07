using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.UI.QMS
{
	// Token: 0x020000FB RID: 251
	public partial class frm_DanhSachKham : Form
	{
		// Token: 0x06001A70 RID: 6768 RVA: 0x00342884 File Offset: 0x00340A84
		public frm_DanhSachKham()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.timer1.Tick += this.OnTimerEvent;
			this.timer1.Tick += this.timer1_Tick;
			this.CauHinh();
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x003428F9 File Offset: 0x00340AF9
		public void OnTimerEvent(object source, EventArgs e)
		{
			this.LoadDanhSach();
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00342904 File Offset: 0x00340B04
		private void CauHinh()
		{
			if (PropertyLib._HISQMSProperties != null)
			{
				if (PropertyLib._HISQMSProperties.ThoiGianTuDongLay <= 0)
				{
					PropertyLib._HISQMSProperties.ThoiGianTuDongLay = 1000;
				}
				this.timer1.Interval = PropertyLib._HISQMSProperties.ThoiGianTuDongLay;
				this.timer1.Enabled = true;
				this.timer1.Start();
			}
			else
			{
				this.timer1.Enabled = true;
				this.timer1.Start();
				this.timer1.Interval = 1000;
			}
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x003429A0 File Offset: 0x00340BA0
		private void LoadDanhSach()
		{
			try
			{
				this.m_dtDanhSachChoKham = SPs.QmsLaydanhsachbenhnhanchokham(PropertyLib._HISQMSProperties.MaPhongKham, globalVariables.MA_KHOA_THIEN, new int?(PropertyLib._HISQMSProperties.SoLuongHienThi)).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtDanhSachChoKham, false, true, "1=1", "");
				GridEXColumn gridExColumn = this.grdList.RootTable.Columns["STT"];
				Utility.SetGridEXSortKey(this.grdList, gridExColumn, Janus.Windows.GridEX.SortOrder.Ascending);
				if (PropertyLib._HISQMSProperties.HienThiBacSyKham)
				{
					this.splitContainer1.Panel2Collapsed = false;
					string text = string.Format("{0}", Utility.sDbnull(PropertyLib._HISQMSProperties.TenBacSyHienThi, globalVariables.gv_strTenNhanvien));
					this.lblBacSykham.Text = text;
				}
				else
				{
					this.splitContainer1.Panel2Collapsed = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x00342ABC File Offset: 0x00340CBC
		private void frm_DanhSachKham_Load(object sender, EventArgs e)
		{
			this.timer2.Start();
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x00342ACC File Offset: 0x00340CCC
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISQMSProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x00342B24 File Offset: 0x00340D24
		private void timer1_Tick(object sender, EventArgs e)
		{
			this.timer1.Start();
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x00342B34 File Offset: 0x00340D34
		private void timer2_Tick(object sender, EventArgs e)
		{
			this.lblBacSykham.Left += this.i;
			if (this.lblBacSykham.Left >= base.Width - this.lblBacSykham.Width || this.lblBacSykham.Left <= 0)
			{
				this.i = -this.i;
			}
			this.timer2.Start();
			this.timer2.Interval = 500;
		}

		// Token: 0x04002B35 RID: 11061
		private DataTable m_dtDanhSachChoKham = new DataTable();

		// Token: 0x04002B36 RID: 11062
		public int i = 10;
	}
}
