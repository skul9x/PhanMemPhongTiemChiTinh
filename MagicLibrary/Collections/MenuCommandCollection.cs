using System;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Menus;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000008 RID: 8
	public class MenuCommandCollection : CollectionWithEvents
	{
		// Token: 0x06000040 RID: 64 RVA: 0x0000299C File Offset: 0x0000199C
		public MenuCommandCollection()
		{
			this._extraText = "";
			this._extraFont = SystemInformation.MenuFont;
			this._extraTextColor = SystemColors.ActiveCaptionText;
			this._extraTextBrush = null;
			this._extraBackColor = SystemColors.ActiveCaption;
			this._extraBackBrush = null;
			this._showInfrequent = false;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000029F0 File Offset: 0x000019F0
		public MenuCommand Add(MenuCommand value)
		{
			base.List.Add(value);
			return value;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002A10 File Offset: 0x00001A10
		public void AddRange(MenuCommand[] values)
		{
			foreach (MenuCommand value in values)
			{
				this.Add(value);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002A39 File Offset: 0x00001A39
		public void Remove(MenuCommand value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002A47 File Offset: 0x00001A47
		public void Insert(int index, MenuCommand value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002A58 File Offset: 0x00001A58
		public bool Contains(MenuCommand value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x17000006 RID: 6
		public MenuCommand this[int index]
		{
			get
			{
				return base.List[index] as MenuCommand;
			}
		}

		// Token: 0x17000007 RID: 7
		public MenuCommand this[string text]
		{
			get
			{
				foreach (object obj in base.List)
				{
					MenuCommand menuCommand = (MenuCommand)obj;
					if (menuCommand.Text == text)
					{
						return menuCommand;
					}
				}
				return null;
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002B14 File Offset: 0x00001B14
		public int IndexOf(MenuCommand value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002B34 File Offset: 0x00001B34
		public bool VisibleItems()
		{
			foreach (object obj in base.List)
			{
				MenuCommand menuCommand = (MenuCommand)obj;
				if (menuCommand.Visible && menuCommand.Text != "-")
				{
					if (menuCommand.MenuCommands.Count <= 0 || menuCommand.MenuCommands.VisibleItems())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002BD4 File Offset: 0x00001BD4
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002BEB File Offset: 0x00001BEB
		public string ExtraText
		{
			get
			{
				return this._extraText;
			}
			set
			{
				this._extraText = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002BF4 File Offset: 0x00001BF4
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002C0B File Offset: 0x00001C0B
		public Font ExtraFont
		{
			get
			{
				return this._extraFont;
			}
			set
			{
				this._extraFont = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002C14 File Offset: 0x00001C14
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002C2B File Offset: 0x00001C2B
		public Color ExtraTextColor
		{
			get
			{
				return this._extraTextColor;
			}
			set
			{
				this._extraTextColor = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002C34 File Offset: 0x00001C34
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002C4B File Offset: 0x00001C4B
		public Brush ExtraTextBrush
		{
			get
			{
				return this._extraTextBrush;
			}
			set
			{
				this._extraTextBrush = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002C54 File Offset: 0x00001C54
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002C6B File Offset: 0x00001C6B
		public Color ExtraBackColor
		{
			get
			{
				return this._extraBackColor;
			}
			set
			{
				this._extraBackColor = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002C74 File Offset: 0x00001C74
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002C8B File Offset: 0x00001C8B
		public Brush ExtraBackBrush
		{
			get
			{
				return this._extraBackBrush;
			}
			set
			{
				this._extraBackBrush = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002C94 File Offset: 0x00001C94
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002CAB File Offset: 0x00001CAB
		public bool ShowInfrequent
		{
			get
			{
				return this._showInfrequent;
			}
			set
			{
				this._showInfrequent = value;
			}
		}

		// Token: 0x04000008 RID: 8
		protected string _extraText;

		// Token: 0x04000009 RID: 9
		protected Font _extraFont;

		// Token: 0x0400000A RID: 10
		protected Color _extraTextColor;

		// Token: 0x0400000B RID: 11
		protected Brush _extraTextBrush;

		// Token: 0x0400000C RID: 12
		protected Color _extraBackColor;

		// Token: 0x0400000D RID: 13
		protected Brush _extraBackBrush;

		// Token: 0x0400000E RID: 14
		protected bool _showInfrequent;
	}
}
