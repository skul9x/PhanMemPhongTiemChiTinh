using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000046 RID: 70
	internal abstract class JNSBD
	{
		// Token: 0x06000D84 RID: 3460 RVA: 0x0005DDB1 File Offset: 0x0005BFB1
		internal JNSBD(JNSD editContainer)
		{
			this.a = editContainer;
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0005DDC0 File Offset: 0x0005BFC0
		internal JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0005DDC8 File Offset: 0x0005BFC8
		public GridEXColumn a()
		{
			return this.a;
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0005DDD0 File Offset: 0x0005BFD0
		public virtual Control EditControl
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.CreateEditControl();
				}
				return this.a;
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0005DDEC File Offset: 0x0005BFEC
		public virtual void OnDropDownButtonMouseDown()
		{
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0005DDEE File Offset: 0x0005BFEE
		public virtual void OnUpDownButtonClick(int button)
		{
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0005DDF0 File Offset: 0x0005BFF0
		public virtual void OnButtonMouseUp()
		{
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0005DDF2 File Offset: 0x0005BFF2
		public virtual Control DropControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0005DDF5 File Offset: 0x0005BFF5
		public virtual void ResumeUpDownRepeater()
		{
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0005DDF7 File Offset: 0x0005BFF7
		public virtual void SuspendUpDownRepeater()
		{
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0005DDF9 File Offset: 0x0005BFF9
		public virtual void DropList()
		{
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0005DDFB File Offset: 0x0005BFFB
		public virtual void InitEdit(char editChar)
		{
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0005DDFD File Offset: 0x0005BFFD
		public ControlStyle a()
		{
			return this.a;
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0005DE05 File Offset: 0x0005C005
		public void a(ControlStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.OnControlStyleChanged();
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0005DE1D File Offset: 0x0005C01D
		protected virtual void OnControlStyleChanged()
		{
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0005DE1F File Offset: 0x0005C01F
		public virtual void StartEdit(GridEX grid, GridEXColumn column, GridEXFormatStyle style, object value, Image image, bool capture, Control control, bool isFilterCell)
		{
			this.a = column;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0005DE28 File Offset: 0x0005C028
		public virtual void SetComboVirtualWidth(int virtualWidth)
		{
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0005DE2A File Offset: 0x0005C02A
		public virtual void ToggleCheckBoxValue()
		{
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0005DE2C File Offset: 0x0005C02C
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0005DE2F File Offset: 0x0005C02F
		public virtual object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0005DE31 File Offset: 0x0005C031
		public virtual bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0005DE34 File Offset: 0x0005C034
		public bool a()
		{
			return this.a;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0005DE3C File Offset: 0x0005C03C
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0005DE4E File Offset: 0x0005C04E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0005DE67 File Offset: 0x0005C067
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0005DE80 File Offset: 0x0005C080
		protected virtual void OnChange(EventArgs e)
		{
			this.a = true;
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0005DE9E File Offset: 0x0005C09E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0005DEB7 File Offset: 0x0005C0B7
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0005DED0 File Offset: 0x0005C0D0
		protected virtual void OnDroppingList(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0005DEE7 File Offset: 0x0005C0E7
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(JNSV A_1)
		{
			this.a = (JNSV)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0005DF00 File Offset: 0x0005C100
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(JNSV A_1)
		{
			this.a = (JNSV)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0005DF19 File Offset: 0x0005C119
		protected virtual void OnDropDownHide(JNSU e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000DA4 RID: 3492
		protected abstract Control CreateEditControl();

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0005DF30 File Offset: 0x0005C130
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0005DF33 File Offset: 0x0005C133
		public virtual EditType EditType
		{
			get
			{
				return EditType.NoEdit;
			}
			set
			{
			}
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0005DF35 File Offset: 0x0005C135
		public virtual MaskEdit GetMaskEdit()
		{
			return null;
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0005DF38 File Offset: 0x0005C138
		public virtual bool NotInList
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0005DF3B File Offset: 0x0005C13B
		public bool b()
		{
			return this.b;
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0005DF43 File Offset: 0x0005C143
		public void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.OnUseThemesChanged();
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0005DF5B File Offset: 0x0005C15B
		protected virtual void OnUseThemesChanged()
		{
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0005DF5D File Offset: 0x0005C15D
		public virtual TextBox EditTextBox
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0005DF60 File Offset: 0x0005C160
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x0005DF63 File Offset: 0x0005C163
		public virtual bool DroppedDown
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0005DF65 File Offset: 0x0005C165
		public virtual void ReevaluateValue()
		{
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0005DF67 File Offset: 0x0005C167
		public virtual bool DoMouseWheel(int delta)
		{
			return false;
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0005DF6A File Offset: 0x0005C16A
		public virtual bool HandlesMouseWheel
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0005DF6D File Offset: 0x0005C16D
		public virtual void EndCustomEdit()
		{
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0005DF6F File Offset: 0x0005C16F
		public virtual void Destroy()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0005DF8B File Offset: 0x0005C18B
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0005DF8E File Offset: 0x0005C18E
		public virtual GridEXValueListItemCollection EditValueList
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0005DF90 File Offset: 0x0005C190
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x0005DF93 File Offset: 0x0005C193
		public virtual GridEXDropDown EditDropDown
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x0400049F RID: 1183
		private JNSD a;

		// Token: 0x040004A0 RID: 1184
		private Control a;

		// Token: 0x040004A1 RID: 1185
		private GridEXColumn a;

		// Token: 0x040004A2 RID: 1186
		private ControlStyle a;

		// Token: 0x040004A3 RID: 1187
		private bool a;

		// Token: 0x040004A4 RID: 1188
		private EventHandler a;

		// Token: 0x040004A5 RID: 1189
		private EventHandler b;

		// Token: 0x040004A6 RID: 1190
		private JNSV a;

		// Token: 0x040004A7 RID: 1191
		private bool b;
	}
}
