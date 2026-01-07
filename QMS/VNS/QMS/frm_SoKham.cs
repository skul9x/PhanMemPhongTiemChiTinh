using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.VisualBasic;
using QMS;
using SubSonic;
using VNS.Core.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;

namespace VNS.QMS
{
	// Token: 0x02000008 RID: 8
	public partial class frm_SoKham : Form
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00003328 File Offset: 0x00001528
		public frm_SoKham()
		{
			globalVariables.m_strPropertiesFolder = Application.StartupPath + "\\Properties\\";
			if (!new ConnectionSQL().ReadConfig())
			{
				this.Try2ExitApp();
			}
			else
			{
				this.InitializeComponent();
				Utility.SetVisualStyle(this);
				globalVariables.m_strPropertiesFolder = Application.StartupPath;
				this._QMSProperties = frm_SoKham.GetQMSProperties();
				base.KeyDown += this.frm_SoKham_KeyDown;
				Utility.InitSubSonic(new ConnectionSQL().KhoiTaoKetNoi(), "ORM");
				base.Load += this.frm_SoKham_Load;
				this.CauHinh();
				this.cmdGetSoKham.Click += this.cmdGetSoKham_Click;
				this.cmdgetBHYT.Click += this.cmdgetBHYT_Click;
				this.cmdKhamUuTien.Click += this.cmdKhamUuTien_Click;
				this.cmdKhamYC.Click += this.cmdKhamYC_Click;
				this.chkLaythemsoYC.CheckedChanged += this.chkLaythemsoYC_CheckedChanged;
				this.chkLaythemsothuong.CheckedChanged += this.chkLaythemsothuong_CheckedChanged;
				this.chkLaythemsouutien.CheckedChanged += this.chkLaythemsouutien_CheckedChanged;
				this.nmrLaythemsothuong.ValueChanged += this.nmrLaythemsothuong_ValueChanged;
				this.nmrLaythemsoUutien.ValueChanged += this.nmrLaythemsoUutien_ValueChanged;
				this.nmrLaythemsoYC.ValueChanged += this.nmrLaythemsoYC_ValueChanged;
				this.cmdConfig.Click += this.cmdConfig_Click;
				this.mnuReprint.Click += this.mnuReprint_Click;
				this.chkLaythemsokhac.CheckedChanged += this.chkLaythemsokhac_CheckedChanged;
				this.nmrLaythemsokhac.ValueChanged += this.nmrLaythemsokhac_ValueChanged;
				this.cmdSotiemchung.Click += this.cmdSotiemchung_Click;
				this.cmdSotiemchung_uutien.Click += this.cmdSotiemchung_uutien_Click;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003574 File Offset: 0x00001774
		private void cmdSotiemchung_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			UIAction._EnableControl(this.cmdSotiemchung, false, "");
			bool RestoreStatus = true;
			try
			{
				this.loaisoqms = "SOTIEMCHUNG";
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtsokhac.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(2).And(KcbQm.Columns.UuTien).IsEqualTo(0).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(this._QMSProperties.MaKhoaKhamBenh).And(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số QMS bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.txtsokhac.SelectAll();
						this.txtsokhac.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdSotiemchung, Utility.sDbnull(objQms.SoQms), this._QMSProperties.Sokhac);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkLaythemsokhac.Checked)
					{
						soluong = (int)this.nmrLaythemsokhac.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						this.LaySokham(1, this.txtsokhac, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongkhac, 2, 0);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdSotiemchung, Utility.sDbnull(this.txtsokhac.Text), this._QMSProperties.Sokhac);
						}
					}
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.txtsokhac.BackColor = this.cmdSotiemchung.BackColor;
					this.txtsokhac.ReadOnly = true;
					this.mnuReprint.Checked = false;
				}
				UIAction._EnableControl(this.cmdSotiemchung, true, "");
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003824 File Offset: 0x00001A24
		private void nmrLaythemsokhac_ValueChanged(object sender, EventArgs e)
		{
			if (this.hasLoaded)
			{
				this.lblHelpsokhac.Text = string.Concat(new string[]
				{
					"Nếu bạn nhấn nút ",
					this.cmdSotiemchung.Text,
					". Hệ thống sẽ tự động in từ số ",
					(Utility.Int32Dbnull(this.txtsokhac.Text, 0) + 1).ToString(),
					" đến số ",
					(Utility.Int32Dbnull(this.txtsokhac.Text, 0) + this.nmrLaythemsokhac.Value).ToString()
				});
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000038DC File Offset: 0x00001ADC
		private void chkLaythemsokhac_CheckedChanged(object sender, EventArgs e)
		{
			this.nmrLaythemsokhac.Enabled = this.chkLaythemsokhac.Checked;
			this.lblHelpsokhac.Visible = this.chkLaythemsokhac.Checked;
			if (this.chkLaythemsokhac.Checked)
			{
				this.lblHelpsokhac.Text = string.Concat(new string[]
				{
					"Nếu bạn nhấn nút ",
					this.cmdSotiemchung.Text,
					". Hệ thống sẽ tự động in từ số ",
					(Utility.Int32Dbnull(this.txtsokhac.Text, 0) + 1).ToString(),
					" đến số ",
					(Utility.Int32Dbnull(this.txtsokhac.Text, 0) + this.nmrLaythemsokhac.Value).ToString()
				});
				this.nmrLaythemsokhac.Focus();
			}
			else
			{
				this.cmdSotiemchung.Focus();
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000039E4 File Offset: 0x00001BE4
		private void mnuReprint_Click(object sender, EventArgs e)
		{
			string ctrlName = ((ContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl.Name;
			if (ctrlName == this.txtSoKham.Name)
			{
				if (this.mnuReprint.Checked)
				{
					this.txtSoKham.ReadOnly = false;
					this.txtSoKham.BackColor = Color.White;
					this.Reprint = true;
					this.cmdGetSoKham.Text = "In lại";
				}
				else
				{
					this.Reprint = false;
					this.txtSoKham.BackColor = this.cmdGetSoKham.BackColor;
					this.txtSoKham.ReadOnly = true;
					this.cmdGetSoKham.Text = this.cmdGetSoKham.Tag.ToString();
				}
			}
			else if (ctrlName == this.txtSoKhamBHYT.Name)
			{
				if (this.mnuReprint.Checked)
				{
					this.txtSoKhamBHYT.ReadOnly = false;
					this.txtSoKhamBHYT.BackColor = Color.White;
					this.Reprint = true;
					this.cmdgetBHYT.Text = "In lại";
				}
				else
				{
					this.Reprint = false;
					this.txtSoKhamBHYT.BackColor = this.cmdgetBHYT.BackColor;
					this.txtSoKhamBHYT.ReadOnly = true;
					this.cmdgetBHYT.Text = this.cmdgetBHYT.Tag.ToString();
				}
			}
			else if (ctrlName == this.txtSoKhamUuTien.Name)
			{
				if (this.mnuReprint.Checked)
				{
					this.txtSoKhamUuTien.ReadOnly = false;
					this.txtSoKhamUuTien.BackColor = Color.White;
					this.Reprint = true;
					this.cmdKhamUuTien.Text = "In lại";
				}
				else
				{
					this.Reprint = false;
					this.txtSoKhamUuTien.BackColor = this.cmdKhamUuTien.BackColor;
					this.txtSoKhamUuTien.ReadOnly = true;
					this.cmdKhamUuTien.Text = this.cmdKhamUuTien.Tag.ToString();
				}
			}
			else if (ctrlName == this.txtSoKhamYeuCau.Name)
			{
				if (this.mnuReprint.Checked)
				{
					this.txtSoKhamYeuCau.ReadOnly = false;
					this.txtSoKhamYeuCau.BackColor = Color.White;
					this.Reprint = true;
					this.cmdKhamYC.Text = "In lại";
				}
				else
				{
					this.Reprint = false;
					this.txtSoKhamYeuCau.BackColor = this.cmdKhamYC.BackColor;
					this.txtSoKhamYeuCau.ReadOnly = true;
					this.cmdKhamYC.Text = this.cmdKhamYC.Tag.ToString();
				}
			}
			else if (ctrlName == this.txtsokhac.Name)
			{
				if (this.mnuReprint.Checked)
				{
					this.txtsokhac.ReadOnly = false;
					this.txtsokhac.BackColor = Color.White;
					this.Reprint = true;
					this.cmdSotiemchung.Text = "In lại";
				}
				else
				{
					this.Reprint = false;
					this.txtsokhac.BackColor = this.cmdSotiemchung.BackColor;
					this.txtsokhac.ReadOnly = true;
					this.cmdSotiemchung.Text = this.cmdSotiemchung.Tag.ToString();
				}
			}
			else if (ctrlName == this.txtsokhacUutien.Name)
			{
				if (this.mnuReprint.Checked)
				{
					this.txtsokhacUutien.ReadOnly = false;
					this.txtsokhacUutien.BackColor = Color.White;
					this.Reprint = true;
					this.cmdSotiemchung_uutien.Text = "In lại";
				}
				else
				{
					this.Reprint = false;
					this.txtsokhacUutien.BackColor = this.cmdSotiemchung_uutien.BackColor;
					this.txtsokhacUutien.ReadOnly = true;
					this.cmdSotiemchung_uutien.Text = this.cmdSotiemchung_uutien.Tag.ToString();
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003E54 File Offset: 0x00002054
		private void nmrLaythemsoYC_ValueChanged(object sender, EventArgs e)
		{
			if (this.hasLoaded)
			{
				this.lblHelpsoYC.Text = "Nếu bạn nhấn nút Lấy số yêu cầu. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.txtSoKhamYeuCau.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.txtSoKhamYeuCau.Text, 0) + this.nmrLaythemsoYC.Value).ToString();
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003EDC File Offset: 0x000020DC
		private void nmrLaythemsoUutien_ValueChanged(object sender, EventArgs e)
		{
			if (this.hasLoaded)
			{
				this.lblHelpUutien.Text = "Nếu bạn nhấn nút Lấy số ưu tiên. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.txtSoKhamUuTien.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.txtSoKhamUuTien.Text, 0) + this.nmrLaythemsoUutien.Value).ToString();
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003F64 File Offset: 0x00002164
		private void nmrLaythemsothuong_ValueChanged(object sender, EventArgs e)
		{
			if (this.hasLoaded)
			{
				this.lblHelpsothuong.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.txtSoKham.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.txtSoKham.Text, 0) + this.nmrLaythemsothuong.Value).ToString();
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003FEC File Offset: 0x000021EC
		public static QMSProperties GetQMSProperties()
		{
			QMSProperties result;
			try
			{
				if (!Directory.Exists(globalVariables.m_strPropertiesFolder))
				{
					Directory.CreateDirectory(globalVariables.m_strPropertiesFolder);
				}
				QMSProperties myProperty = new QMSProperties();
				string filePath = string.Format("{0}\\{1}.xml", globalVariables.m_strPropertiesFolder, myProperty.GetType().Name);
				if (!File.Exists(filePath))
				{
					result = myProperty;
				}
				else
				{
					FileStream myFileStream = new FileStream(filePath, FileMode.Open);
					XmlSerializer mySerializer = new XmlSerializer(myProperty.GetType());
					myProperty = (QMSProperties)mySerializer.Deserialize(myFileStream);
					myFileStream.Close();
					result = myProperty;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi đọc cấu hình Properties\n" + ex.Message);
				result = new QMSProperties();
			}
			return result;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000040B0 File Offset: 0x000022B0
		private void linkLabel1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000040B4 File Offset: 0x000022B4
		private void chkLaythemsouutien_CheckedChanged(object sender, EventArgs e)
		{
			this.nmrLaythemsoUutien.Enabled = this.chkLaythemsouutien.Checked;
			this.lblHelpUutien.Visible = this.chkLaythemsouutien.Checked;
			if (this.chkLaythemsouutien.Checked)
			{
				this.lblHelpUutien.Text = "Nếu bạn nhấn nút Lấy số ưu tiên. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.txtSoKhamUuTien.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.txtSoKhamUuTien.Text, 0) + this.nmrLaythemsoUutien.Value).ToString();
				this.nmrLaythemsoUutien.Focus();
			}
			else
			{
				this.cmdKhamUuTien.Focus();
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004190 File Offset: 0x00002390
		private void chkLaythemsothuong_CheckedChanged(object sender, EventArgs e)
		{
			this.nmrLaythemsothuong.Enabled = this.chkLaythemsothuong.Checked;
			this.lblHelpsothuong.Visible = this.chkLaythemsothuong.Checked;
			if (this.chkLaythemsothuong.Checked)
			{
				this.lblHelpsothuong.Text = "Nếu bạn nhấn nút Lấy số thường. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.txtSoKham.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.txtSoKham.Text, 0) + this.nmrLaythemsothuong.Value).ToString();
				this.nmrLaythemsothuong.Focus();
			}
			else
			{
				this.cmdGetSoKham.Focus();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000426C File Offset: 0x0000246C
		private void chkLaythemsoYC_CheckedChanged(object sender, EventArgs e)
		{
			this.nmrLaythemsoYC.Enabled = this.chkLaythemsoYC.Checked;
			this.lblHelpsoYC.Visible = this.chkLaythemsoYC.Checked;
			if (this.chkLaythemsoYC.Checked)
			{
				this.lblHelpsoYC.Text = "Nếu bạn nhấn nút Lấy số yêu cầu. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.txtSoKhamYeuCau.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.txtSoKhamYeuCau.Text, 0) + this.nmrLaythemsoYC.Value).ToString();
				this.nmrLaythemsoYC.Focus();
			}
			else
			{
				this.cmdKhamYC.Focus();
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00004348 File Offset: 0x00002548
		private void frm_SoKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F12)
			{
				this.LaySokham(0, this.txtSoKham, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongdichvu, 0, 0);
				this.LaySokham(0, this.txtSoKhamBHYT, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongbhyt, 0, 0);
				this.LaySokham(0, this.txtSoKhamUuTien, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), "ALL", 0, 1);
				this.LaySokham(0, this.txtSoKhamYeuCau, Utility.sDbnull(this._QMSProperties.MaKhoaYeuCau), "ALL", 0, 0);
				this.LaySokham(0, this.txtsokhac, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongkhac, 2, 0);
				this.LaySokham(0, this.txtsokhacUutien, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongkhac, 2, 1);
			}
			if (e.KeyCode == Keys.F1 && this._QMSProperties.EnableFKey)
			{
				this.cmdGetSoKham_Click(this.cmdGetSoKham, new EventArgs());
			}
			if (e.KeyCode == Keys.F6 && this._QMSProperties.EnableFKey)
			{
				this.cmdKhamYC_Click(this.cmdKhamYC, new EventArgs());
			}
			if (e.KeyCode == Keys.F2 && this._QMSProperties.EnableFKey)
			{
				this.cmdKhamUuTien_Click(this.cmdKhamUuTien, new EventArgs());
			}
			if (e.KeyCode == Keys.F3 && this._QMSProperties.EnableFKey)
			{
				this.cmdSotiemchung_Click(this.cmdSotiemchung, new EventArgs());
			}
			if (e.KeyCode == Keys.F4 && this._QMSProperties.EnableFKey)
			{
				this.cmdKhamUuTien_Click(this.cmdKhamUuTien, new EventArgs());
			}
			if (e.KeyCode == Keys.F5 && this._QMSProperties.EnableFKey)
			{
				this.cmdgetBHYT_Click(this.cmdgetBHYT, new EventArgs());
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004590 File Offset: 0x00002790
		private void Try2ExitApp()
		{
			try
			{
				base.Close();
				base.Dispose();
				Application.Exit();
			}
			catch
			{
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000045CC File Offset: 0x000027CC
		private void CauHinh()
		{
			try
			{
				UIAction.SetText(this.lblMessage, this._QMSProperties.TenBenhVien);
				this.pnlBHYT.Visible = this._QMSProperties.hienthiLaysoBHYT;
				this.pnlSoDVthuong.Visible = this._QMSProperties.hienthiLaysoDV;
				this.pnlSokhac.Visible = this._QMSProperties.hienthiLaysokhac;
				this.pnlUutien.Visible = this._QMSProperties.hienthiLaysoUutien;
				this.pnlSokhacUutien.Visible = this._QMSProperties.hienthiLaysokhacUutien;
				this.cmdGetSoKham.Text = this._QMSProperties.tensodichvu;
				this.cmdKhamUuTien.Text = this._QMSProperties.tensouutien;
				this.cmdSotiemchung.Text = this._QMSProperties.tensokhac;
				this.cmdSotiemchung_uutien.Text = this._QMSProperties.tensokhacUutien;
				this.cmdgetBHYT.Text = this._QMSProperties.tensobhyt;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004700 File Offset: 0x00002900
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm = new frm_Properties(this._QMSProperties);
			frm.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004728 File Offset: 0x00002928
		private void cmdgetBHYT_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			UIAction._EnableControl(this.cmdgetBHYT, false, "");
			bool RestoreStatus = true;
			try
			{
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoKhamBHYT.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(0).And(KcbQm.Columns.UuTien).IsEqualTo(0).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(this._QMSProperties.MaKhoaKhamBenh).And(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số QMS bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.txtSoKhamBHYT.SelectAll();
						this.txtSoKhamBHYT.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdgetBHYT, Utility.sDbnull(objQms.SoQms), this._QMSProperties.Sobhyt);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkLaythemsoBhyt.Checked)
					{
						soluong = (int)this.nmrLaythemsoBHYT.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						this.LaySokham(1, this.txtSoKhamBHYT, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongbhyt, 0, 0);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdgetBHYT, Utility.sDbnull(this.txtSoKhamBHYT.Text), this._QMSProperties.Sobhyt);
						}
					}
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.txtSoKhamBHYT.BackColor = this.cmdgetBHYT.BackColor;
					this.txtSoKhamBHYT.ReadOnly = true;
					this.cmdgetBHYT.Text = this.cmdgetBHYT.Tag.ToString();
					this.mnuReprint.Checked = false;
				}
				UIAction._EnableControl(this.cmdgetBHYT, true, "");
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000049E8 File Offset: 0x00002BE8
		private void cmdGetSoKham_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			UIAction._EnableControl(this.cmdGetSoKham, false, "");
			bool RestoreStatus = true;
			try
			{
				this.loaisoqms = "SOKHAM";
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoKham.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(0).And(KcbQm.Columns.UuTien).IsEqualTo(0).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(this._QMSProperties.MaKhoaKhamBenh).And(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số QMS bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.txtSoKham.SelectAll();
						this.txtSoKham.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdGetSoKham, Utility.sDbnull(objQms.SoQms), this._QMSProperties.Sodichvu);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkLaythemsothuong.Checked)
					{
						soluong = (int)this.nmrLaythemsothuong.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						this.LaySokham(1, this.txtSoKham, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongdichvu, 0, 0);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdGetSoKham, Utility.sDbnull(this.txtSoKham.Text), this._QMSProperties.Sodichvu);
						}
					}
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.txtSoKham.BackColor = this.cmdGetSoKham.BackColor;
					this.txtSoKham.ReadOnly = true;
					this.mnuReprint.Checked = false;
				}
				UIAction._EnableControl(this.cmdGetSoKham, true, "");
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004C98 File Offset: 0x00002E98
		private void cmdKhamYC_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			UIAction._EnableControl(this.cmdKhamYC, false, "");
			bool RestoreStatus = true;
			try
			{
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoKhamYeuCau.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(0).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(this._QMSProperties.MaKhoaKhamBenh).And(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số QMS bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.txtSoKhamYeuCau.SelectAll();
						this.txtSoKhamYeuCau.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdKhamYC, Utility.sDbnull(objQms.SoQms), this._QMSProperties.SoYeucau);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkLaythemsoYC.Checked)
					{
						soluong = (int)this.nmrLaythemsoYC.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						this.LaySokham(1, this.txtSoKhamYeuCau, Utility.sDbnull(this._QMSProperties.MaKhoaYeuCau), "ALL", 0, 0);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaYeuCau, this.cmdKhamYC, Utility.sDbnull(this.txtSoKhamYeuCau.Text), this._QMSProperties.SoYeucau);
						}
					}
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.txtSoKhamYeuCau.BackColor = this.cmdKhamYC.BackColor;
					this.txtSoKhamYeuCau.ReadOnly = true;
					this.mnuReprint.Checked = false;
				}
				UIAction._EnableControl(this.cmdKhamYC, true, "");
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004F20 File Offset: 0x00003120
		private void cmdKhamUuTien_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			UIAction._EnableControl(this.cmdKhamUuTien, false, "");
			bool RestoreStatus = true;
			try
			{
				this.loaisoqms = "SOKHAM";
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoKhamUuTien.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(0).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(this._QMSProperties.MaKhoaKhamBenh).And(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số QMS bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.txtSoKhamUuTien.SelectAll();
						this.txtSoKhamUuTien.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdKhamUuTien, Utility.sDbnull(objQms.SoQms), this._QMSProperties.Souutien);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkLaythemsouutien.Checked)
					{
						soluong = (int)this.nmrLaythemsoUutien.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						this.LaySokham(1, this.txtSoKhamUuTien, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituonguutien, 0, 1);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdKhamUuTien, Utility.sDbnull(this.txtSoKhamUuTien.Text), this._QMSProperties.Souutien);
						}
					}
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.txtSoKhamUuTien.BackColor = this.cmdKhamUuTien.BackColor;
					this.txtSoKhamUuTien.ReadOnly = true;
					this.mnuReprint.Checked = false;
				}
				UIAction._EnableControl(this.cmdKhamUuTien, true, "");
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000051BC File Offset: 0x000033BC
		private void cmdSotiemchung_uutien_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			UIAction._EnableControl(this.cmdSotiemchung_uutien, false, "");
			bool RestoreStatus = true;
			try
			{
				this.loaisoqms = "SOTIEMCHUNG";
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtsokhacUutien.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(2).And(KcbQm.Columns.UuTien).IsEqualTo(1).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(this._QMSProperties.MaKhoaKhamBenh).And(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số QMS bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.txtsokhacUutien.SelectAll();
						this.txtsokhacUutien.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdSotiemchung_uutien, Utility.sDbnull(objQms.SoQms), this._QMSProperties.SokhacUutien);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkLaythemsokhacUutien.Checked)
					{
						soluong = (int)this.nmrLaythemsokhacUutien.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						this.LaySokham(1, this.txtsokhacUutien, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongkhac, 2, 1);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdSotiemchung_uutien, Utility.sDbnull(this.txtsokhacUutien.Text), this._QMSProperties.SokhacUutien);
						}
					}
					Utility.DefaultNow(this);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.txtsokhacUutien.BackColor = this.cmdSotiemchung_uutien.BackColor;
					this.txtsokhacUutien.ReadOnly = true;
					this.mnuReprint.Checked = false;
				}
				UIAction._EnableControl(this.cmdSotiemchung_uutien, true, "");
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000546C File Offset: 0x0000366C
		private void EmptyFolderContents(string folderName)
		{
			try
			{
				foreach (string str in Directory.GetDirectories(folderName))
				{
					try
					{
						Directory.Delete(str, true);
					}
					catch (Exception exception)
					{
						Exception exception2 = exception;
						Debug.WriteLine(exception2);
					}
				}
				foreach (string str2 in Directory.GetFiles(folderName))
				{
					try
					{
						File.Delete(str2);
					}
					catch (Exception exception3)
					{
						Exception exception2 = exception3;
						Debug.WriteLine(exception2);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005538 File Offset: 0x00003738
		private void frm_SoKham_Load(object sender, EventArgs e)
		{
			this.LaySokham(0, this.txtSoKham, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongdichvu, 0, 0);
			this.LaySokham(0, this.txtSoKhamUuTien, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), "ALL", 0, 1);
			this.LaySokham(0, this.txtSoKhamYeuCau, Utility.sDbnull(this._QMSProperties.MaKhoaYeuCau), "ALL", 0, 0);
			this.LaySokham(0, this.txtSoKhamBHYT, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongbhyt, 0, 0);
			this.LaySokham(0, this.txtsokhac, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongkhac, 2, 0);
			this.LaySokham(0, this.txtsokhacUutien, Utility.sDbnull(this._QMSProperties.MaKhoaKhamBenh), this._QMSProperties.madoituongkhac, 2, 1);
			this.hasLoaded = true;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005644 File Offset: 0x00003844
		private void InPhieuKham(string tenkhoa, Button button, string sokham, string tensoQMS)
		{
			try
			{
				Utility.WaitNow(this);
				UIAction._EnableControl(button, false, "");
				DataTable dataTable = new DataTable();
				Utility.AddColumToDataTable(ref dataTable, "So_Kham", typeof(string));
				DataRow row = dataTable.NewRow();
				row["So_Kham"] = Utility.sDbnull(sokham);
				dataTable.Rows.Add(row);
				CRPT_SOKHAM crpt_sokham = new CRPT_SOKHAM();
				crpt_sokham.SetDataSource(dataTable);
				crpt_sokham.SetParameterValue("TEN_BENH_VIEN", this._QMSProperties.TenBenhVien);
				string str2 = frm_SoKham.NgayIn(DateTime.Now);
				crpt_sokham.SetParameterValue("PrintDate", str2);
				if (this.loaisoqms == "SOKHAM")
				{
					crpt_sokham.SetParameterValue("TenKhoa", Utility.sDbnull(tenkhoa));
				}
				else
				{
					crpt_sokham.SetParameterValue("TenKhoa", Utility.sDbnull(this._QMSProperties.TenKhoaKhamBenhKhac));
				}
				crpt_sokham.SetParameterValue("LoaiDoiTuong", tensoQMS);
				if (this.loaisoqms == "SOKHAM")
				{
					crpt_sokham.SetParameterValue("NoiChokham", this._QMSProperties.QuaySokham);
				}
				else
				{
					crpt_sokham.SetParameterValue("NoiChokham", this._QMSProperties.QuaySokhac);
				}
				if (!string.IsNullOrEmpty(this._QMSProperties.PrinterName))
				{
					crpt_sokham.PrintOptions.PrinterName = Utility.sDbnull(this._QMSProperties.PrinterName);
				}
				crpt_sokham.PrintToPrinter(1, false, 0, 0);
				UIAction._EnableControl(button, true, "");
				button.Focus();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in số khám\n" + ex.Message);
			}
			finally
			{
				UIAction._EnableControl(button, true, "");
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005858 File Offset: 0x00003A58
		private void LaySokham(int status, TextBox txt, string MaKhoa, string madoituongkcb, int loaiQms, byte uutien)
		{
			try
			{
				int num = 0;
				int sttkham = 0;
				StoredProcedure procedure = SPs.QmsTaoso(new int?(status), this._QMSProperties.MaQuay, MaKhoa, new int?(-1), madoituongkcb, new int?(num), new int?(sttkham), new bool?(this._QMSProperties.PrintStatus), new byte?(uutien), new int?(loaiQms), new int?(-1), new int?(-1), new int?(-1));
				procedure.Execute();
				num = Utility.Int32Dbnull(procedure.OutputValues[0]);
				string str = Utility.sDbnull(num);
				if (Utility.Int32Dbnull(num) < 10)
				{
					str = Utility.FormatNumberToString(num, "00");
				}
				txt.Text = Utility.sDbnull(str);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thực hiện lấy số thứ tự tiếp đón\n" + ex.Message);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005958 File Offset: 0x00003B58
		public static string NgayIn(DateTime dt)
		{
			string str = "Ngày ";
			return string.Concat(new object[]
			{
				str,
				Strings.Right("0" + dt.Day.ToString(), 2),
				"/",
				Strings.Right("0" + dt.Month.ToString(), 2),
				"/",
				dt.Year,
				" ",
				Strings.Right("0" + dt.Hour.ToString(), 2),
				":",
				Strings.Right("0" + dt.Minute.ToString(), 2),
				":",
				Strings.Right("0" + dt.Second.ToString(), 2)
			});
		}

		// Token: 0x0400000D RID: 13
		private QMSProperties _QMSProperties;

		// Token: 0x0400000E RID: 14
		private bool hasLoaded = false;

		// Token: 0x0400000F RID: 15
		private string loaisoqms = "";

		// Token: 0x04000010 RID: 16
		private bool Reprint = false;
	}
}
