using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x0200007A RID: 122
	public partial class ObjectTypeDialog : Form
	{
		// Token: 0x06000B49 RID: 2889 RVA: 0x0004C355 File Offset: 0x0004A555
		public ObjectTypeDialog()
		{
			this.a();
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0004C384 File Offset: 0x0004A584
		private void a()
		{
			this.a = new ComboBox();
			this.a = new Label();
			this.b = new Label();
			this.a = new TextBox();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(56, 9);
			this.a.Name = global::a.a("ᓌᓋᓘᒽᓢᓙᓎ");
			this.a.Size = new Size(172, 21);
			this.a.TabIndex = 0;
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 12);
			this.a.Name = global::a.a("ᓕᓋᓕᒽᓢᓙᓎ");
			this.a.Size = new Size(31, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒽᓢᓙᓎᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(8, 40);
			this.b.Name = global::a.a("ᓕᓋᓕᒿᓊᓕᓞᓎ");
			this.b.Size = new Size(33, 13);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒿᓊᓕᓞᓎᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(56, 37);
			this.a.Name = global::a.a("ᓝᓡᓝᒿᓊᓕᓞᓎ");
			this.a.Size = new Size(172, 21);
			this.a.TabIndex = 2;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(76, 72);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(72, 24);
			this.a.TabIndex = 3;
			this.a.Text = global::a.a("ᒸᒴ");
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(156, 72);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(72, 24);
			this.b.TabIndex = 4;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			base.ClientSize = new Size(236, 106);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒸᓋᓓᓎᓌᓝᒽᓢᓙᓎᒭᓒᓊᓕᓘᓐ");
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = global::a.a("ᒸᓋᓓᓎᓌᓝᒉᒮᓍᓒᓝᓘᓛᒣ");
			base.Load += this.a;
			base.Closing += this.a;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0004C768 File Offset: 0x0004A968
		private object a(string A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			TypeCode typeCode = (TypeCode)this.a.SelectedItem;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (typeCode != TypeCode.Object)
			{
				try
				{
					CultureInfo provider = invariantCulture;
					switch (typeCode)
					{
					case TypeCode.Boolean:
						if (string.Compare(A_1, bool.TrueString, true) == 0)
						{
							return true;
						}
						return false;
					case TypeCode.Byte:
						return ((IConvertible)A_1).ToByte(provider);
					case TypeCode.Int16:
						return ((IConvertible)A_1).ToInt16(provider);
					case TypeCode.Int32:
						return ((IConvertible)A_1).ToInt32(provider);
					case TypeCode.Int64:
						return ((IConvertible)A_1).ToInt64(provider);
					case TypeCode.Single:
						return ((IConvertible)A_1).ToSingle(provider);
					case TypeCode.Double:
						return ((IConvertible)A_1).ToDouble(provider);
					case TypeCode.Decimal:
						return ((IConvertible)A_1).ToDecimal(provider);
					case TypeCode.DateTime:
						return ((IConvertible)A_1).ToDateTime(provider);
					}
				}
				catch
				{
				}
				return Convert.ChangeType(A_1, typeCode, invariantCulture);
			}
			return null;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0004C8CC File Offset: 0x0004AACC
		private void a(object A_1, EventArgs A_2)
		{
			Array values = Enum.GetValues(typeof(TypeCode));
			foreach (object item in values)
			{
				this.a.Items.Add(item);
			}
			if (this.Value == null)
			{
				this.a.SelectedItem = TypeCode.String;
				return;
			}
			try
			{
				this.a.SelectedItem = Type.GetTypeCode(this.Value.GetType());
				string text = PropertyValue.ConvertObjectToString(this.Value);
				this.a.Text = text;
			}
			catch
			{
				this.a.SelectedItem = TypeCode.String;
				this.a.Text = global::a.a("");
			}
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0004C9C4 File Offset: 0x0004ABC4
		private void a(object A_1, CancelEventArgs A_2)
		{
			if (base.DialogResult == DialogResult.OK)
			{
				try
				{
					this.Value = this.a(this.a.Text);
				}
				catch
				{
					MessageBox.Show(this, global::a.a("ᒬᓊᓗᒐᓝᒉᓌᓘᓗᓟᓎᓛᓝᒉᒐ") + this.a.Text + global::a.a("ᒐᒉᓝᓘᒣᒉ") + this.a.Text, global::a.a("ᒮᓛᓛᓘᓛ"));
					A_2.Cancel = true;
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0004CA50 File Offset: 0x0004AC50
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x0004CA58 File Offset: 0x0004AC58
		public object Value
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0400060E RID: 1550
		private Label a;

		// Token: 0x0400060F RID: 1551
		private ComboBox a;

		// Token: 0x04000610 RID: 1552
		private Label b;

		// Token: 0x04000611 RID: 1553
		private TextBox a;

		// Token: 0x04000612 RID: 1554
		private Button a;

		// Token: 0x04000613 RID: 1555
		private Button b;

		// Token: 0x04000615 RID: 1557
		private object a;
	}
}
