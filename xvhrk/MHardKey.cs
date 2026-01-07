using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Security;
using xvect;

namespace xvhrk
{
	// Token: 0x02000010 RID: 16
	public class MHardKey
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00012A7C File Offset: 0x00010E7C
		public MHardKey(string _AppType, int _loopNum, bool ShowCheckingKey)
		{
			this.pwd = "";
			this.loopNum = 1;
			this.loopNum = _loopNum;
			Utils.MFS.AppType = _AppType;
			Application.DoEvents();
			this.AppType = _AppType;
			this.GenKey = HardWare.Value(_AppType);
			this.RegKey = HardWare.GetKey(this.GenKey);
			Utils.bHasFound = true;
			try
			{
				if (ShowCheckingKey)
				{
					Utils.MFS.Close();
				}
			}
			catch (Exception ex)
			{
				Utils.MFS.Close();
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00012B28 File Offset: 0x00010F28
		private void Checking()
		{
			this._ShowForm(Utils.MFS);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00012B38 File Offset: 0x00010F38
		public void _ShowForm(Form f)
		{
			try
			{
				bool invokeRequired = f.InvokeRequired;
				if (invokeRequired)
				{
					f.Invoke(new MHardKey.ShowForm(this._ShowForm), new object[]
					{
						f
					});
				}
				else
				{
					Utils.MFS.Show();
					Application.DoEvents();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00012BAC File Offset: 0x00010FAC
		public void AutoGenKey(string FENfolder, string productKey)
		{
			string path = FENfolder + "\\ltlruntimelic.fen";
			string path2 = FENfolder + "\\ltlrtlic.rtm";
			string path3 = FENfolder + "\\LicPath.txt";
			List<string> list = new List<string>();
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				bool flag = !File.Exists(path);
				if (flag)
				{
					string[] files = Directory.GetFiles(Application.StartupPath, "*.FEN");
					flag = (files.Length <= 0);
					if (flag)
					{
						MessageBox.Show("FEN file not found");
						return;
					}
					path = files[0];
				}
				StreamReader streamReader = new StreamReader(path);
				try
				{
					while (streamReader.Peek() > 0)
					{
						string text = streamReader.ReadLine();
						flag = (text != null);
						if (flag)
						{
							string[] array = text.Split(new char[]
							{
								','
							});
							flag = (array.Length == 2);
							if (flag)
							{
								encrypt.sPwd = productKey.Trim();
								list.Add(array[0] + "," + encrypt.Mahoa(array[1]));
							}
						}
					}
				}
				finally
				{
					flag = (streamReader != null);
					if (flag)
					{
						((IDisposable)streamReader).Dispose();
					}
				}
				StreamWriter streamWriter = new StreamWriter(path2);
				try
				{
					try
					{
						foreach (string value in list)
						{
							streamWriter.WriteLine(value);
						}
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					flag = (streamWriter != null);
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
				StreamWriter streamWriter2 = new StreamWriter(path3);
				try
				{
					try
					{
						foreach (string text2 in list)
						{
							streamWriter2.WriteLine("ltlrtlic.rtm");
						}
					}
					finally
					{
						List<string>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					streamWriter2.Flush();
					streamWriter2.Close();
				}
				finally
				{
					flag = (streamWriter2 != null);
					if (flag)
					{
						((IDisposable)streamWriter2).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000059 RID: 89
		private string AppType;

		// Token: 0x0400005A RID: 90
		public string GenKey;

		// Token: 0x0400005B RID: 91
		public string RegKey;

		// Token: 0x0400005C RID: 92
		public string pwd;

		// Token: 0x0400005D RID: 93
		public int loopNum;

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x060000D9 RID: 217
		public delegate void _CheckKing();

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x060000DD RID: 221
		public delegate void ShowForm(Form f);
	}
}
