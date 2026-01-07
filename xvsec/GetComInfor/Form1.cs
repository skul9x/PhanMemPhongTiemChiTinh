using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Leadtools.Demos.Database;
using Microsoft.VisualBasic;
using Security;
using SView.Users;
using xvect;

namespace GetComInfor
{
	// Token: 0x02000006 RID: 6
	public partial class Form1 : Form
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00003704 File Offset: 0x00001904
		public Form1()
		{
			this.InitializeComponent();
			base.KeyDown += this.Form1_KeyDown;
			this.cmdAddUser.Click += this.cmdAddUser_Click;
			this.cmdEditUser.Click += this.cmdEditUser_Click;
			this.cmdDelUser.Click += this.cmdDelUser_Click;
			this.cmdReload.Click += this.cmdReload_Click;
			this.dataGridUsers.DoubleClick += this.dataGridUsers_DoubleClick;
			this.dataGridUsers.CurrentCellChanged += this.dataGridUsers_CurrentCellChanged;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000037FC File Offset: 0x000019FC
		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F5)
			{
				this.LoadUsers();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003822 File Offset: 0x00001A22
		private void cmdGenKey_Click(object sender, EventArgs e)
		{
			this.txtKey.Text = HardWare.GetKey(this.txtValue.Text.Trim());
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003848 File Offset: 0x00001A48
		private void cmdMakeLicense_Click(object sender, EventArgs e)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				encrypt.sPwd = "USBDONGLE_" + this.txtValue.Tag.ToString();
				string value = encrypt.Mahoa(this.txtUSBSerial.Text.Trim());
				using (StreamWriter streamWriter = new StreamWriter(this.m_strUSBSerialConfigPath))
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003900 File Offset: 0x00001B00
		public static string GetYYYYMMDD(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003964 File Offset: 0x00001B64
		private void cmdGo_Click(object sender, EventArgs e)
		{
			string b = Form1.GetYYYYMMDD(DateTime.Now) + "@@@" + this.txtpwd2open.Tag.ToString();
			if (this.txtpwd2open.Text.Trim() == b)
			{
				this.pnlMain.BringToFront();
			}
			else
			{
				this.txtpwd2open.Focus();
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000039D0 File Offset: 0x00001BD0
		private void cmdGiaiMa_Click(object sender, EventArgs e)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				encrypt.sPwd = this.txtpass.Text.Trim();
				this.txtClearValue.Text = encrypt.GiaiMa(this.txtEncryptValue.Text);
			}
			catch
			{
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003A40 File Offset: 0x00001C40
		private void cmdMahoa_Click(object sender, EventArgs e)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				encrypt.sPwd = this.txtpass.Text.Trim();
				this.txtClearValue.Text = encrypt.Mahoa(this.txtEncryptValue.Text);
			}
			catch
			{
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003AB0 File Offset: 0x00001CB0
		private void cmdSaveExpFile_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					Encrypt encrypt = new Encrypt();
					encrypt.UpdateAlgName(encrypt.AlgName);
					encrypt.sPwd = this.cboAppType.Text.Trim() + this.txtKey.Text.Trim();
					this.SaveValue2File(saveFileDialog.FileName, string.Concat(new string[]
					{
						encrypt.Mahoa(Form1.GetYYYYMMDD(this.dtpExpiredDate.Value)),
						"|",
						this.txtCusName.Text.Trim(),
						"|",
						this.txtKey.Text.Trim()
					}));
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003B9C File Offset: 0x00001D9C
		public void SaveValue2File(string fileName, string value)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName))
				{
					streamWriter.Write(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003C04 File Offset: 0x00001E04
		public void SaveValue2File(string fileName, List<string> values)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName))
				{
					string text = "";
					foreach (string str in values)
					{
						text = text + str + ",";
					}
					if (text.Length > 0)
					{
						text = text.Substring(0, text.Length - 1);
					}
					streamWriter.WriteLine(text);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003CE0 File Offset: 0x00001EE0
		public string GetFirstValueFromFile(string fileName)
		{
			string result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = "";
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						object obj = streamReader.ReadLine();
						if (obj == null)
						{
							result = "";
						}
						else
						{
							result = obj.ToString().Trim();
						}
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003D6C File Offset: 0x00001F6C
		public List<string> GetAllValuesFromFile(string fileName)
		{
			List<string> list = new List<string>();
			List<string> result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = list;
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						string text = streamReader.ReadLine();
						if (text.Trim() == "")
						{
							return list;
						}
						list.Add(text);
					}
					result = list;
				}
			}
			catch
			{
				result = list;
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003E04 File Offset: 0x00002004
		public string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003E6E File Offset: 0x0000206E
		private void dataGridUsers_DoubleClick(object sender, EventArgs e)
		{
			this.cmdEditUser_Click(this.cmdEditUser, e);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003E80 File Offset: 0x00002080
		private void dataGridUsers_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.dataGridUsers.CurrentRow != null && this.dataGridUsers.CurrentRow.RowType == RowType.Record)
				{
					DataRow row = ((DataRowView)this.dataGridUsers.CurrentRow.DataRow).Row;
					string id = row["id"].ToString();
					UserInfo userInfo = this.usersDB.LoadUser(id);
					this.txtCusName.Text = userInfo.CusName;
					this.txtKey.Text = userInfo.CusKey;
					this.txtValue.Text = userInfo.HardwareID;
					this.dtpExpiredDate.Text = userInfo.Exp;
					this.cboAppType.Text = userInfo.AppName;
					this.cmdEditUser.Enabled = (this.dataGridUsers.RowCount > 0);
					this.cmdDelUser.Enabled = (this.dataGridUsers.RowCount > 0);
				}
				else
				{
					this.cmdEditUser.Enabled = false;
					this.cmdDelUser.Enabled = false;
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003FCC File Offset: 0x000021CC
		private void cmdAddUser_Click(object sender, EventArgs e)
		{
			this.AddUser();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003FD6 File Offset: 0x000021D6
		private void cmdEditUser_Click(object sender, EventArgs e)
		{
			this.ModifyUser();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003FE0 File Offset: 0x000021E0
		private void cmdDelUser_Click(object sender, EventArgs e)
		{
			this.DeleteUser();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003FEA File Offset: 0x000021EA
		private void cmdReload_Click(object sender, EventArgs e)
		{
			this.LoadUsers();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003FF4 File Offset: 0x000021F4
		private void LoadUsers()
		{
			try
			{
				this.usersDB = new UsersDB(Application.StartupPath + "\\Customers.xml");
				this.usersDB.ReLoadDatabase();
				this.SetDataSourceForDataGridView(this.dataGridUsers, this.usersDB.DB.Tables[0], false, true, "", "CusName DESC");
			}
			catch
			{
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004074 File Offset: 0x00002274
		public void SetDataSourceForDataGridView(GridEX varDataGridView, DataTable DataSource, bool AutogeneratedColumns, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004164 File Offset: 0x00002364
		private void RemoveColumn(DataGrid dg, string table, string column)
		{
			DataGridTableStyle dataGridTableStyle = dg.TableStyles[table];
			if (dataGridTableStyle != null)
			{
				DataGridColumnStyle dataGridColumnStyle = dataGridTableStyle.GridColumnStyles[column];
				if (dataGridColumnStyle != null)
				{
					dataGridTableStyle.GridColumnStyles.Remove(dataGridColumnStyle);
				}
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000041B0 File Offset: 0x000023B0
		private void AddUser()
		{
			try
			{
				UserPropertiesDlg userPropertiesDlg = new UserPropertiesDlg();
				userPropertiesDlg.Edit = false;
				if (userPropertiesDlg.ShowDialog(this) == DialogResult.OK)
				{
					UserInfo user = userPropertiesDlg.User;
					this.usersDB.AddUser(ref user);
					this.usersDB.Save();
				}
			}
			catch
			{
			}
			finally
			{
				if (this.dataGridUsers.CurrentRow != null && this.dataGridUsers.CurrentRow.RowType == RowType.Record)
				{
					this.cmdEditUser.Enabled = (this.dataGridUsers.RowCount > 0);
					this.cmdDelUser.Enabled = (this.dataGridUsers.RowCount > 0);
				}
				else
				{
					this.cmdEditUser.Enabled = false;
					this.cmdDelUser.Enabled = false;
				}
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000042B0 File Offset: 0x000024B0
		private void DeleteUser()
		{
			try
			{
				if (this.dataGridUsers.CurrentRow != null && this.dataGridUsers.CurrentRow.RowType == RowType.Record)
				{
					DataRow row = ((DataRowView)this.dataGridUsers.CurrentRow.DataRow).Row;
					this.usersDB.RemoveUser(row["Id"].ToString());
					this.usersDB.Save();
				}
			}
			catch
			{
			}
			finally
			{
				if (this.dataGridUsers.CurrentRow != null && this.dataGridUsers.CurrentRow.RowType == RowType.Record)
				{
					this.cmdEditUser.Enabled = (this.dataGridUsers.RowCount > 0);
					this.cmdDelUser.Enabled = (this.dataGridUsers.RowCount > 0);
				}
				else
				{
					this.cmdEditUser.Enabled = false;
					this.cmdDelUser.Enabled = false;
				}
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000043DC File Offset: 0x000025DC
		private void ModifyUser()
		{
			if (this.dataGridUsers.CurrentRow != null && this.dataGridUsers.CurrentRow.RowType == RowType.Record)
			{
				DataRow row = ((DataRowView)this.dataGridUsers.CurrentRow.DataRow).Row;
				UserPropertiesDlg userPropertiesDlg = new UserPropertiesDlg();
				string id = row["id"].ToString();
				userPropertiesDlg.Edit = true;
				userPropertiesDlg.User = this.usersDB.LoadUser(id);
				if (userPropertiesDlg.ShowDialog(this) == DialogResult.OK)
				{
					this.usersDB.UpdateUser(userPropertiesDlg.User);
					this.usersDB.Save();
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004498 File Offset: 0x00002698
		private void Form1_Load(object sender, EventArgs e)
		{
			this.LoadUsers();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000044A2 File Offset: 0x000026A2
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.txtpass.Text = this.comboBox1.Text;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000044BC File Offset: 0x000026BC
		private void cmdAddUser_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000044C0 File Offset: 0x000026C0
		private void cmSave_Click(object sender, EventArgs e)
		{
			UserInfo userInfo = new UserInfo();
			userInfo.CusName = this.txtCusName.Text;
			userInfo.HardwareID = this.txtValue.Text;
			userInfo.CusKey = this.txtKey.Text.Trim();
			userInfo.Exp = this.dtpExpiredDate.Value.ToString("dd/MM/yyyy");
			userInfo.AppName = this.cboAppType.Text.Trim();
			this.usersDB.AddUser(ref userInfo);
			this.usersDB.Save();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004560 File Offset: 0x00002760
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			DataRow row = ((DataRowView)this.dataGridUsers.CurrentRow.DataRow).Row;
			string id = row["id"].ToString();
			UserInfo userInfo = this.usersDB.LoadUser(id);
			if (userInfo != null)
			{
				userInfo.CusName = this.txtCusName.Text;
				userInfo.HardwareID = this.txtValue.Text;
				userInfo.CusKey = this.txtKey.Text.Trim();
				userInfo.Exp = this.dtpExpiredDate.Value.ToString("dd/MM/yyyy");
				userInfo.AppName = this.cboAppType.Text.Trim();
				this.usersDB.UpdateUser(userInfo);
				this.usersDB.Save();
			}
		}

		// Token: 0x04000019 RID: 25
		private UsersDB usersDB = new UsersDB(Application.StartupPath + "\\Customers.xml");

		// Token: 0x0400001A RID: 26
		private string m_strUSBSerialConfigPath = Application.StartupPath + "\\HID.dat";

		// Token: 0x04000039 RID: 57
		private DataGridView dataGridView1;
	}
}
