namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200002A RID: 42
	public partial class CommonForm : global::System.Windows.Forms.Form
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x00010E9C File Offset: 0x0000FE9C
		protected override void Dispose(bool disposeManaged)
		{
			if (disposeManaged)
			{
				if (this.m_fontMessage != null)
				{
					this.m_fontMessage.Dispose();
					this.m_fontMessage = null;
				}
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x040000DF RID: 223
		private global::System.Drawing.Font m_fontMessage = null;
	}
}
