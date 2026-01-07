using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000C6 RID: 198
	public partial class ObjectTypeDialog : Form
	{
		// Token: 0x0600173E RID: 5950 RVA: 0x000964BA File Offset: 0x000946BA
		public ObjectTypeDialog()
		{
			this.a();
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x000964E8 File Offset: 0x000946E8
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

		// Token: 0x06001741 RID: 5953 RVA: 0x000968CC File Offset: 0x00094ACC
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

		// Token: 0x06001742 RID: 5954 RVA: 0x00096A30 File Offset: 0x00094C30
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

		// Token: 0x06001743 RID: 5955 RVA: 0x00096B28 File Offset: 0x00094D28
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

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00096BB4 File Offset: 0x00094DB4
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x00096BBC File Offset: 0x00094DBC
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

		// Token: 0x04000912 RID: 2322
		private Label a;

		// Token: 0x04000913 RID: 2323
		private ComboBox a;

		// Token: 0x04000914 RID: 2324
		private Label b;

		// Token: 0x04000915 RID: 2325
		private TextBox a;

		// Token: 0x04000916 RID: 2326
		private Button a;

		// Token: 0x04000917 RID: 2327
		private Button b;

		// Token: 0x04000919 RID: 2329
		private object a;
	}
}
