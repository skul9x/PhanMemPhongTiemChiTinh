using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000029 RID: 41
	internal class JNSH : JNSD
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x00024729 File Offset: 0x00022929
		public JNSH(CommandBase command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00024734 File Offset: 0x00022934
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Separator;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00024738 File Offset: 0x00022938
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = 8;
			this.b = 8;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00024748 File Offset: 0x00022948
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0002475C File Offset: 0x0002295C
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			int num = this.a.X + (this.a.Width - 2) / 2;
			int y = this.a.Y + 6;
			using (Pen pen = new Pen(Color.FromArgb(200, Color.White)))
			{
				g.DrawLine(pen, num, y, num, this.a.Bottom - 7);
				num++;
			}
			using (Pen pen2 = new Pen(colorScheme.am))
			{
				g.DrawLine(pen2, num, y, num, this.a.Bottom - 7);
			}
		}
	}
}
