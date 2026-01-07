using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000A1 RID: 161
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	internal partial class \u0006\u0004\u0002 : Form
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x00031C88 File Offset: 0x0002E488
		public \u0006\u0004\u0002()
		{
			this.\u0096\u0004\u0002();
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00031C98 File Offset: 0x0002E498
		internal \u0006\u0004\u0002(Type type, \u000F\u0004\u0002 licInfo) : this(type, licInfo, LicenseManager.CurrentContext.UsageMode == LicenseUsageMode.Designtime)
		{
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00031CB0 File Offset: 0x0002E4B0
		internal \u0006\u0004\u0002(Type type, \u000F\u0004\u0002 licInfo, bool designTime)
		{
			this.\u0096\u0004\u0002();
			try
			{
				\u0006\u0004\u0002.\u0094\u0004\u0002(this.\u0011, true);
			}
			catch
			{
			}
			this.\u0004 = type;
			Assembly assembly = type.Assembly;
			foreach (object obj in type.GetCustomAttributes(typeof(\u0012\u0004\u0002), true))
			{
				this.\u0003 = ((\u0012\u0004\u0002)obj).AboutName;
			}
			if (this.\u0003 == null)
			{
				AssemblyProductAttribute assemblyProductAttribute = (AssemblyProductAttribute)Attribute.GetCustomAttribute(assembly, typeof(AssemblyProductAttribute));
				this.\u0003 = assemblyProductAttribute.Product;
			}
			if (this.\u0003.StartsWith("ComponentOne", StringComparison.OrdinalIgnoreCase))
			{
				this.\u0003 = this.\u0003.Substring(12);
			}
			this.\u0003 = this.\u0003.Trim();
			this.\u008B\u0004\u0002(this, this.\u0003);
			this.\u008B\u0004\u0002(this.\u0008, this.\u0003);
			string text = assembly.FullName.Split(new char[]
			{
				','
			})[1].Split(new char[]
			{
				'='
			})[1];
			this.\u008B\u0004\u0002(this, text);
			this.\u008B\u0004\u0002(this.\u000E, text);
			string text2 = text.Split(new char[]
			{
				'.'
			})[2];
			text2 = ((text2.Length == 5) ? text2.Substring(0, 4) : "???");
			this.\u008B\u0004\u0002(this.\u0015, text2);
			this.\u0014.Visible = false;
			foreach (string a in this.\u0092\u0004\u0002(assembly))
			{
				if (string.Equals(a, "SE", StringComparison.OrdinalIgnoreCase))
				{
					this.\u0014.Visible = true;
					break;
				}
			}
			this.\u0005 = licInfo;
			if (this.\u0005 == null)
			{
				designTime = true;
				try
				{
					this.\u0005 = \u000E\u0004\u0002.\u0098\u0004\u0002(type, null);
				}
				catch
				{
					this.\u0005 = new \u000F\u0004\u0002(type, \u0008\u0004\u0002.\u0003);
					this.\u0005.License = new \u001A\u0004\u0002();
				}
			}
			this.\u0011.Text = (this.\u0005.IsValid ? "Deactivate" : "Activate");
			if (this.\u0005.LicenseStatus == \u0008\u0004\u0002.\u0001)
			{
				string value = string.Format("{0}\r\n{1}", this.\u0005.License.UserName, this.\u0005.License.CompanyName);
				this.\u008B\u0004\u0002(this.\u0082, value);
				this.\u008C\u0004\u0002(this.\u0082);
				return;
			}
			if (!designTime)
			{
				this.\u008C\u0004\u0002(this.\u0083);
				return;
			}
			if (this.\u0005.LicenseStatus == \u0008\u0004\u0002.\u0002)
			{
				DateTime dateTime = new DateTime(2000 + this.\u0005.License.Year, this.\u0005.License.Quarter * 4, 1);
				dateTime = dateTime.AddYears(1);
				this.\u008B\u0004\u0002(this.\u0081, dateTime);
				this.\u008C\u0004\u0002(this.\u0081);
				return;
			}
			int num = this.\u0005.EvaluationDaysLeft;
			if (num > 0)
			{
				this.\u008B\u0004\u0002(this.\u0084, num);
				this.\u008C\u0004\u0002(this.\u0084);
				return;
			}
			this.\u008C\u0004\u0002(this.\u0086);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00032028 File Offset: 0x0002E828
		private void \u008B\u0004\u0002(Control ctl, object value)
		{
			string text = ctl.Text;
			ctl.Text = string.Format(text, value);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0003204C File Offset: 0x0002E84C
		private void \u008C\u0004\u0002(Label showLabel)
		{
			foreach (object obj in this.\u0080.Controls)
			{
				Label label = (Label)obj;
				label.Visible = (label == showLabel);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000320B0 File Offset: 0x0002E8B0
		private void \u008D\u0004\u0002(object sender, EventArgs e)
		{
			Process.Start("http://www.componentone.com/Register");
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000320C0 File Offset: 0x0002E8C0
		private void \u008E\u0004\u0002(object sender, EventArgs e)
		{
			Process.Start("http://www.componentone.com/Store");
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x000320D0 File Offset: 0x0002E8D0
		private void \u008F\u0004\u0002(object sender, LinkLabelLinkClickedEventArgs e)
		{
			LinkLabel linkLabel = sender as LinkLabel;
			string text = (string)linkLabel.Tag;
			if (!text.StartsWith("http:", StringComparison.OrdinalIgnoreCase))
			{
				text = "http://www.componentone.com/" + text;
			}
			Process.Start(text);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00032114 File Offset: 0x0002E914
		private void \u0090\u0004\u0002(object sender, EventArgs e)
		{
			string text = this.\u0091\u0004\u0002();
			if (text == null)
			{
				MessageBox.Show("Cannot find the 'C1LicenseActivation.exe' utility.\r\n\r\nPlease run Setup to re-install the product.");
				return;
			}
			Assembly assembly = this.\u0004.Assembly;
			string text2 = assembly.FullName.Split(new char[]
			{
				','
			})[1].Split(new char[]
			{
				'='
			})[1];
			string arg = "SE";
			using (List<string>.Enumerator enumerator = this.\u0092\u0004\u0002(assembly).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					string text3 = enumerator.Current;
					arg = text3;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("/p:{0} /n:{1}", arg, this.\u0003.Replace(' ', '_'));
			if (this.\u0005 != null && this.\u0005.IsValid)
			{
				stringBuilder.AppendFormat(" /d:{0}", this.\u0005.License.Key);
			}
			else
			{
				stringBuilder.Append(" /a");
				string text4 = text2.Split(new char[]
				{
					'.'
				})[2];
				if (text4.Length == 5)
				{
					stringBuilder.AppendFormat(" /x:{0}", text4.Substring(2));
				}
			}
			try
			{
				Process process = Process.Start(text, stringBuilder.ToString());
				process.WaitForExit();
			}
			catch
			{
			}
			base.Close();
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00032290 File Offset: 0x0002EA90
		private string \u0091\u0004\u0002()
		{
			string text = "Software\\ComponentOne\\C1LicenseActivation";
			string text2 = this.\u0091\u0004\u0002(text);
			if (text2 == null && IntPtr.Size == 8)
			{
				text = text.Replace("Software", "Software\\Wow6432Node");
				text2 = this.\u0091\u0004\u0002(text);
			}
			return text2;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000322D0 File Offset: 0x0002EAD0
		private string \u0091\u0004\u0002(string keyName)
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(keyName))
			{
				if (registryKey != null)
				{
					string text = (string)registryKey.GetValue("ApplicationPath");
					if (File.Exists(text))
					{
						return text;
					}
				}
			}
			return null;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00032328 File Offset: 0x0002EB28
		private List<string> \u0092\u0004\u0002(Assembly asm)
		{
			List<string> list = new List<string>();
			foreach (Attribute attribute in asm.GetCustomAttributes(true))
			{
				if (attribute.GetType().Name == "C1ProductInfoAttribute")
				{
					PropertyInfo property = attribute.GetType().GetProperty("ProductCode");
					if (property != null)
					{
						list.Add(property.GetValue(attribute, null).ToString());
					}
				}
			}
			return list;
		}

		// Token: 0x06000651 RID: 1617
		[DllImport("user32.dll", EntryPoint = "SendMessage")]
		private static extern uint \u0093\u0004\u0002(IntPtr hwnd, uint msg, IntPtr wparam, IntPtr lparam);

		// Token: 0x06000652 RID: 1618 RVA: 0x000323A0 File Offset: 0x0002EBA0
		private static void \u0094\u0004\u0002(Button button, bool on)
		{
			button.FlatStyle = FlatStyle.System;
			\u0006\u0004\u0002.\u0093\u0004\u0002(button.Handle, 5644U, IntPtr.Zero, (IntPtr)(on ? 1 : 0));
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000323CC File Offset: 0x0002EBCC
		private void \u0095\u0004\u0002(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start(this.\u008B.Text);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00032400 File Offset: 0x0002EC00
		private void \u0096\u0004\u0002()
		{
			this.\u0006 = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(\u0006\u0004\u0002));
			this.\u0007 = new Button();
			this.\u0008 = new Label();
			this.\u000E = new Label();
			this.\u000F = new Button();
			this.\u0010 = new Button();
			this.\u0011 = new Button();
			this.\u0012 = new PictureBox();
			this.\u0013 = new PictureBox();
			this.\u0014 = new Label();
			this.\u0015 = new Label();
			this.\u0016 = new LinkLabel();
			this.\u0017 = new LinkLabel();
			this.\u0018 = new LinkLabel();
			this.\u0019 = new LinkLabel();
			this.\u001A = new LinkLabel();
			this.\u001B = new LinkLabel();
			this.\u001C = new LinkLabel();
			this.\u001D = new LinkLabel();
			this.\u001E = new LinkLabel();
			this.\u001F = new Label();
			this.\u007F = new ToolTip(this.\u0006);
			this.\u0080 = new Panel();
			this.\u0084 = new Label();
			this.\u0086 = new Label();
			this.\u0081 = new Label();
			this.\u0082 = new Label();
			this.\u0083 = new Label();
			this.\u0087 = new Panel();
			this.\u0088 = new Panel();
			this.\u008A = new Label();
			this.\u0089 = new Label();
			this.\u008B = new LinkLabel();
			this.\u008C = new Panel();
			((ISupportInitialize)this.\u0012).BeginInit();
			((ISupportInitialize)this.\u0013).BeginInit();
			this.\u0080.SuspendLayout();
			this.\u0087.SuspendLayout();
			this.\u0088.SuspendLayout();
			this.\u008C.SuspendLayout();
			base.SuspendLayout();
			this.\u0007.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.\u0007.BackColor = SystemColors.Control;
			this.\u0007.DialogResult = DialogResult.OK;
			this.\u0007.Location = new Point(461, 285);
			this.\u0007.Name = "_btnOK";
			this.\u0007.Size = new Size(100, 25);
			this.\u0007.TabIndex = 0;
			this.\u0007.Text = "OK";
			this.\u0007.UseVisualStyleBackColor = false;
			this.\u0008.AutoSize = true;
			this.\u0008.Font = new Font("Verdana", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0008.ForeColor = Color.Black;
			this.\u0008.Location = new Point(204, 52);
			this.\u0008.Name = "_lblProductName";
			this.\u0008.Size = new Size(45, 20);
			this.\u0008.TabIndex = 1;
			this.\u0008.Text = "{0}";
			this.\u000E.AutoSize = true;
			this.\u000E.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u000E.ForeColor = Color.Black;
			this.\u000E.Location = new Point(204, 75);
			this.\u000E.Name = "_lblProductVersion";
			this.\u000E.Size = new Size(81, 14);
			this.\u000E.TabIndex = 2;
			this.\u000E.Text = "version {0}";
			this.\u000F.BackColor = SystemColors.Control;
			this.\u000F.ForeColor = Color.Black;
			this.\u000F.Location = new Point(204, 179);
			this.\u000F.Name = "_btnPurchase";
			this.\u000F.Size = new Size(110, 25);
			this.\u000F.TabIndex = 3;
			this.\u000F.Tag = "";
			this.\u000F.Text = "Purchase";
			this.\u007F.SetToolTip(this.\u000F, "Visit our Web Store to purchase the product.");
			this.\u000F.UseVisualStyleBackColor = false;
			this.\u000F.Click += this.\u008E\u0004\u0002;
			this.\u0010.BackColor = SystemColors.Control;
			this.\u0010.ForeColor = Color.Black;
			this.\u0010.Location = new Point(450, 179);
			this.\u0010.Name = "_btnRegister";
			this.\u0010.Size = new Size(110, 25);
			this.\u0010.TabIndex = 5;
			this.\u0010.Tag = "";
			this.\u0010.Text = "Register";
			this.\u007F.SetToolTip(this.\u0010, "Register the product online\r\nto receive regular updates.");
			this.\u0010.UseVisualStyleBackColor = false;
			this.\u0010.Click += this.\u008D\u0004\u0002;
			this.\u0011.BackColor = SystemColors.Control;
			this.\u0011.ForeColor = Color.Black;
			this.\u0011.Location = new Point(327, 179);
			this.\u0011.Name = "_btnActivate";
			this.\u0011.Size = new Size(110, 25);
			this.\u0011.TabIndex = 4;
			this.\u0011.Text = "Activate";
			this.\u007F.SetToolTip(this.\u0011, "Activate the product with the License Key\r\nyou received when you purchased it.");
			this.\u0011.UseVisualStyleBackColor = false;
			this.\u0011.Click += this.\u0090\u0004\u0002;
			this.\u0012.Image = (Image)componentResourceManager.GetObject("pictureBox2.Image");
			this.\u0012.Location = new Point(204, 9);
			this.\u0012.Name = "pictureBox2";
			this.\u0012.Size = new Size(297, 44);
			this.\u0012.SizeMode = PictureBoxSizeMode.AutoSize;
			this.\u0012.TabIndex = 21;
			this.\u0012.TabStop = false;
			this.\u0013.Image = (Image)componentResourceManager.GetObject("pictureBox1.Image");
			this.\u0013.Location = new Point(12, 9);
			this.\u0013.Name = "pictureBox1";
			this.\u0013.Size = new Size(186, 137);
			this.\u0013.SizeMode = PictureBoxSizeMode.AutoSize;
			this.\u0013.TabIndex = 22;
			this.\u0013.TabStop = false;
			this.\u0014.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.\u0014.AutoSize = true;
			this.\u0014.Font = new Font("Verdana", 7f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0014.ForeColor = Color.Silver;
			this.\u0014.Location = new Point(9, 284);
			this.\u0014.Name = "_lblIncludedInSE";
			this.\u0014.Size = new Size(403, 14);
			this.\u0014.TabIndex = 6;
			this.\u0014.Text = "This product is part of the ComponentOne Studio Enterprise.";
			this.\u0015.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.\u0015.AutoSize = true;
			this.\u0015.Font = new Font("Verdana", 7f);
			this.\u0015.ForeColor = Color.Silver;
			this.\u0015.Location = new Point(10, 301);
			this.\u0015.Name = "_lblCopyright";
			this.\u0015.Size = new Size(287, 14);
			this.\u0015.TabIndex = 7;
			this.\u0015.Text = "Copyright (c) 2001-{0} ComponentOne LLC.";
			this.\u0016.AutoSize = true;
			this.\u0016.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u0016.Location = new Point(3, 3);
			this.\u0016.Name = "_linkHome";
			this.\u0016.Size = new Size(43, 14);
			this.\u0016.TabIndex = 8;
			this.\u0016.TabStop = true;
			this.\u0016.Tag = "default.aspx";
			this.\u0016.Text = "Home";
			this.\u0016.LinkClicked += this.\u008F\u0004\u0002;
			this.\u0017.AutoSize = true;
			this.\u0017.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u0017.Location = new Point(222, 3);
			this.\u0017.Name = "_linkForums";
			this.\u0017.Size = new Size(53, 14);
			this.\u0017.TabIndex = 14;
			this.\u0017.TabStop = true;
			this.\u0017.Tag = "http://helpcentral.componentone.com/CS/forums/";
			this.\u0017.Text = "Forums";
			this.\u0017.LinkClicked += this.\u008F\u0004\u0002;
			this.\u0018.AutoSize = true;
			this.\u0018.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u0018.Location = new Point(3, 22);
			this.\u0018.Name = "_linkContactUs";
			this.\u0018.Size = new Size(76, 14);
			this.\u0018.TabIndex = 9;
			this.\u0018.TabStop = true;
			this.\u0018.Tag = "ContactUs";
			this.\u0018.Text = "Contact Us";
			this.\u0018.LinkClicked += this.\u008F\u0004\u0002;
			this.\u0019.AutoSize = true;
			this.\u0019.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u0019.Location = new Point(98, 3);
			this.\u0019.Name = "_linkDownload";
			this.\u0019.Size = new Size(117, 14);
			this.\u0019.TabIndex = 11;
			this.\u0019.TabStop = true;
			this.\u0019.Tag = "Downloads";
			this.\u0019.Text = "Download Center";
			this.\u0019.LinkClicked += this.\u008F\u0004\u0002;
			this.\u001A.AutoSize = true;
			this.\u001A.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u001A.Location = new Point(98, 22);
			this.\u001A.Name = "_linkStore";
			this.\u001A.Size = new Size(74, 14);
			this.\u001A.TabIndex = 12;
			this.\u001A.TabStop = true;
			this.\u001A.Tag = "Store";
			this.\u001A.Text = "Web Store";
			this.\u001A.LinkClicked += this.\u008F\u0004\u0002;
			this.\u001B.AutoSize = true;
			this.\u001B.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u001B.Location = new Point(222, 22);
			this.\u001B.Name = "_linkSupport";
			this.\u001B.Size = new Size(118, 14);
			this.\u001B.TabIndex = 15;
			this.\u001B.TabStop = true;
			this.\u001B.Tag = "SuperProducts/SupportServices";
			this.\u001B.Text = "Technical Support";
			this.\u001B.LinkClicked += this.\u008F\u0004\u0002;
			this.\u001C.AutoSize = true;
			this.\u001C.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u001C.Location = new Point(98, 41);
			this.\u001C.Name = "_linkVersionHistory";
			this.\u001C.Size = new Size(102, 14);
			this.\u001C.TabIndex = 13;
			this.\u001C.TabStop = true;
			this.\u001C.Tag = "Redirector/WebRedirector.aspx?RedirectCode=C1VersionHistory";
			this.\u001C.Text = "Version History";
			this.\u001C.LinkClicked += this.\u008F\u0004\u0002;
			this.\u001D.AutoSize = true;
			this.\u001D.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u001D.Location = new Point(3, 41);
			this.\u001D.Name = "_linkResellers";
			this.\u001D.Size = new Size(64, 14);
			this.\u001D.TabIndex = 10;
			this.\u001D.TabStop = true;
			this.\u001D.Tag = "Resellers";
			this.\u001D.Text = "Resellers";
			this.\u001D.LinkClicked += this.\u008F\u0004\u0002;
			this.\u001E.AutoSize = true;
			this.\u001E.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u001E.Location = new Point(222, 41);
			this.\u001E.Name = "_linkSubmitIncident";
			this.\u001E.Size = new Size(105, 14);
			this.\u001E.TabIndex = 16;
			this.\u001E.TabStop = true;
			this.\u001E.Tag = "SubmitIncident";
			this.\u001E.Text = "Submit Incident";
			this.\u001E.LinkClicked += this.\u008F\u0004\u0002;
			this.\u001F.AutoSize = true;
			this.\u001F.ForeColor = Color.Black;
			this.\u001F.Location = new Point(3, 3);
			this.\u001F.Name = "_lblResources";
			this.\u001F.Size = new Size(135, 17);
			this.\u001F.TabIndex = 7;
			this.\u001F.Text = "Online Resources:";
			this.\u0080.BackColor = Color.Transparent;
			this.\u0080.Controls.Add(this.\u0084);
			this.\u0080.Controls.Add(this.\u0086);
			this.\u0080.Controls.Add(this.\u0081);
			this.\u0080.Controls.Add(this.\u0082);
			this.\u0080.Controls.Add(this.\u0083);
			this.\u0080.Location = new Point(204, 92);
			this.\u0080.Name = "_panelLicenseInfo";
			this.\u0080.Size = new Size(357, 81);
			this.\u0080.TabIndex = 23;
			this.\u0084.BackColor = Color.Transparent;
			this.\u0084.Dock = DockStyle.Fill;
			this.\u0084.Font = new Font("Verdana", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0084.ForeColor = Color.Red;
			this.\u0084.Location = new Point(0, 0);
			this.\u0084.Name = "_lblStateEval";
			this.\u0084.Size = new Size(357, 81);
			this.\u0084.TabIndex = 2;
			this.\u0084.Text = "Not licensed.\r\nYou can use this product for evaluation purposes for an additional {0} days.";
			this.\u0086.BackColor = Color.Transparent;
			this.\u0086.Dock = DockStyle.Fill;
			this.\u0086.Font = new Font("Verdana", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0086.ForeColor = Color.Red;
			this.\u0086.Location = new Point(0, 0);
			this.\u0086.Name = "_lblStateEvalOver";
			this.\u0086.Size = new Size(357, 81);
			this.\u0086.TabIndex = 2;
			this.\u0086.Text = "Your 30 day trial period has expired.\r\nPlease visit our site to purchase a license.";
			this.\u0081.BackColor = Color.Transparent;
			this.\u0081.Dock = DockStyle.Fill;
			this.\u0081.Font = new Font("Verdana", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0081.ForeColor = Color.Red;
			this.\u0081.Location = new Point(0, 0);
			this.\u0081.Name = "_lblStateExpired";
			this.\u0081.Size = new Size(357, 81);
			this.\u0081.TabIndex = 1;
			this.\u0081.Text = "Your license expired in {0:MMMM yyyy}.\r\nTo use this version, please renew your license and rebuild the application.";
			this.\u0082.BackColor = Color.Transparent;
			this.\u0082.Dock = DockStyle.Fill;
			this.\u0082.Font = new Font("Verdana", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0082.Location = new Point(0, 0);
			this.\u0082.Name = "_lblStateValid";
			this.\u0082.Size = new Size(357, 81);
			this.\u0082.TabIndex = 0;
			this.\u0082.Text = "This product is licensed to:\r\n{0}\r\n";
			this.\u0083.BackColor = Color.Transparent;
			this.\u0083.Dock = DockStyle.Fill;
			this.\u0083.Font = new Font("Verdana", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u0083.ForeColor = Color.Red;
			this.\u0083.Location = new Point(0, 0);
			this.\u0083.Name = "_lblStateNag";
			this.\u0083.Size = new Size(357, 81);
			this.\u0083.TabIndex = 0;
			this.\u0083.Text = "Evaluation version.\r\nThis dialog will not be shown if you rebuild your application using a licensed version of the product.";
			this.\u0087.BackColor = Color.FromArgb(230, 230, 240);
			this.\u0087.Controls.Add(this.\u001F);
			this.\u0087.Controls.Add(this.\u0088);
			this.\u0087.Controls.Add(this.\u008C);
			this.\u0087.Location = new Point(12, 210);
			this.\u0087.Name = "_panelResources";
			this.\u0087.Size = new Size(549, 70);
			this.\u0087.TabIndex = 5;
			this.\u0088.Controls.Add(this.\u008A);
			this.\u0088.Controls.Add(this.\u0089);
			this.\u0088.Controls.Add(this.\u008B);
			this.\u0088.Location = new Point(144, 0);
			this.\u0088.Name = "_panelGC";
			this.\u0088.Size = new Size(358, 69);
			this.\u0088.TabIndex = 3;
			this.\u0088.Visible = false;
			this.\u008A.AutoSize = true;
			this.\u008A.Font = new Font("Verdana", 7f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.\u008A.Location = new Point(3, 3);
			this.\u008A.Name = "label1";
			this.\u008A.Size = new Size(129, 14);
			this.\u008A.TabIndex = 1;
			this.\u008A.Text = "グレープシティ株式会社";
			this.\u0089.AutoSize = false;
			this.\u0089.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u0089.Location = new Point(3, 21);
			this.\u0089.Name = "label2";
			this.\u0089.Size = new Size(230, 28);
			this.\u0089.TabIndex = 1;
			this.\u0089.Text = "981-3205  宮城県仙台市泉区紫山3-1-4\r\ne-mail: sales@grapecity.com";
			this.\u008B.AutoSize = true;
			this.\u008B.Font = new Font("Verdana", 7f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.\u008B.Location = new Point(3, 51);
			this.\u008B.Name = "_linkGC";
			this.\u008B.Size = new Size(218, 14);
			this.\u008B.TabIndex = 0;
			this.\u008B.TabStop = true;
			this.\u008B.Text = "http://www.grapecity.com/japan/";
			this.\u008B.LinkClicked += this.\u0095\u0004\u0002;
			this.\u008C.Controls.Add(this.\u001E);
			this.\u008C.Controls.Add(this.\u0016);
			this.\u008C.Controls.Add(this.\u001B);
			this.\u008C.Controls.Add(this.\u0019);
			this.\u008C.Controls.Add(this.\u0018);
			this.\u008C.Controls.Add(this.\u001C);
			this.\u008C.Controls.Add(this.\u001D);
			this.\u008C.Controls.Add(this.\u0017);
			this.\u008C.Controls.Add(this.\u001A);
			this.\u008C.Location = new Point(142, 2);
			this.\u008C.Name = "_panelLinks";
			this.\u008C.Size = new Size(363, 59);
			this.\u008C.TabIndex = 3;
			base.AcceptButton = this.\u0007;
			base.AutoScaleMode = AutoScaleMode.None;
			this.BackColor = Color.White;
			base.CancelButton = this.\u0007;
			base.ClientSize = new Size(573, 322);
			base.Controls.Add(this.\u0008);
			base.Controls.Add(this.\u0087);
			base.Controls.Add(this.\u0080);
			base.Controls.Add(this.\u0014);
			base.Controls.Add(this.\u0015);
			base.Controls.Add(this.\u0013);
			base.Controls.Add(this.\u0012);
			base.Controls.Add(this.\u000F);
			base.Controls.Add(this.\u0010);
			base.Controls.Add(this.\u0011);
			base.Controls.Add(this.\u000E);
			base.Controls.Add(this.\u0007);
			this.Font = new Font("Verdana", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "AboutForm";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "About {0}";
			base.TopMost = true;
			((ISupportInitialize)this.\u0012).EndInit();
			((ISupportInitialize)this.\u0013).EndInit();
			this.\u0080.ResumeLayout(false);
			this.\u0087.ResumeLayout(false);
			this.\u0087.PerformLayout();
			this.\u0088.ResumeLayout(false);
			this.\u0088.PerformLayout();
			this.\u008C.ResumeLayout(false);
			this.\u008C.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040005F3 RID: 1523
		private const string \u0001 = "724e8a91-af12-4a3b-9aeb-ef89612e692e";

		// Token: 0x040005F4 RID: 1524
		private const string \u0002 = "http://www.componentone.com/";

		// Token: 0x040005F5 RID: 1525
		private string \u0003;

		// Token: 0x040005F6 RID: 1526
		private Type \u0004;

		// Token: 0x040005F7 RID: 1527
		private \u000F\u0004\u0002 \u0005;

		// Token: 0x040005F9 RID: 1529
		private Button \u0007;

		// Token: 0x040005FA RID: 1530
		private Label \u0008;

		// Token: 0x040005FB RID: 1531
		private Label \u000E;

		// Token: 0x040005FC RID: 1532
		private Button \u000F;

		// Token: 0x040005FD RID: 1533
		private Button \u0010;

		// Token: 0x040005FE RID: 1534
		private Button \u0011;

		// Token: 0x040005FF RID: 1535
		private PictureBox \u0012;

		// Token: 0x04000600 RID: 1536
		private PictureBox \u0013;

		// Token: 0x04000601 RID: 1537
		private Label \u0014;

		// Token: 0x04000602 RID: 1538
		private Label \u0015;

		// Token: 0x04000603 RID: 1539
		private LinkLabel \u0016;

		// Token: 0x04000604 RID: 1540
		private LinkLabel \u0017;

		// Token: 0x04000605 RID: 1541
		private LinkLabel \u0018;

		// Token: 0x04000606 RID: 1542
		private LinkLabel \u0019;

		// Token: 0x04000607 RID: 1543
		private LinkLabel \u001A;

		// Token: 0x04000608 RID: 1544
		private LinkLabel \u001B;

		// Token: 0x04000609 RID: 1545
		private LinkLabel \u001C;

		// Token: 0x0400060A RID: 1546
		private LinkLabel \u001D;

		// Token: 0x0400060B RID: 1547
		private LinkLabel \u001E;

		// Token: 0x0400060C RID: 1548
		private Label \u001F;

		// Token: 0x0400060D RID: 1549
		private ToolTip \u007F;

		// Token: 0x0400060E RID: 1550
		private Panel \u0080;

		// Token: 0x0400060F RID: 1551
		private Label \u0081;

		// Token: 0x04000610 RID: 1552
		private Label \u0082;

		// Token: 0x04000611 RID: 1553
		private Label \u0083;

		// Token: 0x04000612 RID: 1554
		private Label \u0084;

		// Token: 0x04000613 RID: 1555
		private Label \u0086;

		// Token: 0x04000614 RID: 1556
		private Panel \u0087;

		// Token: 0x04000615 RID: 1557
		private Panel \u0088;

		// Token: 0x04000616 RID: 1558
		private Label \u0089;

		// Token: 0x04000617 RID: 1559
		private Label \u008A;

		// Token: 0x04000618 RID: 1560
		private LinkLabel \u008B;

		// Token: 0x04000619 RID: 1561
		private Panel \u008C;
	}
}
