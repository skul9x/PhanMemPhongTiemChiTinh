using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x020004FA RID: 1274
	internal class CategoryGridEntry : GridEntry
	{
		// Token: 0x06005387 RID: 21383 RVA: 0x0015DEBC File Offset: 0x0015C0BC
		public CategoryGridEntry(PropertyGrid ownerGrid, GridEntry peParent, string name, GridEntry[] childGridEntries) : base(ownerGrid, peParent)
		{
			this.name = name;
			if (CategoryGridEntry.categoryStates == null)
			{
				CategoryGridEntry.categoryStates = new Hashtable();
			}
			Hashtable obj = CategoryGridEntry.categoryStates;
			lock (obj)
			{
				if (!CategoryGridEntry.categoryStates.ContainsKey(name))
				{
					CategoryGridEntry.categoryStates.Add(name, true);
				}
			}
			this.IsExpandable = true;
			for (int i = 0; i < childGridEntries.Length; i++)
			{
				childGridEntries[i].ParentGridEntry = this;
			}
			base.ChildCollection = new GridEntryCollection(this, childGridEntries);
			Hashtable obj2 = CategoryGridEntry.categoryStates;
			lock (obj2)
			{
				this.InternalExpanded = (bool)CategoryGridEntry.categoryStates[name];
			}
			this.SetFlag(64, true);
		}

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x0001180C File Offset: 0x0000FA0C
		internal override bool HasValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005389 RID: 21385 RVA: 0x0015DFAC File Offset: 0x0015C1AC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.backBrush != null)
				{
					this.backBrush.Dispose();
					this.backBrush = null;
				}
				if (base.ChildCollection != null)
				{
					base.ChildCollection = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600538A RID: 21386 RVA: 0x000070A6 File Offset: 0x000052A6
		public override void DisposeChildren()
		{
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x0600538B RID: 21387 RVA: 0x0015DFE1 File Offset: 0x0015C1E1
		public override int PropertyDepth
		{
			get
			{
				return base.PropertyDepth - 1;
			}
		}

		// Token: 0x0600538C RID: 21388 RVA: 0x0015DFEB File Offset: 0x0015C1EB
		protected override GridEntry.GridEntryAccessibleObject GetAccessibilityObject()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new CategoryGridEntry.CategoryGridEntryAccessibleObject(this);
			}
			return base.GetAccessibilityObject();
		}

		// Token: 0x0600538D RID: 21389 RVA: 0x0015E001 File Offset: 0x0015C201
		protected override Brush GetBackgroundBrush(Graphics g)
		{
			return this.GridEntryHost.GetLineBrush(g);
		}

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x0600538E RID: 21390 RVA: 0x0015E00F File Offset: 0x0015C20F
		protected override Color LabelTextColor
		{
			get
			{
				return this.ownerGrid.CategoryForeColor;
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x0600538F RID: 21391 RVA: 0x0015E01C File Offset: 0x0015C21C
		public override bool Expandable
		{
			get
			{
				return !this.GetFlagSet(524288);
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (set) Token: 0x06005390 RID: 21392 RVA: 0x0015E02C File Offset: 0x0015C22C
		internal override bool InternalExpanded
		{
			set
			{
				base.InternalExpanded = value;
				Hashtable obj = CategoryGridEntry.categoryStates;
				lock (obj)
				{
					CategoryGridEntry.categoryStates[this.name] = value;
				}
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06005391 RID: 21393 RVA: 0x00012E4E File Offset: 0x0001104E
		public override GridItemType GridItemType
		{
			get
			{
				return GridItemType.Category;
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06005392 RID: 21394 RVA: 0x00015C90 File Offset: 0x00013E90
		public override string HelpKeyword
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06005393 RID: 21395 RVA: 0x0015E084 File Offset: 0x0015C284
		public override string PropertyLabel
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06005394 RID: 21396 RVA: 0x0015E08C File Offset: 0x0015C28C
		internal override int PropertyLabelIndent
		{
			get
			{
				PropertyGridView gridEntryHost = this.GridEntryHost;
				return 1 + gridEntryHost.GetOutlineIconSize() + 5 + base.PropertyDepth * gridEntryHost.GetDefaultOutlineIndent();
			}
		}

		// Token: 0x06005395 RID: 21397 RVA: 0x000F17E8 File Offset: 0x000EF9E8
		public override string GetPropertyTextValue(object o)
		{
			return "";
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06005396 RID: 21398 RVA: 0x0015E0B8 File Offset: 0x0015C2B8
		public override Type PropertyType
		{
			get
			{
				return typeof(void);
			}
		}

		// Token: 0x06005397 RID: 21399 RVA: 0x0015E0C4 File Offset: 0x0015C2C4
		public override object GetChildValueOwner(GridEntry childEntry)
		{
			return this.ParentGridEntry.GetChildValueOwner(childEntry);
		}

		// Token: 0x06005398 RID: 21400 RVA: 0x00012E4E File Offset: 0x0001104E
		protected override bool CreateChildren(bool diffOldChildren)
		{
			return true;
		}

		// Token: 0x06005399 RID: 21401 RVA: 0x0015E0D4 File Offset: 0x0015C2D4
		public override string GetTestingInfo()
		{
			string str = "object = (";
			str += base.FullLabel;
			return str + "), Category = (" + this.PropertyLabel + ")";
		}

		// Token: 0x0600539A RID: 21402 RVA: 0x0015E10C File Offset: 0x0015C30C
		public override void PaintLabel(Graphics g, Rectangle rect, Rectangle clipRect, bool selected, bool paintFullLabel)
		{
			base.PaintLabel(g, rect, clipRect, false, true);
			if (selected && this.hasFocus)
			{
				bool boldFont = (this.Flags & 64) != 0;
				Font font = base.GetFont(boldFont);
				int labelTextWidth = base.GetLabelTextWidth(this.PropertyLabel, g, font);
				int x = this.PropertyLabelIndent - 2;
				Rectangle rectangle = new Rectangle(x, rect.Y, labelTextWidth + 3, rect.Height - 1);
				if (SystemInformation.HighContrast && !base.OwnerGrid.developerOverride && AccessibilityImprovements.Level1)
				{
					ControlPaint.DrawFocusRectangle(g, rectangle, SystemColors.ControlText, base.OwnerGrid.LineColor);
				}
				else
				{
					ControlPaint.DrawFocusRectangle(g, rectangle);
				}
			}
			if (this.parentPE.GetChildIndex(this) > 0)
			{
				using (Pen pen = new Pen(this.ownerGrid.CategorySplitterColor, 1f))
				{
					g.DrawLine(pen, rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Y - 1);
				}
			}
		}

		// Token: 0x0600539B RID: 21403 RVA: 0x0015E22C File Offset: 0x0015C42C
		public override void PaintValue(object val, Graphics g, Rectangle rect, Rectangle clipRect, GridEntry.PaintValueFlags paintFlags)
		{
			base.PaintValue(val, g, rect, clipRect, paintFlags & ~GridEntry.PaintValueFlags.DrawSelected);
			if (this.parentPE.GetChildIndex(this) > 0)
			{
				using (Pen pen = new Pen(this.ownerGrid.CategorySplitterColor, 1f))
				{
					g.DrawLine(pen, rect.X - 2, rect.Y - 1, rect.Width + 1, rect.Y - 1);
				}
			}
		}

		// Token: 0x0600539C RID: 21404 RVA: 0x0015E2B8 File Offset: 0x0015C4B8
		internal override bool NotifyChildValue(GridEntry pe, int type)
		{
			return this.parentPE.NotifyChildValue(pe, type);
		}

		// Token: 0x040036B1 RID: 14001
		internal string name;

		// Token: 0x040036B2 RID: 14002
		private Brush backBrush;

		// Token: 0x040036B3 RID: 14003
		private static Hashtable categoryStates;

		// Token: 0x02000888 RID: 2184
		[ComVisible(true)]
		internal class CategoryGridEntryAccessibleObject : GridEntry.GridEntryAccessibleObject
		{
			// Token: 0x060071D2 RID: 29138 RVA: 0x001A0A96 File Offset: 0x0019EC96
			public CategoryGridEntryAccessibleObject(CategoryGridEntry owningCategoryGridEntry) : base(owningCategoryGridEntry)
			{
				this._owningCategoryGridEntry = owningCategoryGridEntry;
			}

			// Token: 0x060071D3 RID: 29139 RVA: 0x001A0AA8 File Offset: 0x0019ECA8
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				PropertyGridView.PropertyGridViewAccessibleObject propertyGridViewAccessibleObject = (PropertyGridView.PropertyGridViewAccessibleObject)this.Parent;
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return this.Parent;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					return propertyGridViewAccessibleObject.GetNextCategory(this._owningCategoryGridEntry);
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
					return propertyGridViewAccessibleObject.GetPreviousCategory(this._owningCategoryGridEntry);
				case UnsafeNativeMethods.NavigateDirection.FirstChild:
					return propertyGridViewAccessibleObject.GetFirstChildProperty(this._owningCategoryGridEntry);
				case UnsafeNativeMethods.NavigateDirection.LastChild:
					return propertyGridViewAccessibleObject.GetLastChildProperty(this._owningCategoryGridEntry);
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x060071D4 RID: 29140 RVA: 0x001A0B1F File Offset: 0x0019ED1F
			internal override bool IsPatternSupported(int patternId)
			{
				return (AccessibilityImprovements.Level4 && (patternId == 10007 || patternId == 10013)) || base.IsPatternSupported(patternId);
			}

			// Token: 0x060071D5 RID: 29141 RVA: 0x001A0B41 File Offset: 0x0019ED41
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level4)
				{
					if (propertyID == 30003)
					{
						return 50024;
					}
					if (propertyID == 30004)
					{
						if (AccessibilityImprovements.Level5)
						{
							return SR.GetString("CategoryPropertyGridLocalizedControlType");
						}
					}
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170018FA RID: 6394
			// (get) Token: 0x060071D6 RID: 29142 RVA: 0x001A0B80 File Offset: 0x0019ED80
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ButtonDropDownGrid;
				}
			}

			// Token: 0x170018FB RID: 6395
			// (get) Token: 0x060071D7 RID: 29143 RVA: 0x001A0B84 File Offset: 0x0019ED84
			internal override int Row
			{
				get
				{
					if (!AccessibilityImprovements.Level4)
					{
						return base.Row;
					}
					PropertyGridView.PropertyGridViewAccessibleObject propertyGridViewAccessibleObject = this.Parent as PropertyGridView.PropertyGridViewAccessibleObject;
					if (propertyGridViewAccessibleObject == null)
					{
						return -1;
					}
					PropertyGridView propertyGridView = propertyGridViewAccessibleObject.Owner as PropertyGridView;
					if (propertyGridView == null || propertyGridView.OwnerGrid == null || !propertyGridView.OwnerGrid.SortedByCategories)
					{
						return -1;
					}
					GridEntryCollection topLevelGridEntries = propertyGridView.TopLevelGridEntries;
					if (topLevelGridEntries == null)
					{
						return -1;
					}
					int num = 0;
					foreach (object obj in topLevelGridEntries)
					{
						if (this._owningCategoryGridEntry == obj)
						{
							return num;
						}
						if (obj is CategoryGridEntry)
						{
							num++;
						}
					}
					return -1;
				}
			}

			// Token: 0x040044A6 RID: 17574
			private CategoryGridEntry _owningCategoryGridEntry;
		}
	}
}
