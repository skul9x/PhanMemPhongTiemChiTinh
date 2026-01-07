using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.Design.Designer;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200019E RID: 414
	public class GridEXDesigner : ControlDesigner
	{
		// Token: 0x06001BE9 RID: 7145 RVA: 0x000A6EDF File Offset: 0x000A50DF
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x000A6EE8 File Offset: 0x000A50E8
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗᒗᒗ"), new EventHandler(this.d)),
					new DesignerVerb(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒼᓝᓛᓞᓌᓝᓞᓛᓎ"), new EventHandler(this.a)),
					new DesignerVerb(global::a.a("ᒻᓎᓝᓛᓒᓎᓟᓎᒉᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒉᒼᓝᓛᓞᓌᓝᓞᓛᓎ"), new EventHandler(this.c)),
					new DesignerVerb(global::a.a("ᒻᓎᓜᓎᓝᒉᒭᓎᓏᓊᓞᓕᓝᓜ"), new EventHandler(this.e)),
					new DesignerVerb(global::a.a("ᒪᓋᓘᓞᓝ"), new EventHandler(this.b))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x000A6F9C File Offset: 0x000A519C
		private void a(object A_1, EventArgs A_2)
		{
			if (this.Control is GridEX)
			{
				GridEX gridEX = (GridEX)this.Control;
				if (gridEX.BoundMode == BoundMode.Unbound)
				{
					MessageBox.Show(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓛᓎᓝᓛᓒᓎᓟᓎᒉᓜᓝᓛᓞᓌᓝᓞᓛᓎᒉᓒᓗᒉᓊᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓐᓛᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				if (gridEX.RootTable != null && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᒽᓊᓋᓕᓎᒖᒬᓘᓕᓞᓖᓗᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
				{
					return;
				}
				gridEX.RetrieveStructure(false);
				this.a();
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x000A701D File Offset: 0x000A521D
		private void b(object A_1, EventArgs A_2)
		{
			new JNSDY().a((GridEX)this.Control);
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x000A7034 File Offset: 0x000A5234
		private void c(object A_1, EventArgs A_2)
		{
			if (this.Control is GridEX)
			{
				GridEX gridEX = (GridEX)this.Control;
				if (gridEX.BoundMode == BoundMode.Unbound)
				{
					MessageBox.Show(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓛᓎᓝᓛᓒᓎᓟᓎᒉᓜᓝᓛᓞᓌᓝᓞᓛᓎᒉᓒᓗᒉᓊᓗᒉᓞᓗᓋᓘᓞᓗᓍᒉᓐᓛᓒᓍᒗ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				if (gridEX.RootTable != null && MessageBox.Show(global::a.a("ᒽᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓝᓑᓎᒉᒽᓊᓋᓕᓎᒖᒬᓘᓕᓞᓖᓗᒉᓕᓊᓢᓘᓞᓝᒉᓢᓘᓞᒉᓌᓞᓛᓛᓎᓗᓝᓕᓢᒉᓑᓊᓟᓎᒗᒉᑳᑶᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
				{
					return;
				}
				((GridEX)this.Control).RetrieveStructure(true);
				this.a();
			}
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x000A70C0 File Offset: 0x000A52C0
		private void d(object A_1, EventArgs A_2)
		{
			JNSCL jnscl = new JNSCL();
			jnscl.a((GridEX)this.Control);
			if (jnscl.DialogResult == DialogResult.OK)
			{
				this.a();
			}
			jnscl.Dispose();
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x000A70F9 File Offset: 0x000A52F9
		private void e(object A_1, EventArgs A_2)
		{
			if (MessageBox.Show(global::a.a("ᒪᓛᓎᒉᓢᓘᓞᒉᓜᓞᓛᓎᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓕᓘᓜᓎᒉᓊᓕᓕᒉᓢᓘᓞᓛᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒨ"), global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				((GridEX)this.Control).Reset();
				this.a();
			}
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000A7130 File Offset: 0x000A5330
		private void a()
		{
			PropertyDescriptor member = TypeDescriptor.GetProperties(this)[global::a.a("ᒭᓎᓜᓒᓐᓗᒽᓒᓖᓎᒵᓊᓢᓘᓞᓝ")];
			IComponentChangeService componentChangeService = (IComponentChangeService)this.Control.Site.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanged(this.Control, member, null, ((GridEX)this.Control).DesignTimeLayout);
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000A7194 File Offset: 0x000A5394
		protected override void WndProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 != 32)
			{
				switch (msg2)
				{
				case 512:
					if (this.a)
					{
						base.DefWndProc(ref msg);
						return;
					}
					break;
				case 513:
					try
					{
						GridEX gridEX = (GridEX)this.Control;
						Point pt = gridEX.PointToClient(Cursor.Position);
						GridArea gridArea = gridEX.HitTest(pt.X, pt.Y);
						GridArea gridArea2 = gridArea;
						switch (gridArea2)
						{
						case GridArea.GroupByBoxHeader:
						case GridArea.ColumnHeader:
						case GridArea.ColumnSetHeader:
						case GridArea.ExpandBox:
							base.DefWndProc(ref msg);
							this.a = true;
							return;
						case GridArea.RowHeader:
						case GridArea.CardCaption:
						case GridArea.CardColumnHeader:
							break;
						default:
							if (gridArea2 == GridArea.None)
							{
								Control childAtPoint = this.Control.GetChildAtPoint(pt);
								if (childAtPoint != null)
								{
									base.DefWndProc(ref msg);
									this.a = true;
									return;
								}
							}
							break;
						}
					}
					catch
					{
					}
					break;
				case 514:
					if (this.a)
					{
						this.a = false;
						base.DefWndProc(ref msg);
						this.a();
						return;
					}
					break;
				}
				base.WndProc(ref msg);
				return;
			}
			base.DefWndProc(ref msg);
		}

		// Token: 0x04000BCD RID: 3021
		private const int _Deleted;

		// Token: 0x04000BCE RID: 3022
		private const int $FD$99E;

		// Token: 0x04000BCF RID: 3023
		private const int $FD$99F;

		// Token: 0x04000BD0 RID: 3024
		private bool a;
	}
}
