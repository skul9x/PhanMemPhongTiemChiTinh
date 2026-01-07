using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using UpdateVer.WS;
using VNS.Properties;

namespace UpdateVersion
{
	// Token: 0x02000003 RID: 3
	public partial class UpdateVersion : Form
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000206C File Offset: 0x0000026C
		private string SDbnull(object obj)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = string.Empty;
			}
			else
			{
				result = this.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020AC File Offset: 0x000002AC
		private string SDbnull(object obj, object defaultVal)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = defaultVal.ToString();
			}
			else
			{
				result = this.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020EC File Offset: 0x000002EC
		private string DoTrim(string value)
		{
			return value.TrimStart(new char[0]).TrimEnd(new char[0]);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002118 File Offset: 0x00000318
		public UpdateVersion()
		{
			this.InitializeComponent();
			base.Shown += this.UpdateVersion_Shown;
			base.KeyDown += this.UpdateVersion_KeyDown;
			this.Try2ReadApp();
			this.KillProcess(this._appName);
			this.ReadConfig();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021A4 File Offset: 0x000003A4
		private void UpdateVersion_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.OpenProcess(this._appName);
				this.Try2ExitApp();
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021D9 File Offset: 0x000003D9
		private void UpdateVersion_Shown(object sender, EventArgs e)
		{
			Thread.Sleep(1);
			Application.DoEvents();
			this.StartUpdateVersion();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021F0 File Offset: 0x000003F0
		private void Try2ReadApp()
		{
			try
			{
				string startupFile = Application.StartupPath + "\\Startup.txt";
				if (File.Exists(startupFile))
				{
					this._appName = Application.StartupPath + "\\" + this.GetFirstValueFromFile(startupFile);
				}
			}
			catch
			{
				this._appName = Application.StartupPath + "\\Core.exe";
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002268 File Offset: 0x00000468
		private string GetFirstValueFromFile(string fileName)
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
					using (StreamReader _Reader = new StreamReader(fileName))
					{
						object obj = _Reader.ReadLine();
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

		// Token: 0x0600000A RID: 10 RVA: 0x000022F4 File Offset: 0x000004F4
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

		// Token: 0x0600000B RID: 11 RVA: 0x00002330 File Offset: 0x00000530
		private void UpdateVersion_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002334 File Offset: 0x00000534
		private DataTable GetVersion()
		{
			DataTable result;
			try
			{
				DataTable dt = new DataTable("SysVersions");
				using (SqlConnection conn = new SqlConnection(this._sqlConnectionString))
				{
					conn.Open();
					SqlDataAdapter sqlDa = new SqlDataAdapter(new SqlCommand
					{
						Connection = conn,
						CommandText = "sys_getVersions",
						CommandType = CommandType.StoredProcedure
					});
					sqlDa.Fill(dt);
					conn.Close();
				}
				result = dt;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023DC File Offset: 0x000005DC
		private void StartUpdateVersion()
		{
			try
			{
				this.Syserr = false;
				this.Cursor = Cursors.WaitCursor;
				DataTable dtData = this.GetVersion();
				if (dtData != null && dtData.Rows.Count > 0)
				{
					DataTable dtLastVersion = dtData.Clone();
					foreach (object obj in dtData.Rows)
					{
						DataRow dr = (DataRow)obj;
						string fullfilePath;
						if (this.SDbnull(dr["sFolder"], "") != "")
						{
							fullfilePath = string.Concat(new string[]
							{
								Application.StartupPath,
								"\\",
								this.SDbnull(dr["sFolder"], ""),
								"\\",
								this.SDbnull(dr["sFileName"], "")
							});
						}
						else
						{
							fullfilePath = Application.StartupPath + "\\" + this.SDbnull(dr["sFileName"], "");
						}
						if (!File.Exists(fullfilePath))
						{
							this.InsertNewRow(dr, dtData, ref dtLastVersion);
						}
						else
						{
							FileVersionInfo _FileVersionInfo = FileVersionInfo.GetVersionInfo(fullfilePath);
							FileInfo fI = new FileInfo(fullfilePath);
							long ticks = fI.LastWriteTime.Ticks;
							string sVersion = this.SDbnull(_FileVersionInfo.ProductVersion, "");
							if (!sVersion.Equals(dr["sVersion"]) || this.Int64Dbnull(dr["tick"], -1) > ticks)
							{
								this.InsertNewRow(dr, dtData, ref dtLastVersion);
							}
						}
					}
					dtLastVersion.AcceptChanges();
					Application.DoEvents();
					if (dtLastVersion.Rows.Count > 0)
					{
						this.Tientrinh.Maximum = dtLastVersion.Rows.Count;
						this.Tientrinh.Minimum = 0;
						this.Tientrinh.Step = 1;
						this.Tientrinh.Value = 1;
						foreach (object obj2 in dtLastVersion.Rows)
						{
							DataRow dr = (DataRow)obj2;
							string fullfilePath;
							string fullfilePath_rar;
							if (this.SDbnull(dr["sFolder"], "") != "")
							{
								fullfilePath = string.Concat(new string[]
								{
									Application.StartupPath,
									"\\",
									this.SDbnull(dr["sFolder"], ""),
									"\\",
									this.SDbnull(dr["sFileName"], "")
								});
								fullfilePath_rar = string.Concat(new string[]
								{
									Application.StartupPath,
									"\\",
									this.SDbnull(dr["sFolder"], ""),
									"\\",
									this.SDbnull(dr["sRarFileName"], "")
								});
							}
							else
							{
								fullfilePath = Application.StartupPath + "\\" + this.SDbnull(dr["sFileName"], "");
								fullfilePath_rar = Application.StartupPath + "\\" + this.SDbnull(dr["sRarFileName"], "");
							}
							string trueFile = (this.Int32Dbnull(dr["intRar"], 0) == 0) ? fullfilePath : fullfilePath_rar;
							if (this.Tientrinh.Value + 1 > this.Tientrinh.Maximum)
							{
								this.Tientrinh.Value = this.Tientrinh.Maximum;
							}
							else
							{
								this.Tientrinh.Value++;
							}
							Application.DoEvents();
							this.lblStatus.Visible = true;
							this.lblStatus.Text = "Đang cập nhật: " + fullfilePath + "...";
							Application.DoEvents();
							if (!Directory.Exists(Path.GetDirectoryName(trueFile)))
							{
								Directory.CreateDirectory(Path.GetDirectoryName(trueFile));
							}
							this.SaveOldDLL(fullfilePath);
							byte[] objData = dr["objData"] as byte[];
							MemoryStream ms = new MemoryStream(objData);
							FileStream fs = new FileStream(trueFile, FileMode.Create, FileAccess.Write);
							ms.WriteTo(fs);
							ms.Flush();
							fs.Close();
							try
							{
								if (this.Int32Dbnull(dr["intRar"], 0) == 1)
								{
									if (!File.Exists(Application.StartupPath + "\\WinRAR\\WinRAR.exe"))
									{
										MessageBox.Show("Bạn cần copy chương trình giải nén file vào tại đường dẫn sau " + Application.StartupPath + "\\WinRAR\\WinRAR.exe");
										this.Syserr = true;
										return;
									}
									string pStartupPath = trueFile;
									ProcessStartInfo info = new ProcessStartInfo();
									this.lblStatus.Text = "Giải nén:" + this.SDbnull(dr["sFileName"]).ToString() + "...";
									info.FileName = Application.StartupPath + "\\WinRAR\\WinRAR.exe";
									info.Arguments = string.Concat(new object[]
									{
										"e -pSYSMAN -o+ ",
										Strings.Chr(34),
										pStartupPath,
										Strings.Chr(34),
										" ",
										Strings.Chr(34),
										Path.GetDirectoryName(trueFile),
										Strings.Chr(34)
									});
									info.WindowStyle = ProcessWindowStyle.Hidden;
									Process pro = Process.Start(info);
									pro.WaitForExit();
								}
							}
							catch (Exception ex)
							{
								MessageBox.Show("Lỗi khi thực hiện giải nén file-->" + ex.Message);
								this.Syserr = true;
							}
						}
						this.lblStatus.Text = "Đã cập nhật xong. Xin vui lòng chờ trong giây lát...";
						if (Debugger.IsAttached)
						{
							this.cmdUpdate.Visible = true;
							this.cmdExit.Visible = true;
						}
					}
					else
					{
						this.lblStatus.Visible = true;
						this.cmdUpdate.Visible = true;
						this.lblStatus.Text = "Các phiên bản bạn đang dùng là mới nhất";
					}
					this.Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
			finally
			{
				this.lblStatus.Visible = true;
				this.cmdUpdate.Visible = true;
				this.lblStatus.Text = "Các phiên bản bạn đang dùng là mới nhất";
				if (!this.Syserr)
				{
					this.OpenProcess(this._appName);
				}
				this.Try2ExitApp();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002BC8 File Offset: 0x00000DC8
		public void ReadConfig()
		{
			try
			{
				WS._AdminWS = new LoginWS();
				string path = Application.StartupPath + "\\Properties";
				ConfigProperties configProperties = PropertyLib.GetConfigProperties(path);
				string serverName = configProperties.DataBaseServer;
				string sUName = configProperties.UID;
				string sPwd = configProperties.PWD;
				string sDbName = configProperties.DataBaseName;
				WS._AdminWS.Url = configProperties.WSURL;
				if (configProperties.RunUnderWS)
				{
					WS._AdminWS.GetConnectionString(ref serverName, ref sDbName, ref sUName, ref sPwd, UpdateVersion.GetIpAddress());
				}
				this._sqlConnectionString = string.Concat(new string[]
				{
					"workstation id=",
					serverName,
					";packet size=4096;data source=",
					serverName,
					";persist security info=False;initial catalog=",
					sDbName,
					";uid=",
					sUName,
					";pwd=",
					sPwd
				});
			}
			catch (Exception ex)
			{
				this._sqlConnectionString = "";
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002CD4 File Offset: 0x00000ED4
		private static string GetIpAddress()
		{
			string result;
			try
			{
				result = Dns.Resolve(Dns.GetHostName()).AddressList[0].ToString();
			}
			catch (Exception ex)
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002D18 File Offset: 0x00000F18
		private bool IsNumeric(object Value)
		{
			return Information.IsNumeric(Value);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002D30 File Offset: 0x00000F30
		private int Int32Dbnull(object obj, object DefaultVal)
		{
			int result;
			if (obj == null || obj == DBNull.Value || !this.IsNumeric(obj))
			{
				result = Convert.ToInt32(DefaultVal);
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002D70 File Offset: 0x00000F70
		private long Int64Dbnull(object obj, object DefaultVal)
		{
			long result;
			if (obj == null || obj == DBNull.Value || !this.IsNumeric(obj))
			{
				result = Convert.ToInt64(DefaultVal);
			}
			else
			{
				result = Convert.ToInt64(obj);
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public void SaveOldDLL(string pv_sFileName)
		{
			try
			{
				if (!Directory.Exists(Application.StartupPath + "\\OldVersions"))
				{
					Directory.CreateDirectory(Application.StartupPath + "\\OldVersions");
				}
				if (!Directory.Exists(Path.GetDirectoryName(Application.StartupPath + "\\OldVersions\\" + pv_sFileName)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(Application.StartupPath + "\\OldVersions\\" + pv_sFileName));
				}
				if (File.Exists(Application.StartupPath + "\\" + pv_sFileName))
				{
					File.Copy(Application.StartupPath + "\\" + pv_sFileName, Application.StartupPath + "\\OldVersions\\" + pv_sFileName, true);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002E88 File Offset: 0x00001088
		public void InsertNewRow(DataRow dr, DataTable pv_SourceTable, ref DataTable pv_DS)
		{
			try
			{
				DataRow DRLastestV = pv_DS.NewRow();
				foreach (object obj in pv_SourceTable.Columns)
				{
					DataColumn col = (DataColumn)obj;
					DRLastestV[col.ColumnName] = dr[col.ColumnName];
				}
				pv_DS.Rows.Add(DRLastestV);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002F34 File Offset: 0x00001134
		private void OpenProcess(string appName)
		{
			try
			{
				Process.Start(appName);
			}
			catch
			{
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002F64 File Offset: 0x00001164
		private void KillProcess(string appName)
		{
			try
			{
				appName = Path.GetFileNameWithoutExtension(appName);
				Process[] arrProcess = Process.GetProcessesByName(appName);
				if (arrProcess.Length > 0)
				{
					arrProcess[0].Kill();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002FB4 File Offset: 0x000011B4
		private bool ExistsProcess(string processName)
		{
			bool result;
			try
			{
				Process[] arrProcess = Process.GetProcessesByName(processName);
				result = (arrProcess.Length > 0);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002FEC File Offset: 0x000011EC
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this.OpenProcess(this._appName);
			this.Try2ExitApp();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003003 File Offset: 0x00001203
		private void cmdUpdate_Click_1(object sender, EventArgs e)
		{
			this.StartUpdateVersion();
		}

		// Token: 0x04000001 RID: 1
		private string _appName = Application.StartupPath + "\\Core.exe";

		// Token: 0x04000002 RID: 2
		private bool Syserr = false;

		// Token: 0x04000003 RID: 3
		private string _sqlConnectionString = "";
	}
}
