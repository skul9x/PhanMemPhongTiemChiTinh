namespace Mabry.Core
{
	// Token: 0x02000002 RID: 2
	public partial class MabryReminderForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002084 File Offset: 0x00001084
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.i != null)
			{
				this.i.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000009 RID: 9
		private global::System.ComponentModel.Container i = null;
	}
}
