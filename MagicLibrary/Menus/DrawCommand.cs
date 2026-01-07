using System;
using System.Drawing;

namespace Crownwood.Magic.Menus
{
	// Token: 0x02000081 RID: 129
	internal class DrawCommand
	{
		// Token: 0x0600070A RID: 1802 RVA: 0x00023BB8 File Offset: 0x00022BB8
		public DrawCommand(Rectangle drawRect)
		{
			this._row = -1;
			this._col = -1;
			this._mnemonic = '0';
			this._enabled = true;
			this._subMenu = false;
			this._expansion = false;
			this._separator = false;
			this._vertSeparator = false;
			this._topBorder = false;
			this._bottomBorder = false;
			this._infrequent = false;
			this._chevron = true;
			this._drawRect = drawRect;
			this._selectRect = drawRect;
			this._command = null;
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00023C38 File Offset: 0x00022C38
		public DrawCommand(Rectangle drawRect, bool expansion)
		{
			this._row = -1;
			this._col = -1;
			this._mnemonic = '0';
			this._enabled = true;
			this._subMenu = false;
			this._expansion = expansion;
			this._separator = !expansion;
			this._vertSeparator = !expansion;
			this._topBorder = false;
			this._bottomBorder = false;
			this._infrequent = false;
			this._chevron = false;
			this._drawRect = drawRect;
			this._selectRect = drawRect;
			this._command = null;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00023CBB File Offset: 0x00022CBB
		public DrawCommand(MenuCommand command, Rectangle drawRect)
		{
			this.InternalConstruct(command, drawRect, drawRect, -1, -1);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00023CCE File Offset: 0x00022CCE
		public DrawCommand(MenuCommand command, Rectangle drawRect, Rectangle selectRect)
		{
			this.InternalConstruct(command, drawRect, selectRect, -1, -1);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00023CE1 File Offset: 0x00022CE1
		public DrawCommand(MenuCommand command, Rectangle drawRect, int row, int col)
		{
			this.InternalConstruct(command, drawRect, drawRect, row, col);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00023CF8 File Offset: 0x00022CF8
		public void InternalConstruct(MenuCommand command, Rectangle drawRect, Rectangle selectRect, int row, int col)
		{
			this._row = row;
			this._col = col;
			this._enabled = command.Enabled;
			this._expansion = false;
			this._vertSeparator = false;
			this._drawRect = drawRect;
			this._selectRect = selectRect;
			this._command = command;
			this._topBorder = false;
			this._bottomBorder = false;
			this._infrequent = command.Infrequent;
			this._chevron = false;
			this._separator = (this._command.Text == "-");
			this._subMenu = (this._command.MenuCommands.Count > 0);
			int num = -1;
			if (command.Text != null)
			{
				num = command.Text.IndexOf('&');
			}
			if (num != -1 && num < command.Text.Length - 1)
			{
				this._mnemonic = char.ToUpper(command.Text[num + 1]);
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00023DE0 File Offset: 0x00022DE0
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00023DF7 File Offset: 0x00022DF7
		public Rectangle DrawRect
		{
			get
			{
				return this._drawRect;
			}
			set
			{
				this._drawRect = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00023E00 File Offset: 0x00022E00
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00023E17 File Offset: 0x00022E17
		public Rectangle SelectRect
		{
			get
			{
				return this._selectRect;
			}
			set
			{
				this._selectRect = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00023E20 File Offset: 0x00022E20
		public MenuCommand MenuCommand
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00023E38 File Offset: 0x00022E38
		public bool Separator
		{
			get
			{
				return this._separator;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00023E50 File Offset: 0x00022E50
		public bool VerticalSeparator
		{
			get
			{
				return this._vertSeparator;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00023E68 File Offset: 0x00022E68
		public bool Expansion
		{
			get
			{
				return this._expansion;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00023E80 File Offset: 0x00022E80
		public bool SubMenu
		{
			get
			{
				return this._subMenu;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00023E98 File Offset: 0x00022E98
		public char Mnemonic
		{
			get
			{
				return this._mnemonic;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00023EB0 File Offset: 0x00022EB0
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00023EC8 File Offset: 0x00022EC8
		public int Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00023EE0 File Offset: 0x00022EE0
		public int Col
		{
			get
			{
				return this._col;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00023EF8 File Offset: 0x00022EF8
		public bool Chevron
		{
			get
			{
				return this._chevron;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00023F10 File Offset: 0x00022F10
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00023F27 File Offset: 0x00022F27
		public bool TopBorder
		{
			get
			{
				return this._topBorder;
			}
			set
			{
				this._topBorder = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00023F30 File Offset: 0x00022F30
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00023F47 File Offset: 0x00022F47
		public bool BottomBorder
		{
			get
			{
				return this._bottomBorder;
			}
			set
			{
				this._bottomBorder = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00023F50 File Offset: 0x00022F50
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00023F67 File Offset: 0x00022F67
		public bool Infrequent
		{
			get
			{
				return this._infrequent;
			}
			set
			{
				this._infrequent = value;
			}
		}

		// Token: 0x040002C2 RID: 706
		protected int _row;

		// Token: 0x040002C3 RID: 707
		protected int _col;

		// Token: 0x040002C4 RID: 708
		protected char _mnemonic;

		// Token: 0x040002C5 RID: 709
		protected bool _enabled;

		// Token: 0x040002C6 RID: 710
		protected bool _subMenu;

		// Token: 0x040002C7 RID: 711
		protected bool _expansion;

		// Token: 0x040002C8 RID: 712
		protected bool _separator;

		// Token: 0x040002C9 RID: 713
		protected bool _vertSeparator;

		// Token: 0x040002CA RID: 714
		protected bool _chevron;

		// Token: 0x040002CB RID: 715
		protected bool _topBorder;

		// Token: 0x040002CC RID: 716
		protected bool _bottomBorder;

		// Token: 0x040002CD RID: 717
		protected bool _infrequent;

		// Token: 0x040002CE RID: 718
		protected Rectangle _drawRect;

		// Token: 0x040002CF RID: 719
		protected Rectangle _selectRect;

		// Token: 0x040002D0 RID: 720
		protected MenuCommand _command;
	}
}
