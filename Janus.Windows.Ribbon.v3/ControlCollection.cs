using System;
using System.Collections;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000087 RID: 135
	public class ControlCollection : CollectionBase
	{
		// Token: 0x06000C3B RID: 3131 RVA: 0x00051168 File Offset: 0x0004F368
		internal ControlCollection(RibbonContextualTab ribbonTab)
		{
			this.a = ribbonTab;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00051177 File Offset: 0x0004F377
		public void Add(Control control)
		{
			base.List.Add(control);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00051186 File Offset: 0x0004F386
		public void Remove(Control control)
		{
			if (this.Contains(control))
			{
				base.List.Remove(control);
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0005119D File Offset: 0x0004F39D
		public bool Contains(Control control)
		{
			return base.List.Contains(control);
		}

		// Token: 0x1700023F RID: 575
		public Control this[int index]
		{
			get
			{
				return (Control)base.List[index];
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x000511C0 File Offset: 0x0004F3C0
		protected override void OnInsertComplete(int index, object value)
		{
			Control a_ = (Control)value;
			this.a.a(a_);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000511E0 File Offset: 0x0004F3E0
		protected override void OnRemoveComplete(int index, object value)
		{
			Control a_ = (Control)value;
			this.a.b(a_);
		}

		// Token: 0x0400064D RID: 1613
		private RibbonContextualTab a;
	}
}
