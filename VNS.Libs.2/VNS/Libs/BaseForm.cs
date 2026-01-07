using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.DAL;

namespace VNS.Libs
{
	// Token: 0x02000003 RID: 3
	public partial class BaseForm : Form
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002B2A File Offset: 0x00000D2A
		public BaseForm()
		{
			this.Text = this.Text + "-" + globalVariables.Branch_Name + "-@Copyright by VMS";
			base.KeyPreview = true;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B6C File Offset: 0x00000D6C
		public void InitTrace()
		{
			this.AssName = base.GetType().Assembly.ManifestModule.Name;
			this.myTrace = new SysTrace
			{
				BranchID = globalVariables.Branch_ID,
				UserName = globalVariables.UserName,
				CreatedDate = DateTime.Now,
				IpAddress = Utility.GetIPAddress(),
				DLLName = this.AssName.Split(new char[]
				{
					'.'
				})[0],
				SubSystemName = globalVariables.SubSystemName,
				FunctionID = globalVariables.FunctionID,
				FunctionName = globalVariables.FunctionName,
				ComputerName = Utility.GetComputerName(),
				AccountName = Utility.GetAccountName()
			};
		}

		// Token: 0x04000008 RID: 8
		public string AssName = "";

		// Token: 0x04000009 RID: 9
		public SysTrace myTrace;
	}
}
