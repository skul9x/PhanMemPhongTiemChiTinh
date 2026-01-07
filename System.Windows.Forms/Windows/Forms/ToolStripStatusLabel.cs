using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Automation;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	/// <summary>Represents a panel in a <see cref="T:System.Windows.Forms.StatusStrip" /> control. </summary>
	// Token: 0x02000404 RID: 1028
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.StatusStrip)]
	public class ToolStripStatusLabel : ToolStripLabel, IAutomationLiveRegion
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> class. </summary>
		// Token: 0x0600472D RID: 18221 RVA: 0x0012AD20 File Offset: 0x00128F20
		public ToolStripStatusLabel()
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> class that displays the specified text.</summary>
		/// <param name="text">A <see cref="T:System.String" /> representing the text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		// Token: 0x0600472E RID: 18222 RVA: 0x0012AD44 File Offset: 0x00128F44
		public ToolStripStatusLabel(string text) : base(text, null, false, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> class that displays the specified image. </summary>
		/// <param name="image">An <see cref="T:System.Drawing.Image" /> that is displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		// Token: 0x0600472F RID: 18223 RVA: 0x0012AD6C File Offset: 0x00128F6C
		public ToolStripStatusLabel(Image image) : base(null, image, false, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> class that displays the specified image and text.</summary>
		/// <param name="text">A <see cref="T:System.String" /> representing the text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		/// <param name="image">An <see cref="T:System.Drawing.Image" /> that is displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		// Token: 0x06004730 RID: 18224 RVA: 0x0012AD94 File Offset: 0x00128F94
		public ToolStripStatusLabel(string text, Image image) : base(text, image, false, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> class that displays the specified image and text, and that carries out the specified action when the user clicks the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</summary>
		/// <param name="text">A <see cref="T:System.String" /> representing the text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		/// <param name="image">An <see cref="T:System.Drawing.Image" /> that is displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		/// <param name="onClick">Specifies the action to carry out when the control is clicked.</param>
		// Token: 0x06004731 RID: 18225 RVA: 0x0012ADBC File Offset: 0x00128FBC
		public ToolStripStatusLabel(string text, Image image, EventHandler onClick) : base(text, image, false, onClick, null)
		{
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> class with the specified name that displays the specified image and text, and that carries out the specified action when the user clicks the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</summary>
		/// <param name="text">A <see cref="T:System.String" /> representing the text to be displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		/// <param name="image">An <see cref="T:System.Drawing.Image" /> that is displayed on the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		/// <param name="onClick">Specifies the action to carry out when the control is clicked.</param>
		/// <param name="name">The name of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</param>
		// Token: 0x06004732 RID: 18226 RVA: 0x0012ADE5 File Offset: 0x00128FE5
		public ToolStripStatusLabel(string text, Image image, EventHandler onClick, string name) : base(text, image, false, onClick, name)
		{
			this.Initialize();
		}

		// Token: 0x06004733 RID: 18227 RVA: 0x0012AE0F File Offset: 0x0012900F
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripStatusLabel.ToolStripStatusLabelAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x0012AE25 File Offset: 0x00129025
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			return new ToolStripStatusLabel.ToolStripStatusLabelLayout(this);
		}

		/// <summary>Gets or sets a value that determines where the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> is aligned on the <see cref="T:System.Windows.Forms.StatusStrip" />.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.ToolStripItemAlignment" /> values.</returns>
		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06004735 RID: 18229 RVA: 0x0012AE2D File Offset: 0x0012902D
		// (set) Token: 0x06004736 RID: 18230 RVA: 0x0012AE35 File Offset: 0x00129035
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new ToolStripItemAlignment Alignment
		{
			get
			{
				return base.Alignment;
			}
			set
			{
				base.Alignment = value;
			}
		}

		/// <summary>Gets or sets the border style of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" />.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.Border3DStyle" /> values. The default is <see cref="F:System.Windows.Forms.Border3DStyle.Flat" />.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value of <see cref="P:System.Windows.Forms.ToolStripStatusLabel.BorderStyle" /> is not one of the <see cref="T:System.Windows.Forms.Border3DStyle" /> values.</exception>
		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06004737 RID: 18231 RVA: 0x0012AE3E File Offset: 0x0012903E
		// (set) Token: 0x06004738 RID: 18232 RVA: 0x0012AE48 File Offset: 0x00129048
		[DefaultValue(Border3DStyle.Flat)]
		[SRDescription("ToolStripStatusLabelBorderStyleDescr")]
		[SRCategory("CatAppearance")]
		public Border3DStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid_NotSequential(value, (int)value, new int[]
				{
					8192,
					9,
					6,
					16394,
					5,
					4,
					1,
					10,
					8,
					2
				}))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Border3DStyle));
				}
				if (this.borderStyle != value)
				{
					this.borderStyle = value;
					base.Invalidate();
				}
			}
		}

		/// <summary>Gets or sets a value that indicates which sides of the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> show borders.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.ToolStripStatusLabelBorderSides" /> values. The default is <see cref="F:System.Windows.Forms.ToolStripStatusLabelBorderSides.None" />.</returns>
		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06004739 RID: 18233 RVA: 0x0012AEA1 File Offset: 0x001290A1
		// (set) Token: 0x0600473A RID: 18234 RVA: 0x0012AEA9 File Offset: 0x001290A9
		[DefaultValue(ToolStripStatusLabelBorderSides.None)]
		[SRDescription("ToolStripStatusLabelBorderSidesDescr")]
		[SRCategory("CatAppearance")]
		public ToolStripStatusLabelBorderSides BorderSides
		{
			get
			{
				return this.borderSides;
			}
			set
			{
				if (this.borderSides != value)
				{
					this.borderSides = value;
					LayoutTransaction.DoLayout(base.Owner, this, PropertyNames.BorderStyle);
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600473B RID: 18235 RVA: 0x0012AED2 File Offset: 0x001290D2
		private void Initialize()
		{
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledDefaultMargin = DpiHelper.LogicalToDeviceUnits(ToolStripStatusLabel.defaultMargin, 0);
			}
		}

		/// <returns>A <see cref="T:System.Windows.Forms.Padding" /> representing the margin.</returns>
		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x0600473C RID: 18236 RVA: 0x0012AEEC File Offset: 0x001290EC
		protected internal override Padding DefaultMargin
		{
			get
			{
				return this.scaledDefaultMargin;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> automatically fills the available space on the <see cref="T:System.Windows.Forms.StatusStrip" /> as the form is resized. </summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> automatically fills the available space on the <see cref="T:System.Windows.Forms.StatusStrip" /> as the form is resized; otherwise, false. The default is false.</returns>
		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x0600473D RID: 18237 RVA: 0x0012AEF4 File Offset: 0x001290F4
		// (set) Token: 0x0600473E RID: 18238 RVA: 0x0012AEFC File Offset: 0x001290FC
		[DefaultValue(false)]
		[SRDescription("ToolStripStatusLabelSpringDescr")]
		[SRCategory("CatAppearance")]
		public bool Spring
		{
			get
			{
				return this.spring;
			}
			set
			{
				if (this.spring != value)
				{
					this.spring = value;
					if (base.ParentInternal != null)
					{
						LayoutTransaction.DoLayout(base.ParentInternal, this, PropertyNames.Spring);
					}
				}
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x0600473F RID: 18239 RVA: 0x0012AF27 File Offset: 0x00129127
		// (set) Token: 0x06004740 RID: 18240 RVA: 0x0012AF2F File Offset: 0x0012912F
		[SRCategory("CatAccessibility")]
		[DefaultValue(AutomationLiveSetting.Off)]
		[SRDescription("LiveRegionAutomationLiveSettingDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutomationLiveSetting LiveSetting
		{
			get
			{
				return this.liveSetting;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutomationLiveSetting));
				}
				this.liveSetting = value;
			}
		}

		// Token: 0x06004741 RID: 18241 RVA: 0x0012AF5E File Offset: 0x0012915E
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (AccessibilityImprovements.Level3 && this.LiveSetting != AutomationLiveSetting.Off)
			{
				base.AccessibilityObject.RaiseLiveRegionChanged();
			}
		}

		/// <summary>Retrieves the size of a rectangular area into which a <see cref="T:System.Windows.Forms.ToolStripStatusLabel" /> can be fitted.</summary>
		/// <returns>An ordered pair of type <see cref="T:System.Drawing.Size" />, representing the width and height of a rectangle.</returns>
		/// <param name="constrainingSize">The custom-sized area for a control.</param>
		// Token: 0x06004742 RID: 18242 RVA: 0x0012AF82 File Offset: 0x00129182
		public override Size GetPreferredSize(Size constrainingSize)
		{
			if (this.BorderSides != ToolStripStatusLabelBorderSides.None)
			{
				return base.GetPreferredSize(constrainingSize) + new Size(4, 4);
			}
			return base.GetPreferredSize(constrainingSize);
		}

		/// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
		// Token: 0x06004743 RID: 18243 RVA: 0x0012AFA8 File Offset: 0x001291A8
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				renderer.DrawToolStripStatusLabelBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, this, base.InternalLayout.ImageRectangle));
				}
				base.PaintText(e.Graphics);
			}
		}

		// Token: 0x040026CA RID: 9930
		private static readonly Padding defaultMargin = new Padding(0, 3, 0, 2);

		// Token: 0x040026CB RID: 9931
		private Padding scaledDefaultMargin = ToolStripStatusLabel.defaultMargin;

		// Token: 0x040026CC RID: 9932
		private Border3DStyle borderStyle = Border3DStyle.Flat;

		// Token: 0x040026CD RID: 9933
		private ToolStripStatusLabelBorderSides borderSides;

		// Token: 0x040026CE RID: 9934
		private bool spring;

		// Token: 0x040026CF RID: 9935
		private AutomationLiveSetting liveSetting;

		// Token: 0x0200081F RID: 2079
		[ComVisible(true)]
		internal class ToolStripStatusLabelAccessibleObject : ToolStripLabel.ToolStripLabelAccessibleObject
		{
			// Token: 0x06006FC3 RID: 28611 RVA: 0x00199B66 File Offset: 0x00197D66
			public ToolStripStatusLabelAccessibleObject(ToolStripStatusLabel ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x06006FC4 RID: 28612 RVA: 0x00199B76 File Offset: 0x00197D76
			public override bool RaiseLiveRegionChanged()
			{
				return base.RaiseAutomationEvent(20024);
			}

			// Token: 0x06006FC5 RID: 28613 RVA: 0x00199B83 File Offset: 0x00197D83
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50020;
				}
				if (propertyID == 30135)
				{
					return this.ownerItem.LiveSetting;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x0400432F RID: 17199
			private ToolStripStatusLabel ownerItem;
		}

		// Token: 0x02000820 RID: 2080
		private class ToolStripStatusLabelLayout : ToolStripItemInternalLayout
		{
			// Token: 0x06006FC6 RID: 28614 RVA: 0x00199BB8 File Offset: 0x00197DB8
			public ToolStripStatusLabelLayout(ToolStripStatusLabel owner) : base(owner)
			{
				this.owner = owner;
			}

			// Token: 0x06006FC7 RID: 28615 RVA: 0x00199BC8 File Offset: 0x00197DC8
			protected override ToolStripItemInternalLayout.ToolStripItemLayoutOptions CommonLayoutOptions()
			{
				ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions = base.CommonLayoutOptions();
				toolStripItemLayoutOptions.borderSize = 0;
				return toolStripItemLayoutOptions;
			}

			// Token: 0x04004330 RID: 17200
			private ToolStripStatusLabel owner;
		}
	}
}
