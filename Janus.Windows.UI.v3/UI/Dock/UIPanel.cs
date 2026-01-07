using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000053 RID: 83
	[Designer(typeof(UIPanelDesigner))]
	[ToolboxItem(false)]
	public class UIPanel : UIPanelBase, IJanusXmlLayoutsSupport, IFormatStyleOwner
	{
		// Token: 0x06000ED9 RID: 3801 RVA: 0x000546C8 File Offset: 0x000528C8
		public UIPanel() : this(global::a.a(""))
		{
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x000546DA File Offset: 0x000528DA
		public UIPanel(string text) : this(text, PanelDockStyle.Left)
		{
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x000546E4 File Offset: 0x000528E4
		public UIPanel(string text, PanelDockStyle dockStyle)
		{
			this.a();
			base.InitializeControl(Guid.NewGuid());
			this.Text = text;
			base.DockStyle = dockStyle;
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0005470C File Offset: 0x0005290C
		protected override void Dispose(bool disposing)
		{
			if (disposing && !base.IsDisposed && !base.DesignMode && this.a != null)
			{
				UIPanelInnerContainer uipanelInnerContainer = this.a;
				this.a = null;
				uipanelInnerContainer.a(null);
				uipanelInnerContainer.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00054756 File Offset: 0x00052956
		internal UIPanel(Guid id)
		{
			this.a();
			base.InitializeControl(id);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0005476B File Offset: 0x0005296B
		private new void a()
		{
			this.InnerContainer = new UIPanelInnerContainer();
			this.a = PanelInnerAreaStyle.UseDefault;
			this.a = new UIFormatStyle(this);
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0005478B File Offset: 0x0005298B
		[Category("InnerContainer Format Settings")]
		[Description("Settings used to draw the inner area when InnerAreaStyle is set to 'UseFormatStyle'.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle InnerContainerFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00054793 File Offset: 0x00052993
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x0005479B File Offset: 0x0005299B
		[Description("Determines how the inner area is drawn.")]
		[Localizable(false)]
		[Category("InnerContainer Format Settings")]
		[DefaultValue(PanelInnerAreaStyle.UseDefault)]
		public PanelInnerAreaStyle InnerAreaStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelInnerAreaStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a.Invalidate();
				}
			}
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000547D5 File Offset: 0x000529D5
		internal new PanelInnerAreaStyle b()
		{
			if (this.a != PanelInnerAreaStyle.UseDefault)
			{
				return this.a;
			}
			if (base.PanelManager != null)
			{
				return base.PanelManager.DefaultPanelSettings.InnerAreaStyle;
			}
			return PanelInnerAreaStyle.UseFormatStyle;
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00054800 File Offset: 0x00052A00
		internal new UIFormatStyle c()
		{
			UIFormatStyle uiformatStyle;
			if (base.PanelManager != null)
			{
				uiformatStyle = base.PanelManager.s();
				uiformatStyle = uiformatStyle.a(this.a);
			}
			else
			{
				uiformatStyle = this.a;
			}
			return uiformatStyle;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00054838 File Offset: 0x00052A38
		public override void Activate()
		{
			if (!base.aj())
			{
				if (this.InnerContainer != null)
				{
					this.InnerContainer.SelectNextControl(null, true, true, true, true);
				}
			}
			else
			{
				this.a = true;
			}
			base.Activate();
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0005486A File Offset: 0x00052A6A
		protected override void OnEndInitialize()
		{
			base.OnEndInitialize();
			if (this.a)
			{
				this.InnerContainer.a(true);
				if (this.InnerContainer != null)
				{
					this.InnerContainer.Select();
				}
				this.a = false;
			}
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000548A0 File Offset: 0x00052AA0
		private new void a(Control A_1)
		{
			Form form = JNSBD.a(this);
			if (form != null && form.ActiveControl != null && (form.ActiveControl == A_1 || A_1.Contains(form.ActiveControl)))
			{
				JNSBD.a(this);
			}
			if (base.Controls.Contains(A_1))
			{
				base.Controls.Remove(A_1);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x000548F7 File Offset: 0x00052AF7
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x00054900 File Offset: 0x00052B00
		public UIPanelInnerContainer InnerContainer
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = new UIPanelInnerContainer();
				}
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.a(null);
						Control a_ = this.a;
						this.a = null;
						this.a(a_);
					}
					this.a = value;
					if (this.a != null)
					{
						if (this.a.a() != null)
						{
							this.a.a().InnerContainer = null;
						}
						this.a.a(this);
						base.Controls.Add(this.a);
					}
				}
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00054994 File Offset: 0x00052B94
		protected override void OnParentGroupChanged()
		{
			if (this.InnerContainer != null)
			{
				if (base.ParentGroup != null)
				{
					if (base.ParentGroup.SelectedPanel != this && base.ParentGroup.k())
					{
						this.InnerContainer.a(false);
						return;
					}
					this.InnerContainer.a(true);
					return;
				}
				else
				{
					this.InnerContainer.a(true);
				}
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x000549F4 File Offset: 0x00052BF4
		protected override void OnControlAdded(ControlEventArgs e)
		{
			if (e.Control is UIPanelCaptionContainer)
			{
				return;
			}
			if (e.Control is UIPanelInnerContainer)
			{
				if (e.Control != this.a)
				{
					this.InnerContainer = (UIPanelInnerContainer)e.Control;
				}
				return;
			}
			if (base.DesignMode)
			{
				this.a.Controls.Add(e.Control);
				return;
			}
			throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓊᓍᓍᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓍᓒᓛᓎᓌᓝᓕᓢᒉᓝᓘᒉᓊᒉᒹᓊᓗᓎᓕᒕᒉᓞᓜᓎᒉᓝᓑᓎᒉᒬᓘᓗᓝᓛᓘᓕᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛᒉᓒᓗᓜᓝᓎᓊᓍᒗ"));
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00054A6C File Offset: 0x00052C6C
		public override Size GetMinimumSize()
		{
			Size minimumSize = base.MinimumSize;
			Size minimumSize2 = new Size(-1, -1);
			if (base.PanelManager != null)
			{
				minimumSize2 = base.PanelManager.DefaultPanelSettings.MinimumSize;
			}
			if (minimumSize.Width == -1)
			{
				minimumSize.Width = minimumSize2.Width;
			}
			if (minimumSize.Height == -1)
			{
				minimumSize.Height = minimumSize2.Height;
			}
			if (minimumSize.Width == -1)
			{
				minimumSize.Width = 40;
			}
			if (minimumSize.Height == -1)
			{
				minimumSize.Height = 40;
			}
			return minimumSize;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00054AFC File Offset: 0x00052CFC
		public override Size GetMaximumSize()
		{
			Size maximumSize = base.MaximumSize;
			Size maximumSize2 = new Size(-1, -1);
			if (base.PanelManager != null)
			{
				maximumSize2 = base.PanelManager.DefaultPanelSettings.MaximumSize;
			}
			if (maximumSize.Width == -1)
			{
				maximumSize.Width = maximumSize2.Width;
			}
			if (maximumSize.Height == -1)
			{
				maximumSize.Height = maximumSize2.Height;
			}
			if (maximumSize.Width == -1)
			{
				maximumSize.Width = 0;
			}
			if (maximumSize.Height == -1)
			{
				maximumSize.Height = 0;
			}
			return maximumSize;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00054B88 File Offset: 0x00052D88
		protected override void RefreshLayout()
		{
			if (base.PanelManager == null && this.a != null)
			{
				this.a.Bounds = base.ClientRectangle;
			}
			if (base.aj() || !base.Visible)
			{
				return;
			}
			base.RefreshLayout();
			if (this.a != null)
			{
				Rectangle bounds = base.ah();
				if (base.p() && this.HasCaption && !this.HasBorderPanel)
				{
					bounds.Y++;
					bounds.Height--;
				}
				if (this.HasBorderPanel && base.ParentGroup != null && !this.AutoHide)
				{
					BorderEdges borderEdges = base.ParentGroup.a(this);
					if ((borderEdges & BorderEdges.Bottom) == BorderEdges.None)
					{
						bounds.Height++;
					}
					if ((borderEdges & BorderEdges.Left) == BorderEdges.None)
					{
						bounds.X--;
						bounds.Width++;
					}
					if ((borderEdges & BorderEdges.Right) == BorderEdges.None)
					{
						bounds.Width++;
					}
				}
				this.a.Bounds = bounds;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00054C91 File Offset: 0x00052E91
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00054C94 File Offset: 0x00052E94
		void IFormatStyleOwner.PropertyChange()
		{
			base.X();
			if (base.ParentGroup != null)
			{
				base.ParentGroup.Invalidate();
			}
			if (base.ContainerCaptionControl != null)
			{
				base.ContainerCaptionControl.Invalidate();
			}
			this.a.Invalidate();
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00054CD0 File Offset: 0x00052ED0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return base.Id.ToString();
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00054CF1 File Offset: 0x00052EF1
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00054CF4 File Offset: 0x00052EF4
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00054CF8 File Offset: 0x00052EF8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			PropertyValue propertyValue = reader[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			this.a = (PanelInnerAreaStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓗᓗᓎᓛᒪᓛᓎᓊᒼᓝᓢᓕᓎ"), typeof(PanelInnerAreaStyle), PanelInnerAreaStyle.UseDefault);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00054D64 File Offset: 0x00052F64
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			base.Serialize(info);
			if (!this.a.a())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓗᓎᓛᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), this.a);
			}
			if (this.a != PanelInnerAreaStyle.UseDefault)
			{
				info.AddValue(global::a.a("ᒲᓗᓗᓎᓛᒪᓛᓎᓊᒼᓝᓢᓕᓎ"), this.a);
			}
		}

		// Token: 0x0400054B RID: 1355
		private new UIFormatStyle a;

		// Token: 0x0400054C RID: 1356
		private new PanelInnerAreaStyle a;

		// Token: 0x0400054D RID: 1357
		private new UIPanelInnerContainer a;

		// Token: 0x0400054E RID: 1358
		private new bool a;
	}
}
