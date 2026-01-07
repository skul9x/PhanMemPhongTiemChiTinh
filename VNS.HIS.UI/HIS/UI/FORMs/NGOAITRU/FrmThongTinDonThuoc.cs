using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C2 RID: 194
	public partial class FrmThongTinDonThuoc : Form
	{
		// Token: 0x06001030 RID: 4144 RVA: 0x001F47FC File Offset: 0x001F29FC
		public FrmThongTinDonThuoc(string kt_vatu)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = kt_vatu;
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x001F48D8 File Offset: 0x001F2AD8
		private void LoadThongTinChanDoan(string maBenh)
		{
			DmucBenh dmucBenh = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.MaBenh).IsEqualTo(maBenh).ExecuteSingle<DmucBenh>();
			this.txtChanDoan.Text = Utility.sDbnull(dmucBenh.TenBenh, "");
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x001F4928 File Offset: 0x001F2B28
		private void FrmThongTinDonThuoc_Load(object sender, EventArgs e)
		{
			this.objDKho = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.IdKho).IsEqualTo(this.idkhosaochep).ExecuteSingle<TDmucKho>();
			this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatientCode.Text.Trim()).ExecuteSingle<KcbLuotkham>();
			this.m_dtqheCamchidinhChungphieu = globalVariables.gv_dtDmucQheCamCLSChungPhieu;
			this._bhytPtramTraituyennoitru = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
			if (!string.IsNullOrEmpty(this.txtMaBenhChinh.Text.Trim()))
			{
				this.LoadThongTinChanDoan(this.txtMaBenhChinh.Text);
			}
			this.m_dtDonthuocChitiet = this._kedonthuoc.LaythongtinchitietdonthuocDeSaoChep(Utility.Int64Dbnull(this.txtPres_ID.Text));
			if (this.m_dtDonthuocChitiet.Rows.Count > 0)
			{
				Utility.SetDataSourceForDataGridEx(this.grdPresDetail, this.m_dtDonthuocChitiet, false, true, "", "");
				this.grdPresDetail.CheckAllRecords();
				this.m_dtDonthuocChitiet_View = this.m_dtDonthuocChitiet.Clone();
			}
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x001F4A77 File Offset: 0x001F2C77
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x001F4A81 File Offset: 0x001F2C81
		private void cmdSavePres_Click(object sender, EventArgs e)
		{
			this.isSaved = true;
			base.Close();
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x001F4A92 File Offset: 0x001F2C92
		private void chkTutuc_CheckedChanged(object sender, EventArgs e)
		{
			this.tu_tuc = (this.chkTutuc.Checked ? 1 : 0);
		}

		// Token: 0x04001B4D RID: 6989
		private string KIEU_THUOC_VT;

		// Token: 0x04001B4E RID: 6990
		public int idkhosaochep = -1;

		// Token: 0x04001B4F RID: 6991
		public int id_kham = -1;

		// Token: 0x04001B50 RID: 6992
		private long IdDonthuoc = -1L;

		// Token: 0x04001B51 RID: 6993
		public DateTime ngaykedon = default(DateTime);

		// Token: 0x04001B52 RID: 6994
		private int tu_tuc = 0;

		// Token: 0x04001B53 RID: 6995
		public DataTable DtIcd = new DataTable();

		// Token: 0x04001B54 RID: 6996
		public DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x04001B55 RID: 6997
		private decimal _bhytPtramTraituyennoitru;

		// Token: 0x04001B56 RID: 6998
		public CallAction em_CallAction = CallAction.FromMenu;

		// Token: 0x04001B57 RID: 6999
		private string madoituong_gia = "DV";

		// Token: 0x04001B58 RID: 7000
		private DataTable m_dtqheCamchidinhChungphieu = new DataTable();

		// Token: 0x04001B59 RID: 7001
		public GridEX grd_ICD;

		// Token: 0x04001B5A RID: 7002
		public DataTable m_dtDanhmucthuoc = new DataTable();

		// Token: 0x04001B5B RID: 7003
		public KcbChandoanKetluan KcbChandoanKetluan = null;

		// Token: 0x04001B5C RID: 7004
		public DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x04001B5D RID: 7005
		private TDmucKho objDKho = null;

		// Token: 0x04001B5E RID: 7006
		private KcbLuotkham objLuotkham = null;

		// Token: 0x04001B5F RID: 7007
		private readonly KCB_KEDONTHUOC _kedonthuoc = new KCB_KEDONTHUOC();

		// Token: 0x04001B60 RID: 7008
		public DataTable m_dtDonthuocChitiet = null;

		// Token: 0x04001B61 RID: 7009
		private ActionResult _temp = ActionResult.Success;

		// Token: 0x04001B62 RID: 7010
		private bool hasChanged;

		// Token: 0x04001B63 RID: 7011
		public bool isSaved;

		// Token: 0x04001B64 RID: 7012
		private readonly Logger log;

		// Token: 0x04001B65 RID: 7013
		public action em_Action = action.Insert;
	}
}
