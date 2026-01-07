using System;
using System.ComponentModel;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000073 RID: 115
	[ToolboxItem(false)]
	public class WindowContent : Window
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x0001E56C File Offset: 0x0001D56C
		public WindowContent(DockingManager manager, VisualStyle vs) : base(manager)
		{
			this._style = vs;
			this._contents = new ContentCollection();
			this._contents.Clearing += this.OnContentsClearing;
			this._contents.Inserted += this.OnContentInserted;
			this._contents.Removing += this.OnContentRemoving;
			this._contents.Removed += this.OnContentRemoved;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001E5F4 File Offset: 0x0001D5F4
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0001E60B File Offset: 0x0001D60B
		public ContentCollection Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents.Clear();
				this._contents = value;
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001E61F File Offset: 0x0001D61F
		public virtual void BringContentToFront(Content c)
		{
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001E624 File Offset: 0x0001D624
		protected virtual void OnContentsClearing()
		{
			foreach (object obj in this._contents)
			{
				Content content = (Content)obj;
				content.ParentWindowContent = null;
				content.PropertyChanged -= this.OnContentChanged;
			}
			if (base.AutoDispose)
			{
				this.Suicide();
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001E6AC File Offset: 0x0001D6AC
		protected virtual void OnContentInserted(int index, object value)
		{
			Content content = value as Content;
			if (this._contents.Count == 1)
			{
				base.Size = content.DisplaySize;
			}
			content.ParentWindowContent = this;
			content.PropertyChanged += this.OnContentChanged;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001E6F4 File Offset: 0x0001D6F4
		protected virtual void OnContentRemoving(int index, object value)
		{
			Content content = value as Content;
			content.ParentWindowContent = null;
			content.PropertyChanged -= this.OnContentChanged;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001E722 File Offset: 0x0001D722
		protected virtual void OnContentRemoved(int index, object value)
		{
			if (this._contents.Count == 0 && base.AutoDispose)
			{
				this.Suicide();
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001E73F File Offset: 0x0001D73F
		protected virtual void OnContentChanged(Content obj, Content.Property prop)
		{
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0001E744 File Offset: 0x0001D744
		protected void Suicide()
		{
			if (base.ParentZone != null)
			{
				base.ParentZone.Windows.Remove(this);
			}
			this._contents.Clearing -= this.OnContentsClearing;
			this._contents.Inserted -= this.OnContentInserted;
			this._contents.Removing -= this.OnContentRemoving;
			this._contents.Removed -= this.OnContentRemoved;
			base.Dispose();
		}

		// Token: 0x0400026F RID: 623
		protected ContentCollection _contents;

		// Token: 0x04000270 RID: 624
		protected VisualStyle _style;
	}
}
