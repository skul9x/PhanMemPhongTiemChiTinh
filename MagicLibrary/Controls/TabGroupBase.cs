using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000030 RID: 48
	public abstract class TabGroupBase
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00007B84 File Offset: 0x00006B84
		public TabGroupBase(TabbedGroups tabbedGroups)
		{
			this.InternalConstruct(tabbedGroups, null);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00007B94 File Offset: 0x00006B94
		public TabGroupBase(TabbedGroups tabbedGroups, TabGroupBase parent)
		{
			this.InternalConstruct(tabbedGroups, parent);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00007BA4 File Offset: 0x00006BA4
		protected void InternalConstruct(TabbedGroups tabbedGroups, TabGroupBase parent)
		{
			this._tabbedGroups = tabbedGroups;
			this._parent = parent;
			this._unique = TabGroupBase._count++;
			this._tag = null;
			this._space = 100m;
			this._minSize = new Size(this._tabbedGroups.DefaultGroupMinimumWidth, this._tabbedGroups.DefaultGroupMinimumHeight);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00007C08 File Offset: 0x00006C08
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00007C8A File Offset: 0x00006C8A
		public decimal Space
		{
			get
			{
				TabGroupLeaf prominentLeaf = this._tabbedGroups.ProminentLeaf;
				decimal result;
				if (prominentLeaf != null)
				{
					if (this._parent.Parent == null)
					{
						if (this.ContainsProminent(true))
						{
							result = 100m;
						}
						else
						{
							result = 0m;
						}
					}
					else if (this._parent.ContainsProminent(true))
					{
						if (this.ContainsProminent(true))
						{
							result = 100m;
						}
						else
						{
							result = 0m;
						}
					}
					else
					{
						result = this._space;
					}
				}
				else
				{
					result = this._space;
				}
				return result;
			}
			set
			{
				this._space = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00007C94 File Offset: 0x00006C94
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00007CAB File Offset: 0x00006CAB
		internal decimal RealSpace
		{
			get
			{
				return this._space;
			}
			set
			{
				this._space = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00007CB4 File Offset: 0x00006CB4
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00007CCB File Offset: 0x00006CCB
		public Size MinimumSize
		{
			get
			{
				return this._minSize;
			}
			set
			{
				if (!this._minSize.Equals(value))
				{
					this._minSize = value;
					if (this._parent != null)
					{
						this._parent.Notify(TabGroupBase.NotifyCode.MinimumSizeChanged);
					}
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00007CFC File Offset: 0x00006CFC
		public TabGroupBase Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00007D13 File Offset: 0x00006D13
		internal void SetParent(TabGroupBase tgb)
		{
			this._parent = tgb;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00007D1C File Offset: 0x00006D1C
		public TabbedGroups TabbedGroups
		{
			get
			{
				return this._tabbedGroups;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00007D34 File Offset: 0x00006D34
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00007D4B File Offset: 0x00006D4B
		public object Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00007D54 File Offset: 0x00006D54
		public int Unique
		{
			get
			{
				return this._unique;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001FE RID: 510
		public abstract int Count { get; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001FF RID: 511
		public abstract bool IsLeaf { get; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000200 RID: 512
		public abstract bool IsSequence { get; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000201 RID: 513
		public abstract Control GroupControl { get; }

		// Token: 0x06000202 RID: 514
		public abstract void Notify(TabGroupBase.NotifyCode code);

		// Token: 0x06000203 RID: 515
		public abstract bool ContainsProminent(bool recurse);

		// Token: 0x06000204 RID: 516
		public abstract void SaveToXml(XmlTextWriter xmlOut);

		// Token: 0x06000205 RID: 517
		public abstract void LoadFromXml(XmlTextReader xmlIn);

		// Token: 0x0400007E RID: 126
		protected static int _count = 0;

		// Token: 0x0400007F RID: 127
		protected int _unique;

		// Token: 0x04000080 RID: 128
		protected object _tag;

		// Token: 0x04000081 RID: 129
		protected Size _minSize;

		// Token: 0x04000082 RID: 130
		protected decimal _space;

		// Token: 0x04000083 RID: 131
		protected TabGroupBase _parent;

		// Token: 0x04000084 RID: 132
		protected TabbedGroups _tabbedGroups;

		// Token: 0x02000031 RID: 49
		public enum NotifyCode
		{
			// Token: 0x04000086 RID: 134
			StyleChanged,
			// Token: 0x04000087 RID: 135
			ProminentChanged,
			// Token: 0x04000088 RID: 136
			MinimumSizeChanged,
			// Token: 0x04000089 RID: 137
			ResizeBarVectorChanged,
			// Token: 0x0400008A RID: 138
			ResizeBarColorChanged,
			// Token: 0x0400008B RID: 139
			DisplayTabMode,
			// Token: 0x0400008C RID: 140
			ImageListChanging,
			// Token: 0x0400008D RID: 141
			ImageListChanged
		}
	}
}
