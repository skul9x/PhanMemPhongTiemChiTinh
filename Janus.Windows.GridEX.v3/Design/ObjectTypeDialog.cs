using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000193 RID: 403
	public partial class ObjectTypeDialog : Form
	{
		// Token: 0x06001BCD RID: 7117 RVA: 0x000A6388 File Offset: 0x000A4588
		public ObjectTypeDialog()
		{
			this.a();
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000A63B8 File Offset: 0x000A45B8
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
			this.a.Location = new Point(56, 9);
			this.a.Name = global::a.a("ᓌᓋᓘᒽᓢᓙᓎ");
			this.a.Size = new Size(172, 21);
			this.a.TabIndex = 0;
			this.a.SelectedIndexChanged += this.b;
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 12);
			this.a.Name = global::a.a("ᓕᓋᓕᒽᓢᓙᓎ");
			this.a.Size = new Size(33, 14);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒽᓢᓙᓎᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(8, 40);
			this.b.Name = global::a.a("ᓕᓋᓕᒿᓊᓕᓞᓎ");
			this.b.Size = new Size(36, 14);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒿᓊᓕᓞᓎᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(56, 37);
			this.a.Name = global::a.a("ᓝᓡᓝᒿᓊᓕᓞᓎ");
			this.a.Size = new Size(172, 21);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("");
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
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(236, 106);
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a,
				this.b,
				this.a,
				this.b
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒸᓋᓓᓎᓌᓝᒽᓢᓙᓎᒭᓒᓊᓕᓘᓐ");
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = global::a.a("ᒸᓋᓓᓎᓌᓝᒉᒮᓍᓒᓝᓘᓛᒣ");
			base.Closing += this.a;
			base.Load += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000A67B4 File Offset: 0x000A49B4
		private object a(string A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			TypeCode typeCode = (TypeCode)this.a.SelectedItem;
			if (typeCode == TypeCode.Empty)
			{
				return null;
			}
			if (typeCode == TypeCode.DBNull)
			{
				return DBNull.Value;
			}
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

		// Token: 0x06001BD1 RID: 7121 RVA: 0x000A6924 File Offset: 0x000A4B24
		private void a(object A_1, EventArgs A_2)
		{
			Array values = Enum.GetValues(typeof(TypeCode));
			foreach (object obj in values)
			{
				if ((TypeCode)obj != TypeCode.Object)
				{
					this.a.Items.Add(obj);
				}
			}
			if (this.Value == null)
			{
				this.a.SelectedItem = TypeCode.Empty;
				return;
			}
			if (this.Value == DBNull.Value)
			{
				this.a.SelectedItem = TypeCode.DBNull;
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

		// Token: 0x06001BD2 RID: 7122 RVA: 0x000A6A44 File Offset: 0x000A4C44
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

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000A6AD0 File Offset: 0x000A4CD0
		private void b(object A_1, EventArgs A_2)
		{
			TypeCode typeCode = (TypeCode)this.a.SelectedItem;
			if (typeCode == TypeCode.Empty || typeCode == TypeCode.DBNull)
			{
				this.a.Text = global::a.a("");
				this.a.Enabled = false;
				return;
			}
			this.a.Enabled = true;
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x000A6B23 File Offset: 0x000A4D23
		// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x000A6B2B File Offset: 0x000A4D2B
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

		// Token: 0x04000BB1 RID: 2993
		private Label a;

		// Token: 0x04000BB2 RID: 2994
		private ComboBox a;

		// Token: 0x04000BB3 RID: 2995
		private Label b;

		// Token: 0x04000BB4 RID: 2996
		private TextBox a;

		// Token: 0x04000BB5 RID: 2997
		private Button a;

		// Token: 0x04000BB6 RID: 2998
		private Button b;

		// Token: 0x04000BB8 RID: 3000
		private object a;
	}
}
