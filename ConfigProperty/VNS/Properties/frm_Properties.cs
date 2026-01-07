using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using VNS.Libs;

namespace VNS.Properties
{
	// Token: 0x02000002 RID: 2
	public partial class frm_Properties : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public frm_Properties()
		{
			this.InitializeComponent();
			base.Load += this.frm_Properties_Load;
			base.FormClosing += this.frm_Properties_FormClosing;
			base.KeyDown += this.frm_Properties_KeyDown;
			this.grdProperties.PropertyValueChanged += this.grdProperties_PropertyValueChanged;
			this.cmdTestDB.Click += this.cmdTestDB_Click;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020E4 File Offset: 0x000002E4
		private void cmdTestDB_Click(object sender, EventArgs e)
		{
			try
			{
				this.Cursor = Cursors.WaitCursor;
				this.SetMsg(this.lblMsg1, "", true);
				string sConnectionString = string.Concat(new string[]
				{
					"Server=",
					PropertyLib._ConfigProperties.DataBaseServer,
					";Database=",
					PropertyLib._ConfigProperties.DataBaseName,
					";uid=",
					PropertyLib._ConfigProperties.UID,
					";pwd=",
					PropertyLib._ConfigProperties.PWD
				});
				using (SqlConnection Conn = new SqlConnection(sConnectionString))
				{
					Conn.Open();
					this.SetMsg(this.lblMsg1, "Connect suceeded", true);
				}
			}
			catch (Exception ex)
			{
				this.SetMsg(this.lblMsg1, ex.Message, true);
			}
			finally
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002204 File Offset: 0x00000404
		public void SetMsg(Label lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002240 File Offset: 0x00000440
		private void grdProperties_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002244 File Offset: 0x00000444
		private void frm_Properties_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdCancel_Click(this.cmdCancel, new EventArgs());
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002275 File Offset: 0x00000475
		private void frm_Properties_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002278 File Offset: 0x00000478
		private void frm_Properties_Load(object sender, EventArgs e)
		{
			globalVariables.m_strPropertiesFolder = Application.StartupPath + "\\Properties\\";
			PropertyLib._ConfigProperties = PropertyLib.GetConfigProperties();
			this._property = PropertyLib._ConfigProperties;
			this.grdProperties.SelectedObject = this._property;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022B6 File Offset: 0x000004B6
		private void cmdOK_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(this._property);
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022D4 File Offset: 0x000004D4
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x04000001 RID: 1
		private object _property = null;
	}
}
