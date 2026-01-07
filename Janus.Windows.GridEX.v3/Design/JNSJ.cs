using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200005E RID: 94
	[ToolboxItem(false)]
	internal class JNSJ : UserControl
	{
		// Token: 0x06000F22 RID: 3874 RVA: 0x00066342 File Offset: 0x00064542
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00066364 File Offset: 0x00064564
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSJ));
			this.a = new RadioButton();
			this.b = new RadioButton();
			this.a = new ComboBox();
			this.a = new TreeView();
			this.a = new ImageList(this.a);
			this.a = new Label();
			this.b = new Label();
			base.SuspendLayout();
			this.a.Checked = true;
			this.a.Location = new Point(11, 29);
			this.a.Name = global::a.a("ᓘᓙᓝᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎ");
			this.a.Size = new Size(376, 27);
			this.a.TabIndex = 15;
			this.a.TabStop = true;
			this.a.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓊᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓏᓛᓘᓖᒉᓝᓑᓎᒉᓌᓘᓖᓙᓘᓗᓎᓗᓝᓜᒉᓊᓟᓊᓒᓕᓊᓋᓕᓎᒉᓊᓝᒉᓍᓎᓜᓒᓐᓗᒉᓝᓒᓖᓎᒗ");
			this.a.CheckedChanged += this.a;
			this.b.Location = new Point(11, 13);
			this.b.Name = global::a.a("ᓘᓙᓝᒷᓘᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎ");
			this.b.Size = new Size(240, 16);
			this.b.TabIndex = 14;
			this.b.Text = global::a.a("ᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓒᓜᒉᓗᓘᓝᒉᓊᓟᓊᓒᓕᓊᓋᓕᓎᒉᓊᓝᒉᓍᓎᓜᓒᓐᓗᒉᓝᓒᓖᓎᒗ");
			this.b.CheckedChanged += this.a;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.Location = new Point(105, 62);
			this.a.Name = global::a.a("ᓌᓋᓘᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎ");
			this.a.Size = new Size(330, 21);
			this.a.TabIndex = 11;
			this.a.SelectedIndexChanged += this.b;
			this.a.HideSelection = false;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.a;
			this.a.Location = new Point(105, 90);
			this.a.Name = global::a.a("ᓝᓛᓎᓎᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.a.PathSeparator = global::a.a("ᒗ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(330, 109);
			this.a.TabIndex = 13;
			this.a.VisibleChanged += this.c;
			this.a.AfterSelect += this.a;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Empty;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.AutoSize = true;
			this.a.Location = new Point(27, 90);
			this.a.Name = global::a.a("ᓕᓋᓕᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.a.Size = new Size(71, 13);
			this.a.TabIndex = 12;
			this.a.Text = global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(27, 65);
			this.b.Name = global::a.a("ᓕᓋᓕᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎ");
			this.b.Size = new Size(67, 13);
			this.b.TabIndex = 10;
			this.b.Text = global::a.a("ᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒣ");
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Name = global::a.a("ᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒬᓘᓗᓝᓛᓘᓕ");
			base.Size = new Size(441, 211);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00066814 File Offset: 0x00064A14
		public JNSJ()
		{
			this.a();
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00066822 File Offset: 0x00064A22
		internal string b()
		{
			return this.b.Text;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0006682F File Offset: 0x00064A2F
		internal void a(string A_1)
		{
			if (this.d() != A_1)
			{
				this.b.Text = A_1;
				this.e();
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00066851 File Offset: 0x00064A51
		internal bool c()
		{
			return this.a;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00066859 File Offset: 0x00064A59
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a)
				{
					this.a.BorderStyle = BorderStyle.None;
				}
				this.e();
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00066885 File Offset: 0x00064A85
		internal string d()
		{
			return this.a.Text;
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00066892 File Offset: 0x00064A92
		internal void b(string A_1)
		{
			if (this.d() != A_1)
			{
				this.a.Text = A_1;
				this.e();
			}
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x000668B4 File Offset: 0x00064AB4
		private void e()
		{
			if (this.a)
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (control != this.a)
					{
						control.Visible = false;
					}
				}
				this.a.Bounds = base.ClientRectangle;
				return;
			}
			int width = base.ClientRectangle.Width;
			int num = this.b.Bounds.Right;
			if (num < this.a.Bounds.Right)
			{
				num = this.a.Bounds.Right;
			}
			num += 6;
			this.a.Left = num;
			this.a.Left = num;
			if (width > num)
			{
				this.a.Width = width - num - 4;
				this.a.Width = this.a.Width;
			}
			int height = base.ClientRectangle.Height;
			if (height > this.a.Top)
			{
				this.a.Height = height - this.a.Top - 4;
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00066A08 File Offset: 0x00064C08
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.e();
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00066A17 File Offset: 0x00064C17
		internal bool f()
		{
			return !this.a.Checked || this.a != null;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00066A34 File Offset: 0x00064C34
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00066A4D File Offset: 0x00064C4D
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00066A66 File Offset: 0x00064C66
		private void g()
		{
			if (this.a != null)
			{
				this.a(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00066A81 File Offset: 0x00064C81
		private void a(object A_1, EventArgs A_2)
		{
			this.a.Enabled = this.a.Checked;
			this.a.Enabled = this.a.Checked;
			this.g();
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00066AB5 File Offset: 0x00064CB5
		internal IContainer h()
		{
			return this.b;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00066AC0 File Offset: 0x00064CC0
		internal void a(IContainer A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a.Items.Clear();
				this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
				this.a.Items.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
				if (this.b != null)
				{
					foreach (object obj in this.b.Components)
					{
						IComponent component = (IComponent)obj;
						if (component is IListSource)
						{
							this.a.Items.Add(new GridEXValueListItem(component, component.Site.Name));
						}
						else if (component is IList)
						{
							this.a.Items.Add(new GridEXValueListItem(component, component.Site.Name));
						}
					}
				}
				this.i();
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00066BD8 File Offset: 0x00064DD8
		private TreeNode a(TreeNodeCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (string.Compare(treeNode.FullPath, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return treeNode;
				}
				TreeNode treeNode2 = this.a(treeNode.Nodes, A_2);
				if (treeNode2 != null)
				{
					return treeNode2;
				}
			}
			return null;
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00066C58 File Offset: 0x00064E58
		private void i()
		{
			foreach (object obj in this.a.Items)
			{
				GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)obj;
				if (gridEXValueListItem.Value == this.a)
				{
					this.a.SelectedItem = gridEXValueListItem;
					break;
				}
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00066CCC File Offset: 0x00064ECC
		internal object j()
		{
			return this.a;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00066CD4 File Offset: 0x00064ED4
		internal void a(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.i();
				this.g();
			}
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00066CF2 File Offset: 0x00064EF2
		internal string k()
		{
			return this.a;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00066CFC File Offset: 0x00064EFC
		internal void c(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a.Length > 0)
				{
					TreeNode treeNode = this.a(this.a.Nodes, this.a);
					if (treeNode != null)
					{
						this.a.SelectedNode = treeNode;
					}
				}
				this.g();
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00066D5C File Offset: 0x00064F5C
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Nodes.Clear();
			if (this.a.SelectedItem != null)
			{
				object value = ((GridEXValueListItem)this.a.SelectedItem).Value;
				this.a(value);
				if (value != null)
				{
					this.a(this.a.Nodes, value);
				}
				TreeNode treeNode = this.a(null, global::a.a("ᒷᓘᓗᓎ"), 1);
				this.a.Nodes.Add(treeNode);
				this.a.SelectedNode = treeNode;
				return;
			}
			this.a(null);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00066DF4 File Offset: 0x00064FF4
		private TreeNode a(PropertyDescriptor A_1, string A_2, int A_3)
		{
			return new TreeNode(A_2, A_3, A_3)
			{
				Tag = A_1
			};
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00066E14 File Offset: 0x00065014
		private void a(TreeNodeCollection A_1, object A_2)
		{
			IList list = null;
			if (A_2 is IListSource)
			{
				IListSource listSource = (IListSource)A_2;
				list = listSource.GetList();
			}
			else if (A_2 is IList)
			{
				list = (IList)A_2;
			}
			if (list != null && list is ITypedList)
			{
				ITypedList typedList = (ITypedList)list;
				PropertyDescriptorCollection itemProperties = typedList.GetItemProperties(null);
				foreach (object obj in itemProperties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					if (typeof(IList).IsAssignableFrom(propertyDescriptor.PropertyType) || typeof(IListSource).IsAssignableFrom(propertyDescriptor.PropertyType))
					{
						TreeNode treeNode = this.a(propertyDescriptor, propertyDescriptor.Name, 0);
						A_1.Add(treeNode);
						this.a(treeNode, typedList, new PropertyDescriptor[]
						{
							propertyDescriptor
						});
					}
				}
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00066F18 File Offset: 0x00065118
		private void c(object A_1, EventArgs A_2)
		{
			int width = this.a.Width;
			this.a.Width = 0;
			this.a.Width = width;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00066F49 File Offset: 0x00065149
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node != null)
			{
				this.c(this.a(A_2.Node));
				return;
			}
			this.c(global::a.a(""));
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00066F78 File Offset: 0x00065178
		private string a(TreeNode A_1)
		{
			string text = global::a.a("");
			while (A_1 != null)
			{
				if (A_1.Tag != null)
				{
					if (text.Length == 0)
					{
						text = ((PropertyDescriptor)A_1.Tag).Name;
					}
					else
					{
						text = ((PropertyDescriptor)A_1.Tag).Name + global::a.a("ᒗ") + text;
					}
				}
				else
				{
					text = global::a.a("");
				}
				A_1 = A_1.Parent;
			}
			return text;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00066FF0 File Offset: 0x000651F0
		private void a(TreeNode A_1, ITypedList A_2, PropertyDescriptor[] A_3)
		{
			PropertyDescriptorCollection itemProperties = A_2.GetItemProperties(A_3);
			foreach (object obj in itemProperties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if ((typeof(IList).IsAssignableFrom(propertyDescriptor.PropertyType) || typeof(IListSource).IsAssignableFrom(propertyDescriptor.PropertyType)) && A_1.Text != propertyDescriptor.Name)
				{
					TreeNode treeNode = this.a(propertyDescriptor, propertyDescriptor.Name, 0);
					if (!JNSJ.a(A_1, treeNode))
					{
						A_1.Nodes.Add(treeNode);
						PropertyDescriptor[] array = new PropertyDescriptor[A_3.Length + 1];
						A_3.CopyTo(array, 0);
						array[array.Length - 1] = propertyDescriptor;
						this.a(treeNode, A_2, array);
					}
				}
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000670DC File Offset: 0x000652DC
		internal static bool a(TreeNode A_0, TreeNode A_1)
		{
			PropertyDescriptor propertyDescriptor = A_1.Tag as PropertyDescriptor;
			if (propertyDescriptor != null)
			{
				while (A_0 != null)
				{
					PropertyDescriptor propertyDescriptor2 = A_0.Tag as PropertyDescriptor;
					if (propertyDescriptor2 != null && propertyDescriptor2.Name == propertyDescriptor.Name && propertyDescriptor2.PropertyType == propertyDescriptor.PropertyType)
					{
						return true;
					}
					A_0 = A_0.Parent;
				}
			}
			return false;
		}

		// Token: 0x0400052A RID: 1322
		private IContainer a;

		// Token: 0x0400052B RID: 1323
		private RadioButton a;

		// Token: 0x0400052C RID: 1324
		private RadioButton b;

		// Token: 0x0400052D RID: 1325
		private ComboBox a;

		// Token: 0x0400052E RID: 1326
		private TreeView a;

		// Token: 0x0400052F RID: 1327
		private Label a;

		// Token: 0x04000530 RID: 1328
		private Label b;

		// Token: 0x04000531 RID: 1329
		private ImageList a;

		// Token: 0x04000532 RID: 1330
		private bool a;

		// Token: 0x04000533 RID: 1331
		private EventHandler a;

		// Token: 0x04000534 RID: 1332
		private IContainer b;

		// Token: 0x04000535 RID: 1333
		private object a;

		// Token: 0x04000536 RID: 1334
		private string a;
	}
}
