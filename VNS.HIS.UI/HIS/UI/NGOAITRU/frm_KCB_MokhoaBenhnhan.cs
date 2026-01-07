using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000CA RID: 202
	public partial class frm_KCB_MokhoaBenhnhan : Form
	{
		// Token: 0x060011C7 RID: 4551 RVA: 0x0022C9FC File Offset: 0x0022ABFC
		public frm_KCB_MokhoaBenhnhan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdKhoa.Click += this.cmdKhoa_Click;
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0022CA54 File Offset: 0x0022AC54
		private void cmdKhoa_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham == null)
				{
					Utility.ShowMsg("Bạn cần chọn Bệnh nhân cần để khóa");
					this.txtMaluotkham.Focus();
					this.txtMaluotkham.SelectAll();
				}
				else if (Utility.AcceptQuestion("Bạn có chắc chắn muốn khóa bệnh nhân này không ?", "Xác nhận", true))
				{
					this.objLuotkham.LastActionName = "Khóa bệnh nhân";
					this.objLuotkham.Locked = 1;
					this.objLuotkham.Save();
					this.cmdKhoa.Enabled = !Utility.Byte2Bool(this.objLuotkham.Locked);
					this.cmdMoKhoa.Enabled = !this.cmdKhoa.Enabled;
					Utility.ShowMsg("Đã khóa Bệnh nhân thành công");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x0022CB44 File Offset: 0x0022AD44
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Return)
			{
				this.GetData();
			}
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x0022CB6C File Offset: 0x0022AD6C
		private void GetData()
		{
			try
			{
				if (Utility.DoTrim(this.txtMaluotkham.Text) == "")
				{
					this.objLuotkham = null;
					this.FillPatientData(null);
				}
				else
				{
					this.ma_luotkham = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
					this.objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(this.ma_luotkham);
					if (this.objLuotkham != null)
					{
						this.cmdKhoa.Enabled = !Utility.Byte2Bool(this.objLuotkham.Locked);
						this.cmdMoKhoa.Enabled = !this.cmdKhoa.Enabled;
						DataTable dataTable = SPs.CommonLaythongtinbenhnhantheoIdMaluotkham(new long?(this.objLuotkham.IdBenhnhan), this.ma_luotkham).GetDataSet().Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							this.FillPatientData(dataTable.Rows[0]);
						}
						else
						{
							this.FillPatientData(null);
						}
					}
					else
					{
						this.FillPatientData(null);
					}
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x0022CCD0 File Offset: 0x0022AED0
		private void FillPatientData(DataRow dr)
		{
			if (dr == null)
			{
				this.txtKhoaDieuTri.Clear();
				this.txtBuong.Clear();
				this.txtGiuong.Clear();
				this.txtTrangthaiNgoaitru.Clear();
				this.txtTrangthaiNoitru.Clear();
				this.txtGioitinh.Clear();
				this.txtPatient_Name.Clear();
				this.txtDiaChi.Clear();
				this.txtSoBHYT.Clear();
				this.txtTuoi.Clear();
			}
			else
			{
				this.cmdKhoa.Enabled = (this.cmdMoKhoa.Enabled = false);
				this.txtKhoaDieuTri.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenKhoanoitru]);
				this.txtBuong.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBuong]);
				this.txtGiuong.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenGiuong]);
				this.txtTrangthaiNgoaitru.Text = ((Utility.sDbnull(dr[VKcbLuotkham.Columns.TrangthaiNgoaitru]) == "0") ? "Đang khám" : "Đã khám xong");
				this.txtTrangthaiNoitru.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenTrangthaiNoitru]);
				this.txtGioitinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.GioiTinh], "");
				this.txtPatient_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
				this.txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
				this.txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi], "");
				this.txtSoBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MatheBhyt], "");
				this.txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi]);
			}
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x0022CEEC File Offset: 0x0022B0EC
		private void frm_KCB_MokhoaBenhnhan_Load(object sender, EventArgs e)
		{
			this.FillPatientData(null);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x0022CEF8 File Offset: 0x0022B0F8
		private void cmdMoKhoa_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham == null)
				{
					Utility.ShowMsg("Bạn cần chọn Bệnh nhân cần mở khóa");
					this.txtMaluotkham.Focus();
					this.txtMaluotkham.SelectAll();
				}
				else if (Utility.AcceptQuestion("Bạn có chắc chắn muốn mở khóa bệnh nhân này không ?", "Xác nhận", true))
				{
					this.objLuotkham.LastActionName = "Mở khóa bệnh nhân";
					this.objLuotkham.Locked = 0;
					this.objLuotkham.Save();
					this.cmdKhoa.Enabled = !Utility.Byte2Bool(this.objLuotkham.Locked);
					this.cmdMoKhoa.Enabled = !this.cmdKhoa.Enabled;
					Utility.ShowMsg("Đã mở khóa Bệnh nhân thành công");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x04001DD0 RID: 7632
		private string ma_luotkham = "";

		// Token: 0x04001DD1 RID: 7633
		private KcbLuotkham objLuotkham = null;
	}
}
