using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200017C RID: 380
	internal class JNSCF : JNST
	{
		// Token: 0x06001A95 RID: 6805 RVA: 0x0009D470 File Offset: 0x0009B670
		public JNSCF()
		{
			this.a = new JNSED(null, base.w());
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0009D48A File Offset: 0x0009B68A
		public new Font a()
		{
			return this.a.Font;
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x0009D497 File Offset: 0x0009B697
		public new void a(Font A_1)
		{
			this.a.Font = A_1;
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x0009D4A5 File Offset: 0x0009B6A5
		public new string b()
		{
			return this.a;
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0009D4AD File Offset: 0x0009B6AD
		public new void a(string A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a = this.a;
				}
			}
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x0009D4DD File Offset: 0x0009B6DD
		public new string c()
		{
			return this.b;
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x0009D4E5 File Offset: 0x0009B6E5
		public new void b(string A_1)
		{
			this.b = A_1;
			if (this.a != null)
			{
				this.a.b = this.b;
			}
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x0009D508 File Offset: 0x0009B708
		protected override void DropListControl(bool setCapture)
		{
			this.a.b(base.g());
			this.a.a(base.D());
			this.a.a(this);
			this.a.a(this.a, this.c);
			base.DropListControl(false);
			JNSDI.a(this, false);
			Rectangle a_ = base.E();
			a_.Location = base.PointToScreen(a_.Location);
			this.a.a(this.a);
			this.a.a = base.FindForm();
			this.a.a(a_);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x0009D5B4 File Offset: 0x0009B7B4
		private new bool a(object A_1, object A_2)
		{
			if (A_1 == null && A_2 == null)
			{
				return false;
			}
			if (!(A_1 is IList) || !(A_2 is IList))
			{
				return true;
			}
			IList list = (IList)A_1;
			IList list2 = (IList)A_2;
			if (list.Count != list2.Count)
			{
				return true;
			}
			foreach (object value in list)
			{
				if (!list2.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x0009D64C File Offset: 0x0009B84C
		protected override void OnDropHide(bool cancel)
		{
			if (!cancel)
			{
				this.a = true;
				object obj = this.a.i();
				if (this.a(this.a, obj))
				{
					this.a(obj);
					this.OnChange(EventArgs.Empty);
				}
				this.a = false;
			}
			base.OnDropHide(cancel);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x0009D6A0 File Offset: 0x0009B8A0
		internal new void d()
		{
			ArrayList arrayList = new ArrayList();
			if (this.a != null)
			{
				if (this.Text.Length > 0)
				{
					string[] array = this.Text.Split(new char[]
					{
						','
					}, StringSplitOptions.None);
					foreach (string text in array)
					{
						string text2 = text.Trim();
						if (text2.Length > 0)
						{
							IJanusValueItem itemFromText = this.a.GetItemFromText(text2);
							if (itemFromText != null)
							{
								arrayList.Add(itemFromText.Value);
							}
							else
							{
								arrayList.Add(text2);
							}
						}
					}
				}
			}
			else if (this.Text.Length > 0)
			{
				string[] array = this.Text.Split(new char[]
				{
					','
				}, StringSplitOptions.None);
				foreach (string text3 in array)
				{
					string text4 = text3.Trim();
					if (text4.Length > 0)
					{
						arrayList.Add(text4);
					}
				}
			}
			object[] array4 = new object[arrayList.Count];
			for (int k = 0; k < arrayList.Count; k++)
			{
				array4[k] = arrayList[k];
			}
			if (this.a(array4, this.a))
			{
				this.a = array4;
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x0009D7FC File Offset: 0x0009B9FC
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (!this.c && !this.a)
			{
				this.OnChange(EventArgs.Empty);
				this.d();
			}
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x0009D826 File Offset: 0x0009BA26
		public ILookUpTable e()
		{
			return this.a;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x0009D830 File Offset: 0x0009BA30
		public new void a(ILookUpTable A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.a = new JNSED(this.a, base.w());
				this.a.a = this.b();
				this.a.b = this.b;
			}
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x0009D886 File Offset: 0x0009BA86
		public new GridEXValueListItem[] f()
		{
			return this.a;
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x0009D88E File Offset: 0x0009BA8E
		public new void a(GridEXValueListItem[] A_1)
		{
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0009D890 File Offset: 0x0009BA90
		public new object g()
		{
			return this.a;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0009D898 File Offset: 0x0009BA98
		public new void a(object A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (A_1 is IList)
				{
					StringBuilder stringBuilder = new StringBuilder();
					IList list = (IList)A_1;
					for (int i = 0; i < list.Count; i++)
					{
						IJanusValueItem janusValueItem = null;
						if (this.a != null)
						{
							janusValueItem = this.a.GetItemFromValue(list[i]);
						}
						if (janusValueItem == null)
						{
							stringBuilder.Append(JNSDI.a(list[i]));
						}
						else
						{
							stringBuilder.Append(janusValueItem.Text);
						}
						if (i < list.Count - 1)
						{
							stringBuilder.Append(global::a.a("ᒕᒉ"));
						}
					}
					this.Text = stringBuilder.ToString();
				}
				else
				{
					this.Text = global::a.a("");
				}
				if (!this.c)
				{
					this.b = true;
				}
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0009D96C File Offset: 0x0009BB6C
		protected override void OnPaintText(Graphics g)
		{
			int x = base.ClientRectangle.X;
			if (this.a is IList)
			{
				Brush brush = new SolidBrush(this.ForeColor);
				JNSAD.a(g, base.ClientRectangle, this.a, this.a, base.w(), this.Font, brush, base.d(), this.RightToLeft == RightToLeft.Yes);
				brush.Dispose();
			}
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x0009D9DD File Offset: 0x0009BBDD
		public new bool h()
		{
			return this.b;
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0009D9E5 File Offset: 0x0009BBE5
		public new void a(bool A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0009D9F7 File Offset: 0x0009BBF7
		internal void b(object A_1)
		{
			this.c = true;
			this.a(A_1);
			this.c = false;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x0009DA10 File Offset: 0x0009BC10
		public new bool i()
		{
			if (this.a != null && this.a is IList)
			{
				IList list = (IList)this.a;
				foreach (object value in list)
				{
					if (this.a.GetItemFromValue(value) == null)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0009DA98 File Offset: 0x0009BC98
		internal new VisualStyleManager j()
		{
			return this.a;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0009DAA0 File Offset: 0x0009BCA0
		internal new void a(VisualStyleManager A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0009DAA9 File Offset: 0x0009BCA9
		internal new string k()
		{
			return this.c;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0009DAB1 File Offset: 0x0009BCB1
		internal void c(string A_1)
		{
			this.c = A_1;
		}

		// Token: 0x04000AF4 RID: 2804
		private new JNSED a;

		// Token: 0x04000AF5 RID: 2805
		private new string a;

		// Token: 0x04000AF6 RID: 2806
		private new string b;

		// Token: 0x04000AF7 RID: 2807
		private new bool a;

		// Token: 0x04000AF8 RID: 2808
		private new ILookUpTable a;

		// Token: 0x04000AF9 RID: 2809
		private new GridEXValueListItem[] a;

		// Token: 0x04000AFA RID: 2810
		private new object a;

		// Token: 0x04000AFB RID: 2811
		private new bool b;

		// Token: 0x04000AFC RID: 2812
		private bool c;

		// Token: 0x04000AFD RID: 2813
		private new VisualStyleManager a;

		// Token: 0x04000AFE RID: 2814
		private string c;
	}
}
