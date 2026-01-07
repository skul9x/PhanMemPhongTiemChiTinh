using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000033 RID: 51
	public class TabGroupSequence : TabGroupBase, IResizeSource
	{
		// Token: 0x0600022D RID: 557 RVA: 0x00008F0B File Offset: 0x00007F0B
		public TabGroupSequence(TabbedGroups tabbedGroups) : base(tabbedGroups)
		{
			this.InternalConstruct(tabbedGroups, Direction.Horizontal);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00008F1C File Offset: 0x00007F1C
		public TabGroupSequence(TabbedGroups tabbedGroups, TabGroupBase parent) : base(tabbedGroups, parent)
		{
			this.InternalConstruct(null, Direction.Horizontal);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00008F2E File Offset: 0x00007F2E
		public TabGroupSequence(TabbedGroups tabbedGroups, TabGroupBase parent, Direction direction) : base(tabbedGroups, parent)
		{
			this.InternalConstruct(null, direction);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00008F40 File Offset: 0x00007F40
		protected void InternalConstruct(Control control, Direction direction)
		{
			if (control == null)
			{
				this._control = new Panel();
			}
			else
			{
				this._control = control;
			}
			this._control.Resize += this.OnControlResize;
			this._direction = direction;
			this._children = new TabGroupBaseCollection();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00008F90 File Offset: 0x00007F90
		public override int Count
		{
			get
			{
				return this._children.Count;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00008FAC File Offset: 0x00007FAC
		public override bool IsLeaf
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00008FC0 File Offset: 0x00007FC0
		public override bool IsSequence
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00008FD4 File Offset: 0x00007FD4
		public override Control GroupControl
		{
			get
			{
				return this._control;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00008FEC File Offset: 0x00007FEC
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00009003 File Offset: 0x00008003
		public Direction Direction
		{
			get
			{
				return this._direction;
			}
			set
			{
				if (this._direction != value)
				{
					this._direction = value;
					this.RepositionChildren();
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000901C File Offset: 0x0000801C
		public VisualStyle Style
		{
			get
			{
				return this._tabbedGroups.Style;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00009038 File Offset: 0x00008038
		public int ResizeBarVector
		{
			get
			{
				return this._tabbedGroups.ResizeBarVector;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00009054 File Offset: 0x00008054
		public Color ResizeBarColor
		{
			get
			{
				return this._tabbedGroups.ResizeBarColor;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00009070 File Offset: 0x00008070
		public Color BackgroundColor
		{
			get
			{
				return this._tabbedGroups.BackColor;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000908C File Offset: 0x0000808C
		public TabGroupLeaf AddNewLeaf()
		{
			TabGroupLeaf tabGroupLeaf = new TabGroupLeaf(this._tabbedGroups, this);
			this.Add(tabGroupLeaf);
			return tabGroupLeaf;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000090B4 File Offset: 0x000080B4
		public TabGroupLeaf InsertNewLeaf(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", index, "Insert index must be at least 0");
			}
			if (index >= this._children.Count)
			{
				throw new ArgumentOutOfRangeException("index", index, "Cannot insert after end of current entries");
			}
			TabGroupLeaf tabGroupLeaf = new TabGroupLeaf(this._tabbedGroups, this);
			this.Insert(index, tabGroupLeaf);
			return tabGroupLeaf;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000911A File Offset: 0x0000811A
		public void Remove(TabGroupBase group)
		{
			this.RemoveAt(this._children.IndexOf(group));
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00009130 File Offset: 0x00008130
		public void RemoveAt(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", index, "RemoveAt index must be at least 0");
			}
			if (index >= this._children.Count)
			{
				throw new ArgumentOutOfRangeException("index", index, "Cannot remove entry after end of list");
			}
			if (this._children[index] == this._tabbedGroups.ActiveLeaf)
			{
				this._tabbedGroups.MoveActiveToNearestFromLeaf(this._children[index]);
			}
			this._tabbedGroups.GroupRemoved(this._children[index]);
			if (this._children.Count == 1)
			{
				ControlHelper.RemoveAt(this._control.Controls, 0);
			}
			else
			{
				int index2 = 0;
				if (index != 0)
				{
					index2 = index * 2 - 1;
				}
				ControlHelper.RemoveAt(this._control.Controls, index2);
				ControlHelper.RemoveAt(this._control.Controls, index2);
			}
			decimal space = this._children[index].Space;
			this._children.RemoveAt(index);
			this.RemoveWindowSpace(space);
			this.RepositionChildren();
			if (this._children.Count == 0 && this._tabbedGroups.AutoCompact)
			{
				this._tabbedGroups.Compact();
			}
			this._tabbedGroups.EnforceAtLeastOneLeaf();
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00009284 File Offset: 0x00008284
		public int IndexOf(TabGroupBase group)
		{
			return this._children.IndexOf(group);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000092A4 File Offset: 0x000082A4
		public void Clear()
		{
			if (this._children.IndexOf(this._tabbedGroups.ActiveLeaf) != 0)
			{
				this._tabbedGroups.MoveActiveToNearestFromSequence(this);
			}
			ControlHelper.RemoveAll(this._control);
			this._children.Clear();
			this._control.Invalidate();
			if (this._tabbedGroups.AutoCompact)
			{
				this._tabbedGroups.Compact();
			}
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x1700006D RID: 109
		public TabGroupBase this[int index]
		{
			get
			{
				return this._children[index];
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00009348 File Offset: 0x00008348
		public override void Notify(TabGroupBase.NotifyCode code)
		{
			switch (code)
			{
			case TabGroupBase.NotifyCode.StyleChanged:
				foreach (object obj in this._control.Controls)
				{
					Control control = (Control)obj;
					if (control is ResizeBar)
					{
						(control as ResizeBar).Style = this._tabbedGroups.Style;
					}
				}
				this.RepositionChildren();
				break;
			case TabGroupBase.NotifyCode.ProminentChanged:
			case TabGroupBase.NotifyCode.MinimumSizeChanged:
				this.RepositionChildren();
				break;
			case TabGroupBase.NotifyCode.ResizeBarVectorChanged:
				this.RepositionChildren();
				break;
			case TabGroupBase.NotifyCode.ResizeBarColorChanged:
				if (this._children.Count > 1)
				{
					this._control.Invalidate();
				}
				break;
			}
			foreach (object obj2 in this._children)
			{
				TabGroupBase tabGroupBase = (TabGroupBase)obj2;
				tabGroupBase.Notify(code);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00009480 File Offset: 0x00008480
		public void Rebalance(bool recurse)
		{
			if (this._children.Count > 0)
			{
				decimal num = decimal.Round(100m / this._children.Count, 3);
				foreach (object obj in this._children)
				{
					TabGroupBase tabGroupBase = (TabGroupBase)obj;
					tabGroupBase.Space = num;
				}
				decimal num2 = 100m - num * this._children.Count;
				if (num2 != 0m)
				{
					this._children[this._children.Count - 1].Space += num2;
				}
				if (recurse)
				{
					foreach (object obj2 in this._children)
					{
						TabGroupBase tabGroupBase2 = (TabGroupBase)obj2;
						if (tabGroupBase2.IsSequence)
						{
							(tabGroupBase2 as TabGroupSequence).Rebalance(recurse);
						}
					}
				}
			}
			this.RepositionChildren();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000095EC File Offset: 0x000085EC
		public override bool ContainsProminent(bool recurse)
		{
			TabGroupLeaf prominentLeaf = this._tabbedGroups.ProminentLeaf;
			bool result;
			if (prominentLeaf == null)
			{
				result = false;
			}
			else
			{
				foreach (object obj in this._children)
				{
					TabGroupBase tabGroupBase = (TabGroupBase)obj;
					if (tabGroupBase.IsLeaf && tabGroupBase == prominentLeaf)
					{
						return true;
					}
				}
				if (recurse)
				{
					foreach (object obj2 in this._children)
					{
						TabGroupBase tabGroupBase2 = (TabGroupBase)obj2;
						if (tabGroupBase2.IsSequence && tabGroupBase2.ContainsProminent(recurse))
						{
							return true;
						}
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000096E8 File Offset: 0x000086E8
		public override void SaveToXml(XmlTextWriter xmlOut)
		{
			xmlOut.WriteStartElement("Sequence");
			xmlOut.WriteAttributeString("Count", this._children.Count.ToString());
			xmlOut.WriteAttributeString("Unique", this._unique.ToString());
			xmlOut.WriteAttributeString("Space", this._space.ToString());
			xmlOut.WriteAttributeString("Direction", this._direction.ToString());
			foreach (object obj in this._children)
			{
				TabGroupBase tabGroupBase = (TabGroupBase)obj;
				tabGroupBase.SaveToXml(xmlOut);
			}
			xmlOut.WriteEndElement();
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000097C4 File Offset: 0x000087C4
		public override void LoadFromXml(XmlTextReader xmlIn)
		{
			string attribute = xmlIn.GetAttribute(0);
			string attribute2 = xmlIn.GetAttribute(1);
			string attribute3 = xmlIn.GetAttribute(2);
			string attribute4 = xmlIn.GetAttribute(3);
			int num = Convert.ToInt32(attribute);
			int unique = Convert.ToInt32(attribute2);
			decimal space = Convert.ToDecimal(attribute3);
			Direction direction = (attribute4 == "Horizontal") ? Direction.Horizontal : Direction.Vertical;
			this._unique = unique;
			this._space = space;
			this._direction = direction;
			for (int i = 0; i < num; i++)
			{
				if (!xmlIn.Read())
				{
					throw new ArgumentException("An element was expected but could not be read in");
				}
				TabGroupBase tabGroupBase;
				if (xmlIn.Name == "Sequence")
				{
					tabGroupBase = new TabGroupSequence(this._tabbedGroups, this);
				}
				else
				{
					if (!(xmlIn.Name == "Leaf"))
					{
						throw new ArgumentException("Unknown element was encountered");
					}
					tabGroupBase = new TabGroupLeaf(this._tabbedGroups, this);
				}
				bool flag = !xmlIn.IsEmptyElement;
				tabGroupBase.LoadFromXml(xmlIn);
				this.Add(tabGroupBase);
				if (flag)
				{
					if (!xmlIn.Read())
					{
						throw new ArgumentException("Could not read in next expected node");
					}
					if (xmlIn.NodeType != XmlNodeType.EndElement)
					{
						throw new ArgumentException("EndElement expected but not found");
					}
				}
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x000098F8 File Offset: 0x000088F8
		public void Compact()
		{
			this.Compact(this._tabbedGroups.CompactOptions);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000990C File Offset: 0x0000890C
		public void Compact(TabbedGroups.CompactFlags flags)
		{
			foreach (object obj in this._children)
			{
				TabGroupBase tabGroupBase = (TabGroupBase)obj;
				if (tabGroupBase.IsSequence)
				{
					(tabGroupBase as TabGroupSequence).Compact(flags);
				}
			}
			this.CompactRemoveEmptyTabLeafs(flags);
			this.CompactRemoveEmptyTabSequences(flags);
			this.CompactReduceSingleEntries(flags);
			this.CompactReduceSameDirection(flags);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000999C File Offset: 0x0000899C
		public void Reposition()
		{
			this.RepositionChildren();
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000099A4 File Offset: 0x000089A4
		protected void CompactRemoveEmptyTabLeafs(TabbedGroups.CompactFlags flags)
		{
			if ((flags & TabbedGroups.CompactFlags.RemoveEmptyTabLeaf) != (TabbedGroups.CompactFlags)0)
			{
				int num = this._children.Count;
				for (int i = 0; i < num; i++)
				{
					if (this._children[i].IsLeaf)
					{
						TabGroupLeaf tabGroupLeaf = (TabGroupLeaf)this._children[i];
						if (tabGroupLeaf.Count == 0)
						{
							if (this._tabbedGroups.ActiveLeaf == tabGroupLeaf)
							{
								TabGroupLeaf tabGroupLeaf2 = this._tabbedGroups.NextLeaf(tabGroupLeaf);
								if (tabGroupLeaf2 == null)
								{
									tabGroupLeaf2 = this._tabbedGroups.PreviousLeaf(tabGroupLeaf);
								}
								this._tabbedGroups.ActiveLeaf = tabGroupLeaf2;
							}
							this.RemoveAt(i);
							num--;
							i--;
							if (this._tabbedGroups.AutoCalculateDirty)
							{
								this._tabbedGroups.Dirty = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00009A64 File Offset: 0x00008A64
		protected void CompactRemoveEmptyTabSequences(TabbedGroups.CompactFlags flags)
		{
			if ((flags & TabbedGroups.CompactFlags.RemoveEmptyTabSequence) != (TabbedGroups.CompactFlags)0)
			{
				int num = this._children.Count;
				for (int i = 0; i < num; i++)
				{
					if (this._children[i].IsSequence)
					{
						TabGroupSequence tabGroupSequence = (TabGroupSequence)this._children[i];
						if (tabGroupSequence.Count == 0)
						{
							this.RemoveAt(i);
							num--;
							i--;
							if (this._tabbedGroups.AutoCalculateDirty)
							{
								this._tabbedGroups.Dirty = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00009AE4 File Offset: 0x00008AE4
		protected void CompactReduceSingleEntries(TabbedGroups.CompactFlags flags)
		{
			bool flag = false;
			if ((flags & TabbedGroups.CompactFlags.ReduceSingleEntries) != (TabbedGroups.CompactFlags)0)
			{
				int count = this._children.Count;
				for (int i = 0; i < count; i++)
				{
					if (this._children[i].IsSequence)
					{
						TabGroupSequence tabGroupSequence = (TabGroupSequence)this._children[i];
						if (tabGroupSequence.Count == 1)
						{
							decimal realSpace = tabGroupSequence.RealSpace;
							TabGroupBase tabGroupBase = tabGroupSequence[0];
							tabGroupBase.SetParent(this);
							int num = this._control.Controls.IndexOf(tabGroupSequence.GroupControl);
							ControlHelper.RemoveAt(this._control.Controls, num);
							this._control.Controls.Add(tabGroupBase.GroupControl);
							this._control.Controls.SetChildIndex(tabGroupBase.GroupControl, num);
							this._children.RemoveAt(i);
							this._children.Insert(i, tabGroupBase);
							tabGroupBase.RealSpace = realSpace;
							flag = true;
							if (this._tabbedGroups.AutoCalculateDirty)
							{
								this._tabbedGroups.Dirty = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				this.RepositionChildren();
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00009C08 File Offset: 0x00008C08
		protected void CompactReduceSameDirection(TabbedGroups.CompactFlags flags)
		{
			bool flag = false;
			if ((flags & TabbedGroups.CompactFlags.ReduceSameDirection) != (TabbedGroups.CompactFlags)0)
			{
				int num = this._children.Count;
				for (int i = 0; i < num; i++)
				{
					if (this._children[i].IsSequence)
					{
						TabGroupSequence tabGroupSequence = (TabGroupSequence)this._children[i];
						if (this._direction == tabGroupSequence.Direction)
						{
							decimal realSpace = tabGroupSequence.RealSpace;
							int num2 = this._control.Controls.IndexOf(tabGroupSequence.GroupControl);
							if (num2 > 0)
							{
								ControlHelper.RemoveAt(this._control.Controls, num2);
							}
							ControlHelper.RemoveAt(this._control.Controls, num2);
							this._children.RemoveAt(i);
							num--;
							decimal num3 = 0m;
							int count = tabGroupSequence.Count;
							bool flag2 = true;
							for (int j = 0; j < count; j++)
							{
								TabGroupBase tabGroupBase = tabGroupSequence[j];
								decimal realSpace2 = tabGroupBase.RealSpace;
								decimal num4 = decimal.Round(realSpace / 100m * realSpace2, 3);
								num3 += num4;
								tabGroupBase.RealSpace = num4;
								tabGroupBase.SetParent(this);
								if (num2 > 0 && !flag2)
								{
									ResizeBar resizeBar = new ResizeBar(this._direction, this);
									this._control.Controls.Add(resizeBar);
									this._control.Controls.SetChildIndex(resizeBar, num2++);
								}
								this._control.Controls.Add(tabGroupBase.GroupControl);
								this._control.Controls.SetChildIndex(tabGroupBase.GroupControl, num2++);
								this._children.Insert(i, tabGroupBase);
								i++;
								num++;
								flag2 = false;
							}
							this._children[i - 1].RealSpace += realSpace - num3;
							flag = true;
							if (this._tabbedGroups.AutoCalculateDirty)
							{
								this._tabbedGroups.Dirty = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				this.RepositionChildren();
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00009E20 File Offset: 0x00008E20
		protected TabGroupBase Add(TabGroupBase group)
		{
			this._children.Add(group);
			if (this._children.Count == 1)
			{
				this._control.Controls.Add(group.GroupControl);
			}
			else
			{
				ResizeBar value = new ResizeBar(this._direction, this);
				this._control.Controls.Add(value);
				this._control.Controls.Add(group.GroupControl);
			}
			if (!this._tabbedGroups.Initializing)
			{
				this.AllocateSpace(group);
				this.RepositionChildren();
			}
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
			return group;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00009ECC File Offset: 0x00008ECC
		protected TabGroupBase Insert(int index, TabGroupBase group)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", index, "Insert index must be at least 0");
			}
			if (index >= this._children.Count)
			{
				throw new ArgumentOutOfRangeException("index", index, "Cannot insert after end of current entries");
			}
			this._children.Insert(index, group);
			ResizeBar resizeBar = new ResizeBar(this._direction, this);
			this._control.Controls.Add(resizeBar);
			this._control.Controls.Add(group.GroupControl);
			if (index == 0)
			{
				this._control.Controls.SetChildIndex(resizeBar, 0);
				this._control.Controls.SetChildIndex(group.GroupControl, 0);
			}
			else
			{
				int newIndex = index * 2 - 1;
				this._control.Controls.SetChildIndex(resizeBar, newIndex++);
				this._control.Controls.SetChildIndex(group.GroupControl, newIndex);
			}
			this.AllocateSpace(group);
			this.RepositionChildren();
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
			return group;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00009FE4 File Offset: 0x00008FE4
		internal void Replace(TabGroupBase orig, TabGroupBase replace)
		{
			int num = this._children.IndexOf(orig);
			replace.RealSpace = orig.RealSpace;
			if (this._children.Count == 1)
			{
				ControlHelper.RemoveAt(this._control.Controls, 0);
			}
			else
			{
				int index = 0;
				if (num != 0)
				{
					index = num * 2 - 1;
				}
				ControlHelper.RemoveAt(this._control.Controls, index);
				ControlHelper.RemoveAt(this._control.Controls, index);
			}
			if (num == 0)
			{
				if (this._children.Count > 1)
				{
					ResizeBar resizeBar = new ResizeBar(this._direction, this);
					this._control.Controls.Add(resizeBar);
					this._control.Controls.SetChildIndex(resizeBar, 0);
				}
				this._control.Controls.Add(replace.GroupControl);
				this._control.Controls.SetChildIndex(replace.GroupControl, 0);
			}
			else
			{
				ResizeBar resizeBar2 = new ResizeBar(this._direction, this);
				this._control.Controls.Add(resizeBar2);
				this._control.Controls.Add(replace.GroupControl);
				int newIndex = num * 2 - 1;
				this._control.Controls.SetChildIndex(resizeBar2, newIndex++);
				this._control.Controls.SetChildIndex(replace.GroupControl, newIndex);
			}
			replace.SetParent(this);
			this._children[num] = replace;
			this.RepositionChildren();
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000A168 File Offset: 0x00009168
		protected void AllocateSpace(TabGroupBase newGroup)
		{
			if (this._children.Count == 1)
			{
				newGroup.Space = 100m;
			}
			else
			{
				decimal d = 100m / this._children.Count;
				decimal num = d / (this._children.Count - 1);
				decimal num2 = 0m;
				foreach (object obj in this._children)
				{
					TabGroupBase tabGroupBase = (TabGroupBase)obj;
					if (tabGroupBase != newGroup)
					{
						decimal num3 = tabGroupBase.Space;
						decimal d2 = num;
						if (num3 < d2)
						{
							d2 = num3;
						}
						num3 -= d2;
						num3 = decimal.Round(num3, 3);
						tabGroupBase.Space = num3;
						num2 += num3;
					}
				}
				newGroup.Space = 100m - num2;
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000A284 File Offset: 0x00009284
		protected void RemoveWindowSpace(decimal space)
		{
			if (this._children.Count != 0)
			{
				if (this._children.Count == 1)
				{
					this._children[0].Space = 100m;
				}
				else if (space > 0m)
				{
					decimal num = 0m;
					decimal d = space / this._children.Count;
					foreach (object obj in this._children)
					{
						TabGroupBase tabGroupBase = (TabGroupBase)obj;
						decimal num2 = decimal.Round(tabGroupBase.Space + d, 3);
						tabGroupBase.Space = num2;
						num += num2;
					}
					if (num > 100m)
					{
						this._children[0].Space -= num - 100m;
					}
					else if (num < 100m)
					{
						this._children[0].Space += 100m - num;
					}
				}
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000A3E8 File Offset: 0x000093E8
		protected void RepositionChildren()
		{
			Rectangle clientRectangle = this._control.ClientRectangle;
			if (this._children.Count > 0)
			{
				int num;
				int delta;
				if (this._direction == Direction.Vertical)
				{
					num = clientRectangle.Height;
					delta = clientRectangle.Top;
				}
				else
				{
					num = clientRectangle.Width;
					delta = clientRectangle.Left;
				}
				if (num < 0)
				{
					num = 0;
				}
				int num2 = 0;
				int[] array = new int[checked((uint)this._control.Controls.Count)];
				this.AllocateMandatorySizes(ref array, ref num2, ref num);
				if (num > 0)
				{
					this.AllocateRemainingSpace(ref array, num);
				}
				this.RepositionChildren(ref array, clientRectangle, delta);
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000A480 File Offset: 0x00009480
		protected void AllocateMandatorySizes(ref int[] positions, ref int barSpace, ref int space)
		{
			int i = 0;
			int num = 0;
			while (i < this._control.Controls.Count)
			{
				ResizeBar resizeBar = this._control.Controls[i] as ResizeBar;
				if (resizeBar != null)
				{
					positions[i] = resizeBar.Length;
					barSpace += positions[i];
				}
				else
				{
					Size minimumSize = this._children[num++].MinimumSize;
					if (this._direction == Direction.Vertical)
					{
						positions[i] = minimumSize.Height;
					}
					else
					{
						positions[i] = minimumSize.Width;
					}
				}
				space -= positions[i];
				i++;
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000A51C File Offset: 0x0000951C
		protected void AllocateRemainingSpace(ref int[] positions, int windowSpace)
		{
			int num = 0;
			int i = 0;
			int num2 = 0;
			while (i < this._control.Controls.Count)
			{
				Control control = this._control.Controls[i];
				if (!(control is ResizeBar))
				{
					int num3 = (int)(windowSpace / 100m * this._children[num2++].Space);
					if (num2 == this._children.Count)
					{
						num3 = windowSpace - num;
					}
					int[] array;
					IntPtr intPtr;
					(array = positions)[(int)(intPtr = (IntPtr)i)] = array[(int)intPtr] + num3;
					num += num3;
				}
				i++;
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000A5CC File Offset: 0x000095CC
		protected void RepositionChildren(ref int[] positions, Rectangle clientRect, int delta)
		{
			for (int i = 0; i < this._control.Controls.Count; i++)
			{
				int num = positions[i];
				ResizeBar resizeBar = this._control.Controls[i] as ResizeBar;
				if (resizeBar != null)
				{
					if (this._direction == Direction.Vertical)
					{
						resizeBar.Location = new Point(clientRect.X, delta);
						resizeBar.Width = clientRect.Width;
						resizeBar.Height = num;
						delta += num;
					}
					else
					{
						resizeBar.Location = new Point(delta, clientRect.Y);
						resizeBar.Height = clientRect.Height;
						resizeBar.Width = num;
						delta += num;
					}
				}
				else
				{
					Control control = this._control.Controls[i];
					if (control != null)
					{
						if (num == 0)
						{
							control.Hide();
						}
						else
						{
							if (this._direction == Direction.Vertical)
							{
								control.Location = new Point(clientRect.X, delta);
								control.Width = clientRect.Width;
								control.Height = num;
							}
							else
							{
								control.Location = new Point(delta, clientRect.Y);
								control.Height = clientRect.Height;
								control.Width = num;
							}
							if (!control.Visible)
							{
								control.Show();
							}
							delta += num;
						}
					}
				}
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000A70B File Offset: 0x0000970B
		protected void OnControlResize(object sender, EventArgs e)
		{
			this.RepositionChildren();
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A714 File Offset: 0x00009714
		public bool CanResize(ResizeBar bar)
		{
			bool result;
			if (!this._tabbedGroups.ResizeBarLock && this._tabbedGroups.ProminentLeaf == null)
			{
				int num = this._control.Controls.IndexOf(bar);
				int num2 = (num - 1) / 2;
				TabGroupBase tabGroupBase = this._children[num2];
				TabGroupBase tabGroupBase2 = this._children[num2 + 1];
				result = (!(tabGroupBase.Space <= 0m) || !(tabGroupBase2.Space <= 0m));
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000A7A8 File Offset: 0x000097A8
		public bool StartResizeOperation(ResizeBar bar, ref Rectangle screenBoundary)
		{
			int num = this._control.Controls.IndexOf(bar);
			int num2 = (num - 1) / 2;
			TabGroupBase tabGroupBase = this._children[num2];
			TabGroupBase tabGroupBase2 = this._children[num2 + 1];
			screenBoundary = this._control.RectangleToScreen(this._control.ClientRectangle);
			Rectangle rectangle = tabGroupBase.GroupControl.RectangleToScreen(tabGroupBase.GroupControl.ClientRectangle);
			Rectangle rectangle2 = tabGroupBase2.GroupControl.RectangleToScreen(tabGroupBase2.GroupControl.ClientRectangle);
			if (this._direction == Direction.Vertical)
			{
				screenBoundary.Y = rectangle.Y + tabGroupBase.MinimumSize.Height;
				screenBoundary.Height -= screenBoundary.Bottom - rectangle2.Bottom;
				screenBoundary.Height -= tabGroupBase2.MinimumSize.Height;
			}
			else
			{
				screenBoundary.X = rectangle.X + tabGroupBase.MinimumSize.Width;
				screenBoundary.Width -= screenBoundary.Right - rectangle2.Right;
				screenBoundary.Width -= tabGroupBase2.MinimumSize.Width;
			}
			return true;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A8F0 File Offset: 0x000098F0
		public void EndResizeOperation(ResizeBar bar, int delta)
		{
			int num = this._control.Controls.IndexOf(bar);
			int index = (num - 1) / 2;
			TabGroupBase group = this._children[index];
			this.DeltaGroupSpace(group, delta);
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000A944 File Offset: 0x00009944
		protected void DeltaGroupSpace(TabGroupBase group, int vector)
		{
			Rectangle clientRectangle = this._control.ClientRectangle;
			int num;
			int num2;
			if (this._direction == Direction.Vertical)
			{
				num = clientRectangle.Height;
				num2 = vector + group.GroupControl.Height;
				num2 -= group.MinimumSize.Height;
			}
			else
			{
				num = clientRectangle.Width;
				num2 = vector + group.GroupControl.Width;
				num2 -= group.MinimumSize.Width;
			}
			int num3 = 0;
			int[] array = new int[checked((uint)this._control.Controls.Count)];
			this.AllocateMandatorySizes(ref array, ref num3, ref num);
			decimal d = 0m;
			if (num2 > 0 && num > 0)
			{
				d = num2 / num * 100m;
			}
			decimal d2 = d - group.Space;
			TabGroupBase tabGroupBase = this._children[this._children.IndexOf(group) + 1];
			if (tabGroupBase.Space - d2 < 0m)
			{
				d2 = tabGroupBase.Space;
			}
			group.Space += d2;
			tabGroupBase.Space -= d2;
			this.RepositionChildren();
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000AA8C File Offset: 0x00009A8C
		internal Control.ControlCollection ChildControls
		{
			get
			{
				return this._control.Controls;
			}
		}

		// Token: 0x040000A0 RID: 160
		protected const int SPACE_PRECISION = 3;

		// Token: 0x040000A1 RID: 161
		protected Control _control;

		// Token: 0x040000A2 RID: 162
		protected Direction _direction;

		// Token: 0x040000A3 RID: 163
		protected TabGroupBaseCollection _children;
	}
}
