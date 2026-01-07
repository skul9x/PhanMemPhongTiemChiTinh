using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000038 RID: 56
	[DefaultEvent("ValueChanged")]
	public class ComboBase : EditBase
	{
		// Token: 0x06000B46 RID: 2886 RVA: 0x00056678 File Offset: 0x00054878
		public ComboBase()
		{
			base.ButtonType = EditButtonType.SingleButton;
			base.ButtonStyle = EditButtonStyle.DownArrow;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0005668E File Offset: 0x0005488E
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00056691 File Offset: 0x00054891
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00056693 File Offset: 0x00054893
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00056696 File Offset: 0x00054896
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

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00056698 File Offset: 0x00054898
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0005669B File Offset: 0x0005489B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0005669D File Offset: 0x0005489D
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x000566A0 File Offset: 0x000548A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x000566A2 File Offset: 0x000548A2
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x000566AE File Offset: 0x000548AE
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

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x000566B0 File Offset: 0x000548B0
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x000566B9 File Offset: 0x000548B9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x000566BB File Offset: 0x000548BB
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x000566C7 File Offset: 0x000548C7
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

		// Token: 0x06000B55 RID: 2901 RVA: 0x000566C9 File Offset: 0x000548C9
		private JNSCR a()
		{
			return this.a;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000566D4 File Offset: 0x000548D4
		private void a(JNSCR A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b(new EventHandler(this.a));
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(new EventHandler(this.a));
				}
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0005672F File Offset: 0x0005492F
		protected override TextBox DefaultEditControl
		{
			get
			{
				this.a(new JNSCR());
				return this.a;
			}
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00056742 File Offset: 0x00054942
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if ((keyData != Keys.F4 && keyData != (Keys.Back | Keys.Space | Keys.Alt)) || !base.Visible || base.ReadOnly)
			{
				return base.ProcessDialogKey(keyData);
			}
			if (!this.DroppedDown)
			{
				this.OnDropControl(true);
				return true;
			}
			this.DroppedDown = false;
			return true;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00056782 File Offset: 0x00054982
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnDropControl(bool mouseCapture)
		{
			if (base.EditControl is MaskEdit)
			{
				((MaskEdit)base.EditControl).i = true;
			}
			this.a = true;
			this.b = true;
			base.Invalidate();
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000567B6 File Offset: 0x000549B6
		protected virtual void OnHideDroppedControl(bool cancel)
		{
			this.a = false;
			this.b = false;
			if (base.EditControl is MaskEdit)
			{
				((MaskEdit)base.EditControl).i = false;
			}
			base.Invalidate();
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x000567EA File Offset: 0x000549EA
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x000567F2 File Offset: 0x000549F2
		[Browsable(false)]
		[DefaultValue(false)]
		public bool DroppedDown
		{
			get
			{
				return this.a;
			}
			set
			{
				if (base.ReadOnly)
				{
					return;
				}
				if (value != this.a)
				{
					this.a = value;
					if (value)
					{
						this.OnDropControl(true);
						return;
					}
					this.OnHideDroppedControl(true);
				}
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0005681F File Offset: 0x00054A1F
		protected override void OnButtonMouseDown(EditButton editButton)
		{
			base.OnButtonMouseDown(editButton);
			if (!base.ReadOnly)
			{
				this.OnDropControl(false);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00056837 File Offset: 0x00054A37
		// (set) Token: 0x06000B5F RID: 2911 RVA: 0x0005683F File Offset: 0x00054A3F
		[Description("Specifies the style of the combo box.")]
		[DefaultValue(ComboStyle.Combo)]
		public ComboStyle ComboStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ComboStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00056874 File Offset: 0x00054A74
		private new void b()
		{
			if (this.a == ComboStyle.Combo)
			{
				if (this.a() == null)
				{
					this.a(new JNSCR());
				}
				base.TreatControlAreaAsButton = false;
			}
			else
			{
				if (this.a() != null)
				{
					this.a(null);
				}
				base.TreatControlAreaAsButton = true;
			}
			base.EditControl = this.a();
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000568C7 File Offset: 0x00054AC7
		private void a(object A_1, EventArgs A_2)
		{
			this.OnKeyPressed();
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000568CF File Offset: 0x00054ACF
		protected internal virtual void OnKeyPressed()
		{
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x000568D4 File Offset: 0x00054AD4
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x000568F0 File Offset: 0x00054AF0
		[Obsolete("FlatBorderHoverBehavior will be removed in future versions. Use HoverMode property instead.")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00056930 File Offset: 0x00054B30
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x00056960 File Offset: 0x00054B60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("ThemedAreas will be removed in future versions. Use ControlThemedAreas property instead.")]
		[DefaultValue(ComboThemedArea.All)]
		public ComboThemedArea ThemedAreas
		{
			get
			{
				switch (base.ControlThemedAreas)
				{
				case ControlThemedAreas.None:
					return ComboThemedArea.None;
				case ControlThemedAreas.Border:
					return ComboThemedArea.Border;
				case ControlThemedAreas.Button:
					return ComboThemedArea.DropDownButton;
				default:
					return ComboThemedArea.All;
				}
			}
			set
			{
				if (!Enum.IsDefined(typeof(ComboThemedArea), value))
				{
					throw new InvalidEnumArgumentException();
				}
				switch (value)
				{
				case ComboThemedArea.None:
					base.ControlThemedAreas = ControlThemedAreas.None;
					return;
				case ComboThemedArea.Border:
					base.ControlThemedAreas = ControlThemedAreas.Border;
					return;
				case ComboThemedArea.DropDownButton:
					base.ControlThemedAreas = ControlThemedAreas.Button;
					return;
				default:
					base.ControlThemedAreas = ControlThemedAreas.All;
					return;
				}
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000569C0 File Offset: 0x00054BC0
		protected override void OnLeave(EventArgs e)
		{
			this.DroppedDown = false;
			base.OnLeave(e);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000569D0 File Offset: 0x00054BD0
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 522)
			{
				int delta = (int)m.WParam / 65536 / 120;
				this.OnDoMouseWheel(delta);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00056A0E File Offset: 0x00054C0E
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnDoMouseWheel(int delta)
		{
		}

		// Token: 0x04000432 RID: 1074
		private const int _Deleted;

		// Token: 0x04000433 RID: 1075
		private const int $FD$4C;

		// Token: 0x04000434 RID: 1076
		private new JNSCR a;

		// Token: 0x04000435 RID: 1077
		private new bool a;

		// Token: 0x04000436 RID: 1078
		private new ComboStyle a;
	}
}
