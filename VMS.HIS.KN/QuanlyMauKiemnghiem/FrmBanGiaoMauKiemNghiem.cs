using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VMS.HIS.KN.QuanlyMauKiemnghiem
{
	// Token: 0x02000007 RID: 7
	public partial class FrmBanGiaoMauKiemNghiem : Form
	{
		// Token: 0x06000056 RID: 86 RVA: 0x0000786C File Offset: 0x00005A6C
		public FrmBanGiaoMauKiemNghiem()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txthoaly_nguoigiao._OnShowData += this.txthoaly_nguoigiao__OnShowData;
			this.txthoaly_nguoinhan._OnShowData += this.txthoaly_nguoinhan__OnShowData;
			this.txtvisinh_nguoigiao._OnShowData += this.txtvisinh_nguoigiao__OnShowData;
			this.txtvisinh_nguoinhan._OnShowData += this.txtvisinh_nguoinhan__OnShowData;
			this.txtthauphu_nguoigiao._OnShowData += this.txtthauphu_nguoigiao__OnShowData;
			this.txtthauphu_nguoinhan._OnShowData += this.txtthauphu_nguoinhan__OnShowData;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00007948 File Offset: 0x00005B48
		private void InitData()
		{
			this._mDanhsachmauchidinh = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.LaDvuKiemnghiem).IsEqualTo(1).ExecuteDataSet().Tables[0];
			this.txtDichvuKn.Init(this._mDanhsachmauchidinh, new List<string>
			{
				DmucDichvucl.Columns.IdDichvu,
				DmucDichvucl.Columns.MaDichvu,
				DmucDichvucl.Columns.TenDichvu
			});
			if (this.Iddichvu > 0)
			{
				this.txtDichvuKn.SetId(this.Iddichvu);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000079F8 File Offset: 0x00005BF8
		private void GetData()
		{
			KnChidinhXn objChidinhXn = new Select().From(KnChidinhXn.Schema).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(this.IdChidinh).ExecuteSingle<KnChidinhXn>();
			if (objChidinhXn != null)
			{
				this.txtThetichKhoiluong.Text = objChidinhXn.LuongmauThetich.ToString();
				this.txtTinhtrangmau.SetCode(objChidinhXn.TinhtrangMau);
				this.txtAssignCode.Text = Utility.sDbnull(objChidinhXn.MaChidinh);
				this.txtvisinh_luongmau.Text = objChidinhXn.LuongmauVisinh.ToString();
				this.txtvisinh_nguoigiao.Text = objChidinhXn.NguoigiaoVisinh;
				this.txtvisinh_nguoinhan.Text = objChidinhXn.NguoinhanVisinh;
				this.txthoaly_luongmau.Text = objChidinhXn.LuongmauHoaly.ToString();
				this.txthoaly_nguoigiao.Text = objChidinhXn.NguoigiaoHoaly;
				this.txthoaly_nguoinhan.Text = objChidinhXn.NguoinhanHoaly;
				this.txtthauphu_luongmau.Text = objChidinhXn.LuongmauThauphu.ToString();
				this.txtthauphu_nguoigiao.Text = objChidinhXn.NguoigiaoThauphu;
				this.txtthauphu_nguoinhan.Text = objChidinhXn.NguoinhanThauphu;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007B58 File Offset: 0x00005D58
		private void FrmBanGiaoMauKiemNghiem_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtTinhtrangmau.Init();
				this.txthoaly_nguoigiao.Init();
				this.txtvisinh_nguoigiao.Init();
				this.txtthauphu_nguoigiao.Init();
				this.txthoaly_nguoinhan.Init();
				this.txtvisinh_nguoinhan.Init();
				this.txtthauphu_nguoinhan.Init();
				this.InitData();
				this.GetData();
				this.lblMessge.Text = "";
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00007C0C File Offset: 0x00005E0C
		private void cmdBanGiao_Click(object sender, EventArgs e)
		{
			try
			{
				decimal thetich = Utility.DecimaltoDbnull(this.txtThetichKhoiluong.Text);
				decimal tongmau = Utility.DecimaltoDbnull(this.txthoaly_luongmau.Text) + Utility.DecimaltoDbnull(this.txtvisinh_luongmau.Text) + Utility.DecimaltoDbnull(this.txtthauphu_luongmau.Text);
				if (tongmau > thetich)
				{
					if (Utility.AcceptQuestion("Tổng lượng mẫu bàn giao lớn hơn thể tích mẫu quy định vui lòng kiểm tra lại", "Thông báo", true))
					{
						new Update(KnChidinhXn.Schema).Set(KnChidinhXn.Columns.TrangThai).EqualTo(1).Set(KnChidinhXn.Columns.LuongmauHoaly).EqualTo(Utility.DecimaltoDbnull(this.txthoaly_luongmau.Text)).Set(KnChidinhXn.Columns.LuongmauVisinh).EqualTo(Utility.DecimaltoDbnull(this.txtvisinh_luongmau.Text)).Set(KnChidinhXn.Columns.LuongmauThauphu).EqualTo(Utility.DecimaltoDbnull(this.txtthauphu_luongmau.Text)).Set(KnChidinhXn.Columns.NguoigiaoMau).EqualTo(Utility.sDbnull(this.txthoaly_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoigiaoVisinh).EqualTo(Utility.sDbnull(this.txtvisinh_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoigiaoHoaly).EqualTo(Utility.sDbnull(this.txthoaly_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoigiaoThauphu).EqualTo(Utility.sDbnull(this.txtthauphu_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoinhanHoaly).EqualTo(Utility.sDbnull(this.txthoaly_nguoinhan.Text)).Set(KnChidinhXn.Columns.NguoinhanVisinh).EqualTo(Utility.sDbnull(this.txtvisinh_nguoinhan.Text)).Set(KnChidinhXn.Columns.NguoinhanThauphu).EqualTo(Utility.sDbnull(this.txtthauphu_nguoinhan.Text)).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(this.IdChidinh).Execute();
						this.Trangthai = 1;
						Utility.SetMsg(this.lblMessge, "Bàn giao mẫu thành công", false);
					}
				}
				else
				{
					new Update(KnChidinhXn.Schema).Set(KnChidinhXn.Columns.TrangThai).EqualTo(1).Set(KnChidinhXn.Columns.LuongmauHoaly).EqualTo(Utility.DecimaltoDbnull(this.txthoaly_luongmau.Text)).Set(KnChidinhXn.Columns.LuongmauVisinh).EqualTo(Utility.DecimaltoDbnull(this.txtvisinh_luongmau.Text)).Set(KnChidinhXn.Columns.LuongmauThauphu).EqualTo(Utility.DecimaltoDbnull(this.txtthauphu_luongmau.Text)).Set(KnChidinhXn.Columns.NguoigiaoMau).EqualTo(Utility.sDbnull(this.txthoaly_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoigiaoVisinh).EqualTo(Utility.sDbnull(this.txtvisinh_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoigiaoHoaly).EqualTo(Utility.sDbnull(this.txthoaly_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoigiaoThauphu).EqualTo(Utility.sDbnull(this.txtthauphu_nguoigiao.Text)).Set(KnChidinhXn.Columns.NguoinhanHoaly).EqualTo(Utility.sDbnull(this.txthoaly_nguoinhan.Text)).Set(KnChidinhXn.Columns.NguoinhanVisinh).EqualTo(Utility.sDbnull(this.txtvisinh_nguoinhan.Text)).Set(KnChidinhXn.Columns.NguoinhanThauphu).EqualTo(Utility.sDbnull(this.txtthauphu_nguoinhan.Text)).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(this.IdChidinh).Execute();
					this.Trangthai = 1;
					Utility.SetMsg(this.lblMessge, "Bàn giao mẫu thành công", false);
				}
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi:" + exception.Message);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00008014 File Offset: 0x00006214
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
			base.Dispose();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00008028 File Offset: 0x00006228
		private void txthoaly_nguoigiao__OnShowData()
		{
			DMUC_DCHUNG dmuchung = new DMUC_DCHUNG(this.txthoaly_nguoigiao.LOAI_DANHMUC);
			dmuchung.ShowDialog();
			if (!dmuchung.m_blnCancel)
			{
				string oldCode = this.txthoaly_nguoigiao.myCode;
				this.txthoaly_nguoigiao.Init();
				this.txthoaly_nguoigiao.SetCode(oldCode);
				this.txthoaly_nguoigiao.Focus();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000808C File Offset: 0x0000628C
		private void txtvisinh_nguoigiao__OnShowData()
		{
			DMUC_DCHUNG dmuchung = new DMUC_DCHUNG(this.txtvisinh_nguoigiao.LOAI_DANHMUC);
			dmuchung.ShowDialog();
			if (!dmuchung.m_blnCancel)
			{
				string oldCode = this.txtvisinh_nguoigiao.myCode;
				this.txtvisinh_nguoigiao.Init();
				this.txtvisinh_nguoigiao.SetCode(oldCode);
				this.txtvisinh_nguoigiao.Focus();
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000080F0 File Offset: 0x000062F0
		private void txtthauphu_nguoigiao__OnShowData()
		{
			DMUC_DCHUNG dmuchung = new DMUC_DCHUNG(this.txtthauphu_nguoigiao.LOAI_DANHMUC);
			dmuchung.ShowDialog();
			if (!dmuchung.m_blnCancel)
			{
				string oldCode = this.txtthauphu_nguoigiao.myCode;
				this.txtthauphu_nguoigiao.Init();
				this.txtthauphu_nguoigiao.SetCode(oldCode);
				this.txtthauphu_nguoigiao.Focus();
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00008154 File Offset: 0x00006354
		private void txthoaly_nguoinhan__OnShowData()
		{
			DMUC_DCHUNG dmuchung = new DMUC_DCHUNG(this.txthoaly_nguoinhan.LOAI_DANHMUC);
			dmuchung.ShowDialog();
			if (!dmuchung.m_blnCancel)
			{
				string oldCode = this.txthoaly_nguoinhan.myCode;
				this.txthoaly_nguoinhan.Init();
				this.txthoaly_nguoinhan.SetCode(oldCode);
				this.txthoaly_nguoinhan.Focus();
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000081B8 File Offset: 0x000063B8
		private void txtvisinh_nguoinhan__OnShowData()
		{
			DMUC_DCHUNG dmuchung = new DMUC_DCHUNG(this.txtvisinh_nguoinhan.LOAI_DANHMUC);
			dmuchung.ShowDialog();
			if (!dmuchung.m_blnCancel)
			{
				string oldCode = this.txtvisinh_nguoinhan.myCode;
				this.txtvisinh_nguoinhan.Init();
				this.txtvisinh_nguoinhan.SetCode(oldCode);
				this.txtvisinh_nguoinhan.Focus();
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000821C File Offset: 0x0000641C
		private void txtthauphu_nguoinhan__OnShowData()
		{
			DMUC_DCHUNG dmuchung = new DMUC_DCHUNG(this.txtthauphu_nguoinhan.LOAI_DANHMUC);
			dmuchung.ShowDialog();
			if (!dmuchung.m_blnCancel)
			{
				string oldCode = this.txtthauphu_nguoinhan.myCode;
				this.txtthauphu_nguoinhan.Init();
				this.txtthauphu_nguoinhan.SetCode(oldCode);
				this.txtthauphu_nguoinhan.Focus();
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00008280 File Offset: 0x00006480
		private void FrmBanGiaoMauKiemNghiem_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
		}

		// Token: 0x04000027 RID: 39
		private DataTable _mDanhsachmauchidinh = new DataTable();

		// Token: 0x04000028 RID: 40
		public int Iddichvu = -1;

		// Token: 0x04000029 RID: 41
		public long IdChidinh = -1L;

		// Token: 0x0400002A RID: 42
		public int Trangthai = 0;
	}
}
