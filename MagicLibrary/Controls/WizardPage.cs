using System;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000048 RID: 72
	[Designer(typeof(ParentControlDesigner))]
	public class WizardPage : TabPage
	{
		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06000425 RID: 1061 RVA: 0x00012D72 File Offset: 0x00011D72
		// (remove) Token: 0x06000426 RID: 1062 RVA: 0x00012D8B File Offset: 0x00011D8B
		public event EventHandler FullPageChanged;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000427 RID: 1063 RVA: 0x00012DA4 File Offset: 0x00011DA4
		// (remove) Token: 0x06000428 RID: 1064 RVA: 0x00012DBD File Offset: 0x00011DBD
		public event EventHandler SubTitleChanged;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06000429 RID: 1065 RVA: 0x00012DD6 File Offset: 0x00011DD6
		// (remove) Token: 0x0600042A RID: 1066 RVA: 0x00012DEF File Offset: 0x00011DEF
		public event EventHandler CaptionTitleChanged;

		// Token: 0x0600042B RID: 1067 RVA: 0x00012E08 File Offset: 0x00011E08
		public WizardPage()
		{
			this._fullPage = false;
			this._subTitle = "(Page Description not defined)";
			this._captionTitle = "(Page Title)";
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00012E30 File Offset: 0x00011E30
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00012E47 File Offset: 0x00011E47
		public bool FullPage
		{
			get
			{
				return this._fullPage;
			}
			set
			{
				if (this._fullPage != value)
				{
					this._fullPage = value;
					this.OnFullPageChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00012E64 File Offset: 0x00011E64
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00012E7B File Offset: 0x00011E7B
		[Localizable(true)]
		public string SubTitle
		{
			get
			{
				return this._subTitle;
			}
			set
			{
				if (this._subTitle != value)
				{
					this._subTitle = value;
					this.OnSubTitleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00012EA0 File Offset: 0x00011EA0
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00012EB7 File Offset: 0x00011EB7
		[Localizable(true)]
		public string CaptionTitle
		{
			get
			{
				return this._captionTitle;
			}
			set
			{
				if (this._captionTitle != value)
				{
					this._captionTitle = value;
					this.OnCaptionTitleChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00012ED9 File Offset: 0x00011ED9
		public virtual void OnFullPageChanged(EventArgs e)
		{
			if (this.FullPageChanged != null)
			{
				this.FullPageChanged(this, e);
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00012EF0 File Offset: 0x00011EF0
		public virtual void OnSubTitleChanged(EventArgs e)
		{
			if (this.SubTitleChanged != null)
			{
				this.SubTitleChanged(this, e);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00012F07 File Offset: 0x00011F07
		public virtual void OnCaptionTitleChanged(EventArgs e)
		{
			if (this.CaptionTitleChanged != null)
			{
				this.CaptionTitleChanged(this, e);
			}
		}

		// Token: 0x0400017E RID: 382
		protected bool _fullPage;

		// Token: 0x0400017F RID: 383
		protected string _subTitle;

		// Token: 0x04000180 RID: 384
		protected string _captionTitle;
	}
}
