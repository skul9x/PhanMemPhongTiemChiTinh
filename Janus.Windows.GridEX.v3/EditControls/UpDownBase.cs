using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000E4 RID: 228
	public class UpDownBase : EditBase
	{
		// Token: 0x060016B7 RID: 5815 RVA: 0x0008C63E File Offset: 0x0008A83E
		public UpDownBase()
		{
			base.ButtonType = EditButtonType.UpDownButtons;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0008C654 File Offset: 0x0008A854
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x0008C65C File Offset: 0x0008A85C
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a)
				{
					base.ButtonType = EditButtonType.UpDownButtons;
					return;
				}
				base.ButtonStyle = EditButtonStyle.NoButton;
				base.ButtonType = EditButtonType.SingleButton;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x0008C68C File Offset: 0x0008A88C
		// (set) Token: 0x060016BB RID: 5819 RVA: 0x0008C68F File Offset: 0x0008A88F
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ButtonStyle ButtonStyle
		{
			get
			{
				return ButtonStyle.DownArrow;
			}
			set
			{
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x0008C691 File Offset: 0x0008A891
		// (set) Token: 0x060016BD RID: 5821 RVA: 0x0008C694 File Offset: 0x0008A894
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Font ButtonFont
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x0008C696 File Offset: 0x0008A896
		// (set) Token: 0x060016BF RID: 5823 RVA: 0x0008C699 File Offset: 0x0008A899
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Image ButtonImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x0008C69B File Offset: 0x0008A89B
		// (set) Token: 0x060016C1 RID: 5825 RVA: 0x0008C69E File Offset: 0x0008A89E
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override int ButtonImageIndex
		{
			get
			{
				return -1;
			}
			set
			{
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x0008C6A0 File Offset: 0x0008A8A0
		// (set) Token: 0x060016C3 RID: 5827 RVA: 0x0008C6AC File Offset: 0x0008A8AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ButtonImageKey
		{
			get
			{
				return global::a.a("");
			}
			set
			{
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x0008C6AE File Offset: 0x0008A8AE
		// (set) Token: 0x060016C5 RID: 5829 RVA: 0x0008C6B7 File Offset: 0x0008A8B7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size ButtonImageSize
		{
			get
			{
				return new Size(0, 0);
			}
			set
			{
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060016C6 RID: 5830 RVA: 0x0008C6B9 File Offset: 0x0008A8B9
		// (set) Token: 0x060016C7 RID: 5831 RVA: 0x0008C6C5 File Offset: 0x0008A8C5
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new string ButtonText
		{
			get
			{
				return global::a.a("");
			}
			set
			{
			}
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x0008C6C7 File Offset: 0x0008A8C7
		protected override void OnButtonClick(EditButton editButton)
		{
			if (editButton == EditButton.DownButton)
			{
				this.DownButton();
				return;
			}
			if (editButton == EditButton.UpButton)
			{
				this.UpButton();
			}
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x0008C6DE File Offset: 0x0008A8DE
		protected virtual void UpButton()
		{
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x0008C6E0 File Offset: 0x0008A8E0
		protected virtual void DownButton()
		{
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x0008C6E2 File Offset: 0x0008A8E2
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x0008C6EA File Offset: 0x0008A8EA
		[Description("Specifies the style of the updown control.")]
		[DefaultValue(UpDownStyle.UpDownCombo)]
		public UpDownStyle UpDownStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(UpDownStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.OnUpDownStyleChanged();
				}
			}
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x0008C71F File Offset: 0x0008A91F
		protected virtual void OnUpDownStyleChanged()
		{
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x0008C721 File Offset: 0x0008A921
		internal new bool b()
		{
			return this.b;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x0008C729 File Offset: 0x0008A929
		internal new void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x0008C732 File Offset: 0x0008A932
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (!base.ReadOnly)
			{
				if (keyData == Keys.Up)
				{
					this.UpButton();
					return true;
				}
				if (keyData == Keys.Down)
				{
					this.DownButton();
					return true;
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x0008C760 File Offset: 0x0008A960
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x0008C77C File Offset: 0x0008A97C
		[Obsolete("FlatBorderHoverBehavior will be removed in future versions. Use HoverMode property instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public FlatBorderHoverBehavior FlatBorderHoverBehavior
		{
			get
			{
				HoverMode hoverMode = base.HoverMode;
				if (hoverMode == HoverMode.Highlight)
				{
					return FlatBorderHoverBehavior.HighLight;
				}
				return FlatBorderHoverBehavior.None;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FlatBorderHoverBehavior), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == FlatBorderHoverBehavior.None)
				{
					base.HoverMode = HoverMode.None;
					return;
				}
				base.HoverMode = HoverMode.Highlight;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x0008C7BC File Offset: 0x0008A9BC
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x0008C7EC File Offset: 0x0008A9EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(UpDownThemedArea.All)]
		[Obsolete("ThemedAreas will be removed in future versions. Use ControlThemedAreas property instead.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public UpDownThemedArea ThemedAreas
		{
			get
			{
				switch (base.ControlThemedAreas)
				{
				case ControlThemedAreas.None:
					return UpDownThemedArea.None;
				case ControlThemedAreas.Border:
					return UpDownThemedArea.Border;
				case ControlThemedAreas.Button:
					return UpDownThemedArea.UpDownButtons;
				default:
					return UpDownThemedArea.All;
				}
			}
			set
			{
				if (!Enum.IsDefined(typeof(UpDownThemedArea), value))
				{
					throw new InvalidEnumArgumentException();
				}
				switch (value)
				{
				case UpDownThemedArea.None:
					base.ControlThemedAreas = ControlThemedAreas.None;
					return;
				case UpDownThemedArea.Border:
					base.ControlThemedAreas = ControlThemedAreas.Border;
					return;
				case UpDownThemedArea.UpDownButtons:
					base.ControlThemedAreas = ControlThemedAreas.Button;
					return;
				default:
					base.ControlThemedAreas = ControlThemedAreas.All;
					return;
				}
			}
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0008C84C File Offset: 0x0008AA4C
		internal bool c()
		{
			return !base.ReadOnly;
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0008C857 File Offset: 0x0008AA57
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (!base.ReadOnly)
			{
				if (e.Delta < 0)
				{
					this.DownButton();
					return;
				}
				if (e.Delta > 0)
				{
					this.UpButton();
					return;
				}
			}
			else
			{
				base.OnMouseWheel(e);
			}
		}

		// Token: 0x04000876 RID: 2166
		private new bool a = true;

		// Token: 0x04000877 RID: 2167
		private new UpDownStyle a;

		// Token: 0x04000878 RID: 2168
		private new bool b;
	}
}
