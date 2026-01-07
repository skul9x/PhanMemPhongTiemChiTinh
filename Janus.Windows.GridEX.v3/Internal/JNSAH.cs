using System;
using System.Drawing;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000091 RID: 145
	internal class JNSAH : JNSAC
	{
		// Token: 0x0600123F RID: 4671 RVA: 0x0007509D File Offset: 0x0007329D
		internal JNSAH(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
			this.a = true;
			this.a = TextAlignment.Center;
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x000750B5 File Offset: 0x000732B5
		internal new TextAlignment a()
		{
			return this.a;
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x000750BD File Offset: 0x000732BD
		internal new void a(TextAlignment A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x000750C8 File Offset: 0x000732C8
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			JNSM jnsm = item.a as JNSM;
			if (jnsm != null)
			{
				if (jnsm.a == LayoutRowType.EmptyRow)
				{
					return;
				}
				if (jnsm.a == LayoutRowType.NewRow && !selected)
				{
					return;
				}
				if (jnsm.a == LayoutRowType.FilterRow && item.a != null && item.a.ActAsSelector)
				{
					return;
				}
			}
			object obj = item.a();
			bool flag = false;
			TriState triState = TriState.Empty;
			if (item.a != null)
			{
				if (obj is RowCheckState)
				{
					switch ((RowCheckState)obj)
					{
					case RowCheckState.Checked:
						triState = TriState.True;
						break;
					case RowCheckState.Unchecked:
						triState = TriState.False;
						break;
					}
					flag = true;
				}
				else if (JNSCW.a(item.a.CheckBoxTrueValue, obj))
				{
					triState = TriState.True;
				}
				else if (JNSCW.a(item.a.CheckBoxFalseValue, obj))
				{
					triState = TriState.False;
				}
			}
			if (item.a != null && item.a.GridEXRow != null && item.a.GridEXRow.Cells[item.a].b().Length > 0)
			{
				Image image = null;
				if (item.a.GridEXRow.Cells[item.a].b())
				{
					image = item.a.GridEXRow.Cells[item.a].Image;
				}
				if (image != null)
				{
					JNSDI.a(g, null, global::a.a(""), image, rect, ImageHorizontalAlignment.Near, ImageVerticalAlignment.Center, null, null, item.a(this.a.RightToLeft), -1, null, this.a.IsPrinting());
					if (this.a == TextAlignment.Near)
					{
						rect.X += image.Width + 4;
						rect.Width -= image.Width + 4;
					}
				}
			}
			if (this.a.a() == VisualStyle.Office2007)
			{
				JNSCW.a(g, rect, item.a, this.a.a(), triState, this.a == TextAlignment.Center, item.c, item.d, flag);
				return;
			}
			if (this.a.a())
			{
				JNSCW.a(g, rect, item.a, this.a.a(), triState, this.a == TextAlignment.Center, item.c, item.d, flag);
				return;
			}
			if (this.a.b)
			{
				JNSCW.a(g, rect, item.a, triState, item.c, item.d, this.a == TextAlignment.Center, flag);
				return;
			}
			JNSCW.a(g, rect, item.a, triState, this.a == TextAlignment.Center, flag);
		}

		// Token: 0x04000659 RID: 1625
		private new TextAlignment a;
	}
}
