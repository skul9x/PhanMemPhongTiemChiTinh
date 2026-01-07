using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.Ribbon;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.THANHTOAN;
using VNS.Libs;
using VNS.Libs.AppUI;

namespace VNS.HIS.UI.Forms.THANHTOAN
{
	// Token: 0x02000119 RID: 281
	public partial class FrmDanhsachhoadon : Form
	{
		// Token: 0x06001DE0 RID: 7648 RVA: 0x003A575C File Offset: 0x003A395C
		public FrmDanhsachhoadon()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x003A5790 File Offset: 0x003A3990
		private void radinrieng_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radinrieng.Checked)
			{
				this.grdList.BringToFront();
				this.grdListIngop.SendToBack();
			}
			else
			{
				this.grdList.SendToBack();
				this.grdListIngop.BringToFront();
			}
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x003A57E8 File Offset: 0x003A39E8
		private void radingop_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radingop.Checked)
			{
				this.grdList.SendToBack();
				this.grdListIngop.BringToFront();
			}
			else
			{
				this.grdList.BringToFront();
				this.grdListIngop.SendToBack();
			}
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x003A5840 File Offset: 0x003A3A40
		private void FrmDanhsachhoadon_Load(object sender, EventArgs e)
		{
			this.dtTuNgay.Value = (this.dtDenNgay.Value = globalVariables.SysDate);
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x003A5870 File Offset: 0x003A3A70
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.grdList.DataSource = null;
			this.grdListIngop.DataSource = null;
			int num = -1;
			if (this.radall.Checked)
			{
				num = -1;
			}
			if (this.radchuagui.Checked)
			{
				num = 0;
			}
			if (this.raddagui.Checked)
			{
				num = 1;
			}
			int num2 = 0;
			if (this.radinrieng.Checked)
			{
				num2 = 0;
			}
			if (this.radingop.Checked)
			{
				num2 = 1;
			}
			DataTable dataSource = SPs.HoadonLaythongtinDanhsachhoadonDasudung(new DateTime?(this.dtTuNgay.Value), new DateTime?(this.dtDenNgay.Value), new int?((int)Utility.Int16Dbnull(num)), new byte?(Utility.ByteDbnull(num2)), this.txtPatient_Code.Text.Trim(), this.txtTenBN.Text.Trim()).GetDataSet().Tables[0];
			if (this.radingop.Checked)
			{
				this.grdListIngop.DataSource = dataSource;
			}
			else
			{
				this.grdList.DataSource = dataSource;
			}
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x003A59A8 File Offset: 0x003A3BA8
		public void LogText(string sLogText, Color sActionColor)
		{
			if (base.InvokeRequired)
			{
				base.Invoke(new frm_InGopBenhNhan.AddLog(this.LogText), new object[]
				{
					sLogText,
					sActionColor
				});
			}
			else
			{
				this.AddAction(sLogText, sActionColor);
				this.rtxtLogs.AppendText("\r\n");
			}
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x003A5A0C File Offset: 0x003A3C0C
		private void AddAction(string sLogText, Color color)
		{
			if (sLogText.Length > 0)
			{
				Color selectionColor = this.rtxtLogs.SelectionColor;
				this.rtxtLogs.SelectionLength = 0;
				this.rtxtLogs.SelectionStart = this.rtxtLogs.Text.Length;
				this.rtxtLogs.SelectionColor = color;
				this.rtxtLogs.SelectionFont = new Font(this.rtxtLogs.SelectionFont, FontStyle.Bold);
				this.rtxtLogs.AppendText(sLogText);
				this.rtxtLogs.SelectionColor = selectionColor;
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x003A5AA8 File Offset: 0x003A3CA8
		private void cmdSend_Click(object sender, EventArgs e)
		{
			if (this.radinrieng.Checked)
			{
				int num = 0;
				int num2 = 0;
				Utility.ResetProgressBar(this.prgBar, this.grdList.GetCheckedRows().Count<GridEXRow>(), true);
				foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
				{
					string text = Utility.sDbnull(gridEXRow.Cells["serie"].Value);
					bool flag = this._ketNoi.SendInvoice(text, 0);
					if (flag)
					{
						this.LogText(string.Format("Gửi thành công số hóa đơn {0} lên cổng hóa đơn điện tử", text), Color.DarkBlue);
						new Update(HoadonLog.Schema).Set(HoadonLog.Columns.DaGui).EqualTo(1).Where(HoadonLog.Columns.Serie).IsEqualTo(text);
						num++;
					}
					else
					{
						this.LogText(string.Format("Gửi không thành công số hóa đơn {0} lên cổng hóa đơn điện tử", text), Color.Red);
						num2++;
					}
					UIAction.SetValue4Prg(this.prgBar, 1);
					Application.DoEvents();
					gridEXRow.IsChecked = false;
					Thread.Sleep(10);
				}
				this.LogText(string.Format("------------------------------------------------", new object[0]), Color.DarkBlue);
				this.LogText(string.Format("Gửi thành công tổng cộng: {0} --- Gửi không thành công tổng cộng: {1}", num, num2), Color.DarkBlue);
			}
			else
			{
				int num = 0;
				int num2 = 0;
				Utility.ResetProgressBar(this.prgBar, this.grdListIngop.GetCheckedRows().Count<GridEXRow>(), true);
				foreach (GridEXRow gridEXRow in this.grdListIngop.GetCheckedRows())
				{
					string text = Utility.sDbnull(gridEXRow.Cells["serie"].Value);
					bool flag = this._ketNoi.SendInvoice(text, 1);
					if (flag)
					{
						this.LogText(string.Format("Gửi thành công số hóa đơn {0} lên cổng hóa đơn điện tử", text), Color.DarkBlue);
						new Update(HoadonLog.Schema).Set(HoadonLog.Columns.DaGui).EqualTo(1).Where(HoadonLog.Columns.Serie).IsEqualTo(text);
						num++;
					}
					else
					{
						this.LogText(string.Format("Gửi không thành công số hóa đơn {0} lên cổng hóa đơn điện tử", text), Color.Red);
						num2++;
					}
					UIAction.SetValue4Prg(this.prgBar, 1);
					Application.DoEvents();
					gridEXRow.IsChecked = false;
					Thread.Sleep(10);
				}
				this.LogText(string.Format("------------------------------------------------", new object[0]), Color.DarkBlue);
				this.LogText(string.Format("Ghép thành công tổng cộng: {0} --- Ghép không thành công tổng cộng: {1}", num, num2), Color.DarkBlue);
			}
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x003A5D86 File Offset: 0x003A3F86
		private void mnuDelLog_Click(object sender, EventArgs e)
		{
			this.rtxtLogs.Clear();
		}

		// Token: 0x04003098 RID: 12440
		private const string _sNewline = "\r\n";

		// Token: 0x04003099 RID: 12441
		private KetNoiHoaDonDienTu _ketNoi = new KetNoiHoaDonDienTu();

		// Token: 0x0200011A RID: 282
		// (Invoke) Token: 0x06001DEC RID: 7660
		public delegate void AddLog(string logText, Color sActionColor);
	}
}
