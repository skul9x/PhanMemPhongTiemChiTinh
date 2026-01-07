using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001CB RID: 459
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public partial class DataSourceDialog : Form
	{
		// Token: 0x06001CBA RID: 7354 RVA: 0x000AB9EF File Offset: 0x000A9BEF
		internal DataSourceDialog()
		{
			this.a();
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x000ABA2C File Offset: 0x000A9C2C
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(DataSourceDialog));
			this.a = new Label();
			this.a = new ComboBox();
			this.b = new Label();
			this.a = new TreeView();
			this.a = new ImageList(this.a);
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 8);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(66, 14);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒣ");
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.Location = new Point(92, 4);
			this.a.Name = global::a.a("ᓌᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(224, 21);
			this.a.TabIndex = 1;
			this.a.SelectedIndexChanged += this.a;
			this.b.AutoSize = true;
			this.b.Location = new Point(8, 36);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(72, 14);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛᒣ");
			this.a.HideSelection = false;
			this.a.ImageList = this.a;
			this.a.Location = new Point(92, 32);
			this.a.Name = global::a.a("ᓝᓛᓎᓎᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ");
			this.a.PathSeparator = global::a.a("ᒗ");
			this.a.Size = new Size(224, 152);
			this.a.TabIndex = 3;
			this.a.AfterSelect += this.a;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Empty;
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(144, 196);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.b;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(232, 196);
			this.b.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒛ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 5;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.c;
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(320, 233);
			base.Controls.AddRange(new Control[]
			{
				this.b,
				this.a,
				this.a,
				this.b,
				this.a,
				this.a
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Icon = (Icon)resourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒭᓒᓊᓕᓘᓐ");
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎ");
			base.ResumeLayout(false);
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x000ABEBE File Offset: 0x000AA0BE
		private string a(IComponent A_1, string A_2)
		{
			return A_1.Site.Name + global::a.a("ᒗ") + A_2;
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x000ABEDC File Offset: 0x000AA0DC
		internal void a(GridEX A_1, object A_2, string A_3)
		{
			if (A_1.Container != null)
			{
				this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
				foreach (object obj in A_1.Container.Components)
				{
					IComponent component = (IComponent)obj;
					if (component is IListSource)
					{
						if (typeof(DataSet).IsAssignableFrom(component.GetType()))
						{
							PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(component);
							properties.Sort();
							foreach (object obj2 in properties)
							{
								PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
								if (typeof(DataTable).IsAssignableFrom(propertyDescriptor.PropertyType))
								{
									this.a.Items.Add(new GridEXValueListItem(propertyDescriptor.GetValue(component), this.a(component, propertyDescriptor.Name)));
								}
							}
						}
						this.a.Items.Add(new GridEXValueListItem(component, component.Site.Name));
					}
					else if (component is IList)
					{
						this.a.Items.Add(new GridEXValueListItem(component, component.Site.Name));
					}
				}
				this.a.Items.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
				foreach (object obj3 in this.a.Items)
				{
					GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)obj3;
					if (gridEXValueListItem.Value == A_2)
					{
						this.a.SelectedItem = gridEXValueListItem;
						break;
					}
				}
				base.ShowDialog();
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x000AC11C File Offset: 0x000AA31C
		internal DialogResult a(Control A_1, object A_2, string A_3)
		{
			if (A_1.Container != null)
			{
				this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
				foreach (object obj in A_1.Container.Components)
				{
					IComponent component = (IComponent)obj;
					if (component is IListSource)
					{
						if (typeof(DataSet).IsAssignableFrom(component.GetType()))
						{
							PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(component);
							properties.Sort();
							foreach (object obj2 in properties)
							{
								PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
								if (typeof(DataTable).IsAssignableFrom(propertyDescriptor.PropertyType))
								{
									this.a.Items.Add(new GridEXValueListItem(propertyDescriptor.GetValue(component), this.a(component, propertyDescriptor.Name)));
								}
							}
						}
						this.a.Items.Add(new GridEXValueListItem(component, component.Site.Name));
					}
					else if (component is IList)
					{
						this.a.Items.Add(new GridEXValueListItem(component, component.Site.Name));
					}
				}
				this.a.Items.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
				foreach (object obj3 in this.a.Items)
				{
					GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)obj3;
					if (gridEXValueListItem.Value == A_2)
					{
						this.a.SelectedItem = gridEXValueListItem;
						break;
					}
				}
				return base.ShowDialog();
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x000AC35C File Offset: 0x000AA55C
		private TreeNode a(PropertyDescriptor A_1, string A_2, int A_3)
		{
			return new TreeNode(A_2, A_3, A_3)
			{
				Tag = A_1
			};
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000AC37C File Offset: 0x000AA57C
		private void a(object A_1, EventArgs A_2)
		{
			this.a.Nodes.Clear();
			if (this.a.SelectedItem != null)
			{
				object value = ((GridEXValueListItem)this.a.SelectedItem).Value;
				this.a = value;
				if (value != null)
				{
					this.a(this.a.Nodes, value);
				}
				TreeNode treeNode = this.a(null, global::a.a("ᒷᓘᓗᓎ"), 1);
				this.a.Nodes.Add(treeNode);
				this.a.SelectedNode = treeNode;
			}
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x000AC40C File Offset: 0x000AA60C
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

		// Token: 0x06001CC3 RID: 7363 RVA: 0x000AC510 File Offset: 0x000AA710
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

		// Token: 0x06001CC4 RID: 7364 RVA: 0x000AC5FC File Offset: 0x000AA7FC
		internal object b()
		{
			return this.a;
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000AC604 File Offset: 0x000AA804
		internal string c()
		{
			return this.a;
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000AC60C File Offset: 0x000AA80C
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null)
			{
				this.a = global::a.a("");
				return;
			}
			string text = global::a.a("");
			for (TreeNode treeNode = this.a.SelectedNode; treeNode != null; treeNode = treeNode.Parent)
			{
				string text2 = global::a.a("");
				if (treeNode.Tag is PropertyDescriptor)
				{
					text2 = ((PropertyDescriptor)treeNode.Tag).Name;
				}
				else
				{
					text2 = global::a.a("");
				}
				if (text.Length == 0)
				{
					text = text2;
				}
				else
				{
					text = text + global::a.a("ᒗ") + text2;
				}
			}
			this.a = text;
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000AC6B5 File Offset: 0x000AA8B5
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000AC6BD File Offset: 0x000AA8BD
		private void c(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x04000C8E RID: 3214
		private Label a;

		// Token: 0x04000C8F RID: 3215
		private ComboBox a;

		// Token: 0x04000C90 RID: 3216
		private Label b;

		// Token: 0x04000C91 RID: 3217
		private TreeView a;

		// Token: 0x04000C92 RID: 3218
		private ImageList a;

		// Token: 0x04000C93 RID: 3219
		private Button a;

		// Token: 0x04000C94 RID: 3220
		private Button b;

		// Token: 0x04000C96 RID: 3222
		private object a;

		// Token: 0x04000C97 RID: 3223
		private string a = global::a.a("");
	}
}
