namespace Janus.Windows.Common.Design
{
	// Token: 0x02000005 RID: 5
	internal partial class JNSB : global::System.Windows.Forms.Form
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00003579 File Offset: 0x00002579
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000027 RID: 39
		private global::System.ComponentModel.IContainer a;
	}
}
