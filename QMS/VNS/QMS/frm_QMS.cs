using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using QMS.UCs;
using SubSonic;
using VNS.Core.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;

namespace VNS.QMS
{
	// Token: 0x02000005 RID: 5
	public partial class frm_QMS : Form
	{
		// Token: 0x0600001D RID: 29 RVA: 0x000023B8 File Offset: 0x000005B8
		public frm_QMS()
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
				this.tabkhoaKcb.TabPages.Clear();
				globalVariables.m_strPropertiesFolder = Application.StartupPath;
				this._QMSProperties = frm_QMS.GetQMSProperties();
				base.KeyDown += this.frm_QMS_KeyDown;
				Utility.InitSubSonic(new ConnectionSQL().KhoiTaoKetNoi(), "ORM");
				base.Load += this.frm_QMS_Load;
				this.CauHinh();
				this.cmdConfig.Click += this.cmdConfig_Click;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000249C File Offset: 0x0000069C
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

		// Token: 0x0600001F RID: 31 RVA: 0x00002560 File Offset: 0x00000760
		private void InitControls()
		{
			try
			{
				this.tabkhoaKcb.TabPages.Clear();
				DataTable dtKhoaKcb = frm_QMS.Laydanhmuckhoa("NGOAI", 0);
				foreach (object obj in dtKhoaKcb.Rows)
				{
					DataRow dr = (DataRow)obj;
					DataTable dtData = SPs.QmsLayDanhsachbuongkham(new int?(Utility.Int32Dbnull(dr[DmucKhoaphong.Columns.IdKhoaphong]))).GetDataSet().Tables[0];
					DataTable dtSttKham = SPs.QmsLayMaxSTTKham(new int?(Utility.Int32Dbnull(dr[DmucKhoaphong.Columns.IdKhoaphong])), new int?(-1)).GetDataSet().Tables[0];
					ucQMS _ucQMS = new ucQMS();
					_ucQMS.Init(dtData, dtSttKham, Utility.Int32Dbnull(dr[DmucKhoaphong.Columns.IdKhoaphong]), this._QMSProperties, "ALL");
					TabPage _newPage = new TabPage(Utility.sDbnull(dr[DmucKhoaphong.Columns.TenKhoaphong]));
					this.tabkhoaKcb.TabPages.Add(_newPage);
					_ucQMS.Parent = _newPage;
					Application.DoEvents();
					_newPage.Controls.Add(_ucQMS);
					_ucQMS.AutoScaleMode = AutoScaleMode.None;
					_ucQMS.Dock = DockStyle.Fill;
					_ucQMS.Visible = true;
					Application.DoEvents();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002710 File Offset: 0x00000910
		public static DataTable Laydanhmuckhoa(string NoitruNgoaitru, int PhongChucnang)
		{
			DataTable result;
			try
			{
				SqlQuery sqlQuery = new Select().From(VDmucKhoaphong.Schema).Where(VDmucKhoaphong.Columns.KieuKhoaphong).IsEqualTo("KHOA");
				if (PhongChucnang > -1)
				{
					sqlQuery.And(VDmucKhoaphong.Columns.PhongChucnang).IsEqualTo(PhongChucnang);
				}
				if (NoitruNgoaitru != "ALL")
				{
					sqlQuery.And(VDmucKhoaphong.Columns.NoitruNgoaitru).IsEqualTo(NoitruNgoaitru);
				}
				result = sqlQuery.ExecuteDataSet().Tables[0];
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000027B8 File Offset: 0x000009B8
		private void frm_QMS_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F5)
			{
				this.InitControls();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000027E0 File Offset: 0x000009E0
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

		// Token: 0x06000023 RID: 35 RVA: 0x0000281C File Offset: 0x00000A1C
		private void CauHinh()
		{
			UIAction.SetText(this.lblMessage, this._QMSProperties.TenBenhVien);
			this.UpdateQMSItems();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002840 File Offset: 0x00000A40
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm = new frm_Properties(this._QMSProperties);
			frm.ShowDialog();
			this.CauHinh();
			this.InitControls();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002870 File Offset: 0x00000A70
		private void UpdateQMSItems()
		{
			foreach (object obj in this.tabkhoaKcb.TabPages)
			{
				TabPage _page = (TabPage)obj;
				foreach (object obj2 in _page.Controls)
				{
					Control ucs = (Control)obj2;
					if (ucs.GetType().Equals(typeof(ucQMS)))
					{
						foreach (object obj3 in ucs.Controls)
						{
							Control _item = (Control)obj3;
							if (_item.GetType().Equals(typeof(ucQMSItem)))
							{
								((ucQMSItem)_item).setControlProperties();
							}
						}
					}
				}
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002A04 File Offset: 0x00000C04
		private void frm_QMS_Load(object sender, EventArgs e)
		{
			this.InitControls();
			this.hasLoaded = true;
		}

		// Token: 0x04000001 RID: 1
		private QMSProperties _QMSProperties;

		// Token: 0x04000002 RID: 2
		private bool hasLoaded = false;
	}
}
