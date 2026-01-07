using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Libs
{
	// Token: 0x02000066 RID: 102
	public partial class BaseForm : Form
	{
		// Token: 0x060002BB RID: 699 RVA: 0x00018668 File Offset: 0x00016868
		public BaseForm()
		{
			this.VietBaInitialize();
			this.Text = this.Text + "-" + globalVariables.Branch_Name + "-@Copyright by VinaSoft";
			Utility.loadIconToForm(this);
			base.KeyPreview = true;
			base.KeyDown += this.BaseForm_KeyDown;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000186D4 File Offset: 0x000168D4
		private void BaseForm_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && !base.ActiveControl.Name.ToUpper().Equals("LSTDRUGTIP"))
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00018730 File Offset: 0x00016930
		private void VietBaInitialize()
		{
			this.AssName = base.GetType().Assembly.ManifestModule.Name;
			this.Trace = new TraceInfor(globalVariables.Branch_ID, globalVariables.UserName, DateTime.Now.ToShortDateString(), Utility.GetIPAddress(), this.AssName.Split(new char[]
			{
				'.'
			})[0], globalVariables.SubSystemName, globalVariables.FunctionID, globalVariables.FunctionName, Utility.GetComputerName(), Utility.GetAccountName());
			Utility.InitSubSonic(globalVariables.SqlConnectionString, globalVariables.ProviderName);
		}

		// Token: 0x0400015E RID: 350
		public string AssName = "";

		// Token: 0x0400015F RID: 351
		private TraceInfor Trace;
	}
}
