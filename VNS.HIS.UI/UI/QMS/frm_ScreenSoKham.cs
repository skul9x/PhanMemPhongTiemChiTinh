using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.Libs;
using VNS.Properties;

namespace VNS.UI.QMS
{
	// Token: 0x020000FC RID: 252
	public partial class frm_ScreenSoKham : Form
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06001A7A RID: 6778 RVA: 0x00343330 File Offset: 0x00341530
		// (set) Token: 0x06001A7B RID: 6779 RVA: 0x00343347 File Offset: 0x00341547
		public string TenBenhVien { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06001A7C RID: 6780 RVA: 0x00343350 File Offset: 0x00341550
		// (set) Token: 0x06001A7D RID: 6781 RVA: 0x00343367 File Offset: 0x00341567
		public string TenQuay { get; set; }

		// Token: 0x06001A7E RID: 6782 RVA: 0x00343370 File Offset: 0x00341570
		public frm_ScreenSoKham()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.CauHinh();
			this.BackColor = this.lblSoKham.BackColor;
			this.cmdConfig.Click += this.cmdConfig_Click;
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x003433CC File Offset: 0x003415CC
		public void SetQmsValue(string sokham, int isUuTien)
		{
			Utility.SetMsg(this.lblSoKham, sokham, true);
			this.grpThongTin.Text = ((Utility.DoTrim(PropertyLib._HISQMSProperties.TenLoaiQMS) == "") ? ((isUuTien == 1) ? PropertyLib._HISQMSProperties.TenSoUutien : PropertyLib._HISQMSProperties.TenSothuong) : Utility.DoTrim(PropertyLib._HISQMSProperties.TenLoaiQMS));
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0034343C File Offset: 0x0034163C
		private void CauHinh()
		{
			try
			{
				this.Text = Utility.sDbnull(PropertyLib._HISQMSProperties.TenBenhVien);
				Utility.SetMsg(this.lblTenDonVi, Utility.sDbnull(PropertyLib._HISQMSProperties.TenBenhVien, globalVariables.Branch_Name), true);
				Utility.SetMsg(this.lblQuaySo, Utility.sDbnull(PropertyLib._HISQMSProperties.TenQuay, ""), true);
				Font font = new Font("Times New Roman", (float)PropertyLib._HISQMSProperties.FontSize, FontStyle.Bold);
				this.lblSoKham.Font = font;
				font = new Font("Times New Roman", (float)PropertyLib._HISQMSProperties.LoaiBNFontSize, FontStyle.Bold);
				this.grpThongTin.FormatStyle.Font = font;
				if (PropertyLib._HISQMSProperties.TestMode)
				{
					this.lblSoKham.Font = new Font("Times New Roman", 50f, FontStyle.Bold);
					this.grpThongTin.FormatStyle.Font = new Font("Times New Roman", 30f, FontStyle.Bold);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0034355C File Offset: 0x0034175C
		private void frm_ScreenSoKham_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x00343560 File Offset: 0x00341760
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			new frm_Properties(PropertyLib._HISQMSProperties)
			{
				TopMost = true
			}.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x0034358F File Offset: 0x0034178F
		private void PassData(string sokham)
		{
			Utility.SetMsg(this.lblSoKham, sokham, true);
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x003435A0 File Offset: 0x003417A0
		private void lblSoKham_Click(object sender, EventArgs e)
		{
		}
	}
}
