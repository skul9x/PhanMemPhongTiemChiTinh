using System;
using System.Collections;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200016C RID: 364
	internal class JNSCA : IComparer
	{
		// Token: 0x06001DBE RID: 7614 RVA: 0x000B98E6 File Offset: 0x000B7AE6
		internal JNSCA(bool compareByRow, UICommandManager cmdManager)
		{
			this.b = compareByRow;
			this.a = cmdManager;
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x000B9903 File Offset: 0x000B7B03
		internal JNSCA(bool compareByRow, bool compareMergedValues, UICommandManager cmdManager)
		{
			this.b = compareByRow;
			this.a = compareMergedValues;
			this.a = cmdManager;
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x000B9928 File Offset: 0x000B7B28
		public int Compare(object x, object y)
		{
			if (x == y)
			{
				return 0;
			}
			if (!(x is UICommandBar) || !(y is UICommandBar))
			{
				throw new InvalidOperationException();
			}
			if (this.a)
			{
				int num = this.a(x, y);
				if (num != 0)
				{
					return num;
				}
			}
			int num2;
			if (this.b)
			{
				int rowIndex = ((UICommandBar)x).RowIndex;
				int rowIndex2 = ((UICommandBar)y).RowIndex;
				num2 = rowIndex.CompareTo(rowIndex2);
				if (num2 != 0)
				{
					return num2;
				}
			}
			if (this.c)
			{
				int x2 = ((UICommandBar)x).ai().X;
				int x3 = ((UICommandBar)y).ai().X;
				num2 = x2.CompareTo(x3);
				if (num2 == 0)
				{
					x2 = ((UICommandBar)x).Location.X;
					x3 = ((UICommandBar)y).Location.X;
					num2 = x2.CompareTo(x3);
				}
			}
			else
			{
				int y2 = ((UICommandBar)x).ai().Y;
				int y3 = ((UICommandBar)y).ai().Y;
				num2 = y2.CompareTo(y3);
				if (num2 == 0)
				{
					y2 = ((UICommandBar)x).Location.Y;
					y3 = ((UICommandBar)y).Location.Y;
					num2 = y2.CompareTo(y3);
				}
			}
			if (num2 == 0)
			{
				if (this.a != null)
				{
					int num3 = this.a.CommandBars.IndexOf((UICommandBar)x);
					int value = this.a.CommandBars.IndexOf((UICommandBar)y);
					num2 = num3.CompareTo(value);
					if (num2 != 0)
					{
						return num2;
					}
				}
				int num4 = ((UICommandBar)x).g();
				int value2 = ((UICommandBar)y).g();
				num2 = num4.CompareTo(value2);
			}
			return num2;
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x000B9AF4 File Offset: 0x000B7CF4
		public int a(object A_1, object A_2)
		{
			UICommandBar uicommandBar = (UICommandBar)A_1;
			UICommandBar uicommandBar2 = (UICommandBar)A_2;
			int num;
			if (this.b)
			{
				int mergeRowOrder = uicommandBar.MergeRowOrder;
				int mergeRowOrder2 = uicommandBar2.MergeRowOrder;
				if (mergeRowOrder >= 0 && mergeRowOrder2 >= 0)
				{
					num = mergeRowOrder.CompareTo(mergeRowOrder2);
					if (num != 0)
					{
						return num;
					}
				}
			}
			if (this.c)
			{
				int x = uicommandBar.aa().X;
				int x2 = uicommandBar2.aa().X;
				num = x.CompareTo(x2);
			}
			else
			{
				int y = uicommandBar.aa().Y;
				int y2 = uicommandBar2.aa().Y;
				num = y.CompareTo(y2);
			}
			if (num == 0)
			{
				bool flag = uicommandBar.ap();
				bool value = uicommandBar2.ap();
				num = flag.CompareTo(value);
			}
			if (num == 0)
			{
				int num2 = uicommandBar.g();
				int value2 = uicommandBar2.g();
				num = num2.CompareTo(value2);
			}
			return num;
		}

		// Token: 0x04000CBA RID: 3258
		private UICommandManager a;

		// Token: 0x04000CBB RID: 3259
		public bool a;

		// Token: 0x04000CBC RID: 3260
		public bool b;

		// Token: 0x04000CBD RID: 3261
		public bool c = true;
	}
}
