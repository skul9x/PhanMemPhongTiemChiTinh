using System;
using System.ComponentModel;

namespace CIS.CoreApp.Conponent
{
	// Token: 0x02000006 RID: 6
	public class TreeView : Component
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002CA5 File Offset: 0x00000EA5
		public TreeView()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002CE0 File Offset: 0x00000EE0
		public TreeView(IContainer container)
		{
			container.Add(this);
			this.InitializeComponent();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002D30 File Offset: 0x00000F30
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002D68 File Offset: 0x00000F68
		private void InitializeComponent()
		{
			this.components = new Container();
		}

		// Token: 0x04000002 RID: 2
		public string AssemBlyName = "";

		// Token: 0x04000003 RID: 3
		public string sDllName = "";

		// Token: 0x04000004 RID: 4
		public string ParameterList = "";

		// Token: 0x04000005 RID: 5
		private IContainer components = null;
	}
}
